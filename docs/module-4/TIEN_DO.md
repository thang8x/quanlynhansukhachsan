# Tiến độ Module 4 – Nghỉ phép, Nghỉ bù & Tăng ca

> Ký hiệu: ⬜ chưa làm · 🟨 đang làm · ✅ xong · ⛔ bị chặn · Kế hoạch: [06](06-ke-hoach-trien-khai.md)

## 1. Trạng thái giai đoạn

| Giai đoạn | Trạng thái | Ngày | Ghi chú |
|---|---|---|---|
| Phân tích nghiệp vụ (analyze/) | ✅ | 2026-12-23 | Chấp nhận theo đề xuất BA; mục High chờ pháp chế |
| PRD v0.12 §6 + đánh số lại ROADMAP | ✅ | 2026-12-23 | M4 Nghỉ & OT · M5 Ca & Chấm công · M6 Lương · M7 BH & Thuế |
| Đặc tả yêu cầu (01) | ✅ | 2026-12-23 | |
| Thiết kế nghiệp vụ (02) | ✅ | 2026-12-23 | |
| Thiết kế CSDL (03) | ✅ | 2026-12-23 | Chưa tạo migration |
| Thiết kế API (04) | ✅ | 2026-12-23 | Planned |
| Thiết kế giao diện (05) | ✅ | 2026-12-23 | |
| Kế hoạch triển khai (06) / kiểm thử (07) | ✅ | 2026-12-23 | |
| **Duyệt bộ tài liệu (G3 / G4)** | ⏳ | – | Chờ người dùng |
| Ý kiến pháp chế (Q-4C-02, 03, 04, 11, 12, 14) | ⏳ | – | Chặn UAT, không chặn code |

## 2. Task

| Đợt | Task | Trạng thái |
|---|---|---|
| 4A | B4A.1 · B4A.2 · B4A.3 · F4A.1 · F4A.2 | ⬜ ⬜ ⬜ ⬜ ⬜ |
| 4B | B4B.1 · B4B.2 · B4B.3 · B4B.4 · F4B.1 · F4B.2 | ⬜ ⬜ ⬜ ⬜ ⬜ ⬜ |
| 4C | B4C.1 · B4C.2 · B4C.3 · B4C.4 · F4C.1 · F4C.2 | ⬜ ⬜ ⬜ ⬜ ⬜ ⬜ |
| 4D | B4D.1 · B4D.2 · B4D.3 · B4D.4 · F4D.1 · F4D.2 | ⬜ ⬜ ⬜ ⬜ ⬜ ⬜ |
| 4E | B4E.1 · B4E.2 · B4E.3 · F4E.1 | ⬜ ⬜ ⬜ ⬜ |
| 4F | D4F.1 · T4F.1 · T4F.2 | ⬜ ⬜ ⬜ |

## 3. Nhật ký

| Ngày | Nội dung |
|---|---|
| 2026-12-23 | Lập báo cáo phân tích (Draft, Q-4C-01…22). Người dùng tách phần nghỉ / OT thành Module 4 riêng, chọn "tự đủ + cắm sau", chấp nhận đề xuất BA. Cập nhật PRD v0.12 (§1.4, §6, §7.2, §8 ERD, §9.2, §11.1 #27), đánh số lại ROADMAP M4–M7, lập README + 01–07 + TIEN_DO. Dừng chờ duyệt G3 / G4 |

## 4. Nợ kỹ thuật & việc phải đồng bộ

| # | Nội dung | Khi nào |
|---|---|---|
| 1 | Mã nguồn còn ghi mốc cũ: `frontend/src/config/menu.ts` (`MocTrienKhai` chưa có `'M7'`; `moc: 'M4'` của ca / chấm công ⇒ `M5`; `M5` lương ⇒ `M6`; `M6` BH / thuế ⇒ `M7`), chú thích `TODO(M4/M5/M6)` ở BE (DashboardService, KiemTraQuyetDinh, ApDungQuyetDinhService…) và thông điệp "sắp có" của khối Dashboard | F4A.2 (menu); chú thích sửa dần khi chạm file |
| 2 | Lịch quy ước dùng nhóm lao động **hiện tại** của NV cho cả khoảng ngày cũ (NV đổi nhóm giữa tháng) | Hết khi M5 có lịch thật |
| 3 | `TBPDaDuyet` trong `TrangThaiDon` không dùng ở M4 | Xem lại khi M5 thêm đổi ca |
| 4 | Giấy tờ đơn nghỉ chỉ một tệp (`DonTu.TaiLieuId`) | Mở rộng nếu HR yêu cầu |
| 5 | Tổng hợp tháng truy vấn LINQ; cân nhắc view nếu > 5 s | Sau UAT |
| 6 | Hủy QĐ thôi việc đã áp dụng không tự đảo bút toán nghỉ việc (HR điều chỉnh tay) | Theo cách M3 xử lý QĐ |

## 5. Tồn đọng Module 3 (ghi lại, không thuộc M4)
- E2E-35 (`frontend/e2e/08-phu-luc.e2e.ts`) đã viết, chưa chạy xác nhận (bị ngắt).
- Chưa chạy lại `dotnet test`, `npm test`, type-check, build sau các thay đổi cuối của M3 (lần gần nhất BE 460/460).
- TIEN_DO M3 đợt 3F và checklist UAT chưa cập nhật; danh sách điểm lệch 3F chờ duyệt.
