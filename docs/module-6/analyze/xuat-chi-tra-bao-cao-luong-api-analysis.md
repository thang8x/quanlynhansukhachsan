# Phân tích API – File chi trả ngân hàng & báo cáo quỹ lương

| Thuộc tính | Giá trị |
|---|---|
| Module | M6 – Tính lương |
| Chức năng | Kế toán xuất file chuyển khoản lương từ bảng đã khóa; HR / KT / GM xem báo cáo quỹ lương, chi phí OT, BH NLĐ, thuế TNCN khấu trừ |
| Mã tài liệu | M6-AN-06 |
| Phiên bản / ngày | v0.1 · 2026-12-27 |
| Trạng thái | **Đã duyệt** (2026-12-27) – mọi câu hỏi Q-AN / quyết định KT theo đề xuất BA |
| Thực hiện | Claude Code (skill `business-analyze`) |
| Liên quan | PRD §7.4 · [khai quát](khai-quat-chuc-nang-m6.md) §11 · [M6-AN-03](tinh-luong-thang-api-analysis.md) · [M6-AN-07 §7](engine-tinh-luong-hieu-nang.md) (truy vấn báo cáo) |
| Đợt dự kiến | **6D** |

> API là **Planned**. Dùng lại hạ tầng **có sẵn**: `KhoTepXuat` + `GET /tep/xuat/{id}` (tải một lần, 10 phút, chỉ người tạo) và bộ ghi xlsx đang dùng cho `xuatDanhSachHopDong` / `KyPhepNamService` (`XlsxDonGian`).

## 1. Hiện trạng đã xác minh

| # | Kết luận | Nguồn | Trạng thái |
|---|---|---|---|
| H1 | `KhoTepXuat.Luu(nguoiDungId, tenFile, kieu, bytes)` → `TepXuatDto(duongDanTai, tenFile, hetHanLuc)`; giữ trong bộ nhớ singleton, hết hạn 10 phút, lấy một lần, kiểm chủ sở hữu | `Application/Common/Xuat/KhoTepXuat.cs` | Đã xác minh |
| H2 | Khuôn query xuất: `GetXuatDanhSachHopDongAsync(...)` trả `TepXuatDto` – xuất là **Query**, không phải Mutation | `HopDongQueries.cs:30-35` | Đã xác minh |
| H3 | Bộ ghi xlsx `XlsxDonGian` có `KieuNoiDung` | `KyPhepNamService.cs:76` | Đã xác minh (chưa đọc API chi tiết) |
| H4 | `BangLuongChiTiet` snapshot `NganHang` (≤ 100), `SoTaiKhoan` (≤ 30) – có thể null | `LuongConfiguration.cs:94-95` | Đã xác minh |
| H5 | Production chạy **1 instance** App Service (Phase 2) ⇒ `KhoTepXuat` trong bộ nhớ hoạt động đúng; scale-out sẽ làm link tải hỏng | `PHASE-02-AZURE-ARCHITECTURE.md` | Theo tài liệu đã duyệt – rủi ro ghi nhận |

## 2. Danh sách API

| Mã | Tên (đề xuất) | Loại | Quyền | Trạng thái |
|---|---|---|---|---|
| API-LUONG-XB-01 | `xuatFileChiTra` | Query → `TepXuat!` | `BANG_LUONG.KHOA` | Planned |
| API-LUONG-XB-02 | `baoCaoQuyLuong` | Query | `BANG_LUONG.XEM` | Planned |
| API-LUONG-XB-03 | `xuatBaoCaoQuyLuong` | Query → `TepXuat!` | `BANG_LUONG.XEM` | Planned – **mới** |

REST: chỉ dùng `GET /tep/xuat/{id}` có sẵn.

## 3. Phân tích chi tiết

### API-LUONG-XB-01 — `xuatFileChiTra`

| 7.1 | Giá trị |
|---|---|
| Operation | Query `XuatFileChiTra(kyLuongId: Int!, mauFile: MauFileChiTra)` → `TepXuat!` |
| Authorization | `BANG_LUONG.KHOA` (Kế toán – người chịu trách nhiệm chi trả; khai quát §14) |

**7.2 Quy tắc (đề xuất)**
- BR-XB-01: chỉ bảng `DaKhoa` ⇒ khác: `BANG_LUONG_CHUA_KHOA`.
- BR-XB-02: chỉ dòng `ThucLinh > 0`; dòng thiếu `SoTaiKhoan` / `NganHang` **không** đưa vào file chuyển khoản mà vào sheet "Trả tiền mặt / cần bổ sung" để Kế toán xử lý.
- BR-XB-03: cột theo mẫu (Q-M6-09): STT, Mã NV, Họ tên (không dấu – nhiều ngân hàng yêu cầu), Số TK, Ngân hàng, Số tiền (số nguyên), Nội dung (`LUONG T{MM}/{yyyy} {MANV}`). `mauFile` enum (đề xuất `CHUNG`, sau thêm theo ngân hàng); định dạng `XLSX` (CSV UTF-8 có BOM là tùy chọn).
- BR-XB-04: tổng file + tổng sheet tiền mặt = `BangLuong.TongThucLinh` (phần dương) – Kế toán dùng đối chiếu.
- BR-XB-05: ghi `AuditLog` mỗi lần xuất (ai, khi nào, tổng tiền) – file chi trả là chứng từ tài chính.
- Tên tệp: `chi-tra-luong-{yyyy}-{MM}.xlsx` (không chứa thông tin cá nhân).

**7.5 Kết quả:** `TepXuat { duongDanTai String!, tenFile String!, hetHanLuc DateTime! }` (type có sẵn – `schema.graphql:4308`).

**7.6 Flow:** policy → service: kiểm bảng → một truy vấn projection dòng (`MaNhanVien`, họ tên, snapshot ngân hàng, `ThucLinh`) → `ChuoiTiengViet` bỏ dấu họ tên → `XlsxDonGian` → `KhoTepXuat.Luu` → audit → trả.

**7.7 Biên:** số tài khoản là chuỗi (giữ số 0 đầu) – ghi ô kiểu text; số tiền ghi kiểu số không định dạng nghìn. Bảng 500 dòng < 2 s.

**7.8:** dữ liệu cực nhạy cảm (số TK + lương) ⇒ chỉ `BANG_LUONG.KHOA`; link một lần (H1).

**7.10:** `BANG_LUONG_CHUA_KHOA`, `KY_LUONG_KHONG_TON_TAI`; thiếu quyền.

**7.11 FE:** nút "Xuất file chi trả" trên bảng đã khóa (chỉ hiện với quyền KHOA); sau khi nhận `TepXuat` gọi `useTepBaoMat` tải ngay; cảnh báo nếu có dòng ở sheet tiền mặt (FE không biết trước ⇒ đề xuất thêm field `soDongThieuTaiKhoan` vào kết quả – cần đổi output thành type riêng `KetQuaXuatChiTra { tep: TepXuat!, soDong: Int!, tongTien: Decimal!, soDongThieuTaiKhoan: Int! }` – chốt ở 04).

**7.13:** bảng Nhap ⇒ chặn · tổng khớp · NV thiếu STK nằm sheet 2 · số TK "0123…" giữ số 0 · HR gọi ⇒ thiếu quyền · link dùng lần 2 ⇒ 404.

### API-LUONG-XB-02 — `baoCaoQuyLuong`

| 7.1 | Giá trị |
|---|---|
| Operation | Query `BaoCaoQuyLuong(tuKyLuongId: Int!, denKyLuongId: Int!, nhomTheo: NhomBaoCaoLuong!)` → `BaoCaoQuyLuong!` |
| Authorization | `BANG_LUONG.XEM` |

**7.2 Quy tắc (đề xuất)**
- Chỉ bảng `DaKhoa` (số liệu chính thức); tùy chọn `baoGomNhap: Boolean` cho Kế toán xem thử – Q-AN06-01.
- Khoảng tối đa 12 kỳ.
- `nhomTheo`: `BO_PHAN` (snapshot), `KY`, `KHOAN`.
- Chỉ tiêu: số NV, tổng thu nhập, lương thời gian, tổng OT (tiền + giờ), phụ cấp, SVC, BH NLĐ khấu trừ, thuế TNCN khấu trừ, thực lĩnh; **chi phí BH doanh nghiệp** (21,5 % × lương đóng BH trong trần) – tính trong báo cáo từ snapshot, không lưu (Q-AN06-02).

**7.5 Kết quả:** `dong: [DongBaoCaoQuyLuong!]!` (khóa nhóm + các chỉ tiêu `Decimal!`), `tong: DongBaoCaoQuyLuong!`.

**7.6 Flow / hiệu năng:** truy vấn tổng hợp `GroupBy` trên `BangLuongChiTiet` join `KhoanLuongDong` (theo mã khoản hệ thống) – tối đa 12 × 500 × ~16 ≈ 96.000 dòng khoản ⇒ cần index `KhoanLuongDong(KhoanLuongId)` hoặc cột tổng sẵn trên `BangLuongChiTiet` (M6-AN-07 §7). Có thể dùng **view SQL** cú pháp chung (`data-access.md`) nếu LINQ sinh SQL kém – quyết định ở 03.

**7.8:** toàn KS; TBP không có quyền (khai quát §4). Báo cáo theo bộ phận cho TBP = backlog.

**7.10:** `KHOANG_KY_KHONG_HOP_LE` (từ > đến, > 12 kỳ).

**7.11 FE:** trang "Báo cáo quỹ lương": bộ chọn khoảng kỳ, nhóm; bảng + biểu đồ cột chồng theo bộ phận (tuân thủ skill `dataviz` khi thiết kế FE); nút xuất (XB-03).

**7.13:** tổng báo cáo = tổng các bảng đã khóa · bảng Nhap không vào số liệu · khoảng 13 kỳ ⇒ lỗi · 12 kỳ × 500 NV < 3 s.

### API-LUONG-XB-03 — `xuatBaoCaoQuyLuong`

Query cùng tham số XB-02 → `TepXuat!`; khuôn XB-01 (không có số TK). Quyền `BANG_LUONG.XEM`.

## 4. Ma trận quyền

| Vai trò | File chi trả | Báo cáo / xuất báo cáo |
|---|---|---|
| Kế toán | ✓ | ✓ |
| HR, GM | — | ✓ |
| Admin, TBP, NV | — | — |

## 5. Vấn đề & câu hỏi

| ID | Vấn đề | Mức | Ảnh hưởng | Bằng chứng | Đề xuất |
|---|---|---|---|---|---|
| Q-M6-09 | Ngân hàng & mẫu file | Medium | XB-01 | khai quát | Một mẫu chung; Kế toán gửi mẫu thật |
| Q-AN06-01 | Báo cáo có gồm bảng chưa khóa? | Low | Số liệu | — | Mặc định không; Kế toán bật xem thử |
| Q-AN06-02 | Chi phí BH phần doanh nghiệp: tính trong báo cáo M6 hay để M7? | Medium | Phạm vi M6/M7 | khai quát §2 | Báo cáo M6 hiển thị ước tính từ snapshot; số chính thức ở M7 |
| R-AN06-01 | `KhoTepXuat` trong bộ nhớ – scale-out > 1 instance làm hỏng link tải | Medium | Vận hành | H5 | Giữ 1 instance (Phase 2); khi scale chuyển sang blob tạm |
