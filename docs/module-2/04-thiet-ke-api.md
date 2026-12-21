# 04 – Thiết kế API GraphQL – Module 2

> Quy ước chung: [PRD §9](../PRD.md#9-thiết-kế-graphql-hotchocolate) · Mẫu đã chạy ở Module 0: [schema.graphql](../../backend/schema.graphql) · Nghiệp vụ: [02](02-thiet-ke-nghiep-vu.md)
> SDL dưới đây là **hợp đồng dự kiến** – khi cài đặt, `backend/schema.graphql` xuất lại phải khớp (tên, non-null, kiểu ngày). Tên **mới** so với PRD §9.2 được đánh dấu *(mới)*.

## 1. Quy ước áp dụng

| Chủ đề | Quy ước (đã kiểm chứng ở Module 0) |
|---|---|
| Mutation | HotChocolate mutation conventions: `tenMutation(input: TenMutationInput!): TenMutationPayload!`; payload `{ ketQua: T, loi: [TenMutationError!] }`; `TenMutationError = LoiNghiepVu` (`ma`, `message`). C#: `[UseMutationConvention(PayloadFieldName = "ketQua")]` + `[Error<LoiNghiepVu>]` |
| Quyền | `[Authorize(Policy = DanhSachQuyen.Xxx)]` → SDL `@authorize(policy: "NHAN_VIEN.XEM")`. Thiếu quyền → `errors[].extensions.code = AUTH_NOT_AUTHORIZED` (HTTP 200) |
| Phạm vi | Service áp `LocTheoPhamVi` (D3); ngoài phạm vi → lỗi nghiệp vụ `KHONG_DU_QUYEN` |
| Kiểu ngày | `DateOnly` → **`LocalDate`** (`"2026-12-18"`, FE giữ `string`) · `DateTime` UTC → `DateTime` · `decimal` → `Decimal` (FE `number`). *(PRD §9.1 ghi `Date` – tên scalar thực tế là `LocalDate`)* |
| Non-null | `!` chỉ khi cột NOT NULL; trường bị che theo quyền vẫn non-null nếu cột NOT NULL (trả chuỗi che) |
| Danh sách | Cursor pagination `first/after` → `XxxConnection { nodes, pageInfo, totalCount }`; `[UseFiltering]`, `[UseSorting]` chỉ mở các trường cho phép (khai báo `FilterInputType` tường minh) |
| Đồng thời | Input sửa có `rowVersion: String!` (base64); lệch → `DU_LIEU_DA_THAY_DOI` |
| N+1 | DataLoader: `BoPhanTheoIdDataLoader`, `ChucDanhTheoIdDataLoader`, `CapBacTheoIdDataLoader`, `DanhMucTheoIdDataLoader`, `TinhThanhTheoIdDataLoader`, `NhanVienTomTatTheoIdDataLoader` |
| Upload | Scalar `Upload` (multipart request spec) – bật `AddType<UploadType>()`; giới hạn kích thước request = `TEP_DUNG_LUONG_MB` + 1 MB; FE dùng `apollo-upload-client` |

## 2. Ngữ cảnh người dùng (D12)
- Access token thêm claim **`nhan_vien`** (Id hồ sơ NV liên kết, bỏ qua nếu không có) – phát hành trong `JwtTokenService` (Module 0 B2).
- `ICurrentUser` thêm `int? NhanVienId`; `HttpCurrentUser` đọc claim.
- Service **`IPhamViDuLieuService`** (Application, cài ở Infrastructure):
  - `Task<IReadOnlyList<int>?> LayBoPhanTrongPhamViAsync(string maQuyen)` – `null` = toàn KS, danh sách rỗng = không có gì;
  - `IQueryable<NhanVien> LocTheoPhamVi(IQueryable<NhanVien> q, string maQuyen)`;
  - Cache cây bộ phận theo request (scoped).

## 3. Danh mục & tỉnh thành (2.0)

```graphql
type Query {
  danhSachLoaiDanhMuc: [LoaiDanhMuc!]! @authorize(policy: "DANH_MUC.XEM")
  danhMucTheoLoai(maLoai: String!, chiDangHoatDong: Boolean! = true): [DanhMuc!]! @authorize(policy: "DANH_MUC.XEM")
  danhSachTinhThanh(baoGomDaSapNhap: Boolean! = false): [TinhThanh!]! @authorize        # (mới) mọi người dùng đăng nhập
}
type Mutation {
  taoDanhMuc(input: TaoDanhMucInput!): TaoDanhMucPayload!                 @authorize(policy: "DANH_MUC.QUAN_LY")
  capNhatDanhMuc(input: CapNhatDanhMucInput!): CapNhatDanhMucPayload!     @authorize(policy: "DANH_MUC.QUAN_LY")
  ngungDanhMuc(input: NgungDanhMucInput!): NgungDanhMucPayload!           @authorize(policy: "DANH_MUC.QUAN_LY")  # input { id, ngung: Boolean! } – ngừng / kích hoạt lại
  capNhatTinhThanh(input: CapNhatTinhThanhInput!): CapNhatTinhThanhPayload! @authorize(policy: "DANH_MUC.QUAN_LY") # (mới)
}
type LoaiDanhMuc { id: Int! ma: String! ten: String! choPhepThem: Boolean! soMuc: Int! }
type DanhMuc { id: Int! loaiDanhMucId: Int! ma: String! ten: String! tenVietTat: String thuTu: Int! dangHoatDong: Boolean! moTa: String }
type TinhThanh { id: Int! ma: String! ten: String! loaiDonVi: LoaiDonViHanhChinh! conHieuLuc: Boolean! ngayHetHieuLuc: LocalDate sapNhapVao: TinhThanh thuTu: Int! }
input TaoDanhMucInput { maLoai: String! ma: String! ten: String! tenVietTat: String thuTu: Int moTa: String }
input CapNhatTinhThanhInput { id: Int! ma: String! ten: String! conHieuLuc: Boolean! ngayHetHieuLuc: LocalDate sapNhapVaoId: Int rowVersion: String! }
```
> Ô chọn danh mục trong form NV dùng `danhMucTheoLoai` – mọi vai trò có `DANH_MUC.XEM` (seed: cả 6 vai trò, toàn KS).

## 4. Tổ chức (2.1 – 2.2)

```graphql
type Query {
  cayBoPhan(chiDangHoatDong: Boolean! = true): [BoPhan!]!   @authorize(policy: "TO_CHUC.XEM")   # danh sách phẳng có boPhanChaId – FE dựng cây
  danhSachBoPhan: [BoPhan!]!                                 @authorize(policy: "TO_CHUC.XEM")
  danhSachChucDanh(boPhanId: Int, chiDangHoatDong: Boolean! = true): [ChucDanh!]! @authorize(policy: "TO_CHUC.XEM")  # boPhanId → gồm chức danh của bộ phận tổ tiên (BR-06)
  danhSachCapBac: [CapBac!]!                                 @authorize(policy: "TO_CHUC.XEM")
}
type Mutation {
  taoBoPhan / capNhatBoPhan / ngungBoPhan                    @authorize(policy: "TO_CHUC.QUAN_LY")
  taoChucDanh / capNhatChucDanh (mới) / ngungChucDanh (mới)  @authorize(policy: "TO_CHUC.QUAN_LY")
  taoCapBac (mới) / capNhatCapBac (mới)                      @authorize(policy: "TO_CHUC.QUAN_LY")
}
type BoPhan { id: Int! ma: String! ten: String! boPhanChaId: Int truongBoPhan: NhanVienTomTat vanHanh24x7: Boolean!
              nhomLaoDongMacDinh: NhomLaoDong! huongServiceCharge: Boolean! dangHoatDong: Boolean! soNhanVienDangLam: Int! rowVersion: String! }
type ChucDanh { id: Int! ma: String! ten: String! boPhan: BoPhan! trinhDoYeuCau: TrinhDoYeuCau! soNgayThuViecToiDa: Int! dangHoatDong: Boolean! }
type CapBac { id: Int! ma: String! ten: String! bac: Int! luongToiThieu: Decimal! luongToiDa: Decimal! heSoDiemSVC: Decimal! daCauHinhKhung: Boolean! }
input TaoBoPhanInput { ma: String! ten: String! boPhanChaId: Int vanHanh24x7: Boolean! nhomLaoDongMacDinh: NhomLaoDong! huongServiceCharge: Boolean! }
```
- `luongToiThieu/ToiDa` của `CapBac` chỉ trả khi người xem có `TO_CHUC.QUAN_LY` hoặc `BANG_LUONG.XEM`; người khác nhận `0` và `daCauHinhKhung = false` *(che theo quyền, D4)*.
- Không có mutation gán trưởng BP (FR-TC-04 – qua QĐ).
- *(Chốt khi làm B2A.3)* `soNhanVienDangLam` = số NV **trực tiếp** của bộ phận (không gồm con); FE cộng dồn theo cây (`utils/cayBoPhan.ts`). `ChucDanh`, `CapBac` có thêm `rowVersion`; `ChucDanh` có thêm `boPhanId`. `danhSachChucVu` đã làm ở 2A (chỉ đọc; `mucPhuCapMacDinh` che như khung lương).

## 5. Nhân viên (2.3 – 2.7)

```graphql
type Query {
  danhSachNhanVien(first: Int, after: String, where: NhanVienFilterInput, order: [NhanVienSortInput!],
                   timKiem: String, boPhanId: Int, gomBoPhanCon: Boolean! = true): NhanVienConnection   @authorize(policy: "NHAN_VIEN.XEM")
  chiTietNhanVien(id: Int!): NhanVien                         @authorize(policy: "NHAN_VIEN.XEM")
  hoSoCuaToi: NhanVien                                        @authorize            # null nếu chưa liên kết
  chungChiSapHetHan(soNgay: Int): [ChungChiCanhBao!]!         @authorize(policy: "NHAN_VIEN.XEM")
  lichSuCongTac(nhanVienId: Int!): [LichSuCongTac!]!          @authorize(policy: "NHAN_VIEN.XEM")   # (mới)
  xuatDanhSachNhanVien(where: NhanVienFilterInput, timKiem: String, boPhanId: Int): TepXuat! @authorize(policy: "NHAN_VIEN.XEM") # (mới) trả link tải 1 lần
}
type Mutation {
  taoNhanVien(input: TaoNhanVienInput!): TaoNhanVienPayload!            @authorize(policy: "NHAN_VIEN.TAO")
  capNhatNhanVien(input: CapNhatNhanVienInput!): CapNhatNhanVienPayload! @authorize(policy: "NHAN_VIEN.SUA")   # phạm vi ≥ bộ phận; phạm vi cá nhân → dùng capNhatHoSoCuaToi
  capNhatHoSoCuaToi(input: CapNhatHoSoCuaToiInput!): CapNhatHoSoCuaToiPayload! @authorize(policy: "NHAN_VIEN.SUA") # (mới) chỉ 5 trường BR-13
  taiLenAnhDaiDien(input: TaiLenAnhDaiDienInput!): TaiLenAnhDaiDienPayload!   @authorize(policy: "NHAN_VIEN.SUA") # (mới)
  themNguoiPhuThuoc / capNhatNguoiPhuThuoc (mới) / ketThucGiamTruNguoiPhuThuoc (mới) / xoaNguoiPhuThuoc (mới)  @authorize(policy: "NHAN_VIEN.SUA")
  themChungChi (mới) / capNhatChungChi (mới) / xoaChungChi (mới)                                              @authorize(policy: "NHAN_VIEN.SUA")
  taiLenTaiLieuNhanVien (mới) / xoaTaiLieuNhanVien (mới)                                                      @authorize(policy: "NHAN_VIEN.SUA")
}
```

**Type chính**
```graphql
type NhanVien {
  id: Int! maNhanVien: String! hoTen: String! gioiTinh: GioiTinh! ngaySinh: LocalDate! anhDaiDienUrl: String
  quocTich: DanhMuc danToc: DanhMuc tonGiao: DanhMuc trinhDoHocVan: DanhMuc tinhTrangHonNhan: TinhTrangHonNhan
  noiSinhTinhThanh: TinhThanh noiSinhChiTiet: String queQuanTinhThanh: TinhThanh queQuanChiTiet: String
  soCCCD: String ngayCapCCCD: LocalDate noiCapCCCD: String maSoThue: String            # che theo D4
  maSoBHXH: String noiKCBMa: String noiKCBTen: String ngayThamGiaBHXH: LocalDate
  trangThaiBaoHiem: TrangThaiBaoHiem! tinhTrangCuTru: TinhTrangCuTru! laDoanVienCongDoan: Boolean!
  soDienThoai: String email: String diaChiThuongTru: String diaChiTamTru: String lienHeKhanCapTen: String lienHeKhanCapSdt: String
  nganHang: DanhMuc chiNhanhNganHang: String soTaiKhoan: String chuTaiKhoan: String       # soTaiKhoan che theo D4
  boPhan: BoPhan! chucDanh: ChucDanh! capBac: CapBac quanLyTrucTiep: NhanVienTomTat
  ngayVaoLam: LocalDate! loaiHinhLamViec: LoaiHinhLamViec! nhomLaoDong: NhomLaoDong! trangThai: TrangThaiNhanVien!
  ngayNghiViec: LocalDate lyDoNghiViec: DanhMuc
  chucVuHienTai: [BoNhiemChucVu!]!  nguoiPhuThuoc: [NguoiPhuThuoc!]!  chungChi: [ChungChi!]!  taiLieu: [TaiLieu!]!
  nguonTuyenDung: NguonTuyenDung                                                         # (mới) null nếu tạo trực tiếp
  duocSuaTruongCongViec: Boolean!                                                       # BR-09 – FE mở/khóa ô
  daCheThongTinNhayCam: Boolean!                                                        # FE hiện ghi chú "Một số thông tin đã được ẩn"
  rowVersion: String!
}
type NhanVienTomTat { id: Int! maNhanVien: String! hoTen: String! anhDaiDienUrl: String tenBoPhan: String! tenChucDanh: String! }
type NguonTuyenDung { hoSoTuyenDungId: Int! maHoSo: String! soPhieu: String! nguonUngTuyen: String! ngayTiepNhan: LocalDate! }
type TaiLieu { id: Int! loai: LoaiTaiLieu! tenFile: String! kichThuoc: Long! kieuNoiDung: String moTa: String duongDanTai: String! ngayTao: DateTime! }
type ChungChiCanhBao { chungChi: ChungChi! nhanVien: NhanVienTomTat! soNgayConLai: Int! daHetHan: Boolean! }
```

**Input sửa theo tab** (null = không đổi – §3.3 của [02](02-thiet-ke-nghiep-vu.md#33-cập-nhật-hồ-sơ-fr-nv-05-br-09)):
```graphql
input CapNhatNhanVienInput {
  id: Int! rowVersion: String!
  dinhDanh: DinhDanhNhanVienInput          nhanThan: NhanThanNhanVienInput
  giayTo: GiayToNhanVienInput              baoHiemThue: BaoHiemThueNhanVienInput
  lienHe: LienHeNhanVienInput              nganHang: NganHangNhanVienInput
  congViec: CongViecNhanVienInput          # chỉ nhận khi duocSuaTruongCongViec (BR-09)
}
input TaoNhanVienInput { dinhDanh: DinhDanhNhanVienInput! nhanThan: NhanThanNhanVienInput! giayTo: GiayToNhanVienInput
  baoHiemThue: BaoHiemThueNhanVienInput lienHe: LienHeNhanVienInput! nganHang: NganHangNhanVienInput
  congViec: CongViecNhanVienInput! trangThaiBanDau: TrangThaiNhanVien! lyDoKhoiTao: String! }
input CapNhatHoSoCuaToiInput { soDienThoai: String email: String diaChiTamTru: String lienHeKhanCapTen: String lienHeKhanCapSdt: String rowVersion: String! }
input TaiLenTaiLieuNhanVienInput { nhanVienId: Int! loai: LoaiTaiLieu! tep: Upload! moTa: String }
```

**Lọc & sắp xếp mở cho `danhSachNhanVien`:** `boPhanId`, `chucDanhId`, `capBacId`, `trangThai`, `nhomLaoDong`, `loaiHinhLamViec`, `ngayVaoLam`, `gioiTinh` · sort: `maNhanVien`, `hoTen` (theo `TenKhongDau`), `ngayVaoLam`, `boPhan.ten`. `timKiem` khớp `MaNhanVien`, `TenKhongDau`, `SoDienThoai`, `SoCCCD` (chỉ khi người xem không bị che CCCD).

**Che thông tin (D4)** – middleware trường `[CheTheoQuyen]` áp cho `soCCCD`, `maSoThue`, `maSoBHXH`, `soTaiKhoan`:
- Trả nguyên khi: `NHAN_VIEN.XEM` = toàn KS, **hoặc** `nhanVien.id == currentUser.NhanVienId`.
- Ngược lại: giữ 4 ký tự cuối, phần còn lại `•`; `daCheThongTinNhayCam = true`.

**Tải tệp:** `GET /tep/{loai}/{id}` (minimal API, `[Authorize]`) – `loai` ∈ `nhan-vien`, `ho-so-tuyen-dung`, `quyet-dinh`, `xuat`; kiểm tra quyền xem bản ghi chủ sở hữu theo phạm vi; header `Content-Disposition: attachment`, `X-Content-Type-Options: nosniff`. `duongDanTai` trong GraphQL là đường dẫn tương đối này.

## 6. Tài khoản & phân quyền (2.9)

```graphql
type Query {
  danhSachTaiKhoan(first: Int, after: String, where: TaiKhoanFilterInput, timKiem: String): TaiKhoanConnection @authorize(policy: "TAI_KHOAN.XEM")
  danhSachVaiTro: [VaiTroChiTiet!]!            @authorize(policy: "TAI_KHOAN.XEM")
  danhSachQuyen: [Quyen!]!                     @authorize(policy: "VAI_TRO.QUAN_LY")
  maTranQuyen(vaiTroId: Int!): [QuyenCuaVaiTro!]! @authorize(policy: "VAI_TRO.QUAN_LY")
  nhatKyDangNhap(first: Int, after: String, nguoiDungId: Int, tuNgay: LocalDate, denNgay: LocalDate, thanhCong: Boolean): NhatKyDangNhapConnection @authorize(policy: "TAI_KHOAN.XEM")
}
type Mutation {
  taoTaiKhoan, capNhatTaiKhoan, khoaTaiKhoan, moKhoaTaiKhoan, datLaiMatKhau, ganVaiTro    @authorize(policy: "TAI_KHOAN.QUAN_LY")
  taoVaiTro, capNhatVaiTro, xoaVaiTro (mới), capNhatQuyenVaiTro                         @authorize(policy: "VAI_TRO.QUAN_LY")
}
type TaiKhoan { id: Int! tenDangNhap: String! hoTen: String! email: String nhanVien: NhanVienTomTat vaiTro: [VaiTroChiTiet!]!
                dangHoatDong: Boolean! dangBiKhoaDenLuc: DateTime batBuocDoiMatKhau: Boolean! lanDangNhapCuoi: DateTime }
type KetQuaMatKhauTam { taiKhoan: TaiKhoan! matKhauTam: String! }      # ketQua của taoTaiKhoan, datLaiMatKhau – hiển thị một lần
type VaiTroChiTiet { id: Int! ma: String! tenHienThi: String! moTa: String laHeThong: Boolean! nhomGiaoDien: NhomGiaoDien! soTaiKhoan: Int! }
type QuyenCuaVaiTro { quyen: Quyen! duocCap: Boolean! phamVi: PhamViDuLieu khoaKhongGo: Boolean! }   # khoaKhongGo: quyền bảo vệ của Admin
input CapNhatQuyenVaiTroInput { vaiTroId: Int! quyen: [QuyenVaiTroInput!]! }   # danh sách đầy đủ sau khi sửa – service tính diff
input QuyenVaiTroInput { quyenId: Int! phamVi: PhamViDuLieu }
```

## 7. Quyết định nhân sự (2.5 + 2.10)

```graphql
type Query {
  danhSachQuyetDinh(first: Int, after: String, where: QuyetDinhFilterInput, order: [QuyetDinhSortInput!]): QuyetDinhConnection @authorize(policy: "QUYET_DINH.XEM")
  chiTietQuyetDinh(id: Int!): QuyetDinhNhanSu     @authorize(policy: "QUYET_DINH.XEM")
  quyetDinhCuaToi: [QuyetDinhNhanSu!]!             @authorize(policy: "QUYET_DINH.XEM")
  danhSachChucVu: [ChucVu!]!                       @authorize(policy: "TO_CHUC.XEM")
  nhiemKyChucVu(boPhanId: Int, nhanVienId: Int, dangMo: Boolean): [BoNhiemChucVu!]! @authorize(policy: "QUYET_DINH.XEM")
}
type Mutation {
  taoQuyetDinh, capNhatQuyetDinh, apDungQuyetDinh, huyQuyetDinh   @authorize(policy: "QUYET_DINH.QUAN_LY")
  dieuChuyenNhanVien, choNghiViec                                 @authorize(policy: "QUYET_DINH.QUAN_LY")   # tiện ích sinh QĐ Nhap (D2)
  kyQuyetDinh                                                     @authorize(policy: "QUYET_DINH.KY")
  taiLenBanScanQuyetDinh (mới)                                    @authorize(policy: "QUYET_DINH.QUAN_LY")
  taoChucVu, capNhatChucVu (mới)                                  @authorize(policy: "TO_CHUC.QUAN_LY")
}
input TaoQuyetDinhInput {
  loai: LoaiQuyetDinh! nhanVienId: Int! soQuyetDinh: String ngayHieuLuc: LocalDate! ngayHetHieuLuc: LocalDate noiDung: String
  boPhanMoiId: Int chucDanhMoiId: Int capBacMoiId: Int nhomLaoDongMoi: NhomLaoDong   # TiepNhan, DieuChuyen
  chucVuId: Int boPhanChucVuId: Int laKiemNhiem: Boolean                             # BoNhiem, MienNhiem
  ngayNghiViec: LocalDate lyDoNghiViecId: Int                                        # ThoiViec
  soTien: Decimal                                                                    # KhenThuong, KyLuat (lưu hồ sơ – M5 mới tính lương)
}
input KyQuyetDinhInput { id: Int! soQuyetDinh: String! ngayKy: LocalDate! nguoiKy: String! chucVuNguoiKy: String! rowVersion: String! }
```
- Loại `ThayDoiLuong` bị từ chối ở M2 với `LOAI_QUYET_DINH_CHUA_HO_TRO` (mở ở M3).
- Ràng buộc theo loại kiểm tra ở service (vd. `BoNhiem` bắt buộc `chucVuId`) → `THIEU_THONG_TIN_QUYET_DINH` kèm tên trường.

## 8. Tuyển dụng (2.11)

```graphql
type Query {
  danhSachPhieuNhuCauTuyenDung(first: Int, after: String, where: PhieuNhuCauFilterInput, order: [PhieuNhuCauSortInput!]): PhieuNhuCauTuyenDungConnection @authorize(policy: "TUYEN_DUNG.XEM")
  chiTietPhieuNhuCauTuyenDung(id: Int!): PhieuNhuCauTuyenDung                  @authorize(policy: "TUYEN_DUNG.XEM")
  danhSachHoSoTuyenDung(first: Int, after: String, phieuNhuCauId: Int, trangThai: [TrangThaiHoSoTuyenDung!], timKiem: String): HoSoTuyenDungConnection @authorize(policy: "TUYEN_DUNG.XEM")
  chiTietHoSoTuyenDung(id: Int!): HoSoTuyenDung                                @authorize   # TUYEN_DUNG.XEM hoặc là người phỏng vấn được phân công
  kiemTraTrungUngVien(soCCCD: String, soDienThoai: String, email: String, boQuaHoSoId: Int): KetQuaKiemTraTrung! @authorize(policy: "TUYEN_DUNG.QUAN_LY")
  lichPhongVanCuaToi(tuNgay: LocalDate, denNgay: LocalDate): [PhongVanUngVien!]! @authorize                    # (mới) người phỏng vấn
  baoCaoTuyenDung(tuNgay: LocalDate!, denNgay: LocalDate!): BaoCaoTuyenDung!   @authorize(policy: "TUYEN_DUNG.XEM")
}
type Mutation {
  # Phiếu nhu cầu
  taoPhieuNhuCauTuyenDung, capNhatPhieuNhuCauTuyenDung, guiPhieuNhuCauTuyenDung, huyPhieuNhuCauTuyenDung (mới) @authorize(policy: "TUYEN_DUNG.DE_XUAT")
  thamDinhPhieuNhuCauTuyenDung (dat | traLai | tuChoi), tamDungPhieuNhuCauTuyenDung (mới), moLaiPhieuNhuCauTuyenDung (mới), dongPhieuNhuCauTuyenDung @authorize(policy: "TUYEN_DUNG.QUAN_LY")
  duyetPhieuNhuCauTuyenDung, tuChoiPhieuNhuCauTuyenDung, traLaiPhieuNhuCauTuyenDung (mới)                      @authorize(policy: "TUYEN_DUNG.DUYET")
  # Hồ sơ, phỏng vấn
  taoHoSoTuyenDung, capNhatHoSoTuyenDung, chuyenTrangThaiHoSoTuyenDung, saoChepHoSoTuyenDung (mới),
  taiLenTepHoSoTuyenDung (mới), datLichPhongVan, huyLichPhongVan (mới), anDanhHoSoTuyenDung (mới)              @authorize(policy: "TUYEN_DUNG.QUAN_LY")
  ghiKetQuaPhongVan                                                                                            @authorize      # service kiểm tra người được phân công
  # Đề nghị & tiếp nhận
  taoDeNghiTuyenDung, guiDeNghiTuyenDung (mới), huyDeNghiTuyenDung (mới), ghiNhanPhanHoiDeNghi,
  capNhatThongTinNhanViec (mới), tiepNhanUngVien, huyTiepNhanUngVien                                          @authorize(policy: "TUYEN_DUNG.QUAN_LY")
  duyetDeNghiTuyenDung, traLaiDeNghiTuyenDung (mới)                                                            @authorize(policy: "TUYEN_DUNG.DUYET")
}
```

**Type chính**
```graphql
type PhieuNhuCauTuyenDung { id: Int! soPhieu: String! ngayLap: LocalDate! nguoiDeXuat: String! boPhan: BoPhan! chucDanh: ChucDanh! capBac: CapBac
  soLuong: Int! soDaTiepNhan: Int! loaiHinhLamViec: LoaiHinhLamViec! nhomLaoDong: NhomLaoDong! lyDo: LyDoTuyenDung!
  nhanVienThayThe: NhanVienTomTat thoiVuTuNgay: LocalDate thoiVuDenNgay: LocalDate moTaCongViec: String! trinhDoToiThieu: DanhMuc
  yeuCauKinhNghiem: String yeuCauNgoaiNgu: String yeuCauChungChi: String luongDuKienTu: Decimal luongDuKienDen: Decimal
  ngayCanCo: LocalDate! trangThai: TrangThaiPhieuNhuCau! hanhDongDuocPhep: [HanhDongTuyenDung!]!   # D10 – FE hiện nút theo đây
  thongTinThamDinh: ThongTinThamDinhPhieu lichSu: [LichSuXuLyTuyenDung!]! tienDo: TienDoTuyenDung! rowVersion: String! }
type HoSoTuyenDung { id: Int! maHoSo: String! phieuNhuCau: PhieuNhuCauTuyenDung! hoSoGocId: Int ngayNop: LocalDate! nguonUngTuyen: DanhMuc!
  nguoiGioiThieu: NhanVienTomTat luongMongMuon: Decimal ngayCoTheDiLam: LocalDate dongYXuLyDuLieu: Boolean!
  hoTen: String! gioiTinh: GioiTinh ngaySinh: LocalDate! noiSinhTinhThanh: TinhThanh noiSinhChiTiet: String queQuanTinhThanh: TinhThanh queQuanChiTiet: String
  quocTich: DanhMuc soDienThoai: String email: String diaChiLienHe: String trinhDoHocVan: DanhMuc chuyenNganh: String kinhNghiem: String ngoaiNgu: String
  thongTinNhanViec: ThongTinNhanViec                          # null với người phỏng vấn (không phải HR) – D4
  trangThai: TrangThaiHoSoTuyenDung! lyDoKhongTuyen: DanhMuc ghiChuKetQua: String ngayKetThuc: LocalDate daAnDanh: Boolean!
  chungChi: [HoSoTuyenDungChungChi!]! tep: [HoSoTuyenDungTep!]! phongVan: [PhongVanUngVien!]! deNghi: [DeNghiTuyenDung!]!
  nhanVien: NhanVienTomTat nhanVienCu: NhanVienTomTat truongConThieuDeTiepNhan: [String!]!   # FE hiển thị checklist trước khi bấm Tiếp nhận
  hanhDongDuocPhep: [HanhDongTuyenDung!]! lichSu: [LichSuXuLyTuyenDung!]! rowVersion: String! }
type PhongVanUngVien { id: Int! vong: Int! thoiGian: DateTime! hinhThuc: HinhThucPhongVan! diaDiem: String nguoiPhongVan: NhanVienTomTat!
  trangThai: TrangThaiPhongVan! ketQua: KetQuaPhongVan diemTrungBinh: Decimal nhanXet: String danhGia: [PhongVanDanhGia!]! laCuaToi: Boolean! }
type DeNghiTuyenDung { id: Int! lanDeNghi: Int! boPhan: BoPhan! chucDanh: ChucDanh! capBac: CapBac loaiHinhLamViec: LoaiHinhLamViec! nhomLaoDong: NhomLaoDong!
  luongThuViec: Decimal! luongChinhThuc: Decimal! soNgayThuViec: Int! ngayVaoLamDuKien: LocalDate! hanPhanHoi: LocalDate!
  canDuyet: Boolean! lyDoCanDuyet: String trangThai: TrangThaiDeNghi! ngayPhanHoi: DateTime }
type KetQuaKiemTraTrung { chan: Boolean! maLoiChan: String nhanVienTrung: [NhanVienTomTat!]! hoSoTrung: [HoSoTuyenDungTomTat!]! laTaiTuyen: Boolean! }
type KetQuaTiepNhan { nhanVien: NhanVien! quyetDinhTiepNhan: QuyetDinhNhanSu! laTaiTuyen: Boolean! taiKhoanCanMoLai: TaiKhoan goiYTaoTaiKhoan: Boolean! }
```

**Input chính**
```graphql
input TaoPhieuNhuCauTuyenDungInput { boPhanId: Int! chucDanhId: Int! capBacId: Int soLuong: Int! loaiHinhLamViec: LoaiHinhLamViec! nhomLaoDong: NhomLaoDong!
  lyDo: LyDoTuyenDung! nhanVienThayTheId: Int thoiVuTuNgay: LocalDate thoiVuDenNgay: LocalDate moTaCongViec: String! trinhDoToiThieuId: Int
  yeuCauKinhNghiem: String yeuCauNgoaiNgu: String yeuCauChungChi: String luongDuKienTu: Decimal luongDuKienDen: Decimal ngayCanCo: LocalDate! }
input ThamDinhPhieuNhuCauTuyenDungInput { id: Int! ketQua: KetQuaThamDinh! yKien: String rowVersion: String! }   # KetQuaThamDinh: DAT | TRA_LAI | TU_CHOI
input ChuyenTrangThaiHoSoTuyenDungInput { id: Int! trangThaiMoi: TrangThaiHoSoTuyenDung! lyDoKhongTuyenId: Int ghiChu: String rowVersion: String! }
input GhiKetQuaPhongVanInput { phongVanId: Int! ketQua: KetQuaPhongVan! danhGia: [DiemTieuChiInput!]! nhanXet: String }
input TaoDeNghiTuyenDungInput { hoSoTuyenDungId: Int! boPhanId: Int! chucDanhId: Int! capBacId: Int loaiHinhLamViec: LoaiHinhLamViec! nhomLaoDong: NhomLaoDong!
  luongThuViec: Decimal! luongChinhThuc: Decimal! soNgayThuViec: Int! ngayVaoLamDuKien: LocalDate! hanPhanHoi: LocalDate! ghiChu: String }
input TiepNhanUngVienInput { hoSoTuyenDungId: Int! boPhanId: Int! chucDanhId: Int! capBacId: Int quanLyTrucTiepId: Int ngayVaoLam: LocalDate!
  loaiHinhLamViec: LoaiHinhLamViec! nhomLaoDong: NhomLaoDong! rowVersionHoSo: String! rowVersionPhieu: String! }
```

## 9. Dashboard (2.8)
Không đổi hợp đồng `tongQuanDashboard` (Module 0); chỉ đổi dữ liệu: `kpiNhanSu.daTrienKhai = true`, `canhBaoHopDong` thêm mục loại `CHUNG_CHI_SAP_HET_HAN`, `hangChoDuyet` thêm loại `QUYET_DINH_CHO_KY`, `PHIEU_NHU_CAU_CHO_THAM_DINH`, `PHIEU_NHU_CAU_CHO_DUYET`, `DE_NGHI_TUYEN_DUNG_CHO_DUYET` *(giá trị enum mới của loại mục hàng chờ)*. FE: `npm run codegen` sau khi xuất schema.

## 10. Bảng mã lỗi

| Nhóm | Mã | Thông điệp hiển thị (FE `utils/loi.ts`) |
|---|---|---|
| Chung | `KHONG_DU_QUYEN` | Bạn không có quyền với dữ liệu này. |
| | `DU_LIEU_DA_THAY_DOI` | Dữ liệu vừa được người khác cập nhật. Vui lòng tải lại. |
| | `KHOANG_NGAY_KHONG_HOP_LE` | Ngày kết thúc phải sau ngày bắt đầu. |
| | `DANH_MUC_SAI_LOAI` | Giá trị danh mục không hợp lệ. |
| | `CHUYEN_TRANG_THAI_KHONG_HOP_LE` | Thao tác không thực hiện được ở trạng thái hiện tại. |
| | `THIEU_Y_KIEN` | Vui lòng nhập ý kiến / lý do. |
| | `DU_LIEU_KHONG_HOP_LE` | Giữ `message` backend – nêu đúng trường sai (thiếu, quá dài, âm…). *Bổ sung 2A.* |
| Danh mục | `LOAI_DANH_MUC_KHONG_CHO_THEM`, `MA_DANH_MUC_DA_TON_TAI`, `TINH_THANH_THIEU_DON_VI_SAP_NHAP` | Loại danh mục này không cho thêm mục. · Mã đã tồn tại trong danh mục. · Chọn đơn vị hành chính tiếp nhận sau sáp nhập. |
| | *Bổ sung 2A:* `LOAI_DANH_MUC_KHONG_TON_TAI`, `DANH_MUC_KHONG_TON_TAI`, `MA_TINH_THANH_DA_TON_TAI`, `TINH_THANH_KHONG_TON_TAI` | Loại danh mục không tồn tại. · Mục danh mục không tồn tại hoặc đã bị xóa. · Mã tỉnh thành đã tồn tại. · Tỉnh thành không tồn tại. |
| Tổ chức | `MA_BO_PHAN_DA_TON_TAI`, `BO_PHAN_VONG_LAP`, `BO_PHAN_CHA_NGUNG`, `BO_PHAN_CON_NHAN_VIEN`, `BO_PHAN_CON_BO_PHAN_CON`, `CHUC_DANH_KHONG_THUOC_BO_PHAN`, `KHUNG_LUONG_KHONG_HOP_LE`, `BAC_DA_TON_TAI` | Mã bộ phận đã tồn tại. · Không thể chọn bộ phận con làm bộ phận cha. · Bộ phận cha đã ngừng hoạt động. · Bộ phận còn nhân viên đang làm. · Bộ phận còn bộ phận con đang hoạt động. · Chức danh không thuộc bộ phận đã chọn. · Lương tối thiểu phải ≤ lương tối đa. · Bậc đã tồn tại. |
| | *Bổ sung 2A:* `BO_PHAN_KHONG_TON_TAI`, `BO_PHAN_DA_NGUNG`, `MA_CHUC_DANH_DA_TON_TAI`, `CHUC_DANH_KHONG_TON_TAI`, `MA_CAP_BAC_DA_TON_TAI`, `CAP_BAC_KHONG_TON_TAI` | Bộ phận không tồn tại. · Bộ phận đã ngừng hoạt động. · Mã chức danh đã tồn tại. · Chức danh không tồn tại. · Mã cấp bậc đã tồn tại. · Cấp bậc không tồn tại. |
| Nhân viên | `CCCD_DA_TON_TAI`, `MA_SO_THUE_DA_TON_TAI`, `MA_SO_BHXH_DA_TON_TAI`, `CHUA_DU_TUOI_LAO_DONG`, `NOI_SINH_BAT_BUOC`, `TRUONG_CONG_VIEC_DOI_QUA_QUYET_DINH`, `TRUONG_KHONG_DUOC_TU_SUA`, `NGUOI_PHU_THUOC_DA_DANG_KY` | Số CCCD đã thuộc nhân viên khác. · … · Người lao động phải đủ 15 tuổi. · Chọn tỉnh/thành nơi sinh. · Đổi bộ phận/chức danh cần lập quyết định điều chuyển. · Bạn không thể tự sửa thông tin này – liên hệ phòng Nhân sự. · Người phụ thuộc đã đăng ký thuế – chỉ có thể kết thúc giảm trừ. |
| | *Bổ sung 2B:* `CHUA_LIEN_KET_HO_SO` | Tài khoản chưa liên kết hồ sơ nhân viên – liên hệ phòng Nhân sự. (`capNhatHoSoCuaToi`) |
| Tệp | `TEP_SAI_DINH_DANG`, `TEP_VUOT_DUNG_LUONG`, `TEP_KHONG_TON_TAI` | Định dạng tệp không được hỗ trợ. · Tệp vượt dung lượng cho phép. · Tệp không tồn tại hoặc đã bị xóa. |
| Tài khoản | `TEN_DANG_NHAP_DA_TON_TAI`, `NHAN_VIEN_DA_CO_TAI_KHOAN`, `NHAN_VIEN_DA_NGHI_VIEC`, `KHONG_THE_TU_KHOA`, `KHONG_THE_GO_QUYEN_QUAN_TRI`, `VAI_TRO_HE_THONG_KHONG_XOA_DUOC`, `PHAM_VI_KHONG_HOP_LE`, `VAI_TRO_DANG_DUOC_GAN` | Tên đăng nhập đã được sử dụng. · Nhân viên này đã có tài khoản khác. · Nhân viên đã nghỉ việc – không thể liên kết hoặc mở khóa tài khoản. · Bạn không thể tự khóa tài khoản của mình. · Không thể gỡ quyền quản trị cuối cùng của hệ thống. · Vai trò hệ thống không thể xóa. · Phạm vi dữ liệu không hợp lệ với quyền này. · Vai trò đang được gán cho tài khoản – hãy gỡ trước khi xóa. |
| | *Bổ sung 2C:* `MA_VAI_TRO_DA_TON_TAI`, `TAI_KHOAN_KHONG_TON_TAI`, `VAI_TRO_KHONG_TON_TAI` | Mã vai trò đã tồn tại. · Tài khoản không tồn tại hoặc đã bị xóa. · Vai trò không tồn tại hoặc đã bị xóa. |
| Quyết định | `SO_QUYET_DINH_DA_TON_TAI`, `QUYET_DINH_CHUA_KY`, `QUYET_DINH_CHUA_DEN_HIEU_LUC`, `TRUNG_NHIEM_KY_CHUC_VU`, `TBP_KHONG_THUOC_BO_PHAN`, `DA_CO_QUYET_DINH_CHO_XU_LY`, `THIEU_THONG_TIN_QUYET_DINH`, `LOAI_QUYET_DINH_CHUA_HO_TRO` | … |
| Tuyển dụng | `PHIEU_NHU_CAU_KHONG_DANG_TUYEN`, `PHIEU_NHU_CAU_DA_DU_SO_LUONG`, `CHUA_DONG_Y_XU_LY_DU_LIEU`, `UNG_VIEN_DANG_LA_NHAN_VIEN`, `KHONG_PHAI_NGUOI_PHONG_VAN`, `THU_VIEC_VUOT_THOI_HAN`, `LUONG_THU_VIEC_DUOI_85`, `LUONG_DE_NGHI_CAN_DUYET`, `DA_CO_DE_NGHI_DANG_MO`, `THIEU_THONG_TIN_TIEP_NHAN`, `KHONG_THE_HUY_TIEP_NHAN`, `HO_SO_DA_KHOA` | Phiếu nhu cầu không ở trạng thái đang tuyển. · Phiếu đã tuyển đủ số lượng. · Cần ứng viên đồng ý xử lý dữ liệu cá nhân. · Ứng viên đang là nhân viên của khách sạn. · Bạn không phải người phỏng vấn được phân công. · Thời gian thử việc vượt mức cho phép của chức danh. · Lương thử việc phải ≥ 85% lương chính thức. · Đề nghị cần GM duyệt trước khi gửi. · Hồ sơ đã có đề nghị đang xử lý. · Còn thiếu thông tin để tiếp nhận: {danh sách}. · Không thể hủy tiếp nhận – quyết định đã áp dụng. · Hồ sơ đã tiếp nhận, không sửa được. |

## 11. Sai khác khi cài đặt đợt 2B (2026-12-18)

| Chủ đề | Thiết kế | Cài đặt |
|---|---|---|
| `xuatDanhSachNhanVien` | `where: NhanVienFilterInput` | Tham số lọc tường minh: `timKiem, boPhanId, gomBoPhanCon, trangThai: [TrangThaiNhanVien!], nhomLaoDong, chucDanhId, loaiHinhLamViec` – service xuất dùng LINQ thuần, không phụ thuộc middleware filtering. |
| Type `NhanVien` | Chỉ object quan hệ | Bind entity, thêm trường Id thô (`boPhanId`, `chucDanhId`, `capBacId`, `quocTichId`…) để FE điền form không cần map ngược; `queQuan` đặt tên `queQuanChiTiet`. `chucVuHienTai`, `nguonTuyenDung` hoãn sang 2D/2E. |
| Phạm vi (D3) | `LocTheoPhamVi(IQueryable…)` đồng bộ | `IPhamViDuLieuService.LocTheoPhamViAsync` (cần đọc cây bộ phận). |
| Che trường (D4) – ghi | Không nêu | Phạm vi < toàn KS gửi tab `giayTo`/`baoHiemThue`/`nganHang` (`capNhatNhanVien`) hoặc `capNhatNguoiPhuThuoc` ⇒ `KHONG_DU_QUYEN` (tránh ghi đè bằng chuỗi đã che). |
| Tải tài liệu không tồn tại | 404 | Chỉ phạm vi toàn KS nhận 404; còn lại 403 (không lộ sự tồn tại). |
| Scalar `Upload` | – | FE codegen map `Upload` → `File`; request multipart cần header `GraphQL-preflight: 1` (createUploadLink đã gửi). |

> `THIEU_THONG_TIN_TIEP_NHAN` và `THIEU_THONG_TIN_QUYET_DINH`: `message` liệt kê tên trường hiển thị; FE dùng thêm `truongConThieuDeTiepNhan` để đánh dấu ô.

## 12. Sai khác khi cài đặt đợt 2C (2026-12-18)

| Chủ đề | Thiết kế | Cài đặt |
|---|---|---|
| `danhSachTaiKhoan` | `where: TaiKhoanFilterInput`, `timKiem` | Tham số lọc tường minh `timKiem, vaiTroId, dangHoatDong` (service LINQ thuần trên `UserManager.Users`). Cursor 25/≤100. Lưu ý chi phí: `first > ~48` kèm `vaiTro` + `nhanVien` vượt ngưỡng 1000 của HotChocolate. |
| Query chi tiết | – | Thêm `chiTietTaiKhoan(id: Int!): TaiKhoan!` (`TAI_KHOAN.XEM`). |
| Type `TaiKhoan` | `vaiTro: [VaiTroChiTiet!]!` | `vaiTro: [VaiTroTomTat!]!` (`id ma tenHienThi`, DataLoader); thêm `nhanVienId`, `ngayTao`, `ghiChu`, `rowVersion` (= `ConcurrencyStamp`). `dangBiKhoaDenLuc` tính tại resolver – chỉ khác null khi lockout (sai mật khẩu) còn hiệu lực. |
| `ganVaiTro` | Hiệu lực ở lần làm mới phiên kế tiếp | **Hiệu lực ngay**: đổi `SecurityStamp` ⇒ access token cũ 401, client tự refresh nhận vai trò mới. Ma trận quyền (`capNhatQuyenVaiTro`) vẫn theo lần làm mới kế tiếp (≤ 15 phút) như thiết kế. |
| Thu hồi phiên (NK-03) | Chưa chốt | Claim `ss` trong JWT + `OnTokenValidated` kiểm `DangHoatDong` & stamp (cache 30 s/instance). |
| `xoaVaiTro` | – | `ketQua: Int` (id đã xóa); xóa cứng dòng ma trận của vai trò. |
| Scalar `Long` | – | `NhatKyDangNhap.id: Long!`; FE codegen map `Long` → `number`. |

## 13. Sai khác khi cài đặt đợt 2D (2026-12-18)

| Chủ đề | Thiết kế | Cài đặt |
|---|---|---|
| Tên type | `QuyetDinhNhanSu` | `QuyetDinh` (DTO `QuyetDinhDto`); nhiệm kỳ `BoNhiemChucVu`. |
| `danhSachQuyetDinh` | `where/order` | Lọc tường minh `timKiem, loai, trangThai, nhanVienId, tuNgay, denNgay`; luôn sắp ngày hiệu lực giảm dần. Thêm `soLuongQuyetDinh` (đếm theo trạng thái cho tab). |
| Thôi việc | `ngayNghiViec` trong `TaoQuyetDinhInput` | Ngày nghỉ = `ngayHieuLuc`; `choNghiViec(ngayNghiViec)` ánh xạ vào đó. |
| Bổ nhiệm / miễn nhiệm | `boPhanChucVuId` | Lưu ở cột `BoPhanMoiId`; type trả riêng `boPhanChucVuId` / `boPhanChucVu`. |
| `apDungQuyetDinh` | `id` | `id, rowVersion`. |
| Type `QuyetDinh` | – | Thêm `hanhDongDuocPhep: [HanhDongQuyetDinh!]!`, `giaTriCu: GiaTriCongTac`, `goiYGanVaiTro: GoiYGanVaiTro` (chỉ khi có `TAI_KHOAN.QUAN_LY`), `banScanUrl`, `loiApDung`, `lyDoHuy`. |
| Chức vụ | `taoChucVu, capNhatChucVu` | Thêm `ngungChucVu(id, ngung)`; `ChucVu.rowVersion`. |
| `NhanVien` | `chucVuHienTai` | `chucVuHienTai: BoNhiemChucVu` (chức vụ chính ưu tiên). |
| Mã lỗi mới | – | `QUYET_DINH_KHONG_TON_TAI`, `NHAN_VIEN_DA_NGHI_VIEC` (dùng lại), `KHONG_GIU_CHUC_VU`, `CHUC_VU_KHONG_TON_TAI`, `MA_CHUC_VU_DA_TON_TAI`. |

## 14. Sai khác khi cài đặt đợt 2E – backend (2026-12-21)

| Chủ đề | Thiết kế | Cài đặt |
|---|---|---|
| `danhSachPhieuNhuCauTuyenDung` | `where/order` | Lọc tường minh `timKiem, trangThai, boPhanId, canToiXuLy`; ngày lập giảm dần. Thêm `soLuongPhieuNhuCauTuyenDung { canToiXuLy theoTrangThai }`, `phieuNhuCauDangTuyen` (ô chọn khi lập / sao chép hồ sơ). |
| `danhSachHoSoTuyenDung` | `first/after` + lọc | Như thiết kế; trang mặc định 50 (kanban), tối đa 200. |
| Phiếu – `nguoiDeXuat` | `String!` | Họ tên người dùng qua DataLoader `TenNguoiDungTheoId` (`ITenNguoiDungService`). |
| Phiếu – `tienDo` | `TienDoTuyenDung!` | Từ `vw_TienDoTuyenDung` + `soHoSoDangMo` (FE cảnh báo khi đóng / hủy phiếu còn hồ sơ mở). |
| `LichSuXuLyTuyenDung` | – | `trangThaiTruoc/trangThaiSau: Int` (giá trị enum), `deNghiTuyenDungId` ⇒ dòng của đề nghị (`TrangThaiDeNghi`), `nguoiThucHien: String`. Lịch sử hồ sơ gộp cả đề nghị. |
| Gửi phiếu | Phiếu HR lập bỏ qua thẩm định | Người **gửi** có `TUYEN_DUNG.QUAN_LY` ⇒ thẳng `CHO_DUYET` (nội bộ: hành động `GUI_DUYET`; `hanhDongDuocPhep` chỉ trả `GUI`). Luồng duyệt cô lập ở `IQuyTrinhDuyetTuyenDung` (§11.2 #9). |
| `HanhDongTuyenDung` | 15 giá trị | Thêm `CAP_NHAT`, `GHI_NHAN_PHAN_HOI`, `DAT_LICH_PHONG_VAN`, `TAO_DE_NGHI`, `GUI_DUYET`. |
| Hồ sơ – mutation **thêm** | – | `xoaTepHoSoTuyenDung(id)` (xóa mềm); `chungChi: [ChungChiUngVienInput!]` trong input tạo / sửa hồ sơ (null = giữ, danh sách = thay cả tập); `soCCCD` nhận ngay khi lập (kiểm trùng BR-22). |
| Hồ sơ – trường **thêm** | – | `chuyenSangDuoc: [TrangThaiHoSoTuyenDung!]!` (cột kanban được thả), `nhanVienCu` (gợi ý tái tuyển), `tep[].duongDanTai` (`/tep/ho-so-tuyen-dung/{id}`), `deNghi`, `lichSu`. |
| `thongTinNhanViec` | null với người phỏng vấn | null với **mọi người không có `TUYEN_DUNG.QUAN_LY`** (gồm TBP). `truongConThieuDeTiepNhan` cũng rỗng với họ. |
| `truongConThieuDeTiepNhan` | Tên trường | **Mã trường** (`DE_NGHI_DONG_Y, GIOI_TINH, QUOC_TICH, NOI_SINH, SO_CCCD, NGAY_CAP_CCCD, NOI_CAP_CCCD, DAN_TOC, DIA_CHI_THUONG_TRU`) – FE dịch (CLAUDE.md quy tắc 7). `message` của `THIEU_THONG_TIN_TIEP_NHAN` cũng liệt kê mã. Yêu cầu giấy khám SK cho khối Bếp / F&B (01 §5.3) **hoãn** – backlog (quyết định 2026-12-21). |
| `DeNghiTuyenDung.lyDoCanDuyet` | `String` | `[String!]!` mã `NGOAI_KHUNG_CAP_BAC`, `VUOT_LUONG_DU_KIEN`. Thêm `capNhatDeNghiTuyenDung` (nháp / bị GM trả lại), query `deNghiTuyenDungChoDuyet` (GM). |
| `LUONG_DE_NGHI_CAN_DUYET` | Gửi khi chưa duyệt | `guiDeNghiTuyenDung` tự sang `CHO_DUYET` khi `canDuyet` (02 §8.3); mã lỗi trả khi **ghi nhận phản hồi** lúc đề nghị còn chờ GM duyệt. |
| Đề nghị lại | `LanDeNghi` mới | Cho phép khi hồ sơ đang `DE_NGHI` và đề nghị trước đã hủy (máy trạng thái `(DeNghi, TaoDeNghi) → DeNghi`). |
| `KetQuaTiepNhan` | `nhanVien: NhanVien!`, `taiKhoanCanMoLai: TaiKhoan` | `nhanVienId`, `nhanVien: NhanVienTomTat!`, `quyetDinhTiepNhanId`, `quyetDinhTiepNhan: QuyetDinh!`, `taiKhoanCanMoLaiId: Int` (FE mở trang tài khoản). |
| `huyTiepNhanUngVien` | `hoSoId, lyDo` | Thêm `rowVersion`; trả `HoSoTuyenDung`. NV đã có tài khoản ⇒ khóa + gỡ liên kết trong cùng transaction. |
| `anDanhHoSoTuyenDung` | Hồ sơ chưa `DaTiepNhan` | Chỉ hồ sơ `KHONG_TUYEN` (HR loại trước, lý do *Ứng viên rút hồ sơ*). |
| `NhanVien.nguonTuyenDung` | Hoãn từ 2B | `NguonTuyenDungNhanVien { hoSoTuyenDungId maHoSo nguonUngTuyen phieuNhuCauTuyenDungId soPhieu }`. |
| `baoCaoTuyenDung` | – | `{ phieuDangTuyen { soConThieu … } pheu { soMoi … } thoiGianTuyenTrungBinhNgay theoNguon { nguonUngTuyen soHoSo soTiepNhan } }`; phễu / nguồn theo hồ sơ nộp trong khoảng, thời gian tuyển theo hồ sơ tiếp nhận trong khoảng. |
| `LoaiYeuCauDuyet` | 4 giá trị mới | Thêm `QUYET_DINH_CHO_KY, PHIEU_NHU_CAU_CHO_THAM_DINH, PHIEU_NHU_CAU_CHO_DUYET, DE_NGHI_TUYEN_DUNG_CHO_DUYET`; `TUYEN_DUNG.QUAN_LY/DUYET` bật chế độ *Cần tôi duyệt*. Dữ liệu hàng chờ thật ở **B2F.1**. |
| Mã lỗi mới | – | `PHIEU_NHU_CAU_KHONG_TON_TAI`, `HO_SO_TUYEN_DUNG_KHONG_TON_TAI`, `DE_NGHI_TUYEN_DUNG_KHONG_TON_TAI`, `PHONG_VAN_KHONG_TON_TAI`, `TRUNG_LICH_PHONG_VAN`, `DANH_MUC_HE_THONG` (ngừng / đổi mã mục hệ thống `GIOI_THIEU_NOI_BO`, `TU_CHOI_DE_NGHI`, `KHONG_DEN_NHAN_VIEC`). |
