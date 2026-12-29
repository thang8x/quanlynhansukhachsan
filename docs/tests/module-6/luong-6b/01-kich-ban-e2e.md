# Kịch bản E2E – Module 6 (Tính lương) – đợt 6B: tính lương & bảng lương

| Thuộc tính | Giá trị |
|---|---|
| Nguồn | `docs/module-6/07-ke-hoach-kiem-thu.md` (E2E-M6-05..07, đã duyệt G4); màn hình theo `docs/module-6/05-thiet-ke-giao-dien.md` §3.2–§3.3 |
| Môi trường | API E2E cổng 5189 (`ASPNETCORE_ENVIRONMENT=E2E`, DB `HotelHR_E2E` xóa và tạo lại mỗi lượt bằng `e2e/chuan-bi-db.mjs`), Vite cổng 5174. Không dùng API dev 5188 / DB `HotelHR_Dev` |
| Lệnh | `npm run e2e` (toàn bộ) · `npx playwright test e2e/17-luong-6b.e2e.ts` (riêng 6B, cần tự chạy `node e2e/chuan-bi-db.mjs` trước) |
| Vai trò | `kt.demo` (Kế toán – `BANG_LUONG.XEM/TINH`) |
| Dữ liệu | Seed mới `LuongMauSeeder`: kỳ lương **hai tháng trước** trạng thái Đã chốt công + bảng công đã chốt 26/26 cho NV DEMO có HĐ giao kỳ (kiểm bằng `LuongMauSeederTests`). NV `DEMO02` Nguyễn Văn Nhà Hàng |
| Thứ tự | Ba kịch bản chạy nối tiếp (`test.describe.serial`) trên cùng kỳ: 05 tạo bảng, 06 đọc bảng, 07 sửa đầu vào rồi tính lại |
| Dọn dẹp | DB E2E tạo lại mỗi lượt (07: reset DB) |

## 1. Kịch bản tự động hóa (`frontend/e2e/17-luong-6b.e2e.ts`)

| Mã | Mục tiêu | Điều kiện trước | Bước | Kết quả mong đợi |
|---|---|---|---|---|
| E2E-M6-05 | Tính lương kỳ đã chốt công | Kỳ seed Đã chốt công, chưa có bảng | Bảng lương (`?nam=`) → dòng kỳ → tab Bảng lương → **Tính lương** | Trước: "Chưa có bảng lương". Sau: toast N9001 "Đã tính lương cho N nhân viên…"; badge "Nháp"; thẻ "Số nhân viên" = N; lưới có dòng Nguyễn Văn Nhà Hàng; nút đổi thành **Tính lại** |
| E2E-M6-06 | Chi tiết dòng lương | Sau 05 | Bấm dòng Nguyễn Văn Nhà Hàng | Drawer tiêu đề tên NV; có nhóm Thu nhập với "Lương thời gian", nhóm Khấu trừ, công thực tế 26; Thực lĩnh trong drawer = cột Thực lĩnh của dòng |
| E2E-M6-07 | Cần tính lại sau khi sửa đầu vào | Sau 05 | Tab Biến động → thêm Thưởng 1.000.000 cho `DEMO02` → về đầu trang → **Tính lại** → xác nhận Q9001 | Sau khi lưu biến động: badge "Cần tính lại" + InfoBar cần tính lại. Sau khi tính lại: toast N9001, badge "Cần tính lại" biến mất |

## 2. Lệch so với 07 (ghi nhận)

| Mục | 07 | Thực hiện | Lý do |
|---|---|---|---|
| E2E-M6-06 | Mở NV golden G04, khoản OT khớp | Kiểm khoản Lương thời gian, công, khớp thực lĩnh dòng ↔ drawer | Dữ liệu mẫu E2E chưa có phiếu OT trong kỳ seed; số OT golden đã kiểm ở unit test G03–G08 (`EngineLuongGoldenTests`) |
| E2E-M6-07 | "Trình bị khóa" | Chỉ kiểm badge / InfoBar cần tính lại và tính lại xóa cờ | Nút Trình duyệt thuộc đợt 6C |

## 3. Ngoài phạm vi đợt 6B

E2E-M6-08..14 (duyệt / khóa, phiếu lương, file chi trả, báo cáo) thuộc đợt 6C–6E.
