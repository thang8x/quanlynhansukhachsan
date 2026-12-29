# Phân tích API – Biến động lương, quỹ Service Charge, hệ số hiệu quả tháng

| Thuộc tính | Giá trị |
|---|---|
| Module | M6 – Tính lương |
| Chức năng | Kế toán nhập các khoản phát sinh trong kỳ (thưởng, tạm ứng, truy lĩnh / truy thu, khấu trừ khác), quỹ SVC kỳ, hệ số hiệu quả tháng – đầu vào cho engine |
| Mã tài liệu | M6-AN-02 |
| Phiên bản / ngày | v0.1 · 2026-12-27 |
| Trạng thái | **Đã duyệt** (2026-12-27) – mọi câu hỏi Q-AN / quyết định KT theo đề xuất BA |
| Thực hiện | Claude Code (skill `business-analyze`) |
| Liên quan | PRD §7.1, §7.3, §4.8 · [khai quát](khai-quat-chuc-nang-m6.md) §8 · [M6-AN-01](cau-hinh-luong-api-analysis.md) · [M6-AN-03](tinh-luong-thang-api-analysis.md) |
| Đợt dự kiến | **6A** |

> Tất cả API ở đây là **Planned**. Không có Query / Mutation nào về `BienDongLuong`, `QuyServiceCharge` trong `schema.graphql` (2026-12-27). Query `danhSachKyLuongMo` (`PHEP.QUAN_LY`) **đã có** nhưng thuộc M4 (chọn kỳ nhận quy đổi phép) – không dùng lại cho M6 vì khác quyền.

## 1. Tổng quan

| Nội dung | Mô tả |
|---|---|
| Mục đích | Ghi nhận số tiền không suy ra được từ HĐ / công: thưởng, truy lĩnh, tạm ứng, truy thu, khấu trừ bồi thường; quỹ SVC của kỳ; hệ số hiệu quả tháng của từng NV |
| Người dùng | Kế toán (`BANG_LUONG.TINH`); HR / GM xem (`BANG_LUONG.XEM`) |
| Điều kiện | Kỳ lương tồn tại (M5 tạo `KyLuong` khi mở kỳ) và **chưa khóa**; khoản lương `CachTinh = NhapTay`, đang hoạt động |
| Trạng thái liên quan | `KyLuong.TrangThai` Mo / DaChotCong / DaKhoa; `BangLuong.TrangThai` |
| Ngoài phạm vi | Phạt tiền (Đ.127 – Q-M6-01); đề xuất tăng lương theo hiệu quả (§4.8 – backlog) |

### 1.1 Hiện trạng đã xác minh

| # | Kết luận | Nguồn | Trạng thái |
|---|---|---|---|
| H1 | `BienDongLuong`: `KyLuongId`, `NhanVienId`, `KhoanLuongId`, `SoTien` (decimal), `Nguon` (NhapTay / ImportExcel), `GhiChu` ≤ 500; index **không unique** `(KyLuongId, NhanVienId)`; FK Restrict tới KyLuong / NhanVien / KhoanLuong | `BienDongLuong.cs`; `LuongConfiguration.cs:64-75` | Đã xác minh |
| H2 | Comment entity còn ghi "phạt" – mâu thuẫn Đ.127 | `BienDongLuong.cs:6` | Đã xác minh (ghi nhận) |
| H3 | `KyLuong.QuyServiceCharge` có check `>= 0`; unique `(Nam, Thang)` | `LuongConfiguration.cs:13-19` | Đã xác minh |
| H4 | `KyLuong` được M5 tạo qua `KyLuongBangCong.LayHoacTaoAsync` | `BangCongThang/KyLuongBangCong.cs:22` | Đã xác minh |
| H5 | Khuôn import Excel: `IFile` → kiểm đuôi `.xlsx`, ≤ 5 MB, tiêu đề, số dòng tối đa theo tham số, nạp NV theo mã một truy vấn, ghi trong transaction, trả lỗi tối đa 200 dòng; có `TepMau()` qua `KhoTepXuat` | `ImportChamCongService.cs:31-70`; `ChamCongMutations.cs:15` | Đã xác minh |
| H6 | Chưa có entity hệ số hiệu quả tháng | grep `HeSoHieuQua` – chỉ có `CapBac.HeSoDiemSVC` | Đã xác minh |

## 2. Quy trình

```mermaid
flowchart TD
    A[Kế toán chọn kỳ lương] --> B[Lưới biến động<br/>bienDongLuong]
    B --> C{Cách nhập}
    C -- Từng dòng --> D[nhapBienDongLuong / xoaBienDongLuong]
    C -- Excel --> E[importBienDongLuong<br/>kiemTraTruoc = true]
    E --> F{Có lỗi?}
    F -- Có --> E2[Sửa tệp] --> E
    F -- Không --> G[importBienDongLuong<br/>kiemTraTruoc = false]
    A --> H[capNhatQuyServiceCharge]
    A --> I[capNhatHeSoHieuQua]
    D & G & H & I --> J[(BienDongLuong · KyLuong ·<br/>HeSoHieuQuaThang)]
    J --> K[BangLuong Nháp: CanTinhLai = true]
```

**Quy tắc khóa đầu vào (đề xuất BR-BD-01):** chỉ nhập / sửa khi `KyLuong.TrangThai ≠ DaKhoa` **và** `BangLuong` (nếu có) đang `Nhap`. Bảng đã trình GM (`ChoGMDuyet`) hoặc đã duyệt ⇒ chặn (`BANG_LUONG_DA_TRINH`) – muốn sửa phải GM trả lại.

## 3. Danh sách API

| Mã | Tên (đề xuất) | Loại | Mục đích | Quyền | Trạng thái |
|---|---|---|---|---|---|
| API-LUONG-BD-01 | `bienDongLuong` | Query (paging) | Lưới biến động của kỳ | `BANG_LUONG.XEM` | Planned |
| API-LUONG-BD-02 | `nhapBienDongLuong` | Mutation | Thêm / sửa một dòng | `BANG_LUONG.TINH` | Planned |
| API-LUONG-BD-03 | `xoaBienDongLuong` | Mutation | Xóa (mềm) một dòng | `BANG_LUONG.TINH` | Planned – **mới**, khai quát §14 chưa liệt kê |
| API-LUONG-BD-04 | `importBienDongLuong` | Mutation (`IFile`) | Import Excel, có chế độ kiểm tra trước | `BANG_LUONG.TINH` | Planned |
| API-LUONG-BD-05 | `tepMauBienDongLuong` | Query | Link tải tệp mẫu (`TepXuat`) | `BANG_LUONG.TINH` | Planned – **mới** (theo khuôn `TepMau()` M5) |
| API-LUONG-BD-06 | `capNhatQuyServiceCharge` | Mutation | Nhập quỹ SVC kỳ | `BANG_LUONG.TINH` | Planned |
| API-LUONG-BD-07 | `heSoHieuQuaThang` | Query | Hệ số hiệu quả NV trong kỳ | `BANG_LUONG.XEM` | Planned – **phụ thuộc Q-M6-08** |
| API-LUONG-BD-08 | `capNhatHeSoHieuQua` | Mutation | Ghi hàng loạt hệ số | `BANG_LUONG.TINH` | Planned – **phụ thuộc Q-M6-08** |
| API-LUONG-BD-09 | `danhSachKyLuong` | Query | Chọn kỳ (mọi trạng thái) cho màn lương | `BANG_LUONG.XEM` | Planned – **mới**; `danhSachKyLuongMo` có sẵn chỉ trả kỳ Mo và yêu cầu `PHEP.QUAN_LY` |

Không có REST (tải mẫu dùng `GET /tep/xuat/{id}` có sẵn).

Quy ước chung (endpoint, JWT, payload `{ketQua, loi}`, `DongThoi`, kiểu ngày): như [M6-AN-01 §4](cau-hinh-luong-api-analysis.md#4-quy-ước-chung-cho-mọi-api-trong-tài-liệu-áp-dụng-mục-73--78--710-của-mẫu).

## 4. Phân tích chi tiết

### API-LUONG-BD-09 — `danhSachKyLuong`

| 7.1 | Giá trị |
|---|---|
| Loại | Query · `DanhSachKyLuong` |
| Mục đích | Bộ chọn kỳ cho mọi màn M6 (biến động, bảng lương, báo cáo) |
| Authorization | `BANG_LUONG.XEM` **hoặc** `BANG_LUONG.TINH` **hoặc** `PHIEU_LUONG.XEM` phạm vi toàn bộ |

- **7.4 Input:** `nam: Int` (null = năm hiện tại và năm trước).
- **7.5 Output `[KyLuongLuong!]!`:** `id Int!`, `nam Int!`, `thang Int!`, `tuNgay LocalDate!`, `denNgay LocalDate!`, `trangThai TrangThaiKyLuong!`, `quyServiceCharge Decimal!`, `trangThaiBangLuong TrangThaiBangLuong` (**null** = chưa tính), `canTinhLai Boolean!`, `rowVersion String!` (để BD-06).
- **7.6 Flow:** `KyLuong.AsNoTracking()` left join `BangLuong` (unique theo kỳ) → projection; sắp `Nam desc, Thang desc`.
- **7.7 Biên:** kỳ chưa có (M5 chưa tạo) ⇒ không xuất hiện; FE hướng dẫn "chưa mở kỳ công".
- **7.9 DB:** SELECT `KyLuong`, `BangLuong`.
- **7.10 Lỗi:** chỉ thiếu quyền.
- **7.11 FE:** combobox kỳ dùng chung (`KyLuongPicker`), badge trạng thái kỳ + bảng lương.
- **7.12:** không phân trang (≤ 24 dòng / 2 năm).
- **7.13 Test:** kỳ chưa có bảng ⇒ `trangThaiBangLuong = null`; NV (chỉ `PHIEU_LUONG.XEM` cá nhân) ⇒ thiếu quyền.
- **7.14:** `TrangThaiKyLuong` enum trong schema (`schema.graphql:7418`) – Đã xác minh. `TrangThaiBangLuong` **chưa** có trong schema – sẽ xuất hiện khi thêm type.

### API-LUONG-BD-01 — `bienDongLuong`

| 7.1 | Giá trị |
|---|---|
| Loại | Query · `BienDongLuong` · `[UsePaging]` connection `BienDongLuong` (khuôn `danhSachHopDong`) |
| Backend | `BienDongLuongQueries` → `IBienDongLuongService.DanhSachAsync` (trả `IQueryable` projection) |
| Authorization | `BANG_LUONG.XEM` (phạm vi toàn bộ) – Kế toán có cả XEM? *Kiểm tra seed:* Kế toán có `BANG_LUONG.TINH`; khai quát §4 ghi XEM gồm HR / KT / GM ⇒ đủ |

**7.2** Danh sách dòng biến động của một kỳ, lọc theo bộ phận hiện tại của NV, khoản, nguồn, tìm theo mã / tên NV (không dấu – `ChuoiTiengViet`).

**7.4 Input**
| Field | Backend | GraphQL | Nullable | Required | Validation |
|---|---|---|---:|---:|---|
| `kyLuongId` | `int` | `Int!` | Không | Có | tồn tại |
| `boPhanId` | `int?` | `Int` | Có | Không | |
| `khoanLuongId` | `int?` | `Int` | Có | Không | |
| `nguon` | `NguonBienDong?` | `NguonBienDong` | Có | Không | enum (mới vào schema) |
| `timKiem` | `string?` | `String` | Có | Không | ≤ 100 |
| `first/after` | paging chuẩn | | | | `DefaultPageSize = 50`, `MaxPageSize = 200` |

**7.5 Output node `BienDongLuongDong`**
| Field | Kiểu | Nullable | Nguồn |
|---|---|---:|---|
| `id` | `Int!` | Không | `BienDongLuong.Id` |
| `nhanVienId`, `maNhanVien`, `hoTen` | `Int!`, `String!`, `String!` | Không | join `NhanVien` |
| `tenBoPhan` | `String` | Có | bộ phận hiện tại (NV có thể chưa gán) |
| `khoanLuongId`, `maKhoan`, `tenKhoan`, `loaiKhoan` | | Không | join `KhoanLuong` |
| `soTien` | `Decimal!` | Không | luôn **dương**; dấu do `loaiKhoan` quyết định |
| `nguon` | `NguonBienDong!` | Không | |
| `ghiChu` | `String` | Có | |
| `kyGocId` | `Int` | Có | *cột đề xuất mới* – kỳ gốc của truy thu / truy lĩnh (khai quát §12) |
| `rowVersion` | `String!` | Không | |
| `totalCount` | `Int!` | Không | `IncludeTotalCount = true` |

Kèm field gốc `tongTheoKhoan: [TongBienDong!]!` (mã khoản, tổng tiền, số dòng) để hiển thị tổng phía trên lưới – tính trên cùng bộ lọc.

**7.6 Flow:** policy → service kiểm kỳ tồn tại → `IQueryable` `AsNoTracking` + `Select` → HotChocolate phân trang, sắp ổn định `MaNhanVien, MaKhoan, Id`.

**7.8** Không có phạm vi bộ phận (TBP không có quyền lương). Số tiền là dữ liệu nhạy cảm ⇒ chỉ trả cho người có quyền – policy đã chặn.

**7.9 DB:** SELECT `BienDongLuong`, `NhanVien`, `KhoanLuong`, `BoPhan` (qua quá trình công tác hiện tại – dùng cách lấy bộ phận hiện tại M2 đang dùng).

**7.10 Lỗi:** `KY_LUONG_KHONG_TON_TAI` (đề xuất) · thiếu quyền.

**7.11 FE:** lưới Fluent, cột tiền căn phải định dạng theo locale (`Intl.NumberFormat`, VND không số lẻ), tổng theo khoản ở thanh trên; empty state "chưa có biến động – nhập hoặc import".

**7.13 Test:** lọc theo bộ phận · tìm không dấu · phân trang ổn định · GM xem được, TBP bị chặn.

### API-LUONG-BD-02 — `nhapBienDongLuong`

| 7.1 | Giá trị |
|---|---|
| Loại | Mutation · `NhapBienDongLuong` |
| Mục đích | Thêm (khi `id` null) hoặc sửa một dòng |
| Authorization | `BANG_LUONG.TINH` |

**7.2 Quy tắc (đề xuất)**
- BR-BD-01 (khóa đầu vào) như §2.
- BR-BD-02: `khoanLuongId` phải `DangHoatDong` và `CachTinh = NhapTay`; khoản hệ thống engine tính (VD `LUONG_TG`, `BH_NLD`, `THUE_TNCN`) **không** nhập tay. Khoản hệ thống `NhapTay` hợp lệ: `THUONG`, `TRUY_LINH`, `TAM_UNG`, `TRUY_THU`, `KHAU_TRU_KHAC` (+ khoản người dùng tạo).
- BR-BD-03: `soTien > 0`, ≤ 1.000.000.000, tối đa 0 chữ số thập phân (VND) – ⚖️ Q-AN02-01.
- BR-BD-04: NV phải có HĐ hiệu lực ít nhất một ngày trong kỳ **hoặc** đã nghỉ việc trong vòng ≤ 2 kỳ trước (truy lĩnh / truy thu cho người đã nghỉ) – Q-AN02-02.
- BR-BD-05: Cho phép **nhiều dòng** cùng NV × khoản × kỳ (VD 2 lần tạm ứng) – khớp index không unique (H1). Engine cộng dồn.
- BR-BD-06: `TRUY_LINH` / `TRUY_THU` bắt buộc `kyGocId` (kỳ đã khóa, trước kỳ hiện tại) và `ghiChu`.
- BR-BD-07: Thành công ⇒ `BangLuong` Nháp của kỳ `CanTinhLai = true`.

**7.4 Input `NhapBienDongLuongInput`**
| Field | Backend | GraphQL | Nullable | Required | Validation |
|---|---|---|---:|---:|---|
| `id` | `int?` | `Int` | Có | Khi sửa | tồn tại, cùng kỳ |
| `rowVersion` | `string?` | `String` | Có | Khi sửa | `DongThoi` |
| `kyLuongId` | `int` | `Int!` | Không | Có | BR-BD-01 |
| `nhanVienId` | `int` | `Int!` | Không | Có | BR-BD-04 |
| `khoanLuongId` | `int` | `Int!` | Không | Có | BR-BD-02 |
| `soTien` | `decimal` | `Decimal!` | Không | Có | BR-BD-03 |
| `ghiChu` | `string?` | `String` | Có | Theo BR-BD-06 | ≤ 500 |
| `kyGocId` | `int?` | `Int` | Có | Theo BR-BD-06 | kỳ `DaKhoa`, `< kyLuongId` theo (Nam, Thang) |

`null` ở `ghiChu` = xóa ghi chú khi sửa; không có trường nào "không gửi = giữ nguyên" (input đầy đủ – tránh mơ hồ).

**7.5 Output:** `NhapBienDongLuongPayload { ketQua: BienDongLuongDong, loi }`.

**7.6 Flow:** `TrongTransactionAsync` → `KhoaUngDungAsync($"BangLuong:{kyLuongId}")` (cùng khóa engine dùng – tránh ghi xen lúc đang tính) → kiểm BR → add / update (`Nguon = NhapTay`) → cờ `CanTinhLai` → `LuuCoKiemTraAsync`.

**7.9 DB:** INSERT / UPDATE `BienDongLuong`; SELECT `KyLuong`, `BangLuong`, `KhoanLuong`, `HopDong`; UPDATE `BangLuong.CanTinhLai`.

**7.10 Lỗi (đề xuất)**
| Trường hợp | `loi.ma` |
|---|---|
| Kỳ đã khóa | `KY_LUONG_DA_KHOA` |
| Bảng lương đã trình / duyệt | `BANG_LUONG_DA_TRINH` |
| Khoản không nhập tay / ngừng dùng | `KHOAN_LUONG_KHONG_NHAP_TAY` |
| NV không có HĐ trong kỳ | `NHAN_VIEN_KHONG_THUOC_KY` |
| Số tiền sai | `DU_LIEU_KHONG_HOP_LE` |
| Thiếu kỳ gốc / kỳ gốc sai | `TRUY_THU_THIEU_KY_GOC` |
| Đua cập nhật | `DU_LIEU_DA_THAY_DOI` |

**7.11 FE:** drawer "Thêm biến động": chọn NV (autocomplete có sẵn), khoản (chỉ `NHAP_TAY`), số tiền (input số + hậu tố ₫), kỳ gốc hiện khi khoản là truy thu / truy lĩnh. Sau lưu: refetch BD-01 và `danhSachKyLuong` (cờ `canTinhLai`).

**7.13 Test:** happy path · khoản `LUONG_TG` bị chặn · kỳ khóa · bảng ChoGMDuyet bị chặn · 2 dòng tạm ứng cùng NV OK · truy thu thiếu kỳ gốc · soTien âm / 0 / lẻ · rowVersion cũ · cờ `canTinhLai` bật.

### API-LUONG-BD-03 — `xoaBienDongLuong`

- **7.1:** Mutation · `XoaBienDongLuong(input: { id, rowVersion })` · `BANG_LUONG.TINH`.
- **7.2:** BR-BD-01 áp dụng; xóa **mềm** (`BaseEntity.DaXoa`) – không xóa cứng bản ghi nghiệp vụ.
- **7.5:** payload `ketQua: Boolean` hoặc `Int` (id) – theo cách các mutation xóa hiện có (chốt ở tài liệu 04).
- **7.10:** `BIEN_DONG_KHONG_TON_TAI`, `KY_LUONG_DA_KHOA`, `BANG_LUONG_DA_TRINH`, `DU_LIEU_DA_THAY_DOI`.
- **7.11 FE:** xác nhận (Q-code) trước khi xóa.
- **7.13:** xóa dòng import ⇒ được phép; xóa ở kỳ khóa ⇒ chặn.

### API-LUONG-BD-04 — `importBienDongLuong`

| 7.1 | Giá trị |
|---|---|
| Loại | Mutation · `ImportBienDongLuong(kyLuongId: Int!, tep: Upload!, kiemTraTruoc: Boolean!)` |
| Authorization | `BANG_LUONG.TINH` |
| Khuôn | `ImportChamCongService` (H5) |

**7.2 Quy tắc (đề xuất)**
- Tệp `.xlsx` ≤ 5 MB; tiêu đề đúng mẫu: `MaNhanVien | MaKhoan | SoTien | GhiChu | KyGoc(MM/yyyy)`; tối đa N dòng (tham số mới `LUONG_IMPORT_TOI_DA_DONG`, mặc định 2000).
- BR-BD-08 (**khác M5**): import lương là **tất cả hoặc không** – có ≥ 1 dòng lỗi ⇒ không ghi gì (tiền lương không nên ghi một phần). Q-AN02-03.
- BR-BD-09: `kiemTraTruoc = true` ⇒ chỉ kiểm tra, trả kết quả, **không ghi**; `false` ⇒ kiểm lại và ghi.
- BR-BD-10: Chế độ ghi: **thêm mới** (không ghi đè dòng đang có). Phát hiện dòng trùng y hệt (NV + khoản + số tiền + ghi chú) đã có trong kỳ ⇒ cảnh báo W (không chặn) để tránh import 2 lần – Q-AN02-04.
- BR-BD-01..06 áp dụng cho từng dòng.

**7.5 Output `KetQuaImportBienDong`**
| Field | Kiểu | Nullable | Ý nghĩa |
|---|---|---:|---|
| `daGhi` | `Boolean!` | Không | false khi `kiemTraTruoc` hoặc có lỗi |
| `soDongHopLe` / `soDongLoi` | `Int!` | Không | |
| `tongTheoKhoan` | `[TongBienDong!]!` | Không | Để Kế toán đối chiếu tổng trước khi ghi |
| `loi` | `[LoiDongImport!]!` | Không | Tối đa 200 dòng đầu: `dong Int!`, `cot String`, `ma String!` (FE dịch), `giaTri String` |
| `canhBao` | `[LoiDongImport!]!` | Không | Dòng trùng (BR-BD-10) |

`LoiDongImport` – dùng lại type `LoiDongImportDto` đã có ở M5 nếu cùng cấu trúc (xác minh khi thiết kế 04).

**7.6 Flow:** kiểm tệp → đọc bằng bộ đọc xlsx hiện có (`ImportChamCongService.DocAsync` dùng thư viện đang có – xác minh ở 03) → nạp **một lần**: NV theo danh sách mã, khoản theo mã, HĐ trong kỳ, kỳ gốc → kiểm từng dòng trong bộ nhớ → nếu ghi: `TrongTransactionAsync` + `KhoaUngDungAsync($"BangLuong:{ky}")` → `AddRange` → cờ `CanTinhLai` → một `SaveChanges`.

**7.9 DB:** INSERT `BienDongLuong` (`Nguon = ImportExcel`); SELECT như BD-02. Không bảng lịch sử import riêng (*đề xuất*: không cần, `AuditLog` đủ) – Q-AN02-05.

**7.10 Lỗi cấp tệp:** `TEP_KHONG_HOP_LE` (dùng lại nếu M5 đã có mã chung) · `TEP_SAI_MAU` · `TEP_QUA_NHIEU_DONG` · `KY_LUONG_DA_KHOA` · `BANG_LUONG_DA_TRINH`. Lỗi cấp dòng (trong `loi[].ma`): `NV_KHONG_TON_TAI`, `KHOAN_KHONG_HOP_LE`, `SO_TIEN_KHONG_HOP_LE`, `NV_KHONG_THUOC_KY`, `KY_GOC_KHONG_HOP_LE`.

**7.11 FE:** trang import 2 bước (khuôn trang import chấm công F5C): chọn tệp → "Kiểm tra" → bảng lỗi / tổng theo khoản → "Ghi dữ liệu" (gửi lại cùng tệp với `kiemTraTruoc=false`). Nút tải mẫu gọi BD-05.

**7.13 Test:** tệp đúng ⇒ ghi đủ · 1 dòng lỗi ⇒ không ghi gì · `kiemTraTruoc` không ghi · tệp sai tiêu đề · vượt số dòng · import lại cùng tệp ⇒ cảnh báo trùng · 2000 dòng < 5 s.

### API-LUONG-BD-05 — `tepMauBienDongLuong`

Query trả `TepXuat!` (type đã có: `duongDanTai`, `tenFile`, `hetHanLuc`); tải qua `GET /tep/xuat/{id}` (một lần, chỉ người tạo, 10 phút – `KhoTepXuat`, đã xác minh). Mẫu có sheet hướng dẫn liệt kê mã khoản `NhapTay` đang hoạt động. Quyền `BANG_LUONG.TINH`.

### API-LUONG-BD-06 — `capNhatQuyServiceCharge`

| 7.1 | Giá trị |
|---|---|
| Loại | Mutation · `CapNhatQuyServiceCharge(input: { kyLuongId, rowVersion, quyServiceCharge })` |
| Authorization | `BANG_LUONG.TINH` |

- **7.2:** BR-BD-01; `quyServiceCharge ≥ 0` (check DB có sẵn – H3), ≤ 100 tỷ, số nguyên đồng. Quỹ = **số tiền phân bổ cho NV** (đã trừ phần giữ lại cho hư hỏng / quỹ chung nếu có) – ⚖️ Q-AN02-06. Cờ `CanTinhLai`.
- **7.4:** `kyLuongId Int!`, `rowVersion String!` (của `KyLuong`), `quyServiceCharge Decimal!`.
- **7.5:** payload `ketQua: KyLuongLuong` (type BD-09).
- **7.9:** UPDATE `KyLuong.QuyServiceCharge` (ghi `AuditLog` tự động – số tiền quỹ là dữ liệu kiểm toán quan trọng).
- **7.10:** `KY_LUONG_DA_KHOA`, `BANG_LUONG_DA_TRINH`, `DU_LIEU_KHONG_HOP_LE`, `DU_LIEU_DA_THAY_DOI`.
- **7.13:** nhập 0 hợp lệ (tháng không có SVC) · âm bị chặn · `rowVersion` của kỳ thay đổi khi M5 chốt công giữa chừng ⇒ `DU_LIEU_DA_THAY_DOI` (FE refetch).

> Lưu ý tương tranh: `KyLuong` cũng được M5 sửa (chốt / mở khóa công). Dùng `rowVersion` của `KyLuong` là đúng nhưng có thể gây xung đột giả khi HR chốt công cùng lúc – chấp nhận (hiếm).

### API-LUONG-BD-07 / BD-08 — `heSoHieuQuaThang` / `capNhatHeSoHieuQua` (phụ thuộc Q-M6-08)

Chỉ triển khai nếu Q-M6-08 chọn **bảng riêng** `HeSoHieuQuaThang (KyLuongId, NhanVienId, HeSo decimal(4,2), GhiChu)` unique `(KyLuongId, NhanVienId)`.

- **BD-07 Query** `heSoHieuQuaThang(kyLuongId: Int!, boPhanId: Int)` → `[HeSoHieuQuaNhanVien!]!`: mọi NV có HĐ trong kỳ **có lương hiệu quả > 0**, kèm `heSo Decimal!` (= giá trị đã nhập, hoặc mặc định 1,0 với `daNhap = false`), `luongHieuQua Decimal!` (từ `LuongApDungView` – chỉ hiển thị cho người có `BANG_LUONG.XEM`). Không phân trang (≤ 500).
- **BD-08 Mutation** `capNhatHeSoHieuQua(input: { kyLuongId, dong: [{ nhanVienId, heSo, ghiChu }] })`: upsert hàng loạt trong một transaction; `heSo` 0–2, bước 0,05 (Q-M6-08); BR-BD-01; cờ `CanTinhLai`. Lỗi trả theo dòng (`chiTiet` = danh sách mã NV lỗi) – tất cả hoặc không.
- Import Excel hệ số: dùng chung BD-04 với mã khoản giả? **Không** – trộn hai loại dữ liệu; đề xuất cho dán từ Excel vào lưới FE (FE parse clipboard) rồi gọi BD-08.
- **Test:** NV không có lương HQ không xuất hiện · hệ số 2,5 bị chặn · mặc định 1,0 khi chưa nhập.

## 5. Ma trận quyền

| Vai trò | Xem biến động / hệ số / quỹ SVC | Nhập / import / sửa | Căn cứ |
|---|---|---|---|
| Kế toán | ✓ | ✓ | `BANG_LUONG.TINH` (+ XEM) |
| HR | ✓ | — (Q-AN02-07: HR có nhập hệ số HQ không?) | `BANG_LUONG.XEM` |
| GM | ✓ | — | `BANG_LUONG.XEM` |
| Admin, TBP, NV | — | — | Không có quyền lương (Admin chỉ cấu hình) |

## 6. Ma trận trạng thái ảnh hưởng

| `KyLuong` | `BangLuong` | Nhập / import / SVC / hệ số |
|---|---|---|
| Mo | (chưa có) | ✓ |
| DaChotCong | (chưa có) / Nhap | ✓ (đánh dấu `CanTinhLai` nếu đã có bảng) |
| DaChotCong | ChoGMDuyet / DaDuyet | ✗ `BANG_LUONG_DA_TRINH` |
| DaKhoa | DaKhoa | ✗ `KY_LUONG_DA_KHOA` |

## 7. Tác động dữ liệu

- Ghi: `BienDongLuong` (INSERT / UPDATE / xóa mềm), `KyLuong.QuyServiceCharge`, `HeSoHieuQuaThang` (*mới*), `BangLuong.CanTinhLai` (*cột mới*).
- Đề xuất thêm cột: `BienDongLuong.KyGocId int NULL FK KyLuong` (truy vết truy thu / truy lĩnh).
- Không ảnh hưởng module khác (M5, M4 chỉ đọc).
- Khóa ứng dụng `BangLuong:{kyLuongId}` dùng chung với engine ⇒ không thể ghi biến động khi đang tính.

## 8. Vấn đề & câu hỏi

| ID | Vấn đề | Mức | Ảnh hưởng | Bằng chứng | Đề xuất |
|---|---|---|---|---|---|
| Q-AN02-01 | Số tiền biến động có lẻ đồng không? Giới hạn tối đa? | Low | Validation | — | Số nguyên VND, ≤ 1 tỷ / dòng |
| Q-AN02-02 | Truy lĩnh / truy thu cho NV đã nghỉ việc ở kỳ sau – cho phép bao lâu? | Medium | BR-BD-04 | PRD §7.1 | ≤ 2 kỳ sau ngày nghỉ việc |
| Q-AN02-03 | Import tất cả hoặc không (khác M5 nhận phần hợp lệ)? | Medium | UX, toàn vẹn | H5 | Tất cả hoặc không, có bước kiểm tra trước |
| Q-AN02-04 | Phát hiện import trùng: cảnh báo hay chặn? | Low | Tránh trả 2 lần | — | Cảnh báo |
| Q-AN02-05 | Cần lịch sử các lần import biến động (như `LichSuImportChamCong`)? | Low | Truy vết | H5 | Không; `AuditLog` + `Nguon = ImportExcel` |
| Q-AN02-06 ⚖️ | Quỹ SVC nhập là tổng thu hay phần chia cho NV (đã trừ tỷ lệ giữ lại)? | High | Số SVC | PRD §7.2 | Nhập **phần chia cho NV**; tỷ lệ giữ lại tính ngoài hệ thống |
| Q-AN02-07 | HR có được nhập hệ số hiệu quả (hay chỉ Kế toán)? TBP đề xuất? | Medium | Quyền | Q-M6-08 | Kế toán nhập; TBP gửi ngoài hệ thống ở phiên bản đầu |
| F-AN02-01 | Comment `BienDongLuong` còn nhắc "phạt" | Low | Nhầm lẫn nghiệp vụ | H2 | Sửa comment khi triển khai 6A (sau Q-M6-01) |
