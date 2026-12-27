# 07 – Kế hoạch kiểm thử – Module 5

> Căn cứ: [01](01-dac-ta-yeu-cau.md)–[06](06-ke-hoach-trien-khai.md).
> Kịch bản chi tiết và kết quả: `docs/tests/module-5/{chức năng}/` (CLAUDE.md §10), lập **trước** khi chạy.
> Trạng thái: **Đã duyệt G4** (2026-12-25).

## 1. Phạm vi & chiến lược

**Đơn vị (xUnit)** – hàm thuần, dữ liệu bảng (`[Theory]`):
- `GioCa`, `SinhLich`, `RangBuocLich`, **`TinhNgayCong` (≥ 30 ca)**, `CongChuan`.

**Tích hợp (xUnit + SQLite như M4)**:
- Service + DbContext, giao dịch, `rowVersion`.
- Tính lại theo sự kiện; hook M4 → `INgayCongThayDoi`.
- Job theo ngày giả lập; import tệp .xlsx thật (tạo bằng OpenXml trong test).

**GraphQL**:
- Payload `{ketQua, loi}`, mã lỗi.
- Phân quyền & phạm vi (NV / TBP / HR / GM / KT / Admin) cho mọi mutation đổi trạng thái.

**Hồi quy M4 (bắt buộc)**:
- Toàn bộ test M4 (661) phải xanh khi đổi DI `ILichLamViecNguon` sang `LichPhanCaNguon`.
- Không có dòng lịch ⇒ kết quả giống hệt `LichQuyUocService`.

**FE (Vitest)**: lưới lịch (bản nháp, bàn phím), form ca (dải giờ), i18n đủ khóa, hiển thị theo quyền / `thaoTac`.

**E2E (Playwright, DB `HotelHR_E2E`, API 5189 / Vite 5174)**: §4.

**Hiệu năng**: lưới 50 NV × 62 ngày ≤ 2 s; import 10.000 dòng ≤ 30 s; tổng hợp 300 NV ≤ 10 s (NFR-02..04). Đo trên dev, ghi vào báo cáo.

Không chạy kiểm thử phá dữ liệu trên Production. Không đụng `HotelHR_Dev` / cổng 5188 / 5173 của người dùng.

## 2. Test case ↔ FR

### 2.1 Danh mục (5A)

| TC | FR / BR | Kịch bản | Kỳ vọng |
|---|---|---|---|
| TC-CA-01 | FR-CA-01 | Tạo ca trùng mã | E8001 |
| TC-CA-02 | BR-CA-02 | Ca gãy, đoạn 2 chồng đoạn 1 | E8002 |
| TC-CA-03 | BR-CA-03 | Ca 06:00 → 07:00 hôm sau (25h) | E8003 |
| TC-CA-04 | FR-CA-01 | Ca D 22–06 | Giờ chuẩn 8, giờ đêm 8, `quaNuaDem` true |
| TC-CA-05 | FR-CA-01 | Ca HC 08–17, nghỉ 60' không tính công / có tính công | Giờ chuẩn 8 / 9; W8001 ở trường hợp 9h, công 1 |
| TC-CA-06 | FR-CA-02 | Ngừng ca đang dùng trong mẫu / lịch tương lai | E8009 |
| TC-CA-07 | FR-CA-03 | TBP FO sửa ca dùng chung / ca của HK | KHONG_DU_QUYEN |
| TC-CA-08 | FR-CA-01 | Ca nghỉ có đoạn / ca làm không đoạn | E8008 |
| TC-MX-01 | FR-MX-01 | Mẫu 8 ngày thiếu ngày 7 | E8005 |
| TC-MX-02 | FR-MX-03 | Kíp trùng mã trong bộ phận; trùng mã khác bộ phận | E8006; khác bộ phận OK |
| TC-MX-03 | FR-MX-04 | Gán NV BO / NV bộ phận khác / NV đã nghỉ vào kíp | E8007 (`chiTiet` = mã NV) |
| TC-DB-01 | FR-DB-01 | Lưu định biên S thường = 3, cuối tuần = 4 | Đọc lại đúng; lưu lần 2 thay toàn bộ |

### 2.2 Lịch & ràng buộc (5B)

| TC | FR / BR | Kịch bản | Kỳ vọng |
|---|---|---|---|
| TC-LICH-01 | FR-LICH-01/02 | 4 kíp, mẫu S S C C D D OFF OFF, offset 0/2/4/6, sinh 31 ngày | Mỗi ngày đủ 1 kíp mỗi ca; `mod` đúng khi ngày < ngày bắt đầu chu kỳ |
| TC-LICH-02 | FR-LICH-02 | Sinh lại khi có ô đã công bố và ô phân tay nháp, `ghiDeNhap` false / true | Đã công bố bỏ qua; phân tay chỉ ghi đè khi true |
| TC-LICH-03 | FR-LICH-02 | NV vào làm giữa khoảng / nghỉ việc giữa khoảng | Không sinh ngoài thời gian làm việc |
| TC-LICH-04 | FR-LICH-03 | Sinh HC tháng có lễ T4 và ngày nghỉ bù lễ | T2–T6 HC trừ lễ / nghỉ bù = OFF; đã công bố; chạy lại không nhân đôi |
| TC-LICH-05 | RB-01 | D ngày 05 (22–06) rồi S ngày 06 (06–14) | Không chồng (E = B) nhưng RB-02 nghỉ 0h ⇒ E8031 |
| TC-LICH-06 | RB-02 | C ngày 05 (14–22) rồi S ngày 06 | Nghỉ 8h < 12 ⇒ E8031 |
| TC-LICH-07 | RB-03 | Phân ca ngày có đơn phép cả ngày / nửa ngày đã duyệt | E8032 / W8032 |
| TC-LICH-08 | RB-04/05 | Ngày trước ngày vào làm; ngày không có HĐ | E8033 / E8034 |
| TC-LICH-09 | RB-07 | 7 ngày liên tiếp có ca, không khoảng 24h | W8036 |
| TC-LICH-10 | RB-09, FR-DB-02 | Ngày chỉ 2 người ca S, định biên 3; gọi `kiemTraDinhBien` | W8038; query trả đúng ngày thiếu (2/3) |
| TC-LICH-11 | RB-10 | Phân ca ngày thuộc kỳ đã chốt | E7005 |
| TC-LICH-12 | RB-11 | Gán ca của Bếp cho NV Lễ tân | E8039 |
| TC-LICH-13 | FR-LICH-04 | Lô 10 ô: 2 ô ⛔, 1 ô ⚠️ | 8 ô lưu, 2 ô trả lỗi riêng, không rollback cả lô |
| TC-LICH-14 | FR-LICH-05 | Công bố khi còn ⛔ / có ⚠️ chưa xác nhận / đã xác nhận | E8012 / Q8001 / thành công + `ThoiDiemCongBo` |
| TC-LICH-15 | FR-LICH-06 | TBP sửa ô ngày hôm qua; HR sửa không lý do; HR có lý do | E8011 / E7026 / OK + `DaThayDoiSauCongBo` + ngày công tính lại |
| TC-LICH-16 | FR-LICH-08 | Không có lịch ⇒ `LichPhanCaNguon` = `LichQuyUocService` (so từng ngày 1 năm, 3 nhóm NV) | Bằng nhau tuyệt đối |
| TC-LICH-17 | FR-LICH-08 | Lịch D ngày lễ; OFF ngày thường; ca G | `Le`; `NghiTuan`; `LamViec` giờ chuẩn 8 |
| TC-LICH-18 | FR-LICH-08 | Đơn nghỉ đã duyệt trước khi có lịch; sau đó công bố lịch khác quy ước | `DonNghiPhepNgay` và số dư **không đổi** |
| TC-LICH-19 | FR-LICH-07 | NV xem lịch có ô nháp | Chỉ thấy ô đã công bố / khóa |
| TC-HC-01 | FR-LICH-09 | Tạo / sửa mẫu có ca HC | E8043 |
| TC-HC-02 | FR-LICH-09 | `phanCaNhanVien` NV BO ca S; NV xoay ca ca HC; NV BO ngày lễ ca HC | Ô lỗi E8044, ô khác vẫn lưu |
| TC-HC-03 | FR-LICH-09 | NV BO HC → OFF ngày thường; OFF → HC T7 (tuần 6 ngày HC) | Lưu được; W8043 |
| TC-HC-04 | FR-DC-05 | Đổi ca NV BO gửi / nhận; `ungVienDoiCa` | E8045; không có NV BO |
| TC-HC-05 | FR-LICH-03 | Sinh lịch HC job / thủ công | Không hồi quy |

### 2.3 Đổi ca (5B)

| TC | FR / BR | Kịch bản | Kỳ vọng |
|---|---|---|---|
| TC-DC-01 | FR-DC-01 | A đổi S ngày 06 lấy C ngày 06 của B | Đơn chờ người nhận; không vào hộp duyệt TBP |
| TC-DC-02 | FR-DC-02 | B đồng ý ⇒ TBP duyệt | Hai ô hoán đổi, `Nguon = DoiCa`, ngày công tính lại, lịch sử có `DongY` |
| TC-DC-03 | FR-DC-01 | Nhường ca cho B đã có ca ngày đó | E8014 |
| TC-DC-04 | FR-DC-01 | Đổi ca khiến B vi phạm RB-02 | E8016 khi gửi |
| TC-DC-05 | FR-DC-03 | Sau khi gửi, TBP sửa lịch làm đổi ca vi phạm ⇒ duyệt | E8016 khi duyệt |
| TC-DC-06 | FR-DC-03 | TBP duyệt khi B chưa đồng ý; TBP là A | E8019; E7007 |
| TC-DC-07 | FR-DC-01 | Gửi đơn thứ 2 trên cùng dòng lịch | E8015 |
| TC-DC-08 | FR-DC-04 | Dashboard / đơn của tôi | Có đơn đúng hàng chờ |

### 2.4 Chấm công & engine (5C)

Engine `TinhNgayCong` – bảng [02 §4.5](02-thiet-ke-nghiep-vu.md#45-ví-dụ-tính-tay-dung-sai-5-cửa-sổ-mặc-định) (12 ví dụ) là TC-NC-01..12, bổ sung:

| TC | Kịch bản | Kỳ vọng |
|---|---|---|
| TC-NC-13 | Muộn 6' (dung sai 5), tham số trừ toàn bộ true / false | 6' / 1' |
| TC-NC-14 | Muộn 20' và sớm 10' | `DiMuon`, cả hai phút lưu |
| TC-NC-15 | Ca D, log ra 06:05 ngày d+1 và log vào 05:55 ngày d+1 cho ca S ngày d+1 | Log ra thuộc ca D, log vào thuộc ca S (cửa sổ, không dùng 2 lần) |
| TC-NC-16 | Log trùng ±1' | Bỏ trùng |
| TC-NC-17 | Phép buổi chiều trên ca C 14–22 | E' = 18:00 |
| TC-NC-18 | Ngày lễ, ca OFF, có log | `NghiLe`, W8041 không áp (có `NgayCong`) – log chỉ hiển thị |
| TC-NC-19 | Có phiếu OT lễ phủ ca | Không W8040; `GioOTCongNhan` = giờ phiếu |
| TC-NC-20 | Ngày = hôm nay, chưa qua E + 6h | Không lưu |
| TC-NC-21 | Ca gãy G, log 06:00 và 10:02 (thiếu đoạn 2) | Ra 10:02 ∉ WR(17–21 ± …) ⇒ `ThieuCham` |
| TC-NC-22 | Nghỉ giữa ca không tính công, NV làm 06:00–10:00 (về sớm) | Không trừ nghỉ giữa ca (không phủ quãng nghỉ) |

| TC | FR / BR | Kịch bản | Kỳ vọng |
|---|---|---|---|
| TC-CC-01 | FR-CC-02 | Tệp 100 dòng: 90 hợp lệ, mỗi lỗi L01..L07 một dòng ít nhất | 90 log, báo cáo đủ mã lỗi đúng dòng |
| TC-CC-02 | FR-CC-02 | Import lại tệp sửa cho cùng NV + ngày | Log import cũ xóa mềm, log nhập tay **giữ** |
| TC-CC-03 | FR-CC-02 | Tệp sai tiêu đề / 10.001 dòng / .csv | E8017 / E8018 / E8020 |
| TC-CC-04 | FR-CC-02 | Giờ ra < giờ vào (ca đêm) | Ra = ngày + 1 |
| TC-CC-05 | FR-CC-04 | Nhập tay không lý do / ngày không có ca | E7026 / E8027 |
| TC-CC-06 | FR-CC-05 | Duyệt đơn phép cả ngày M4 cho ngày đã có log | Ngày công ⇒ `NghiPhep` (hook) |
| TC-CC-07 | FR-CC-05 | Hủy đơn đó | Tính lại theo log |
| TC-CC-08 | FR-CC-05 | Thêm ngày lễ M4 | Mọi NV ngày đó tính lại |
| TC-CC-09 | FR-CC-05 | Job đêm; kỳ đã chốt | Kỳ đóng không đổi |
| TC-CC-10 | FR-CC-06 | TBP FO xem bảng ngày của HK | KHONG_DU_QUYEN / rỗng theo phạm vi |
| TC-CC-11 | FR-CC-08 | Ngày `VangKhongPhep` ⇒ NV gửi đơn phép hồi tố (lý do) ⇒ TBP duyệt | W7002; ngày công ⇒ `NghiPhep`; xác nhận bảng công bộ phận (nếu có) bị hủy |
| TC-CC-12 | FR-CC-08 | Đơn cả ngày cho ngày log đủ; ngày có giải trình chờ rồi duyệt đơn | W8042 (không chặn); giải trình chờ ⇒ `DaHuy` lý do hệ thống |
| TC-CC-13 | FR-CC-08 | Đơn hồi tố vào kỳ đã chốt | E7005 |
| TC-GT-01 | FR-GT-01 | Giải trình ngày `DuCong` / quá hạn / đơn thứ 2 / không giờ | E8023 / E8024 / E8025 / E8026 |
| TC-GT-02 | FR-GT-02 | Duyệt giải trình thiếu chấm | Log nguồn GiaiTrinh, ngày công ⇒ DuCong |
| TC-GT-03 | FR-GT-02 | TBP tự duyệt giải trình của mình | E7007 |
| TC-OT-01 | FR-OT-01 | `goiYGioOT` khi có log / không log | Giao khoảng / null |
| TC-OT-02 | FR-OT-01 | `xacNhanGioOT` lệch 30' không ghi chú / có ghi chú | E8022 / OK + W8020 |
| TC-OT-03 | FR-OT-01 | Hồi quy: chưa có M5 (không log) | W8021, không chặn – hành vi M4 giữ |
| TC-OT-04 | FR-OT-02 | Xoay ca làm ca ngày lễ chưa có phiếu; có mặt ngày OFF | Ngày công có W8040, `thaoTac.lapPhieuOTLe` true; bảng chấm công ngày liệt kê "có mặt ngày nghỉ" (W8041) |
| TC-OT-05 | FR-OT-03 | Phiếu OT bổ sung ngày D−2 (TBP); D−5 (TBP); D−5 (HR, không lý do / có lý do) | OK; E7011; E7026 / OK + W8056 |
| TC-OT-06 | FR-OT-03 | Phiếu bổ sung làm vượt trần tháng | E7013 (vẫn chặn) |

### 2.5 Bảng công & chốt (5D)

| TC | FR / BR | Kịch bản | Kỳ vọng |
|---|---|---|---|
| TC-BC-01 | FR-BC-01 | Công chuẩn tháng 1/2027: BO / xoay ca; NV vào 15/01 | 21 / 26 (31 − 5 CN); xoay ca vào giữa tháng tính trên khoảng làm việc |
| TC-BC-02 | FR-BC-01 | NV có phép 2, nghỉ bù 4h, lễ 1, vắng 1, OT 150 3h + 300 8h | Cột tương ứng 2 / 0,5 / 1 / 1 / 3 / 8 |
| TC-BC-03 | FR-BC-01, Q-M5-26 | Xoay ca làm ca ngày lễ có phiếu OT lễ | `CongNghiLe` 1, `CongThucTe` không tính ngày đó, OT300 = giờ phiếu |
| TC-BC-04 | FR-BC-03 | TBP xác nhận; sau đó duyệt giải trình NV bộ phận | Xác nhận bị hủy, `BangCong` về Nhap, hàng chờ TBP |
| TC-BC-05 | FR-BC-04 | Chốt khi còn đơn M4 chờ / đổi ca chờ / bộ phận chưa xác nhận trước hạn | E7021 / E8050 / E8051 |
| TC-BC-06 | FR-BC-04 | Quá hạn, bộ phận chưa xác nhận, không lý do / có lý do | E7026 / chốt OK |
| TC-BC-07 | FR-BC-04 | Còn ThieuCham, `xacNhanCanhBao` false / true | Q8002 + W8052 / chốt OK; lịch ⇒ DaKhoa |
| TC-BC-08 | FR-BC-04 | `chotKyDonTu` (M4) trên cùng kỳ | Cùng điều kiện; cùng kết quả |
| TC-BC-09 | FR-BC-05 | Mở khóa | Kỳ Mo, xác nhận xóa mềm, lịch DaCongBo |
| TC-BC-10 | FR-BC-02 | Xuất Excel | Đủ cột 03 §3.9, số khớp màn hình |
| TC-BC-11 | FR-BC-06 | Đối soát dữ liệu chuẩn | Không dòng ĐS-01..03 |
| TC-BC-12 | FR-BC-06 | Giả lập lệch: thiếu `NgayCong` ngày có ca (ĐS-01); sửa tay `DonNghiPhepNgay` không qua bảng công (ĐS-02) ⇒ chốt | ĐS-01 tự tính lại hết lệch; ĐS-02 ⇒ E8054 |
| TC-BC-13 | FR-BC-06 | ĐS-05, ĐS-06 (đơn nghỉ + log đủ) | Dòng cảnh báo đúng NV / ngày; chốt cần `xacNhanCanhBao` |
| TC-BC-14 | FR-BC-04 | Chốt ngày 2 khi phiếu OT ngày 31 còn hạn lập | W8055 trong cảnh báo; còn đơn thiếu giấy tờ ⇒ W7004 |
| TC-BC-15 | FR-BC-04 | `chotKyDonTu` (M4) khi còn đơn chờ | E7021 (hồi quy M4 không đổi mã) |
| TC-DASH-01 | FR-DASH-01 | TBP có 1 đổi ca chờ duyệt, 1 giải trình, bảng công chưa xác nhận | 3 mục hàng chờ, `DaTrienKhai = true` |

### 2.6 Frontend (Vitest)

| TC | Nội dung |
|---|---|
| TC-FE-01 | `DaiThoiGianCa`: ca qua đêm vẽ 2 mảnh; ca gãy 2 thanh; nghỉ giữa ca có vân |
| TC-FE-02 | Form ca: thêm / bỏ đoạn 2; xem trước giờ chuẩn cập nhật; E8002 dưới trường |
| TC-FE-03 | Trình soạn mẫu: đổi chu kỳ thêm / bớt ô, ô trống báo lỗi |
| TC-FE-04 | `useBanNhapLich`: gán, xóa, chọn vùng, hoàn tác bỏ; đếm thay đổi; mũi tên / Enter / Delete |
| TC-FE-05 | `OLich`: kiểu viền theo trạng thái, ⛔ / ⚠️, `aria-label` đầy đủ |
| TC-FE-06 | Lưới chỉ đọc khi thiếu `LICH.QUAN_LY` hoặc cột kỳ đã chốt |
| TC-FE-07 | Bảng công: nút theo vai trò (TBP xác nhận, HR chốt / mở khóa); khối điều kiện chốt |
| TC-FE-08 | i18n: mọi khóa M5 có đủ vi / en / fr; E / W / N / Q 8xxx và L01..L07 có bản dịch |

## 3. Ma trận phủ

- Mỗi FR ở [01 §3](01-dac-ta-yeu-cau.md) có ≥ 1 TC (bảng trên). FR-MX-02 phủ bởi TC-FE-03; FR-CC-01 / FR-CC-03 bởi TC-CC-01 và E2E-56; FR-CC-07 bởi E2E-57; FR-GT-03 bởi TC-DASH-01.
- Mỗi mã E8xxx ở [04 §8](04-thiet-ke-api.md) có ≥ 1 TC trả đúng mã. Rà khi viết test; mã chưa phủ bổ sung TC.
- Phân quyền: 6 vai trò mặc định × mutation đổi trạng thái (bảng tham số hóa như M4).

## 4. Kịch bản E2E Playwright

| ID | Mục tiêu | Vai trò | Bước chính | Kỳ vọng | Dọn dẹp |
|---|---|---|---|---|---|
| E2E-51 | Danh mục ca & mẫu | HR | Tạo ca D qua đêm → tạo mẫu 8 ngày → kíp A–D | Dải 24h vẽ 2 mảnh; mẫu lưu đủ 8 ngày | DB E2E tạo mới mỗi lượt |
| E2E-52 | Sinh & công bố lịch | TBP FO | Sinh lịch tháng sau theo mẫu → lưới hiện nháp → công bố | Xem trước đúng số dòng; ô chuyển viền liền | – |
| E2E-53 | Ràng buộc trên lưới | TBP FO | Gán S sau D cho NV → thấy ⛔ → công bố bị chặn → sửa → công bố có ⚠️ định biên + xác nhận | E8012 rồi Q8001; thành công | – |
| E2E-54 | Đổi ca 3 bên | NV A, NV B, TBP | A đề nghị đổi → B đồng ý (thẻ chờ) → TBP duyệt ở hộp duyệt | Lịch của tôi của A và B đổi, nhãn "Đã đổi" | – |
| E2E-55 | Lịch HC cho BO | HR, NV BO | HR sinh HC tháng sau → NV BO mở Lịch của tôi | T2–T6 HC, lễ OFF | – |
| E2E-56 | Import chấm công | HR | Tải mẫu → import tệp có 2 dòng lỗi → xem báo cáo → bảng chấm công ngày | N8002 đúng số; trạng thái DuCong / DiMuon / ThieuCham theo dữ liệu | – |
| E2E-57 | Giải trình | NV, TBP | NV mở Công của tôi → giải trình ngày thiếu chấm → TBP duyệt | Ngày chuyển Đủ công | – |
| E2E-58 | Nhập tay & tính lại | TBP | Nhập tay giờ ra cho NV thiếu chấm (lý do) | Ngày công tính lại, có dấu nhập tay | – |
| E2E-59 | Bảng công & chốt | TBP FO, TBP HK, HR | Tổng hợp → TBP 2 bộ phận xác nhận → HR thấy điều kiện chốt đạt → chốt → mở khóa | Trạng thái kỳ đổi; lịch khóa; mở khóa xóa xác nhận | Mở khóa cuối kịch bản |
| E2E-60 | Ngôn ngữ & di động | NV | Viewport 390 px, en / fr: Lịch của tôi, Công của tôi, form giải trình | Không chuỗi tiếng Việt cứng; một cột | – |
| E2E-61 | Bổ sung & đối soát | NV, TBP, HR | NV thấy ngày vắng ⇒ "Bổ sung đơn nghỉ" ⇒ TBP duyệt; TBP lập phiếu OT bổ sung từ ngày công ⇒ duyệt, xác nhận giờ; HR mở tab Đối soát ⇒ không còn dòng chặn ⇒ chốt | Ngày vắng ⇒ Nghỉ phép; OT vào bảng công; chốt thành công | Mở khóa cuối kịch bản |

- **Điều kiện chung**: seed `DuLieuMau` (06 D5E.1) gồm lịch đã công bố tháng hiện tại và log import mẫu.
- **Ngày**: tương đối với hôm nay (không giả lập đồng hồ server).
- **Dùng lại** helper `moHop` / `xacNhanHop` / `guiForm` (`e2e/tien-ich-don-tu.ts`).
- **Hồi quy**: chạy lại E2E-41..50 (M4); E2E-35 (M3) là lỗi locator đã biết.

## 5. Dữ liệu kiểm thử
- **Bộ phận Lễ tân**: ca S / C / D, mẫu `LT-4K` 8 ngày, 4 kíp × 3 NV, định biên S3 / C3 / D2.
- **Bộ phận Bếp**: ca gãy G, 1 kíp.
- **Buồng phòng**: phân tay. Có 2 NV BO (HC).
- **NV đặc biệt**: vào giữa tháng, nghỉ việc giữa tháng (QĐ M4), có đơn phép nửa ngày, có phiếu OT lễ.
- **Tệp import mẫu** (tạo trong test): đủ L01..L07, ca đêm, log trùng.
- **Kỳ**: tháng trước đã chốt (lịch khóa), tháng hiện tại mở.
- **Tham số**: mặc định 03 §4.

## 6. Checklist UAT cho HR / TBP / Kế toán
- [ ] Danh mục ca, mẫu xoay vòng, kíp của 3 bộ phận thật nhập được và hiển thị đúng giờ.
- [ ] Lịch 1 tháng thật của Lễ tân sinh từ mẫu khớp bảng Excel đang dùng.
- [ ] Ràng buộc ⛔ / ⚠️ phản ánh đúng quy định nội bộ (12h giữa ca, nghỉ tuần, định biên).
- [ ] Import 1 tháng dữ liệu máy chấm công thật (xuất ra Excel): ≥ 98% ngày ghép đúng so với bảng công tay.
- [ ] 20 ngày công mẫu (đêm, gãy, muộn, nửa ngày phép, lễ) khớp tính tay.
- [ ] Bảng công tháng khớp bảng công Excel hiện hành của Kế toán (sai lệch có giải thích).
- [ ] Quy trình xác nhận → chốt → mở khóa phù hợp lịch làm việc của HR (hạn ngày 2).
- [ ] Pháp chế xác nhận các mục ⚖️: Q-M5-08, Q-M5-15, Q-M5-26.
