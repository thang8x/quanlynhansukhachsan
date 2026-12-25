# Checklist UAT – Module 4 (Nghỉ phép, Nghỉ bù & Tăng ca) – T4F.2

| Thuộc tính | Giá trị |
|---|---|
| Nguồn | `docs/module-4/07-ke-hoach-kiem-thu.md` §6 (đã duyệt G3 / G4). File này chỉ thêm cách kiểm và chỗ ghi kết quả, không đổi nội dung |
| Người kiểm | HR (nghiệp vụ nghỉ / OT), Kế toán (quy đổi tiền, OT, tổng hợp tháng), Pháp chế (mục ⚖️) |
| Môi trường | Bản Development hoặc Staging có bật `Seed:DuLieuMau`. **Không chạy trên Production** |
| Tài khoản | `hr.demo`, `gm.demo`, `tbp.demo` (TBP F&B), `nv.demo` (DEMO01 – Lễ tân), `nvfb.demo` (DEMO02 – Nhà hàng F&B). Mật khẩu `Demo@12345` |
| Dữ liệu mẫu | 10 NV `DEMO01..10`; ngày lễ năm nay và năm sau; phép đầu kỳ 12 ngày + tồn năm trước 3 ngày; kỳ lương tháng trước và tháng này (Mở); kỳ phép năm trước "Đã chốt năm"; khai báo nghỉ tuần cho DEMO03; trong tháng trước có 1 đơn phép, 1 phiếu OT trả tiền, 1 phiếu OT nghỉ bù |
| Điều kiện bắt đầu | Báo cáo kiểm thử `02-bao-cao-kiem-thu.md` đạt; người dùng đã duyệt G5 / G6 đợt 4E – 4F |

Ghi kết quả: ✅ đạt · ❌ không đạt (ghi mô tả lỗi) · ⏸ chưa kiểm.

| # | Hạng mục (07 §6) | Cách kiểm | Người kiểm | Kết quả | Ghi chú |
|---|---|---|---|---|---|
| 1 | Danh mục loại nghỉ, giới hạn và ngày lễ năm tới khớp chính sách công ty và thông báo nhà nước | Mở **Đơn từ › Cấu hình nghỉ phép**, xem tab Loại nghỉ và Ngày lễ. Đối chiếu Tết, Giỗ Tổ và ngày nghỉ bù năm sau với thông báo chính thức (dữ liệu mẫu lấy theo lịch âm, cần HR xác nhận) | HR | ⏸ | |
| 2 | Số dư phép của 10 NV mẫu khớp bảng tính hiện hành, gồm NV năm đầu và NV tròn 5 năm | Mở **Số dư nghỉ**, xuất từng NV; so với bảng tính HR. Xem sổ bút toán để truy vết | HR | ⏸ | |
| 3 | Phép tồn: NV được báo trước (W7005); sau hạn không dùng được; chốt năm / chốt tồn và số ngày quy đổi tiền của 10 NV mẫu khớp bảng tính; Kế toán xác nhận đơn giá, thuế và BH (Q-KP-01, Q-KP-02) | Dùng `nvfb.demo` gửi đơn trong tháng 1–3 ⇒ có cảnh báo phép tồn. Dùng `hr.demo` vào **Cấu hình › Kỳ phép** ⇒ Chốt tồn năm trước ⇒ so số ngày quy đổi | HR + Kế toán | ⏸ | |
| 4 | Phân đoạn OT của 8 tình huống mẫu và 1 tháng dữ liệu thật khớp tính tay của Kế toán | Lập phiếu theo 8 tình huống ở 02 §9.5 (4,5L · 8L · 4L · 6,6L · 17,4L · 23,4L · 24L · chặn) và xem bảng phân đoạn trong chi tiết phiếu. Sau đó nhập 1 tháng thật | Kế toán | ⏸ | |
| 5 | Trần OT: phiếu vượt bị chặn; từ 80% chuyển GM | Lập phiếu vượt trần ngày, tháng và năm ⇒ bị chặn E7013–E7015. Phiếu đạt ngưỡng ⇒ có cảnh báo W7001 và trạng thái chờ GM duyệt | HR | ⏸ | |
| 6 | Nghỉ bù: cộng, dùng và hết hạn đúng; phần chênh hiện trong tổng hợp | Lập phiếu nghỉ bù ⇒ duyệt ⇒ xác nhận giờ ⇒ quỹ tăng. NV gửi đơn nghỉ bù ⇒ quỹ giảm. Xem bảng "Nguồn giờ nghỉ bù" (hạn dùng, sắp hết hạn) trong **Đơn của tôi › Số dư**. Hết hạn ⇒ job chuyển tiền và hiện trong **Chốt kỳ & tổng hợp** | HR + Kế toán | ⏸ | |
| 7 | QĐ thôi việc: số ngày phép và giờ bù được thanh toán đúng | Lập và áp dụng QĐ thôi việc cho 1 NV mẫu. Kiểm tra: phép tính theo tỷ lệ, giờ bù còn lại chuyển tiền, đơn / phiếu sau ngày nghỉ bị hủy | HR + Kế toán | ⏸ | |
| 8 | Tổng hợp tháng xuất Excel dùng được cho Kế toán | Vào **Chốt kỳ & tổng hợp** tháng trước ⇒ Xuất Excel. Tiêu đề cột hiện là tiếng Việt cố định (TIEN_DO §5e #11) | Kế toán | ⏸ | |
| 9 | Pháp chế đã xác nhận các mục ⚖️ (Q-4C-02, 03, 04, 11, 12, 14) hoặc đã đổi tham số theo ý kiến | Đối chiếu tham số trong **Tham số hệ thống** với văn bản pháp chế | Pháp chế | ⏸ | Đang chặn UAT (TIEN_DO §1) |

## Lưu ý khi kiểm

- Tiêu đề trang ở đầu vùng nội dung và menu bên trái chưa đổi theo ngôn ngữ en / fr. Một số trang M4 hiện **hai tiêu đề**. Lỗi này có từ trước, đang chờ quyết định (TIEN_DO §5e #16).
- Dòng "Sẽ cộng X giờ nghỉ bù" trên phiếu OT giả định hệ số quy đổi nghỉ bù = 1. Nếu đổi tham số `NGHI_BU_HE_SO_QUY_DOI`, cần kiểm lại dòng này (TIEN_DO §5e #15).

## Ký xác nhận

| Vai trò | Họ tên | Ngày | Kết luận |
|---|---|---|---|
| HR | | | |
| Kế toán | | | |
| Pháp chế | | | |
