# 04 – Thiết kế API – Module 4

> Căn cứ: [01](01-dac-ta-yeu-cau.md), [02](02-thiet-ke-nghiep-vu.md), [03](03-thiet-ke-csdl.md) · Quy ước kế thừa M2–M3 (`backend/schema.graphql`): HotChocolate 16, mutation trả `{ ketQua, loi: [LoiNghiepVu] }` (`ma`, `message`, `chiTiet`), `LocalDate` cho ngày, `DateTime` (UTC) cho thời điểm, `rowVersion: String!` khi đổi trạng thái, danh sách dùng cursor paging (`first/after`, mặc định 25), `@authorize(policy: "<MÃ QUYỀN>")`, lọc phạm vi B / C trong service.
> Trạng thái: **chờ duyệt** – tất cả API dưới đây là **Planned**.
> v0.13 (2026-12-24): thêm **kỳ phép năm** – type `KyPhepNam`, 2 query, 4 mutation (§4), mã E7029–E7032, W7010 ([analyze/ky-phep-nam.md](analyze/ky-phep-nam.md)).

## 1. Kiểu chính

```graphql
enum LoaiNghi { PHEP_NAM NGHI_BU NGHI_LE VIEC_RIENG_CO_LUONG OM_DAU THAI_SAN KHONG_LUONG }
enum TraLuongNghi { DOANH_NGHIEP BAO_HIEM_XA_HOI KHONG_LUONG }
enum DonViNghi { NUA_NGAY NGAY GIO }
enum CachDemNgayNghi { NGAY_LAM_VIEC NGAY_LICH }
enum BuoiNghi { CA_NGAY SANG CHIEU }
enum LoaiNgayLe { THEO_LUAT NGHI_BU_LE CONG_TY }
enum LoaiQuyNghi { PHEP_NAM NGHI_BU }
enum LoaiButToanNghi { CAP_PHEP TAM_GIU HOAN_TAM_GIU TRU HOAN_LAI HUY_PHEP_TON QUY_DOI_OT CHUYEN_TIEN_HET_HAN THANH_TOAN_NGHI_VIEC DIEU_CHINH }
enum TrangThaiDon { CHO_DUYET TBP_DA_DUYET CHO_GM_DUYET DA_DUYET TU_CHOI DA_HUY }
enum LoaiOT { NGAY_THUONG NGAY_NGHI_TUAN NGAY_LE }
enum HinhThucBuOT { TRA_TIEN NGHI_BU }
enum LoaiNgayLich { LAM_VIEC NGHI_TUAN LE KHONG_THUOC_NHAN_SU }

type LoaiNghiPhep {
  id: Int!  ma: String!  ten: String!  nhom: LoaiNghi!  traLuong: TraLuongNghi!
  quyTru: LoaiQuyNghi  donViToiThieu: DonViNghi!  gioiHanNgay: Decimal
  cachDemNgay: CachDemNgayNghi!  canGiayTo: Boolean!  nguongCap2Ngay: Decimal
  thuTu: Int!  dangSuDung: Boolean!  daSuDung: Boolean!  rowVersion: String!
}

type NgayLe { id: Int!  ngay: LocalDate!  ten: String!  loai: LoaiNgayLe!  daChot: Boolean!  rowVersion: String! }

type NgayTrongDon { ngay: LocalDate!  loaiNgay: LoaiNgayLich!  buoi: BuoiNghi  soNgay: Decimal!  soGio: Decimal  tinh: Boolean! }

type PhanBoQuy { quy: LoaiQuyNghi!  namPhep: Int  nguonId: Int  hanDung: LocalDate  soLuong: Decimal! }

type XemTruocDonNghi {
  ngay: [NgayTrongDon!]!          # mọi ngày trong khoảng, tinh = false với ngày lễ / nghỉ tuần
  tongNgay: Decimal!  tongGio: Decimal
  phanBo: [PhanBoQuy!]!           # trống nếu loại không trừ quỹ
  soDuSauDon: Decimal
  canDuyetCap2: Boolean!
  canhBao: [String!]!             # mã W7xxx
  loi: [LoiNghiepVu!]!            # lỗi sẽ gặp nếu gửi (E7xxx) – để FE hiện trước
}

interface DonTuChung {             # đơn nghỉ & phiếu OT dùng chung hàng chờ
  id: Int!  loaiDon: LoaiDon!  nhanVien: NhanVienTomTat!  nguoiLap: NhanVienTomTat
  trangThai: TrangThaiDon!  ngayGui: DateTime!  lyDo: String  canDuyetCap2: Boolean!
  lichSu: [LichSuDuyet!]!  thaoTac: ThaoTacDon!  rowVersion: String!
}

type ThaoTacDon { duyet: Boolean!  tuChoi: Boolean!  huy: Boolean!  rutNgan: Boolean!  doiThoiGian: Boolean!  xacNhanGio: Boolean!  doiNghiBu: Boolean! }

type DonNghiPhep implements DonTuChung {
  # + trường của DonTuChung
  loaiNghiPhep: LoaiNghiPhep!  tuNgay: LocalDate!  denNgay: LocalDate!
  buoiBatDau: BuoiNghi!  buoiKetThuc: BuoiNghi!  soNgay: Decimal!  soGio: Decimal
  ngay: [NgayTrongDon!]!  giayTo: TaiLieuTomTat  butToan: [ButToanNghi!]!
}

type PhanDoanOT { tuLuc: DateTime!  denLuc: DateTime!  ngayLich: LocalDate!  loaiNgay: LoaiOT!  laDem: Boolean!  soGio: Decimal!  heSo: Decimal! }

type PhieuOT implements DonTuChung {
  # + trường của DonTuChung
  ngayOT: LocalDate!  thoiDiemBatDau: DateTime!  thoiDiemKetThuc: DateTime!
  thoiDiemBatDauThucTe: DateTime  thoiDiemKetThucThucTe: DateTime
  soGio: Decimal!  soGioDem: Decimal!  gioCongNhan: Decimal  daXacNhanGio: Boolean!
  loaiOT: LoaiOT!  hinhThucBu: HinhThucBuOT!  laLamLeTrongCa: Boolean!
  phanDoan: [PhanDoanOT!]!  gioQuyDoi: Decimal!   # Σ giờ × hệ số
}

type TranOT { gioThang: Decimal!  tranThang: Decimal!  gioNam: Decimal!  tranNam: Decimal!  gioNgay: [GioOTNgay!]! }
type GioOTNgay { ngay: LocalDate!  gio: Decimal!  tran: Decimal! }
type XemTruocPhieuOT { nhanVienId: Int!  phanDoan: [PhanDoanOT!]!  tran: TranOT!  canDuyetCap2: Boolean!  canhBao: [String!]!  loi: [LoiNghiepVu!]! }

type HangLichNghi { nhanVien: NhanVienTomTat!  nhomLaoDong: NhomLaoDong!  phepConLai: Decimal  ngayKhongLamViec: [NgayKhongLamViec!]!  don: [DonTrenLich!]! }
type NgayKhongLamViec { ngay: LocalDate!  loai: LoaiNgayLich! }     # chỉ ngày nghỉ tuần / lễ trong khoảng
type DonTrenLich {
  id: Int!  loaiNghiPhep: LoaiNghiPhep!  tuNgay: LocalDate!  denNgay: LocalDate!
  buoiBatDau: BuoiNghi!  buoiKetThuc: BuoiNghi!  soNgay: Decimal!  soGio: Decimal
  trangThai: TrangThaiDon!  doiThoiGian: Boolean!  rowVersion: String!
}
type SoNguoiNghiNgay { ngay: LocalDate!  soNguoi: Int!  vuotNguong: Boolean! }

type ButToanNghi {
  id: Int!  loaiQuy: LoaiQuyNghi!  loaiButToan: LoaiButToanNghi!  soLuong: Decimal!
  namPhep: Int  ngayHieuLuc: LocalDate!  ngayHetHan: LocalDate  donTuId: Int
  butToanGocId: Int  ghiChu: String  ngayTao: DateTime!  nguoiTao: String
}

type NguonNghiBu { butToanId: Int!  ngayHieuLuc: LocalDate!  hanDung: LocalDate!  conLai: Decimal!  donTuId: Int }

type SoDuNghi {
  nhanVien: NhanVienTomTat!
  namPhep: Int!  dinhMuc: Decimal!  daCap: Decimal!  daDung: Decimal!  choDuyet: Decimal!  conLai: Decimal!
  tonNamTruoc: Decimal!  hanTon: LocalDate
  nghiBuConLai: Decimal!  nghiBuDuKien: Decimal!  nghiBuSapHetHan: Decimal!
  nguonNghiBu: [NguonNghiBu!]!
}

type DongTongHopThang {
  nhanVien: NhanVienTomTat!
  ngayNghiTheoLoai: [SoLuongTheoMa!]!     # mã LoaiNghiPhep → số ngày
  gioOT: [GioOTTheoLoai!]!                 # loaiNgay × laDem → giờ, giờ × hệ số
  gioNghiBuQuyDoi: Decimal!  gioPhanChenh: Decimal!  gioHetHanChuyenTien: Decimal!
  ngayPhepThanhToan: Decimal!  gioBuThanhToan: Decimal!
  ngayPhepTonQuyDoi: Decimal!            # v0.13 – Σ QuyDoiTienPhepTon gắn kỳ lương tháng này
  thieuGiayTo: Int!
}
type TrangThaiKyDonTu { nam: Int!  thang: Int!  tuNgay: LocalDate!  denNgay: LocalDate!  trangThai: TrangThaiKyLuong!  thoiDiemChot: DateTime  donChoDuyet: Int!  phieuChuaXacNhan: Int!  donThieuGiayTo: Int! }

# v0.13 – kỳ phép năm
enum TrangThaiKyPhep { MO  DA_CHOT_NAM  DA_CHOT_TON }
enum BuocChotKyPhep { CHOT_NAM  CHOT_TON }
type KyPhepNam {
  id: Int!  nam: Int!  trangThai: TrangThaiKyPhep!  hanTon: LocalDate!
  thoiDiemChotNam: DateTime  nguoiChotNam: String  thoiDiemChotTon: DateTime  nguoiChotTon: String
  kyLuongQuyDoi: TrangThaiKyDonTu  ghiChu: String
  soNhanVien: Int!  tongTonChuyen: Decimal!  tongQuyDoiTien: Decimal!  rowVersion: String!
}
type DongChotKyPhep {
  nhanVien: NhanVienTomTat!
  dinhMuc: Decimal!  daCap: Decimal!  daDung: Decimal!  tonChuyen: Decimal!
  tonDaDung: Decimal  tonQuyDoiTien: Decimal       # CHOT_TON: số sẽ / đã quy đổi
  gioBuQuyDoi: Decimal!  gioBuDaDung: Decimal!  gioBuChuyenTien: Decimal!
  giaHanRieng: Boolean!  hanRieng: LocalDate       # NV gia hạn tồn riêng – bỏ qua khi chốt tồn
}
```

`NhanVienTomTat`, `TaiLieuTomTat`, `LichSuDuyet`, `TepXuat`, `TrangThaiKyLuong`, `LoaiDon` dùng lại / bổ sung type GraphQL cho entity sẵn có.

## 2. Query

| Query | Tham số | Trả về | Quyền / phạm vi |
|---|---|---|---|
| `danhSachLoaiNghi` | `baoGomNgung: Boolean = false` | `[LoaiNghiPhep!]!` | Đăng nhập |
| `danhSachNgayLe` | `nam: Int!` | `[NgayLe!]!` | Đăng nhập |
| `lichNghiTuanNhanVien` | `boPhanId: Int, tuNgay, denNgay: LocalDate!` | `[NgayNghiTuanNhanVien!]!` (NV xoay ca × ngày, nguồn: quy ước / khai báo) | `DON.DUYET` B / T |
| `tinhSoNgayNghi` | `input: TinhSoNgayNghiInput!` (donTuId? – xem trước khi đổi thời gian, nhanVienId?, loaiNghiPhepId, tuNgay, denNgay, buoi…, soGio?) | `XemTruocDonNghi!` | `DON.TAO` C / T |
| `soDuNghiCuaToi` | `nam: Int` | `SoDuNghi!` | Đăng nhập, có `nhanVienId` |
| `soDuNghiNhanVien` | `nhanVienId: Int!, nam: Int` | `SoDuNghi!` | `DON.XEM` B / T |
| `danhSachSoDuNghi` | `nam: Int!, boPhanId, timKiem, sapMatTon: Boolean, nghiBuSapHetHan: Boolean` + paging | `SoDuNghiConnection` | `DON.XEM` B / T |
| `soButToanNghi` | `nhanVienId: Int!, loaiQuy, namPhep` + paging | `ButToanNghiConnection` | `DON.XEM` C / B / T |
| `lichNghiPhep` | `tuNgay, denNgay: LocalDate!` (≤ 93 ngày), `boPhanId, loaiNghiPhepIds, trangThai: [TrangThaiDon!], timKiem, chiCuaToi: Boolean` + paging theo NV (mặc định 50) | `LichNghiPhepConnection` + `tongNghiTheoNgay: [SoNguoiNghiNgay!]!`, `ngayLe: [NgayLe!]!` | `DON.XEM` C / B / T (C ⇒ chỉ hàng của mình) |
| `danhSachDonNghi` | `boPhanId, nhanVienId, loaiNghiPhepId, trangThai: [TrangThaiDon!], tuNgay, denNgay, timKiem` + paging | `DonNghiPhepConnection` | `DON.XEM` B / T |
| `donCuaToi` | `loaiDon: [LoaiDon!], trangThai, nam` + paging | `DonTuChungConnection` | Đăng nhập |
| `chiTietDonNghi` | `id: Int!` | `DonNghiPhep` | `DON.XEM` theo phạm vi; null nếu ngoài phạm vi |
| `donChoDuyet` | `loaiDon: [LoaiDon!], boPhanId` + paging | `DonTuChungConnection` (chỉ đơn người xem được duyệt ở cấp hiện tại) | `DON.DUYET` / `DON.DUYET_CAP2` |
| `xemTruocPhieuOT` | `input: XemTruocPhieuOTInput!` (nhanVienIds, ngayOT, gioBatDau, gioKetThuc, laLamLeTrongCa) | `[XemTruocPhieuOT!]!` | `DON.TAO` |
| `danhSachPhieuOT` | `boPhanId, nhanVienId, trangThai, daXacNhanGio, tuNgay, denNgay` + paging | `PhieuOTConnection` | `DON.XEM` B / T |
| `chiTietPhieuOT` | `id: Int!` | `PhieuOT` | `DON.XEM` theo phạm vi |
| `tongHopGioOT` | `nam: Int!, thang: Int, boPhanId` | `[DongTongHopGioOT!]!` (NV, giờ theo loại × đêm, % trần) | `DON.XEM` B / T |
| `trangThaiKyDonTu` | `nam: Int!, thang: Int!` | `TrangThaiKyDonTu!` | `DON.XEM` T |
| `tongHopNghiVaOTThang` | `nam, thang: Int!, boPhanId` + paging | `DongTongHopThangConnection` | `DON.XEM` T |
| `xuatTongHopNghiVaOTThang` | `nam, thang: Int!, boPhanId` | `TepXuat!` (.xlsx) | `DON.XEM` T |
| `mauNhapSoDuDauKy` | – | `TepXuat!` | `PHEP.QUAN_LY` |
| `danhSachKyPhepNam` *(v0.13)* | – | `[KyPhepNam!]!` (năm giảm dần) | `PHEP.QUAN_LY` |
| `xemTruocChotKyPhep` *(v0.13)* | `nam: Int!, buoc: BuocChotKyPhep!, boPhanId, timKiem, chiGiaHanRieng: Boolean` + paging | `DongChotKyPhepConnection` (+ `tongCong`) | `PHEP.QUAN_LY` |
| `xuatXemTruocChotKyPhep` *(v0.13)* | `nam, buoc` | `TepXuat!` (.xlsx) | `PHEP.QUAN_LY` |

Bổ sung có sẵn: `tongQuanDashboard.hangChoDuyet` thêm mục `NGHI_PHEP`, `TANG_CA`; `theCaNhan` thêm `phepConLai`, `nghiBuConLai`, `nghiBuSapHetHan`.

## 3. Mutation – cấu hình (4A)

| Mutation | Input chính | Quyền | Lỗi |
|---|---|---|---|
| `taoLoaiNghi` | ma, ten, nhom, traLuong, quyTru, donViToiThieu, gioiHanNgay, cachDemNgay, canGiayTo, nguongCap2Ngay, thuTu | `PHEP.QUAN_LY` | E7001, DU_LIEU_KHONG_HOP_LE |
| `capNhatLoaiNghi` | id, rowVersion, (như trên trừ `ma`, `nhom`) | `PHEP.QUAN_LY` | – |
| `ngungLoaiNghi` | id, rowVersion, dangSuDung | `PHEP.QUAN_LY` | – |
| `taoNgayLe` | ngay, ten, loai | `PHEP.QUAN_LY` | E7019, E7005 |
| `capNhatNgayLe` | id, rowVersion, ten, loai | `PHEP.QUAN_LY` | E7005 |
| `xoaNgayLe` | id, rowVersion | `PHEP.QUAN_LY` | E7005, E7025 |
| `capNhatDinhMucPhep` | chucDanhId, soNgayPhepNamCoBan | `PHEP.QUAN_LY` | – |
| `capNhatDinhMucPhepNhanVien` | nhanVienId, soNgayPhepNamRieng (null = theo chức danh) | `PHEP.QUAN_LY` | – |
| `khaiBaoNgayNghiTuan` | nhanVienId, [{ngay, laNgayNghi}] (tối đa 62 ngày) | `DON.DUYET` B / T | E7005, NV không phải xoay ca ⇒ DU_LIEU_KHONG_HOP_LE |

Payload trả về đối tượng vừa ghi; `taoNgayLe` / `capNhatNgayLe` trả kèm `canhBao` (W7008 – gợi ý ngày nghỉ bù lễ, danh sách đơn cần rà).

## 4. Mutation – số dư (4B)

| Mutation | Input chính | Quyền | Lỗi |
|---|---|---|---|
| `capPhepNam` | nam, nhanVienId? (null = toàn KS) | `PHEP.QUAN_LY` | – (trả số NV được cấp / bỏ qua) |
| `dieuChinhSoDuNghi` | nhanVienId, loaiQuy, soLuong, namPhep?, ngayHieuLuc, ngayHetHan?, lyDo | `PHEP.QUAN_LY` | E7026, E7005, SO_DU_AM ⇒ E7002 / E7018, E7031 (năm phép đã chốt – v0.13) |
| `nhapSoDuDauKy` | tệp .xlsx (Upload) | `PHEP.QUAN_LY` | E7024 (`chiTiet` = "dòng: lỗi"), E7031 |
| `chotNamPhep` *(v0.13)* | nam, rowVersion | `PHEP.QUAN_LY` | E7029, E7032; trả `KyPhepNam` |
| `chotTonPhep` *(v0.13)* | nam, rowVersion, kyLuongId | `PHEP.QUAN_LY` | E7029, E7005 (kỳ lương không mở); trả `KyPhepNam` + số NV / số ngày quy đổi |
| `moLaiKyPhep` *(v0.13)* | nam, rowVersion, lyDo! | `PHEP.QUAN_LY` | E7026, E7029, E7030 |
| `capNhatHanTonKyPhep` *(v0.13)* | nam, rowVersion, hanTon | `PHEP.QUAN_LY` | E7029, `DU_LIEU_KHONG_HOP_LE` (hạn ≤ 31/12/N) |

## 5. Mutation – đơn (4C, dùng chung cho phiếu OT)

> **Ghi chú triển khai 4D (2026-12-25, người dùng chọn):** phiếu OT **không** dùng chung `duyetDon` / `tuChoiDon` / `huyDon` mà có mutation riêng `duyetPhieuOT`, `tuChoiPhieuOT`, `huyPhieuOT` (input `{ id, rowVersion, yKien | lyDo }`, payload `KetQuaPhieuOT { phieu, canhBao }`); `duyetNhieuDon` vẫn nhận cả phiếu OT. Chi tiết: [TIEN_DO §5d](TIEN_DO.md).

| Mutation | Input chính | Quyền | Lỗi |
|---|---|---|---|
| `guiDonNghiPhep` | nhanVienId? (đơn hộ), loaiNghiPhepId, tuNgay, denNgay, buoiBatDau, buoiKetThuc, soGio?, lyDo, taiLieu: Upload? | `DON.TAO` | E2008, E7002–E7005, E7008–E7010, E7018, E7023, E7026 |
| `boSungGiayToDon` | donTuId, rowVersion, taiLieu: Upload! | `DON.TAO` (người gửi / người lập) hoặc `DON.DUYET` | E7005 |
| `duyetDon` | id, rowVersion, yKien? | `DON.DUYET` hoặc `DON.DUYET_CAP2` theo cấp | E7002, E7005, E7006, E7007, E7013–E7015, E7018 |
| `duyetNhieuDon` | [{id, rowVersion}], yKien? | như trên | Trả `[KetQuaDuyetDon!]!` (id, thanhCong, loi) |
| `tuChoiDon` | id, rowVersion, lyDo! | như `duyetDon` | E7006, E7007, E7026 |
| `huyDon` | id, rowVersion, lyDo? | 02 §4.4 / §5.4 | E7005, E7006, E7020, E7022, E7026 |
| `doiThoiGianDonNghi` | id, rowVersion, tuNgay, denNgay, buoiBatDau, buoiKetThuc, soGio? | Người gửi / người lập (`DON.TAO`) | E7002–E7006, E7008, E7009, E7018, E7023; trả `canhBao` (W7009 khi về cấp 1) |
| `rutNganDonNghi` | id, rowVersion, denNgayMoi, buoiKetThucMoi, lyDo! | `DON.DUYET` | E7005, E7006, E7026 |

`duyetDon` / `tuChoiDon` / `huyDon` nhận cả đơn nghỉ và phiếu OT (`id` của `DonTu`).

## 6. Mutation – tăng ca (4D) & nghỉ bù (4E)

| Mutation | Input chính | Quyền | Lỗi |
|---|---|---|---|
| `taoPhieuOT` | nhanVienIds: [Int!]!, ngayOT, gioBatDau, gioKetThuc (`LocalTime`), hinhThucBu, laLamLeTrongCa, lyDo | `DON.TAO` (C: chỉ mình; B; T) | E2008, E7005, E7011–E7016 (`chiTiet` = mã NV lỗi) |
| `xacNhanGioOT` | id, rowVersion, gioBatDauThucTe, gioKetThucThucTe | `DON.DUYET` B / T | E7005, E7006, E7017 |
| `quyDoiOTSangNghiBu` | id, rowVersion | NV của phiếu hoặc `DON.DUYET` | E7005, E7006 |
| `chotKyDonTu` | nam, thang | `BANG_CONG.CHOT` | E7021 (`chiTiet` = số đơn / phiếu) ; trả `canhBao` W7004 |
| `moKhoaKyDonTu` | nam, thang, lyDo! | `BANG_CONG.MO_KHOA` | E7006 (kỳ không ở `DaChotCong`), E7026 |

## 7. Giao diện nội bộ (không phải GraphQL)

```csharp
public interface ILichLamViecNguon
{
    Task<IReadOnlyDictionary<int, IReadOnlyList<NgayLich>>> LayLichAsync(
        IReadOnlyCollection<int> nhanVienIds, DateOnly tuNgay, DateOnly denNgay, CancellationToken ct);
}
public sealed record NgayLich(DateOnly Ngay, LoaiNgayLich Loai, decimal GioChuan);

public interface IGioThucTeNguon   // M4: không đăng ký (TBP xác nhận tay); M5 cài đặt từ NgayCong
{
    Task<(DateTime VaoUtc, DateTime RaUtc)?> LayGioThucTeAsync(int nhanVienId, DateOnly ngay, CancellationToken ct);
}

public interface IChotNghiViec     // gọi từ ApDungQuyetDinhService khi áp dụng QĐ thôi việc
{
    Task ChotAsync(int nhanVienId, DateOnly ngayNghi, int quyetDinhId, CancellationToken ct);
}
```

## 8. Bảng mã lỗi

Backend trả `ma` (chuỗi ổn định); FE ánh xạ sang mã thông báo trong `frontend/src/i18n/maThongBao.ts`. Lỗi chung dùng lại: `KHONG_DU_QUYEN` (E0005), `KHONG_TIM_THAY` (E0012), `DU_LIEU_KHONG_HOP_LE`, xung đột `rowVersion`, `NHAN_VIEN_DA_NGHI_VIEC` (E2008).

| Mã BE | Mã TB | Khi nào |
|---|---|---|
| `LOAI_NGHI_DA_TON_TAI` | E7001 | Trùng mã loại nghỉ |
| `SO_DU_PHEP_KHONG_DU` | E7002 | Vượt khả dụng phép năm (`chiTiet`: khả dụng) |
| `VUOT_GIOI_HAN_LOAI_NGHI` | E7003 | Vượt giới hạn / sự kiện |
| `DON_NGHI_TRUNG_NGAY` | E7004 | Chồng ngày / buổi với đơn khác (`chiTiet`: mã đơn) |
| `KY_DON_TU_DA_CHOT` | E7005 | Có ngày thuộc kỳ đã chốt / khóa |
| `DON_SAI_TRANG_THAI` | E7006 | Trạng thái hiện tại không cho thao tác |
| `KHONG_TU_DUYET_DON` | E7007 | Người duyệt là NV / người lập / người duyệt cấp 1 |
| `KHONG_CO_NGAY_NGHI` | E7008 | Khoảng ngày không có ngày làm việc nào |
| `DON_VI_NGHI_KHONG_HOP_LE` | E7009 | Buổi / giờ không đúng đơn vị của loại |
| `LOAI_NGHI_NGUNG_SU_DUNG` | E7010 | Loại đã ngừng / không cho gửi đơn |
| `PHIEU_OT_QUA_HAN_LAP` | E7011 | Ngày OT quá `OT_PHIEU_SAU_SO_NGAY` |
| `KHOANG_OT_KHONG_HOP_LE` | E7012 | Khoảng < 0,5 giờ hoặc > trần ngày |
| `OT_VUOT_TRAN_THANG` | E7013 | |
| `OT_VUOT_TRAN_NAM` | E7014 | |
| `OT_VUOT_TRAN_NGAY` | E7015 | |
| `PHIEU_OT_TRUNG_GIO` | E7016 | Chồng giờ với phiếu khác của NV |
| `GIO_XAC_NHAN_VUOT_PHIEU` | E7017 | Giờ thực tế ngoài khoảng đã duyệt |
| `SO_DU_NGHI_BU_KHONG_DU` | E7018 | Thiếu giờ nghỉ bù còn hạn |
| `NGAY_LE_DA_TON_TAI` | E7019 | |
| `NGHI_BU_DA_SU_DUNG` | E7020 | Hủy phiếu khi giờ nghỉ bù đã dùng |
| `KY_DON_TU_CON_VIEC_DO` | E7021 | Chốt kỳ khi còn đơn / phiếu chờ duyệt, phiếu chưa xác nhận |
| `KHONG_TU_HUY_DON_DA_NGHI` | E7022 | NV hủy đơn đã bắt đầu nghỉ |
| `QUY_PHEP_NAM_SAU_CHUA_CAP` | E7023 | Đơn vào năm sau khi quỹ chưa cấp |
| `NHAP_SO_DU_LOI` | E7024 | Tệp nhập có dòng lỗi (không nhập dòng nào) |
| `NGAY_LE_DA_DUOC_DUNG` | E7025 | Xóa ngày lễ đã có đoạn OT / thuộc kỳ chốt |
| `LY_DO_BAT_BUOC` | E7026 | Từ chối, hồi tố, hủy sau khi nghỉ, rút ngắn, mở khóa thiếu lý do |
| `KY_PHEP_SAI_TRANG_THAI` | E7029 | *(v0.13)* Kỳ phép năm không ở trạng thái cho thao tác, chưa tới ngày (31/12, hạn tồn) |
| `KY_LUONG_QUY_DOI_DA_KHOA` | E7030 | *(v0.13)* Mở lại chốt tồn khi kỳ lương nhận quy đổi đã khóa |
| `KY_PHEP_DA_CHOT` | E7031 | *(v0.13)* Điều chỉnh / nhập số dư vào năm phép đã chốt năm |
| `KY_DON_TU_THANG_12_CHUA_CHOT` | E7032 | *(v0.13)* Chốt năm khi kỳ đơn từ tháng 12 chưa chốt công |

Cảnh báo (trả trong `canhBao` của xem trước / payload, không chặn): W7001 OT ≥ 80% trần · W7002 đơn hồi tố · W7003 khoảng OT của NV BO trùng giờ hành chính 08:00–17:00 T2–T6 · W7004 đơn thiếu giấy tờ khi chốt · W7005 phép tồn sắp hết hạn · W7006 nghỉ bù sắp hết hạn · W7007 đơn làm phát sinh / hủy biến động BHXH · W7008 ngày lễ theo luật trùng T7 / CN · W7009 đơn chờ GM duyệt đổi thời gian sẽ quay về chờ duyệt cấp 1. · W7010 *(v0.13, job → Dashboard HR)* phép tồn năm {nam} đã quá hạn nhưng chưa chốt tồn.
