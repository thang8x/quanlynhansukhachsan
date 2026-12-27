# Kịch bản E2E – Module 5 (Ca xoay vòng & Chấm công) – T5E.1

| Thuộc tính | Giá trị |
|---|---|
| Nguồn | `docs/module-5/07-ke-hoach-kiem-thu.md` §4 (đã duyệt G4); bổ sung kịch bản 5F (phân ca tự động – M5-AN-06) |
| Môi trường | API E2E cổng 5189 (`ASPNETCORE_ENVIRONMENT=E2E`, DB `HotelHR_E2E` xóa và tạo lại mỗi lượt bằng `e2e/chuan-bi-db.mjs`), Vite cổng 5174. Không dùng API dev 5188 / DB `HotelHR_Dev` |
| Lệnh | `npm run e2e` (toàn bộ) · `npx playwright test e2e/15-ca-lich.e2e.ts` (riêng M5) |
| Dữ liệu | Seed `DuLieuMau` + **D5E.1 `CaLichMauSeeder`**: ca dùng chung S 06–14, C 14–22, D 22–06 (qua đêm), G 10–14 + 17–21 (ca gãy); mẫu `LT8` = S S C C D D OFF OFF, mẫu `BEP-G` = G×5 OFF OFF; kíp `NH-A` (Nhà hàng, DEMO02), `BAR-A` (Bar, DEMO05), `BEP-1` (Bếp nóng, DEMO03); định biên Nhà hàng S / C / D = 1 mọi loại ngày; lịch tháng trước + tháng này đã công bố theo mẫu; lịch HC cho DEMO10 (BO) |
| Dọn dẹp | Không cần – DB E2E tạo lại mỗi lượt |

## 1. Kịch bản đã tự động hóa (`frontend/e2e/15-ca-lich.e2e.ts`)

| Mã | Mục tiêu | Vai trò | Bước | Kết quả mong đợi |
|---|---|---|---|---|
| E2E-51 (rút gọn) | Danh mục ca & mẫu hiển thị đúng dữ liệu mẫu | `hr.demo` | Mở **Ca & mẫu xoay vòng** → tab Ca → tab Mẫu xoay vòng | Thấy 4 ca S / C / D / G; mẫu "Lễ tân 3 ca 8 ngày", "Bếp ca gãy" |
| E2E-52 + 5F | Phân ca tự động tháng sau → ghi nháp → công bố (có xác nhận cảnh báo) | `hr.demo` | Lịch phân ca → bộ phận Nhà hàng (tháng này: 0 ô nháp) → **Phân ca tự động** → khoảng = tháng sau → **Tính đề xuất** → thấy tỷ lệ lấp định biên, bảng cân bằng → **Ghi bản nháp** → sang tháng sau → có ô nháp → **Công bố** → Q8001 → tích "đã xem" → Công bố | Toast N8062 "Đã ghi bản nháp phân ca tự động (n ô)"; lưới tháng sau có n ô nháp; sau công bố còn "0 ô nháp" |
| E2E-60 (en) | Lịch của tôi tiếng Anh, màn 390 px | `nvfb.demo` | Đặt ngôn ngữ en, viewport 390 × 844, mở `/ca-nhan/lich` | Tiêu đề "My schedule"; không còn chuỗi "Lịch của tôi"; không tràn ngang |
| E2E-60 (fr) | Như trên, tiếng Pháp | `nvfb.demo` | Như trên với fr | Tiêu đề "Mon planning"; không tràn ngang |

## 2. Kịch bản chưa tự động hóa (07 §4) – lý do

| Mã | Nội dung | Lý do chưa làm ở lượt này |
|---|---|---|
| E2E-51 (đầy đủ) | Tạo ca D qua đêm → tạo mẫu 8 ngày → kíp A–D qua form | Dữ liệu mẫu đã có ca / mẫu / kíp; luồng tạo qua form chưa viết |
| E2E-53 | Ràng buộc ⛔ trên lưới (S sau D) → E8012 → sửa → công bố có Q8001 | Phần Q8001 đã phủ trong E2E-52; phần ⛔ E8012 chưa viết |
| E2E-54 | Đổi ca 3 bên (A đề nghị, B đồng ý, TBP duyệt) | Cần 2 NV cùng bộ phận có tài khoản – dữ liệu mẫu chỉ có `nvfb.demo` ở Nhà hàng |
| E2E-55 | HR sinh lịch HC tháng sau → NV BO xem Lịch của tôi | NV BO (DEMO10) chưa có tài khoản mẫu |
| E2E-56 | Import chấm công có 2 dòng lỗi | Chưa có tệp mẫu log trong `e2e/`; seed chưa có log tháng trước (D5E.1 thiếu phần log) |
| E2E-57 / 58 | Giải trình, nhập tay & tính lại | Phụ thuộc dữ liệu log (E2E-56) |
| E2E-59 / 61 | Bảng công, xác nhận 2 bộ phận, đối soát, chốt / mở khóa | Phụ thuộc dữ liệu log; TBP thứ hai (HK) chưa có tài khoản mẫu |
