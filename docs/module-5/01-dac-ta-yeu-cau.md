# 01 – Đặc tả yêu cầu (SRS) – Module 5

> Nguồn: PRD v0.13 §5, §7.2 · Phân tích [analyze/khai-quat-chuc-nang-m5.md](analyze/khai-quat-chuc-nang-m5.md) (BR-* giữ nguyên mã).
> Trạng thái: **Đã duyệt G1** (2026-12-25).
> ⚖️ = chờ pháp chế / HR xác nhận. (Q-M5-xx) = phụ thuộc câu hỏi trong phân tích §19; tài liệu dùng phương án *Đề xuất BA*. Mọi con số là **tham số** (03 §4), không viết cứng.

## 1. Tác nhân

Phạm vi: T = toàn khách sạn, B = bộ phận, C = cá nhân.

| Tác nhân | Quyền chính | Việc trong M5 |
|---|---|---|
| Nhân viên (NV) | `LICH.XEM` C, `CHAM_CONG.XEM` C, `DON.TAO` C | Xem lịch, đề nghị đổi / nhường ca, đồng ý nhận ca, xem công, gửi giải trình |
| Trưởng bộ phận (TBP) | `CA.XEM/QUAN_LY` B, `LICH.XEM/QUAN_LY` B, `CHAM_CONG.XEM/SUA` B, `DON.DUYET` B, `BANG_CONG.XEM/XAC_NHAN` B | Ca riêng bộ phận, mẫu / kíp, định biên, xếp & công bố lịch, duyệt đổi ca / giải trình, nhập tay, xác nhận bảng công |
| HR | `CA.*` T, `LICH.*` T, `CHAM_CONG.*` T (cả `IMPORT`), `DON.DUYET` T, `BANG_CONG.XEM/CHOT/MO_KHOA` T | Danh mục ca dùng chung, import log, sửa lịch ngày đã qua, chốt / mở khóa |
| Kế toán, GM | `CA.XEM`, `LICH.XEM`, `CHAM_CONG.XEM`, `BANG_CONG.XEM` T | Xem, xuất bảng công |
| Admin | `CA.*` T, `BANG_CONG.MO_KHOA` T | Danh mục ca, mở khóa |
| Hệ thống (job) | – | Sinh lịch HC tháng sau, tính lại ngày công, nhắc hạn xác nhận |

## 2. Danh sách use case

| Mã | Use case | Tác nhân | Đợt |
|---|---|---|---|
| UC-CA-01 | Quản lý ca (tạo / sửa / ngừng) | HR, TBP (ca bộ phận), Admin | 5A |
| UC-MX-01 | Soạn mẫu xoay vòng | HR, TBP | 5A |
| UC-MX-02 | Quản lý kíp, gán NV vào kíp | HR, TBP | 5A |
| UC-DB-01 | Cấu hình định biên | HR, TBP | 5A |
| UC-LICH-01 | Sinh lịch theo mẫu (xem trước → sinh) | TBP, HR | 5B |
| UC-LICH-02 | Sinh lịch hành chính cho BO | Job, HR | 5B |
| UC-LICH-03 | Phân / sửa ca trên lưới | TBP, HR | 5B |
| UC-LICH-04 | Công bố lịch | TBP, HR | 5B |
| UC-LICH-05 | Xem lịch của tôi | NV | 5B |
| UC-DC-01 | Đề nghị đổi / nhường ca | NV | 5B |
| UC-DC-02 | Người nhận đồng ý / từ chối | NV | 5B |
| UC-DC-03 | Duyệt / từ chối / hủy đổi ca | TBP, NV (hủy) | 5B |
| UC-CC-01 | Import log Excel | HR | 5C |
| UC-CC-02 | Nhập tay giờ vào / ra | TBP, HR | 5C |
| UC-CC-03 | Xem bảng chấm công ngày | TBP, HR, Kế toán, GM | 5C |
| UC-CC-04 | Xem công của tôi | NV | 5C |
| UC-GT-01 | Gửi / hủy giải trình | NV | 5C |
| UC-GT-02 | Duyệt / từ chối giải trình | TBP | 5C |
| UC-BC-01 | Tổng hợp & xem bảng công tháng | TBP, HR, Kế toán, GM | 5D |
| UC-BC-02 | Xác nhận bảng công bộ phận | TBP | 5D |
| UC-BC-03 | Chốt / mở khóa kỳ | HR, Admin | 5D |

## 3. Yêu cầu chức năng

### 3.1 Ca, mẫu, kíp, định biên (5A)
| Mã | Yêu cầu | BR |
|---|---|---|
| FR-CA-01 | Tạo / sửa ca: mã, tên, bộ phận (trống = dùng chung), 1–2 đoạn giờ (hoặc ca nghỉ), nghỉ giữa ca + có tính công, số công quy đổi, dung sai muộn / sớm, màu. Hiện giờ chuẩn, giờ đêm, cảnh báo lệch số công | BR-CA-01…03, 05 |
| FR-CA-02 | Ngừng ca (ca đã dùng không xóa); lọc theo bộ phận / trạng thái | BR-CA-04 |
| FR-CA-03 | TBP chỉ tạo / sửa ca của bộ phận mình; ca dùng chung chỉ HR / Admin | BR-CA-05 |
| FR-MX-01 | Tạo / sửa mẫu xoay vòng: mã, tên, bộ phận, chu kỳ N, ca từng ngày 1..N | BR-MX-01 |
| FR-MX-02 | Xem trước mẫu trên N ngày (dải màu ca) | – |
| FR-MX-03 | Tạo / sửa kíp: mã, tên, bộ phận, mẫu, ngày bắt đầu chu kỳ | BR-MX-02 |
| FR-MX-04 | Gán / bỏ NV vào kíp (nhiều NV một lần); chỉ NV xoay ca đang làm cùng bộ phận | BR-MX-03 |
| FR-DB-01 | Lưu định biên bộ phận × ca × loại ngày | BR-DB-01 |
| FR-DB-02 | Kiểm định biên theo khoảng ngày: số người theo lịch so với tối thiểu | BR-DB-02 |

### 3.2 Lịch & đổi ca (5B)
| Mã | Yêu cầu | BR |
|---|---|---|
| FR-LICH-01 | Xem trước sinh lịch theo mẫu (bộ phận / kíp, khoảng ≤ 62 ngày): số dòng thêm, bỏ qua, xung đột | BR-LICH-01 |
| FR-LICH-02 | Sinh lịch theo mẫu ở trạng thái nháp; tùy chọn ghi đè bản nháp | BR-LICH-01 |
| FR-LICH-03 | Sinh lịch hành chính cho NV nhóm BO (job ngày 20 + thủ công), trạng thái đã công bố | BR-LICH-02 (Q-M5-23) |
| FR-LICH-04 | Phân / xóa ca nhiều ô một lần; trả lỗi ⛔ / cảnh báo ⚠️ theo từng ô | BR-LICH-03, RB-01…11 |
| FR-LICH-05 | Công bố theo bộ phận × khoảng ngày; chặn khi còn ⛔, hỏi xác nhận khi có ⚠️ | BR-LICH-04 |
| FR-LICH-06 | Sửa sau công bố: TBP ngày ≥ hôm nay; HR ngày đã qua + lý do; đánh dấu "đã đổi" | BR-LICH-05 (Q-M5-13) |
| FR-LICH-07 | Lịch của tôi: tháng, ca + giờ, nhãn "Đã đổi", đơn nghỉ / đổi ca liên quan | – |
| FR-LICH-08 | Nguồn lịch M5 cho nghiệp vụ M4 (theo NV × ngày, fallback quy ước) | §11 phân tích (Q-M5-01) |
| FR-DC-01 | NV đề nghị **đổi ca** (A ↔ B, cùng hoặc khác ngày) hoặc **nhường ca** (B đang không làm ngày đó), kèm lý do | BR-DC-01, 02 (Q-M5-12) |
| FR-DC-02 | Người nhận đồng ý / từ chối; chỉ sau khi đồng ý đơn mới vào hộp duyệt TBP | BR-DC-01 |
| FR-DC-03 | TBP duyệt (kiểm lại ràng buộc cho cả hai NV, cập nhật lịch) / từ chối; A hủy khi chưa duyệt | BR-DC-03, 04 |
| FR-DC-04 | Đơn đổi ca hiện trong Đơn của tôi, hộp Duyệt đơn, hàng chờ Dashboard | – |
| FR-LICH-09 | Ô lịch NV nhóm BO chỉ HC ⇄ OFF; NV xoay ca không nhận ca hành chính; ca hành chính không dùng trong mẫu xoay vòng (bổ sung 2026-12-26) | BR-HC-01…06 (Q-M5-36…38) |
| FR-DC-05 | NV nhóm BO không gửi / nhận đổi, nhường ca | BR-HC-05 (Q-M5-37) |

### 3.3 Chấm công (5C)
| Mã | Yêu cầu | BR |
|---|---|---|
| FR-CC-01 | Tải file mẫu import (.xlsx) | BR-CC-03 |
| FR-CC-02 | Import file: kiểm từng dòng, nhập dòng hợp lệ, ghi đè theo NV + ngày, báo cáo dòng lỗi (số dòng, cột, mã lỗi) | BR-CC-01, 02 |
| FR-CC-03 | Lịch sử import: người, thời điểm, tên file, số dòng hợp lệ / lỗi, xem lỗi | BR-CC-03 |
| FR-CC-04 | Nhập tay giờ vào / ra cho một ngày công, lý do bắt buộc | BR-CC-04 |
| FR-CC-05 | Tính ngày công theo engine (02 §4) sau mọi sự kiện thay đổi; job đêm; HR / TBP tính lại theo khoảng | 02 §4.6 |
| FR-CC-06 | Bảng chấm công ngày theo bộ phận × khoảng: ca, giờ vào / ra, muộn, sớm, giờ làm, giờ đêm, OT phát sinh, trạng thái (màu), cảnh báo; chi tiết từng ngày (log, nguồn) | – |
| FR-CC-07 | Công của tôi: lịch tháng tô màu, tổng công / muộn / sớm, mở giải trình | – |
| FR-CC-08 | Bổ sung đơn nghỉ từ ngày công: NV (Công của tôi) / TBP (bảng chấm công ngày, đơn hộ) mở form đơn nghỉ M4 điền sẵn ngày `VangKhongPhep` / `ThieuCham`; đơn hồi tố theo quy tắc M4 (lý do, W7002); đơn cả ngày cho ngày có log đủ ⇒ W8042 | Q-M5-28, Q-M5-29, 02 §12 |
| FR-GT-01 | NV gửi giải trình cho ngày công của mình (trạng thái ThieuCham / DiMuon / VeSom / VangKhongPhep) trong hạn, giờ đề nghị + lý do | BR-GT-01, 03 |
| FR-GT-02 | TBP duyệt ⇒ ghi log nguồn Giải trình, tính lại; từ chối có lý do; NV hủy khi chưa duyệt | BR-GT-02 |
| FR-GT-03 | Giải trình hiện ở Đơn của tôi, hộp Duyệt đơn, Dashboard | – |
| FR-OT-01 | Xác nhận giờ OT (M4) gợi ý giờ theo giờ quét; nhập vượt giờ quét ⇒ cảnh báo, ghi chú bắt buộc | §12 phân tích (Q-M5-07) |
| FR-OT-02 | Ngày công làm ca vào ngày lễ / có mặt ngày OFF chưa có phiếu OT ⇒ cảnh báo, nút lập phiếu OT điền sẵn | Q-M5-08 |
| FR-OT-03 | Phiếu OT bổ sung từ ngày công (điền sẵn giờ quét ngoài ca); NV / TBP giữ hạn 3 ngày (E7011); HR lập quá hạn khi kỳ mở, lý do bắt buộc, W8056; vượt trần vẫn chặn | Q-M5-32, Q-M5-33, 02 §12 |

### 3.4 Bảng công & chốt (5D)
| Mã | Yêu cầu | BR |
|---|---|---|
| FR-BC-01 | Tổng hợp bảng công kỳ (toàn KS hoặc bộ phận) theo 02 §7.1; tính lại được khi kỳ mở | BR-BC-01 |
| FR-BC-02 | Xem bảng công: NV × cột công / giờ / OT, cảnh báo (thiếu lịch, thiếu chấm, làm lễ chưa phiếu); lọc bộ phận; xuất Excel | – |
| FR-BC-03 | TBP xác nhận bảng công bộ phận; dữ liệu đổi sau xác nhận ⇒ tự hủy xác nhận, báo TBP | BR-BC-02 |
| FR-BC-04 | HR chốt kỳ (một thao tác cho cả đơn từ M4 và bảng công) khi đủ điều kiện; quá hạn xác nhận: chốt thay kèm lý do | BR-BC-03 (Q-M5-09, 11) |
| FR-BC-05 | Mở khóa kỳ (lý do bắt buộc): bảng công về nháp, xóa xác nhận bộ phận, lịch về đã công bố | BR-BC-04 (Q-M5-10) |
| FR-BC-06 | Đối soát bảng công với nguồn M4 / M5 (ĐS-01..08): xem / xuất Excel; ĐS-01..03 lệch chặn chốt (E8054) | Q-M5-34, Q-M5-35, 02 §7.5 |
| FR-DASH-01 | Hàng chờ Dashboard: đổi ca chờ tôi đồng ý / chờ duyệt, giải trình chờ duyệt, bảng công chờ xác nhận / chờ chốt | – |

## 4. Quy tắc nghiệp vụ

Định nghĩa đầy đủ ở phân tích §6–§13. Tóm tắt:

| Mã | Quy tắc |
|---|---|
| BR-CA-01 | Mã ca duy nhất; ca thường 1 đoạn, ca gãy 2 đoạn, ca nghỉ 0 đoạn |
| BR-CA-02 | Đoạn không chồng nhau; ca ≤ 24h; giờ kết thúc < bắt đầu ⇒ qua nửa đêm; ca thuộc ngày bắt đầu |
| BR-CA-03 | Giờ chuẩn = Σ đoạn − nghỉ giữa ca không tính công ⚖️ (Q-M5-15); giờ đêm = phần giao 22:00–06:00 |
| BR-CA-04 | Ca đã dùng chỉ ngừng, không xóa; sửa không tác động kỳ đã chốt |
| BR-CA-05 | Ca có bộ phận chỉ dùng cho NV bộ phận đó / NV được điều động sang |
| BR-MX-01 | Mẫu có đúng N chi tiết, mỗi ngày 1 ca |
| BR-MX-02 | Ca của kíp ngày d = chi tiết `((d − NgayBatDauChuKy) mod N) + 1` |
| BR-MX-03 | NV ≤ 1 kíp; cùng bộ phận; chỉ nhóm Xoay ca, đang làm |
| BR-DB-01 / 02 | Định biên theo bộ phận × ca × loại ngày; đếm theo bộ phận làm việc, trừ nghỉ cả ngày đã duyệt; thiếu ⇒ ⚠️ |
| BR-LICH-01 | Sinh theo mẫu không ghi đè dòng đã công bố / phân tay (trừ khi chọn ghi đè nháp) |
| BR-LICH-02 | BO: HC T2–T6, OFF T7 / CN và ngày lễ (theo `LichQuyUoc.PhanLoai`), công bố luôn |
| BR-LICH-03 | Mỗi NV mỗi ngày ≤ 1 dòng lịch |
| BR-LICH-04 / 05 / 06 | Công bố; sửa sau công bố có phân quyền theo ngày + ghi vết; chốt ⇒ khóa |
| RB-01…RB-11 | Ràng buộc phân / đổi ca (phân tích §9.3): ⛔ trùng giờ, < 12h, nghỉ cả ngày đã duyệt, ngoài thời gian làm việc, HĐ chưa hiệu lực, kỳ đã chốt, ca bộ phận khác; ⚠️ chứng chỉ hết hạn, nghỉ tuần, trần OT, định biên |
| BR-DC-01…04 | Đổi / nhường ca: cùng bộ phận, đã công bố, ngày ≥ hôm nay, kỳ mở; B đồng ý trước; kiểm lại ràng buộc khi duyệt |
| BR-CC-01…04 | Import kiểm từng dòng, ghi đè theo NV + ngày, lịch sử, tối đa 10.000 dòng; nhập tay có lý do; kỳ đã chốt chặn |
| BR-NC-01 | Ghép log theo cửa sổ quanh mốc ca (02 §4.2) |
| BR-NC-02 | Muộn / sớm: trong dung sai = 0, vượt ⇒ toàn bộ (Q-M5-03) |
| BR-NC-03 | Ưu tiên trạng thái: Lễ > Nghỉ có đơn > chấm công (02 §4.4) |
| BR-NC-04 | Số công làm = số công quy đổi của ca khi đủ vào / ra (không giảm vì muộn – Q-M5-05) |
| BR-NC-05 | OT phát sinh không phiếu chỉ hiển thị (Q-M5-06) |
| BR-NC-06 | Kỳ đã chốt không tính lại |
| BR-GT-01…03 | Giải trình: trạng thái hợp lệ, hạn 3 ngày + trước chốt, 1 đơn chờ / ngày công, duyệt ⇒ log Giải trình |
| BR-BC-01…04 | Tổng hợp, xác nhận (tự hủy khi dữ liệu đổi), chốt hợp nhất, mở khóa xóa xác nhận |
| BR-NL-01 | Nguồn lịch theo NV × ngày, fallback quy ước; đơn / phiếu đã lưu không tính lại (Q-M5-01) |

### 4.1 Bổ sung 2026-12-26 (Q-M5-36…46)

| Mã | Quy tắc |
|---|---|
| BR-HC-01…06 | Ca hành chính là ca cố định của khối BO (`Ca.LaCaHanhChinh`); không vào mẫu xoay vòng (E8043); BO chỉ HC / OFF, xoay ca không nhận HC, BO ngày lễ chỉ OFF (E8044); BO không đổi ca (E8045); BO > 5 ngày HC / tuần ISO ⇒ W8043. Chi tiết [analyze/lich-hanh-chinh-ca-co-dinh-api-analysis.md](analyze/lich-hanh-chinh-ca-co-dinh-api-analysis.md) |
| BR-MUA, BR-DX, BR-DM | Định biên theo mùa × loại ngày, đề xuất từ kế hoạch bán phòng và định mức năng suất (P80), hiệu chỉnh thống kê – đợt 5F, [analyze/dinh-bien-theo-mua-tu-dong-api-analysis.md](analyze/dinh-bien-theo-mua-tu-dong-api-analysis.md) |
| BR-TD-01…06 | Phân ca tự động lập bản nháp, không phá ⛔, không ghi đè phân tay / đã công bố – đợt 5F, [analyze/phan-ca-tu-dong-api-analysis.md](analyze/phan-ca-tu-dong-api-analysis.md) |

## 5. Từ điển dữ liệu form

### 5.1 Form ca (`/ca-lich/ca/tao`, `/ca-lich/ca/:id/sua`)
| Trường | Kiểu | Bắt buộc | Kiểm tra |
|---|---|---|---|
| Mã | text ≤ 10 | ✅ | Chữ / số, duy nhất (E8001) |
| Tên | text ≤ 100 | ✅ | – |
| Bộ phận | combobox | | Trống = dùng chung (chỉ HR / Admin) |
| Ca nghỉ (OFF) | checkbox | | Bật ⇒ ẩn đoạn giờ |
| Đoạn 1: từ – đến | `WinTimePicker` (bước 15') | ✅ (ca làm) | Khác nhau |
| Đoạn 2: từ – đến | `WinTimePicker` | | Không chồng đoạn 1 (E8002); tổng ≤ 24h (E8003) |
| Nghỉ giữa ca (phút) | number 0–180 | | – |
| Nghỉ giữa ca tính công | checkbox | | Mặc định bật ⚖️ |
| Số công quy đổi | number 0–2, 2 số lẻ | ✅ | Lệch giờ chuẩn / 8 ⇒ W8001 |
| Dung sai muộn / sớm (phút) | number 0–60 | | – |
| Màu | bảng màu | | – |

### 5.2 Form mẫu xoay vòng
| Trường | Kiểu | Bắt buộc | Kiểm tra |
|---|---|---|---|
| Mã, tên, bộ phận | như ca | ✅ mã, tên | Mã duy nhất (E8004) |
| Chu kỳ (ngày) | number 1–31 | ✅ | – |
| Ca ngày 1..N | chọn ca (cùng bộ phận hoặc dùng chung) | ✅ mọi ngày | Thiếu ngày ⇒ E8005 |

### 5.3 Form kíp
| Trường | Kiểu | Bắt buộc | Kiểm tra |
|---|---|---|---|
| Mã, tên | text | ✅ | Mã duy nhất trong bộ phận (E8006) |
| Bộ phận, mẫu | combobox | ✅ | Mẫu cùng bộ phận hoặc dùng chung |
| Ngày bắt đầu chu kỳ | `WinDatePicker` | ✅ | – |
| Nhân viên | chọn nhiều | | Xoay ca, đang làm, cùng bộ phận (E8007) |

### 5.4 Sinh lịch
| Trường | Kiểu | Bắt buộc | Kiểm tra |
|---|---|---|---|
| Bộ phận | combobox | ✅ | Phạm vi |
| Kíp | chọn nhiều | | Trống = mọi kíp bộ phận |
| Từ – đến ngày | `WinDatePicker` | ✅ | ≤ 62 ngày (E8010); kỳ mở |
| Ghi đè bản nháp | checkbox | | – |

### 5.5 Đề nghị đổi / nhường ca
| Trường | Kiểu | Bắt buộc | Kiểm tra |
|---|---|---|---|
| Ca của tôi | chọn dòng lịch đã công bố, ngày ≥ hôm nay | ✅ | – |
| Hình thức | radio Đổi ca / Nhường ca | ✅ | – |
| Người nhận | combobox NV cùng bộ phận | ✅ | ≠ mình (E8014) |
| Ca của người nhận (đổi ca) | chọn dòng lịch của B | ✅ khi đổi | – |
| Lý do | textarea ≤ 500 | ✅ | – |

### 5.6 Nhập tay / Giải trình
| Trường | Kiểu | Bắt buộc | Kiểm tra |
|---|---|---|---|
| Ngày công | cố định (mở từ dòng) | ✅ | Kỳ mở (E7005 dùng lại) |
| Giờ vào / Giờ ra | `WinDatePicker` + `WinTimePicker` (ngày mặc định theo ca, ra có thể hôm sau) | ≥ 1 | Ra > vào (E8021) |
| Lý do | textarea ≤ 500 | ✅ | – |

### 5.7 Import
| Trường | Kiểu | Bắt buộc | Kiểm tra |
|---|---|---|---|
| Tệp | .xlsx ≤ 5 MB | ✅ | Đúng mẫu cột (E8017), ≤ 10.000 dòng (E8018) |

## 6. Yêu cầu phi chức năng

| Mã | Yêu cầu |
|---|---|
| NFR-01 | Lưới lịch 60 NV × 31 ngày tải ≤ 2 s; phân ca lô 500 ô ≤ 3 s |
| NFR-02 | Import 10.000 dòng ≤ 30 s, xử lý tuần tự trong một giao dịch theo lô; lỗi một dòng không hủy cả file |
| NFR-03 | Tính lại ngày công 300 NV × 31 ngày ≤ 20 s (job / nút tính lại) |
| NFR-04 | Log lưu UTC; ngày công, lịch theo ngày địa phương (`NgayGio`, Asia/Ho_Chi_Minh) |
| NFR-05 | Mọi thay đổi lịch / log / ngày công / chốt có audit (người, thời điểm, lý do) |
| NFR-06 | Kỳ đã chốt: không thao tác nào đổi dữ liệu kỳ (BE chặn, không dựa FE) |
| NFR-07 | i18n vi / en / fr; mã thông báo dải 8xxx; file ≤ 300 dòng, không `any` |
| NFR-08 | Truy vấn danh sách có phân trang / giới hạn khoảng ngày; resolver quan hệ dùng DataLoader `[Cost(1)]` (bài học HC0047 M4) |
