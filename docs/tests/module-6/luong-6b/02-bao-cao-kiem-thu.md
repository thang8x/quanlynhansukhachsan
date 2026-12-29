# Báo cáo kiểm thử – Module 6, đợt 6B (engine tính lương + bảng nháp)

| Thuộc tính | Giá trị |
|---|---|
| Ngày chạy | 2026-12-29 |
| Nhánh | `develop` (chưa commit, trên nền `17801fb` – đợt 6A) |
| Kịch bản | [01-kich-ban-e2e.md](01-kich-ban-e2e.md) |
| Môi trường | Máy dev Windows 11, SQL Server `.\SQLEXPRESS`; E2E: API 5189 + DB `HotelHR_E2E` (xóa và tạo lại), Vite 5174 |

## 1. Kết quả tổng hợp

| Nhóm | Lệnh | Kết quả |
|---|---|---|
| Backend build | `dotnet build` | Đạt – 0 lỗi |
| Backend test | `dotnet test` | **977/977 đạt** (2 phút 33 giây) |
| Schema GraphQL | `schema export` + `npm run codegen` | +222 dòng, 0 dòng xóa (chỉ thêm) |
| FE type-check | `npm run type-check` | Đạt |
| FE unit test | `npm test` (Vitest) | **276/276 đạt** (37 tệp; gồm `bangLuong.spec.ts`, i18n đủ khóa vi/en/fr) |
| FE build | `npm run build` | Đạt (cảnh báo chunk > 500 kB có từ trước) |
| E2E | `npx playwright test e2e/16-luong-6a.e2e.ts e2e/17-luong-6b.e2e.ts` | **7/7 đạt** (lượt 2, 2,1 phút) |

## 2. Test backend mới của 6B

| Nhóm | Tệp | Nội dung |
|---|---|---|
| Engine (golden) | `EngineLuongGoldenTests`, `EngineLuongKhauTruTests` | 27 tình huống G01, G03–G28 khớp tính tay (không có G02) + 3 ca bổ sung: lương HQ × hệ số, OT 150/200/300 / đêm / nghỉ bù, phụ cấp 4 cách tính, ăn ca vượt mức, SVC phần lẻ, tăng lương giữa kỳ, vào làm / nghỉ việc giữa kỳ, phép tồn, trần BH, nghỉ ≥ 14 ngày, NPT, thuế lũy tiến tại ranh giới bậc, HĐ thời vụ / HĐ < 3 tháng 10 %, không cư trú 20 %, đoàn phí chạm trần, thực lĩnh âm, lương giờ, truy lĩnh, tính lại cho kết quả giống hệt, SVC chi riêng |
| Dịch vụ tính | `TinhLuongServiceTests` TC_TL_01..06 | Kỳ chưa chốt công bị chặn; tạo Nháp và tính lại thay chi tiết cũ; thiếu tham số bắt buộc dừng tính; bảng đã trình không tính lại; thiếu bảng công ⇒ cảnh báo chặn; NPT ngưng giảm trừ và loại phụ cấp mới |
| Đọc bảng | `BangLuongTruyVanServiceTests` TC_TL_09..14 | Chưa tính ⇒ null; tổng + tổng bộ phận + hành động theo quyền; chi tiết (khoản, đoạn lương, công, tham số); phạm vi bộ phận; lọc cảnh báo; tên tệp xuất; xlsx nhiều sheet |
| GraphQL | `TinhLuongGraphQLTests` | Chưa đăng nhập / NV / GM bị chặn đúng; GM đọc được bảng nhưng không tính được; `tinhLuongThang` kỳ sai ⇒ `loi[0].ma = KHONG_TIM_THAY` |
| Seed | `LuongMauSeederTests` | Seed 2 lần ⇒ 1 kỳ Đã chốt công; tính được, `SoCanhBaoChan = 0` |
| Audit | `AuditableEntityInterceptorTests` | Entity `IKhongGhiAuditDong` không ghi `AuditLog` |

## 3. Chi tiết E2E

| Mã | Kết quả | Ghi chú |
|---|---|---|
| E2E-M6-01..04 (hồi quy 6A) | Đạt | Sau khi cập nhật bước mở tab "Biến động" (xem lỗi #1) |
| E2E-M6-05 | Đạt | Kỳ mẫu "Chưa có bảng lương" → Tính lương → toast N9001 → badge Nháp, 6 NV, nút Tính lại |
| E2E-M6-06 | Đạt | Mở chi tiết NV: có Thu nhập / Khấu trừ, "Lương thời gian", công thực tế 26, thực lĩnh khớp lưới |
| E2E-M6-07 | Đạt | Thêm thưởng DEMO02 → badge + infobar "Cần tính lại" → Tính lại (Q9001) → badge mất |

E2E-M6-05/07 chạy trên SQL Server thật ⇒ đã kiểm chứng `ThuKhoaUngDungAsync` (sp_getapplock) và nhánh xóa bảng Nháp (`ExecuteDelete`) khi tính lại.

### Lỗi phát hiện và xử lý
| # | Hiện tượng | Nguyên nhân | Xử lý |
|---|---|---|---|
| 1 | Lượt 1: E2E-M6-01, 03, 04 (spec 16) hết thời gian tìm nút "Thêm biến động" / "Import Excel" | Từ 6B, trang kỳ mở mặc định tab "Bảng lương"; biến động nằm ở tab riêng | Helper `moKyNay` của spec 16 bấm tab "Biến động" |
| 2 | Cảnh báo Vue "Extraneous non-props attributes (class)" ở `ThanhHanhDongBangLuong` – `ml-auto` không áp dụng | Component có 2 nút gốc (thanh nút + `WinDialog`) | Đưa `WinDialog` vào trong phần tử gốc |
| 3 | (lượt trước) `TC_TL_13` mong 1 dòng cảnh báo, thực tế 2 | Cả 2 NV mẫu đều thiếu tài khoản ngân hàng (W9033) | Sửa kỳ vọng của test – code đúng |

### Quan sát
- Log Vite có cảnh báo Apollo `refetchQueries` cho query chưa mount (`DongBangLuong` khi đang ở tab khác) – vô hại, giống 6A.

## 4. Chưa kiểm thử
| Mã | Nội dung | Lý do / kế hoạch |
|---|---|---|
| P1, P2 | Tính / tính lại 500 NV trên SQL Server, P95 < 10 s | Cần bộ sinh dữ liệu 500 NV trên `HotelHR_E2E` – chưa xây; làm trước khi đóng M6 |
| P3 | Số truy vấn nạp ≤ 12 | Thực tế khoảng 18 truy vấn cố định (06 §8 #4) – cần đo bằng log EF và quyết định |
| P4 | `bangLuong` trang 50 dòng < 500 ms | Đo cùng bộ dữ liệu P1 |
| — | Kiểm tra trực quan en/fr màn 6B | Khóa dịch đủ (test i18n đạt); chưa chạy E2E đổi ngôn ngữ |
| — | Tải tệp Excel qua UI và mở bằng Excel | Test BE kiểm cấu trúc zip / sheet; E2E chưa tải tệp |
| — | Code review đợt 6B | Chưa chạy |
