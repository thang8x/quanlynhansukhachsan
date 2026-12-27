# 03 – Thiết kế CSDL – Module 5

> Trạng thái: **Đã duyệt G3** (2026-12-25).
> Nguyên tắc (D-M5-01): **dùng lại** các bảng M5 đã có trong migration khởi tạo; chỉ **thêm** cột, index, enum, tham số. Không đổi tên, không xóa cột.
> Ký hiệu: **(có)** = đã có và đã xác minh trong `Domain/Entities` + `Configurations`; **(mới)** = đề xuất.

## 1. Sơ đồ quan hệ (phần M5)

```mermaid
erDiagram
  Ca ||--o{ CaDoanGio : "1..2 đoạn"
  Ca ||--o{ MauXoayVongChiTiet : ""
  MauXoayVong ||--o{ MauXoayVongChiTiet : "NgayThu 1..N"
  MauXoayVong ||--o{ Kip : ""
  Kip ||--o{ NhanVien : "NhanVien.KipId"
  BoPhan ||--o{ DinhBien : ""
  Ca ||--o{ DinhBien : ""
  NhanVien ||--o{ LichLamViec : "UQ NV+Ngay"
  Ca ||--o{ LichLamViec : ""
  Kip |o--o{ LichLamViec : ""
  LichLamViec ||--o| NgayCong : "1-1"
  NhanVien ||--o{ LogChamCong : ""
  LichSuImportChamCong |o--o{ LogChamCong : ""
  LichLamViec ||--o{ DonDoiCa : "dòng A / dòng B"
  NgayCong ||--o{ DonGiaiTrinhChamCong : ""
  KyLuong ||--o{ BangCong : "UQ Ky+NV"
  KyLuong ||--o{ XacNhanBangCongBoPhan : "UQ Ky+BoPhan"
```

Bảng dùng lại của M4: `NgayLe`, `NgayNghiTuanKhaiBao`, `DonTu` (TPH), `LichSuDuyet`, `DonNghiPhepNgay`, `PhieuOTPhanDoan`, `ThamSoHeThong`.

## 2. Enum

| Enum | Giá trị | Ghi chú |
|---|---|---|
| `TrangThaiLich` (có) | Nhap, DaCongBo, DaKhoa | Giữ |
| `TrangThaiNgayCong` (có) | DuCong 1, DiMuon 2, VeSom 3, ThieuCham 4, VangKhongPhep 5, NghiPhep 6, NghiBu 7, NghiLe 8 | Giữ (02 §4.4) |
| `NguonChamCong` (có) | ImportExcel 1, NhapTay 2, MayChamCong 3, **GiaiTrinh 4 (mới)** | Thêm giá trị, không đổi schema |
| `NguonLich` **(mới)** | MauXoayVong 1, HanhChinh 2, PhanTay 3, DoiCa 4 | Cột `LichLamViec.Nguon` |
| `HanhDongDuyet` (có) | … DoiNghiBu 9, **DongY 10 (mới)** | Người nhận đồng ý đổi ca (02 §5) |
| `TrangThaiBangCong` (có) | Nhap, DaXacNhan, DaChot | Giữ |
| `TrangThaiKyLuong` (có) | Mo, DaChotCong, DaKhoa | Giữ |
| `LoaiDon` (có) | DoiCa 3, GiaiTrinhChamCong 4 | Giữ |
| `LoaiNgay` (có) | dùng cho `DinhBien.LoaiNgay` | Giữ |

## 3. Bảng

### 3.1 `Ca` / `CaDoanGio` (có) – không đổi schema
- Đã có UQ `Ma`, CHECK `CK_Ca_SoKhongAm`, `CK_CaDoanGio_KhongRong`, UQ (CaId, ThuTu).
- Ràng buộc chồng giờ / ≤ 24h / tối đa 2 đoạn: kiểm ở service (BR-CA-02/03).
- Seed (§5): ca `HC`, `OFF`.
- **Bổ sung 2026-12-26 (D-M5-16):** cột `LaCaHanhChinh bit NOT NULL DEFAULT 0`, seed ca `HC` = 1; CHECK `CK_Ca_HanhChinhKhongNghi` (không đồng thời ca nghỉ và ca hành chính). Migration add-only riêng trước 5D. Bảng của đợt 5F (mùa, kế hoạch công suất, định mức) xem [analyze/dinh-bien-theo-mua-tu-dong-api-analysis.md](analyze/dinh-bien-theo-mua-tu-dong-api-analysis.md) §6.

### 3.2 `MauXoayVong`, `MauXoayVongChiTiet`, `Kip`, `DinhBien` (có) – không đổi schema
- Đủ cột cho BR-MX / BR-DB.
- `Kip` UQ (BoPhanId, Ma); `DinhBien` UQ (BoPhanId, CaId, LoaiNgay).

### 3.3 `LichLamViec` – cột bổ sung

| Cột | Kiểu | Null | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `Nguon` **(mới)** | `int` (`NguonLich`) | Không | 3 (PhanTay) | Nguồn dòng lịch; dữ liệu cũ (nếu có) = PhanTay |
| `ThoiDiemCongBo` **(mới)** | `datetime2` UTC | Có | – | Lần công bố cuối |
| `DaThayDoiSauCongBo` **(mới)** | `bit` | Không | 0 | Sửa / đổi ca sau công bố |

- Giữ UQ (NhanVienId, Ngay) lọc `ChuaXoa`, IX (Ngay, BoPhanLamViecId).
- **Thêm** IX (KipId, Ngay) cho sinh lịch.
- `rowVersion`: dùng cột concurrency hiện có của `BaseEntity` nếu có; nếu không, dùng cơ chế kiểm `NgayCapNhat` như M4 (xác minh khi 5B).

### 3.4 `NgayCong` – cột bổ sung

| Cột | Kiểu | Null | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `SoCongNghi` **(mới)** | `decimal(5,2)` | Không | 0 | Phần công do nghỉ có đơn / lễ (02 §4.4) |
| `GioOTCongNhan` **(mới)** | `decimal(6,2)` | Không | 0 | Σ giờ phân đoạn OT M4 đã xác nhận |
| `MaCanhBao` **(mới)** | `nvarchar(100)` | Có | – | Danh sách mã W cách nhau `,` (W8040, W8041…) |
| `ThoiDiemTinh` **(mới)** | `datetime2` UTC | Không | `NgayTao` | Lần tính cuối |

- Mở rộng CHECK `CK_NgayCong_SoKhongAm` thêm `[SoCongNghi] >= 0 AND [GioOTCongNhan] >= 0` (drop + add constraint, không mất dữ liệu).
- Cột có sẵn được dùng đúng nghĩa: `GioVaoThucTe` / `GioRaThucTe` (UTC), `PhutDiMuon`, `PhutVeSom`, `GioLamThucTe`, `GioDem`, `GioOTPhatSinh`, `SoCong` (công làm), `TrangThai`, `LaNhapTay`, `LyDoDieuChinh`.

### 3.5 `LogChamCong` – cột bổ sung

| Cột | Kiểu | Null | Ý nghĩa |
|---|---|---|---|
| `NgayGhiNhan` **(mới)** | `date` | Có | Ngày nghiệp vụ của dòng import / nhập tay / giải trình. Dùng cho ghi đè import theo (NV, ngày). Log máy chấm công (sau này) để null |

- **Thêm** IX (NhanVienId, NgayGhiNhan, Nguon) lọc `ChuaXoa`.
- Giữ IX (NhanVienId, ThoiDiem).
- `ThoiDiem` lưu UTC (quy ước `NgayGio` hiện có).

### 3.6 `LichSuImportChamCong` (có) – không đổi schema
- `ChiTietLoi`: JSON `[{ "dong": int, "cot": string, "ma": "L01" }]`, `nvarchar(max)`.
- Người import lấy từ `NguoiTao` của `BaseEntity`.

### 3.7 `DonDoiCa`, `DonGiaiTrinhChamCong` (có, TPH trong `DonTu`) – không đổi schema
- `DonDoiCa.NhanVienNhanId` bắt buộc ở service (đề xuất nhường ca luôn có người nhận, Q-M5-12).
- `LichLamViecDoiId = null` ⇒ nhường ca.

### 3.8 `KyLuong` (có) – không đổi schema
- `HanXacNhanCong` được đặt khi tạo kỳ (02 §7.2).
- `ThoiDiemChotCong` được ghi khi chốt.

### 3.9 `BangCong` – cột bổ sung

| Cột | Kiểu | Null | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `GioOTPhatSinhChuaPhieu` **(mới)** | `decimal(6,2)` | Không | 0 | 02 §7.1 |
| `SoNgayThieuCham` **(mới)** | `int` | Không | 0 | |
| `BoPhanId` **(mới)** | `int` FK `BoPhan` | Có | – | Bộ phận tính bảng công (cuối kỳ); để lọc / xác nhận theo bộ phận mà không phụ thuộc bộ phận hiện tại |
| `ThoiDiemTongHop` **(mới)** | `datetime2` UTC | Có | – | |

- **Thêm** IX (KyLuongId, BoPhanId).
- Mở rộng CHECK `CK_BangCong_SoKhongAm` cho 2 cột số mới.

### 3.10 `XacNhanBangCongBoPhan` – cột bổ sung

| Cột | Kiểu | Null | Ý nghĩa |
|---|---|---|---|
| `GhiChu` **(mới)** | `nvarchar(500)` | Có | Ghi chú của TBP khi xác nhận |

- UQ (KyLuongId, BoPhanId) lọc `ChuaXoa` **đã có**. Hủy xác nhận = xóa mềm, cho phép xác nhận lại.

## 4. Tham số (`ThamSoHeThong`, có ngày hiệu lực – hằng `MaThamSo`)

| Mã | Mặc định | Ý nghĩa | Tham chiếu |
|---|---|---|---|
| `CC_VAO_TRUOC_PHUT` | 120 | Cửa sổ vào trước B | 02 §4.2 |
| `CC_VAO_SAU_PHUT` | 240 | Cửa sổ vào sau B | |
| `CC_RA_TRUOC_PHUT` | 240 | Cửa sổ ra trước E | |
| `CC_RA_SAU_PHUT` | 360 | Cửa sổ ra sau E | |
| `CC_TRU_TOAN_BO_KHI_VUOT_DUNG_SAI` | true | Q-M5-03 | 02 §4.3 |
| `CC_OT_PHAT_SINH_TOI_THIEU_PHUT` | 15 | Ngưỡng hiển thị OT phát sinh | 02 §4.3 |
| `CC_GIAI_TRINH_HAN_NGAY` | 3 | Hạn gửi giải trình | 02 §8 |
| `CC_IMPORT_TOI_DA_DONG` | 10000 | | 02 §9 |
| `LICH_SINH_TOI_DA_NGAY` | 62 | Khoảng sinh / xem lưới tối đa | 02 §3.2 |
| `LICH_NGHI_GIUA_CA_TOI_THIEU_GIO` | 12 | RB-02 (quy ước nội bộ, không có trong BLLĐ) | 02 §3.5 |
| `LICH_NGHI_TUAN_TOI_THIEU_GIO` | 24 | RB-07 (Đ.111) | |
| `LICH_HC_MA_CA` | `HC` | Ca hành chính cho BO | 02 §3.3 |
| `LICH_HC_NGAY_SINH` | 20 | Ngày job sinh lịch HC tháng sau | 02 §10 |
| `BANG_CONG_HAN_XAC_NHAN_NGAY` | 2 | Ngày trong tháng sau làm hạn xác nhận | 02 §7.2 |

Dùng lại của M4: `OT_DEM_TU` / `OT_DEM_DEN` (giờ đêm), `OT_TRAN_*` (RB-08). `LICH_NGHI_CANH_BAO_TY_LE` (M4) vẫn giữ cho lịch nghỉ phép; từ 5B, nếu bộ phận có định biên thì màn lịch nghỉ phép dùng định biên (ghi chú, không bắt buộc).

## 5. Seed

| Dữ liệu | Nội dung | Cách |
|---|---|---|
| Ca `HC` | Hành chính, 08:00–17:00, nghỉ 60' không tính công, công 1, dung sai 5 / 5, `BoPhanId = null` | `HasData` trong migration (id cố định) |
| Ca `OFF` | `LaCaNghi = true`, không đoạn, công 0 | `HasData` |
| Tham số §4 | 14 dòng, hiệu lực 2026-01-01 | `HasData` (như M4) |
| Dữ liệu mẫu (dev / E2E) | Lễ tân: 3 ca S / C / D + mẫu 4 kíp 8 ngày; Bếp: ca gãy G; định biên; lịch 2 tháng; log import mẫu | `DuLieuMauSeeder` (đợt 5E, D5E.1) – không chạy Production |

## 6. Quyền

**Không thêm quyền mới** (D-M5-10). Dùng các quyền đã seed ở `VaiTroMacDinh.cs`:

| Mã | Admin | HR | TBP | KT | GM | NV | Dùng cho |
|---|---|---|---|---|---|---|---|
| `CA.XEM` | T | T | B | T | T | – | Danh mục ca / mẫu / kíp / định biên |
| `CA.QUAN_LY` | T | T | B | – | – | – | Tạo / sửa ca, mẫu, kíp, định biên (TBP: của bộ phận mình; ca dùng chung `BoPhanId = null` chỉ HR / Admin) |
| `LICH.XEM` | T | T | B | T | T | C | Lưới lịch; NV: lịch của tôi |
| `LICH.QUAN_LY` | – | T | B | – | – | – | Sinh / phân / công bố / sửa lịch |
| `CHAM_CONG.XEM` | T | T | B | T | T | C | Bảng chấm công ngày, lịch sử import |
| `CHAM_CONG.SUA` | – | T | B | – | – | – | Nhập tay, tính lại |
| `CHAM_CONG.IMPORT` | – | T | – | – | – | – | Import Excel |
| `BANG_CONG.XEM` | – | T | B | T | T | – | Bảng công tháng (NV xem công của mình qua `CHAM_CONG.XEM` C) |
| `BANG_CONG.XAC_NHAN` | – | – | B | – | – | – | Xác nhận bộ phận |
| `BANG_CONG.CHOT` | – | T | – | – | – | – | Chốt (hợp nhất chốt kỳ đơn từ) |
| `BANG_CONG.MO_KHOA` | T | T | – | – | – | – | Mở khóa |
| `DON.TAO` / `DON.DUYET` | (M4) | | | | | | Đổi ca, giải trình |

> Lưu ý: `LICH.QUAN_LY` của Admin là "–" theo seed hiện tại. Nếu cần Admin sửa lịch thì phải đổi seed (Q-M5-27, mức Low).

## 7. View / SQL
- Không dùng view ở đợt đầu. Bảng công tổng hợp bằng LINQ group-by trên `NgayCong` (IX NV + Ngày), `DonNghiPhepNgay`, `PhieuOTPhanDoan`. Quy mô 300 NV × 31 ngày ≈ 9.300 dòng.
- NFR-03: tổng hợp toàn KS ≤ 10 s. Nếu UAT vượt ⇒ cân nhắc `vw_BangCongThang` hoặc stored procedure (ghi nợ kỹ thuật).
- Ghi theo lô: `ExecuteUpdate` / `AddRange`; không dùng `BulkCopy` ở đợt đầu.

## 8. Kế hoạch migration

| Đợt | Migration | Nội dung | Phá dữ liệu? |
|---|---|---|---|
| 5A | `MoRongCaChamCong` | Toàn bộ §3.3–3.10 (cột, index, CHECK mở rộng); seed ca HC / OFF; tham số §4; enum `NguonLich`, `NguonChamCong.GiaiTrinh`, `HanhDongDuyet.DongY` (không đổi schema) | **Không** – chỉ thêm cột có mặc định / null; CHECK drop + add trên bảng rỗng |
| 5B–5D | – | Không đổi schema (dự kiến). Phát sinh ⇒ migration add-only riêng, báo trước | – |

- Gộp một migration ở 5A để 5B–5D không phải đổi schema. Các cột chưa dùng ở 5A vẫn vô hại.
- Bảng M5 hiện **chưa có dữ liệu nghiệp vụ** (chưa có API ghi), chỉ `KyLuong` được M4 tạo. ⇒ Thêm cột NOT NULL có default là an toàn.
- Quy trình (như M4):
  1. `dotnet ef migrations add MoRongCaChamCong`.
  2. Kiểm tra file sinh ra (không có `DropTable` / `DropColumn`).
  3. Sinh script `--idempotent` vào `/database`, cập nhật `schema.sql`.
  4. Áp DB dev (theo chỉ đạo trước đây của người dùng: "migrations nếu có thay đổi CSDL thì chạy luôn" – chỉ add-only).
  5. E2E dùng `HotelHR_E2E`.
- Bổ sung `IAppDbContext` các `DbSet` M5 (hiện chỉ có `KyLuong`): `Ca`, `CaDoanGio`, `MauXoayVong`, `MauXoayVongChiTiet`, `Kip`, `DinhBien`, `LichLamViec`, `LogChamCong`, `LichSuImportChamCong`, `NgayCong`, `BangCong`, `XacNhanBangCongBoPhan` (đổi code, không đổi schema).
