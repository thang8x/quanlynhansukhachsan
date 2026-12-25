# Tiến độ Module 5 – Ca xoay vòng & Chấm công

> Cập nhật: 2026-12-25 · Bộ tài liệu: [README](README.md)

## 1. Trạng thái giai đoạn

| Giai đoạn / cổng | Trạng thái | Ngày | Ghi chú |
|---|---|---|---|
| Khảo sát hiện trạng | ✅ | 2026-12-25 | Bảng, quyền, điểm cắm M4 đã xác minh (README §4) |
| G1 – Phân tích nghiệp vụ (analyze, 01) | ✅ | 2026-12-25 | Q-M5-01..27 theo đề xuất BA; Q-M5-15, Q-M5-26 chờ pháp chế trước UAT |
| G2 – Thiết kế quy trình (02) | ✅ | 2026-12-25 | |
| G3 – Thiết kế kỹ thuật (03, 04, 05) | ✅ | 2026-12-25 | |
| G4 – Kế hoạch (06, 07) | ✅ | 2026-12-25 | ROADMAP M5 đổi sang 5A–5E; PRD lên v0.14 |
| Đợt 5A – 5E (G5 / G6) | ⬜ Chưa bắt đầu | – | Chờ lệnh triển khai đợt 5A |
| G7 – Kiểm thử / G8 – Phát hành | ⬜ | – | |

## 2. Task (chi tiết: [06](06-ke-hoach-trien-khai.md))

| Đợt | Task | Trạng thái |
|---|---|---|
| 5A | B5A.1 · B5A.2 · B5A.3 · F5A.1 | NOT STARTED |
| 5B | B5B.1 · B5B.2 · B5B.3 · B5B.4 · B5B.5 · F5B.1 · F5B.2 | NOT STARTED |
| 5C | B5C.1 · B5C.2 · B5C.3 · B5C.4 · B5C.5 · B5C.6 · B5C.7 · F5C.1 · F5C.2 | NOT STARTED |
| 5D | B5D.1 · B5D.2 · B5D.3 · B5D.4 · F5D.1 | NOT STARTED |
| 5E | D5E.1 · T5E.1 · T5E.2 | NOT STARTED |

## 3. Nhật ký

| Ngày | Nội dung |
|---|---|
| 2026-12-25 | Người dùng duyệt G5 / G6 M4 đợt 4E – 4F và yêu cầu phân tích M5 (skill `business-analyze`) → kế hoạch → tài liệu chi tiết. Tạo bộ tài liệu `docs/module-5/` (analyze, 01–07, README, TIEN_DO) ở trạng thái Draft. Không sửa code / DB / migration. |
| 2026-12-25 | Người dùng chấp nhận đề xuất BA cho Q-M5-01..27, duyệt G1–G4; yêu cầu chỉ đồng bộ tài liệu, chưa code. Đổi trạng thái 01–07 / analyze / README sang Đã duyệt; ROADMAP M5 sang 5A–5E (bỏ `taoKyLuong` / `danhSachKyLuong`); PRD v0.14 (§5, §6.0, §9.2, §11.1 #29). |
| 2026-12-25 | Phân tích bổ sung chốt / đối soát / lỗi công / bổ sung nghỉ phép & tăng ca (`analyze/chot-doi-soat-cong-api-analysis.md`); người dùng duyệt Q-M5-28..35 theo đề xuất BA. Áp vào 01 (FR-CC-08, FR-OT-03, FR-BC-06), 02 (§7.3 sửa E7024 ⇒ E7021, §7.5 đối soát, §7.6 sau chốt, §12 lỗi công), 04 (query đối soát, W8042 / E8054 / W8055 / W8056, đổi API M4), 05, 06 (B5C.7, B5D.4, tổng ≈ 27 ngày), 07 (TC mới, E2E-61), README (D-M5-14, D-M5-15). Kế hoạch code đợt 5A được duyệt; chờ người dùng commit M4 trước khi bắt đầu. |

## 4. Nợ kỹ thuật & việc phải đồng bộ
- ✅ `ROADMAP.md` M5: bảng đợt 5A–5E, bỏ `taoKyLuong` / `danhSachKyLuong` (D-M5-11) – 2026-12-25.
- ✅ `PRD.md` v0.14: §5.1, §5.4–5.6, §6.0, §9.2, §11.1 #29 – 2026-12-25.
- M4: đổi DI `ILichLamViecNguon`, hook `INgayCongThayDoi`, `xacNhanGioOT` thêm `ghiChu` / W8020, `chotKyDonTu` áp điều kiện M5. Bắt buộc chạy lại toàn bộ test M4 (661) + E2E-41..50.
- Tồn đọng M4 ảnh hưởng M5: TIEN_DO M4 §5e #16 (tiêu đề h1 layout lấy `route.meta` không i18n). Các route M5 mới sẽ gặp cùng lỗi nếu chưa sửa.
