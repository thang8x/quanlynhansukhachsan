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
| Đợt 5A (G5 / G6) | ✅ | 2026-12-25 | Người dùng duyệt (gồm điểm lệch §5a) |
| Đợt 5B (G5 / G6) | ⏳ Chờ duyệt | 2026-12-26 | Code xong, build / test xanh – xem §3, §5b |
| Đợt 5C – 5E (G5 / G6) | ⬜ Chưa bắt đầu | – | |
| G7 – Kiểm thử / G8 – Phát hành | ⬜ | – | |

## 2. Task (chi tiết: [06](06-ke-hoach-trien-khai.md))

| Đợt | Task | Trạng thái |
|---|---|---|
| 5A | B5A.1 · B5A.2 · B5A.3 · F5A.1 | COMPLETED (G5 / G6 ✅ 2026-12-25) |
| 5B | B5B.1 · B5B.2 · B5B.3 · B5B.4 · B5B.5 · F5B.1 · F5B.2 | COMPLETED (chờ G5 / G6) |
| 5C | B5C.1 · B5C.2 · B5C.3 · B5C.4 · B5C.5 · B5C.6 · B5C.7 · F5C.1 · F5C.2 | NOT STARTED |
| 5D | B5D.1 · B5D.2 · B5D.3 · B5D.4 · F5D.1 | NOT STARTED |
| 5E | D5E.1 · T5E.1 · T5E.2 | NOT STARTED |

## 3. Nhật ký

| Ngày | Nội dung |
|---|---|
| 2026-12-25 | Người dùng duyệt G5 / G6 M4 đợt 4E – 4F và yêu cầu phân tích M5 (skill `business-analyze`) → kế hoạch → tài liệu chi tiết. Tạo bộ tài liệu `docs/module-5/` (analyze, 01–07, README, TIEN_DO) ở trạng thái Draft. Không sửa code / DB / migration. |
| 2026-12-25 | Người dùng chấp nhận đề xuất BA cho Q-M5-01..27, duyệt G1–G4; yêu cầu chỉ đồng bộ tài liệu, chưa code. Đổi trạng thái 01–07 / analyze / README sang Đã duyệt; ROADMAP M5 sang 5A–5E (bỏ `taoKyLuong` / `danhSachKyLuong`); PRD v0.14 (§5, §6.0, §9.2, §11.1 #29). |
| 2026-12-25 | Phân tích bổ sung chốt / đối soát / lỗi công / bổ sung nghỉ phép & tăng ca (`analyze/chot-doi-soat-cong-api-analysis.md`); người dùng duyệt Q-M5-28..35 theo đề xuất BA. Áp vào 01 (FR-CC-08, FR-OT-03, FR-BC-06), 02 (§7.3 sửa E7024 ⇒ E7021, §7.5 đối soát, §7.6 sau chốt, §12 lỗi công), 04 (query đối soát, W8042 / E8054 / W8055 / W8056, đổi API M4), 05, 06 (B5C.7, B5D.4, tổng ≈ 27 ngày), 07 (TC mới, E2E-61), README (D-M5-14, D-M5-15). Kế hoạch code đợt 5A được duyệt; chờ người dùng commit M4 trước khi bắt đầu. |
| 2026-12-25 | **Đợt 5A** (sau commit `3fc56b7`): migration add-only `MoRongCaChamCong` (cột M5 03 §3.3–3.10, index, CHECK mở rộng, seed ca HC / OFF, 14 tham số Id 38–51) – đã áp `HotelHR_Dev`, xuất `database/schema.sql` + `init_schema.sql`; `GioCa` (hàm thuần); `CaService`, `MauXoayVongService`, `KipService`, `DinhBienService` + `PhamViCaLich`; GraphQL 7 query / 9 mutation (04 §2.1, §3), `schema.graphql`; FE trang Ca & mẫu xoay vòng (4 tab, dải 24h, form ca, trình soạn mẫu, form kíp, ma trận định biên), i18n vi / en / fr, menu `ca-lich.ca` sẵn sàng. Test: BE 700/700 (+39), FE vitest 218/218 (+21), vue-tsc sạch, vite build OK. |
| 2026-12-26 | **Đợt 5B**: hàm thuần `SinhLich`, `RangBuocLich` (RB-01..11) + `NapRangBuocLich`; `LichLamViecTruyVanService` (lưới, kiểm ràng buộc, lịch của tôi), `LichLamViecService` (xem trước / sinh theo mẫu, phân ca theo lô, công bố), `LichHanhChinhService` + job `CaChamCongHangNgayJob` bước 1; **`ILichLamViecNguon` ⇒ `LichPhanCaNguon`** (M4 không hồi quy); đơn đổi / nhường ca `DoiCaService` + `DoiCaTruyVanService`, gộp vào `donCuaToi` / `donChoDuyet` / hàng chờ Dashboard. GraphQL 7 query / 10 mutation. FE: lưới lịch NV × ngày (bản nháp, bàn phím, bảng gán ca, hàng định biên), hộp thoại sinh lịch / công bố, Lịch của tôi, form đổi ca, tab Đổi ca (hộp duyệt, Đơn của tôi), menu `ca-lich.lich`, `ca-nhan.lich` sẵn sàng. Test: BE 743/743 (+43), FE vitest 224/224 (+6), vue-tsc sạch, vite build OK, smoke Playwright tạm (HR gán – lưu – công bố ⇒ NV thấy ca) đạt rồi xóa. |

## 4. Nợ kỹ thuật & việc phải đồng bộ
- ✅ `ROADMAP.md` M5: bảng đợt 5A–5E, bỏ `taoKyLuong` / `danhSachKyLuong` (D-M5-11) – 2026-12-25.
- ✅ `PRD.md` v0.14: §5.1, §5.4–5.6, §6.0, §9.2, §11.1 #29 – 2026-12-25.
- M4: đổi DI `ILichLamViecNguon`, hook `INgayCongThayDoi`, `xacNhanGioOT` thêm `ghiChu` / W8020, `chotKyDonTu` áp điều kiện M5. Bắt buộc chạy lại toàn bộ test M4 (661) + E2E-41..50.
- Tồn đọng M4 ảnh hưởng M5: TIEN_DO M4 §5e #16 (tiêu đề h1 layout lấy `route.meta` không i18n). Các route M5 mới sẽ gặp cùng lỗi nếu chưa sửa.

## 5a. Điểm lệch so với 03 / 04 / 05 ở đợt 5A (đã duyệt G5 / G6 ngày 2026-12-25)

| # | Tài liệu | Thiết kế | Triển khai | Lý do |
|---|---|---|---|---|
| 1 | 04 §1 | `NgayMau { ngayThu, ca: Ca! }`; `DinhBien.ca: Ca!` | `ca` là `CaTomTat` (id, ma, ten, laCaNghi, mauHienThi) | Trình soạn mẫu / định biên chỉ cần mã, màu; tránh nạp đoạn giờ cho mọi ô |
| 2 | 04 §1 | `Kip.nhanVien`, `boPhan: BoPhanTomTat` | `Kip` phẳng: `boPhanId`, `tenBoPhan`, `maMau`, `tenMau`, `soNgayChuKy`, `nhanVien: [NhanVienTomTat]`; tương tự `Ca.boPhanId / tenBoPhan` | Khớp khuôn DTO phẳng M4 |
| 3 | 04 §3 | Input lồng `doanGio: [{gioBatDau, gioKetThuc}]`… | GraphQL đặt tên `DoanGioInput`, `NgayMauInput`, `DongDinhBienInput` (bỏ hậu tố `Lenh` theo naming convention) | Quy ước HotChocolate dự án |
| 4 | 04 §8 | – | Thêm mã FE **E8028** (mã ca / mẫu / kíp sai định dạng), **E8029** (chu kỳ 1–56 ngày) – chỉ kiểm phía client; BE trả `DU_LIEU_KHONG_HOP_LE` | Phản hồi tại ô nhập |
| 5 | 02 §2 | E8003 (> 24h) | Với ≤ 2 đoạn, mọi ca > 24h đều chồng trên vòng 24h ⇒ trả **E8002**; E8003 giữ làm chốt phòng thủ | Hệ quả toán học, ghi trong `GioCaTests` |
| 6 | 03 §3.1 / 05 | Ngừng ca đang dùng ⇒ E8009 | Thêm: ca có mã = `LICH_HC_MA_CA` (HC) không ngừng được | Job lịch hành chính phụ thuộc ca HC |
| 7 | 02 §3.3 / chung | Kiểm `rowVersion` khi sửa | Sửa chỉ đoạn giờ / chi tiết mẫu vẫn đánh dấu gốc đã sửa để kiểm `rowVersion` | Tránh ghi đè lặng lẽ khi chỉ bảng con đổi |
| 8 | 05 §2 | Route có tiêu đề layout | Route M5 đặt `anTieuDe` – trang tự vẽ tiêu đề đã dịch | Né tồn đọng M4 §5e #16 (tiêu đề cứng, trùng) |
| 9 | FE chung | `thongDiepTheoMa` không truyền `chiTiet` | Truyền `{ chiTiet }` cho mọi mã (E8007 hiện mã NV) | Không ảnh hưởng thông báo cũ (tham số thừa bị bỏ qua) |
| 10 | 07 / test M4 | – | `MoHinhNghiPhepTests` chỉ xét tham số Id 13–37 (M4) | Test cũ đếm "Id ≥ 13" nên lệch khi M5 thêm Id 38–51 – không phải hồi quy |
| 11 | 05 §3.4 | Chọn bộ phận theo phạm vi | TBP: lọc bộ phận theo **tên** bộ phận trên hồ sơ (`toi.tenBoPhan`) vì `toi` chưa trả `boPhanId` | BE vẫn kiểm phạm vi thật; nợ kỹ thuật: thêm `boPhanId` vào `toi` |

## 5b. Điểm lệch so với 02 / 04 / 05 ở đợt 5B (chờ duyệt G5 / G6)

| # | Tài liệu | Thiết kế | Triển khai | Lý do |
|---|---|---|---|---|
| 1 | 04 §2.2 | `lichLamViecBoPhan` paging theo NV (50) | Trả toàn bộ NV của bộ phận trong khoảng (lọc kíp / tìm kiếm) | Bộ phận khách sạn ≤ 100 NV; lưới cần đủ hàng để tính định biên |
| 2 | 04 §4 | `phanCaNhanVien` ô có `rowVersion`; `loi` là mã BE | Không kiểm `rowVersion` từng ô (ghi đè theo ô); `KetQuaOLich.loi` là **mã thông báo** (E8011, E7026, E8030…) | Kết quả theo ô dịch thẳng ở FE |
| 3 | 02 §3.4 | Kiểm từng ô với dòng d ± 1 hiện có | Kiểm trên lịch **đã chồng cả lô**; cặp ô vi phạm nhau trong cùng lô bị chặn cả hai | Giống cách công bố kiểm và lưới tô đỏ |
| 4 | 04 §4 | `congBoLich` trả `loi` Q8001 + `canhBao` | Lỗi nghiệp vụ `LICH_CON_CANH_BAO` (→ Q8001), `chiTiet` = mã W; gửi lại với `xacNhanCanhBao = true` | Theo khuôn payload `{ ketQua, loi }` |
| 5 | 02 §3.5 RB-08 | Giờ chuẩn ca + OT đã duyệt vượt trần tháng / năm | Tổng giờ phân đoạn OT (chờ duyệt + đã duyệt) trong tháng ≥ `OT_TRAN_THANG` ⇒ W8037; chưa xét trần năm | Trần OT không tính giờ chuẩn của ca; trần năm để 5D (bảng công) |
| 6 | 02 §3.5 | RB-06 / 07 / 08 gắn từng ô | Báo **một lần** / NV (RB-06), / NV / tuần ISO (RB-07), / NV / tháng (RB-07 tháng, RB-08) | Tránh tô kín cả hàng |
| 7 | 02 §3.5 RB-10 | Kiểm mọi ô | Chỉ kiểm ô thay đổi (ô kỳ đã chốt hiển thị mờ, không sửa được) | Ô đã khóa không cần cảnh báo |
| 8 | 05 §3.5 | Menu chọn ca nổi khi bấm ô / Enter | **Bảng gán ca** cố định trên lưới + gõ mã ca bằng bàn phím; chưa có hoàn tác từng bước (có "Bỏ thay đổi") | Đơn giản, dễ tiếp cận bằng bàn phím |
| 9 | 04 §2.2 | – | Thêm query **`ungVienDoiCa(lichLamViecId)`** (đồng nghiệp cùng bộ phận + ca đã công bố 31 ngày tới) | NV không có quyền xem danh sách NV để chọn người nhận |
| 10 | 04 §1 | `OLich.ca: Ca` | `OLich` có `caId` + **`maCa`, `mauCa`, `gioCa`** (ô của "Lịch của tôi") | NV không có `CA.XEM` để tra danh mục ca |
| 11 | 04 §1 | `ThaoTacDon` thêm `dongYNhanCa`, `tuChoiNhanCa` | Không đổi `ThaoTacDon` (M4); `DonDoiCa` có `choNguoiNhan`, `nguoiNhanXuLy` | Không chạm hợp đồng M4 |
| 12 | 02 §5 | Khác ngày: hoán đổi `NhanVienId` | Hoán đổi **ca của hai người trên cả hai ngày**; ô không có thì dùng ca nghỉ dùng chung | Giữ UQ NV + ngày, cùng kết quả nghiệp vụ |
| 13 | 02 §3.4 / §5 | Gọi tính lại ngày công | Chưa gọi (engine ngày công ở 5C) | Phụ thuộc 5C |
| 14 | 04 §8 | – | Thêm mã FE **N8017** (đã từ chối đổi ca), **N8018** (đã hủy đề nghị) | Thông báo kết quả thao tác |
| 15 | 02 §10 | Job chạy đúng ngày 20 | Chạy mỗi ngày **từ ngày 20 đến cuối tháng** (bù khi lỡ lịch); không ghi đè ⇒ an toàn | Chống bỏ sót khi server tắt đúng ngày 20 |
| 16 | 05 §3.6 | Dùng `WinCalendar` | Lưới tháng riêng (`tuanCuaThang`) | `WinCalendar` là bộ chọn ngày, không hiển thị nội dung ô |
| 17 | M4 | – | Sửa M4: `DonNghiTruyVanService` gộp loại `DOI_CA`; `HangChoDonNghi` / `DashboardService` thêm hàng chờ đổi ca; DI `ILichLamViecNguon` | Theo D-M5-02 / D-M5-07 – toàn bộ test M4 vẫn xanh |
