# 04 – Thiết kế API – Module 3

> Đầu vào: [02](02-thiet-ke-nghiep-vu.md), [03](03-thiet-ke-csdl.md) · Quy ước kế thừa M2: mutation convention `[UseMutationConvention(PayloadFieldName = "ketQua")]` + `[Error<LoiNghiepVu>]` (payload `{ ketQua, loi { __typename ... on LoiNghiepVu { ma message } } }` – sửa 2026-12-23 theo code M2; bản trước ghi nhầm `errors { ma thongDiep truong }`), input bỏ hậu tố `Lenh/Dto` → `…Input`, cursor paging, DataLoader cho quan hệ, `rowVersion: String!` cho mọi lệnh sửa trạng thái, ngày `LocalDate` (`Date`), tiền `Decimal`. Bộ lọc danh sách dùng **tham số rời** như `danhSachQuyetDinh` (không dùng `…BoLocInput`). Chi tiết hợp đồng API đợt 3B (đã duyệt 2026-12-23): [analyze/](analyze/README.md).

## 1. Kiểu chính

```graphql
enum TrangThaiHopDong { NHAP HIEU_LUC HET_HAN CHAM_DUT CHO_DUYET CHO_KY DA_KY DA_HUY }
enum HanhDongHopDong { CAP_NHAT TRINH_DUYET DUYET TRA_LAI THU_HOI IN_TRINH_KY XAC_NHAN_DA_KY KICH_HOAT CHAM_DUT HET_HAN HUY TAI_KY }
enum NguonTaoHopDong { THU_CONG TUYEN_DUNG QUYET_DINH NHAP_LIEU TAI_KY }
enum LoaiVanBan { HOP_DONG PHU_LUC }
enum DinhDangIn { DOCX PDF }

type HopDong {
  id: Int!
  soHopDong: String!
  nhanVien: NhanVienTomTat!      # DataLoader INhanVienTomTatTheoIdDataLoader (kiểu tóm tắt)
  loai: LoaiHopDong!
  trangThai: TrangThaiHopDong!
  nguonTao: NguonTaoHopDong!
  ngayKy: Date!                  # dự kiến < DA_KY, thực tế từ DA_KY
  ngayHieuLuc: Date!
  ngayHetHan: Date
  chucDanh: ChucDanh!
  boPhan: BoPhan!
  hinhThucTraLuong: HinhThucTraLuong!
  anLuong: Boolean!              # true khi không có HOP_DONG.XEM_LUONG
  luongCoBan: Decimal            # null khi anLuong
  luongHieuQua: Decimal          # (2026-12-23) mức chuẩn hệ số 1.0; null khi anLuong
  luongThoaThuan: Decimal        # = luongCoBan + luongHieuQua (tính); null khi anLuong
  luongDongBaoHiem: Decimal
  luongChinhThucDuKien: Decimal  # lương thỏa thuận chính thức dự kiến (HĐ thử việc)
  phuCap: [HopDongPhuCap!]!      # rỗng khi anLuong
  diaDiemLamViec: String
  thoiGioLamViec: String
  hopDongTruoc: HopDong
  soLanXacDinhThoiHanLienTiep: Int!
  nguoiDuyet: NguoiDungTomTat
  ngayDuyet: DateTime
  lyDoTraLai: String
  lyDoHuy: String
  ngayChamDut: Date
  lyDoChamDutLoai: LyDoChamDutHopDong
  lyDoChamDut: String
  quyetDinhChamDutId: Int       # v0.10 – QĐ thôi việc gây chấm dứt (null khi chấm dứt thủ công)
  nguoiKyDaiDien: NguoiKyDaiDien # 3C
  banScan: TaiLieu               # 3C – TẠM HOÃN (scan, 2026-12-23); thực tế có ngayXacNhanKy, lichSuInDaKyId
  phuLuc: [PhuLucHopDong!]!      # 3D – không khai báo ở 3B
  lichSuIn: [LichSuInVanBan!]!   # 3C – không khai báo ở 3B
  lichSuXuLy: [LichSuXuLyHopDong!]!
  hanhDongDuocPhep: [HanhDongHopDong!]!  # chỉ các hành động đã có API ở đợt hiện tại; v0.10: thêm `CHAM_DUT` cho HĐ `HIEU_LUC` (quyền quản lý)
  ghiChu: String
  rowVersion: String!
}

type PhuLucHopDong {
  id: Int!  soPhuLuc: String!  hopDong: HopDong!  trangThai: TrangThaiHopDong!  nguonTao: NguonTaoHopDong!
  ngayKy: Date!  ngayHieuLuc: Date!
  luongCoBanMoi: Decimal  luongHieuQuaMoi: Decimal  luongDongBaoHiemMoi: Decimal  chucDanhMoi: ChucDanh
  phuCapDeXuat: [PhuCapDeXuat!]!             # v0.9: PhuCapDeXuat { loaiPhuCap, soTienMoi, tyLeMoi, mucDangApDung }; + anLuong: Boolean!, ngayXacNhanKy, lichSuInDaKyId; chucDanhMoi chỉ khi nguonTao = QUYET_DINH
  apDungTruoc: LuongApDung        # để so sánh cũ → mới
  quyetDinh: QuyetDinhNhanSu  noiDung: String
  # banScan – tạm hoãn (2026-12-23)
  banScan: TaiLieu  lichSuIn: [LichSuInVanBan!]!  lichSuXuLy: [LichSuXuLyHopDong!]!
  hanhDongDuocPhep: [HanhDongHopDong!]!  rowVersion: String!
}

type LuongApDung {
  ngay: Date!
  hopDong: HopDong!
  phuLucNguon: PhuLucHopDong     # null = mức gốc HĐ
  luongCoBan: Decimal!
  luongHieuQua: Decimal!
  luongThoaThuan: Decimal!
  luongDongBaoHiem: Decimal!
  hinhThucTraLuong: HinhThucTraLuong!
  chucDanh: ChucDanh!
  phuCap: [PhuCapApDung!]!       # loaiPhuCap, soTien, tyLe (v0.9 – đúng một khác null), chiuThue, tinhBaoHiem, cachTinh, tuNgay, nguon: PhuLucHopDong
}

type DoanLuongApDung { tuNgay: Date!  denNgay: Date!  luong: LuongApDung! }

type GoiYHopDong {
  loaiGoiY: LoaiHopDong!
  loaiBiKhoa: [LoaiHopDong!]!
  lyDo: [String!]!               # mã W6001…
  hopDongHienHanh: HopDong
  soLanXacDinhThoiHanLienTiep: Int!
  ngayHieuLucGoiY: Date!
  ngayHetHanGoiY: Date
  soNgayThuViecToiDa: Int!
  chucDanhId: Int!               # mặc định từ hồ sơ NV
  boPhanId: Int!
  luongToiThieuVung: Decimal!    # mức tháng
  mucGioToiThieuVung: Decimal!   # mức giờ – kiểm HĐ TheoGio
  luongCoBanGoiY: Decimal        # 3B: chép từ HĐ hiện hành (null khi chưa có HĐ)
  luongHieuQuaGoiY: Decimal
  luongDongBaoHiemGoiY: Decimal
  phuCapGoiY: [PhuCapGoiY!]!     # { loaiPhuCapId, soTien }
  luongHienApDung: LuongApDung   # 3D – thay cho các trường *GoiY khi có phụ lục
}

type KetQuaLuuHopDong { hopDong: HopDong!  canhBao: [String!]! }   # canhBao: mã BE cảnh báo, vd LUONG_DONG_BH_VUOT_LUONG_CO_BAN
type SoLuongHopDongTheoTrangThai { trangThai: TrangThaiHopDong!  soLuong: Int! }
type DemHopDong { theoTrangThai: [SoLuongHopDongTheoTrangThai!]!  sapHetHan: Int! }

type MauVanBan {
  id: Int!  ten: String!  loaiVanBan: LoaiVanBan!  loaiHopDong: LoaiHopDong
  laMacDinh: Boolean!  dangHoatDong: Boolean!  phienBanHienTai: Int!
  phienBan: [MauVanBanPhienBan!]!  soLanDaIn: Int!  ghiChu: String  rowVersion: String!
}
type MauVanBanPhienBan { id: Int! phienBan: Int! tenFile: String! kichThuoc: Long! ngayTao: DateTime! nguoiTao: String
  truongHopLe: [String!]! truongKhongNhanDien: [String!]! ghiChuThayDoi: String }

type NguoiKyDaiDien { id: Int! hoTen: String! chucVu: String! nhanVien: NhanVien laDaiDienPhapLuat: Boolean!
  soGiayUyQuyen: String ngayUyQuyen: Date hieuLucTu: Date! hieuLucDen: Date laMacDinh: Boolean! dangHoatDong: Boolean! rowVersion: String! }

type LichSuInVanBan { id: Int! lanIn: Int! maTraCuu: String! dinhDang: DinhDangIn! mau: MauVanBan! phienBan: Int!
  nguoiKy: NguoiKyDaiDien! nguoiIn: String! thoiDiemIn: DateTime! conHieuLuc: Boolean! daDuocXacNhanKy: Boolean! }

type TruongTron { ma: String! nhom: String! moTa: String! viDu: String! batBuoc: Boolean! laVongLap: Boolean! dinhDangHoTro: [String!]! }

type KetQuaInVanBan { lichSuIn: LichSuInVanBan  maTaiTep: String!  tenFile: String!  canhBao: [String!]! }  # lichSuIn null khi xem trước
# Thực tế 3C (2026-12-23): type KetQuaInVanBan { lichSuIn: LichSuInVanBan!  duongDanTai: String!  tenFile: String!  canhBao: [String!]! } – thay maTaiTep bằng duongDanTai = link tải một lần `/tep/xuat/{id}` (10 phút, chỉ người in – Q-3C-03)
```

## 2. Query

| Query | Tham số | Quyền | Ghi chú |
|---|---|---|---|
| `danhSachHopDong` | tham số rời `timKiem?`, `trangThai: [TrangThaiHopDong!]?`, `loai: [LoaiHopDong!]?`, `boPhanId?`, `nhanVienId?`, `sapHetHanTrongNgay?`, cursor | `HOP_DONG.XEM` (phạm vi theo **bộ phận hiện tại** của NV; TBP không thấy `NHAP`/`CHO_DUYET`) | `[UsePaging(IncludeTotalCount, 25/100)]`; sắp `NgayHieuLuc` ↓, `Id` ↓ |
| `demHopDongTheoTrangThai` | như trên trừ `trangThai` | như trên | Trả `DemHopDong` (badge tab + `sapHetHan`) |
| `chiTietHopDong` | `id` | `HOP_DONG.XEM` (phạm vi) hoặc chính NV (trừ `NHAP/CHO_DUYET/DA_HUY`) | Drawer tóm tắt dùng chung query này với fragment nhỏ (đã bỏ `tomTatHopDong` – 2026-12-23) |
| `hopDongCuaNhanVien` | `nhanVienId` | `HOP_DONG.XEM` | Tab hồ sơ NV |
| `hopDongCuaToi` | – | `HOP_DONG.XEM` (phạm vi cá nhân) | FR-CN-01 – trừ `NHAP/CHO_DUYET/DA_HUY` |
| `goiYHopDong` | `nhanVienId`, `hopDongTruocId?` | `HOP_DONG.QUAN_LY` | Mở form lập / tái ký |
| `chiTietPhuLuc` | `id` | như HĐ | Ẩn lương (`anLuong`) như HĐ; `apDungTruoc` = lương áp dụng ngày liền trước ngày hiệu lực phụ lục (v0.9) |
| `thongTinInPhuLuc` *(v0.9)* | `phuLucId`, `mauVanBanId?`, `nguoiKyDaiDienId?` | `HOP_DONG.QUAN_LY` | Như `thongTinIn` của HĐ, mẫu loại `PHU_LUC` – API riêng để giữ tương thích FE 3C |
| `luongApDungTheoNgay` | `nhanVienId`, `ngay` | `HOP_DONG.XEM_LUONG` (phạm vi) / chính NV | FR-LG-01 – trả `LuongApDung` **nullable** (null khi ngày không thuộc HĐ nào); người khác thiếu quyền ⇒ `KHONG_DU_QUYEN` (không trả null) |
| `luongApDungTheoKhoang` | `nhanVienId`, `tuNgay`, `denNgay` | như trên | FR-LG-02 – trả `[DoanLuongApDung!]!`; gộp đoạn liền kề giống hệt; khoảng > 366 ngày hoặc `tuNgay > denNgay` ⇒ `KHOANG_NGAY_KHONG_HOP_LE` (E0011) (v0.9) |
| ~~`hopDongSapHetHan`~~ | – | – | *v0.11 (Q-3E-09): **bỏ** – dùng `danhSachHopDong(sapHetHanTrongNgay)` + `demHopDongTheoTrangThai.sapHetHan` (đã có); không tạo `vw_HopDongSapHetHan`.* |
| `xuatDanhSachHopDong` *(v0.11)* | cùng bộ lọc `danhSachHopDong` trừ cursor: `timKiem?`, `trangThai?`, `loai?`, `boPhanId?`, `nhanVienId?`, `sapHetHanTrongNgay?`, `nhomLaoDong?` | `HOP_DONG.XEM` (phạm vi như danh sách) | Trả `TepXuat!` (khuôn `xuatDanhSachNhanVien`, tải qua `GET /tep/xuat/{id}`); tệp `hop-dong-{yyyyMMdd-HHmm}.xlsx`; cột: số HĐ, mã NV, họ tên, bộ phận, chức danh, loại, ngày hiệu lực, ngày hết hạn, còn (ngày), trạng thái – **không cột lương**; `sapHetHanTrongNgay` âm ⇒ `DU_LIEU_KHONG_HOP_LE` (FR-CB-04) |
| `thongTinIn` | `hopDongId` hoặc `phuLucId` | `HOP_DONG.QUAN_LY` | Mẫu khả dụng + mặc định, người ký khả dụng + mặc định, trường thiếu dữ liệu |
| `traCuuBanIn` | `maTraCuu` | `HOP_DONG.XEM` | Mã ở chân trang → HĐ / lần in |
| `danhSachMauVanBan` | `loaiVanBan?`, `loaiHopDong?`, `dangHoatDong?` | `HOP_DONG.QUAN_LY` hoặc `MAU_VAN_BAN.QUAN_LY` | *v0.10:* màn Cấu hình gọi không lọc loại ⇒ hiện cả mẫu HĐ và phụ lục. |
| `chiTietMauVanBan` | `id` | `MAU_VAN_BAN.QUAN_LY` | |
| `truongTronMauVanBan` | `loaiVanBan` | đăng nhập + `HOP_DONG.QUAN_LY`/`MAU_VAN_BAN.QUAN_LY` | Danh mục §7 |
| `danhSachNguoiKyDaiDien` | `conHieuLucNgay?` | `HOP_DONG.QUAN_LY`/`MAU_VAN_BAN.QUAN_LY` | |
| `danhSachLoaiPhuCap` | `dangHoatDong?` | `HOP_DONG.XEM` | |
| `thongTinDonVi`, `danhSachLuongToiThieuVung` | – | `CAU_HINH.XEM` | |

## 3. Mutation – hợp đồng

| Mutation | Input chính | Quyền | Kết quả |
|---|---|---|---|
| `taoHopDongLaoDong` | `TaoHopDongInput { nhanVienId, loai, hopDongTruocId?, ngayKy, ngayHieuLuc, ngayHetHan?, chucDanhId, boPhanId, hinhThucTraLuong, luongCoBan, luongHieuQua (mặc định 0), luongChinhThucDuKien?, luongDongBaoHiem, phuCap: [PhuCapInput!]!, diaDiemLamViec?, thoiGioLamViec?, ghiChu? }` | `HOP_DONG.QUAN_LY` | `KetQuaLuuHopDong` (`NHAP`); `hopDongTruocId` ⇒ `nguonTao = TAI_KY` |
| `capNhatHopDong` | `CapNhatHopDongInput { id, rowVersion, …như trên trừ nhanVienId }` | `HOP_DONG.QUAN_LY` | `KetQuaLuuHopDong` |
| `xoaHopDong` | `id, rowVersion` | `HOP_DONG.QUAN_LY` | Chỉ `NHAP`; xóa mềm (khác `huyHopDong`) |
| `nhapHopDongDaKy` | `TaoHopDongInput` + `tepScan: Upload!`, `ngayKyThucTe` | `HOP_DONG.QUAN_LY` | FR-HD-10 · **hoãn** (2026-12-23) |
| `trinhDuyetHopDong` | `id, rowVersion, yKien?` | `HOP_DONG.QUAN_LY` | `CHO_DUYET` |
| `duyetHopDong` | `id, rowVersion, yKien?` | `HOP_DONG.DUYET` | `CHO_KY` |
| `traLaiHopDong` | `id, rowVersion, lyDo` | `HOP_DONG.DUYET` | `NHAP` |
| `thuHoiHopDong` | `id, rowVersion, lyDo` | `HOP_DONG.QUAN_LY` | `NHAP`; xóa người / ngày duyệt; bản in vô hiệu (từ 3C) |
| `inTrinhKyHopDong` | `InTrinhKyHopDongInput { hopDongId, mauVanBanId, nguoiKyDaiDienId, dinhDang: DinhDangIn! }` (thực tế 2026-12-23) | `HOP_DONG.QUAN_LY` | `KetQuaInVanBan { lichSuIn, duongDanTai, tenFile, canhBao }` – `canhBao` có `KHONG_CHUYEN_DUOC_PDF` (W6006) khi chọn PDF nhưng máy chủ không chuyển được ⇒ trả DOCX |
| `xacNhanDaKyHopDong` | `XacNhanDaKyHopDongInput { id, rowVersion, ngayKyThucTe: LocalDate!, lichSuInId: Int }` – **không có `tepScan`** (2026-12-23); `lichSuInId` null ⇒ lần in mới nhất còn hiệu lực | `HOP_DONG.QUAN_LY` | `KetQuaXacNhanKy { hopDong, daKichHoat, canhBao }` – `DA_KY` / `HIEU_LUC`; `canhBao` có `KY_SAU_NGAY_HIEU_LUC` (W6010), kích hoạt lỗi ⇒ `daKichHoat = false` + mã lỗi kích hoạt trong `canhBao` (FE hiển thị W6011) |
| `thayBanScanHopDong` | `id, rowVersion, tepScan` | `HOP_DONG.QUAN_LY` | FR-IN-06 · **hoãn** cùng scan |
| `kichHoatHopDong` | `id, rowVersion` | `HOP_DONG.QUAN_LY` | Thủ công khi job chưa chạy |
| `chamDutHopDong` | `id, rowVersion, ngayChamDut, lyDoLoai, lyDo?` | `HOP_DONG.QUAN_LY` | Không nhận lý do nghỉ việc (§8 nghiệp vụ). *v0.9 (đợt 3D): chỉ `CHUYEN_CHINH_THUC`, `KHAC` (bắt buộc `lyDo`); lý do khác ⇒ `CAN_QUYET_DINH_THOI_VIEC`; phụ lục chưa hiệu lực → `DA_HUY`* *v0.10: `ngayChamDut` phải trong [`ngayHieuLuc`, `ngayHetHan`] của HĐ.* |
| `huyHopDong` | `id, rowVersion, lyDo` | `HOP_DONG.QUAN_LY` | `DA_HUY` |

`lyDo` khai báo `String` (nullable) và kiểm ở service ⇒ thiếu / rỗng trả `THIEU_LY_DO` (E6011) thay vì lỗi schema. `duyetHopDong` không kiểm lại BR (đã kiểm khi trình).

`Upload` = scalar multipart đã bật ở M2 (`GraphQLSetup.AddUploadType()`, resolver nhận `IFile` như `HoSoDinhKemMutations`, `QuyetDinhMutations`). Tải tệp về dùng lại `TepEndpoints` (`GET /tep/{loai}/{id}`) – thêm `loai` mới ở §6.

## 4. Mutation – phụ lục

`taoPhuLucHopDong(TaoPhuLucInput { hopDongId, ngayKy, ngayHieuLuc, luongCoBanMoi?, luongHieuQuaMoi?, luongDongBaoHiemMoi?, chucDanhMoiId?, phuCap: [PhuCapInput!]!, noiDung? })`, `capNhatPhuLucHopDong`, `xoaPhuLucHopDong`, `trinhDuyetPhuLuc`, `duyetPhuLuc`, `traLaiPhuLuc`, `thuHoiPhuLuc`, `inTrinhKyPhuLuc`, `xacNhanDaKyPhuLuc`, `kichHoatPhuLuc`, `huyPhuLuc` – quyền và ngữ nghĩa như HĐ.

*v0.9 (chốt đợt 3D, chi tiết [analyze/phu-luc-hop-dong-api-analysis.md](analyze/phu-luc-hop-dong-api-analysis.md)):* `TaoPhuLucInput` **bỏ `chucDanhMoiId`** (phụ lục tay không đổi chức danh); `phuCap` dùng `PhuCapInput { loaiPhuCapId, soTien, tyLe }` như HĐ; HĐ cha phải `HIEU_LUC` / `DA_KY`, không phải thử việc (`PHU_LUC_KHONG_AP_DUNG_THU_VIEC`); phụ lục `NGUON_TAO = QUYET_DINH` không sửa / thu hồi (`CHUYEN_TRANG_THAI_KHONG_HOP_LE`). In: `inTrinhKyPhuLuc(input: { phuLucId, mauVanBanId, nguoiKyDaiDienId, dinhDang })`; xác nhận ký `{ id, rowVersion, ngayKyThucTe, lichSuInId? }` như HĐ 3C (không scan); kích hoạt khi HĐ cha chưa / không còn hiệu lực ⇒ `HOP_DONG_CHUA_HIEU_LUC`.

*v0.10:* phụ lục sinh từ QĐ (`CHO_KY`) cũng phải `inTrinhKyPhuLuc` trước `xacNhanDaKyPhuLuc` (thiếu bản in ⇒ `BAN_IN_KHONG_HOP_LE` – E6039); `thuHoiPhuLuc` không có trong `hanhDongDuocPhep` của phụ lục từ QĐ.

## 5. Mutation – cấu hình

| Mutation | Quyền |
|---|---|
| `taoLoaiPhuCap`, `capNhatLoaiPhuCap`, `doiTrangThaiLoaiPhuCap` | `HOP_DONG.QUAN_LY` |
| `taiLenMauVanBan(TaiLenMauInput { ten, loaiVanBan, loaiHopDong?, laMacDinh, ghiChu?, tep })` | `MAU_VAN_BAN.QUAN_LY` |
| `taiLenPhienBanMauVanBan(mauVanBanId, rowVersion, tep, ghiChuThayDoi?)` | `MAU_VAN_BAN.QUAN_LY` |
| `capNhatMauVanBan(id, rowVersion, ten, loaiHopDong?, ghiChu?)` | `MAU_VAN_BAN.QUAN_LY` |
| `datMauVanBanMacDinh(id, rowVersion)` | `MAU_VAN_BAN.QUAN_LY` |
| `doiTrangThaiMauVanBan(id, rowVersion, dangHoatDong)` / `xoaMauVanBan` (chưa từng in) | `MAU_VAN_BAN.QUAN_LY` |
| `xemTruocMauVanBan(mauVanBanId, phienBan?, hopDongId? / phuLucId?, dinhDang)` | `MAU_VAN_BAN.QUAN_LY` | → `KetQuaInVanBan` (không ghi lịch sử) · **chưa làm** ở bản cơ bản 3C |
| `taoNguoiKyDaiDien`, `capNhatNguoiKyDaiDien`, `datNguoiKyMacDinh`, `doiTrangThaiNguoiKy` | `MAU_VAN_BAN.QUAN_LY` |
| `capNhatThongTinDonVi` | `CAU_HINH.SUA_HE_THONG` |
| `themLuongToiThieuVung`, `capNhatLuongToiThieuVung` | `CAU_HINH.SUA_LUONG` |

## 6. Endpoint REST tệp

Mở rộng `TepEndpoints` hiện có (`/tep/{loai}/{id:int}`, `RequireAuthorization`) bằng các `loai` mới:

| Endpoint | Quyền | Ghi chú |
|---|---|---|
| `GET /tep/van-ban-in/{lichSuInId}?ma={maTaiTep}` | mã tải một lần (5 phút, gắn người dùng) | Bản in / xem trước; `Content-Disposition: attachment` · *thực tế (2026-12-23): `GET /tep/xuat/{id}` dùng chung kho tệp xuất, một lần, 10 phút, chỉ người tạo* |
| `GET /tep/van-ban-in/{lichSuInId}` | `HOP_DONG.QUAN_LY` | Tải lại bản đã in |
| `GET /tep/mau-van-ban/{phienBanId}` | `MAU_VAN_BAN.QUAN_LY` | Tải tệp mẫu |
| `GET /tep/mau-khoi-dau/{loaiVanBan}` (thực tế; thiết kế cũ `/tep/mau-van-ban/mau-khoi-dau?loai=HopDong`) | `MAU_VAN_BAN.QUAN_LY` | .docx khởi đầu sinh từ danh mục trường (FR-MAU-05) |
| Bản scan | cơ chế tải `TaiLieu` hiện có + kiểm `HOP_DONG.XEM` / chính NV | **Tạm hoãn** (2026-12-23) |

## 7. Danh mục trường trộn

Tên trường không dấu, PascalCase, nhóm bằng tiền tố. ✔ = bắt buộc khi in.

| Nhóm | Trường |
|---|---|
| `DonVi` | `TenPhapNhan` ✔, `TenVietTat`, `MaSoThue` ✔, `DiaChi` ✔, `DienThoai`, `Email`, `SoTaiKhoan`, `NganHang` |
| `NguoiKy` | `HoTen` ✔, `ChucVu` ✔, `QuocTich`, `SoGiayUyQuyen`, `NgayUyQuyen`, `CanCuDaiDien` (sinh: "Theo Giấy ủy quyền số … ngày …" hoặc "Người đại diện theo pháp luật") |
| `NLD` | `HoTen` ✔, `MaNV`, `GioiTinh`, `NgaySinh` ✔, `NoiSinh`, `QuocTich`, `SoCCCD` ✔, `NgayCapCCCD`, `NoiCapCCCD`, `DiaChiThuongTru` ✔, `DiaChiHienTai`, `DienThoai`, `Email`, `TrinhDo`, `SoSoBHXH`, `MaSoThue`, `SoTaiKhoan`, `NganHang` |
| `HD` | `So` ✔, `Loai` (tên loại), `NgayKy`, `NgayHieuLuc` ✔, `NgayHetHan`, `ThoiHanThang`, `SoNgayThuViec`, `ChucDanh` ✔, `BoPhan` ✔, `DiaDiemLamViec`, `ThoiGioLamViec`, `HinhThucTraLuong`, `LuongCoBan` ✔, `LuongHieuQua`, `LuongThoaThuan`, `LuongDongBaoHiem`, `LuongChinhThucDuKien`, `TyLeLuongThuViec`, `TongPhuCap`, `TongThuNhap`, `HopDongTruoc.So` |
| `#PhuCap` (lặp) | `STT`, `Ten`, `SoTien`, `CachTinh`, `GhiChu` |
| `PL` | `So` ✔, `NgayKy`, `NgayHieuLuc` ✔, `LuongCoBanCu`, `LuongCoBanMoi`, `LuongHieuQuaCu`, `LuongHieuQuaMoi`, `LuongDongBaoHiemCu`, `LuongDongBaoHiemMoi`, `ChucDanhCu`, `ChucDanhMoi`, `NoiDung`, `QuyetDinh.So`, `QuyetDinh.NgayKy` |
| `#PL.PhuCap` (lặp) | `Ten`, `SoTienCu`, `SoTienMoi` | *v0.10 – tên khối lặp thực tế `PhuCapPL`*
| `HeThong` | `NgayIn`, `LanIn`, `MaTraCuu` |

Bộ định dạng: `:chu` (tiền bằng chữ), `:ngay-dai`, `:hoa`, `:so` (số không định dạng). Tiền mặc định `12.500.000`; ngày mặc định `05/01/2027`.

## 8. Thay đổi API Module 2

| API | Thay đổi |
|---|---|
| `taoQuyetDinh` / `capNhatQuyetDinh` (tên thực tế; tài liệu cũ ghi `taoQuyetDinhNhanSu`) | *v0.9:* thêm trường **phẳng** `luongCoBanMoi`, `luongHieuQuaMoi`, `luongDongBaoHiemMoi: Decimal`, `phuCap: [PhuCapInput!]` (theo khuôn input QĐ hiện có) cho `THAY_DOI_LUONG`, `BO_NHIEM`, `MIEN_NHIEM`, `DIEU_CHUYEN`; bỏ chặn `LOAI_CHUA_HO_TRO` cho `THAY_DOI_LUONG`; có nội dung lương / phụ cấp ⇒ NV phải có HĐ hiệu lực bao phủ ngày QĐ (`NHAN_VIEN_CHUA_CO_HOP_DONG`), không thử việc (`PHU_LUC_KHONG_AP_DUNG_THU_VIEC`); `THAY_DOI_LUONG` không có thay đổi ⇒ `PHU_LUC_KHONG_CO_THAY_DOI` *v0.10:* người thiếu `HOP_DONG.XEM_LUONG` (phạm vi NV) gửi lương / phụ cấp ⇒ `KHONG_DU_QUYEN`; `capNhatQuyetDinh` không gửi lương ⇒ giữ nguyên lương / phụ cấp đã có (FE ẩn khối lương nên không gửi). |
| `kyQuyetDinh` *(v0.9)* | QĐ có lương / phụ cấp mới hoặc đổi chức danh ⇒ sinh phụ lục `CHO_KY` cùng giao dịch |
| `huyQuyetDinh` *(v0.9)* | QĐ `DA_KY` hủy ⇒ phụ lục sinh từ QĐ chưa hiệu lực → `DA_HUY`, bản in vô hiệu |
| `apDungQuyetDinh` *(v0.9)* | Không sinh phụ lục; `THOI_VIEC` ⇒ chấm dứt HĐ hiệu lực (`NgayChamDut` = ngày hiệu lực QĐ – tạm), hủy HĐ / phụ lục chưa hiệu lực |
| `QuyetDinh` type *(v0.9)* | Thêm `luongCoBanMoi`, `luongHieuQuaMoi`, `luongDongBaoHiemMoi`, `phuCap`, `phuLucHopDong`, `anLuong: Boolean!` – lương / phụ cấp null khi không có `HOP_DONG.XEM_LUONG` |
| `tiepNhanUngVien` | Payload thêm `hopDongNhap: HopDong` (lương đề nghị = lương thỏa thuận ⇒ `luongCoBan`, `luongHieuQua = 0`). *v0.9: thử việc ⇒ CB chính thức = lương chính thức, HQ 0, tỷ lệ = lương thử việc ÷ lương chính thức kẹp [sàn, 100]; lương BH = max(CB chính thức, lương tối thiểu vùng); không kiểm quy tắc chặn khi sinh* *v0.10:* payload có `hopDongNhapId: Int`; số HĐ cấp trong giao dịch tiếp nhận, trùng số ⇒ lỗi, không tự thử lại. |
| `huyTiepNhanUngVien` (tên thực tế) | Lỗi mới `DA_CO_HOP_DONG_KY` khi HĐ `DA_KY` trở đi; HĐ `NHAP…CHO_KY` → `DA_HUY` |
| `canhBaoHopDong` (Dashboard) | Trả thêm mục loại `HOP_DONG_SAP_HET_HAN`, `HOP_DONG_QUA_HAN`, `THU_VIEC_SAP_KET_THUC` (kèm `hopDongId`) *v0.11:* `MucCanhBao` thêm `hopDongId: Int` (nullable – null với chứng chỉ); `noiDung` = số HĐ; `soNgayCanhBao` = tham số `HD_CANH_BAO_HET_HAN_NGAY`; định nghĩa loại theo PRD §4.4 v0.11; sắp `DA_HET_HAN` trước rồi `ngayHetHan`, tối đa 10; phạm vi theo `DASHBOARD.XEM` (cá nhân ⇒ HĐ của NV đăng nhập). Không có mutation / mã lỗi mới cho 3E. |
| `hangChoDuyet` | Loại yêu cầu 11 `HOP_DONG`, 12 `PHU_LUC_HOP_DONG` |
| `NhanVien` type | Trường `hopDongHienHanh: HopDong` (DataLoader); `null` khi người xem không có `HOP_DONG.XEM` trong phạm vi |

## 9. Bảng mã lỗi

| Mã BE | FE | Khi nào |
|---|---|---|
| `MA_PHU_CAP_DA_TON_TAI` | E6001 | Trùng mã loại phụ cấp |
| `NHAN_VIEN_DA_NGHI_VIEC` | ~~E6002~~ **E2008** | Lập HĐ cho NV nghỉ việc – M2 đã ánh xạ E2008 nên dùng lại; E6002 **bỏ trống** (2026-12-23) |
| `THU_VIEC_VUOT_THOI_HAN` | E6003 | BR-31 |
| `LUONG_THU_VIEC_DUOI_TY_LE` | E6004 | BR-32 |
| `HOP_DONG_VUOT_THOI_HAN_TOI_DA` | E6005 | XĐTH > 36 tháng |
| `VUOT_SO_LAN_HD_XAC_DINH_THOI_HAN` | E6006 | BR-33 |
| `LUONG_DONG_BH_DUOI_TOI_THIEU_VUNG` | E6007 | BR-36 |
| `HOP_DONG_CHONG_THOI_GIAN` | E6008 | BR-35 |
| `HOP_DONG_HIEU_LUC_DA_TON_TAI` | E6009 | BR-34 |
| `HOP_DONG_KHONG_THE_SUA` | E6010 | Sửa ngoài `NHAP` |
| `THIEU_LY_DO` | E6011 | Trả lại / thu hồi / hủy |
| `HOP_DONG_CHUA_DUYET` | E6012 | In khi chưa `CHO_KY` |
| `THIEU_BAN_SCAN` | E6013 | Xác nhận ký / nhập HĐ · chưa dùng (scan tạm hoãn) |
| `NGAY_KY_KHONG_HOP_LE` | E6014 | Ngày ký thực tế > hôm nay hoặc < ngày duyệt |
| `CHUA_DEN_NGAY_HIEU_LUC` | E6015 | Kích hoạt sớm |
| `CAN_QUYET_DINH_THOI_VIEC` | E6016 | BR-43 |
| `NHAN_VIEN_CHUA_CO_HOP_DONG` | E6017 | QĐ thay đổi lương / phụ lục |
| `DA_CO_HOP_DONG_KY` | E6018 | Hủy tiếp nhận |
| `PHU_LUC_NGOAI_THOI_HAN_HD` | E6019 | BR-37 |
| `PHU_LUC_TRUNG_NGAY_HIEU_LUC` | E6020 | FR-PL-06 |
| `PHU_LUC_KHONG_CO_THAY_DOI` | E6021 | Không trường nào đổi |
| `MAU_KHONG_PHAI_DOCX` | E6022 | |
| `MAU_KHONG_DOC_DUOC` | E6023 | |
| `MAU_VONG_LAP_KHONG_HOP_LE` | E6024 | |
| `MAU_DA_DUOC_SU_DUNG` | E6025 | Xóa mẫu đã in |
| `MAU_KHONG_PHU_HOP_LOAI` | E6026 | Mẫu phụ lục dùng in HĐ… |
| `THIEU_DU_LIEU_IN` | E6027 | Kèm `chiTiet` (trên `LoiNghiepVu`) = danh sách mã trường thiếu *(3C – đổi từ `truong`)* |
| `NGUOI_KY_HET_HIEU_LUC` | E6028 | BR-41 |
| `THIEU_GIAY_UY_QUYEN` | E6029 | Người ký không phải đại diện pháp luật |
| `KHONG_CHUYEN_DUOC_PDF` | W6006 | Vẫn trả .docx |
| `BAN_IN_KHONG_HOP_LE` | E6039 | Xác nhận ký khi lần in không thuộc HĐ / đã vô hiệu / chưa in lần nào *(bổ sung 3C)* |
| `KY_SAU_NGAY_HIEU_LUC` | W6010 | Cảnh báo trong `canhBao` khi ngày ký thực tế > ngày hiệu lực – vẫn cho ký (Q-KY-02) *(bổ sung 3C)* |
| `MA_TAI_TEP_HET_HAN` | E6030 | Endpoint tải |
| `NGUOI_KY_DANG_MAC_DINH` | E6031 | Ngừng người ký đang mặc định (bổ sung 3A – quyết định người dùng 2026-12-21) |
| `LUONG_TOI_THIEU_VUNG_DA_TON_TAI` | E6032 | Trùng (vùng, ngày hiệu lực) lương tối thiểu vùng (bổ sung 3A) |
| `DA_THU_VIEC_CHUC_DANH` | E6035 | BR-31: NV đã có HĐ thử việc (không `DA_HUY`) cùng chức danh (bổ sung 3B – 2026-12-23) |
| `PHU_LUC_KHONG_AP_DUNG_THU_VIEC` | E6040 | Lập phụ lục / QĐ lương cho HĐ thử việc (bổ sung 3D – 2026-12-23) |
| `HOP_DONG_CHUA_HIEU_LUC` | E6041 | Kích hoạt phụ lục khi HĐ cha chưa / không còn `HIEU_LUC` (bổ sung 3D) |
| `LUONG_DONG_BH_VUOT_LUONG_CO_BAN` | W6002 | **Cảnh báo** (trong `canhBao`, vẫn lưu): lương đóng BH > lương CB + phụ cấp tính BH (bổ sung 3B) |
| `KHONG_TIM_THAY` | E0012 | Mã chung, FE bổ sung ở 3A (trước đó chưa ánh xạ) |
| Dùng lại | – | `CHUYEN_TRANG_THAI_KHONG_HOP_LE`, `DU_LIEU_DA_THAY_DOI`, `KHONG_DU_QUYEN` (ngoài phạm vi dữ liệu – code thực tế, bản trước ghi `KHONG_CO_QUYEN`; thiếu policy quyền thì HotChocolate trả `AUTH_NOT_AUTHORIZED`), `KHONG_TIM_THAY`, `DU_LIEU_KHONG_HOP_LE`, `TEP_QUA_LON`, `TEP_KHONG_HO_TRO` |

Mã thông báo FE đầy đủ (N/Q/W): [05 §6](05-thiet-ke-giao-dien.md#6-i18n--mã-thông-báo).
