# Thiết kế CSDL – Hệ thống Quản lý Nhân sự Khách sạn

> Phiên bản 2.0 · 2026-12-17 · Migration: `KhoiTao` → `ThemMoHinhDuLieuCotLoi` → `ThemTaiKhoanVaDanhMuc` → `ThemQuyetDinhBaoHiemThue`
> Tham chiếu: [PRD.md](PRD.md) §2–§8 · Script: [`/database/init_schema.sql`](../database/init_schema.sql) (tạo mới) và [`/database/schema.sql`](../database/schema.sql) (idempotent)
> **Thay đổi M2 đã thiết kế, chưa migration** (`TinhThanh`, cột mới trên `NhanVien`, 8 bảng tuyển dụng, 2 view): xem [module-2/03-thiet-ke-csdl.md](module-2/03-thiet-ke-csdl.md). Tài liệu này sẽ cập nhật đầy đủ khi chạy các migration M2.

Tổng cộng **63 bảng** (kể cả `__EFMigrationsHistory`):

| Nhóm | Số bảng | Bảng |
|---|---|---|
| Nền | 11 | Identity đã đổi tên (`NguoiDung`, `VaiTro`, `NguoiDungVaiTro`, `NguoiDungClaim`, `VaiTroClaim`, `NguoiDungDangNhapNgoai`, `NguoiDungToken`), `RefreshToken`, `ThamSoHeThong`, `AuditLog`, `__EFMigrationsHistory` |
| Nghiệp vụ cốt lõi M2–M5 | 35 | §3.1–§3.7 |
| Tài khoản, phân quyền, danh mục | 5 | `Quyen`, `VaiTroQuyen`, `NhatKyDangNhap`, `LoaiDanhMuc`, `DanhMuc` |
| Quyết định, BHXH, thuế, kê khai | 12 | §3.10–§3.12 |

Có 125 khóa ngoại, 58 CHECK constraint và 48 unique index có lọc.

---

## 1. Nguyên tắc thiết kế

| # | Quyết định | Lý do |
|---|---|---|
| 1 | Mọi entity nghiệp vụ kế thừa `BaseEntity`: `Id` int identity, `NgayTao`/`NguoiTao`/`NgayCapNhat`/`NguoiCapNhat` (UTC), `DaXoa`, `RowVersion` | Audit, soft delete (global query filter), optimistic concurrency và `AuditLog` dùng chung một cơ chế. `LogChamCong` cũng dùng int vì ~400k dòng/năm vẫn còn rất xa giới hạn. Ngoại lệ: `Quyen` (Id cố định từ code, không audit) và `NhatKyDangNhap` (`bigint`, chỉ ghi thêm) |
| 2 | **Không xóa cứng**. FK mặc định `ON DELETE NO ACTION` (Restrict). `CASCADE` chỉ dùng cho quan hệ thành phần: `CaDoanGio`, `MauXoayVongChiTiet`, `HopDongPhuCap`, `NguoiPhuThuoc`, `ChungChi`, `TaiLieu`, `LichSuDuyet`, `BangLuongChiTiet`, `KhoanLuongDong`, `QuyetDinhPhuCap`, `BangDongBaoHiemChiTiet`, `QuyetToanThueChiTiet` (cùng các bảng con Identity và `RefreshToken`) | Chống mất dữ liệu, tránh lỗi *multiple cascade paths* của SQL Server |
| 3 | Unique index lọc `[DaXoa] = 0`; cột nullable lọc thêm `IS NOT NULL` | Mã của bản ghi đã xóa mềm được dùng lại |
| 4 | Tiền và số lượng dùng `decimal(18,2)`. **Tỷ lệ và hệ số lưu dạng phần trăm** (1,5% → `1.50`; OT 150% → `150.00`; thuế 5% → `5.00`) | Nếu lưu `0.015` thì cần 3 chữ số thập phân |
| 5 | `DateOnly`→`date` (ngày nghiệp vụ), `TimeOnly`→`time` (giờ trong ca), `DateTime` UTC→`datetime2` (thời điểm) | PRD §8, §10. Một đoạn ca có `GioKetThuc < GioBatDau` là đoạn qua nửa đêm, và ca thuộc **ngày bắt đầu**. Tháng BHXH lưu `date` = ngày 01 của tháng |
| 6 | Dữ liệu theo ngày hiệu lực: giá trị tại ngày D = bản ghi mới nhất có `NgayHieuLuc ≤ D` | Áp dụng cho phụ lục HĐ, `HopDongPhuCap`, `BieuThueTNCN`, `ThamSoHeThong`. Tính lương đúng khi có thay đổi giữa tháng |
| 7 | `DonTu` dùng **TPH** (một bảng, cột phân biệt `Loai`) với 4 loại: `DonNghiPhep`, `PhieuOT`, `DonDoiCa`, `DonGiaiTrinhChamCong` | Một luồng duyệt và một bảng `LichSuDuyet` cho mọi loại đơn. Hàng chờ duyệt chỉ cần truy vấn một bảng |
| 8 | Số dư nghỉ lưu dạng **sổ cái bút toán** (`SoDuNghi`); biến động BHXH cũng là **sổ sự kiện** (`BienDongBaoHiem`) | PRD §6.6, §7.5 – kiểm toán được, tái hiện được trạng thái theo tháng |
| 9 | Dòng lương / dòng đóng BH lưu **snapshot** đầu vào (lương HĐ, bộ phận, STK, tỷ lệ JSON); hồ sơ kê khai lưu snapshot số liệu (JSON) | PRD §7.1, §7.7: kỳ đã khóa và hồ sơ đã nộp bất biến, tái hiện được |
| 10 | CHECK chỉ dùng cú pháp chung (so sánh, `IS NULL`, `BETWEEN`) | Chạy được trên cả SQL Server và SQLite (unit test) |
| 11 | Mã NV `NV000123` sinh ở tầng Application, không dùng `SEQUENCE` | SQLite không hỗ trợ sequence |
| 12 | Người duyệt/xác nhận là FK `int` tới `NguoiDung` (không có navigation trong Domain); FK tới `VaiTro` (`VaiTroQuyen.VaiTroId`, `ChucVu.VaiTroGoiYId`) cấu hình ở Infrastructure | Admin/GM có thể không có hồ sơ NV. Domain không phụ thuộc Identity |
| 13 | **Danh mục đơn giản dùng bảng chung** `LoaiDanhMuc` + `DanhMuc`; danh mục có thuộc tính nghiệp vụ riêng (bộ phận, chức vụ, loại phụ cấp, ca, khoản lương…) là bảng riêng | Thêm danh mục mới không cần migration. FK tới `DanhMuc` không ràng buộc được *loại* ⇒ service kiểm tra |
| 14 | **Seed bằng `HasData` với Id cố định**: `VaiTro` 1–6, `Quyen` (Id trong `DanhSachQuyen`), `VaiTroQuyen` (Id sinh theo thứ tự ma trận), `LoaiDanhMuc`/`DanhMuc` (Id = LoaiId × 1000 + thứ tự), `ChucVu` 1–5 | Seed nằm trong migration, chạy được bằng script SQL. **Chỉ nối thêm vào cuối danh sách**, không chèn giữa (Id sẽ dịch chuyển) |
| 15 | Quyết định nhân sự là **chứng từ gốc**: `LichSuCongTac`, `PhuLucHopDong`, `BoNhiemChucVu`, `BienDongBaoHiem` tham chiếu `QuyetDinhNhanSu` | PRD §3.6 – truy vết được mọi thay đổi chức vụ, lương, BH về một quyết định |

## 2. Sơ đồ quan hệ (vật lý)

### 2.1 Nhân sự, hợp đồng, ca, đơn từ, lương
```mermaid
erDiagram
    NguoiDung |o--o| NhanVien : "NhanVienId"
    BoPhan ||--o{ BoPhan : "BoPhanChaId"
    NhanVien |o--o{ BoPhan : "TruongBoPhanId"
    BoPhan ||--o{ ChucDanh : ""
    BoPhan ||--o{ NhanVien : ""
    ChucDanh ||--o{ NhanVien : ""
    CapBac |o--o{ NhanVien : ""
    NhanVien |o--o{ NhanVien : "QuanLyTrucTiepId"
    Kip |o--o{ NhanVien : ""
    NhanVien ||--o{ NguoiPhuThuoc : "cascade"
    NhanVien ||--o{ ChungChi : "cascade"
    NhanVien ||--o{ TaiLieu : "cascade"
    NhanVien ||--o{ LichSuCongTac : ""

    NhanVien ||--o{ HopDong : ""
    HopDong |o--o{ HopDong : "HopDongTruocId"
    HopDong ||--o{ PhuLucHopDong : ""
    HopDong ||--o{ HopDongPhuCap : "cascade"
    PhuLucHopDong |o--o{ HopDongPhuCap : ""
    LoaiPhuCap ||--o{ HopDongPhuCap : ""

    Ca ||--o{ CaDoanGio : "cascade"
    MauXoayVong ||--o{ MauXoayVongChiTiet : "cascade"
    Ca ||--o{ MauXoayVongChiTiet : ""
    MauXoayVong ||--o{ Kip : ""
    BoPhan ||--o{ DinhBien : ""
    Ca ||--o{ DinhBien : ""
    NhanVien ||--o{ LichLamViec : ""
    Ca ||--o{ LichLamViec : ""
    LichLamViec ||--o| NgayCong : "1-1"
    NhanVien ||--o{ LogChamCong : ""
    LichSuImportChamCong |o--o{ LogChamCong : ""

    NhanVien ||--o{ DonTu : ""
    DonTu ||--o{ LichSuDuyet : "cascade"
    LichLamViec |o--o{ DonTu : "DonDoiCa"
    NgayCong |o--o{ DonTu : "DonGiaiTrinh"
    NhanVien ||--o{ SoDuNghi : ""
    DonTu |o--o{ SoDuNghi : ""

    KyLuong ||--o{ BangCong : ""
    KyLuong ||--o{ XacNhanBangCongBoPhan : ""
    KyLuong ||--o{ BienDongLuong : ""
    KhoanLuong ||--o{ BienDongLuong : ""
    KyLuong ||--o| BangLuong : ""
    BangLuong ||--o{ BangLuongChiTiet : "cascade"
    HopDong ||--o{ BangLuongChiTiet : ""
    BangLuongChiTiet ||--o{ KhoanLuongDong : "cascade"
    KhoanLuong ||--o{ KhoanLuongDong : ""
```

### 2.2 Tài khoản, phân quyền, danh mục
```mermaid
erDiagram
    NguoiDung ||--o{ NguoiDungVaiTro : "cascade"
    VaiTro ||--o{ NguoiDungVaiTro : "cascade"
    NguoiDung ||--o{ RefreshToken : "cascade"
    NguoiDung |o--o{ NhatKyDangNhap : ""
    VaiTro ||--o{ VaiTroQuyen : ""
    Quyen ||--o{ VaiTroQuyen : ""
    LoaiDanhMuc ||--o{ DanhMuc : ""
    DanhMuc |o--o{ NhanVien : "DanToc, TonGiao, QuocTich, TrinhDoHocVan, NganHang, LyDoNghiViec"
    DanhMuc ||--o{ NguoiPhuThuoc : "QuanHeId"
```

### 2.3 Quyết định nhân sự, BHXH, thuế, kê khai
```mermaid
erDiagram
    NhanVien ||--o{ QuyetDinhNhanSu : ""
    QuyetDinhNhanSu ||--o{ QuyetDinhPhuCap : "cascade"
    LoaiPhuCap ||--o{ QuyetDinhPhuCap : ""
    ChucVu |o--o{ QuyetDinhNhanSu : ""
    LoaiPhuCap |o--o{ ChucVu : ""
    VaiTro |o--o{ ChucVu : "VaiTroGoiYId"
    NhanVien ||--o{ BoNhiemChucVu : ""
    ChucVu ||--o{ BoNhiemChucVu : ""
    BoPhan ||--o{ BoNhiemChucVu : ""
    QuyetDinhNhanSu ||--o{ BoNhiemChucVu : "BoNhiem / MienNhiem"
    QuyetDinhNhanSu |o--o{ LichSuCongTac : ""
    QuyetDinhNhanSu |o--o{ PhuLucHopDong : "QuyetDinhId"
    PhuLucHopDong |o--o{ QuyetDinhNhanSu : "PhuLucHopDongId"

    NhanVien ||--o{ BienDongBaoHiem : ""
    QuyetDinhNhanSu |o--o{ BienDongBaoHiem : ""
    HopDong |o--o{ BienDongBaoHiem : ""
    PhuLucHopDong |o--o{ BienDongBaoHiem : ""
    DonTu |o--o{ BienDongBaoHiem : ""
    HoSoKeKhai |o--o{ BienDongBaoHiem : ""
    KyLuong ||--o| BangDongBaoHiem : ""
    BangDongBaoHiem ||--o{ BangDongBaoHiemChiTiet : "cascade"
    NhanVien ||--o{ BangDongBaoHiemChiTiet : ""
    NhanVien ||--o{ HoSoHuongCheDo : ""
    DonTu |o--o{ HoSoHuongCheDo : ""
    HoSoKeKhai |o--o{ HoSoHuongCheDo : ""

    NhanVien ||--o{ HoSoThueNam : ""
    HoSoKeKhai ||--o{ QuyetToanThueChiTiet : "cascade"
    NhanVien ||--o{ QuyetToanThueChiTiet : ""
    KyLuong |o--o{ QuyetToanThueChiTiet : "XuLyTaiKyLuongId"
    NhanVien ||--o{ ChungTuKhauTruThue : ""
    HoSoKeKhai |o--o{ NguoiPhuThuoc : "dang ky NPT"
```

## 3. Danh mục bảng

Ký hiệu: **UQ** = unique (lọc `DaXoa = 0`) · **CK** = CHECK · **IX** = index · (C) = cascade, còn lại là Restrict. Mọi bảng đều có thêm các cột của `BaseEntity` (trừ ngoại lệ ở §1 #1).

### 3.1 Tổ chức (PRD §3.1–3.2)
| Bảng | Cột chính | Khóa & ràng buộc |
|---|---|---|
| `BoPhan` | Ma, Ten, BoPhanChaId?, TruongBoPhanId?, VanHanh24x7, NhomLaoDongMacDinh, HuongServiceCharge, DangHoatDong | UQ Ma · FK tự tham chiếu · FK TruongBoPhanId→NhanVien · CK không tự làm cha |
| `ChucDanh` | Ma, Ten, BoPhanId, TrinhDoYeuCau (tính hạn thử việc 60/30/6 ngày) | UQ Ma |
| `CapBac` | Ma, Ten, Bac, LuongToiThieu, LuongToiDa, HeSoDiemSVC | UQ Ma, UQ Bac · CK Bac ≥ 1, khung lương hợp lệ, hệ số ≥ 0 |

### 3.2 Nhân sự (PRD §3.3–3.4)
| Bảng | Cột chính | Khóa & ràng buộc |
|---|---|---|
| `NhanVien` | Định danh; **nhân thân**: DanTocId?, TonGiaoId?, QuocTichId?, TrinhDoHocVanId? (→ `DanhMuc`), TinhTrangHonNhan?, QueQuan; giấy tờ (CCCD, MST); **BH & thuế**: MaSoBHXH, NoiKCBMa, NoiKCBTen, NgayThamGiaBHXH?, TrangThaiBaoHiem, TinhTrangCuTru, LaDoanVienCongDoan; liên hệ; ngân hàng (NganHangId? → `DanhMuc`); BoPhanId, ChucDanhId, CapBacId?, QuanLyTrucTiepId?, KipId?, NgayVaoLam, LoaiHinhLamViec, NhomLaoDong, TrangThai, NgayNghiViec?, LyDoNghiViecId? (→ `DanhMuc`), GhiChuNghiViec | UQ MaNhanVien · UQ SoCCCD, UQ MaSoThue, UQ MaSoBHXH (lọc NOT NULL) · CK NgayNghiViec ≥ NgayVaoLam · IX (BoPhanId, TrangThai) |
| `NguoiPhuThuoc` (C) | HoTen, QuanHeId (→ `DanhMuc`), MST/CCCD, GiamTruTuNgay, GiamTruDenNgay?; **TrangThaiDangKy, NgayDangKy?, HoSoKeKhaiId?** (lô 07/ĐK-NPT) | CK Đến ≥ Từ |
| `ChungChi` (C) | Loai, Ten, SoHieu, NgayCap, NgayHetHan? | CK HetHan ≥ Cap · IX NgayHetHan (cảnh báo ≤ 30 ngày) |
| `TaiLieu` (C) | Loai, TenFile, DuongDan, KieuNoiDung, KichThuoc | CK KichThuoc ≥ 0 |
| `LichSuCongTac` | LoaiThayDoi, NgayHieuLuc, **QuyetDinhId?** (→ `QuyetDinhNhanSu`), BoPhan/ChucDanh/CapBac/NhomLaoDong cũ–mới | IX (NhanVienId, NgayHieuLuc) |

### 3.3 Hợp đồng (PRD §4)
| Bảng | Cột chính | Khóa & ràng buộc |
|---|---|---|
| `LoaiPhuCap` | Ma, Ten, ChiuThue, TinhBaoHiem, CachTinh, MucMienThue? | UQ Ma |
| `HopDong` | SoHopDong, NhanVienId, Loai, NgayKy, NgayHieuLuc, NgayHetHan?, ChucDanhId, BoPhanId, HinhThucTraLuong, LuongCoBan (tháng hoặc đơn giá giờ), LuongDongBaoHiem, TrangThai, HopDongTruocId? | UQ SoHopDong · **`UX_HopDong_MotHopDongHieuLuc`**: unique NhanVienId lọc `TrangThai = HieuLuc` · CK NgayHetHan ≥ NgayHieuLuc; HĐ khác loại *không xác định thời hạn* phải có NgayHetHan; lương ≥ 0 |
| `PhuLucHopDong` | SoPhuLuc, NgayHieuLuc, LuongCoBanMoi?, LuongDongBaoHiemMoi?, ChucDanhMoiId? (null = không đổi), **QuyetDinhId?** | UQ SoPhuLuc · IX (HopDongId, NgayHieuLuc) |
| `HopDongPhuCap` (C) | HopDongId, PhuLucHopDongId?, LoaiPhuCapId, SoTien, NgayHieuLuc | UQ (HopDong, LoaiPhuCap, NgayHieuLuc). Phụ lục đổi phụ cấp bằng cách thêm dòng mới |

### 3.4 Ca & lịch (PRD §5.1–5.4)
| Bảng | Cột chính | Khóa & ràng buộc |
|---|---|---|
| `Ca` | Ma, Ten, BoPhanId? (null = dùng chung), LaCaNghi (OFF), SoCongQuyDoi, PhutNghiGiuaCa, NghiGiuaCaTinhCong, dung sai muộn/sớm, MauHienThi | UQ Ma · CK số ≥ 0 |
| `CaDoanGio` (C) | ThuTu, GioBatDau, GioKetThuc (`time`) | UQ (CaId, ThuTu) · CK đoạn không rỗng. Ca gãy có 2 đoạn |
| `MauXoayVong` / `MauXoayVongChiTiet` (C) | SoNgayChuKy; NgayThu → CaId | UQ (Mau, NgayThu) · CK ≥ 1 |
| `Kip` | BoPhanId, MauXoayVongId, NgayBatDauChuKy (offset pha) | UQ (BoPhanId, Ma) |
| `NgayLe` | Ngay, Ten | UQ Ngay – nối với lịch/OT bằng ngày |
| `DinhBien` | BoPhanId, CaId, LoaiNgay, SoNguoiToiThieu | UQ (BoPhan, Ca, LoaiNgay) |
| `LichLamViec` | NhanVienId, Ngay, CaId, TrangThai, KipId?, BoPhanLamViecId? (điều động) | **UQ (NhanVienId, Ngay)** – chặn trùng ca |

### 3.5 Chấm công (PRD §5.5)
| Bảng | Cột chính | Khóa & ràng buộc |
|---|---|---|
| `LichSuImportChamCong` | TenFile, SoDongHopLe, SoDongLoi, ChiTietLoi (JSON); người/thời điểm import lấy từ `NguoiTao`/`NgayTao` | CK ≥ 0 |
| `LogChamCong` | NhanVienId, ThoiDiem (UTC), Nguon, LichSuImportId?, MaThietBi, LyDo | IX (NhanVienId, ThoiDiem) |
| `NgayCong` | LichLamViecId (1–1), NhanVienId + Ngay (bản sao), giờ vào/ra thực tế, phút muộn/sớm, giờ làm/đêm/OT phát sinh, SoCong, TrangThai, LaNhapTay | UQ LichLamViecId · UQ (NhanVienId, Ngay) · CK GioRa > GioVao, số ≥ 0 |

### 3.6 Đơn từ, nghỉ & OT (PRD §6)
| Bảng | Cột chính | Khóa & ràng buộc |
|---|---|---|
| `DonTu` (TPH) | **Chung:** Loai, NhanVienId, TrangThai, NgayGui, LyDo, CanDuyetCap2 · **DonNghiPhep:** LoaiNghi, TuNgay, DenNgay, SoNgay, SoGio? · **PhieuOT:** NgayOT, ThoiDiemBatDau/KetThuc (UTC), SoGio, SoGioDem, LoaiOT, HinhThucBu · **DonDoiCa:** LichLamViecId, NhanVienNhanId?, LichLamViecDoiId? (null = nhả ca) · **DonGiaiTrinhChamCong:** NgayCongId, giờ đề nghị | IX (TrangThai, Loai), (NhanVienId, NgayGui), (NhanVienId, NgayOT) · CK khoảng ngày, khoảng giờ OT, số ≥ 0 (cho phép NULL vì là cột TPH) |
| `LichSuDuyet` (C) | DonTuId, HanhDong, TrangThaiTruoc/Sau, NguoiThucHienId → NguoiDung, ThoiDiem | IX (DonTuId, ThoiDiem) |
| `SoDuNghi` | NhanVienId, LoaiQuy (phép năm: ngày · nghỉ bù: giờ), LoaiButToan, SoLuong (±), NamPhep?, NgayHieuLuc, NgayHetHan?, DonTuId?, ButToanGocId? | IX (NhanVienId, LoaiQuy, NgayHieuLuc) · CK HetHan ≥ HieuLuc |

### 3.7 Kỳ lương & lương (PRD §5.6, §7.1–§7.4)
| Bảng | Cột chính | Khóa & ràng buộc |
|---|---|---|
| `KyLuong` | Nam, Thang, TuNgay, DenNgay, TrangThai, HanXacNhanCong, ThoiDiemChotCong, QuyServiceCharge | UQ (Nam, Thang) · CK tháng 1–12 |
| `XacNhanBangCongBoPhan` | KyLuongId, BoPhanId, NguoiXacNhanId → NguoiDung | UQ (Ky, BoPhan) |
| `BangCong` | Snapshot NhomLaoDong, các loại công, phút muộn/sớm, giờ đêm, GioOT150/200/300/Dem | UQ (Ky, NhanVien) |
| `KhoanLuong` | Ma, Ten, Loai, ChiuThue, TinhBaoHiem, CachTinh, CongThuc, LaHeThong | UQ Ma |
| `BienDongLuong` | KyLuongId, NhanVienId, KhoanLuongId, SoTien, Nguon | IX (Ky, NhanVien) |
| `BangLuong` | KyLuongId, TrangThai, thời điểm tính/duyệt/khóa, NguoiDuyetId, TongThucLinh | **UQ KyLuongId** |
| `BangLuongChiTiet` (C) | Snapshot (HĐ, bộ phận, chức danh, lương, công chuẩn, đơn giá, số NPT, STK) và kết quả (thu nhập, BH, thuế, thực lĩnh), ThamSoSnapshot (JSON) | UQ (BangLuong, NhanVien) |
| `KhoanLuongDong` (C) | KhoanLuongId, SoLuong, DonGia, HeSo (%), SoTien | UQ (ChiTiet, KhoanLuong) |
| `BieuThueTNCN` | NgayHieuLuc, Bac, ThuNhapTu, ThuNhapDen?, ThueSuat (%) | UQ (NgayHieuLuc, Bac) · CK khoảng hợp lệ, 0–100 |

### 3.8 Tài khoản & phân quyền (PRD §2.4)
| Bảng | Cột chính | Khóa & ràng buộc |
|---|---|---|
| `NguoiDung` (Identity `AspNetUsers` đổi tên) | Cột Identity + HoTen, DangHoatDong, NhanVienId?, BatBuocDoiMatKhau, LanDangNhapCuoi?, GhiChu | UQ NhanVienId (lọc NOT NULL) – liên kết tài khoản ↔ hồ sơ (self-service, phạm vi bộ phận) |
| `VaiTro` (Identity `AspNetRoles` đổi tên) | Name (mã), TenHienThi, MoTa, LaHeThong, ThuTu, NhomGiaoDien | Seed Id 1–6 (vai trò hệ thống) |
| `NguoiDungVaiTro`, `NguoiDungClaim`, `VaiTroClaim`, `NguoiDungDangNhapNgoai`, `NguoiDungToken` | Bảng Identity đổi tên | (C) theo Identity |
| `Quyen` | Id (cố định), Ma (`PHAN_HE.HANH_DONG`), Ten, PhanHe, CoPhamVi | UQ Ma · seed 44 quyền |
| `VaiTroQuyen` | VaiTroId → `VaiTro`, QuyenId, PhamVi (1 = cá nhân, 2 = bộ phận, 3 = toàn KS) | UQ (VaiTro, Quyen) · CK PhamVi 1–3 · seed ma trận mặc định PRD §2 (122 dòng) |
| `NhatKyDangNhap` | Id `bigint`, NguoiDungId?, TenDangNhap, ThoiDiem, ThanhCong, LyDoThatBai, DiaChiIP, UserAgent | IX (NguoiDungId, ThoiDiem), IX ThoiDiem |

### 3.9 Danh mục dùng chung (PRD §3.5)
| Bảng | Cột chính | Khóa & ràng buộc |
|---|---|---|
| `LoaiDanhMuc` | Ma (`DAN_TOC`, `TON_GIAO`, `QUOC_TICH`, `TRINH_DO_HOC_VAN`, `QUAN_HE_GIA_DINH`, `NGAN_HANG`, `LY_DO_NGHI_VIEC`), Ten, ChoPhepThem | UQ Ma · seed 7 loại |
| `DanhMuc` | LoaiDanhMucId, Ma, Ten, TenVietTat, ThuTu, DangHoatDong, MoTa | UQ (Loai, Ma) · IX (Loai, ThuTu) · seed 138 mục |

### 3.10 Quyết định nhân sự & bổ nhiệm (PRD §3.6)
| Bảng | Cột chính | Khóa & ràng buộc |
|---|---|---|
| `ChucVu` | Ma, Ten, CapQuanLy, LoaiPhuCapId?, MucPhuCapMacDinh?, VaiTroGoiYId? → `VaiTro`, DangHoatDong | UQ Ma · CK CapQuanLy ≥ 1, mức phụ cấp ≥ 0 · seed 5 chức vụ |
| `QuyetDinhNhanSu` | SoQuyetDinh, Loai, NhanVienId, NgayKy, NgayHieuLuc, NgayHetHieuLuc?, NguoiKy, ChucVuNguoiKy, TrangThai, NoiDung; giá trị mới: BoPhanMoiId?, ChucDanhMoiId?, CapBacMoiId?, ChucVuId?, LaKiemNhiem, LuongCoBanMoi?, LuongDongBaoHiemMoi?; kết quả: PhuLucHopDongId?, ThoiDiemApDung?, DuongDanBanScan | UQ SoQuyetDinh · CK HetHieuLuc ≥ HieuLuc, lương ≥ 0 · IX (NhanVienId, NgayHieuLuc), (TrangThai, NgayHieuLuc) |
| `QuyetDinhPhuCap` (C) | QuyetDinhId, LoaiPhuCapId, SoTienMoi (0 = cắt) | UQ (QĐ, LoaiPhuCap) · CK ≥ 0 |
| `BoNhiemChucVu` | NhanVienId, ChucVuId, BoPhanId, TuNgay, DenNgay?, LaKiemNhiem, QuyetDinhBoNhiemId, QuyetDinhMienNhiemId? | CK Đến ≥ Từ · **`UX_BoNhiemChucVu_MotChucVuChinhDangMo`**: unique NhanVienId lọc `DenNgay IS NULL AND LaKiemNhiem = 0` · IX (BoPhan, ChucVu, TuNgay) |

`QuyetDinhNhanSu.PhuLucHopDongId` và `PhuLucHopDong.QuyetDinhId` tạo **FK vòng**, cả hai Restrict và nullable. Thứ tự ghi: lưu quyết định, rồi phụ lục (gắn `QuyetDinhId`), sau đó cập nhật `PhuLucHopDongId` của quyết định.

### 3.11 Bảo hiểm xã hội (PRD §7.5)
| Bảng | Cột chính | Khóa & ràng buộc |
|---|---|---|
| `BienDongBaoHiem` | NhanVienId, PhuongAn, TuThang, DenThang?, LuongDongCu?, LuongDongMoi?, ChucDanhMoi; nguồn: QuyetDinhId?, HopDongId?, PhuLucHopDongId?, DonTuId?; HoSoKeKhaiId?, TrangThai, GhiChu | CK DenThang ≥ TuThang, lương ≥ 0 · IX (NhanVienId, TuThang), (TrangThai, TuThang) |
| `BangDongBaoHiem` | KyLuongId, TrangThai, TongNLD, TongDN, TongPhaiNop, SoDaNop?, NgayNop?, SoTheoC12?, ChenhLech? | **UQ KyLuongId** · CK tổng ≥ 0 |
| `BangDongBaoHiemChiTiet` (C) | NhanVienId, LuongDongBH; NLĐ: BhxhNLD, BhytNLD, BhtnNLD, DoanPhiNLD; DN: HuuTriDN, OmDauThaiSanDN, TnldBnnDN, BhytDN, BhtnDN, KpcdDN; DieuChinh (±), TyLeSnapshot (JSON) | UQ (Bang, NhanVien) · CK các khoản ≥ 0 (trừ DieuChinh) |
| `HoSoHuongCheDo` | NhanVienId, LoaiCheDo, TuNgay, DenNgay, SoNgay, DonTuId?, SoSeriChungNhan, HoSoKeKhaiId?, SoTienDeNghi?, SoTienDuocDuyet?, NgayNhanTien?, DaChiTraNLD, GhiChu | CK Đến ≥ Từ, số ≥ 0 · IX (NhanVienId, TuNgay) |

### 3.12 Thuế TNCN & hồ sơ kê khai (PRD §7.6–§7.7)
| Bảng | Cột chính | Khóa & ràng buộc |
|---|---|---|
| `HoSoKeKhai` | Loai, Nam, Thang?, Quy?, TuNgay, DenNgay, LanBoSung (0 = chính thức), TrangThai, NgayNop?, MaTiepNhan, KetQua, DuongDanFileNop, DuongDanFileKetQua, SoLieuTongHop (JSON) | **`UX_HoSoKeKhai_Ky`** (Loai, Nam, Thang, Quy, LanBoSung) · CK Thang 1–12, Quy 1–4, không đồng thời tháng và quý, Đến ≥ Từ, Nam ≥ 2000, LanBoSung ≥ 0 |
| `HoSoThueNam` | NhanVienId, Nam, UyQuyenQuyetToan, NgayUyQuyen?, CamKet08, NgayCamKet?, DuongDanTaiLieu | UQ (NhanVien, Nam) |
| `QuyetToanThueChiTiet` (C) | HoSoKeKhaiId, NhanVienId, BangKe, TongTNCT, TongMienThue, SoThangGiamTruBanThan, SoNPT, TongGiamTruGiaCanh, TongBaoHiem, ThuNhapTinhThue, ThuePhaiNop, ThueDaKhauTru, ChenhLech (±), XuLyTaiKyLuongId? | UQ (HoSo, NhanVien) · CK số tháng 0–12, các khoản ≥ 0 (trừ ChenhLech) |
| `ChungTuKhauTruThue` | NhanVienId, Nam, TuThang, DenThang, MauSo, KyHieu, SoChungTu?, NgayLap, TongTNCT, SoThueDaKhauTru, TrangThai | UQ (KyHieu, SoChungTu) lọc NOT NULL · CK 1 ≤ Từ ≤ Đến ≤ 12, số ≥ 0 · IX (NhanVien, Nam) |

`UX_HoSoKeKhai_Ky` dựa vào việc SQL Server coi các giá trị NULL là **bằng nhau** trong unique index, nên mỗi kỳ năm (`Thang`, `Quy` cùng NULL) chỉ có một hồ sơ. SQLite (dùng cho unit test) coi NULL là khác nhau, nên test chỉ kiểm tra metadata của index. Hành vi trên SQL Server đã được kiểm chứng bằng script.

## 4. Ràng buộc kiểm tra ở tầng service (DB không biểu diễn được)
- Chồng giờ giữa các ca, nghỉ < 12h giữa hai ca, 24h nghỉ liên tục mỗi tuần (PRD §5.4).
- Các HĐ không chồng khoảng ngày hiệu lực; tối đa 2 HĐ xác định thời hạn liên tiếp; lương đóng BH ≥ lương tối thiểu vùng tại ngày hiệu lực (PRD §4.4).
- Trần OT 40h/tháng, 200h/năm; không ghi dữ liệu vào kỳ đã chốt hoặc đã khóa.
- Trưởng bộ phận thuộc chính bộ phận đó; cây bộ phận không có vòng lặp.
- FK tới `DanhMuc` trỏ **đúng loại** (vd. `DanTocId` thuộc `DAN_TOC`); không xóa mục đang được tham chiếu (chỉ ngừng hoạt động).
- Vai trò Admin luôn giữ `TAI_KHOAN.QUAN_LY`, `VAI_TRO.QUAN_LY`; quyền `CoPhamVi = false` chỉ nhận phạm vi toàn KS; không xóa vai trò `LaHeThong`.
- Nhiệm kỳ chức vụ chính không chồng thời gian theo (bộ phận, chức vụ) khi có `DenNgay` (DB chỉ chặn nhiệm kỳ **đang mở**); quyết định chỉ áp dụng khi `DaKy` và ngày hiệu lực không thuộc kỳ lương đã khóa.
- Hồ sơ kê khai / bảng đóng BH ở trạng thái `DaNop` trở đi là bất biến; `BienDongBaoHiem` đã `DaKeKhai` không sửa – điều chỉnh bằng truy thu/thoái thu.
- Mã hóa cột nhạy cảm (CCCD, STK, lương, mã số BHXH) thuộc hạng mục rà soát bảo mật M6. Hiện tại các cột này được ẩn theo quyền ở tầng GraphQL.

## 5. Ghi chú triển khai
- Entity: `backend/src/HotelHR.Domain/Entities/<PhanHe>/`. Cấu hình: `backend/src/HotelHR.Infrastructure/Data/Configurations/<PhanHe>Configuration.cs`. Seed: `backend/src/HotelHR.Infrastructure/Data/Seed/`.
- **Script SQL và batch**: EF không chèn `GO` giữa các lệnh của cùng một migration. Khi một filtered index hoặc `MERGE` tham chiếu cột vừa được `ADD`/đổi tên trên **bảng đã tồn tại**, SQL Server biên dịch cả batch trước khi cột tồn tại và báo "Invalid column name". Cách xử lý là bọc lệnh trong `migrationBuilder.Sql("EXEC(N'...')")`. Đã áp dụng cho `IX_AspNetUsers_NhanVienId` (`ThemMoHinhDuLieuCotLoi`), upsert `VaiTro` (`ThemTaiKhoanVaDanhMuc`) và `IX_NhanVien_MaSoBHXH` (`ThemQuyetDinhBaoHiemThue`).
- Chạy script bằng `sqlcmd` phải có `-I` (`QUOTED_IDENTIFIER ON`), vì filtered index yêu cầu tùy chọn này.
- `ThemTaiKhoanVaDanhMuc` được viết tay để **đổi tên** `AspNetRoles` → `VaiTro` (giữ dữ liệu và Id). Không dùng drop/create mà EF tự sinh khi đổi kiểu CLR `IdentityRole<int>` → `VaiTro`.
- `ThemQuyetDinhBaoHiemThue`:
  - `SoSoBHXH` → `MaSoBHXH` dùng `RenameColumn` (giữ dữ liệu).
  - `LichSuCongTac.SoQuyetDinh` (chuỗi) bị bỏ, thay bằng FK `QuyetDinhId`.
  - Cột enum mới trên bảng có dữ liệu (`TrangThaiBaoHiem`, `TinhTrangCuTru`, `TrangThaiDangKy`) có default `1`, là giá trị enum hợp lệ đầu tiên.
