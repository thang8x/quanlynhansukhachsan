# Checklist UAT – Module 5 (Ca xoay vòng & Chấm công) – T5E.2

| Thuộc tính | Giá trị |
|---|---|
| Nguồn | `docs/module-5/07-ke-hoach-kiem-thu.md` §6 (đã duyệt G4) + đợt 5F (định biên mùa / tự động, phân ca tự động – Q-M5-36..46). File này chỉ thêm cách kiểm và chỗ ghi kết quả |
| Người kiểm | HR (ca, lịch, bảng công), TBP (lịch bộ phận, xác nhận), Kế toán (bảng công, OT), Pháp chế (mục ⚖️) |
| Môi trường | Development hoặc Staging bật `Seed:DuLieuMau`. **Không chạy trên Production** |
| Tài khoản | `hr.demo`, `tbp.demo` (TBP F&B), `nvfb.demo` (DEMO02 – Nhà hàng), `nv.demo` (DEMO01 – Lễ tân), `kt.demo`. Mật khẩu `Demo@12345` |
| Dữ liệu mẫu | Ca S / C / D / G; mẫu `LT8`, `BEP-G`; kíp `NH-A`, `BAR-A`, `BEP-1`; định biên Nhà hàng; lịch tháng trước + tháng này đã công bố; lịch HC DEMO10 |
| Điều kiện bắt đầu | `02-bao-cao-kiem-thu.md` đạt; người dùng duyệt G5 / G6 đợt 5E · 5F; pháp chế trả lời Q-M5-08 / 15 / 26 |

Ghi kết quả: ✅ đạt · ❌ không đạt (mô tả lỗi) · ⏸ chưa kiểm.

| # | Hạng mục | Cách kiểm | Người kiểm | Kết quả | Ghi chú |
|---|---|---|---|---|---|
| 1 | Danh mục ca, mẫu, kíp của 3 bộ phận thật nhập được, hiển thị đúng giờ | **Ca & mẫu xoay vòng**: nhập ca thật của Lễ tân, Bếp, Buồng (gồm ca qua đêm, ca gãy); xem dải 24 h | HR | ⏸ | |
| 2 | Lịch 1 tháng thật của Lễ tân sinh từ mẫu khớp bảng Excel đang dùng | **Lịch phân ca** › Sinh theo mẫu › so từng ô với Excel | TBP FO | ⏸ | |
| 3 | Ràng buộc ⛔ / ⚠️ đúng quy định nội bộ (12 h giữa ca, nghỉ tuần, định biên, BO chỉ HC ⇄ OFF, xoay ca không gán HC) | Thử gán S sau D, 7 ngày liền, BO nhận ca S | TBP + HR | ⏸ | |
| 4 | Import 1 tháng log máy chấm công thật: ≥ 98 % ngày ghép đúng so với bảng công tay | **Chấm công › Import** | HR | ⏸ | |
| 5 | 20 ngày công mẫu (đêm, gãy, muộn, nửa ngày phép, lễ) khớp tính tay | **Chấm công** ngày, drawer chi tiết | Kế toán | ⏸ | |
| 6 | Bảng công tháng khớp bảng công Excel hiện hành (sai lệch có giải thích) | **Bảng công** › xuất Excel | Kế toán | ⏸ | |
| 7 | Xác nhận → chốt → mở khóa phù hợp lịch HR (hạn ngày 2) | Bảng công: TBP xác nhận, HR chốt, mở khóa | HR | ⏸ | |
| 8 | Mùa kinh doanh & kế hoạch công suất nhập / import được; mùa chồng ngày cùng ưu tiên bị chặn (E8060) | **Ca & mẫu › Mùa**; **Kế hoạch công suất** › tải mẫu › import | HR | ⏸ | |
| 9 | Định mức năng suất & đề xuất định biên theo mùa hợp lý so với kinh nghiệm TBP; áp dụng ghi vào ma trận định biên mùa | Tab **Định mức** (tổng tỷ lệ = 100 %); tab **Định biên** › chọn mùa › Tính đề xuất › Áp dụng | HR + TBP | ⏸ | |
| 10 | Phân ca tự động 1 tháng cho 1 bộ phận thật: không ô ⛔, ô thiếu được báo, chênh lệch ca đêm / cuối tuần giữa NV chấp nhận được | **Lịch phân ca › Phân ca tự động** › Tính đề xuất › xem bảng cân bằng › Ghi bản nháp › sửa tay › Công bố | TBP | ⏸ | Ô ✦ = do phân ca tự động |
| 11 | Pháp chế xác nhận mục ⚖️ Q-M5-08, Q-M5-15, Q-M5-26 | Đối chiếu tham số hệ thống | Pháp chế | ⏸ | Đang chặn UAT |
