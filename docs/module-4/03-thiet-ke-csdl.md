# 03 – Thiết kế CSDL – Module 4

> Căn cứ: [01](01-dac-ta-yeu-cau.md), [02](02-thiet-ke-nghiep-vu.md) · v0.13 (2026-12-24): thêm §3.9–3.10 kỳ phép năm · Hiện trạng: entity `Domain/Entities/{DonTu,CaLich,Luong}` (migration `ThemMoHinhDuLieuCotLoi`), cấu hình `Infrastructure/Data/Configurations/DonTuConfiguration.cs` · Trạng thái: **chờ duyệt** – chưa tạo migration
> Ký hiệu: **(mới)** bảng / cột thêm; *(giữ)* đã có, không đổi.

## 1. Sơ đồ quan hệ (phần M4)

```mermaid
erDiagram
    NhanVien ||--o{ DonTu : gui
    NhanVien ||--o{ DonTu : "lap ho (NguoiLapId)"
    LoaiNghiPhep ||--o{ DonTu : "phan loai (DonNghiPhep)"
    DonTu ||--o{ DonNghiPhepNgay : "chi tiet ngay"
    DonTu ||--o{ PhieuOTPhanDoan : "doan OT"
    DonTu ||--o{ LichSuDuyet : qua
    DonTu |o--o| TaiLieu : "giay to"
    NhanVien ||--o{ SoDuNghi : "but toan"
    DonTu |o--o{ SoDuNghi : "nguon"
    SoDuNghi |o--o{ SoDuNghi : "ButToanGoc"
    NhanVien ||--o{ NgayNghiTuanKhaiBao : "khai bao"
    ChucDanh ||--o{ NhanVien : co
    DonTu |o--o{ BienDongBaoHiem : "tam dung / tang lai"
    KyPhepNam ||--o{ KyPhepNamNhanVien : "anh chup"
    NhanVien ||--o{ KyPhepNamNhanVien : co
    KyLuong |o--o{ KyPhepNam : "nhan quy doi"
```

## 2. Enum

| Enum | Giá trị | Ghi chú |
|---|---|---|
| `LoaiNghi` *(giữ)* | PhepNam 1, NghiBu 2, NghiLe 3, ViecRiengCoLuong 4, OmDau 5, ThaiSan 6, KhongLuong 7 | Dùng làm **nhóm** của `LoaiNghiPhep`; `TNLD_BNN` thuộc nhóm OmDau (nhóm BHXH) |
| `TraLuongNghi` **(mới)** | DoanhNghiep 1, BaoHiemXaHoi 2, KhongLuong 3 | |
| `DonViNghi` **(mới)** | NuaNgay 1, Ngay 2, Gio 3 | Đơn vị tối thiểu |
| `CachDemNgayNghi` **(mới)** | NgayLamViec 1, NgayLich 2 | |
| `BuoiNghi` **(mới)** | CaNgay 1, Sang 2, Chieu 3 | |
| `LoaiNgayLe` **(mới)** | TheoLuat 1, NghiBuLe 2, CongTy 3 | |
| `LoaiOT` *(giữ)* | NgayThuong 1, NgayNghiTuan 2, NgayLe 3 | Dùng cho loại ngày của đoạn |
| `LoaiButToanNghi` *(giữ, thêm giá trị v0.13)* | CapPhep 1 … DieuChinh 10 + `QuyDoiTienPhepTon = 11` **(mới)** | `HuyPhepTon = 6` giữ cho dữ liệu cũ / ngoại lệ; job không còn ghi |
| `TrangThaiKyPhep` **(mới – v0.13)** | Mo 1, DaChotNam 2, DaChotTon 3 | |
| `TrangThaiDon` *(giữ)* | ChoDuyet, TBPDaDuyet, ChoGMDuyet, DaDuyet, TuChoi, DaHuy | `TBPDaDuyet` không dùng ở M4 (02 §4.1) |
| `HanhDongDuyet` *(giữ, thêm giá trị)* | Gui 1, Duyet 2, TuChoi 3, Huy 4 + `DoiThoiGian = 5`, `RutNgan = 6` **(mới)** | Lưu dạng số, không đổi schema |
| `LoaiTaiLieu` *(giữ, thêm giá trị)* | + `GiayToNghi = 9` **(mới)** | Giấy ốm, ĐKKH, khai sinh |

## 3. Bảng

### 3.1 `LoaiNghiPhep` **(mới)**
| Cột | Kiểu | Null | Ghi chú |
|---|---|---|---|
| Id | int PK | | |
| Ma | nvarchar(30) | | UQ, `^[A-Z0-9_]{2,30}$`, bất biến |
| Ten | nvarchar(100) | | Tên hiển thị gốc (FE dịch theo mã nếu có khóa i18n `loaiNghi.{Ma}`) |
| Nhom | tinyint (`LoaiNghi`) | | |
| TraLuong | tinyint (`TraLuongNghi`) | | |
| QuyTru | tinyint (`LoaiQuyNghi`) | ✓ | null = không trừ quỹ |
| DonViToiThieu | tinyint (`DonViNghi`) | | |
| GioiHanNgay | decimal(5,1) | ✓ | Giới hạn / sự kiện; null = không giới hạn |
| CachDemNgay | tinyint | | |
| CanGiayTo | bit | | |
| NguongCap2Ngay | decimal(5,1) | ✓ | > ngưỡng ⇒ cấp 2; null = không |
| ThuTu | int | | |
| DangSuDung | bit | | default 1 |
| + `BaseEntity` | | | Id, NgayTao, …, DaXoa, RowVersion |

CHECK: `QuyTru IS NULL OR Nhom IN (PhepNam, NghiBu)`; `DonViToiThieu = Gio` chỉ khi `QuyTru = NghiBu`.

**Seed** (13 loại, PRD §6.1):

| Ma | Nhóm | Trả lương | Quỹ | Đơn vị | Giới hạn | Đếm | Giấy tờ | Cấp 2 > |
|---|---|---|---|---|---|---|---|---|
| PHEP_NAM | PhepNam | DN | PhepNam | ½ ngày | – | Làm việc | – | 5 |
| NGHI_BU | NghiBu | DN | NghiBu | Giờ | – | Làm việc | – | – |
| KET_HON | ViecRiengCoLuong | DN | – | Ngày | 3 | Làm việc | ✓ | – |
| CON_KET_HON | ViecRiengCoLuong | DN | – | Ngày | 1 | Làm việc | – | – |
| TU_TUAT | ViecRiengCoLuong | DN | – | Ngày | 3 | Làm việc | – | – |
| VIEC_RIENG_KHONG_LUONG | KhongLuong | Không | – | Ngày | 1 | Làm việc | – | – |
| KHONG_LUONG | KhongLuong | Không | – | ½ ngày | – | Làm việc | – | 5 |
| OM_DAU | OmDau | BHXH | – | ½ ngày | – | Làm việc | ✓ | – |
| CON_OM | OmDau | BHXH | – | ½ ngày | – | Làm việc | ✓ | – |
| THAI_SAN_SINH_CON | ThaiSan | BHXH | – | Ngày | – | Lịch | ✓ | – |
| THAI_SAN_KHAC | ThaiSan | BHXH | – | Ngày | – | Làm việc | ✓ | – |
| TNLD_BNN | OmDau | BHXH | – | Ngày | – | Làm việc | ✓ | – |
| NGHI_LE | NghiLe | DN | – | Ngày | – | – | – | – |

`NGHI_LE` chỉ để báo cáo; không chọn được khi gửi đơn.

### 3.2 `NgayLe` – cột bổ sung
| Cột | Kiểu | Ghi chú |
|---|---|---|
| Ngay *(giữ)* | date UQ | |
| Ten *(giữ)* | nvarchar | |
| Loai **(mới)** | tinyint (`LoaiNgayLe`) | default TheoLuat |

**Seed** 2026 & 2027 (11 ngày theo luật mỗi năm + ngày nghỉ bù lễ theo thông báo) – HR phải rà lại lịch âm và ngày hoán đổi ⚖️ (Q-4C-21).

### 3.3 `NgayNghiTuanKhaiBao` **(mới)**
| Cột | Kiểu | Null | Ghi chú |
|---|---|---|---|
| Id | int PK | | |
| NhanVienId | int FK → NhanVien | | Chỉ NV nhóm Xoay ca (kiểm ở service) |
| Ngay | date | | |
| LaNgayNghi | bit | | true = nghỉ tuần; false = làm việc (dùng khi CN đi làm) |
| GhiChu | nvarchar(200) | ✓ | |
| + `BaseEntity` | | | |

UQ `(NhanVienId, Ngay)` lọc `DaXoa = 0`. M5 không dùng nữa khi lịch phân ca có hiệu lực.

### 3.4 `DonTu` (bảng TPH) – cột bổ sung
| Cột | Kiểu | Null | Thuộc | Ghi chú |
|---|---|---|---|---|
| NguoiLapId **(mới)** | int FK → NhanVien | ✓ | chung | null = NV tự gửi; khác NhanVienId = đơn hộ / phiếu TBP lập |
| TaiLieuId **(mới)** | int FK → TaiLieu | ✓ | chung | Giấy tờ (một tệp; nhiều tệp ⇒ gộp PDF) |
| LoaiNghiPhepId **(mới)** | int FK → LoaiNghiPhep | ✓ | DonNghiPhep | Bắt buộc ở service với đơn nghỉ |
| BuoiBatDau **(mới)** | tinyint (`BuoiNghi`) | ✓ | DonNghiPhep | |
| BuoiKetThuc **(mới)** | tinyint | ✓ | DonNghiPhep | |
| LoaiNghi *(giữ)* | tinyint | ✓ | DonNghiPhep | = `LoaiNghiPhep.Nhom` (phi chuẩn hóa để lọc) |
| SoNgay / SoGio *(giữ)* | decimal | ✓ | DonNghiPhep | Tổng từ `DonNghiPhepNgay` |
| ThoiDiemBatDau / KetThuc *(giữ)* | datetime2 (UTC) | ✓ | PhieuOT | Khoảng đã duyệt |
| ThoiDiemBatDauThucTe **(mới)** | datetime2 (UTC) | ✓ | PhieuOT | Khi xác nhận |
| ThoiDiemKetThucThucTe **(mới)** | datetime2 (UTC) | ✓ | PhieuOT | |
| GioCongNhan **(mới)** | decimal(5,2) | ✓ | PhieuOT | |
| DaXacNhanGio **(mới)** | bit | ✓ | PhieuOT | default 0 |
| NguoiXacNhanId **(mới)** | int | ✓ | PhieuOT | |
| ThoiDiemXacNhan **(mới)** | datetime2 | ✓ | PhieuOT | |
| LaLamLeTrongCa **(mới)** | bit | ✓ | PhieuOT | default 0 |
| SoGio / SoGioDem / LoaiOT / HinhThucBu *(giữ)* | | | PhieuOT | Tính từ phân đoạn |

CHECK bổ sung: `CK_DonTu_ThoiGianOTThucTe` – `[ThoiDiemKetThucThucTe] IS NULL OR [ThoiDiemKetThucThucTe] > [ThoiDiemBatDauThucTe]`; `CK_DonTu_GioCongNhan` – `[GioCongNhan] IS NULL OR [GioCongNhan] >= 0`.
Index bổ sung: `(NguoiLapId)`; `(LoaiNghiPhepId)`; giữ `(NhanVienId, NgayOT)`, `(TrangThai, Loai)`.

### 3.5 `DonNghiPhepNgay` **(mới)**
| Cột | Kiểu | Null | Ghi chú |
|---|---|---|---|
| Id | int PK | | |
| DonTuId | int FK → DonTu (cascade) | | |
| Ngay | date | | |
| Buoi | tinyint (`BuoiNghi`) | | CaNgay / Sang / Chieu |
| SoNgay | decimal(3,1) | | 1 hoặc 0,5 |
| SoGio | decimal(5,2) | ✓ | Nghỉ bù |
| + `BaseEntity` | | | |

UQ `(DonTuId, Ngay)`. Index `(Ngay)` cho kiểm trùng và tổng hợp tháng. Kiểm trùng đơn: join `DonTu` trạng thái còn hiệu lực theo `NhanVienId` + `Ngay`, so `Buoi` (CaNgay trùng mọi buổi).

### 3.6 `PhieuOTPhanDoan` **(mới)**
| Cột | Kiểu | Null | Ghi chú |
|---|---|---|---|
| Id | int PK | | |
| DonTuId | int FK → DonTu (cascade) | | Phiếu OT |
| TuLuc / DenLuc | datetime2 (UTC) | | |
| NgayLich | date | | Ngày lịch địa phương của đoạn |
| LoaiNgay | tinyint (`LoaiOT`) | | |
| LaDem | bit | | |
| SoGio | decimal(5,2) | | |
| HeSo | decimal(5,2) | | Snapshot, VD 2.10 |
| LaTheoGioCongNhan | bit | | false = theo khoảng duyệt; true = theo giờ xác nhận (bộ cũ bị xóa khi xác nhận) |
| + `BaseEntity` | | | |

Index `(DonTuId)`, `(NgayLich, LoaiNgay)`. CHECK `DenLuc > TuLuc`, `SoGio > 0`.

### 3.7 `SoDuNghi` – cột bổ sung
| Cột | Kiểu | Ghi chú |
|---|---|---|
| MaNguon **(mới)** | nvarchar(60) null | Khóa chống trùng (02 §3.1) |

Index **(mới)**: UQ `(NhanVienId, MaNguon)` WHERE `MaNguon IS NOT NULL AND DaXoa = 0`; `(ButToanGocId)`; `(DonTuId)`. Giữ `(NhanVienId, LoaiQuy, NgayHieuLuc)`, `CK_SoDuNghi_NgayHetHan`.

### 3.8 Cột định mức phép
| Bảng | Cột | Kiểu | Ghi chú |
|---|---|---|---|
| `ChucDanh` | SoNgayPhepNamCoBan **(mới)** | tinyint, default 12 | CHECK 12–16 |
| `NhanVien` | SoNgayPhepNamRieng **(mới)** | tinyint null | Ghi đè; CHECK null hoặc 12–16 |

### 3.9 `KyPhepNam` **(mới – v0.13)**
| Cột | Kiểu | Ghi chú |
|---|---|---|
| Id | int PK | |
| Nam | int | UQ lọc `DaXoa = 0`; CHECK 2000–2100 |
| TrangThai | int (`TrangThaiKyPhep`) | default `Mo` |
| HanTon | date | Mặc định từ `PHEP_TON_HAN` (năm N+1) lúc tạo; CHECK `HanTon > DATEFROMPARTS(Nam, 12, 31)` |
| ThoiDiemChotNam, NguoiChotNamId | datetime2 null (UTC), int null (Id người dùng, không FK – như `HopDong.NguoiDuyetId`) | |
| ThoiDiemChotTon, NguoiChotTonId | datetime2 null (UTC), int null (Id người dùng, không FK – như `HopDong.NguoiDuyetId`) | |
| KyLuongQuyDoiId | int null FK `KyLuong` (Restrict) | Bắt buộc khi `DaChotTon` (CHECK) |
| GhiChu | nvarchar(500) null | Lý do mở lại gần nhất |
| RowVersion | rowversion | + cột kiểm toán `BaseEntity` |

### 3.10 `KyPhepNamNhanVien` **(mới – v0.13)**
| Cột | Kiểu | Ghi chú |
|---|---|---|
| Id | int PK | |
| KyPhepNamId, NhanVienId | int FK (Cascade / Restrict) | UQ `(KyPhepNamId, NhanVienId)` |
| DinhMuc, DaCap, DaDung, TonChuyen | decimal(5,1) | Ghi khi chốt năm (ngày) |
| TonDaDung, TonQuyDoiTien | decimal(5,1) null | Ghi khi chốt tồn |
| GioBuQuyDoi, GioBuDaDung, GioBuChuyenTien | decimal(6,2) | Nghỉ bù phát sinh trong năm N (giờ) – chỉ tổng hợp |

Ảnh chụp, không phải nguồn sự thật: báo cáo số dư luôn đọc `SoDuNghi`; chốt lại (sau mở lại) ghi đè ảnh chụp.

## 4. Tham số (`ThamSoHeThong`) **(mới)** – có ngày hiệu lực

| Mã | Mặc định | Ý nghĩa |
|---|---|---|
| `PHEP_THAM_NIEN_SO_NAM` | 5 | Số năm mỗi +1 ngày |
| `PHEP_TON_HAN` | `03-31` | Hạn dùng phép tồn (tháng-ngày năm sau); v0.13: giá trị mặc định khi tạo `KyPhepNam.HanTon` |
| `PHEP_THANG_DU_DIEU_KIEN_TY_LE` | 0.5 | Tháng được tính khi ngày làm + nghỉ hưởng lương ≥ tỷ lệ × ngày làm việc |
| `NGHI_BU_HAN_THANG` | 3 | Hạn nghỉ bù |
| `NGHI_BU_HE_SO_QUY_DOI` | 1 | Giờ nghỉ / giờ OT |
| `NGHI_BU_LE_TRUNG_GIO` | 8 | Giờ cộng khi lễ trùng ngày nghỉ tuần (Xoay ca) |
| `NGHI_BU_SAP_HET_HAN_NGAY` | 30 | Ngưỡng cảnh báo sắp hết hạn |
| `OT_GIO_CHUAN_NGAY` | 8 | Giờ chuẩn ngày của lịch quy ước |
| `OT_TRAN_THANG` / `OT_TRAN_NAM` | 40 / 200 | |
| `OT_TRAN_NGAY_TY_LE` / `OT_TRAN_NGAY_GIO` | 0.5 / 12 | |
| `OT_CANH_BAO_TY_LE` | 0.8 | Cảnh báo + cấp 2 |
| `OT_HE_SO_NGAY_THUONG` / `OT_HE_SO_NGHI_TUAN` / `OT_HE_SO_LE` | 1.5 / 2 / 3 | |
| `OT_PHU_TROI_DEM` / `OT_PHU_TROI_DEM_OT` | 0.3 / 0.2 | +30%, +20% × hệ số ngày |
| `OT_DEM_TU` / `OT_DEM_DEN` | `22:00` / `06:00` | |
| `OT_PHIEU_SAU_SO_NGAY` | 3 | Lập phiếu sau sự kiện tối đa |
| `OT_LE_TRONG_CA_TINH_TRAN` | true | ⚖️ Q-4C-11b |
| `DON_NGHI_TOI_DA_NGAY` | 180 | Độ dài tối đa một đơn |
| `BH_NGUONG_TAM_DUNG_NGAY` | 14 | Ngưỡng tín hiệu tạm dừng BHXH |
| `LICH_NGHI_CANH_BAO_TY_LE` | 0.3 | Lịch nghỉ phép: tô cảnh báo ngày có số người nghỉ ≥ tỷ lệ × NV bộ phận (tạm thay định biên đến M5) |

Định mức cơ bản 12 lấy từ cột `ChucDanh` (3.8), không cần tham số `PHEP_NAM_CO_BAN` như phân tích ban đầu.

## 5. View / SQL
- Không dùng view ở M4. Khả dụng và tổng hợp tháng truy vấn bằng LINQ trên index 3.5–3.7 (≤ 500 NV).
- Nếu tổng hợp tháng > 5 s khi UAT ⇒ cân nhắc view `vw_TongHopNghiOTThang` (ghi nợ kỹ thuật, không làm trước).

## 6. Quyền & ma trận **(mới / đổi)**

| Id | Mã | Mô tả | Admin | HR | TBP | KT | GM | NV |
|---|---|---|---|---|---|---|---|---|
| 52 | `PHEP.QUAN_LY` **(mới)** | Cấu hình loại nghỉ, ngày lễ, định mức; điều chỉnh / nhập số dư; cấp phép tay | T | T | – | – | – | – |
| 18 | `DON.TAO` *(đổi seed)* | Gửi đơn / tạo phiếu OT | – | **T (mới)** | B | – | – | C |
| 17, 19, 20 | `DON.XEM`, `DON.DUYET`, `DON.DUYET_CAP2` | *(giữ)* | | | | | | |
| 23, 24 | `BANG_CONG.CHOT`, `BANG_CONG.MO_KHOA` | *(giữ)* – dùng cho chốt / mở kỳ đơn từ | | | | | | |

Khai báo ngày nghỉ tuần: `DON.DUYET` (B / T). Seed quyền mới cho vai trò mặc định qua `VaiTroMacDinh` (vai trò tùy biến không tự thêm).

## 7. Lưu trữ tệp
Giấy tờ nghỉ lưu như `TaiLieu` của NV, `Loai = GiayToNghi`, cùng thư mục / giới hạn đuôi và dung lượng của M2. Tải về qua endpoint tệp bảo mật hiện có, kiểm `DON.XEM` theo phạm vi đơn.

## 8. Kế hoạch migration

| Đợt | Migration | Nội dung | Phá dữ liệu? |
|---|---|---|---|
| 4A | `ThemNenTangNghiPhep` | `LoaiNghiPhep` + seed; `NgayLe.Loai`; `NgayNghiTuanKhaiBao`; `ChucDanh.SoNgayPhepNamCoBan`, `NhanVien.SoNgayPhepNamRieng`; quyền 52 + `DON.TAO` HR; tham số §4; `LoaiTaiLieu` = 9 (enum, không đổi schema) | Không – chỉ thêm |
| 4B | `ThemKhoaNguonSoDuNghi` | `SoDuNghi.MaNguon` + index lọc; **v0.13**: `KyPhepNam`, `KyPhepNamNhanVien` (§3.9–3.10); `LoaiButToanNghi` = 11 (enum, không đổi schema) | Không |
| 4C | `MoRongDonNghiPhep` | `DonTu.NguoiLapId`, `TaiLieuId`, `LoaiNghiPhepId`, `BuoiBatDau/KetThuc`; `DonNghiPhepNgay` | Không |
| 4D | `ThemPhanDoanOT` | Cột xác nhận giờ trên `DonTu`; `PhieuOTPhanDoan`; CHECK mới | Không |
| 4E | – | Không đổi schema (dùng `KyLuong` có sẵn) | – |

- Bảng `DonTu`, `SoDuNghi` hiện **chưa có dữ liệu** (chưa có API) ⇒ thêm cột null không ảnh hưởng.
- Mỗi migration: kiểm file sinh ra, sinh script `dotnet ef migrations script --idempotent` vào `/database`, cập nhật `schema.sql`. Áp DB dev sau khi người dùng đồng ý (như M3).
