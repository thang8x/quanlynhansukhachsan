# Phân tích API – Phiếu lương (web + PDF)

| Thuộc tính | Giá trị |
|---|---|
| Module | M6 – Tính lương |
| Chức năng | NV xem phiếu lương của mình; HR / Kế toán / GM xem phiếu của mọi NV; tải PDF sinh ở backend |
| Mã tài liệu | M6-AN-05 |
| Phiên bản / ngày | v0.1 · 2026-12-27 |
| Trạng thái | **Đã duyệt** (2026-12-27) – mọi câu hỏi Q-AN / quyết định KT theo đề xuất BA |
| Thực hiện | Claude Code (skill `business-analyze`) |
| Liên quan | PRD §7.4 · [khai quát](khai-quat-chuc-nang-m6.md) §11 (quyết định PDF backend 2026-12-27) · [M6-AN-03](tinh-luong-thang-api-analysis.md) (dữ liệu dòng) · [M6-AN-04](duyet-khoa-bang-luong-api-analysis.md) (điều kiện khóa) · Deployment Phase 2 (tắt LibreOffice ở Production) |
| Đợt dự kiến | **6D** |

> API là **Planned**. Endpoint REST `GET /tep/{loai}/{id:int}` **đã có** (`Api/Endpoints/TepEndpoints.cs`) – M6 chỉ thêm một **nguồn tệp** `INguonTep` loại `phieu-luong`, không thêm route.

## 1. Tổng quan

| Nội dung | Mô tả |
|---|---|
| Mục đích | NV tự xem thu nhập, khấu trừ, thực lĩnh từng tháng; lưu / in PDF |
| Người dùng | NV (`PHIEU_LUONG.XEM` phạm vi **cá nhân**); HR / Kế toán / GM (`PHIEU_LUONG.XEM` phạm vi **toàn bộ**) |
| Điều kiện | `BangLuong.TrangThai = DaKhoa` (Q-M6-21 đề xuất: NV thấy ngay khi khóa); người quản lý xem được từ khi nào – Q-AN05-01 |
| Đầu ra | Dữ liệu phiếu (JSON qua GraphQL) + PDF (`application/pdf`) |
| Ngoài phạm vi | Gửi phiếu qua email (backlog); chữ ký số; mật khẩu PDF (Q-M6-22: không) |

### 1.1 Hiện trạng đã xác minh

| # | Kết luận | Nguồn | Trạng thái |
|---|---|---|---|
| H1 | `GET /tep/{loai}/{id:int}` `RequireAuthorization()`; chọn `INguonTep` theo `Loai`; `KHONG_DU_QUYEN` ⇒ 403; null ⇒ 404; `ThongTinTep.NoiDung` (byte[]) ⇒ trả thẳng từ bộ nhớ, không cần `ILuuTruTep` | `TepEndpoints.cs:15-46`; `ILuuTruTep.cs:23-36` | Đã xác minh |
| H2 | Các nguồn tệp hiện có: `xuat`, ảnh đại diện, tài liệu hồ sơ, in văn bản / mẫu văn bản, giấy tờ đơn, quyết định, hồ sơ tuyển dụng | grep `public string Loai =>` | Đã xác minh |
| H3 | FE tải tệp bảo mật qua `useTepBaoMat` (fetch có Bearer, đã thêm tiền tố `/api` bằng `duongDanApi` ở Phase 3) | `frontend/src/composables/useTepBaoMat.ts`, `utils/duongDanApi.ts` | Đã xác minh |
| H4 | Quyền `PHIEU_LUONG.XEM`: HR / KT / GM toàn bộ, NV cá nhân; TBP không có | `VaiTroMacDinh.cs` | Đã xác minh |
| H5 | Production tắt chuyển đổi PDF bằng LibreOffice (in văn bản M3) | `docs/deployment/PHASE-02-AZURE-ARCHITECTURE.md` | Theo tài liệu đã duyệt |
| H6 | Backend chưa có thư viện sinh PDF thuần .NET | `*.csproj` (không có QuestPDF / PdfSharp) | Đã xác minh |

## 2. Quy trình

```mermaid
flowchart LR
    A[KT khóa bảng lương] --> B[NV mở 'Phiếu lương của tôi']
    B --> C[phieuLuongCuaToi<br/>danh sách tháng]
    C --> D[phieuLuong id<br/>xem web]
    D --> E[Tải PDF<br/>GET /tep/phieu-luong/id]
    E --> F[NguonTepPhieuLuong<br/>kiểm quyền + sinh PDF trong bộ nhớ]
```

## 3. Danh sách API

| Mã | Tên | Loại | Quyền | Trạng thái |
|---|---|---|---|---|
| API-LUONG-PL-01 | `phieuLuongCuaToi` | Query | `PHIEU_LUONG.XEM` (cá nhân) | Planned |
| API-LUONG-PL-02 | `phieuLuong` | Query | `PHIEU_LUONG.XEM` | Planned |
| API-LUONG-PL-03 | `GET /tep/phieu-luong/{id}` | REST GET (route có sẵn, nguồn mới) | Đăng nhập + kiểm ở nguồn | Planned (nguồn) |

`id` của phiếu = `BangLuongChiTiet.Id` (một NV × một kỳ).

## 4. Phân tích chi tiết

### API-LUONG-PL-01 — `phieuLuongCuaToi`

| 7.1 | Giá trị |
|---|---|
| Operation | Query `PhieuLuongCuaToi(nam: Int)` → `[PhieuLuongTomTat!]!` |
| Backend | `PhieuLuongQueries` → `IPhieuLuongService.CuaToiAsync` |
| Authorization | `PHIEU_LUONG.XEM` – mọi phạm vi; service luôn lọc theo `ICurrentUser` → `NhanVienId` của tài khoản |

- **7.2:** chỉ phiếu của **chính NV** đang đăng nhập (kể cả HR / GM khi dùng màn "của tôi"); chỉ bảng `DaKhoa`. Tài khoản không gắn NV ⇒ trả `[]`.
- **7.4:** `nam: Int` (null = 2 năm gần nhất).
- **7.5:** `id Int!`, `kyLuongId Int!`, `nam Int!`, `thang Int!`, `thucLinh Decimal!`, `thoiDiemKhoa DateTime!` (UTC). Sắp mới nhất trước. Không phân trang (≤ 24).
- **7.6:** `BangLuongChiTiet.Where(NhanVienId == user.NhanVienId && BangLuong.TrangThai == DaKhoa)` – projection.
- **7.8:** phạm vi bản ghi = cá nhân, **bắt buộc** lấy `NhanVienId` từ token / `ICurrentUser`, không nhận từ client.
- **7.10:** chỉ thiếu quyền.
- **7.11 FE:** trang "Phiếu lương của tôi" (menu cá nhân): danh sách thẻ theo tháng; empty state "chưa có phiếu lương đã chốt".
- **7.13:** NV A không thấy phiếu NV B · bảng Nhap / ChoGMDuyet / DaDuyet không xuất hiện · tài khoản Admin không gắn NV ⇒ `[]`.

### API-LUONG-PL-02 — `phieuLuong`

| 7.1 | Giá trị |
|---|---|
| Operation | Query `PhieuLuong(id: Int!)` → `PhieuLuong!` |
| Authorization | `PHIEU_LUONG.XEM`; service kiểm bản ghi theo phạm vi |

**7.2 / 7.7 Quy tắc phạm vi (đề xuất BR-PL-01)**
| Phạm vi quyền của người gọi | Được xem phiếu `id` khi |
|---|---|
| Cá nhân (NV) | `NhanVienId` của phiếu = NV của tài khoản **và** bảng `DaKhoa` |
| Toàn bộ (HR, KT, GM) | Mọi phiếu; bảng chưa khóa: Q-AN05-01 (đề xuất cho xem từ `Nhap` để rà soát – nhưng có watermark "NHÁP" trên PDF) |
| Bộ phận (vai trò tùy biến) | NV thuộc bộ phận **snapshot** của dòng nằm trong phạm vi – dùng `PhamViService` như các module khác |

Không đủ điều kiện ⇒ trả lỗi **giống hệt** bản ghi không tồn tại (`PHIEU_LUONG_KHONG_TON_TAI`) để không lộ sự tồn tại phiếu của người khác.

**7.5 Kết quả – `PhieuLuong`**
| Nhóm | Field | Kiểu | Nullable |
|---|---|---|---:|
| Đầu phiếu | `id`, `nam`, `thang`, `tuNgay`, `denNgay` (`LocalDate!`), `maNhanVien`, `hoTen`, `tenBoPhan`, `tenChucDanh` | | Không |
| Đầu phiếu | `nganHang`, `soTaiKhoanCheMot` (`****1234`) | `String` | Có |
| Công | `ngayCongChuan`, `congHuongLuong`, `gioOT150/200/300`, `gioOTDem`, `gioDem` | `Decimal!` | Không |
| Thu nhập | `thuNhap: [DongPhieu!]!` – `ma`, `ten`, `soLuong`, `donGia`, `heSo` (%), `soTien`, `ghiChu` | | `soLuong/donGia/heSo/ghiChu` có null |
| Khấu trừ | `khauTru: [DongPhieu!]!` | | |
| Tổng | `tongThuNhap`, `thuNhapChiuThue`, `giamTruBanThan`, `giamTruNguoiPhuThuoc`, `soNguoiPhuThuoc`, `thuNhapTinhThue`, `khauTruBaoHiem`, `thueTNCN`, `thucLinh` | `Decimal!` / `Int!` | Không |
| Trạng thái | `trangThaiBangLuong` | `TrangThaiBangLuong!` | Không |
| Tải | `duongDanPdf` | `String!` | Không – `/tep/phieu-luong/{id}` (FE ghép tiền tố bằng `duongDanApi`) |

`giamTru*` đọc từ `ThamSoSnapshot` – **không** tra tham số hiện hành (bảo đảm phiếu cũ không đổi).

**7.6 Flow:** policy → service: nạp dòng + khoản (projection) → kiểm BR-PL-01 → map; tên khoản hệ thống: FE dịch theo `ma` (Q-AN01-04), khoản người dùng dùng `ten`.

**7.10:** `PHIEU_LUONG_KHONG_TON_TAI`; thiếu quyền.

**7.11 FE:** trang phiếu dạng "tài liệu" (card trắng Fluent, bố cục 2 cột Thu nhập / Khấu trừ, khối Thực lĩnh nổi bật); nút "Tải PDF" gọi `useTepBaoMat`. CSS in (`@media print`) làm phương án dự phòng nếu PDF bị tắt (Q-M6-10).

**7.13:** NV xem phiếu người khác ⇒ `PHIEU_LUONG_KHONG_TON_TAI` · NV xem phiếu kỳ chưa khóa của mình ⇒ không tồn tại · Kế toán xem mọi phiếu · tổng thu nhập − khấu trừ = thực lĩnh · đổi tham số giảm trừ sau khóa không đổi phiếu.

### API-LUONG-PL-03 — `GET /tep/phieu-luong/{id}`

#### 7.1 Thông tin định danh
| Thuộc tính | Giá trị |
|---|---|
| Loại | REST GET – route có sẵn `/tep/{loai}/{id:int}` |
| Nguồn mới | `NguonTepPhieuLuong : INguonTep` (`Loai = "phieu-luong"`) trong `Application/Services/Luong/PhieuLuong/` |
| Sinh PDF | `IPhieuLuongPdf` (interface Application) – cài đặt ở Infrastructure bằng thư viện PDF .NET (đề xuất QuestPDF – Q-M6-10) |
| Authorization | `RequireAuthorization()` (endpoint) + BR-PL-01 trong nguồn |

#### 7.3 Cách gọi
```http
GET /tep/phieu-luong/{id}            (production: /api/tep/phieu-luong/{id})
Authorization: Bearer <token>
Accept: application/pdf
```
| Status | Khi |
|---|---|
| 200 `application/pdf` | Đủ quyền; header `Content-Disposition: attachment; filename="phieu-luong-{yyyy}-{MM}-{maNV}.pdf"` |
| 401 | Không token |
| 403 | Nguồn ném `KHONG_DU_QUYEN` – **đề xuất không dùng** cho phiếu của người khác (trả 404 để không lộ tồn tại); chỉ dùng khi thiếu hẳn quyền `PHIEU_LUONG.XEM` |
| 404 | Không có phiếu / không thuộc phạm vi / bảng chưa đủ trạng thái |
| 503 / 404 | Chức năng PDF bị tắt bằng cấu hình (`PhieuLuong:BatPdf = false`) – chọn mã ở thiết kế 04 |

#### 7.6 Flow
1. Endpoint (H1) → `NguonTepPhieuLuong.LayAsync(id)`.
2. Kiểm quyền: không có `PHIEU_LUONG.XEM` ⇒ `KHONG_DU_QUYEN`; ngoài phạm vi ⇒ `null`.
3. Dùng lại `IPhieuLuongService` lấy `PhieuLuong` (cùng DTO với PL-02 – một nguồn số liệu duy nhất).
4. `IPhieuLuongPdf.Tao(phieu, ngonNgu)` → `byte[]` (A5 dọc hoặc A4 – Q-AN05-02); font nhúng hỗ trợ tiếng Việt (Noto Sans / Segoe UI không phân phối được trên Linux ⇒ dùng font mã nguồn mở nhúng trong assembly).
5. Trả `ThongTinTep(string.Empty, tenFile, "application/pdf", bytes)` – **không ghi đĩa, không cache** (dữ liệu nhạy cảm).

#### 7.7 Quy tắc biên
- Ngôn ngữ PDF: theo ngôn ngữ người dùng (header `Accept-Language` hoặc query `?ngonNgu=vi|en|fr`) – nhãn PDF nằm ở **resource backend** (ngoại lệ có kiểm soát của quy tắc "backend trả mã": PDF là tài liệu kết xuất, không phải thông báo) – Q-AN05-03.
- Hiệu năng: một phiếu < 300 ms; không có API tải hàng loạt ở bản đầu (Kế toán in hàng loạt – Q-AN05-04).
- Log: **không** log số tiền / nội dung phiếu; chỉ log `id`, người tải (đã có log request Serilog).

#### 7.8 Authorization
| Nội dung | Kết quả |
|---|---|
| Đăng nhập | Bắt buộc (`RequireAuthorization`) |
| Quyền chức năng | `PHIEU_LUONG.XEM` – kiểm trong nguồn (endpoint chung không gắn policy) |
| Phạm vi bản ghi | BR-PL-01 |
| SWA / Phase 4 | Header `Authorization` qua SWA linked backend – rủi ro P3-R1 đang chờ kết quả spike S8 (`PHASE-04-REPORT.md`); áp dụng chung cho mọi `/tep/*` |

#### 7.9 Database
SELECT `BangLuongChiTiet`, `KhoanLuongDong`, `KhoanLuong`, `BangLuong`, `KyLuong`, `NhanVien` (họ tên, mã). Không ghi. Đề xuất ghi `AuditLog` "TaiPhieuLuong" cho lượt tải của người **khác** chủ phiếu (truy vết truy cập dữ liệu lương) – Q-AN05-05.

#### 7.10 Lỗi
Theo bảng status ở 7.3; FE `useTepBaoMat` hiển thị thông báo lỗi chung theo status (đã có).

#### 7.11 FE
Nút "Tải PDF" trên PL-02 và trong drawer TL-03 (Kế toán); dùng `useTepBaoMat` (fetch + Bearer + `duongDanApi`) → blob → tải về. Không mở bằng `<a href>` trực tiếp (thiếu token).

#### 7.13 Kiểm thử
API test (`Api/DuongDanApiTests` khuôn): không token 401 · NV tải phiếu người khác 404 · NV tải phiếu của mình 200 `application/pdf`, bắt đầu bằng `%PDF` · qua `/api/tep/...` cũng 200 · cấu hình tắt PDF ⇒ mã đã chốt. Unit: PDF chứa đúng thực lĩnh (trích text) và hiển thị tiếng Việt có dấu (kiểm font nhúng).

## 5. Ma trận quyền

| Vai trò | Phiếu của mình | Phiếu người khác | Bảng chưa khóa |
|---|---|---|---|
| NV | ✓ (đã khóa) | — | — |
| HR, Kế toán, GM | ✓ | ✓ | Q-AN05-01 |
| TBP | ✓ (phiếu của mình – vì TBP cũng là NV? **cần kiểm** vai trò TBP có `PHIEU_LUONG.XEM` cá nhân không) | — | — |
| Admin | — (trừ khi gắn NV và có quyền) | — | — |

> **Cần xác minh khi thiết kế 04:** người dùng có nhiều vai trò (VD TBP + NV) – quyền gộp lấy phạm vi rộng nhất (`QuyenService` gộp quyền – đã có test gộp quyền ở `tests/Application`). TBP hiện **không** có `PHIEU_LUONG.XEM` trong vai trò TBP; nếu tài khoản TBP chỉ có vai trò TBP thì không xem được phiếu của chính mình ⇒ Q-AN05-06.

## 6. Vấn đề & câu hỏi

| ID | Vấn đề | Mức | Ảnh hưởng | Bằng chứng | Đề xuất |
|---|---|---|---|---|---|
| Q-AN05-01 | HR / KT / GM xem phiếu khi bảng chưa khóa? | Low | Rà soát | — | Cho xem, PDF có watermark "NHÁP" |
| Q-AN05-02 | Khổ phiếu A4 hay A5; logo khách sạn? | Low | PDF | — | A5 dọc, logo từ cấu hình |
| Q-AN05-03 | Nhãn PDF đa ngôn ngữ ở backend (ngoại lệ quy tắc i18n FE) | Medium | Kiến trúc i18n | CLAUDE.md §8 | Chấp nhận ngoại lệ cho tài liệu kết xuất; resource `vi/en/fr` ở backend |
| Q-AN05-04 | Kế toán cần in / tải hàng loạt phiếu (zip theo bộ phận)? | Medium | API thêm | — | Backlog; bản đầu tải từng phiếu |
| Q-AN05-05 | Ghi audit lượt xem / tải phiếu của người khác? | Low | Truy vết | security-rbac | Có, chỉ khi người tải ≠ chủ phiếu |
| Q-AN05-06 | Tài khoản chỉ có vai trò TBP có xem được phiếu của chính mình? | **High** | Quyền | `VaiTroMacDinh.cs` (TBP không có `PHIEU_LUONG.XEM`) | Mỗi tài khoản gắn NV luôn có vai trò NV kèm theo – xác minh cách seed tài khoản TBP hiện tại; nếu không, bổ sung `PHIEU_LUONG.XEM` cá nhân cho TBP |
| Q-M6-10 | Giấy phép QuestPDF | Medium | Thư viện | khai quát §11 | Chờ người dùng |
