# 04 – Thiết kế API – Module 5

> Căn cứ: [01](01-dac-ta-yeu-cau.md), [02](02-thiet-ke-nghiep-vu.md), [03](03-thiet-ke-csdl.md).
> Quy ước kế thừa M2–M4 (`backend/schema.graphql`, đã xác minh):
> - HotChocolate 16; mutation trả `{ ketQua, loi: [LoiNghiepVu] }` (`ma`, `message`, `chiTiet`).
> - Ngày: `LocalDate`. Giờ trong ngày: `LocalTime`. Thời điểm: `DateTime` UTC.
> - Đổi trạng thái hoặc sửa: `rowVersion: String!`.
> - Danh sách dùng cursor paging (`first/after`, mặc định 25); `@authorize(policy: "<MÃ QUYỀN>")`; lọc phạm vi B / C trong service.
> - Xuất tệp qua query trả `TepXuat`; tải lên bằng `Upload`.
>
> Trạng thái: **Đã duyệt G3** (2026-12-25). Mọi API dưới đây là **Planned**. Không có REST endpoint mới.

## 1. Kiểu chính

```graphql
enum TrangThaiLich { NHAP DA_CONG_BO DA_KHOA }
enum NguonLich { MAU_XOAY_VONG HANH_CHINH PHAN_TAY DOI_CA }
enum TrangThaiNgayCong { DU_CONG DI_MUON VE_SOM THIEU_CHAM VANG_KHONG_PHEP NGHI_PHEP NGHI_BU NGHI_LE }
enum NguonChamCong { IMPORT_EXCEL NHAP_TAY MAY_CHAM_CONG GIAI_TRINH }
enum TrangThaiBangCong { NHAP DA_XAC_NHAN DA_CHOT }
enum MucRangBuoc { CHAN CANH_BAO }
# Dùng lại: LoaiNgay, LoaiDon (DOI_CA, GIAI_TRINH_CHAM_CONG), TrangThaiDon, NhomLaoDong, TrangThaiKyLuong

type DoanGio { thuTu: Int!  gioBatDau: LocalTime!  gioKetThuc: LocalTime!  quaNuaDem: Boolean! }

type Ca {
  id: Int!  ma: String!  ten: String!  boPhan: BoPhanTomTat        # null = dùng chung
  laCaNghi: Boolean!  soCongQuyDoi: Decimal!  phutNghiGiuaCa: Int!  nghiGiuaCaTinhCong: Boolean!
  dungSaiDiMuonPhut: Int!  dungSaiVeSomPhut: Int!  mauHienThi: String  dangHoatDong: Boolean!
  doanGio: [DoanGio!]!  gioChuan: Decimal!  gioDemChuan: Decimal!  daSuDung: Boolean!  rowVersion: String!
}

type MauXoayVong {
  id: Int!  ma: String!  ten: String!  boPhan: BoPhanTomTat  soNgayChuKy: Int!  moTa: String
  chiTiet: [NgayMau!]!  soKipDung: Int!  rowVersion: String!
}
type NgayMau { ngayThu: Int!  ca: Ca! }

type Kip {
  id: Int!  ma: String!  ten: String!  boPhan: BoPhanTomTat!  mauXoayVong: MauXoayVong!
  ngayBatDauChuKy: LocalDate!  nhanVien: [NhanVienTomTat!]!  rowVersion: String!
}

type DinhBien { id: Int!  boPhan: BoPhanTomTat!  ca: Ca!  loaiNgay: LoaiNgay!  soNguoiToiThieu: Int!  rowVersion: String! }

type ViPhamRangBuoc {
  ma: String!          # RB-01..RB-11
  muc: MucRangBuoc!
  maThongBao: String!  # E8030.. / W8032..
  nhanVienId: Int  ngay: LocalDate  caId: Int
  chiTiet: [String!]   # tham số hiển thị (giờ nghỉ thực tế, mã đơn…)
}

type OLich {                       # một ô NV × ngày
  id: Int  ngay: LocalDate!  ca: Ca  trangThai: TrangThaiLich  nguon: NguonLich
  kipId: Int  daThayDoiSauCongBo: Boolean!  nghiCoDon: BuoiNghiTrongNgay   # M4: SANG/CHIEU/CA_NGAY
  laNgayLe: Boolean!  viPham: [ViPhamRangBuoc!]!  rowVersion: String
}
type HangLich { nhanVien: NhanVienTomTat!  kip: Kip  o: [OLich!]! }
type DinhBienNgay { ngay: LocalDate!  caId: Int!  soNguoi: Int!  toiThieu: Int! }
type LuoiLich {
  hang: [HangLich!]!  dinhBien: [DinhBienNgay!]!  ngayLe: [NgayLe!]!
  soChan: Int!  soCanhBao: Int!  coTheSua: Boolean!  kyDaChot: [LocalDate!]!
}

type NgayCong {
  id: Int!  nhanVien: NhanVienTomTat!  ngay: LocalDate!  ca: Ca!
  gioVaoThucTe: DateTime  gioRaThucTe: DateTime  phutDiMuon: Int!  phutVeSom: Int!
  gioLamThucTe: Decimal!  gioDem: Decimal!  gioOTPhatSinh: Decimal!  gioOTCongNhan: Decimal!
  soCong: Decimal!  soCongNghi: Decimal!  trangThai: TrangThaiNgayCong!  laNhapTay: Boolean!
  canhBao: [String!]!  log: [LogChamCong!]!  giaiTrinh: DonGiaiTrinhChamCong
  thaoTac: ThaoTacNgayCong!  thoiDiemTinh: DateTime!
}
type ThaoTacNgayCong { giaiTrinh: Boolean!  nhapTay: Boolean!  lapPhieuOTLe: Boolean! }
type LogChamCong { id: Int!  thoiDiem: DateTime!  nguon: NguonChamCong!  ngayGhiNhan: LocalDate  lyDo: String  nguoiTao: String }

type DonDoiCa implements DonTuChung {
  # + trường DonTuChung (M4)
  lichA: OLich!  nhanVienNhan: NhanVienTomTat!  lichB: OLich      # null = nhường ca
  laNhuongCa: Boolean!  thoiDiemNguoiNhanDongY: DateTime  choNguoiNhan: Boolean!
}
type DonGiaiTrinhChamCong implements DonTuChung {
  ngayCong: NgayCong!  gioVaoDeNghi: DateTime  gioRaDeNghi: DateTime
}
# ThaoTacDon (M4) thêm: dongYNhanCa, tuChoiNhanCa

type LichSuImport {
  id: Int!  tenFile: String!  thoiDiem: DateTime!  nguoiTao: String!
  soDongHopLe: Int!  soDongLoi: Int!  loi: [LoiDongImport!]!   # tối đa 200 dòng đầu
}
type LoiDongImport { dong: Int!  cot: String  ma: String! }      # L01..L07

type DongBangCong {
  nhanVien: NhanVienTomTat!  boPhanId: Int!  nhomLaoDong: NhomLaoDong!  trangThai: TrangThaiBangCong!
  congChuan: Decimal!  congThucTe: Decimal!  congPhepNam: Decimal!  congNghiBu: Decimal!  congNghiLe: Decimal!
  congViecRiengCoLuong: Decimal!  congKhongLuong: Decimal!  congOmDauThaiSan: Decimal!  congVangKhongPhep: Decimal!
  tongPhutDiMuon: Int!  tongPhutVeSom: Int!  gioLamThucTe: Decimal!  gioDem: Decimal!
  gioOT150: Decimal!  gioOT200: Decimal!  gioOT300: Decimal!  gioOTDem: Decimal!
  gioOTPhatSinhChuaPhieu: Decimal!  soNgayThieuCham: Int!  canhBao: [String!]!
}
type TrangThaiBoPhanBangCong {
  boPhan: BoPhanTomTat!  soNhanVien: Int!  daXacNhan: Boolean!  nguoiXacNhan: String
  thoiDiemXacNhan: DateTime  ghiChu: String  soCanhBao: Int!  rowVersion: String
}
type TrangThaiBangCongKy {
  nam: Int!  thang: Int!  trangThaiKy: TrangThaiKyLuong!  hanXacNhan: LocalDate
  thoiDiemTongHop: DateTime  boPhan: [TrangThaiBoPhanBangCong!]!
  dieuKienChot: [DieuKienChot!]!                 # 02 §7.3 – từng dòng đạt / chưa
}
type DieuKienChot { ma: String!  dat: Boolean!  chan: Boolean!  soLuong: Int! }
type DongDoiSoat { ma: String!  chan: Boolean!  nhanVien: NhanVienTomTat  ngay: LocalDate  giaTriBangCong: Decimal  giaTriNguon: Decimal  maThongBao: String! }
```

## 2. Query

### 2.1 Danh mục (5A)

| Query | Tham số | Trả về | Quyền / phạm vi |
|---|---|---|---|
| `danhSachCa` | `boPhanId, baoGomNgung = false` | `[Ca!]!` (dùng chung + của bộ phận) | `CA.XEM` B / T |
| `chiTietCa` | `id!` | `Ca` | `CA.XEM` |
| `danhSachMauXoayVong` | `boPhanId` | `[MauXoayVong!]!` | `CA.XEM` B / T |
| `chiTietMauXoayVong` | `id!` | `MauXoayVong` | `CA.XEM` |
| `danhSachKip` | `boPhanId` | `[Kip!]!` | `CA.XEM` B / T |
| `danhSachDinhBien` | `boPhanId!` | `[DinhBien!]!` | `CA.XEM` B / T |

### 2.2 Lịch (5B)

| Query | Tham số | Trả về | Quyền / phạm vi |
|---|---|---|---|
| `lichLamViecBoPhan` | `boPhanId!, tuNgay!, denNgay!` (≤ 62 ngày, E8010), `kipId, timKiem` + paging theo NV (mặc định 50) | `LuoiLich!` | `LICH.XEM` B / T |
| `xemTruocSinhLich` | `input: SinhLichInput!` (boPhanId, kipIds, tuNgay, denNgay, ghiDeNhap) | `KetQuaSinhLich!` (soThem, soCapNhat, soBoQua, viPham) | `LICH.QUAN_LY` B / T |
| `kiemTraRangBuocLich` | `boPhanId!, tuNgay!, denNgay!, thayDoi: [OLichInput!]` (giả định) | `[ViPhamRangBuoc!]!` | `LICH.XEM` B / T |
| `kiemTraDinhBien` | `boPhanId!, tuNgay!, denNgay!` | `[DinhBienNgay!]!` (chỉ ngày thiếu) | `LICH.XEM` B / T |
| `lichCuaToi` | `tuNgay!, denNgay!` (≤ 62) | `[OLich!]!` (chỉ DA_CONG_BO / DA_KHOA) | Đăng nhập, có `nhanVienId` (`LICH.XEM` C) |
| `chiTietDonDoiCa` | `id!` | `DonDoiCa` | `DON.XEM` theo phạm vi, hoặc là người nhận |
| `doiCaChoToiDongY` | paging | `DonDoiCaConnection` | Đăng nhập (người nhận) |

### 2.3 Chấm công (5C)

| Query | Tham số | Trả về | Quyền / phạm vi |
|---|---|---|---|
| `tepMauImportChamCong` | – | `TepXuat!` | `CHAM_CONG.IMPORT` |
| `danhSachLichSuImport` | `tuNgay, denNgay` + paging | `LichSuImportConnection` | `CHAM_CONG.XEM` T |
| `chiTietLichSuImport` | `id!` | `LichSuImport` | `CHAM_CONG.XEM` T |
| `bangChamCongNgay` | `ngay!, boPhanId, trangThai: [TrangThaiNgayCong!], timKiem` + paging (50) | `NgayCongConnection` + `tongTheoTrangThai`, `coMatNgayNghi: [NhanVienTomTat!]!` | `CHAM_CONG.XEM` B / T |
| `chiTietNgayCong` | `id!` | `NgayCong` | `CHAM_CONG.XEM` C / B / T |
| `congCuaToi` | `nam!, thang!` | `CongThangCuaToi!` (`ngay: [NgayCong!]!`, `tong: DongBangCong`) | Đăng nhập (`CHAM_CONG.XEM` C) |
| `chiTietDonGiaiTrinh` | `id!` | `DonGiaiTrinhChamCong` | `DON.XEM` theo phạm vi |
| `goiYGioOT` | `phieuOTId!` | `GoiYGioOT` (vaoThucTe, raThucTe, gioBatDauGoiY, gioKetThucGoiY: `LocalTime`) | `DON.DUYET` B / T |

### 2.4 Bảng công (5D)

| Query | Tham số | Trả về | Quyền / phạm vi |
|---|---|---|---|
| `bangCongThang` | `nam!, thang!, boPhanId, timKiem, chiCoCanhBao` + paging (50) | `DongBangCongConnection` | `BANG_CONG.XEM` B / T |
| `trangThaiBangCong` | `nam!, thang!` | `TrangThaiBangCongKy!` (TBP: chỉ bộ phận mình) | `BANG_CONG.XEM` B / T |
| `xuatBangCongThang` | `nam!, thang!, boPhanId` | `TepXuat!` (.xlsx) | `BANG_CONG.XEM` B / T |
| `doiSoatBangCong` | `nam!, thang!, boPhanId, chiChan: Boolean = false` + paging (50) | `DongDoiSoatConnection` + `tongTheoMa: [SoLuongTheoMa!]!` (02 §7.5) | `BANG_CONG.XEM` B / T |
| `xuatDoiSoatBangCong` | `nam!, thang!, boPhanId` | `TepXuat!` (.xlsx) | `BANG_CONG.XEM` T |

Bổ sung vào API có sẵn:
- `tongQuanDashboard.hangChoDuyet`: bật `DOI_CA`, `GIAI_TRINH_CHAM_CONG`, `BANG_CONG` (`DaTrienKhai = true`).
- `donCuaToi` / `donChoDuyet` nhận thêm `LoaiDon.DOI_CA`, `GIAI_TRINH_CHAM_CONG`.
- `theCaNhan`: thêm `caHomNay: OLich`.

## 3. Mutation – danh mục (5A)

| Mutation | Input chính | Quyền | Lỗi |
|---|---|---|---|
| `taoCa` | ma, ten, boPhanId?, laCaNghi, soCongQuyDoi, doanGio: [{gioBatDau, gioKetThuc}] (1–2), phutNghiGiuaCa, nghiGiuaCaTinhCong, dungSaiDiMuonPhut, dungSaiVeSomPhut, mauHienThi | `CA.QUAN_LY` (B: chỉ ca của bộ phận) | E8001, E8002, E8003, E8008; trả `canhBao` W8001 |
| `capNhatCa` | id, rowVersion, (như trên trừ `ma`) | `CA.QUAN_LY` | E8002, E8003; W8001, W8009 (ca đang dùng ⇒ tính lại ngày công kỳ mở) |
| `ngungCa` | id, rowVersion, dangHoatDong | `CA.QUAN_LY` | E8009 (ca đang dùng trong mẫu / lịch tương lai) |
| `taoMauXoayVong` | ma, ten, boPhanId?, soNgayChuKy, chiTiet: [{ngayThu, caId}], moTa | `CA.QUAN_LY` | E8004, E8005 |
| `capNhatMauXoayVong` | id, rowVersion, ten, chiTiet, moTa | `CA.QUAN_LY` | E8005; W8002 (mẫu đang dùng – chỉ áp dụng cho lần sinh sau) |
| `taoKip` | ma, ten, boPhanId, mauXoayVongId, ngayBatDauChuKy | `CA.QUAN_LY` B / T | E8006 |
| `capNhatKip` | id, rowVersion, ten, mauXoayVongId, ngayBatDauChuKy | `CA.QUAN_LY` B / T | – |
| `ganKipNhanVien` | kipId, nhanVienIds (thay toàn bộ danh sách) | `CA.QUAN_LY` B / T | E8007 (`chiTiet` = mã NV) |
| `luuDinhBien` | boPhanId, dong: [{caId, loaiNgay, soNguoiToiThieu}] (thay toàn bộ) | `CA.QUAN_LY` B / T | DU_LIEU_KHONG_HOP_LE |

`ngungCa` có `dangHoatDong = true` để kích hoạt lại.

## 4. Mutation – lịch & đổi ca (5B)

| Mutation | Input chính | Quyền | Lỗi / kết quả |
|---|---|---|---|
| `sinhLichTheoMau` | `SinhLichInput` | `LICH.QUAN_LY` B / T | E8010, E7005; trả `KetQuaSinhLich` |
| `sinhLichHanhChinh` | tuNgay, denNgay, boPhanId? | `LICH.QUAN_LY` T | E8010, E7005; trả số dòng |
| `phanCaNhanVien` | o: [{nhanVienId, ngay, caId (null = xóa), rowVersion?}] (≤ 500), lyDo? | `LICH.QUAN_LY` B / T | Trả `[KetQuaOLich!]!` (nhanVienId, ngay, thanhCong, loi, viPham) – lỗi theo ô: E8011, E8030–E8034, E8039, E7005, E7026 |

> Bổ sung 2026-12-26 (D-M5-16): `Ca.laCaHanhChinh: Boolean!`, `TaoCaInput` / `CapNhatCaInput.laCaHanhChinh: Boolean` (chỉ HR), `HangLich.nhomLaoDong: NhomLaoDong!`; lỗi theo ô thêm E8044 / W8043; `deNghiDoiCa` / `dongYDoiCa` thêm E8045; `ungVienDoiCa` loại NV BO. API đợt 5F: [định biên](analyze/dinh-bien-theo-mua-tu-dong-api-analysis.md) §7, [phân ca tự động](analyze/phan-ca-tu-dong-api-analysis.md) §7.

| `congBoLich` | boPhanId, tuNgay, denNgay, xacNhanCanhBao: Boolean = false | `LICH.QUAN_LY` B / T | E8012 (`chiTiet` = số ô chặn); `xacNhanCanhBao = false` và có W ⇒ trả `loi` Q8001 + `canhBao`; thành công ⇒ số dòng |
| `deNghiDoiCa` | lichLamViecId, nhanVienNhanId, lichLamViecDoiId?, lyDo | `DON.TAO` C | E8013, E8014, E8015, E8016, E7005 |
| `dongYDoiCa` | id, rowVersion | Người nhận | E7006, E8016 |
| `tuChoiNhanCa` | id, rowVersion, lyDo? | Người nhận | E7006 |
| `duyetDoiCa` | id, rowVersion, yKien? | `DON.DUYET` B / T | E7006, E7007, E8016, E8019 (chưa có người nhận đồng ý), lỗi xung đột `rowVersion` của dòng lịch |
| `tuChoiDoiCa` | id, rowVersion, lyDo! | `DON.DUYET` B / T | E7006, E7026 |
| `huyDoiCa` | id, rowVersion | Người gửi | E7006 |

`duyetNhieuDon` (M4) **không** nhận đơn đổi ca. Lý do: đổi ca phải kiểm ràng buộc theo từng đơn.

## 5. Mutation – chấm công (5C)

| Mutation | Input chính | Quyền | Lỗi / kết quả |
|---|---|---|---|
| `importLogChamCong` | tep: Upload! | `CHAM_CONG.IMPORT` | E8017, E8018, E8020 (tệp sai định dạng / > 5 MB); trả `LichSuImport` (kể cả khi có dòng lỗi) |
| `nhapChamCongThuCong` | nhanVienId, ngay, gioVao: DateTime?, gioRa: DateTime?, lyDo! | `CHAM_CONG.SUA` B / T | E8021, E8026, E8027 (ngày không có ca), E7005, E7026 |
| `tinhLaiNgayCong` | boPhanId?, tuNgay, denNgay (≤ 31) | `CHAM_CONG.SUA` B / T | E7005 (bỏ qua ngày kỳ đóng – trả số ngày bỏ qua) |
| `guiGiaiTrinhChamCong` | ngayCongId, gioVaoDeNghi?, gioRaDeNghi?, lyDo!, taiLieu: Upload? | `DON.TAO` C | E8021, E8023–E8026, E7005 |
| `duyetGiaiTrinh` | id, rowVersion, yKien? | `DON.DUYET` B / T | E7006, E7007, E7005 |
| `tuChoiGiaiTrinh` | id, rowVersion, lyDo! | `DON.DUYET` B / T | E7006, E7026 |
| `huyGiaiTrinh` | id, rowVersion | Người gửi | E7006 |

**Đổi trên API M4:** `xacNhanGioOT` thêm `ghiChu: String`.
- Trả `canhBao` W8020 (giờ xác nhận lệch giờ quét > 5') và W8021 (không có log).
- E8022 khi có W8020 mà thiếu `ghiChu`.
- Không đổi kiểu payload `KetQuaPhieuOT { phieu, canhBao }`.

**Đổi trên API M4 (phân tích bổ sung, Q-M5-28, Q-M5-32):**
- `tinhSoNgayNghi` / `guiDonNghiPhep` / `duyetDon`: đơn cả ngày cho ngày có log đủ vào / ra ⇒ thêm W8042 vào `canhBao` (không chặn). Duyệt đơn ⇒ giải trình chờ cùng ngày tự hủy.
- `taoPhieuOT`: người có `DON.TAO` phạm vi T được lập phiếu có ngày OT quá `OT_PHIEU_SAU_SO_NGAY` khi kỳ còn mở; bắt buộc `lyDo` (E7026), trả `canhBao` W8056. NV / TBP giữ E7011. Trần OT giữ nguyên (E7013–E7015).

## 6. Mutation – bảng công (5D)

| Mutation | Input chính | Quyền | Lỗi / kết quả |
|---|---|---|---|
| `tongHopBangCong` | nam, thang, boPhanId? | `BANG_CONG.XEM` T, hoặc B cho bộ phận mình | E7006 (kỳ không mở); trả `TrangThaiBangCongKy` |
| `xacNhanBangCongBoPhan` | nam, thang, boPhanId, ghiChu?, rowVersion? | `BANG_CONG.XAC_NHAN` B | E7006, E8053 (đã xác nhận); trả `TrangThaiBoPhanBangCong` |
| `chotBangCong` | nam, thang, lyDo?, xacNhanCanhBao = false | `BANG_CONG.CHOT` | E7006, E7021, E8050, E8051, E8054, E7026; `xacNhanCanhBao = false` và có W ⇒ `loi` Q8002 + `canhBao` W8052; thành công ⇒ N8050 |
| `moKhoaBangCong` | nam, thang, lyDo! | `BANG_CONG.MO_KHOA` | E7006, E7026 |

- `chotKyDonTu` / `moKhoaKyDonTu` (M4) **giữ nguyên chữ ký**, nội bộ gọi `ChotKyService` (02 §7.3).
- Từ 5D, `chotKyDonTu` áp dụng cả điều kiện 3–4. Đây là thay đổi hành vi có kiểm hồi quy M4 (TC-M4 chốt kỳ phải cập nhật: dữ liệu test cần xác nhận bộ phận hoặc dùng sau hạn + lý do). ⚖️ Q-M5-09.

## 7. Giao diện nội bộ (không phải GraphQL)

```csharp
// Cài đặt interface M4 – đăng ký thay LichQuyUocService
public sealed class LichPhanCaNguon : ILichLamViecNguon { /* 02 §6.1 */ }
public sealed class GioThucTeNguon : IGioThucTeNguon { /* 02 §6.2 */ }

// Mới – M4 gọi sau commit khi đơn / phiếu / ngày lễ thay đổi (M4 đăng ký NoOp nếu thiếu M5)
public interface INgayCongThayDoi
{
    Task DanhDauAsync(IReadOnlyCollection<int> nhanVienIds, DateOnly tuNgay, DateOnly denNgay, CancellationToken ct);
    Task DanhDauTatCaAsync(DateOnly ngay, CancellationToken ct);   // ngày lễ
}

// Hàm thuần (Application/Services/ChamCong) – test đơn vị
public static class GioCa { public static KhoangCa Tinh(CaDuLieu ca, DateOnly ngay); }
public static class TinhNgayCong { public static KetQuaNgayCong Tinh(DauVaoNgayCong v, ThamSoChamCong t); }
public static class RangBuocLich { public static IReadOnlyList<ViPham> Kiem(DuLieuRangBuoc d, IEnumerable<OLichDuKien> o); }
public static class SinhLich { public static IReadOnlyList<OLichDuKien> TheoMau(KipDuLieu k, DateOnly tu, DateOnly den); }
public static class CongChuan { public static decimal Tinh(NhomLaoDong nhom, DateOnly tu, DateOnly den); }
```

- DataLoader: `CaTheoIdDataLoader`, `NhanVienTomTatDataLoader` (có sẵn) cho `OLich.ca` và `NgayCong.nhanVien`.
- Field lồng nặng gắn `[Cost(10)]` theo quy ước hiện có.
- `LuoiLich` trả theo lô một truy vấn / bảng, không qua DataLoader từng ô.

## 8. Bảng mã lỗi & thông báo (dải 8xxx)

Backend trả `ma` dạng chuỗi ổn định; FE ánh xạ sang mã TB trong `frontend/src/i18n/maThongBao.ts` (vi / en / fr). Lỗi chung dùng lại: `KHONG_DU_QUYEN`, `KHONG_TIM_THAY`, `DU_LIEU_KHONG_HOP_LE`, xung đột `rowVersion`, E7005 (kỳ đã chốt), E7006 (sai trạng thái), E7007 (tự duyệt), E7021 (việc dở M4), E7026 (thiếu lý do).

| Mã BE | Mã TB | Khi nào |
|---|---|---|
| `CA_DA_TON_TAI` | E8001 | Trùng mã ca |
| `DOAN_GIO_CHONG_NHAU` | E8002 | Đoạn chồng / đoạn 2 không sau đoạn 1 / > 2 đoạn |
| `CA_VUOT_24_GIO` | E8003 | Đầu → cuối > 24h |
| `MAU_DA_TON_TAI` | E8004 | Trùng mã mẫu |
| `MAU_THIEU_NGAY` | E8005 | Thiếu / thừa ngày 1..N hoặc ca không hợp lệ |
| `KIP_DA_TON_TAI` | E8006 | Trùng mã kíp trong bộ phận |
| `NHAN_VIEN_KHONG_HOP_LE_CHO_KIP` | E8007 | NV không xoay ca / khác bộ phận / đã nghỉ |
| `CA_NGHI_CO_DOAN_GIO` | E8008 | Ca nghỉ có đoạn giờ, hoặc ca làm không có đoạn |
| `CA_DANG_SU_DUNG` | E8009 | Ngừng ca đang dùng |
| `KHOANG_NGAY_QUA_DAI` | E8010 | Khoảng > `LICH_SINH_TOI_DA_NGAY` (hoặc 31 với tính lại) |
| `KHONG_SUA_LICH_DA_QUA` | E8011 | TBP sửa dòng lịch ngày đã qua |
| `LICH_CON_VI_PHAM_CHAN` | E8012 | Công bố khi còn ⛔ |
| `LICH_DOI_CA_KHONG_HOP_LE` | E8013 | Dòng lịch không thuộc mình / chưa công bố / ngày đã qua |
| `NGUOI_NHAN_KHONG_HOP_LE` | E8014 | Người nhận là mình / khác bộ phận / đã nghỉ / (nhường) đã có ca |
| `DA_CO_DON_DOI_CA_CHO` | E8015 | Trùng đơn chờ trên cùng dòng |
| `DOI_CA_VI_PHAM_RANG_BUOC` | E8016 | Sau đổi có ⛔ (`chiTiet` = mã RB) |
| `TEP_SAI_MAU` | E8017 | Tiêu đề cột sai |
| `TEP_QUA_NHIEU_DONG` | E8018 | > `CC_IMPORT_TOI_DA_DONG` |
| `CHUA_CO_NGUOI_NHAN_DONG_Y` | E8019 | TBP duyệt khi người nhận chưa đồng ý |
| `TEP_KHONG_HOP_LE` | E8020 | Không phải .xlsx / > 5 MB / hỏng |
| `GIO_RA_TRUOC_GIO_VAO` | E8021 | Ra ≤ vào |
| `THIEU_GHI_CHU_LECH_GIO` | E8022 | Xác nhận giờ OT lệch giờ quét mà thiếu ghi chú |
| `NGAY_CONG_KHONG_CAN_GIAI_TRINH` | E8023 | Trạng thái không thuộc nhóm được giải trình |
| `QUA_HAN_GIAI_TRINH` | E8024 | Quá `CC_GIAI_TRINH_HAN_NGAY` |
| `DA_CO_GIAI_TRINH_CHO` | E8025 | |
| `THIEU_GIO_DE_NGHI` | E8026 | Không có giờ vào lẫn giờ ra |
| `NGAY_KHONG_CO_CA` | E8027 | Nhập tay ngày không có ca làm |
| `RB_CHONG_CA` | E8030 | RB-01 |
| `RB_NGHI_GIUA_CA` | E8031 | RB-02 |
| `RB_TRUNG_NGHI_PHEP` | E8032 | RB-03 cả ngày |
| `RB_NGOAI_THOI_GIAN_LAM_VIEC` | E8033 | RB-04 |
| `RB_KHONG_CO_HOP_DONG` | E8034 | RB-05 |
| `RB_CA_KHAC_BO_PHAN` | E8039 | RB-11 |
| `MAU_CO_CA_HANH_CHINH` | E8043 | Mẫu xoay vòng chứa ca hành chính (D-M5-16) |
| `RB_CA_SAI_NHOM_LAO_DONG` | E8044 | RB-12: BO + ca không phải HC / OFF; xoay ca + ca HC; BO + ngày lễ + ca HC |
| `DOI_CA_NHAN_VIEN_BO` | E8045 | Người gửi / nhận đổi ca thuộc nhóm BO |
| `RB_BO_VUOT_NGAY_HC_TUAN` | W8043 | RB-13: BO > 5 ngày HC trong tuần ISO |
| `CON_DON_CA_CHAM_CONG_CHO` | E8050 | Chốt khi còn đổi ca / giải trình chờ |
| `BO_PHAN_CHUA_XAC_NHAN` | E8051 | Chốt trước hạn khi còn bộ phận chưa xác nhận |
| `BANG_CONG_DA_XAC_NHAN` | E8053 | Xác nhận lặp |
| `DOI_SOAT_BANG_CONG_LECH` | E8054 | Chốt khi đối soát ĐS-01..03 lệch (`chiTiet` = mã ĐS, số dòng) |
| `BANG_CONG_CON_CANH_BAO` | Q8002 | `chotBangCong` còn cảnh báo khi `xacNhanCanhBao = false` (`chiTiet` = mã W8052 / W8055 / W7004) – bổ sung 5D, TIEN_DO §5d #1 |

| Mã TB | Loại | Nội dung (vi) |
|---|---|---|
| W8001 | Cảnh báo | Số công quy đổi lệch giờ chuẩn / 8 |
| W8002 | Cảnh báo | Mẫu đang dùng – chỉ áp dụng cho lần sinh lịch sau |
| W8009 | Cảnh báo | Ca đang dùng – ngày công kỳ mở sẽ được tính lại |
| W8020 / W8021 | Cảnh báo | Giờ OT lệch giờ quét / không có dữ liệu quét |
| W8032 | Cảnh báo | RB-03 nửa ngày nghỉ |
| W8035–W8038 | Cảnh báo | RB-06 chứng chỉ, RB-07 nghỉ tuần, RB-08 trần OT, RB-09 định biên |
| W8040 | Cảnh báo | Làm ngày lễ chưa có phiếu OT lễ |
| W8041 | Cảnh báo | Có mặt ngày nghỉ (không lịch / OFF) |
| W8042 | Cảnh báo | Đơn nghỉ cả ngày cho ngày đã có log đủ vào / ra |
| W8052 | Cảnh báo | Còn cảnh báo trước khi chốt (thiếu lịch, thiếu chấm, làm lễ chưa phiếu) |
| W8055 | Cảnh báo | Chốt khi còn ngày trong hạn lập phiếu OT bổ sung (ngày cuối kỳ) |
| W8056 | Cảnh báo | HR lập phiếu OT quá hạn `OT_PHIEU_SAU_SO_NGAY` |
| Q8001 | Xác nhận | Lịch còn cảnh báo – vẫn công bố? |
| Q8002 | Xác nhận | Bảng công còn cảnh báo – vẫn chốt? |
| N8001 | Thông báo | Đã công bố lịch |
| N8002 | Thông báo | Đã import: {hợp lệ} dòng hợp lệ, {lỗi} dòng lỗi |
| N8003 | Thông báo | Đã xác nhận bảng công bộ phận |
| N8050 | Thông báo | Đã chốt bảng công kỳ {thang}/{nam} |

Mã dòng import `L01…L07` (02 §9) là mã báo cáo, FE dịch qua `chamCong.loiDong.*`, không thuộc danh mục thông báo.

## 9. Ma trận quyền ↔ API (tóm tắt)

| Quyền | Query | Mutation |
|---|---|---|
| `CA.XEM` | danhSachCa, chiTietCa, danhSachMauXoayVong, chiTietMauXoayVong, danhSachKip, danhSachDinhBien | – |
| `CA.QUAN_LY` | – | taoCa, capNhatCa, ngungCa, taoMauXoayVong, capNhatMauXoayVong, taoKip, capNhatKip, ganKipNhanVien, luuDinhBien |
| `LICH.XEM` | lichLamViecBoPhan, kiemTraRangBuocLich, kiemTraDinhBien, lichCuaToi (C) | – |
| `LICH.QUAN_LY` | xemTruocSinhLich | sinhLichTheoMau, sinhLichHanhChinh (T), phanCaNhanVien, congBoLich |
| `DON.TAO` / `DON.DUYET` / người nhận | chiTietDonDoiCa, doiCaChoToiDongY, chiTietDonGiaiTrinh, goiYGioOT | deNghiDoiCa, dongYDoiCa, tuChoiNhanCa, duyetDoiCa, tuChoiDoiCa, huyDoiCa, guiGiaiTrinhChamCong, duyetGiaiTrinh, tuChoiGiaiTrinh, huyGiaiTrinh |
| `CHAM_CONG.XEM` | bangChamCongNgay, chiTietNgayCong, congCuaToi (C), danhSachLichSuImport, chiTietLichSuImport | – |
| `CHAM_CONG.SUA` | – | nhapChamCongThuCong, tinhLaiNgayCong |
| `CHAM_CONG.IMPORT` | tepMauImportChamCong | importLogChamCong |
| `BANG_CONG.XEM` | bangCongThang, trangThaiBangCong, xuatBangCongThang, doiSoatBangCong, xuatDoiSoatBangCong (T) | tongHopBangCong |
| `BANG_CONG.XAC_NHAN` | – | xacNhanBangCongBoPhan |
| `BANG_CONG.CHOT` / `MO_KHOA` | – | chotBangCong / moKhoaBangCong (+ chotKyDonTu / moKhoaKyDonTu M4) |

Phạm vi B: lọc theo `BoPhanId` của người dùng (và bộ phận làm việc `LichLamViec.BoPhanLamViecId` khi điều động – chỉ xem). Phạm vi C: `nhanVienId` của người dùng. Kiểm ở service, không chỉ ở FE.
