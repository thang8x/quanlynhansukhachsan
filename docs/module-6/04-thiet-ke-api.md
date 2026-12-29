# 04 – Thiết kế API – Module 6: Tính lương

> Căn cứ: [01](01-dac-ta-yeu-cau.md), [02](02-thiet-ke-nghiep-vu.md), [03](03-thiet-ke-csdl.md); chi tiết từng API (input, flow, test) ở [M6-AN-01..06](analyze/README.md) – tài liệu này là **hợp đồng chốt**; nếu lệch, 04 thắng.
> Quy ước kế thừa M2–M5 (`backend/schema.graphql`):
> - Mutation trả `{ ketQua, loi: [LoiNghiepVu] }`; ngày `LocalDate`, thời điểm `DateTime` UTC; tiền `Decimal` (số nguyên đồng).
> - Sửa / đổi trạng thái kèm `rowVersion: String!`; danh sách cursor paging (`first/after`).
> - `@authorize(policy: "<MÃ QUYỀN>")`; phạm vi C lọc trong service.
> - Xuất tệp qua **query** trả `TepXuat`; tải lên `Upload`.
>
> Trạng thái: **Đã duyệt G3** (2026-12-28) + CR-M6-01. Mọi API là **Planned**. REST: chỉ thêm nguồn `GET /tep/phieu-luong/{id}` vào endpoint tệp có sẵn.

## 1. Kiểu chính

```graphql
enum LoaiKhoanLuong { THU_NHAP KHAU_TRU }
enum TrangThaiBangLuong { NHAP CHO_GM_DUYET DA_DUYET DA_KHOA }
enum NguonBienDong { NHAP_TAY IMPORT_EXCEL }
enum HanhDongBangLuong { TINH TRINH DUYET TRA_LAI KHOA DANH_DAU_TINH_LAI }
enum NhomBaoCaoLuong { BO_PHAN KY KHOAN }
enum HinhThucChiSVC { GOP_KY_LUONG CHI_RIENG }           # CR-M6-01
enum LoaiChiTra { LUONG SVC }                           # SVC chỉ hợp lệ khi kỳ CHI_RIENG
enum MauFileChiTra { CHUNG }               # mẫu ngân hàng riêng thêm sau (Q-AN06-01)
# Dùng lại: TrangThaiKyLuong, MucRangBuoc, NhomLaoDong, HinhThucTraLuong, TepXuat, NhanVienTomTat, BoPhanTomTat

type KhoanLuong {
  id: Int!  ma: String!  ten: String!  loai: LoaiKhoanLuong!  chiuThue: Boolean!  tinhBaoHiem: Boolean!
  thuTuHienThi: Int!  laHeThong: Boolean!  dangHoatDong: Boolean!  daSuDung: Boolean!  rowVersion: String!
}

type BacThue { bac: Int!  thuNhapTu: Decimal!  thuNhapDen: Decimal  thueSuat: Decimal! }
type PhienBanBieuThue { ngayHieuLuc: LocalDate!  bac: [BacThue!]!  daSuDung: Boolean! }

type ThamSoLuong {
  ma: String!  ten: String!  kieu: String!          # TIEN | PHAN_TRAM | SO | SO_NGUYEN | BOOL | LUA_CHON
  giaTriHienHanh: String!  ngayHieuLuc: LocalDate!
  lichSu: [GiaTriThamSo!]!                          # giảm dần theo ngày
}
type GiaTriThamSo { id: Int!  giaTri: String!  ngayHieuLuc: LocalDate!  daSuDung: Boolean! }

type KyLuongTomTat {
  id: Int!  nam: Int!  thang: Int!  tuNgay: LocalDate!  denNgay: LocalDate!
  trangThai: TrangThaiKyLuong!  quyServiceCharge: Decimal!
  bangLuong: BangLuongTomTat                        # null = chưa tính
  rowVersion: String!
}
type BangLuongTomTat { id: Int!  trangThai: TrangThaiBangLuong!  canTinhLai: Boolean!  tongThucLinh: Decimal!  soNhanVien: Int! }

type BienDongLuong {
  id: Int!  nhanVien: NhanVienTomTat!  khoanLuong: KhoanLuong!  soTien: Decimal!
  kyGoc: KyLuongTomTat  nguon: NguonBienDong!  ghiChu: String  nguoiTao: String!  thoiDiemTao: DateTime!  rowVersion: String!
}
type TongBienDongTheoKhoan { khoanLuong: KhoanLuong!  soDong: Int!  tongTien: Decimal! }

type HeSoHieuQuaNhanVien {
  nhanVien: NhanVienTomTat!  luongHieuQua: Decimal!  heSo: Decimal!  laMacDinh: Boolean!  ghiChu: String  rowVersion: String
}

type CanhBaoLuong { ma: String!  muc: MucRangBuoc!  maThongBao: String!  nhanVienId: Int  chiTiet: [String!] }

type TomTatTinhLuong {
  bangLuongId: Int!  soNhanVien: Int!  tongThucLinh: Decimal!  soCanhBaoChan: Int!  soCanhBao: Int!
  canhBaoCapBang: [CanhBaoLuong!]!  thoiGianMs: Int!  rowVersion: String!
}

type BangLuong {
  id: Int!  kyLuong: KyLuongTomTat!  trangThai: TrangThaiBangLuong!  canTinhLai: Boolean!  lyDoTraLai: String
  thoiDiemTinh: DateTime  nguoiTrinh: String  thoiDiemTrinh: DateTime  nguoiDuyet: String  thoiDiemDuyet: DateTime
  nguoiKhoa: String  thoiDiemKhoa: DateTime
  soNhanVien: Int!  tongThuNhap: Decimal!  tongBaoHiemNLD: Decimal!  tongThueTNCN: Decimal!  tongThucLinh: Decimal!
  hinhThucChiSVC: HinhThucChiSVC!  tongSVCChiRieng: Decimal!
  tongTheoBoPhan: [TongBoPhan!]!
  canhBaoCapBang: [CanhBaoLuong!]!
  dong(boPhanId: Int, timKiem: String, chiCoCanhBao: Boolean, first: Int = 50, after: String): DongBangLuongConnection!
  hanhDongDuocPhep: [HanhDongBangLuong!]!           # theo trạng thái + quyền người gọi
  rowVersion: String!
}
type TongBoPhan { boPhan: BoPhanTomTat!  soNhanVien: Int!  tongThuNhap: Decimal!  tongThucLinh: Decimal! }

type DongBangLuong {               # một NV – cột tổng nhóm (KT-08)
  id: Int!  nhanVien: NhanVienTomTat!  boPhan: BoPhanTomTat!  nhomLaoDong: NhomLaoDong!
  congChuan: Decimal!  congHuongLuong: Decimal!
  tongLuongThoiGian: Decimal!  tongOT: Decimal!  tongPhuCap: Decimal!  tongSVC: Decimal!  tongThuongKhac: Decimal!
  tongThuNhap: Decimal!  khauTruBaoHiem: Decimal!  thueTNCN: Decimal!  doanPhi: Decimal!  tongKhauTruKhac: Decimal!
  thucLinh: Decimal!  tienSVCChiRieng: Decimal!  thucLinhLuong: Decimal!  coCanhBaoChan: Boolean!  soCanhBao: Int!
}

type ChiTietBangLuong {
  id: Int!  dong: DongBangLuong!  hopDongSo: String!  hinhThucTraLuong: HinhThucTraLuong!
  luongCoBan: Decimal!  luongHieuQua: Decimal!  heSoHieuQua: Decimal!  luongDongBaoHiem: Decimal!
  donGiaNgay: Decimal!  donGiaGio: Decimal!  soNguoiPhuThuoc: Int!
  thuNhapChiuThue: Decimal!  thuNhapMienThue: Decimal!  thuNhapTinhThue: Decimal!
  khoan: [DongKhoanLuong!]!  doanLuong: [DoanLuong!]!  cong: CongTomTat!  canhBao: [CanhBaoLuong!]!
  thamSoApDung: [CapGiaTri!]!                       # từ snapshot
}
type DongKhoanLuong { ma: String!  ten: String!  loai: LoaiKhoanLuong!  soLuong: Decimal  donGia: Decimal  heSo: Decimal  soTien: Decimal!  ghiChu: String }
type DoanLuong { tuNgay: LocalDate!  denNgay: LocalDate!  luongCoBan: Decimal!  luongHieuQua: Decimal!  congHuongLuong: Decimal! }
type CongTomTat { congThucTe: Decimal!  phep: Decimal!  nghiBu: Decimal!  le: Decimal!  viecRieng: Decimal!  khongLuong: Decimal!  omThaiSan: Decimal!  gioDem: Decimal!  gioOT150: Decimal!  gioOT200: Decimal!  gioOT300: Decimal!  gioOTDem: Decimal! }
type CapGiaTri { ma: String!  giaTri: String! }

type LichSuBangLuong { hanhDong: HanhDongBangLuong!  tuTrangThai: TrangThaiBangLuong  denTrangThai: TrangThaiBangLuong!  nguoiThucHien: String!  thoiDiem: DateTime!  ghiChu: String }

type PhieuLuongTomTat { id: Int!  nam: Int!  thang: Int!  thucLinh: Decimal!  laNhap: Boolean! }
type PhieuLuong {
  id: Int!  nam: Int!  thang: Int!  laNhap: Boolean!  nhanVien: NhanVienTomTat!  boPhan: BoPhanTomTat!
  nganHang: String  soTaiKhoanCheMot: String           # ****1234
  chiTiet: ChiTietBangLuong!  duongDanPdf: String      # /tep/phieu-luong/{id}; null khi tắt PDF
}

type KetQuaImportBienDong {
  soDong: Int!  soDongHopLe: Int!  daGhi: Boolean!
  loi: [LoiDongImport!]!  canhBao: [LoiDongImport!]!   # dùng lại kiểu M5 nếu cùng cấu trúc
}
type KetQuaXuatChiTra { tep: TepXuat!  soDongChuyenKhoan: Int!  soDongThieuTaiKhoan: Int!  tongTien: Decimal! }

type DongBaoCaoQuyLuong { nhom: String!  nhomId: Int  ky: String
  soNhanVien: Int!  tongThuNhap: Decimal!  tongOT: Decimal!  tongSVC: Decimal!  baoHiemNLD: Decimal!  baoHiemDNUocTinh: Decimal!  thueTNCN: Decimal!  thucLinh: Decimal! }
```

## 2. Query

| Mã AN | Field | Tham số | Trả về | Quyền |
|---|---|---|---|---|
| CH-01 | `danhSachKhoanLuong` | `baoGomNgung: Boolean = false` | `[KhoanLuong!]!` | `BANG_LUONG.XEM` hoặc `CAU_HINH.SUA_LUONG` |
| CH-02 | `bieuThueTNCN` | — | `[PhienBanBieuThue!]!` | như trên |
| CH-06 | `thamSoLuong` | — | `[ThamSoLuong!]!` (danh sách trắng) | như trên |
| BD-09 | `danhSachKyLuong` | `nam: Int` | `[KyLuongTomTat!]!` | `BANG_LUONG.XEM` |
| BD-01 | `bienDongLuong` | `kyLuongId: Int!, boPhanId, khoanLuongId, nguon, timKiem, first = 50 (≤ 200), after` | Connection `BienDongLuong` + `tongTheoKhoan` | `BANG_LUONG.XEM` |
| BD-05 | `tepMauBienDongLuong` | — | `TepXuat!` | `BANG_LUONG.TINH` |
| BD-07 | `heSoHieuQuaThang` | `kyLuongId: Int!, boPhanId` | `[HeSoHieuQuaNhanVien!]!` | `BANG_LUONG.XEM` |
| TL-02 | `bangLuong` | `kyLuongId: Int!` | `BangLuong` (null = chưa tính) | `BANG_LUONG.XEM` |
| TL-03 | `chiTietBangLuong` | `id: Int!` | `ChiTietBangLuong` | `BANG_LUONG.XEM` |
| TL-04 | `xuatBangLuong` | `kyLuongId: Int!` | `TepXuat!` | `BANG_LUONG.XEM` |
| DK-07 | `lichSuBangLuong` | `bangLuongId: Int!` | `[LichSuBangLuong!]!` | `BANG_LUONG.XEM` |
| PL-01 | `phieuLuongCuaToi` | `nam: Int!` | `[PhieuLuongTomTat!]!` | `PHIEU_LUONG.XEM` (C) |
| PL-02 | `phieuLuong` | `id: Int!` | `PhieuLuong` (null ngoài phạm vi) | `PHIEU_LUONG.XEM` |
| XB-01 | `xuatFileChiTra` | `kyLuongId: Int!, loaiChiTra: LoaiChiTra = LUONG, mauFile: MauFileChiTra = CHUNG` (kỳ `GOP_KY_LUONG`: `LUONG` = toàn bộ thực lĩnh) | `KetQuaXuatChiTra!` | `BANG_LUONG.KHOA` |
| XB-02 | `baoCaoQuyLuong` | `tuKyId: Int!, denKyId: Int!, nhomTheo: NhomBaoCaoLuong!, baoGomNhap: Boolean = false` | `[DongBaoCaoQuyLuong!]!` | `BANG_LUONG.XEM` |
| XB-03 | `xuatBaoCaoQuyLuong` | như XB-02 | `TepXuat!` | `BANG_LUONG.XEM` |
| DK-05 | `hangChoDuyet` (có sẵn) | — | thêm nguồn `BANG_LUONG` | GM: `BANG_LUONG.DUYET`; Kế toán: `BANG_LUONG.KHOA` |

`baoGomNhap = true` chỉ khi người gọi có `BANG_LUONG.TINH`.

## 3. Mutation – cấu hình & biến động (6A)

| Mã AN | Field | Input chính | Quyền |
|---|---|---|---|
| CH-03 | `taoKhoanLuong` | `{ ma, ten, loai, chiuThue, tinhBaoHiem, thuTuHienThi }` | `CAU_HINH.SUA_LUONG` |
| CH-04 | `capNhatKhoanLuong` | `{ id, ten, chiuThue?, tinhBaoHiem?, thuTuHienThi, dangHoatDong, rowVersion }` (khoản hệ thống: chỉ tên, thứ tự) | `CAU_HINH.SUA_LUONG` |
| CH-05 | `capNhatBieuThue` | `{ ngayHieuLuc, bac: [{ bac, thuNhapTu, thuNhapDen, thueSuat }] }` – thay cả phiên bản | `CAU_HINH.SUA_LUONG` |
| CH-07 | `capNhatThamSoLuong` | `{ ma, giaTri, ngayHieuLuc }` | `CAU_HINH.SUA_LUONG` |
| BD-02 | `nhapBienDongLuong` | `{ id?, kyLuongId, nhanVienId, khoanLuongId, soTien, kyGocId?, ghiChu?, rowVersion? }` (id null = thêm) | `BANG_LUONG.TINH` |
| BD-03 | `xoaBienDongLuong` | `{ id, rowVersion }` | `BANG_LUONG.TINH` |
| BD-04 | `importBienDongLuong` | `kyLuongId: Int!, tep: Upload!, kiemTraTruoc: Boolean!` → `KetQuaImportBienDong` | `BANG_LUONG.TINH` |
| BD-06 | `capNhatQuyServiceCharge` | `{ kyLuongId, soTien, rowVersion }` | `BANG_LUONG.TINH` |
| BD-08 | `capNhatHeSoHieuQua` | `{ kyLuongId, dong: [{ nhanVienId, heSo, ghiChu? }] }` (≤ 500 dòng / lần) | `BANG_LUONG.TINH` |

Tên `capNhatThamSoLuong` thay cho `capNhatThamSo` (M6-AN-01) để không đụng API tham số chung nếu có sau này.

## 4. Mutation – tính, duyệt, khóa (6B–6C)

| Mã AN | Field | Input | Kết quả | Quyền |
|---|---|---|---|---|
| TL-01 | `tinhLuongThang` | `{ kyLuongId, rowVersion? }` (rowVersion của bảng khi tính lại) | `TomTatTinhLuong` | `BANG_LUONG.TINH` |
| DK-01 | `trinhDuyetBangLuong` | `{ bangLuongId, rowVersion }` | `BangLuong` | `BANG_LUONG.TINH` |
| DK-02 | `duyetBangLuong` | `{ bangLuongId, rowVersion }` | `BangLuong` | `BANG_LUONG.DUYET` |
| DK-03 | `traLaiBangLuong` | `{ bangLuongId, lyDo, rowVersion }` | `BangLuong` | `BANG_LUONG.DUYET` |
| DK-04 | `khoaBangLuong` | `{ bangLuongId, rowVersion }` | `BangLuong` | `BANG_LUONG.KHOA` |
| DK-06 | `moKhoaBangCong` (M5, có sẵn) | không đổi | thêm điều kiện 02 §2.3 | không đổi |

## 5. Giao diện nội bộ (không phải GraphQL)

| Interface | Tầng | Vai trò |
|---|---|---|
| `ICauHinhLuongService`, `IBienDongLuongService`, `IImportBienDongLuongService` | Application | 6A |
| `ITinhLuongService` | Application | điều phối: khóa → nạp → engine → ghi |
| `INapDuLieuLuong` | Infrastructure | Q1–Q12 (M6-AN-07 §3) → `DuLieuKy` |
| `EngineLuong` (static/thuần) + `BuocXxx`, `PhanBoSVC`, `TinhThueTNCN`, `LamTron` | Application | không I/O |
| `IGhiBangLuong` | Infrastructure | ExecuteDelete + AddRange theo lô |
| `IDuyetBangLuongService` | Application | trình / duyệt / trả lại / khóa + lịch sử |
| `IPhieuLuongService`, `IPhieuLuongPdf` (QuestPDF) | Application / Infrastructure | |
| `NguonTepPhieuLuong : INguonTep` | Infrastructure | `GET /tep/phieu-luong/{id}` |
| `HangChoBangLuong` | Application | nguồn Dashboard |
| `IXuatChiTraService`, `IBaoCaoLuongService` | Application | |

## 6. Bảng mã lỗi & thông báo (dải 9xxx)

Dùng lại: `KHONG_DU_QUYEN` E0005, `DU_LIEU_DA_THAY_DOI` E0006, `CHUYEN_TRANG_THAI_KHONG_HOP_LE` E0007, `KHONG_TIM_THAY`, `DU_LIEU_KHONG_HOP_LE`, `LY_DO_BAT_BUOC` E7026, tự duyệt E7007, `TEP_SAI_MAU` E8017, `TEP_QUA_NHIEU_DONG` E8018, `TEP_KHONG_HOP_LE` E8020.

| Mã BE | Mã TB | Khi nào |
|---|---|---|
| `KHOAN_LUONG_DA_TON_TAI` | E9001 | Trùng mã khoản |
| `KHOAN_LUONG_HE_THONG` | E9002 | Sửa trường bị khóa của khoản hệ thống |
| `MA_KHOAN_KHONG_HOP_LE` | E9003 | Sai mẫu mã |
| `BIEU_THUE_KHONG_LIEN_TUC` | E9004 | Bậc không liên tục / bậc cuối có trần / thuế suất ngoài 0–100 |
| `NGAY_HIEU_LUC_KHONG_HOP_LE` | E9005 | Không phải ngày 01 |
| `CAU_HINH_DA_SU_DUNG` | E9006 | Sửa phiên bản / giá trị đã dùng cho kỳ khóa |
| `THAM_SO_KHONG_THUOC_NHOM_LUONG` | E9007 | Mã ngoài danh sách trắng |
| `GIA_TRI_THAM_SO_KHONG_HOP_LE` | E9008 | Sai kiểu / ngoài min–max |
| `KY_LUONG_CHUA_CHOT_CONG` | E9010 | Tính khi kỳ `Mo` |
| `BANG_LUONG_DA_TRINH` | E9011 | Ghi biến động / tính / mở khóa công khi bảng ≥ ChoGMDuyet |
| `KHOAN_KHONG_NHAP_TAY` | E9012 | Biến động vào khoản hệ thống tính tự động |
| `THIEU_KY_GOC` | E9013 | Truy thu / truy lĩnh thiếu kỳ gốc hoặc kỳ gốc chưa khóa |
| `SO_TIEN_KHONG_HOP_LE` | E9014 | ≤ 0, > 1 tỷ, có phần lẻ |
| `NHAN_VIEN_KHONG_THUOC_KY` | E9015 | NV không có HĐ giao kỳ và không có thanh toán |
| `HE_SO_KHONG_HOP_LE` | E9016 | Ngoài 0–2 / sai bước 0,05 |
| `IMPORT_CO_LOI` | E9017 | Import có dòng lỗi ⇒ không ghi |
| `CAU_HINH_LUONG_THIEU` | E9020 | Thiếu khoản / biểu thuế / tham số (`chiTiet` = mã thiếu) |
| `BANG_LUONG_CAN_TINH_LAI` | E9021 | Trình khi `CanTinhLai` |
| `BANG_LUONG_CON_CANH_BAO_CHAN` | E9022 | Trình khi còn CHAN |
| `BANG_LUONG_TRONG` | E9023 | Trình bảng 0 dòng |
| `KY_TRUOC_CHUA_KHOA` | E9024 | Khóa sai thứ tự |
| `BANG_LUONG_CHUA_KHOA` | E9025 | Xuất chi trả khi chưa khóa |
| `KHOANG_KY_KHONG_HOP_LE` | E9026 | Báo cáo > 12 kỳ / từ > đến |
| `KY_KHONG_CHI_SVC_RIENG` | E9027 | Xuất file `SVC` cho kỳ `GOP_KY_LUONG` |
| `DANG_TINH_LUONG` | W9001 | Khóa `BangLuong:{id}` đang bị giữ (thử lại) |
| — | N9001 | Tính lương xong (`{soNhanVien}`, `{thoiGian}`) |
| — | N9002..N9005 | Đã trình / đã duyệt / đã trả lại / đã khóa |
| — | Q9001 | Xác nhận tính lại (bảng Nháp cũ bị thay) |
| — | Q9002 | Xác nhận khóa (không thể hoàn tác) |

Cảnh báo dòng (`CanhBaoLuong.maThongBao`):

| Mã | Mã TB |
|---|---|
| `THIEU_BANG_CONG` | E9030 |
| `THUC_LINH_AM` | E9031 |
| `QUY_SVC_CHUA_PHAN_BO` | E9032 |
| `OT_CHUA_PHIEU` | W9030 |
| `GIO_OT_LECH_BANG_CONG` | W9031 |
| `LUONG_BH_DUOI_TOI_THIEU_VUNG` | W9032 |
| `THIEU_TAI_KHOAN` | W9033 |
| `NHIEU_HOP_DONG_TRONG_KY` | W9034 |
| `PHU_CAP_TINH_BH_NGOAI_HD` | W9035 |
| `SVC_BU_TRU_KHAU_TRU` | W9036 |

## 7. Ma trận quyền ↔ API

| API | Kế toán | GM | HR | Admin | NV |
|---|---|---|---|---|---|
| Đọc cấu hình | ✓ | ✓ | ✓ | ✓ | — |
| Sửa cấu hình | ✓ | — | — | ✓ | — |
| Biến động / SVC / hệ số – xem | ✓ | ✓ | ✓ | — | — |
| Biến động / SVC / hệ số – ghi, import | ✓ | — | — | — | — |
| `tinhLuongThang`, `trinhDuyetBangLuong` | ✓ | — | — | — | — |
| `bangLuong`, `chiTietBangLuong`, `xuatBangLuong`, `lichSuBangLuong` | ✓ | ✓ | ✓ | — | — |
| `duyetBangLuong`, `traLaiBangLuong` | — | ✓ | — | — | — |
| `khoaBangLuong`, `xuatFileChiTra` | ✓ | — | — | — | — |
| `phieuLuongCuaToi` | ✓* | ✓* | ✓* | ✓* | ✓ |
| `phieuLuong` | mọi phiếu | mọi phiếu | mọi phiếu | của mình* | của mình |
| `baoCaoQuyLuong`, `xuatBaoCaoQuyLuong` | ✓ (+Nháp) | ✓ | ✓ | — | — |

\* nếu tài khoản gắn NV (BR-PL-02).
