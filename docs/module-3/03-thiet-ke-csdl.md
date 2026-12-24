# 03 – Thiết kế CSDL – Module 3

> Đầu vào: [02-thiet-ke-nghiep-vu.md](02-thiet-ke-nghiep-vu.md) · Quy ước: [skill ef-sql-sync], tiền `decimal(18,2)`, ngày `date` (`DateOnly`), mọi bảng kế thừa `BaseEntity` (Id, NgayTao, NguoiTao, NgayCapNhat, NguoiCapNhat, DaXoa, RowVersion)
> Ký hiệu: **(mới)** bảng / cột / giá trị chưa có trong code hiện tại; phần còn lại đã tồn tại.

## 1. Sơ đồ quan hệ

```mermaid
erDiagram
    NhanVien ||--o{ HopDong : co
    HopDong ||--o{ PhuLucHopDong : co
    HopDong ||--o{ HopDongPhuCap : "muc phu cap theo ngay"
    PhuLucHopDong ||--o{ HopDongPhuCap : "thay doi"
    LoaiPhuCap ||--o{ HopDongPhuCap : loai
    HopDong |o--o| HopDong : "HopDongTruoc"
    QuyetDinhNhanSu |o--o{ PhuLucHopDong : sinh
    MauVanBan ||--o{ MauVanBanPhienBan : "phien ban (moi)"
    MauVanBanPhienBan ||--o{ LichSuInVanBan : "in bang (moi)"
    NguoiKyDaiDien ||--o{ LichSuInVanBan : "ky (moi)"
    HopDong ||--o{ LichSuInVanBan : "in (moi)"
    PhuLucHopDong ||--o{ LichSuInVanBan : "in (moi)"
    HopDong ||--o{ LichSuXuLyHopDong : "(moi)"
    PhuLucHopDong ||--o{ LichSuXuLyHopDong : "(moi)"
    TaiLieu |o--o| HopDong : "ban scan (moi)"
    TaiLieu |o--o| PhuLucHopDong : "ban scan (moi)"
    HopDong ||--o{ BienDongBaoHiem : sinh
    PhuLucHopDong ||--o{ BienDongBaoHiem : sinh
```

## 2. Enum

| Enum | Giá trị | Ghi chú |
|---|---|---|
| `TrangThaiHopDong` | `Nhap 1`, `HieuLuc 2`, `HetHan 3`, `ChamDut 4`, **(mới)** `ChoDuyet 5`, `ChoKy 6`, `DaKy 7`, `DaHuy 8` | Dùng chung cho phụ lục (D1) |
| **(mới)** `HanhDongHopDong` | `CapNhat 1` … `TaiKy 12` | [02 §2](02-thiet-ke-nghiep-vu.md#2-máy-trạng-thái-hợp-đồng) |
| **(mới)** `NguonTaoHopDong` | `ThuCong 1`, `TuyenDung 2`, `QuyetDinh 3`, `NhapLieu 4`, `TaiKy 5` | |
| **(mới)** `LoaiVanBan` | `HopDong 1`, `PhuLuc 2` (dự phòng `QuyetDinh 3`) | |
| **(mới)** `DinhDangIn` | `Docx 1`, `Pdf 2` | |
| **(mới)** `LyDoChamDutHopDong` | `HetHanKhongTaiKy 1`, `NldDonPhuong 2`, `NsdldDonPhuong 3`, `ThoaThuan 4`, `NghiHuu 5`, `ThayThe 6`, `ChuyenChinhThuc 7`, `KyLuatSaThai 8`, `Khac 9` | `LyDoChamDut` (chuỗi) giữ làm diễn giải |
| **(mới)** `VungLuongToiThieu` | `I 1`, `II 2`, `III 3`, `IV 4` | |
| `LoaiTaiLieu` | … `Khac 6`, **(mới)** `HopDongDaKy 7`, `PhuLucDaKy 8` | Bản scan lưu vào `TaiLieu` – hiện luôn trong tab Tài liệu NV |

## 3. Bảng

### 3.1 `HopDong` – cột bổ sung **(mới)**

| Cột | Kiểu | Null | Ghi chú |
|---|---|---|---|
| `NguonTao` | int | ✖ | `NguonTaoHopDong`, mặc định 1 |
| `LuongHieuQua` | decimal(18,2) | ✖ | **(2026-12-23)** Lương hiệu quả – mức chuẩn hệ số 1.0; mặc định 0, CK ≥ 0. Lương thỏa thuận = `LuongCoBan + LuongHieuQua` (tính, không lưu) – BR-45 |
| `LuongChinhThucDuKien` | decimal(18,2) | ✔ | Bắt buộc khi thử việc (BR-32); = **lương thỏa thuận** chính thức dự kiến |
| `DiaDiemLamViec` | nvarchar(300) | ✔ | In mẫu |
| `ThoiGioLamViec` | nvarchar(300) | ✔ | In mẫu |
| `HoSoTuyenDungId` | int FK | ✔ | Khi `NguonTao = TuyenDung` |
| `NguoiDuyetId` / `NgayDuyet` | int FK NguoiDung / datetime2 | ✔ | |
| `LyDoTraLai` | nvarchar(1000) | ✔ | Xóa khi trình lại |
| `LyDoHuy` | nvarchar(1000) | ✔ | |
| `LyDoChamDutLoai` | int | ✔ | `LyDoChamDutHopDong` |
| `QuyetDinhChamDutId` | int FK | ✔ | QĐ thôi việc |
| `NguoiKyDaiDienId` | int FK | ✔ | Người ký của lần in được xác nhận |
| `LichSuInDaKyId` | int FK | ✔ | Lần in đã ký (FR-IN-05) |
| `BanScanTaiLieuId` | int FK TaiLieu | ✔ | Bắt buộc từ `DaKy` (CK) · **chưa tạo – scan tạm hoãn (2026-12-23)** |
| `NgayXacNhanKy` | datetime2 | ✔ | Thời điểm HR xác nhận |

Ngữ nghĩa `NgayKy`: ngày ký dự kiến khi `< DaKy`, ngày ký thực tế từ `DaKy` ([02 §5](02-thiet-ke-nghiep-vu.md#5-in-trình-ký--xác-nhận-đã-ký--kích-hoạt)).

**Ràng buộc mới**
- `CK_HopDong_Scan`: `TrangThai NOT IN (2,3,4,7) OR BanScanTaiLieuId IS NOT NULL` (HĐ nhập liệu cũng phải có scan – FR-HD-10). · **Chưa tạo** ở bản cơ bản 3C (scan tạm hoãn, 2026-12-23).
- `CK_HopDong_ThuViec`: `Loai <> 1 OR LuongChinhThucDuKien IS NOT NULL`.
- `CK_HopDong_LuongHieuQua`: `LuongHieuQua >= 0`.
- `CK_HopDong_HetHan`: `Loai = 3 OR NgayHetHan IS NOT NULL` (đã có dạng tương đương – rà lại ở migration).
- Giữ unique lọc `UX_HopDong_NhanVien_HieuLuc (NhanVienId) WHERE TrangThai = 2 AND DaXoa = 0`.
- Chỉ mục: `IX_HopDong_TrangThai_NgayHetHan`, `IX_HopDong_NhanVien_NgayHieuLuc`.

### 3.2 `PhuLucHopDong` – cột bổ sung **(mới)**

`TrangThai` int (mặc định 1), `NguonTao` int, `LuongHieuQuaMoi` decimal(18,2) null **(2026-12-23)**, `NguoiDuyetId`, `NgayDuyet`, `LyDoTraLai`, `LyDoHuy`, `NguoiKyDaiDienId`, `LichSuInDaKyId`, ~~`BanScanTaiLieuId`~~ *(không tạo – scan hoãn)*, `NgayXacNhanKy`, `SoThuTu` int (sinh `SoPhuLuc`). Mở rộng `CK_PhuLucHopDong_Luong` thêm `LuongHieuQuaMoi IS NULL OR LuongHieuQuaMoi >= 0` *(v0.9)*.
- Unique `UX_PhuLuc_HopDong_NgayHieuLuc (HopDongId, NgayHieuLuc) WHERE TrangThai NOT IN (8) AND DaXoa = 0` (FR-PL-06).
- Unique `UX_PhuLuc_HopDong_SoThuTu (HopDongId, SoThuTu)`.
- `CK_PhuLuc_Scan` như HĐ (trạng thái 2, 7). *(phụ thuộc quyết định scan – tạm hoãn)* **Không tạo ở 3D.**
- **Dữ liệu hiện có**: phụ lục cũ (nếu có seed) migrate `TrangThai = 2` (hiệu lực). *(2026-12-23: DB dev 0 phụ lục.)*
- *(v0.9)* Phụ lục tay **không** ghi `ChucDanhMoiId` (service chặn); chỉ phụ lục `NguonTao = QuyetDinh` mang chức danh mới.

### 3.3 `HopDongPhuCap` (giữ nguyên)
*(v0.10)* Ràng buộc `CK_HopDongPhuCap_TyLe` nới thành `[TyLe] IS NULL OR [TyLe] >= 0` (trước: > 0) để phụ cấp tỷ lệ mức 0 (bỏ phụ cấp) từ phụ lục ghi được; nằm trong migration `MoRongPhuLucHopDong`.

Đã đủ cho phụ lục (`PhuLucHopDongId`, `NgayHieuLuc`). Bổ sung quy ước: dòng thuộc phụ lục chỉ được tạo khi phụ lục **hiệu lực**; trước đó thay đổi phụ cấp đề xuất lưu ở **(mới)** `PhuLucPhuCapDeXuat` (PhuLucHopDongId, LoaiPhuCapId, SoTienMoi decimal(18,2) null, **TyLeMoi decimal(9,4) null** *(v0.9)* – đúng một khác null theo đơn vị của loại; mức 0 = bỏ; unique `(PhuLucHopDongId, LoaiPhuCapId)`) để không lẫn vào lương áp dụng.

### 3.3a Quyết định nhân sự – cột bổ sung *(v0.9, đợt 3D)*
- `QuyetDinhNhanSu.LuongHieuQuaMoi` decimal(18,2) null (BR-45) – cùng `LuongCoBanMoi`, `LuongDongBaoHiemMoi` (đã có) cho `ThayDoiLuong`, `BoNhiem`, `MienNhiem`, `DieuChuyen`.
- `QuyetDinhPhuCap`: `SoTienMoi` → **null được**, thêm `TyLeMoi` decimal(9,4) null; CK đúng một khác null. Bảng chưa có dữ liệu (DB dev 0 dòng) ⇒ đổi nullable an toàn.

### 3.4 `LoaiPhuCap` (giữ nguyên) – seed 6 loại mẫu (FR-PC-03)

| Ma | Ten | ChiuThue | TinhBaoHiem | CachTinh | MucMienThue |
|---|---|---|---|---|---|
| `AN_CA` | Phụ cấp ăn ca | ✔ | ✖ | TheoNgayCong | 730.000 (tham khảo – HR xác nhận) |
| `XANG_XE` | Phụ cấp xăng xe | ✔ | ✖ | TheoThang | – |
| `DIEN_THOAI` | Phụ cấp điện thoại | ✔ | ✖ | TheoThang | – |
| `TRACH_NHIEM` | Phụ cấp trách nhiệm | ✔ | ✔ | TheoThang | – |
| `DOC_HAI` | Phụ cấp độc hại | ✔ | ✔ | TheoThang | – |
| `NGOAI_NGU` | Phụ cấp ngoại ngữ | ✔ | ✖ | TheoThang | – |

### 3.5 Bảng mới

**`MauVanBan`**

| Cột | Kiểu | Ghi chú |
|---|---|---|
| `Ten` | nvarchar(200) | |
| `LoaiVanBan` | int | `LoaiVanBan` |
| `LoaiHopDong` | int null | null = mọi loại |
| `LaMacDinh` | bit | Unique lọc `(LoaiVanBan, ISNULL(LoaiHopDong,0)) WHERE LaMacDinh = 1 AND DangHoatDong = 1 AND DaXoa = 0` |
| `DangHoatDong` | bit | |
| `PhienBanHienTai` | int | |
| `GhiChu` | nvarchar(1000) null | |

**`MauVanBanPhienBan`**

| Cột | Kiểu | Ghi chú |
|---|---|---|
| `MauVanBanId` | FK | |
| `PhienBan` | int | Unique `(MauVanBanId, PhienBan)` |
| `TenFile`, `DuongDan`, `KichThuoc`, `BamSha256` | | Tệp đã chuẩn hóa run (§4.1 nghiệp vụ) |
| `DanhSachTruong` | nvarchar(max) | JSON: trường hợp lệ / lạ / vòng lặp |
| `GhiChuThayDoi` | nvarchar(500) null | |

**`NguoiKyDaiDien`**

| Cột | Kiểu | Ghi chú |
|---|---|---|
| `HoTen`, `ChucVu` | nvarchar(150) | |
| `NhanVienId` | FK null | |
| `LaDaiDienPhapLuat` | bit | |
| `SoGiayUyQuyen`, `NgayUyQuyen` | nvarchar(100) / date null | CK: `LaDaiDienPhapLuat = 1 OR SoGiayUyQuyen IS NOT NULL` |
| `HieuLucTu`, `HieuLucDen` | date / date null | |
| `LaMacDinh` | bit | Unique lọc `WHERE LaMacDinh = 1 AND DaXoa = 0` |
| `DangHoatDong` | bit | |

**`LichSuInVanBan`**

| Cột | Kiểu | Ghi chú |
|---|---|---|
| `HopDongId` / `PhuLucHopDongId` | FK null | CK: đúng một khác null |
| `MauVanBanPhienBanId` | FK | |
| `NguoiKyDaiDienId` | FK | |
| `LanIn` | int | Unique `(HopDongId, PhuLucHopDongId, LanIn)` |
| `MaTraCuu` | char(8) | Unique; chữ + số không nhầm lẫn (bỏ 0/O/1/I) |
| `DinhDang` | int | |
| `TenFile`, `DuongDan`, `BamSha256` | | Tệp đã sinh |
| `DuLieuTron` | nvarchar(max) | JSON ảnh chụp dữ liệu (đối chiếu sau này) |
| `ConHieuLuc` | bit | false khi thu hồi / hủy |
| `NguoiIn`, `ThoiDiemIn` | | = NguoiTao, NgayTao |

**`LichSuXuLyHopDong`** – (HopDongId / PhuLucHopDongId, HanhDong int, TuTrangThai, DenTrangThai, YKien nvarchar(1000), NguoiThucHienId, ThoiDiem). Cùng khuôn `LichSuTuyenDung` M2.

**`ThongTinDonVi`** (một dòng, Id = 1): `TenPhapNhan`, `TenVietTat`, `MaSoThue`, `DiaChi`, `DienThoai`, `Email`, `SoTaiKhoan`, `NganHang`, `Vung` (int `VungLuongToiThieu`), `DiaDiemLamViecMacDinh`, `ThoiGioLamViecMacDinh`. Seed giá trị rỗng + vùng I; HR/Admin sửa (quyền `CAU_HINH.SUA_HE_THONG`).

**`LuongToiThieuVung`**: `Vung` int, `MucThang` decimal(18,2), `MucGio` decimal(18,2), `NgayHieuLuc` date, `CanCu` nvarchar(200). Unique `(Vung, NgayHieuLuc)`. Seed theo nghị định hiện hành (HR xác nhận số liệu khi UAT – PRD §11.2 #16); sửa bằng quyền `CAU_HINH.SUA_LUONG`.

## 4. Tham số (`ThamSoHeThong`) **(mới)**

| Mã | Mặc định | Mô tả |
|---|---|---|
| `HD_CANH_BAO_HET_HAN_NGAY` | 30 | Ngưỡng cảnh báo HĐ / thử việc sắp hết hạn |
| `HD_XDTH_SO_LAN_TOI_DA` | 2 | Số HĐ XĐTH liên tiếp tối đa |
| `HD_XDTH_THOI_HAN_TOI_DA_THANG` | 36 | |
| `HD_TY_LE_LUONG_THU_VIEC` | 85 | % |
| `HD_THU_VIEC_DONG_BH` | false | HĐ thử việc riêng có đóng BHXH |
| `HD_DINH_DANG_SO` | `HD-{yyyy}-{00000}` | Số HĐ |
| `HD_DINH_DANG_SO_PHU_LUC` | `{SoHD}/PL-{00}` | Số phụ lục |

Thêm hằng tương ứng vào `MaThamSo`, seed trong `ThamSoMacDinh` (Id tiếp theo sau 5 tham số hiện có). `Dashboard:SoNgayCanhBaoHetHan` trong appsettings chuyển sang đọc `HD_CANH_BAO_HET_HAN_NGAY` (giữ appsettings làm dự phòng – ghi nợ kỹ thuật nếu không làm ngay). *(v0.11: làm ở B3E.2 – cảnh báo HĐ đọc `HD_CANH_BAO_HET_HAN_NGAY`, chứng chỉ đọc `CHUNG_CHI_CANH_BAO_NGAY`; appsettings chỉ dùng khi thiếu tham số.)*

## 5. View

**`vw_LuongApDung`** – mỗi dòng là một **đoạn** mức lương không đổi:

| Cột | Nguồn |
|---|---|
| `NhanVienId`, `HopDongId`, `PhuLucHopDongId` (null = mức gốc HĐ) | |
| `TuNgay` | `NgayHieuLuc` HĐ / phụ lục |
| `DenNgay` | `LEAD(TuNgay) − 1` trong cùng HĐ, chặn bởi `COALESCE(NgayChamDut, NgayHetHan)` · *v0.9: thay bằng `TuNgayKeTiep` (exclusive, truy vấn con `MIN(NgayHieuLuc) > TuNgay`) + `NgayKetThucHopDong`; service tính `DenNgay` – vì "− 1 ngày" khác cú pháp SQL Server / SQLite* |
| `LuongCoBan`, `LuongHieuQua`, `LuongDongBaoHiem`, `ChucDanhId`, `HinhThucTraLuong` | Coalesce lũy kế theo từng trường (window `LAST_VALUE … IGNORE NULLS` không có trên SQL Server ⇒ dùng `OUTER APPLY (SELECT TOP 1 … WHERE x IS NOT NULL ORDER BY NgayHieuLuc DESC)`) · *v0.9: dùng truy vấn con tương quan theo `MAX(NgayHieuLuc)` thay `OUTER APPLY … TOP 1` – quy ước `DinhNghiaView` là **một định nghĩa** chạy cả SQL Server lẫn SQLite test (không `TOP`)* |

Điều kiện: HĐ `TrangThai IN (2,3,4)`, phụ lục `TrangThai = 2`, `DaXoa = 0`. Phụ cấp lấy riêng từ `HopDongPhuCap` (đã theo ngày). View tạo qua `DinhNghiaView` + `BocExec` như `vw_TienDoTuyenDung`; SQLite test dùng định nghĩa tương đương (không `OUTER APPLY` ⇒ subquery tương quan).

**`vw_HopDongSapHetHan`**: HĐ `HieuLuc` có `NgayHetHan` + `SoNgayConLai = DATEDIFF(day, GETDATE(), NgayHetHan)`, cờ `LaThuViec`, `CoHopDongKeTiep` (tồn tại HĐ `HopDongTruocId = Id` ở trạng thái `ChoDuyet…DaKy`), `NhanVienId`, `BoPhanId`. Service lọc theo tham số ngưỡng & phạm vi.

> **v0.11 (2026-12-23 – Q-3E-09): bỏ `vw_HopDongSapHetHan`.** Định nghĩa trên dùng `GETDATE()` / `DATEDIFF` (trái quy tắc view cú pháp chung, không chạy trên SQLite test) và trùng chức năng `danhSachHopDong(sapHetHanTrongNgay)`. Cảnh báo và danh sách sắp hết hạn tính bằng LINQ trên `HopDong` trong service.

Không dùng stored procedure ở M3: logic kích hoạt cần giao dịch nhiều bảng nhưng nằm trong service (có test SQLite); SP để M5 (tính lương) theo quy tắc 5.

## 6. Quyền & ma trận **(mới)**

Vai trò: 1 Admin, 2 HR, 3 TBP, 4 Kế toán, 5 GM, 6 Nhân viên; `T` toàn KS, `B` bộ phận, `C` cá nhân.

| Id | Mã | Tên | Phân hệ | Phạm vi | Mặc định |
|---|---|---|---|---|---|
| 49 | `HOP_DONG.DUYET` | Duyệt / trả lại hợp đồng, phụ lục | Hợp đồng | ✖ | `5T` |
| 50 | `MAU_VAN_BAN.QUAN_LY` | Quản lý mẫu văn bản, người ký đại diện | Hợp đồng | ✖ | `1T 2T` |
| 51 | `HOP_DONG.XEM_LUONG` | Xem lương, phụ cấp trong hợp đồng | Hợp đồng | ✔ | `1T 2T 4T 5T 6C` |

`VaiTroQuyen` mới: Id **130–137** (8 dòng: 49×1, 50×2, 51×5). Quyền hiện có giữ nguyên: `HOP_DONG.XEM` (`1T 2T 3B 4T 5T 6C`), `HOP_DONG.QUAN_LY` (`2T`). Người dùng phải đăng nhập lại để nhận quyền mới (như M2).

## 7. Lưu trữ tệp
- Mẫu: `mau-van-ban/{mauId}/v{phienBan}.docx`; bản in: `van-ban-in/{yyyy}/{MM}/{maTraCuu}.{docx|pdf}`; scan: theo cơ chế `TaiLieu` hiện có. *(scan tạm hoãn – 2026-12-23)*
- Không xóa vật lý tệp đã in / scan (thời gian lưu – PRD §11.2 #19).

## 8. Kế hoạch migration

| Đợt | Migration | Nội dung |
|---|---|---|
| 3A | `ThemNenTangHopDong` | `ThongTinDonVi`, `LuongToiThieuVung`, `NguoiKyDaiDien`, tham số, seed phụ cấp, quyền 49–51 + VaiTroQuyen 130–137 |
| 3B | `MoRongVongDoiHopDong` | Cột mới `HopDong` (trừ in/scan) gồm `LuongHieuQua` (NOT NULL default 0 – HĐ cũ = 0), `LichSuXuLyHopDong`, enum mới (không đổi dữ liệu khác) |
| 3C | `ThemMauVanBanVaInTrinhKy` ✅ (`20261223070250`, đã áp DB dev) | `MauVanBan`, `MauVanBanPhienBan`, `LichSuInVanBan`, cột `HopDong.NguoiKyDaiDienId`, `LichSuInDaKyId`, `NgayXacNhanKy`. **Không** có `BanScanTaiLieuId` / `CK_HopDong_Scan` (scan tạm hoãn – thêm ở migration riêng khi chốt) |
| 3D | `MoRongPhuLucHopDong` | Cột phụ lục (gồm `LuongHieuQuaMoi`, không có scan), `PhuLucPhuCapDeXuat` (có `TyLeMoi`), unique; `QuyetDinhNhanSu.LuongHieuQuaMoi`; `QuyetDinhPhuCap` (`SoTienMoi` null được, `TyLeMoi`); `vw_LuongApDung` (có `LuongHieuQua`, một định nghĩa chung) – chỉ thêm / nới null, không mất dữ liệu |
| Sau 3D | *(đề xuất tăng lương – chờ phân tích)* | Bảng hệ số hiệu quả tháng, đề xuất tăng lương – thiết kế khi phân tích chức năng (PRD §11.2 #20) |
| 3E | *(không bắt buộc)* | v0.11: bỏ view `vw_HopDongSapHetHan`. Tùy chọn: index lọc duy nhất chống trùng biến động BH `(HopDongId, PhuLucHopDongId, QuyetDinhId, PhuongAn) WHERE TrangThai <> 4 AND DaXoa = 0` – chỉ thêm (không phá dữ liệu) |
| 3F | *(không có)* | Dữ liệu mẫu bằng code (cờ `Seed:DuLieuMau`, chỉ Development / E2E), không qua `HasData`; tệp mẫu .docx chuẩn ở `database/seed/mau-van-ban/` |

Mỗi migration: `dotnet ef migrations add`, rà `has-pending-model-changes`, cập nhật `database/schema.sql` + `init_schema.sql`, chạy script 2 lần trên CSDL tạm (idempotent), sao lưu CSDL dev trước khi `database update` (như M2).
