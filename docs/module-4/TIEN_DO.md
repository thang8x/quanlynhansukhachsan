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
| **Duyệt bộ tài liệu (G3 / G4)** | ✅ | 2026-12-24 | Người dùng: "đồng ý, triển khai đợt 4A" |
| **Đợt 4A – kiểm tra G5 / G6** | ⏳ | – | Code + test xong, chờ người dùng xem (xem §5) |
| Ý kiến pháp chế (Q-4C-02, 03, 04, 11, 12, 14) | ⏳ | – | Chặn UAT, không chặn code |

## 2. Task

| Đợt | Task | Trạng thái |
|---|---|---|
| 4A | B4A.1 · B4A.2 · B4A.3 · F4A.1 · F4A.2 | ✅ ✅ ✅ ✅ ✅ (chờ G5 / G6) |
| 4B | B4B.1 · B4B.2 · B4B.3 · B4B.4 · F4B.1 · F4B.2 | ⬜ ⬜ ⬜ ⬜ ⬜ ⬜ |
| 4C | B4C.1 · B4C.2 · B4C.3 · B4C.4 · B4C.5 · F4C.1 · F4C.2 · F4C.3 | ⬜ ⬜ ⬜ ⬜ ⬜ ⬜ ⬜ ⬜ |
| 4D | B4D.1 · B4D.2 · B4D.3 · B4D.4 · F4D.1 · F4D.2 | ⬜ ⬜ ⬜ ⬜ ⬜ ⬜ |
| 4E | B4E.1 · B4E.2 · B4E.3 · F4E.1 | ⬜ ⬜ ⬜ ⬜ |
| 4F | D4F.1 · T4F.1 · T4F.2 | ⬜ ⬜ ⬜ |

## 3. Nhật ký

| Ngày | Nội dung |
|---|---|
| 2026-12-23 | Lập báo cáo phân tích (Draft, Q-4C-01…22). Người dùng tách phần nghỉ / OT thành Module 4 riêng, chọn "tự đủ + cắm sau", chấp nhận đề xuất BA. Cập nhật PRD v0.12 (§1.4, §6, §7.2, §8 ERD, §9.2, §11.1 #27), đánh số lại ROADMAP M4–M7, lập README + 01–07 + TIEN_DO. Dừng chờ duyệt G3 / G4 |
| 2026-12-24 | Theo yêu cầu người dùng: thêm màn **Lịch nghỉ phép** (Gantt / danh sách) và đổi thời gian đơn chưa duyệt trên thẻ – 05 §3.11, FR-NP-11/12, BR-DN-14, `lichNghiPhep`, `doiThoiGianDonNghi`, task B4C.5 / F4C.3, TC-DN-20…25, E2E-49; PRD §6.3, §9.2 |
| 2026-12-24 | **Triển khai đợt 4A.** BE: enum + `LoaiNghiPhep`, `NgayNghiTuanKhaiBao`, cột `NgayLe.Loai`, `ChucDanh.SoNgayPhepNamCoBan`, `NhanVien.SoNgayPhepNamRieng`; seed 13 loại nghỉ, quyền `PHEP.QUAN_LY` (52), 25 tham số; migration `ThemNenTangNghiPhep` (chỉ thêm, đã áp dụng HotelHR_Dev); `ILichLamViecNguon` (lịch quy ước); 4 service + 4 query + 9 mutation; `schema.graphql`, `database/schema.sql`, `init_schema.sql`. FE: màn Cấu hình nghỉ phép (3 tab) + 2 trang form, Lịch nghỉ tuần, `WinTimePicker`, i18n vi/en/fr, menu + mốc M4–M7. Kiểm tra: `dotnet build` 0 cảnh báo · `dotnet test` **511/511** · `vitest` **156/156** · `vite build` đạt · `vue-tsc -b` còn 1 lỗi có sẵn ở `e2e/07-mau-truong-la.e2e.ts` (M3) |

## 4. Nợ kỹ thuật & việc phải đồng bộ

| # | Nội dung | Khi nào |
|---|---|---|
| 1 | Mã nguồn còn ghi mốc cũ: `frontend/src/config/menu.ts` (`MocTrienKhai` chưa có `'M7'`; `moc: 'M4'` của ca / chấm công ⇒ `M5`; `M5` lương ⇒ `M6`; `M6` BH / thuế ⇒ `M7`), chú thích `TODO(M4/M5/M6)` ở BE (DashboardService, KiemTraQuyetDinh, ApDungQuyetDinhService…) và thông điệp "sắp có" của khối Dashboard | **Menu + `TEN_MOC` đã sửa ở 4A**; chú thích BE và thông điệp Dashboard sửa dần khi chạm file |
| 2 | Lịch quy ước dùng nhóm lao động **hiện tại** của NV cho cả khoảng ngày cũ (NV đổi nhóm giữa tháng) | Hết khi M5 có lịch thật |
| 3 | `TBPDaDuyet` trong `TrangThaiDon` không dùng ở M4 | Xem lại khi M5 thêm đổi ca |
| 4 | Giấy tờ đơn nghỉ chỉ một tệp (`DonTu.TaiLieuId`) | Mở rộng nếu HR yêu cầu |
| 5 | Tổng hợp tháng truy vấn LINQ; cân nhắc view nếu > 5 s | Sau UAT |
| 6 | Hủy QĐ thôi việc đã áp dụng không tự đảo bút toán nghỉ việc (HR điều chỉnh tay) | Theo cách M3 xử lý QĐ |

## 5. Điểm lệch so với 03 / 04 / 05 ở đợt 4A (chờ người dùng duyệt ở G5 / G6)

| # | Điểm lệch | Lý do |
|---|---|---|
| 1 | Migration không seed `NgayLe`; HR tự nhập, dữ liệu mẫu ở 4F | Ngày nghỉ bù / lễ âm lịch đổi theo năm |
| 2 | Thêm query `danhSachDinhMucPhep`; `capNhatDinhMucPhepNhanVien` trả `DinhMucPhepNhanVien` | Tab định mức cần đọc danh sách chức danh |
| 3 | `LoaiNghiPhep.daSuDung` luôn `false` đến 4C | Chưa có đơn nghỉ |
| 4 | E7025 hoãn sang 4D | Thuộc phần OT |
| 5 | Mã kiểm tra phía client mới: E7027 (định dạng mã), E7028 (đơn vị giờ), N7021 (đã xóa ngày lễ) | Chưa có trong 04 / 05 |
| 6 | Quy tắc chặt hơn: quỹ trừ phải khớp nhóm nghỉ; đơn vị "Giờ" chỉ khi trừ quỹ nghỉ bù | Tránh cấu hình vô nghĩa |
| 7 | Thêm `IThamSoService.LaySoThapPhanAsync` | Đọc `OT_GIO_CHUAN_NGAY` |
| 8 | `xoaNgayLe` trả `Int` (id) | Theo khuôn mutation xóa hiện có |
| 9 | `WinTimePicker` dựng trên `WinComboBox` (bước 15 phút) thay vì `type="time"` của rules/ui-design | 05 yêu cầu WinTimePicker; chưa dùng ở 4A |
| 10 | Test M3 `MoHinhHopDongTests` thu hẹp khoảng quyền về 49–51 | Quyền 52 mới làm lệch phép đếm mở |
| 11 | Lịch nghỉ tuần: bộ lọc bộ phận lấy từ `cayBoPhan` (cần `TO_CHUC.XEM`); thay đổi chưa lưu giữ khi đổi tuần / bộ phận, lưu mỗi NV một lệnh | Không cần query mới |

## 6. Tồn đọng Module 3 (ghi lại, không thuộc M4)
- `vue-tsc -b` (bước đầu của `npm run build`) lỗi TS2339 `navigator.clipboard` ở `frontend/e2e/07-mau-truong-la.e2e.ts:34` – có từ commit `m3`, chưa sửa vì ngoài phạm vi 4A.
- E2E-35 (`frontend/e2e/08-phu-luc.e2e.ts`) đã viết, chưa chạy xác nhận (bị ngắt).
- Chưa chạy lại `dotnet test`, `npm test`, type-check, build sau các thay đổi cuối của M3 (lần gần nhất BE 460/460). → 2026-12-24 đã chạy lại cùng đợt 4A: BE 511/511, FE vitest 156/156.
- TIEN_DO M3 đợt 3F và checklist UAT chưa cập nhật; danh sách điểm lệch 3F chờ duyệt.
