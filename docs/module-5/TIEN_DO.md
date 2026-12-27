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
| Đợt 5C (G5 / G6) | ✅ | 2026-12-26 | Người dùng chấp nhận khi yêu cầu triển khai 5D (gồm điểm lệch §5c) |
| Sửa BO / HC – B5X.1 · F5X.1 (G5 / G6) | ✅ | 2026-12-26 | Người dùng duyệt |
| Đợt 5D (G5 / G6) | ✅ | 2026-12-26 | Người dùng duyệt (gồm điểm lệch §5d) |
| Đợt 5F (G5 / G6) | ✅ | 2026-12-27 | Người dùng duyệt (gồm điểm lệch §5f) |
| Đợt 5E (G5 / G6) | ✅ | 2026-12-27 | Một phần (ghi chú §5e, báo cáo `docs/tests/module-5/ca-cham-cong/`) |
| G7 – Kiểm thử / G8 – Phát hành | ⬜ | – | |

## 2. Task (chi tiết: [06](06-ke-hoach-trien-khai.md))

| Đợt | Task | Trạng thái |
|---|---|---|
| 5A | B5A.1 · B5A.2 · B5A.3 · F5A.1 | COMPLETED (G5 / G6 ✅ 2026-12-25) |
| 5B | B5B.1 · B5B.2 · B5B.3 · B5B.4 · B5B.5 · F5B.1 · F5B.2 | COMPLETED (G5 / G6 ✅ 2026-12-26) |
| 5C | B5C.1 · B5C.2 · B5C.3 · B5C.4 · B5C.5 · B5C.6 · B5C.7 · F5C.1 · F5C.2 | COMPLETED (G5 / G6 ✅ 2026-12-26) |
| 5X (BO / HC) | B5X.1 · F5X.1 | COMPLETED (G5 / G6 ✅ 2026-12-26) |
| 5D | B5D.1 · B5D.2 · B5D.3 · B5D.4 · F5D.1 | COMPLETED (G5 / G6 ✅ 2026-12-26) |
| 5F | B5F.1 · F5F.1 · B5F.2 · F5F.2 | COMPLETED (G5 / G6 ✅ 2026-12-27) |
| 5E | D5E.1 · T5E.1 · T5E.2 | PARTIALLY COMPLETED (G5 / G6 ✅ 2026-12-27) – seed ca / lịch (chưa log), E2E-51 / 52 / 60 + 5F, báo cáo + checklist UAT |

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
| 2026-12-26 | Phân tích bổ sung (skill `business-analyze`, chưa code): `analyze/lich-hanh-chinh-ca-co-dinh-api-analysis.md` (NV BO chỉ HC ⇄ OFF – RB-12, ca HC cố định không vào mẫu; xác minh `phanCaNhanVien`, `DoiCaService`, `MauXoayVongService` chưa kiểm), `dinh-bien-theo-mua-tu-dong-api-analysis.md` (mùa, kế hoạch bán phòng nhập / import, định mức năng suất, đề xuất P80, hiệu chỉnh thống kê), `phan-ca-tu-dong-api-analysis.md` (bộ giải lập bản nháp). Quyết định người dùng: BO chỉ HC ⇄ OFF; kế hoạch bán phòng nhập / import Excel; định mức + hiệu chỉnh; sửa BO/HC trước 5D, phần còn lại thành đợt **5F** (sau 5D). Chờ duyệt Q-M5-36..46. |
| 2026-12-26 | Người dùng chốt Q-M5-36..46 theo đề xuất BA, điều chỉnh **Q-M5-36 = chặn**: NV xoay ca không được gán ca HC. Áp vào tài liệu (01–07, analyze, README D-M5-16). **Sửa BO / HC (B5X.1 · F5X.1)**: cột `Ca.LaCaHanhChinh` + CHECK `CK_Ca_HanhChinhKhongNghi` (migration add-only `CaHanhChinhCoDinh`, đã áp `HotelHR_Dev`, xuất `schema.sql`); RB-12 (E8044: BO chỉ HC / OFF, xoay ca không HC, BO ngày lễ không HC) và RB-13 (W8043: BO > 5 ngày HC / tuần); mẫu xoay vòng chặn ca HC (E8043); đổi ca chặn NV BO (E8045) và loại BO khỏi ứng viên; `HangLich.nhomLaoDong`; cờ HC chỉ HR toàn KS sửa. FE: bảng gán ca lọc theo nhóm của hàng được chọn, lưới bỏ qua ô sai nhóm, nhãn khối hành chính, trình soạn mẫu bỏ ca HC, ô "Ca hành chính" trong form ca, NV BO không thấy nút đổi ca. Test: BE 832/832, FE vitest 235/235, vue-tsc sạch, vite build OK. |
| 2026-12-26 | **Đợt 5D**: hàm thuần `CongChuan` (BO T2–T6, xoay ca trừ CN, theo khoảng làm việc) và `TinhBangCong` (cột công / nghỉ / lễ / OT150–300 theo loại ngày, OT đêm, cảnh báo dòng); `NapBangCong` (nạp lô), `KyLuongBangCong` (tạo kỳ, hạn xác nhận theo `BANG_CONG_HAN_XAC_NHAN_NGAY`); `BangCongService` (tổng hợp, xác nhận bộ phận + khóa ứng dụng, tự hủy xác nhận qua `IHuyXacNhanBangCong` khi `NgayCongService` ghi thay đổi thật); `DoiSoatBangCong` ĐS-01..08; `BangCongTruyVanService` (danh sách: kỳ mở tính trực tiếp, đã chốt đọc bản lưu; trạng thái + điều kiện chốt; đối soát); **`ChotKyService` hợp nhất chốt / mở khóa** – `chotKyDonTu` / `moKhoaKyDonTu` (M4) ủy quyền sang (cùng điều kiện, TC-BC-08); xuất Excel bảng công / đối soát; hàng chờ Dashboard `BANG_CONG` (TBP chờ xác nhận, HR chờ chốt); job đêm bước 3 tạo kỳ tháng trước. GraphQL 5 query / 4 mutation. FE: trang Bảng công (`/cham-cong/bang-cong`): dải kỳ, xác nhận theo bộ phận, điều kiện chốt dẫn tới nơi xử lý, hộp thoại chốt (Q8002, lý do khi quá hạn), mở khóa, bảng chi tiết nhóm cột Công / Giờ / Tăng ca (số 0 hiện "·"), drawer dòng, tab Đối soát (bộ đếm ĐS, xuất Excel HR); `WinDataTable` thêm thuộc tính cột `group`; liên kết từ Chốt kỳ M4 và hàng chờ Dashboard; menu `cham-cong.bang-cong` sẵn sàng. Test: BE 843/843 (+11: `TinhBangCongTests`, `BangCongServiceTests`, `BangCongGraphQLTests`; sửa 2 test M4 cho điều kiện xác nhận bộ phận), FE vitest 239/239 (+4), vue-tsc sạch, vite build OK. Chưa chạy Playwright. |
| 2026-12-26 | **Đợt 5F + 5E**: 5F.1 mùa kinh doanh, kế hoạch công suất (import Excel), định mức năng suất, định biên theo mùa (`BangDinhBien`), đề xuất P80 + khả năng nhân sự, áp dụng, báo cáo hiệu chỉnh; FE tab Mùa / Định mức, khối đề xuất, trang Kế hoạch công suất. 5F.2 bộ giải `PhanCaTuDong` + `xemTruocPhanCaTuDong` / `phanCaTuDong`; FE hộp thoại Phân ca tự động, dấu ✦ ô tự động. 5E seed `CaLichMauSeeder` (ca S / C / D / G, mẫu LT8 / BEP-G, 3 kíp, định biên Nhà hàng, lịch tháng này đã công bố, HC cho BO), E2E `15-ca-lich.e2e.ts`. Test: BE 864/864, FE vitest 249/249, vue-tsc sạch, vite build OK, E2E M5 4/4 (2 lượt); E2E toàn bộ 23/27 – 4 lỗi tồn tại không do 5E/5F (báo cáo §4). Chờ G5 / G6. |
| 2026-12-27 | Người dùng duyệt G5 / G6 đợt 5F và 5E. E2E-46 chọn **phương án b**: giữ hợp đồng `chotKyDonTu` (không thêm `lyDo`), sửa kịch bản E2E-46 chốt qua màn Bảng công (chốt hợp nhất 5D, có lý do khi quá hạn xác nhận). |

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

## 5c. Điểm lệch so với 02 / 03 / 04 / 05 ở đợt 5C (đã duyệt G5 / G6 2026-12-26)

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

> §5c #6 đã xử lý ở 5D: `NgayCongService` gọi `IHuyXacNhanBangCong` khi ngày công thay đổi.

## 5d. Điểm lệch so với 02 / 04 / 05 ở đợt 5D (đã duyệt G5 / G6 2026-12-26)

| # | Tài liệu | Thiết kế | Triển khai | Lý do |
|---|---|---|---|---|
| 1 | 04 §6 / §8 | `chotBangCong` còn cảnh báo ⇒ `loi` Q8002 | Mã lỗi BE **`BANG_CONG_CON_CANH_BAO`** (FE ánh xạ Q8002), `chiTiet` = danh sách mã W (W8052 / W8055 / W7004) | 04 §8 chưa có tên mã BE – đã bổ sung vào 04 §8 |
| 2 | 04 §2.4 | `doiSoatBangCong` trả `DongDoiSoatConnection` + `tongTheoMa` | Trả `KetQuaDoiSoatBangCong { tongTheoMa, dong(first, after) }` | HotChocolate không gắn trường phụ vào connection gọn gàng |
| 3 | 04 §1 | `DongDoiSoat` | Thêm `chiTiet` (mã con ĐS-07: THIEU_CHAM…, nullable) | Additive, FE hiển thị lý do dòng |
| 4 | 04 §1 | `DongBangCong.nhanVien` | Thêm `maNhanVien`, `hoTen` phẳng (vẫn giữ `nhanVien`) | Tìm kiếm / hiển thị không cần resolver |
| 5 | 02 §7.1 | Cột OT 150 / 200 / 300 | Theo `LoaiOT` của phân đoạn: Ngày thường / Nghỉ tuần / Lễ; `gioOTDem` = tập con giờ đêm | Khớp dữ liệu phiếu OT M4 |
| 6 | 02 §7.5 | ĐS-02 / ĐS-03 so bảng công với nguồn | So **bản lưu `BangCong`** với nguồn tính mới (kỳ mở chưa tổng hợp ⇒ không lệch) | Đối soát có ý nghĩa sau tổng hợp / xác nhận |
| 7 | 02 §7.3 | Chốt tổng hợp lại | Trước khi kiểm, chỉ tổng hợp lại NV có dòng thiếu hoặc cũ hơn `NgayCong.ThoiDiemTinh` mới nhất; ĐS-01 tự gọi tính lại | Tránh tính lại toàn bộ mỗi lần chốt |
| 8 | 02 §7.2 | Hủy xác nhận khi dữ liệu đổi | Chỉ hủy khi `NgayCong` **thay đổi giá trị thật** (công, trạng thái, phút, giờ, OT, cảnh báo) | Tránh hủy oan khi tính lại không đổi |
| 9 | 04 §2.4 | `bangCongThang` | Kỳ mở: tính trực tiếp từ nguồn; kỳ đã chốt: đọc bản lưu | Số liệu luôn cập nhật trước chốt |
| 10 | 04 §6 | `xacNhanBangCongBoPhan.rowVersion` | Nhận nhưng không kiểm; xác nhận lặp chặn bằng E8053 | Xác nhận không sửa bản ghi có sẵn |
| 11 | 04 §6 | `chotKyDonTu` (M4) cùng điều kiện | Không có tham số `lyDo` ⇒ quá hạn vẫn cần đủ xác nhận bộ phận (chốt có lý do dùng `chotBangCong`); cảnh báo tự xác nhận như hành vi M4 | Giữ hợp đồng M4; có thể thêm `lyDo` tùy chọn nếu cần |
| 12 | 05 §3.11 | Tiêu đề mục hàng chờ | Tiêu đề tiếng Việt từ BE (`Bảng công MM/yyyy – bộ phận`) | Theo khuôn hàng chờ hiện có |
| 13 | 04 §2.4 | `xuatDoiSoatBangCong` quyền T | Service chặn khi không phải toàn KS (KHONG_DU_QUYEN) | Đúng thiết kế, ghi rõ nơi kiểm |
| 14 | 05 §3.10 | Bấm dòng ⇒ drawer danh sách ngày công NV trong tháng | Drawer hiện số liệu theo nhóm + cảnh báo của dòng và nút sang Chấm công ngày | 04 chưa có query ngày công NV × tháng – **cần duyệt** nếu muốn thêm API |
| 15 | 05 §3.10 | `WinInfoBar` "Bảng công đã thay đổi sau khi bạn xác nhận" | Chưa hiển thị | `TrangThaiBoPhanBangCong` không có dấu vết xác nhận đã hủy – cần trường mới nếu giữ yêu cầu |
| 16 | 04 §8 | Mã N cho mở khóa bảng công | Dùng lại **N7013 / Q7005** của M4 (cùng thao tác) | Không tự đặt mã |


## 5f. Điểm lệch so với analyze 5F / 04 / 05 ở đợt 5F (đã duyệt G5 / G6 2026-12-27)

| # | Tài liệu | Thiết kế | Triển khai | Lý do |
|---|---|---|---|---|
| 1 | M5-AN-05 | `danhSachMuaKinhDoanh(nam)` | Tham số `baoGomNgung` (mùa lặp hằng năm không gắn năm); lọc năm ở FE | Mùa lặp không thuộc một năm cụ thể |
| 2 | M5-AN-05 | Ngừng mùa | `ngungMuaKinhDoanh(id, rowVersion, moLai = false)` – dùng chung để mở lại | Tránh thêm mutation |
| 3 | M5-AN-05 | `deXuatDinhBien(boPhanId, muaKinhDoanhId)` | Thêm `nam` (tùy chọn); quyền xem = `CA.QUAN_LY` phạm vi bộ phận | Chọn năm kế hoạch để tính phân vị |
| 4 | M5-AN-05 | `baoCaoHieuChinhDinhMuc` | `tuNgay` / `denNgay` tùy chọn (mặc định N tuần trước theo `HIEU_CHINH_SO_TUAN`) | Mở nhanh không cần chọn khoảng |
| 5 | M5-AN-05 / 05 | Biểu đồ phân tán hiệu chỉnh | Thống kê (trung vị, hồi quy khi ≥ 60 ngày) + bảng điểm, không vẽ scatter | Ít điểm ở giai đoạn đầu, bảng dễ đọc hơn |
| 6 | M5-AN-05 | Toast lưu mùa / kế hoạch / định mức | Nhãn i18n (không có mã N được duyệt); N8060 / N8061 dùng đúng nghĩa | Không tự đặt mã |
| 7 | M5-AN-05 | Năng suất theo từng ca | Một năng suất / định mức (tỷ lệ phân bổ theo ca) | Đúng công thức đề xuất; đơn giản nhập liệu |
| 8 | M5-AN-05 | Khả năng nhân sự | Cung = số NV xoay ca × 6 ngày / tuần; cầu = ca thường × 5 + cuối tuần × 2 | Chưa có dữ liệu nghỉ dự kiến theo mùa |
| 9 | M5-AN-06 | `xemTruocPhanCaTuDong(boPhanId, tuNgay, denNgay, dungKipLamNen)` | Thêm `ghiDeNhapTuDong` (mặc định true) giống mutation | Xem trước khớp kết quả ghi |
| 10 | M5-AN-06 | Khoảng > 31 ngày ⇒ E8010 | Giới hạn theo tham số `LICH_SINH_TOI_DA_NGAY` (hiện 62) dùng chung với sinh lịch | Một nguồn giới hạn; test dùng 72 ngày |
| 11 | M5-AN-06 | Nghỉ nửa ngày | Bộ giải coi ngày có đơn nghỉ (cả nửa ngày) là không xếp ca | Tránh xếp ca trùng nửa ngày nghỉ; TBP có thể gán tay |
| 12 | M5-AN-06 | Thứ tự "ca ít NV đủ điều kiện trước" | Rút gọn: đêm > cuối tuần / lễ > ngày > ca | Tất định, đủ nhanh; hoán đổi cân bằng bù lại |
| 13 | M5-AN-06 / 05 | Xem trước dạng lớp phủ nét đứt trên lưới | Xem trước trong hộp thoại (tỷ lệ lấp, ô thiếu, bảng cân bằng); sau ghi, ô nháp hiện trên lưới với dấu ✦ (`NguonLich.TU_DONG`) | Không chồng 2 lớp dữ liệu lên lưới 50 × 62 ô |
| 14 | 03 | Unique (BoPhan, Ca, LoaiNgay, Mua) với NULL | Kiểm trùng ở service (SQL Server coi NULL khác nhau trong filtered index) | Giữ index hiện có |
| 15 | – | `init_schema.sql` | Sinh lại (bản cũ thiếu migration trước) | Đồng bộ `/database` |

## 5e. Ghi chú đợt 5E (đã duyệt G5 / G6 2026-12-27)

| # | Nội dung | Ghi chú |
|---|---|---|
| 1 | D5E.1 seed `CaLichMauSeeder`: kíp theo **đúng bộ phận lá** của NV (`NH-A` Nhà hàng, `BAR-A` Bar, `BEP-1` Bếp nóng) thay cho "Lễ tân 3 ca 4 kíp" | Lưới lịch lọc NV theo đúng bộ phận; dữ liệu mẫu chỉ có 1 NV xoay ca có HĐ hiệu lực ở Lễ tân. Chỉ công bố lịch **tháng này**: chưa seed log chấm công, lịch tháng trước sẽ thành ngày vắng |
| 2 | E2E-52 chạy bằng `hr.demo` (không phải TBP FO) | `tbp.demo` chỉ có phạm vi bộ phận F&B (không gồm bộ phận con), không có TBP FO mẫu |
| 3 | E2E tự động hóa: 51 (rút gọn), 52 + 5F, 60 (en / fr). Chưa làm 53 (phần ⛔), 54–59, 61 | Thiếu tài khoản / dữ liệu log mẫu – xem `docs/tests/module-5/ca-cham-cong/01-kich-ban-e2e.md` §2 |
| 4 | Lỗi phát hiện nhờ E2E: `xemTruocPhanCaTuDong.soOGhi` luôn 0 (nút "Ghi bản nháp" không bao giờ bật); hộp thoại phân ca tự động khóa "Từ ngày" ≤ "Đến ngày" khiến không đổi được sang tháng sau | Đã sửa (đếm ô đổi ở cả xem trước; bỏ min / max chéo, báo E0011); test service cập nhật |
