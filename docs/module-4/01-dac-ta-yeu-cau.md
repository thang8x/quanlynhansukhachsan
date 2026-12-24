# 01 – Đặc tả yêu cầu (SRS) – Module 4

> Nguồn: PRD v0.12 §6 · Phân tích [analyze/khai-quat-chuc-nang-dot-4c.md](analyze/khai-quat-chuc-nang-dot-4c.md) (BR-* giữ nguyên mã) · Trạng thái: **chờ duyệt** (2026-12-23)
> ⚖️ = chờ pháp chế / HR xác nhận trước UAT. Mọi con số là **tham số** (03 §4), không viết cứng.

## 1. Tác nhân

Phạm vi: T = toàn khách sạn, B = bộ phận, C = cá nhân.

| Tác nhân | Quyền chính | Việc trong M4 |
|---|---|---|
| Nhân viên (NV) | `DON.XEM` C, `DON.TAO` C | Gửi / hủy đơn nghỉ của mình, đăng ký OT, xem số dư và sổ bút toán của mình |
| Trưởng bộ phận (TBP) | `DON.XEM` B, `DON.TAO` B, `DON.DUYET` B | Lập phiếu OT cho NV bộ phận, duyệt cấp 1, xác nhận giờ OT, khai báo ngày nghỉ tuần NV xoay ca, xem số dư bộ phận |
| HR | `DON.*` T, `DON.DUYET_CAP2` T, `PHEP.QUAN_LY` T *(mới)*, `BANG_CONG.CHOT` / `MO_KHOA` T | Cấu hình loại nghỉ / ngày lễ / định mức, lập đơn hộ, duyệt cấp 1 toàn KS và cấp 2, điều chỉnh số dư, nhập số dư đầu kỳ, chốt / mở kỳ đơn từ |
| GM | `DON.XEM` T, `DON.DUYET_CAP2` T | Duyệt cấp 2 |
| Kế toán | `DON.XEM` T | Xem báo cáo giờ OT, tổng hợp tháng, xuất Excel |
| Hệ thống (job) | – | Cấp phép năm, tích lũy năm đầu, hủy phép tồn, nghỉ bù lễ trùng ngày nghỉ tuần, hết hạn nghỉ bù |

## 2. Danh sách use case

| UC | Tên | Tác nhân | Đợt |
|---|---|---|---|
| UC-01 | Quản lý loại nghỉ (thêm, sửa, ngừng) | HR | 4A |
| UC-02 | Quản lý ngày lễ theo năm | HR | 4A |
| UC-03 | Cập nhật định mức phép theo chức danh / NV | HR | 4A |
| UC-04 | Khai báo ngày nghỉ tuần của NV xoay ca | TBP, HR | 4A |
| UC-05 | Xem số dư & sổ bút toán của tôi | NV | 4B |
| UC-06 | Xem số dư NV (bộ phận / toàn KS) | TBP, HR | 4B |
| UC-07 | Điều chỉnh số dư thủ công | HR | 4B |
| UC-08 | Nhập số dư đầu kỳ từ Excel | HR | 4B |
| UC-09 | Cấp phép năm (job + chạy tay) | Hệ thống, HR | 4B |
| UC-10 | Gửi đơn nghỉ (của mình / đơn hộ) | NV, HR | 4C |
| UC-11 | Duyệt / từ chối đơn (cấp 1, cấp 2) | TBP, HR, GM | 4C |
| UC-12 | Hủy / rút ngắn đơn | NV, TBP, HR | 4C |
| UC-13 | Lập phiếu OT (một hoặc nhiều NV) | TBP, NV, HR | 4D |
| UC-14 | Duyệt / từ chối phiếu OT | TBP, HR, GM | 4D |
| UC-15 | Xác nhận giờ OT thực tế | TBP, HR | 4D |
| UC-16 | Báo cáo giờ OT | TBP, HR, GM, Kế toán | 4D |
| UC-17 | Đổi phiếu OT sang nghỉ bù | NV, TBP | 4E |
| UC-18 | Chốt / mở khóa kỳ đơn từ | HR | 4E |
| UC-19 | Xem / xuất tổng hợp nghỉ & OT tháng | HR, Kế toán | 4E |
| UC-20 | Xem lịch nghỉ phép (Gantt / danh sách) | NV (của mình), TBP, HR, GM | 4C |
| UC-21 | Đổi thời gian đơn chưa duyệt (kéo thả trên thẻ hoặc hộp thoại) | NV, HR (đơn hộ) | 4C |

## 3. Yêu cầu chức năng

### 3.1 Nền tảng (4A)
| Mã | Yêu cầu | BR |
|---|---|---|
| FR-NP-01 | Danh mục loại nghỉ cấu hình: mã (bất biến), tên, nhóm, trả lương, quỹ trừ, đơn vị tối thiểu, giới hạn / sự kiện, cách đếm ngày, cần giấy tờ, cần cấp 2 khi > N ngày, thứ tự, trạng thái. Seed 13 loại theo PRD §6.1; loại đã dùng chỉ được ngừng, không xóa | BR-NP-01…04 |
| FR-CH-01 | Danh mục ngày lễ theo năm: ngày (duy nhất), tên, loại (theo luật / nghỉ bù lễ / công ty). Ngày lễ theo luật rơi vào T7 / CN ⇒ cảnh báo, gợi ý ngày nghỉ bù lễ. Không sửa / xóa ngày thuộc kỳ đã chốt | BR-CH-01, 02 |
| FR-CH-02 | Ngày nghỉ tuần khai báo cho NV xoay ca: TBP (B) / HR (T) đánh dấu từng ngày là *nghỉ tuần* hoặc *làm việc*, ghi đè lịch quy ước | BR-CH-03 |
| FR-PN-01 | Định mức phép: cơ bản theo chức danh (12 / 14 / 16), ghi đè theo NV; hiển thị định mức năm dự kiến gồm thâm niên | BR-PN-01, 02 |
| FR-CH-03 | Tham số M4 (03 §4) hiển thị trong cấu hình hệ thống, sửa theo ngày hiệu lực | – |

### 3.2 Quỹ phép & số dư (4B)
| Mã | Yêu cầu | BR |
|---|---|---|
| FR-PN-02 | Job cấp phép năm 01/01 cho NV đủ 12 tháng; job ngày 01 hằng tháng tích lũy cho NV năm đầu; cuối năm làm tròn. HR chạy tay cho một NV / toàn KS, kết quả không trùng | BR-PN-02…04, BR-CN-01 |
| FR-PN-03 | Job 01/04 hủy phép tồn năm trước, chạy lặp không hủy thêm | BR-CN-02, 03 |
| FR-PN-04 | Điều chỉnh số dư thủ công (±, quỹ, năm phép, hạn, lý do bắt buộc) | BR-PN-03, BR-SD-02 |
| FR-PN-07 | Nhập số dư đầu kỳ từ Excel (mẫu tải về, báo dòng lỗi, nhập tất cả hoặc không) | BR-SD-03 |
| FR-PN-06 | Số dư: phép năm (định mức / đã dùng / chờ duyệt / còn lại, tách tồn năm trước kèm hạn), nghỉ bù (còn lại theo hạn, dự kiến, sắp hết hạn); sổ bút toán lọc theo quỹ / năm | BR-PN-07, BR-SD-01 |
| FR-DB-01 | Thẻ cá nhân Dashboard: phép còn lại, nghỉ bù còn lại, giờ sắp hết hạn ≤ 30 ngày | – |

### 3.3 Đơn nghỉ (4C)
| Mã | Yêu cầu | BR |
|---|---|---|
| FR-NP-02 | Gửi đơn: chọn loại, từ ngày – đến ngày, buổi bắt đầu / kết thúc (cả ngày / buổi sáng / buổi chiều) hoặc số giờ (nghỉ bù), lý do, đính kèm. Hệ thống tự tính và hiển thị từng ngày (`tinhSoNgayNghi`), số dư sau đơn, cấp duyệt | BR-DN-01…06 |
| FR-NP-08 | HR lập đơn hộ cho NV bất kỳ; đơn ghi người lập | BR-DN-12 |
| FR-NP-03 | Duyệt / từ chối cấp 1, cấp 2; từ chối bắt buộc lý do; duyệt nhiều đơn một lần ở hàng chờ | BR-DN-06, 07, 11 |
| FR-NP-04 | Hủy đơn (NV trước ngày nghỉ; TBP / HR sau khi đã bắt đầu, có lý do); rút ngắn đơn đang nghỉ (đổi ngày kết thúc) | BR-DN-08, BR-CN-03 |
| FR-NP-05 | Danh sách đơn (lọc NV, bộ phận, loại, trạng thái, khoảng ngày; phân trang); Đơn của tôi; chi tiết đơn kèm lịch sử duyệt và bút toán | – |
| FR-NP-09 | Bổ sung giấy tờ sau khi gửi (đơn chưa thuộc kỳ đã chốt) | BR-NP-03 |
| FR-NP-10 | Đơn BHXH / không lương được duyệt làm tháng có ≥ 14 ngày làm việc nghỉ ⇒ sinh biến động BHXH tạm dừng / tăng lại `ChoKeKhai` | BR-NP-04, BR-DN-13 |
| FR-NP-11 | Lịch nghỉ phép: chế độ Gantt (hàng NV × cột ngày, thanh = đơn, nền lễ / nghỉ tuần theo NV, hàng tổng số người nghỉ / ngày) và chế độ danh sách (nhóm theo tuần); lọc bộ phận, loại, trạng thái, khoảng ≤ 93 ngày, tìm NV; phạm vi theo `DON.XEM` | – |
| FR-NP-12 | Đổi thời gian đơn *Chờ duyệt* / *Chờ GM duyệt* bằng kéo thả thẻ (dời, kéo mép) hoặc hộp thoại; xem trước rồi xác nhận | BR-DN-14 |
| FR-DB-02 | Hàng chờ Dashboard loại `NghiPhep`, `TangCa`: đúng cấp người xem, sắp theo ngày bắt đầu, duyệt nhanh | – |

### 3.4 Tăng ca (4D)
| Mã | Yêu cầu | BR |
|---|---|---|
| FR-OT-01 | Lập phiếu OT cho một hoặc nhiều NV cùng khung giờ (mỗi NV một phiếu); NV tự đăng ký cho mình. Gồm ngày, giờ từ – đến (qua đêm được), lý do, hình thức bù | BR-OT-01, 02 |
| FR-OT-02 | Xem trước phân đoạn: các đoạn theo ngày lịch / loại ngày / đêm, hệ số, giờ quy đổi; giờ OT tháng / năm sau phiếu và % trần | BR-OT-08…10 |
| FR-OT-03 | Kiểm trần ngày / tháng / năm: vượt ⇒ chặn; ≥ 80% ⇒ cảnh báo và cấp 2 | BR-OT-04…07 |
| FR-OT-04 | Duyệt / từ chối phiếu (chung luồng đơn) | BR-DN-07 |
| FR-OT-05 | Xác nhận giờ thực tế (từ – đến nằm trong khoảng đã duyệt) ⇒ phân đoạn lại theo giờ công nhận | BR-OT-03 |
| FR-OT-06 | Danh sách phiếu, báo cáo giờ OT theo NV / bộ phận / tháng / loại × đêm, % trần | – |

### 3.5 Nghỉ bù, nghỉ việc, chốt kỳ (4E)
| Mã | Yêu cầu | BR |
|---|---|---|
| FR-NB-01 | Chọn trả tiền / nghỉ bù khi lập phiếu; đổi sang nghỉ bù khi phiếu chưa xác nhận giờ | §10.1 |
| FR-NB-02 | Ghi quỹ nghỉ bù khi xác nhận giờ (giờ × hệ số quy đổi, hạn = ngày OT + 3 tháng); ghi giờ phần chênh cho M6 | BR-NB-06, 07 |
| FR-NB-03 | Đơn nghỉ bù theo giờ, trừ FIFO theo hạn | BR-NB-01, 02 |
| FR-NB-04 | Job hết hạn nghỉ bù ⇒ bút toán chuyển tiền | BR-NB-03 |
| FR-NB-05 | Job lễ theo luật trùng ngày nghỉ tuần của NV xoay ca ⇒ +8h nghỉ bù | BR-NB-08 |
| FR-PN-05 | Áp dụng QĐ thôi việc ⇒ chốt phép / nghỉ bù cần thanh toán, hủy đơn chờ duyệt sau ngày nghỉ | BR-CN-06, BR-NB-04 |
| FR-KY-01 | Chốt kỳ đơn từ theo tháng: chặn nếu còn đơn / phiếu chờ duyệt hoặc phiếu đã duyệt chưa xác nhận giờ; cảnh báo đơn thiếu giấy tờ. Mở khóa có lý do | BR-KY-01…03 |
| FR-KY-02 | Tổng hợp tháng theo NV: ngày nghỉ theo loại, giờ OT theo loại × đêm, giờ nghỉ bù quy đổi / phần chênh / hết hạn; xuất Excel | BR-KY-04 |

## 4. Quy tắc nghiệp vụ

Các BR có mã trong báo cáo phân tích giữ nguyên nội dung, **trừ** chỗ ghi "thay đổi". BR mới đánh số tiếp.

| Mã | Quy tắc | Nguồn |
|---|---|---|
| BR-NP-01…04 | Đếm ngày làm việc bỏ ngày lễ / nghỉ tuần; nghỉ lễ không qua đơn; giấy tờ bổ sung sau; cộng dồn ngày nghỉ BHXH / không lương | Phân tích §5 |
| BR-CH-01 | Mọi loại ngày lễ là ngày nghỉ hưởng lương: không tính vào đơn nghỉ, OT hệ số lễ | PRD §6.0 |
| BR-CH-02 | BO không làm ngày *nghỉ bù lễ*; Xoay ca vẫn làm, ngày *nghỉ bù lễ* với họ là ngày thường | D-M4-05 |
| BR-CH-03 | Lịch quy ước: BO làm T2–T6; Xoay ca làm mọi ngày trừ CN; ngày khai báo ghi đè (chỉ Xoay ca); ngày lễ luôn là ngày nghỉ. Giờ chuẩn ngày = `OT_GIO_CHUAN_NGAY` (8) | D-M4-01 |
| BR-PN-01…07 | Định mức, thâm niên, thời gian không tính, năm đầu, thứ tự trừ tồn trước, tồn chỉ cho ngày ≤ 31/03, không âm | Phân tích §6 |
| BR-CN-01…06 | Chuyển năm không bút toán chuyển; hủy tồn 01/04 idempotent; hoàn đơn sau 31/03 thì hủy ngay; đơn vắt năm; ngoại lệ gộp phép; nghỉ việc | Phân tích §7 |
| BR-DN-01 *(thay đổi)* | Số ngày tính từ `ILichLamViecNguon` (M4: lịch quy ước BR-CH-03). Không còn "dự kiến theo mẫu xoay vòng" – để M5 | D-M4-01 |
| BR-DN-02…08, 10, 11 | Đơn vị ½ ngày / giờ; số dư; trùng đơn; kỳ chốt; cấp 2; không tự duyệt; hủy; lịch sử | Phân tích §8 |
| BR-DN-09 | Đơn được duyệt chặn phân ca – **áp dụng ở M5** | Phân tích §8 |
| BR-DN-12 | Đơn hộ: `NguoiLapId` = HR, `NhanVienId` = NV; HR không duyệt đơn do chính mình lập | Q-4C-08 |
| BR-DN-13 | Tín hiệu BHXH: xét theo tháng; đạt ≥ `BH_NGUONG_TAM_DUNG_NGAY` (14) ngày làm việc nghỉ BHXH / không lương ⇒ tạm dừng từ tháng đó; tháng NV đi làm lại có < 14 ngày nghỉ ⇒ tăng lại. Hủy đơn ⇒ hủy biến động `ChoKeKhai`, đã kê khai ⇒ cảnh báo HR ⚖️ | PRD §7.5 |
| BR-DN-14 | Đổi thời gian đơn chưa duyệt: chỉ người gửi hoặc người lập; kiểm lại toàn bộ như khi gửi (bỏ qua chính đơn khi kiểm trùng); hoàn tạm giữ cũ và tạm giữ mới trong một giao dịch; tính lại cấp 2; đơn *Chờ GM duyệt* quay về *Chờ duyệt*; ghi lịch sử `DoiThoiGian` (cũ → mới). Đơn đã duyệt không đổi được – dùng hủy / rút ngắn | Yêu cầu 2026-12-24 |
| BR-OT-01…07 | Lập phiếu, chỉ công nhận khi có phiếu duyệt, giờ công nhận, trần tháng / năm / ngày, rủi ro Tết | Phân tích §9 |
| BR-OT-03 *(thay đổi)* | Giờ công nhận = khoảng TBP xác nhận, nằm trong khoảng đã duyệt (M4). M5 đối chiếu thêm giờ quét | D-M4-01 |
| BR-OT-08 | Phân đoạn tại 00:00, 22:00, 06:00. Loại ngày theo ngày lịch của đoạn: lễ (mọi loại ngày lễ, trừ *nghỉ bù lễ* với Xoay ca) > nghỉ tuần (BR-CH-03) > ngày thường | D-M4-04 |
| BR-OT-09 | Hệ số đoạn đêm dùng hệ số ban ngày của chính ngày lịch: ngày thường có đoạn OT ban ngày (bất kỳ phiếu nào của NV, đã duyệt / chờ duyệt) ⇒ 150%, không có ⇒ 100% | PRD §6.4 |
| BR-OT-10 | Hệ số lưu snapshot tại lúc duyệt / xác nhận; đổi tham số không làm đổi phiếu cũ | – |
| BR-OT-11 | Phiếu cho nhiều NV: kiểm trần và trùng giờ **từng NV**; NV nào lỗi thì cả lệnh không lưu, trả lỗi kèm tên NV | – |
| BR-OT-12 | Không chồng giờ giữa hai phiếu còn hiệu lực của cùng NV | – |
| BR-NB-01…05 | FIFO, hạn dùng, hết hạn chuyển tiền, nghỉ việc, hủy phiếu đã quy đổi | Phân tích §10 |
| BR-NB-06 | Giờ quỹ = giờ công nhận × `NGHI_BU_HE_SO_QUY_DOI` (1); hạn = `NgayOT` + `NGHI_BU_HAN_THANG` (3) tháng | PRD §6.5 |
| BR-NB-07 | Phần chênh trả tiền = Σ giờ đoạn × (hệ số − 100%); M4 lưu trên đoạn, M6 tính tiền ⚖️ | Q-4C-14 |
| BR-NB-08 | Ngày lễ *theo luật* trùng ngày nghỉ tuần của NV Xoay ca (BR-CH-03) ⇒ +`NGHI_BU_LE_TRUNG_GIO` (8) giờ; khóa nguồn theo ngày lễ, chạy lặp không trùng | Q-4C-16 |
| BR-KY-01 | Kỳ = `KyLuong` của tháng (tạo khi chốt nếu chưa có, từ ngày 01 đến cuối tháng). Ngày chưa thuộc kỳ nào ⇒ coi như mở | D-M4-07 |
| BR-KY-02 | Kỳ `DaChotCong` / `DaKhoa`: chặn gửi / duyệt / hủy / xác nhận giờ của đơn, phiếu có ngày trong kỳ; chặn điều chỉnh số dư có ngày hiệu lực trong kỳ | BR-DN-05 |
| BR-KY-03 | Mở khóa chỉ khi kỳ `DaChotCong` (chưa khóa lương); bắt buộc lý do | – |
| BR-KY-04 | Tổng hợp tháng lấy đơn `DaDuyet` và phiếu đã xác nhận giờ; ngày của đơn tách theo tháng | – |
| BR-SD-01 | Khả dụng = Σ bút toán của quỹ (gồm `TamGiu`) còn hạn tại ngày xét | BR-PN-07 |
| BR-SD-02 | Điều chỉnh không được làm khả dụng âm | – |
| BR-SD-03 | Nhập đầu kỳ chỉ một lần mỗi NV (khóa nguồn `DAUKY`); muốn sửa dùng điều chỉnh | Q-4C-19 |

## 5. Từ điển dữ liệu form

### 5.1 Form gửi đơn nghỉ (`/ca-nhan/don/nghi-phep/tao`, `/don-tu/nghi-phep/tao` – đơn hộ)
| Trường | Bắt buộc | Kiểu | Quy tắc |
|---|---|---|---|
| Nhân viên | Có (đơn hộ) | Chọn NV đang làm | Chỉ hiện với HR |
| Loại nghỉ | Có | Chọn `LoaiNghiPhep` đang dùng | Loại *Nghỉ lễ* không có trong danh sách |
| Từ ngày / Đến ngày | Có | `LocalDate` | Đến ≥ Từ; khoảng ≤ `DON_NGHI_TOI_DA_NGAY` (180) |
| Buổi bắt đầu / kết thúc | Có (loại ½ ngày) | Cả ngày / Sáng / Chiều | Từ = Đến ⇒ chỉ một buổi; loại đơn vị 1 ngày ⇒ khóa "Cả ngày" |
| Số giờ | Có (nghỉ bù) | decimal(5,2) | > 0, bội số 0,5; ≤ giờ chuẩn × số ngày |
| Lý do | Có khi hồi tố | Chuỗi ≤ 500 | – |
| Giấy tờ | Không | Tệp (đuôi / dung lượng theo tham số tệp M2) | Bổ sung sau được |

### 5.2 Form phiếu OT (`/don-tu/tang-ca/tao`, `/ca-nhan/don/tang-ca/tao`)
| Trường | Bắt buộc | Kiểu | Quy tắc |
|---|---|---|---|
| Nhân viên | Có | Chọn nhiều NV bộ phận (TBP), NV toàn KS (HR); NV tự đăng ký: cố định là mình | ≤ 50 NV / lần |
| Ngày OT | Có | `LocalDate` | ≥ hôm nay − `OT_PHIEU_SAU_SO_NGAY` (3); kỳ chưa chốt |
| Giờ bắt đầu / kết thúc | Có | `HH:mm` | Kết thúc ≤ bắt đầu ⇒ sang ngày hôm sau; độ dài 0,5–`OT_TRAN_NGAY_GIO` giờ |
| Hình thức bù | Có | Trả tiền / Nghỉ bù | Mặc định trả tiền |
| Lý do | Có | Chuỗi ≤ 500 | – |

### 5.3 Loại nghỉ · Ngày lễ · Điều chỉnh số dư
- **Loại nghỉ**: mã `^[A-Z0-9_]{2,30}$` duy nhất, tên ≤ 100, nhóm, trả lương (DN / BHXH / không), quỹ trừ (không / phép năm / nghỉ bù), đơn vị (½ ngày / 1 ngày / 1 giờ), giới hạn ngày / sự kiện (null = không giới hạn), đếm ngày (làm việc / lịch), cần giấy tờ, ngưỡng cấp 2 (null = không), thứ tự.
- **Ngày lễ**: ngày, tên ≤ 100, loại.
- **Điều chỉnh số dư**: NV, quỹ, số lượng (≠ 0, 2 chữ số thập phân), năm phép (quỹ phép), ngày hiệu lực, hạn (nghỉ bù), lý do bắt buộc.

## 6. Yêu cầu phi chức năng
- **Toàn vẹn**: gửi / duyệt / hủy đơn, xác nhận giờ, job – mỗi thao tác một giao dịch; dùng `RowVersion` chống ghi đè khi hai người duyệt cùng lúc.
- **Idempotent**: job và nhập đầu kỳ dựa vào khóa `MaNguon` duy nhất; chạy lại / chạy bù ngày lỡ không sinh trùng.
- **Hiệu năng**: `tinhSoNgayNghi`, `xemTruocPhieuOT` < 300 ms; job cấp phép 500 NV < 30 s; tổng hợp tháng 500 NV < 5 s.
- **Bảo mật**: phạm vi B / C kiểm tra ở service; NV không xem đơn người khác; lý do / giấy tờ ốm đau chỉ người có `DON.XEM` phạm vi phù hợp.
- **Thời gian**: ngày nghiệp vụ `LocalDate`; thời điểm OT lưu UTC, tính phân đoạn theo múi giờ khách sạn (`Asia/Ho_Chi_Minh`).
- **i18n**: mọi nhãn và mã thông báo vi / en / fr; BE chỉ trả mã.
- **Giao diện**: Windows 11 Fluent (skill `win11-fluent-ui`), dùng lại component Win* hiện có; form gửi đơn dùng tốt trên điện thoại.
