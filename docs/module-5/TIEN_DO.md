# Tiến độ Module 5 – Ca xoay vòng & Chấm công

> Cập nhật: 2026-12-26 · Bộ tài liệu: [README](README.md)

## 1. Trạng thái giai đoạn

| Giai đoạn / cổng | Trạng thái | Ngày | Ghi chú |
|---|---|---|---|
| Khảo sát hiện trạng | ✅ | 2026-12-25 | Bảng, quyền, điểm cắm M4 đã xác minh (README §4) |
| G1 – Phân tích nghiệp vụ (analyze, 01) | ✅ | 2026-12-25 | Q-M5-01..27 theo đề xuất BA; Q-M5-15, Q-M5-26 chờ pháp chế trước UAT |
| G2 – Thiết kế quy trình (02) | ✅ | 2026-12-25 | |
| G3 – Thiết kế kỹ thuật (03, 04, 05) | ✅ | 2026-12-25 | |
| G4 – Kế hoạch (06, 07) | ✅ | 2026-12-25 | ROADMAP M5 đổi sang 5A–5E; PRD lên v0.14 |
| Đợt 5A (G5 / G6) | ✅ | 2026-12-25 | Người dùng duyệt (gồm điểm lệch §5a) |
| Đợt 5B (G5 / G6) | ✅ | 2026-12-26 | Người dùng duyệt (gồm điểm lệch §5b) |
| Đợt 5C (G5 / G6) | ⏳ Chờ duyệt | 2026-12-26 | Code xong; điểm lệch §5c chờ duyệt |
| Đợt 5D – 5E (G5 / G6) | ⬜ Chưa bắt đầu | – | |
| G7 – Kiểm thử / G8 – Phát hành | ⬜ | – | |

## 2. Task (chi tiết: [06](06-ke-hoach-trien-khai.md))

| Đợt | Task | Trạng thái |
|---|---|---|
| 5A | B5A.1 · B5A.2 · B5A.3 · F5A.1 | COMPLETED (G5 / G6 ✅ 2026-12-25) |
| 5B | B5B.1 · B5B.2 · B5B.3 · B5B.4 · B5B.5 · F5B.1 · F5B.2 | COMPLETED (G5 / G6 ✅ 2026-12-26) |
| 5C | B5C.1 · B5C.2 · B5C.3 · B5C.4 · B5C.5 · B5C.6 · B5C.7 · F5C.1 · F5C.2 | COMPLETED – chờ G5 / G6 (E2E chính thức ở 5E) |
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
| 2026-12-26 | Sửa lỗi (chế độ D): mở Lịch phân ca làm VS dừng ở `TaskCanceledException` – nguyên nhân: `DanhSachCa` / `DanhSachKip` gửi trước với `boPhanId = null` rồi bị Apollo hủy khi bộ phận mặc định được chọn (tái hiện bằng Playwright: `ERR_ABORTED`). Sửa: tùy chọn `canBoPhan` trong `useDanhSachCa` / `useKip` (lưới lịch, tab Định biên), ô tìm kiếm lưới trễ 300 ms (`useGiaTriTre`). Vitest 226/226, vue-tsc sạch. Người dùng duyệt G5 / G6 đợt 5B, bắt đầu 5C. |
| 2026-12-26 | **Đợt 5C**: import Excel (`ImportChamCongService`, `KiemTraDongChamCong` L01–L07, lịch sử import); engine thuần `TinhNgayCong` + `NapNgayCong` / `NgayCongService` (tính lại theo sự kiện qua `INgayCongThayDoi` từ duyệt đơn nghỉ, ngày lễ, phiếu OT, phân ca / công bố, đổi ca, lịch HC, sửa ca + job đêm bước 2); `ChamCongService` (nhập tay, tính lại ≤ 31 ngày), `ChamCongTruyVanService` (bảng ngày, chi tiết, công của tôi); giải trình `GiaiTrinhService` / `GiaiTrinhTruyVanService` gộp vào `donCuaToi` / `donChoDuyet` / hàng chờ Dashboard; `GioThucTeNguon` + `goiYGioOT`, `xacNhanGioOT` thêm `ghiChu` (E8022, W8020 / W8021). Đổi M4 (B5C.7): W8042 (đơn nghỉ trùng ngày có log đủ), tự hủy giải trình chờ khi duyệt đơn nghỉ, HR lập phiếu OT quá hạn bắt buộc lý do + W8056. GraphQL 8 query / 7 mutation. FE: Bảng chấm công ngày (chip trạng thái, drawer chi tiết, nhập tay, tính lại), trang Import, Công của tôi, form giải trình, tab Giải trình (hộp duyệt, Đơn của tôi), gợi ý giờ quét trong hộp xác nhận giờ OT; menu `cham-cong.ngay`, `ca-nhan.cham-cong` sẵn sàng. Test: BE 825/825 (+82), FE vitest 232/232 (+6), vue-tsc (app) sạch, vite build OK. Chưa chạy smoke Playwright. |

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

## 5b. Điểm lệch so với 02 / 04 / 05 ở đợt 5B (đã duyệt G5 / G6 2026-12-26)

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

> §5b #13 đã xử lý ở 5C: phân ca, công bố, đổi ca, lịch HC gọi `INgayCongThayDoi` để tính lại ngày công.

## 5c. Điểm lệch so với 02 / 03 / 04 / 05 ở đợt 5C (chờ duyệt G5 / G6)

| # | Tài liệu | Thiết kế | Triển khai | Lý do |
|---|---|---|---|---|
| 1 | 03 / 04 §5 | Đọc / ghi Excel bằng OpenXml, tệp mẫu có sheet "Hướng dẫn" | Đọc `.xlsx` bằng bộ đọc tối giản `XlsxDocDonGian` (ZIP + XML); tệp mẫu chỉ có sheet dữ liệu, hướng dẫn hiển thị trên trang Import | Không thêm package mới |
| 2 | 02 §6 | Nghỉ giữa ca theo cấu hình đoạn nghỉ | Nghỉ không tính công của ca một đoạn giả định nằm **giữa ca** khi trừ giờ làm | Ca chưa lưu giờ bắt đầu nghỉ |
| 3 | 04 §1 | `NgayCong.nhanVien: NhanVien`, `ca: Ca`, `giaiTrinh: DonGiaiTrinh` | `NgayCong` phẳng (`nhanVienId`, `maNhanVien`, `hoTen`, `caId`, `maCa`, `mauCa`, `gioCa`); `giaiTrinh` là tóm tắt (id, trạng thái, giờ đề nghị, lý do) | Khuôn DTO phẳng như 5A / 5B; NV không có `CA.XEM` |
| 4 | 04 §2.3 | `bangChamCongNgay`, `danhSachLichSuImport` phân trang cursor | Trả toàn bộ dòng (một ngày × bộ phận; lịch sử theo khoảng ngày, FE lấy 30 ngày) | Quy mô bộ phận ≤ 100 NV |
| 5 | 04 §2.3 | `congCuaToi.tong` đầy đủ chỉ tiêu | Tổng: công, công nghỉ, phút muộn / sớm, số ngày thiếu chấm / vắng, giờ OT công nhận / phát sinh | Đủ cho màn hình; chỉ tiêu khác thuộc bảng công 5D |
| 6 | 02 §7 | Hủy xác nhận bảng công khi tính lại | Chưa làm – chuyển sang 5D (bảng công chưa có) | Phụ thuộc 5D |
| 7 | 05 §3.7 | Danh sách "đang trong ca" | Chỉ hiện **số người** đang trong ca (`soDangTrongCa`) | Ngày công chưa tính cho ca chưa kết thúc |
| 8 | 02 §10 | Job đêm bước 2 tính lại ngày hôm qua | Chạy mỗi ngày cho ngày hôm qua; `tinhLaiNgayCong` giới hạn 31 ngày trả **E8010** (dùng lại mã khoảng ngày) | Không thêm mã mới |
| 9 | 02 §6 | OT công nhận | Chỉ phiếu OT **đã xác nhận giờ** mới cộng vào `GioOTCongNhan` | Giờ chưa xác nhận chưa chắc chắn |
| 10 | 04 §5 | `guiGiaiTrinhChamCong` có `taiLieu` đính kèm | Chưa có đính kèm | Giảm phạm vi; thêm khi có yêu cầu |
| 11 | 02 §12 / 04 | W8042 khi đơn nghỉ trùng ngày có log đủ | Kiểm ở xem trước / gửi **chỉ với đơn hồi tố** (từ ngày < hôm nay) và khi duyệt; dựa trên giờ vào / ra của `NgayCong` | Đơn tương lai chưa có log |
| 12 | 02 §8 | Duyệt giải trình thêm log | Duyệt **thay thế** log nguồn Giải trình cũ cùng NV + ngày rồi tính lại d − 1 … d + 1 | Tránh log giải trình chồng nhau |
| 13 | 04 §8 | Mã N riêng cho duyệt / từ chối / hủy giải trình | Dùng lại **N7002 / N7004 / N7005** của M4 | Không tự đặt mã ngoài tài liệu |
| 14 | 05 §3.8 | Lịch sử import dùng `WinCursorPager` | Bảng 30 ngày gần nhất, bấm dòng xem lại dòng lỗi; báo cáo lỗi CSV tạo phía trình duyệt | Theo #4 |
| 15 | 05 §3.7 | Nút Tính lại cho người có quyền chấm công | Hiện theo `CHAM_CONG.SUA` (khớp policy BE); nút Import theo `CHAM_CONG.IMPORT` | Khớp quyền backend |
