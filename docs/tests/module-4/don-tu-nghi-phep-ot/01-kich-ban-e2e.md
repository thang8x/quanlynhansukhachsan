# Kịch bản E2E – Module 4 (Đơn từ, nghỉ phép, tăng ca) – T4F.1

| Thuộc tính | Giá trị |
|---|---|
| Nguồn | `docs/module-4/07-ke-hoach-kiem-thu.md` §4 (E2E-41..50) |
| Môi trường | API E2E cổng 5189 (`ASPNETCORE_ENVIRONMENT=E2E`), DB `HotelHR_E2E` (xóa + tạo lại mỗi lượt), Vite 5174 |
| Lệnh | `npm run e2e` trong `/frontend` (chạy tuần tự, 1 worker) |
| Dữ liệu | Seed `Seed:DuLieuMau` (D4F.1): NV `DEMO01..10`, ngày lễ năm nay + năm sau, phép đầu kỳ 12 ngày + tồn năm trước 3 ngày, kỳ lương tháng trước / tháng này (Mở), kỳ phép năm trước "Đã chốt năm", khai báo nghỉ tuần DEMO03, đơn / phiếu OT mẫu tháng trước |
| Tài khoản | `nvfb.demo` (mới – DEMO02, Nhà hàng F&B), `tbp.demo` (TBP F&B), `hr.demo`, `gm.demo` – mật khẩu `Demo@12345` |
| Trạng thái | Đã chạy (xem 02-bao-cao-kiem-thu.md) – chờ duyệt G5 / G6 |

## Quy ước ngày

Ngày tính tương đối từ hôm nay (`e2e/tien-ich-don-tu.ts`):

- Đơn tương lai: thứ Hai của tuần không có lễ, từ max(hôm nay + 14, 1/4 năm nay).
  - Trong 1/4 – 31/12: trừ quỹ năm nay.
  - Tràn sang tháng 1–3 năm sau: trừ phép tồn năm nay.
  - Vì vậy số dư luôn đọc ở thẻ "Phép năm {năm nay}".
- Đơn hồi tố: ngày làm việc đầu tiên từ mùng 2 tháng trước.

## Điều chỉnh so với 07 §4

Các điểm dưới đây cần người dùng xác nhận.

| # | Kịch bản | Điều chỉnh | Lý do |
|---|---|---|---|
| 1 | E2E-41..45 | NV dùng `nvfb.demo` (DEMO02 thuộc F&B) thay `nv.demo` (DEMO01 – Lễ tân). | `tbp.demo` là TBP F&B, không có quyền duyệt NV Lễ tân. |
| 2 | E2E-44 | "31/12 22:00–06:00" đổi thành "hôm qua 22:00 → hôm nay 06:00"; hôm nay được HR thêm làm ngày lễ nếu chưa có. Phiếu lập cho DEMO05 + DEMO07. HR duyệt và xác nhận giờ. | Chỉ xác nhận giờ được khi ngày OT ≤ hôm nay. Người lập không tự duyệt được, GM chỉ duyệt cấp 2. |
| 3 | E2E-45 | Phiếu 4 giờ → nghỉ bù 2 giờ ⇒ quỹ còn 2 giờ (07 ghi 8 giờ → 4 giờ). | Trần OT ngày thường là 4 giờ, nên một phiếu ngày thường không đạt 8 giờ. |
| 4 | E2E-49 | Dời thẻ bằng bàn phím (← → / Enter) thay cho kéo chuột. | Cùng đường xử lý `useKeoThaDon`, ổn định hơn so với kéo theo pixel. |
| 5 | E2E-50 | Chạy trước 1/4 ⇒ `skip` có lý do. Dọn dẹp bằng DB tạo lại, thay cho thao tác "mở lại kỳ". | Hạn tồn 31/3 chưa qua thì chưa chốt tồn được. |

## Kịch bản

### E2E-41 – Gửi và duyệt đơn phép

- **File:** `e2e/09-gui-duyet-don.e2e.ts`
- **Vai trò:** nvfb.demo, tbp.demo
- **Tiền điều kiện:** số dư phép đầu kỳ.
- **Các bước:** NV gửi phép 2 ngày (T2–T3) → TBP chọn đơn ở "Duyệt đơn" → Duyệt.
- **Kết quả mong đợi:** "Đã dùng" tăng đúng 2; dòng đơn có trạng thái "Đã duyệt".

### E2E-42 – Đơn trên 5 ngày qua GM

- **File:** `09`
- **Vai trò:** nvfb.demo, tbp.demo, gm.demo
- **Tiền điều kiện:** –
- **Các bước:** NV gửi 6 ngày (T2–T7) → TBP duyệt → GM duyệt.
- **Kết quả mong đợi:** sau TBP: "Chờ GM duyệt"; sau GM: "Đã duyệt".

### E2E-43 – Từ chối và hủy

- **File:** `09`
- **Vai trò:** nvfb.demo, tbp.demo
- **Tiền điều kiện:** –
- **Các bước:** NV gửi 1 ngày → TBP từ chối kèm lý do → NV gửi lại → NV hủy đơn.
- **Kết quả mong đợi:** "Đã dùng" không đổi; "Chờ duyệt 0".

### E2E-44 – Phiếu OT qua đêm sang ngày lễ

- **File:** `e2e/10-tang-ca.e2e.ts`
- **Vai trò:** hr.demo, tbp.demo
- **Tiền điều kiện:** hôm nay là ngày lễ (HR thêm nếu chưa có).
- **Các bước:** TBP lập phiếu cho 2 NV, hôm qua 22:00 → 06:00 → HR duyệt và xác nhận giờ.
- **Kết quả mong đợi:**
  - Xem trước có 390%.
  - Chi tiết có "6h × 390%".
  - Báo cáo OT: cột Ngày lễ = 6.

### E2E-45 – Nghỉ bù

- **File:** `10`
- **Vai trò:** tbp.demo, hr.demo, nvfb.demo
- **Tiền điều kiện:** –
- **Các bước:** TBP lập phiếu nghỉ bù 18:00–22:00 hôm qua → HR duyệt → TBP xác nhận → NV gửi đơn nghỉ bù 2 giờ → TBP duyệt.
- **Kết quả mong đợi:**
  - Chi tiết phiếu: "Sẽ cộng 4 giờ…".
  - Thẻ nghỉ bù: "2 giờ còn".
  - Bảng nguồn có "Phiếu tăng ca #…", ngày ghi nhận và còn 2.

### E2E-46 – Chốt kỳ

- **File:** `e2e/11-chot-ky.e2e.ts`
- **Vai trò:** nvfb.demo, hr.demo, tbp.demo
- **Tiền điều kiện:** kỳ tháng trước đang Mở.
- **Các bước:** NV gửi đơn hồi tố tháng trước → HR mở "Chốt kỳ" → TBP duyệt → HR chốt → NV điền đơn khác vào kỳ đó.
- **Kết quả mong đợi:**
  - Trước khi TBP duyệt: "1 Đơn / phiếu chờ duyệt", nút Chốt kỳ bị tắt.
  - Sau khi chốt: badge "Đã chốt", bảng tổng hợp có NV.
  - Đơn mới vào kỳ: hiện E7005.

### E2E-47 – Đơn hộ và phạm vi

- **File:** `e2e/12-don-ho-pham-vi.e2e.ts`
- **Vai trò:** hr.demo, tbp.demo
- **Tiền điều kiện:** –
- **Các bước:** HR lập đơn hộ cho DEMO04 (HK).
- **Kết quả mong đợi:**
  - Đơn "Chờ duyệt"; HR thấy trong danh sách.
  - TBP F&B không thấy đơn.

### E2E-48 – Ngôn ngữ

- **File:** `11`
- **Vai trò:** nvfb.demo
- **Tiền điều kiện:** E2E-46 đã chốt kỳ.
- **Các bước:** Đặt ngôn ngữ en, rồi fr → mở form gửi đơn → điền ngày trong kỳ đã chốt.
- **Kết quả mong đợi:** tiêu đề, nhãn và E7005 đúng ngôn ngữ; không còn chuỗi tiếng Việt viết cứng.

### E2E-49 – Lịch nghỉ phép, dời thẻ

- **File:** `e2e/13-lich-keo-tha.e2e.ts`
- **Vai trò:** nvfb.demo, tbp.demo
- **Tiền điều kiện:** –
- **Các bước:** NV gửi 2 ngày → trên Gantt dời thẻ +7 ngày → xác nhận "Đổi thời gian".
- **Kết quả mong đợi:**
  - Hộp thoại hiện ngày mới.
  - Thẻ vẫn là 2 ngày.
  - TBP thấy đơn ở tuần mới, có nút Duyệt, không có nút "Đổi thời gian".

### E2E-50 – Chốt tồn phép năm

- **File:** `e2e/14-chot-ky-phep.e2e.ts`
- **Vai trò:** hr.demo, nvfb.demo
- **Tiền điều kiện:** kỳ năm trước "Đã chốt năm"; hôm nay > 31/3.
- **Các bước:** Mở Cấu hình → Kỳ phép năm → Chốt tồn → chọn kỳ lương → Chốt.
- **Kết quả mong đợi:**
  - Badge "Đã chốt tồn".
  - Tổng quy đổi khớp với xem trước.
  - NV mẫu: "Không có phép tồn".

## Dọn dẹp

`e2e/chuan-bi-db.mjs` xóa `HotelHR_E2E` trước mỗi lượt và chỉ chấp nhận tên DB chứa "E2E". Không chạm `HotelHR_Dev` hay Production.
