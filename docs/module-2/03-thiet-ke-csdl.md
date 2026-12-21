# 03 – Thiết kế CSDL (delta Module 2)

> Nền: [THIET_KE_CSDL.md](../THIET_KE_CSDL.md) v2.0 (63 bảng) – mọi quy ước ở §1 của tài liệu đó **giữ nguyên** (BaseEntity, soft delete, unique lọc `DaXoa = 0`, CHECK cú pháp chung, seed `HasData` Id cố định chỉ nối cuối).
> Ký hiệu: **UQ** unique (lọc `DaXoa = 0`) · **CK** CHECK · **IX** index · (C) cascade · **mới** = chưa có trong code.
> Khi triển khai: theo skill `ef-sql-sync` (entity → `dotnet ef migrations add` → `/database/schema.sql`), sau đó nâng THIET_KE_CSDL.md lên v2.1.

## 1. Tổng quan thay đổi

| Loại | Đối tượng | Migration |
|---|---|---|
| Bảng **mới** | `TinhThanh` | `ThemTinhThanh` (đợt 2A) |
| Cột **mới** | `NhanVien`: `NoiSinhTinhThanhId`, `NoiSinhChiTiet`, `QueQuanTinhThanhId`, `TenKhongDau` | `ThemTinhThanh` |
| Seed **mới** | `BoPhan` (23), `ChucDanh` (27), `CapBac` (6) | `ThemToChucMacDinh` (đợt 2A) |
| Bảng **mới** | `PhieuNhuCauTuyenDung`, `HoSoTuyenDung`, `HoSoTuyenDungChungChi`, `HoSoTuyenDungTep`, `PhongVanUngVien`, `PhongVanDanhGia`, `DeNghiTuyenDung`, `LichSuXuLyTuyenDung` | `ThemTuyenDung` (đợt 2E) |
| Cột **mới** | `NhanVien.HoSoTuyenDungId` | `ThemTuyenDung` |
| Seed **mới** | Quyền Id 45–48 + 8 dòng `VaiTroQuyen`; `LoaiDanhMuc` 8–10 + 25 mục; tham số `ThamSoHeThong` | `ThemTuyenDung` (tham số tệp/chứng chỉ ở `ThemTinhThanh`) |
| View **mới** | `vw_KpiNhanSu` (2F), `vw_TienDoTuyenDung` (2E) | trong migration tương ứng |

Sau M2: **72 bảng** (+9) và 2 view.

## 2. Sơ đồ quan hệ phần mới

```mermaid
erDiagram
    TinhThanh |o--o{ TinhThanh : "SapNhapVaoId"
    TinhThanh |o--o{ NhanVien : "NoiSinh / QueQuan"
    TinhThanh |o--o{ HoSoTuyenDung : "NoiSinh / QueQuan"
    BoPhan ||--o{ PhieuNhuCauTuyenDung : BoPhanId
    ChucDanh ||--o{ PhieuNhuCauTuyenDung : ChucDanhId
    CapBac |o--o{ PhieuNhuCauTuyenDung : CapBacId
    NhanVien |o--o{ PhieuNhuCauTuyenDung : NhanVienThayTheId
    PhieuNhuCauTuyenDung ||--o{ HoSoTuyenDung : PhieuNhuCauTuyenDungId
    HoSoTuyenDung |o--o{ HoSoTuyenDung : HoSoGocId
    DanhMuc |o--o{ HoSoTuyenDung : "Nguon, LyDoKhongTuyen, danh muc nhan than"
    HoSoTuyenDung ||--o{ HoSoTuyenDungChungChi : "(C)"
    HoSoTuyenDung ||--o{ HoSoTuyenDungTep : "(C)"
    HoSoTuyenDung ||--o{ PhongVanUngVien : HoSoTuyenDungId
    NhanVien ||--o{ PhongVanUngVien : NguoiPhongVanId
    PhongVanUngVien ||--o{ PhongVanDanhGia : "(C)"
    DanhMuc ||--o{ PhongVanDanhGia : TieuChiId
    HoSoTuyenDung ||--o{ DeNghiTuyenDung : HoSoTuyenDungId
    PhieuNhuCauTuyenDung |o--o{ LichSuXuLyTuyenDung : PhieuNhuCauTuyenDungId
    HoSoTuyenDung |o--o{ LichSuXuLyTuyenDung : HoSoTuyenDungId
    HoSoTuyenDung |o--o| NhanVien : "NhanVienId (sau tiep nhan)"
    NhanVien |o--o| HoSoTuyenDung : "HoSoTuyenDungId (nguon)"
    HoSoTuyenDung |o--o| QuyetDinhNhanSu : QuyetDinhTiepNhanId
```

`HoSoTuyenDung.NhanVienId` ↔ `NhanVien.HoSoTuyenDungId` là **FK vòng** (cả hai nullable, Restrict) – cùng mẫu với `QuyetDinhNhanSu ↔ PhuLucHopDong` (THIET_KE_CSDL §3.10). Thứ tự ghi khi tiếp nhận: INSERT `NhanVien` (chưa gán `HoSoTuyenDungId`) → UPDATE `HoSoTuyenDung.NhanVienId` → UPDATE `NhanVien.HoSoTuyenDungId`, tất cả trong một transaction.

## 3. Danh mục bảng mới / thay đổi

### 3.1 Danh mục tỉnh thành (PRD §3.5)
| Bảng | Cột | Khóa & ràng buộc |
|---|---|---|
| `TinhThanh` **mới** | `Ma` varchar(5) (mã ĐVHC cấp tỉnh), `Ten` nvarchar(100), `LoaiDonVi` (enum `LoaiDonViHanhChinh`), `ConHieuLuc` bit, `NgayHetHieuLuc` date?, `SapNhapVaoId` int? → `TinhThanh`, `ThuTu` int | UQ Ma **có lọc** `[ConHieuLuc] = 1 AND [DaXoa] = 0` (7 mã cũ trùng mã đơn vị mới sau sáp nhập: 15, 24, 44, 52, 80, 82, 91 – sửa 2026-12-18 khi làm B2A.1) · IX (ConHieuLuc, ThuTu) · CK `(ConHieuLuc = 1 AND SapNhapVaoId IS NULL) OR (ConHieuLuc = 0 AND SapNhapVaoId IS NOT NULL)` · CK `SapNhapVaoId <> Id` · seed `HasData` Id 1–63 |

### 3.2 Nhân viên – cột mới
| Cột | Kiểu | Ràng buộc | Ghi chú |
|---|---|---|---|
| `NoiSinhTinhThanhId` | int? → `TinhThanh` | Restrict · IX | PRD §3.3 |
| `NoiSinhChiTiet` | nvarchar(200)? | – | Xã/phường, hoặc quốc gia/thành phố nếu sinh ở nước ngoài |
| `QueQuanTinhThanhId` | int? → `TinhThanh` | Restrict | Cột `QueQuan` nvarchar(500) **hiện có** giữ vai trò chi tiết quê quán (không đổi tên để giữ dữ liệu) |
| `TenKhongDau` | nvarchar(200) NOT NULL default '' | IX | Họ tên bỏ dấu, chữ thường – tìm kiếm không dấu (D8); service cập nhật khi lưu |
| `HoSoTuyenDungId` | int? → `HoSoTuyenDung` | Restrict · IX | Thêm ở `ThemTuyenDung`; hồ sơ tuyển dụng gần nhất (tái tuyển ghi đè) |

Dữ liệu hiện có (dev): migration cập nhật `TenKhongDau` bằng UPDATE trong C# (`migrationBuilder.Sql` không bỏ dấu được) – thực hiện ở `DbInitializer` lần chạy đầu: NV có `TenKhongDau = ''` → tính lại.

### 3.3 Tuyển dụng (PRD §3.7)

| Bảng | Cột chính | Khóa & ràng buộc |
|---|---|---|
| `PhieuNhuCauTuyenDung` **mới** | `SoPhieu` varchar(20), `NgayLap` date, `NguoiDeXuatId` int → `NguoiDung`, `BoPhanId`, `ChucDanhId`, `CapBacId`?, `SoLuong` int, `SoDaTiepNhan` int default 0, `LoaiHinhLamViec`, `NhomLaoDong`, `LyDo` (`LyDoTuyenDung`), `NhanVienThayTheId`?, `ThoiVuTuNgay`?, `ThoiVuDenNgay`?, `MoTaCongViec` nvarchar(4000), `TrinhDoToiThieuId`? → `DanhMuc`, `YeuCauKinhNghiem`, `YeuCauNgoaiNgu`, `YeuCauChungChi` nvarchar(500)?, `LuongDuKienTu`?, `LuongDuKienDen`? decimal(18,2), `NgayCanCo` date, `TrangThai` (`TrangThaiPhieuNhuCau`), `NguoiDuyetId`? → `NguoiDung`, `NgayDuyet` datetime2? | UQ SoPhieu · IX (TrangThai, BoPhanId) · IX (BoPhanId, NgayLap) · CK `SoLuong BETWEEN 1 AND 50` · CK `SoDaTiepNhan BETWEEN 0 AND SoLuong` · CK lương từ ≤ đến (cho phép NULL) · CK `ThoiVuDenNgay >= ThoiVuTuNgay` · CK `NgayCanCo >= NgayLap` |
| `HoSoTuyenDung` **mới** | *Ứng tuyển*: `MaHoSo` varchar(10), `PhieuNhuCauTuyenDungId`, `HoSoGocId`?, `NgayNop` date, `NguonUngTuyenId` → `DanhMuc`, `NguoiGioiThieuId`? → `NhanVien`, `LuongMongMuon`?, `NgayCoTheDiLam`?, `DongYXuLyDuLieu` bit, `NgayDongY` datetime2? · *Cá nhân*: `HoTen` nvarchar(150), `TenKhongDau`, `GioiTinh`?, `NgaySinh` date, `NoiSinhTinhThanhId`?, `NoiSinhChiTiet`, `QueQuanTinhThanhId`?, `QueQuanChiTiet`, `QuocTichId`?, `SoDienThoai` varchar(15), `Email`, `DiaChiLienHe`, `TrinhDoHocVanId`?, `ChuyenNganh`, `KinhNghiem` nvarchar(2000), `NgoaiNgu` · *Nhận việc*: `SoCCCD`, `NgayCapCCCD`?, `NoiCapCCCD`, `DanTocId`?, `TonGiaoId`?, `TinhTrangHonNhan`?, `DiaChiThuongTru`, `DiaChiTamTru`, `MaSoThue`, `MaSoBHXH`, `NganHangId`?, `ChiNhanhNganHang`, `SoTaiKhoan`, `ChuTaiKhoan`, `LienHeKhanCapTen`, `LienHeKhanCapSdt`, `AnhDaiDien` · *Kết quả*: `TrangThai` (`TrangThaiHoSoTuyenDung`), `LyDoKhongTuyenId`? → `DanhMuc`, `GhiChuKetQua`, `NgayKetThuc` date?, `NhanVienId`? → `NhanVien`, `NhanVienCuId`? → `NhanVien` (gợi ý tái tuyển), `QuyetDinhTiepNhanId`? → `QuyetDinhNhanSu`, `DaAnDanh` bit, `NgayAnDanh` datetime2? | UQ MaHoSo · IX (PhieuNhuCauTuyenDungId, TrangThai) · IX SoCCCD, IX SoDienThoai, IX Email (không unique – tìm trùng) · IX (TrangThai, DaAnDanh, NgayKetThuc) (job ẩn danh) · IX TenKhongDau · CK `DongYXuLyDuLieu = 1` · CK `(TrangThai = 7) OR (LyDoKhongTuyenId IS NULL)` (lý do chỉ khi KhongTuyen) · CK `(TrangThai <> 6) OR (NhanVienId IS NOT NULL)` (đã tiếp nhận phải có NV) |
| `HoSoTuyenDungChungChi` **mới** (C) | `HoSoTuyenDungId`, `Loai` (`LoaiChungChi`), `Ten`, `SoHieu`, `NoiCap`, `NgayCap` date, `NgayHetHan`? | CK HetHan ≥ Cap |
| `HoSoTuyenDungTep` **mới** (C) | `HoSoTuyenDungId`, `Loai` (`LoaiTaiLieu`), `TenFile`, `DuongDan`, `KieuNoiDung`, `KichThuoc` bigint | CK KichThuoc ≥ 0 |
| `PhongVanUngVien` **mới** | `HoSoTuyenDungId`, `Vong` int, `ThoiGian` datetime2 (UTC), `HinhThuc` (`HinhThucPhongVan`), `DiaDiem` nvarchar(300)?, `NguoiPhongVanId` → `NhanVien`, `TrangThai` (`TrangThaiPhongVan`), `KetQua` (`KetQuaPhongVan`)?, `DiemTrungBinh` decimal(5,2)?, `NhanXet` nvarchar(2000)? | UQ (HoSoTuyenDungId, Vong, NguoiPhongVanId) · IX (NguoiPhongVanId, ThoiGian) · CK Vong ≥ 1 · CK `DiemTrungBinh BETWEEN 1 AND 5` |
| `PhongVanDanhGia` **mới** (C) | `PhongVanUngVienId`, `TieuChiId` → `DanhMuc` (`TIEU_CHI_PHONG_VAN`), `Diem` int, `GhiChu` nvarchar(500)? | UQ (PhongVanUngVienId, TieuChiId) · CK `Diem BETWEEN 1 AND 5` |
| `DeNghiTuyenDung` **mới** | `HoSoTuyenDungId`, `LanDeNghi` int, `BoPhanId`, `ChucDanhId`, `CapBacId`?, `LoaiHinhLamViec`, `NhomLaoDong`, `LuongThuViec`, `LuongChinhThuc` decimal(18,2), `SoNgayThuViec` int, `NgayVaoLamDuKien` date, `HanPhanHoi` date, `CanDuyet` bit, `TrangThai` (`TrangThaiDeNghi`), `NguoiDuyetId`? → `NguoiDung`, `NgayDuyet`?, `NgayPhanHoi`?, `GhiChu` | UQ (HoSoTuyenDungId, LanDeNghi) · **`UX_DeNghiTuyenDung_MotDeNghiDangMo`**: unique HoSoTuyenDungId lọc `TrangThai IN (1, 2, 3)` · CK lương ≥ 0, `LuongThuViec <= LuongChinhThuc`, `SoNgayThuViec BETWEEN 0 AND 60` |
| `LichSuXuLyTuyenDung` **mới** | `PhieuNhuCauTuyenDungId`?, `HoSoTuyenDungId`?, `DeNghiTuyenDungId`?, `HanhDong` (`HanhDongTuyenDung`), `TrangThaiTruoc` int?, `TrangThaiSau` int, `NguoiThucHienId`? → `NguoiDung` (null = job), `ThoiDiem` datetime2, `YKien` nvarchar(1000)? | CK đúng **một** trong ba FK khác NULL · IX (PhieuNhuCauTuyenDungId, ThoiDiem) · IX (HoSoTuyenDungId, ThoiDiem) · Restrict cả ba (tránh multiple cascade paths) |

### 3.4 Enum mới / bổ sung (`HotelHR.Domain/Enums`)

| Enum | Giá trị |
|---|---|
| `LoaiDonViHanhChinh` **mới** | `Tinh = 1`, `ThanhPho = 2` (thành phố trực thuộc TW) |
| `TrangThaiPhieuNhuCau` **mới** | `Nhap = 1`, `ChoThamDinh = 2`, `ChoDuyet = 3`, `DangTuyen = 4`, `TamDung = 5`, `HoanThanh = 6`, `TuChoi = 7`, `DaHuy = 8` |
| `LyDoTuyenDung` **mới** | `ThayThe = 1`, `BoSungNhanLuc = 2`, `ViTriMoi = 3`, `ThoiVu = 4` |
| `TrangThaiHoSoTuyenDung` **mới** | `Moi = 1`, `SangLoc = 2`, `PhongVan = 3`, `DeNghi = 4`, `NhanViec = 5`, `DaTiepNhan = 6`, `KhongTuyen = 7` |
| `TrangThaiDeNghi` **mới** | `Nhap = 1`, `ChoDuyet = 2`, `DaGui = 3`, `DongY = 4`, `TuChoi = 5`, `DaHuy = 6` |
| `HinhThucPhongVan` **mới** | `TrucTiep = 1`, `TrucTuyen = 2`, `ThucHanh = 3` |
| `TrangThaiPhongVan` **mới** | `DaLenLich = 1`, `DaHoanThanh = 2`, `DaHuy = 3`, `VangMat = 4` |
| `KetQuaPhongVan` **mới** | `Dat = 1`, `KhongDat = 2`, `CanNhac = 3` |
| `HanhDongTuyenDung` **mới** | `Tao = 1`, `Gui = 2`, `ThamDinhDat = 3`, `TraLai = 4`, `Duyet = 5`, `TuChoi = 6`, `TamDung = 7`, `MoLai = 8`, `Dong = 9`, `Huy = 10`, `ChuyenTrangThai = 11`, `TiepNhan = 12`, `HuyTiepNhan = 13`, `AnDanh = 14`, `SaoChep = 15` |
| `LoaiThayDoiCongTac` *bổ sung* | `TaiTuyen = 7` (nối cuối) |

> CK theo giá trị enum (vd. `TrangThai = 7`) phải đồng bộ với enum – có unit test đối chiếu `(int)TrangThaiHoSoTuyenDung.KhongTuyen == 7`.

## 4. Seed

### 4.1 Tỉnh thành – 63 bản ghi (`ThemTinhThanh`)
Nguồn: Nghị quyết sắp xếp ĐVHC cấp tỉnh năm 2025 (hiệu lực 01/07/2025). **Mã ĐVHC lấy từ danh mục chính thức của cơ quan thống kê khi viết seed; HR/Admin rà lại trước khi chạy migration** (rủi ro ở [README §7](README.md#7-rủi-ro--cách-xử-lý)).

**34 đơn vị hiện hành** (`ConHieuLuc = 1`) – 6 thành phố trực thuộc TW (`ThanhPho`): Hà Nội, Huế, Hải Phòng, Đà Nẵng, TP. Hồ Chí Minh, Cần Thơ; 28 tỉnh.

| Đơn vị hiện hành | Tên cũ sáp nhập vào (`ConHieuLuc = 0`, `SapNhapVaoId` → đơn vị bên trái) |
|---|---|
| Hà Nội, Huế, Lai Châu, Điện Biên, Sơn La, Lạng Sơn, Quảng Ninh, Thanh Hóa, Nghệ An, Hà Tĩnh, Cao Bằng | *(giữ nguyên – 11 đơn vị)* |
| Tuyên Quang | Hà Giang |
| Lào Cai | Yên Bái |
| Thái Nguyên | Bắc Kạn |
| Phú Thọ | Vĩnh Phúc, Hòa Bình |
| Bắc Ninh | Bắc Giang |
| Hưng Yên | Thái Bình |
| Hải Phòng | Hải Dương |
| Ninh Bình | Hà Nam, Nam Định |
| Quảng Trị | Quảng Bình |
| Đà Nẵng | Quảng Nam |
| Quảng Ngãi | Kon Tum |
| Gia Lai | Bình Định |
| Khánh Hòa | Ninh Thuận |
| Lâm Đồng | Đắk Nông, Bình Thuận |
| Đắk Lắk | Phú Yên |
| TP. Hồ Chí Minh | Bình Dương, Bà Rịa – Vũng Tàu |
| Đồng Nai | Bình Phước |
| Tây Ninh | Long An |
| Cần Thơ | Sóc Trăng, Hậu Giang |
| Vĩnh Long | Bến Tre, Trà Vinh |
| Đồng Tháp | Tiền Giang |
| Cà Mau | Bạc Liêu |
| An Giang | Kiên Giang |

Tổng: 34 hiện hành + 29 tên cũ = **63**. `NgayHetHieuLuc` của tên cũ = 2025-06-30. `ThuTu` của đơn vị hiện hành theo thứ tự mã; tên cũ đặt sau (100+).

### 4.2 Tổ chức mặc định (`ThemToChucMacDinh`, PRD §3.1–3.2)
**Bộ phận (23)** – Id 1–23, cấp 1 ghi **đậm**:

| Mã | Tên | Cha | Nhóm LĐ | SVC | 24/7 |
|---|---|---|---|---|---|
| **FO** | Tiền sảnh | – | Xoay ca | ✅ | ✅ |
| FO-LT · FO-CON · FO-TD | Lễ tân · Concierge/Hành lý · Tổng đài | FO | Xoay ca | ✅ | ✅ |
| **HK** | Buồng phòng | – | Xoay ca | ✅ | ✅ |
| HK-BP · HK-GL · HK-KVC | Buồng · Giặt là · Khu vực công cộng | HK | Xoay ca | ✅ | ❌ (Buồng ✅) |
| **FB** | F&B Service | – | Xoay ca | ✅ | ✅ |
| FB-NH · FB-BAR · FB-RS · FB-TIEC | Nhà hàng · Bar · Room Service · Tiệc/Banquet | FB | Xoay ca | ✅ | RS ✅, còn lại ❌ |
| **BEP** | Bếp | – | Xoay ca | ❌ | ✅ |
| BEP-NONG · BEP-LANH · BEP-BANH · BEP-STW | Bếp nóng · Bếp lạnh · Bếp bánh · Steward | BEP | Xoay ca | ❌ | ❌ |
| **KT** | Kỹ thuật | – | Xoay ca | ❌ | ✅ |
| **AN** | An ninh | – | Xoay ca | ✅ | ✅ |
| **SM** | Kinh doanh – Tiếp thị | – | BO | ❌ | ❌ |
| **HCNS** | Hành chính – Nhân sự | – | BO | ❌ | ❌ |
| **KTOAN** | Kế toán | – | BO | ❌ | ❌ |

**Chức danh (27)** – chức danh gắn bộ phận **cấp 1** dùng được cho mọi bộ phận con (BR-06):

| Bộ phận | Chức danh (mã · trình độ yêu cầu) |
|---|---|
| FO-LT | Nhân viên lễ tân `LT-NV` · TC; Trưởng ca lễ tân `LT-TC` · CĐ |
| FO-CON | Nhân viên hành lý `CON-HL` · PT; Concierge `CON-CC` · TC |
| FO-TD | Nhân viên tổng đài `TD-NV` · TC |
| HK | Nhân viên buồng `HK-NVB` · PT; Giám sát buồng `HK-GS` · TC; Nhân viên giặt là `HK-GL` · PT; Nhân viên vệ sinh công cộng `HK-VS` · PT |
| FB | Nhân viên phục vụ `FB-PV` · PT; Trưởng ca F&B `FB-TC` · TC; Bartender `FB-BAR` · TC; Nhân viên room service `FB-RS` · PT; Nhân viên tiệc `FB-TIEC` · PT |
| BEP | Commis `BEP-COM` · TC; Demi Chef `BEP-DEMI` · TC; Chef de Partie `BEP-CDP` · TC; Sous Chef `BEP-SOUS` · CĐ; Bếp trưởng `BEP-EXE` · CĐ; Steward `BEP-STW` · PT |
| KT | Kỹ thuật viên `KT-KTV` · TC; Trưởng ca kỹ thuật `KT-TC` · TC |
| AN | Nhân viên an ninh `AN-NV` · PT; Trưởng ca an ninh `AN-TC` · TC *(bổ sung khi làm B2A.2 – bảng cũ chỉ có 26 mục dù ghi 27)* |
| SM | Nhân viên kinh doanh `SM-NV` · CĐ |
| HCNS | Chuyên viên nhân sự `HCNS-CV` · CĐ |
| KTOAN | Kế toán viên `KTOAN-KTV` · CĐ |

(PT = `PhoThong` 6 ngày · TC = `TrungCap` 30 ngày · CĐ = `CaoDangTroLen` 60 ngày thử việc.) Chức vụ quản lý (TBP, Phó BP, Trưởng ca, Giám sát, GM) đã seed ở `ChucVu` – không trùng chức danh.

**Cấp bậc (6)**: 1 Nhân viên · 2 Nhân viên chính / Trưởng nhóm · 3 Giám sát / Trưởng ca · 4 Trợ lý quản lý · 5 Quản lý bộ phận · 6 Ban điều hành. `LuongToiThieu = LuongToiDa = 0` (HR cấu hình – BR-07: 0–0 là chưa cấu hình), `HeSoDiemSVC = 0` (chờ PRD §11.2 #4).

### 4.3 Quyền & ma trận (`ThemTuyenDung`) – nối cuối `DanhSachQuyen.TatCa` và `VaiTroMacDinh.MaTran`

| Id | Mã | Tên | Phân hệ | `CoPhamVi` | Ma trận mặc định |
|---|---|---|---|---|---|
| 45 | `TUYEN_DUNG.XEM` | Xem phiếu nhu cầu, hồ sơ tuyển dụng | Tuyển dụng | ✅ | `2T 3B 5T` |
| 46 | `TUYEN_DUNG.DE_XUAT` | Lập, gửi phiếu nhu cầu tuyển dụng | Tuyển dụng | ✅ | `2T 3B` |
| 47 | `TUYEN_DUNG.QUAN_LY` | Thẩm định phiếu; quản lý hồ sơ, phỏng vấn, đề nghị, tiếp nhận | Tuyển dụng | ❌ | `2T` |
| 48 | `TUYEN_DUNG.DUYET` | Duyệt phiếu nhu cầu, đề nghị lương vượt khung | Tuyển dụng | ❌ | `5T` |

→ +7 dòng `VaiTroQuyen` (Id 123–129) *(sửa 2026-12-21 khi làm B2E.1 – bản trước ghi nhầm 8)*. Quyền 47/48 là `CoPhamVi = false` nên chỉ nhận toàn KS (BR-18).

### 4.4 Danh mục dùng chung (`ThemTuyenDung`) – Id = LoaiId × 1000 + thứ tự

| LoaiId | Mã loại | `ChoPhepThem` | Mục seed |
|---|---|---|---|
| 8 | `NGUON_TUYEN_DUNG` | ✅ | 9 mục (PRD §3.5) |
| 9 | `LY_DO_KHONG_TUYEN` | ✅ | 10 mục; mục `TU_CHOI_DE_NGHI` và `KHONG_DEN_NHAN_VIEC` là mã cố định hệ thống dùng (không ngừng được) |
| 10 | `TIEU_CHI_PHONG_VAN` | ✅ | 6 mục: Chuyên môn / tay nghề · Giao tiếp & thái độ phục vụ · Ngoại ngữ · Kinh nghiệm · Tác phong & ngoại hình · Phù hợp văn hóa khách sạn |

### 4.5 Tham số hệ thống (`ThamSoHeThong`, `NgayHieuLuc` = 2026-01-01)
| Mã | Giá trị | Migration |
|---|---|---|
| `TEP_DUOI_CHO_PHEP` | `pdf,jpg,jpeg,png,docx,xlsx` | `ThemTinhThanh` |
| `TEP_DUNG_LUONG_MB` | `10` | `ThemTinhThanh` |
| `ANH_DAI_DIEN_DUNG_LUONG_MB` | `2` | `ThemTinhThanh` |
| `CHUNG_CHI_CANH_BAO_NGAY` | `30` | `ThemTinhThanh` |
| `TUYEN_DUNG_THOI_HAN_LUU_THANG` | `12` | `ThemTuyenDung` |

Đọc qua service tham số có sẵn ngày hiệu lực (THIET_KE_CSDL #6); không hardcode (skill `coding-conventions`).

### 4.6 Seed dữ liệu mẫu (chỉ môi trường Development – `DbInitializer`, đợt 2F)
- ≥ 50 NV phân bổ đủ bộ phận, cả 2 nhóm LĐ, trạng thái thử việc / chính thức / 3 người đã nghỉ việc (để thử tái tuyển); chứng chỉ ATTP sắp hết hạn cho 3 NV Bếp.
- QĐ bổ nhiệm mẫu: TBP **Tiền sảnh** (khối cấp 1) = NV liên kết `tbp.demo` – để kiểm chứng phạm vi bộ phận gồm bộ phận con.
- Liên kết tài khoản demo ↔ NV (FR-TK-09).
- 2 phiếu nhu cầu (`DangTuyen`, `ChoDuyet`), 5 hồ sơ ở các trạng thái khác nhau.
- Idempotent: chỉ chạy khi bảng `NhanVien` rỗng.

## 5. View (D9, CLAUDE.md quy tắc 5)

SQL viết **cú pháp chung** (không `TOP`, không hàm riêng SQL Server) để chạy cả SQLite. Định nghĩa đặt trong một lớp `DinhNghiaView` (Infrastructure) dùng chung cho migration (`migrationBuilder.Sql`) **và** `SqliteTestHost` (gọi sau `EnsureCreated`, vì `EnsureCreated` không tạo view). Entity keyless: `HasNoKey().ToView("vw_…")`.

```sql
-- vw_KpiNhanSu: số NV theo bộ phận × trạng thái × nhóm lao động (Dashboard 2.8)
CREATE VIEW vw_KpiNhanSu AS
SELECT nv.BoPhanId, bp.BoPhanChaId, bp.Ten AS TenBoPhan,
       nv.TrangThai, nv.NhomLaoDong, COUNT(*) AS SoNhanVien
FROM NhanVien nv
JOIN BoPhan bp ON bp.Id = nv.BoPhanId
WHERE nv.DaXoa = 0
GROUP BY nv.BoPhanId, bp.BoPhanChaId, bp.Ten, nv.TrangThai, nv.NhomLaoDong;

-- vw_TienDoTuyenDung: tiến độ từng phiếu + phễu hồ sơ (báo cáo 2.11, FR-TD-16)
CREATE VIEW vw_TienDoTuyenDung AS
SELECT p.Id AS PhieuNhuCauTuyenDungId, p.SoPhieu, p.BoPhanId, bp.Ten AS TenBoPhan,
       p.ChucDanhId, cd.Ten AS TenChucDanh, p.TrangThai, p.SoLuong, p.SoDaTiepNhan,
       p.NgayLap, p.NgayDuyet, p.NgayCanCo,
       SUM(CASE WHEN h.TrangThai = 1 THEN 1 ELSE 0 END) AS SoMoi,
       SUM(CASE WHEN h.TrangThai = 2 THEN 1 ELSE 0 END) AS SoSangLoc,
       SUM(CASE WHEN h.TrangThai = 3 THEN 1 ELSE 0 END) AS SoPhongVan,
       SUM(CASE WHEN h.TrangThai = 4 THEN 1 ELSE 0 END) AS SoDeNghi,
       SUM(CASE WHEN h.TrangThai IN (5, 6) THEN 1 ELSE 0 END) AS SoNhanViec,
       SUM(CASE WHEN h.TrangThai = 7 THEN 1 ELSE 0 END) AS SoKhongTuyen
FROM PhieuNhuCauTuyenDung p
JOIN BoPhan bp ON bp.Id = p.BoPhanId
JOIN ChucDanh cd ON cd.Id = p.ChucDanhId
LEFT JOIN HoSoTuyenDung h ON h.PhieuNhuCauTuyenDungId = p.Id AND h.DaXoa = 0
WHERE p.DaXoa = 0
GROUP BY p.Id, p.SoPhieu, p.BoPhanId, bp.Ten, p.ChucDanhId, cd.Ten, p.TrangThai,
         p.SoLuong, p.SoDaTiepNhan, p.NgayLap, p.NgayDuyet, p.NgayCanCo;
```
- Lọc phạm vi thực hiện ở service trên view (`WHERE BoPhanId IN …`), không đưa người dùng vào view.
- Chưa cần stored procedure ở M2: tiếp nhận / áp dụng QĐ là nghiệp vụ nhiều bước có quy tắc phức tạp, viết bằng service + transaction để unit test được. SP dành cho đối soát công / tính lương (M4–M5).

## 6. Kế hoạch migration

| # | Migration | Đợt | Nội dung | Lưu ý |
|---|---|---|---|---|
| 1 | `ThemTinhThanh` | 2A | Bảng `TinhThanh` + seed 63; 4 cột NV; tham số tệp/chứng chỉ | Filtered/normal index trên cột mới của bảng `NhanVien` đã có dữ liệu → bọc `EXEC(N'…')` nếu tham chiếu cột vừa ADD (THIET_KE_CSDL §5) |
| 2 | `ThemToChucMacDinh` | 2A | Seed `BoPhan`, `ChucDanh`, `CapBac` | `BoPhan` tự tham chiếu: `HasData` cấp 1 trước, cấp 2 sau (EF tự sắp); dev DB đã có bộ phận tạo tay → kiểm tra trùng `Ma` trước khi chạy |
| 3 | `ThemTuyenDung` | 2E | 8 bảng tuyển dụng; `NhanVien.HoSoTuyenDungId`; quyền 45–48 + ma trận; danh mục 8–10; tham số; `vw_TienDoTuyenDung` | FK vòng NV ↔ hồ sơ: tạo bảng trước, thêm FK sau (EF tự xử lý); `UX_DeNghiTuyenDung_MotDeNghiDangMo` dùng `IN` – kiểm tra trên cả SQL Server và SQLite |
| 4 | `ThemViewKpiNhanSu` | 2F | `vw_KpiNhanSu` | Có thể gộp vào #3 nếu 2E và 2F làm liền |

Mỗi migration: `dotnet ef migrations add` → rà file sinh ra (đổi tên cột nhầm như tiền lệ `QueQuan`) → `dotnet ef migrations script --idempotent` → cập nhật `/database/schema.sql` + `/database/init_schema.sql` → chạy thử trên SQL Server dev bằng `sqlcmd -I`.

## 7. Ràng buộc kiểm tra ở tầng service (bổ sung THIET_KE_CSDL §4)
- Chức danh thuộc bộ phận hoặc bộ phận tổ tiên (BR-06); cây bộ phận không vòng (BR-04).
- FK `DanhMuc` trên bảng tuyển dụng trỏ đúng loại (`NGUON_TUYEN_DUNG`, `LY_DO_KHONG_TUYEN`, `TIEU_CHI_PHONG_VAN`, `TRINH_DO_HOC_VAN`…).
- `TinhThanh` chọn cho dữ liệu mới: nơi sinh/quê quán được chọn tên cũ; các mục khác chỉ đơn vị hiện hành.
- Chuyển trạng thái theo máy trạng thái Domain (D10); `SoDaTiepNhan` chỉ đổi trong transaction tiếp nhận / hủy tiếp nhận, bảo vệ bằng `RowVersion`.
- Duy nhất CCCD / MST / mã BHXH giữa `NhanVien` (DB) – hồ sơ tuyển dụng chỉ kiểm tra trùng mức cảnh báo (BR-22).
