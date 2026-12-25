# 07 – Kế hoạch kiểm thử – Module 4

> Căn cứ: [01](01-dac-ta-yeu-cau.md)–[06](06-ke-hoach-trien-khai.md) · Kết quả kiểm thử ghi vào `docs/tests/module-4/{chức năng}/` (CLAUDE.md §10) · Trạng thái: **chờ duyệt** · v0.13 (2026-12-24): §2.2a kỳ phép năm, TC-PN-06/08 đổi theo BR mới

## 1. Phạm vi & chiến lược
- **Đơn vị (xUnit)**: lịch quy ước, phân bổ số dư, định mức / thâm niên / làm tròn, engine phân đoạn OT, kiểm trần – hàm thuần, dữ liệu bảng.
- **Tích hợp (xUnit + SQLite / SQL Server test như M3)**: service + DbContext, giao dịch, `RowVersion`, khóa nguồn, job theo ngày giả lập.
- **GraphQL**: payload `{ketQua, loi}`, mã lỗi, phân quyền & phạm vi (NV / TBP / HR / GM / Kế toán).
- **FE (Vitest)**: form, xem trước, hộp thoại, i18n đủ khóa, hiển thị theo `thaoTac`.
- **E2E (Playwright, DB `HotelHR_E2E`)**: luồng nghiệp vụ chính (§4).
- Không chạy kiểm thử phá dữ liệu trên Production; E2E chỉ trên `HotelHR_E2E`.

## 2. Test case ↔ FR

### 2.1 Nền tảng
| TC | FR / BR | Kịch bản | Kỳ vọng |
|---|---|---|---|
| TC-CH-01 | FR-NP-01 | Tạo loại trùng mã | E7001 |
| TC-CH-02 | FR-NP-01 | Ngừng loại đã dùng; gửi đơn loại đó | Ngừng OK; gửi ⇒ E7010; đơn cũ không đổi |
| TC-CH-03 | FR-CH-01 | Thêm ngày lễ theo luật vào CN | Lưu OK + W7008 gợi ý T2 |
| TC-CH-04 | FR-CH-01 | Xóa ngày lễ thuộc kỳ đã chốt / đã có đoạn OT | E7005 / E7025 |
| TC-CH-05 | BR-CH-03 | Lịch BO tuần có lễ T4 | T2, T3, T5, T6 làm; T4 lễ; T7, CN nghỉ tuần |
| TC-CH-06 | BR-CH-02/03 | Xoay ca: CN đi làm (khai báo), T3 nghỉ (khai báo); ngày *nghỉ bù lễ* | CN làm, T3 nghỉ tuần; ngày nghỉ bù lễ = làm việc |
| TC-CH-07 | FR-CH-02 | TBP khai báo cho NV bộ phận khác / NV nhóm BO | KHONG_DU_QUYEN / DU_LIEU_KHONG_HOP_LE |

### 2.2 Quỹ phép & số dư
| TC | FR / BR | Kịch bản | Kỳ vọng |
|---|---|---|---|
| TC-PN-01 | FR-PN-02 | NV vào 15/03/2022, định mức 12, job 01/01/2026 | `CapPhep` 12, NamPhep 2026, hạn 31/03/2027 |
| TC-PN-02 | BR-PN-02 | Cùng NV, 01/01/2027 (tròn 5 năm 15/03) | 12 + 0,75 ⇒ làm tròn 13 |
| TC-PN-03 | BR-PN-04 | NV vào 15/07/2026: tháng 7 có ≥ ½ ngày làm việc | Tích lũy tháng 7–12 = 6 × 1 = 6; cuối năm làm tròn 6 |
| TC-PN-04 | BR-PN-04 | NV vào 25/07 (tháng 7 < ½) | Tháng 7 không cấp |
| TC-PN-05 | FR-PN-02 | Chạy job 01/01 hai lần; `capPhepNam` tay sau job | Không bút toán trùng (`CAP:{N}`) |
| TC-PN-06 *(đổi v0.13)* | FR-PN-03 | 01/04: tồn 2 ngày, kỳ chưa chốt tồn, chạy job 2 lần | Không `HuyPhepTon`; một nhắc W7010 / ngày; tồn không còn được phân bổ |
| TC-PN-07 | BR-PN-05/06 | Đơn 30/03–02/04/2027 (tồn 4) | 30–31/03 trừ tồn 2026; 01–02/04 trừ 2027 |
| TC-PN-08 *(đổi v0.13)* | BR-CN-03 | Hủy đơn đó ngày 05/04, kỳ 2026 chưa chốt tồn | `HoanLai` tồn (chờ quy đổi khi chốt tồn); phần 2027 hoàn bình thường |
| TC-PN-09 | BR-CN-04 / Q-4C-07 | Đơn 29/12/2026–05/01/2027 khi chưa cấp 2027, quỹ 2026 đủ / không đủ | Đủ ⇒ OK; thiếu ⇒ E7023 |
| TC-PN-10 | FR-PN-04 | Điều chỉnh −5 khi khả dụng 3 | E7002 |
| TC-PN-11 | FR-PN-07 | Tệp đầu kỳ có 1 dòng mã NV sai | E7024 kèm số dòng, không nhập dòng nào |
| TC-PN-12 | BR-SD-03 | Nhập đầu kỳ lần 2 cho cùng NV | Dòng đó lỗi trùng |
| TC-PN-13 | FR-PN-06 | Số dư khi có 1 đơn chờ 2 ngày | `choDuyet` 2, `conLai` đã trừ |

### 2.2a Kỳ phép năm *(v0.13 – [analyze/ky-phep-nam.md](analyze/ky-phep-nam.md) §12)*
| TC | FR / BR | Kịch bản | Kỳ vọng |
|---|---|---|---|
| TC-KP-01 | BR-KP-01 | Job cấp phép năm N chạy 2 lần | Đúng một `KyPhepNam` N, `Mo`, `HanTon` = 31/03/N+1 |
| TC-KP-02 | FR-PN-08 | Chốt năm khi kỳ đơn từ 12/N chưa chốt công | E7032, không có ảnh chụp |
| TC-KP-03 | FR-PN-08 | Chốt năm hợp lệ (NV ví dụ: định mức 12, dùng 8) | Ảnh chụp `DinhMuc 12, DaCap 12, DaDung 8, TonChuyen 4`; không bút toán mới |
| TC-KP-04 | BR-KP-04 | `dieuChinhSoDuNghi` / `nhapSoDuDauKy` với `NamPhep = N` sau chốt năm | E7031 |
| TC-KP-05 | BR-KP-05 | Chốt tồn trước `HanTon` | E7029 |
| TC-KP-06 | FR-PN-09 | Dùng 1 ngày tồn 10/02, chốt tồn 02/04 chọn kỳ 04 | `QuyDoiTienPhepTon −3` (`QDT:N`), `TonDaDung 1`, `TonQuyDoiTien 3`; chốt lần 2 ⇒ E7029, không ghi thêm |
| TC-KP-07 | BR-KP-06 | NV có bút toán hạn riêng 30/06 | Bỏ qua khi chốt tồn, nằm trong danh sách gia hạn riêng |
| TC-KP-08 | BR-CN-03 (thay đổi) | Hủy đơn đã trừ tồn sau khi chốt tồn | `HoanLai +1` + `QuyDoiTienPhepTon −1` gắn kỳ lương đang mở |
| TC-KP-09 | BR-KP-07 | Mở lại khi kỳ lương nhận đã `DaKhoa` | E7030 |
| TC-KP-10 | BR-KP-07 | Mở lại hợp lệ, thiếu lý do / có lý do | E7026 / bút toán `QDT` bị đảo bằng `DieuChinh`, kỳ về `DaChotNam`, có nhật ký |
| TC-KP-11 | FR-PN-03 (thay đổi) | Hôm nay > `HanTon`, kỳ chưa chốt tồn, đơn có ngày sau hạn | Job ghi W7010, không ghi `HuyPhepTon`; đơn không trừ vào tồn |
| TC-KP-12 | BR-CN-06 | NV nghỉ việc trước chốt tồn | Không có dòng quy đổi (đã `ThanhToanNghiViec`) |
| TC-KP-13 | Quyền | TBP / NV gọi `chotTonPhep` | Bị chặn `PHEP.QUAN_LY` |

### 2.3 Đơn nghỉ & duyệt
| TC | FR / BR | Kịch bản | Kỳ vọng |
|---|---|---|---|
| TC-DN-01 | BR-DN-01 | BO nghỉ T6–T2 (qua cuối tuần) | 2 ngày |
| TC-DN-02 | BR-DN-02 | Phép năm T4 buổi chiều → T5 buổi sáng | 1 ngày (0,5 + 0,5) |
| TC-DN-03 | BR-DN-02 | KET_HON chọn buổi sáng | E7009 |
| TC-DN-04 | BR-DN-03 | KET_HON 4 ngày | E7003 |
| TC-DN-05 | BR-DN-04 | Đơn sáng 10/02 rồi đơn cả ngày 10/02; đơn chiều 10/02 | E7004; chiều OK |
| TC-DN-06 | BR-DN-05 | Gửi / duyệt / hủy đơn thuộc kỳ đã chốt | E7005 |
| TC-DN-07 | BR-DN-05 | Hồi tố không lý do / có lý do | E7026 / OK + W7002 |
| TC-DN-08 | BR-DN-06 | Phép năm 6 ngày | `CanDuyetCap2`; TBP duyệt ⇒ `ChoGMDuyet`; GM duyệt ⇒ `DaDuyet` |
| TC-DN-09 | BR-DN-07 | TBP duyệt đơn của chính mình; GM duyệt cấp 2 đơn mình đã duyệt cấp 1 (GM có cả hai quyền) | E7007 |
| TC-DN-10 | BR-DN-12 | HR lập hộ rồi tự duyệt | E7007 |
| TC-DN-11 | BR-DN-08 | NV hủy đơn đã duyệt khi đã bắt đầu nghỉ | E7022; TBP hủy có lý do OK |
| TC-DN-12 | FR-NP-04 | Rút ngắn 5 → 3 ngày | `HoanLai` 2 ngày, `DonNghiPhepNgay` còn 3 |
| TC-DN-13 | 02 §3.2 | Hai đơn gửi đồng thời, mỗi đơn 3 ngày, khả dụng 4 | Một thành công, một E7002 |
| TC-DN-14 | 02 §4.3 | Hai người duyệt cùng lúc | Người sau lỗi xung đột |
| TC-DN-15 | FR-NP-03 | Duyệt nhiều 3 đơn, 1 đơn thiếu số dư | 2 thành công, 1 E7002; N7003 |
| TC-DN-16 | BR-DN-13 | Không lương 14 ngày làm việc trong tháng 3 | Biến động `TamDungKhongLuong` tháng 3 + W7007; tháng 4 đi làm ⇒ `TangLai` |
| TC-DN-17 | BR-DN-13 | Hủy đơn ở TC-DN-16 | Biến động `ChoKeKhai` bị hủy |
| TC-DN-18 | Phạm vi | TBP FO xem đơn NV HK; NV xem đơn NV khác | `chiTietDonNghi` = null |
| TC-DN-19 | BR-CH-01 | THAI_SAN_SINH_CON 01/04–30/09 | Đếm ngày lịch (183) |
| TC-DN-20 | BR-DN-14 | NV đổi đơn chờ duyệt 3 ngày sang 2 ngày khác | Tạm giữ cũ hoàn, tạm giữ mới 2; lịch sử `DoiThoiGian` |
| TC-DN-21 | BR-DN-14 | Đổi đơn *Chờ GM duyệt* xuống còn 4 ngày | Về `ChoDuyet`, `CanDuyetCap2` = false, W7009 |
| TC-DN-22 | BR-DN-14 | TBP đổi đơn của NV; NV đổi đơn đã duyệt | KHONG_DU_QUYEN; E7006 |
| TC-DN-23 | BR-DN-14 | Dời đơn sang ngày chồng đơn khác / sang kỳ đã chốt / từ kỳ đã chốt | E7004 / E7005 / E7005 |
| TC-DN-24 | BR-DN-14 | Dời đơn khi số dư chỉ đủ nhờ hoàn tạm giữ của chính đơn | Thành công (không báo E7002) |
| TC-DN-25 | FR-NP-11 | `lichNghiPhep` với NV (C), TBP (B), HR (T); khoảng 94 ngày | Đúng phạm vi; khoảng > 93 ⇒ DU_LIEU_KHONG_HOP_LE |

### 2.4 Tăng ca
| TC | FR / BR | Kịch bản (L = 40.000 ₫) | Kỳ vọng |
|---|---|---|---|
| TC-OT-01…08 | BR-OT-08/09 | 8 tình huống phân tích §9.5 (phương án A) | Đúng đoạn, hệ số, giờ × hệ số (4,5L · 8L · 4L · 6,6L · 17,4L · 23,4L · 24L · chặn) |
| TC-OT-09 | BR-OT-08/09 | OT 21:00–23:00 ngày thường (đoạn 21–22 của chính phiếu là OT ban ngày) | 1h × 150% + 1h × 210% |
| TC-OT-10 | BR-OT-09 | Phiếu đêm 22–24 được duyệt, sau đó lập phiếu ban ngày 18–20 cùng ngày | Phiếu đêm chưa xác nhận tính lại 210% |
| TC-OT-11 | BR-OT-04 | NV đã 38h tháng, phiếu 3h | E7013 |
| TC-OT-12 | BR-OT-04 | NV 30h, phiếu 3h | W7001, `CanDuyetCap2` |
| TC-OT-13 | BR-OT-06 | BO T4 OT 5h; BO T7 OT 13h | E7015 cả hai |
| TC-OT-14 | BR-OT-11 | Phiếu 3 NV, 1 NV vượt trần | Không phiếu nào lưu; `chiTiet` = mã NV |
| TC-OT-15 | BR-OT-12 | Hai phiếu chồng giờ | E7016 |
| TC-OT-16 | BR-OT-02 | Phiếu cho ngày cách 4 ngày | E7011 |
| TC-OT-17 | FR-OT-05 | Xác nhận giờ ngoài khoảng duyệt | E7017 |
| TC-OT-18 | FR-OT-05 | Xác nhận 22:30–05:00 cho phiếu 22–06 | Phân đoạn lại, `GioCongNhan` 6,5 |
| TC-OT-19 | Q-4C-11b | `laLamLeTrongCa`, `OT_LE_TRONG_CA_TINH_TRAN` = false | Giờ lễ không cộng trần tháng |
| TC-OT-20 | BR-OT-10 | Đổi `OT_HE_SO_LE` sau khi xác nhận | Đoạn đã lưu giữ hệ số cũ |
| TC-OT-21 | Kỳ | Phiếu 31/01 22:00 → 01/02 06:00, kỳ 02 đã chốt | E7005 |

### 2.5 Nghỉ bù, nghỉ việc, chốt kỳ
| TC | FR / BR | Kịch bản | Kỳ vọng |
|---|---|---|---|
| TC-NB-01 | BR-NB-06 | Phiếu nghỉ bù 8h ngày lễ 30/04, xác nhận | `QuyDoiOT` +8, hạn 30/07; đoạn lưu phần chênh 200% |
| TC-NB-02 | D-M4-08 | Phiếu nghỉ bù đã duyệt, chưa xác nhận | `nghiBuDuKien` 8, khả dụng 0 |
| TC-NB-03 | BR-NB-01 | Hai nguồn (hạn 15/02: 2h; 30/04: 8h), đơn 4h | Trừ 2h nguồn 1 + 2h nguồn 2 |
| TC-NB-04 | BR-NB-02 | Đơn nghỉ bù ngày 20/02 dùng nguồn hạn 15/02 | Không dùng nguồn đó; thiếu ⇒ E7018 |
| TC-NB-05 | BR-NB-03 | Job ngày 16/02, nguồn còn 2h | `ChuyenTienHetHan` −2 |
| TC-NB-06 | BR-NB-05 | Hủy phiếu đã quy đổi, giờ đã dùng / chưa dùng | E7020 / đảo bút toán |
| TC-NB-07 | BR-NB-08 | Lễ 02/09 rơi vào ngày nghỉ tuần khai báo của NV xoay ca; chạy job 2 lần | +8h một lần |
| TC-NV-01 | FR-PN-05 | QĐ thôi việc 30/06: định mức 12, đã cấp 12, đã dùng 4, tồn còn hạn 0 | Điều chỉnh −6; `ThanhToanNghiViec` −2 |
| TC-NV-02 | BR-CN-06 | Đã dùng 8 (> tỷ lệ 6) | Điều chỉnh về 0, không âm; thanh toán 0 |
| TC-NV-03 | FR-PN-05 | Đơn chờ duyệt sau ngày nghỉ | Tự hủy, hoàn tạm giữ |
| TC-NV-04 | Hồi quy | Toàn bộ test QĐ / HĐ M3 | Pass |
| TC-KY-01 | BR-KY-01 | Chốt kỳ còn 1 đơn chờ | E7021 |
| TC-KY-02 | BR-KY-02 | Chốt rồi điều chỉnh số dư có ngày hiệu lực trong kỳ | E7005 |
| TC-KY-03 | BR-KY-03 | Mở khóa không lý do / khi `DaKhoa` | E7026 / E7006 |
| TC-KY-04 | BR-KY-04 | Đơn 30/01–02/02 trong tổng hợp tháng 1 và 2 | Tháng 1: 2 ngày, tháng 2: số ngày còn lại |
| TC-KY-05 | FR-KY-02 | Xuất Excel | Tệp mở được, cột khớp bảng |

### 2.6 Frontend (Vitest)
| TC | Nội dung |
|---|---|
| TC-FE-01 | Form gửi đơn: đổi loại ⇒ đổi điều khiển buổi / giờ; nút Gửi khóa khi xem trước có lỗi |
| TC-FE-02 | Xem trước hiển thị ngày lễ / nghỉ tuần dạng "–", phân bổ tồn / năm |
| TC-FE-03 | Form phiếu OT: giờ kết thúc ≤ bắt đầu ⇒ nhãn "sang ngày dd/MM" |
| TC-FE-04 | Hộp duyệt: chọn nhiều, kết quả từng dòng |
| TC-FE-05 | Nút thao tác hiển thị theo `thaoTac` |
| TC-FE-06 | i18n: mọi khóa M4 có đủ vi / en / fr; E7xxx / W7xxx / N7xxx / Q7xxx có bản dịch |
| TC-FE-08 | `useKeoThaDon`: quy đổi px ↔ ngày / buổi, bắt dính ½ ngày, nghỉ bù chỉ dời; thẻ đã duyệt không kéo được |
| TC-FE-09 | Kéo thả trả lỗi ⇒ thẻ về chỗ cũ; bàn phím ← / → / Shift / Enter / Esc |
| TC-FE-10 | Chuyển Gantt ↔ danh sách giữ bộ lọc và URL |
| TC-FE-07 | `WinTimePicker`: nhập bàn phím, bước 15 phút, `aria-label` |
| TC-FE-11 *(v0.13)* | Tab Kỳ phép năm: nút theo trạng thái / ngày (khóa kèm lý do); trang chốt tính tổng, bắt chọn kỳ lương ở bước chốt tồn |

## 3. Ma trận phủ
Mỗi FR ở [01 §3](01-dac-ta-yeu-cau.md#3-yêu-cầu-chức-năng) có ≥ 1 TC; mỗi mã E7001–E7026, E7029–E7032 (v0.13) có ≥ 1 TC kiểm trả đúng mã (kiểm khi viết test, bổ sung TC nếu thiếu). Phân quyền kiểm cho 6 vai trò mặc định ở các mutation đổi trạng thái.

## 4. Kịch bản E2E Playwright

| ID | Mục tiêu | Vai trò | Bước chính | Kỳ vọng | Dọn dẹp |
|---|---|---|---|---|---|
| E2E-41 | Gửi & duyệt đơn phép | NV `nv.demo`, TBP `tbp.demo` | NV gửi phép 2 ngày → TBP duyệt ở hộp duyệt | Số dư NV giảm 2; badge Đã duyệt | DB E2E tạo mới mỗi lượt |
| E2E-42 | Đơn > 5 ngày qua GM | NV, TBP, GM | Gửi 6 ngày → TBP → GM | Trạng thái Chờ GM rồi Đã duyệt | – |
| E2E-43 | Từ chối & hủy | NV, TBP | Gửi → TBP từ chối có lý do; gửi lại → NV hủy | Số dư hoàn đủ | – |
| E2E-44 | Phiếu OT qua đêm sang lễ | TBP, GM | Lập phiếu 31/12 22:00–06:00 cho 2 NV → xem trước 390% → duyệt → xác nhận giờ | Phân đoạn đúng; báo cáo OT có 6h lễ đêm | – |
| E2E-45 | Nghỉ bù | TBP, NV | Phiếu nghỉ bù → xác nhận → NV gửi đơn nghỉ bù 4h | Quỹ còn 4h, nguồn và hạn hiển thị | – |
| E2E-46 | Chốt kỳ | HR | Chốt kỳ khi còn đơn chờ (bị chặn) → duyệt hết → chốt → NV gửi đơn vào kỳ | Chặn đúng; đơn vào kỳ ⇒ E7005 | – |
| E2E-47 | Đơn hộ & phạm vi | HR, TBP | HR lập đơn hộ NV HK; TBP FO không thấy đơn đó | – | – |
| E2E-49 | Lịch nghỉ phép & kéo thả | NV, TBP | NV gửi đơn 2 ngày → mở Lịch (Gantt) → kéo thẻ sang tuần sau → xác nhận → TBP xem danh sách | Thẻ ở ngày mới, số dư không đổi tổng; TBP thấy đơn ở tuần mới, không có nút đổi thời gian | – |
| E2E-48 | Ngôn ngữ | NV | Đổi en / fr ở form gửi đơn và thông báo | Không còn chuỗi tiếng Việt cứng | – |
| E2E-50 *(v0.13)* | Chốt kỳ phép năm | HR | Dữ liệu mẫu có kỳ năm trước `DaChotNam`, hạn tồn đã qua → mở tab Kỳ phép năm → Chốt tồn → xem trước → chọn kỳ lương → xác nhận | Badge Đã chốt tồn; tổng quy đổi khớp xem trước; số dư NV mẫu không còn tồn | Mở lại kỳ sau khi chạy |

Điều kiện chung: seed `Seed:DuLieuMau` (06 D4F.1), đồng hồ server không giả lập ⇒ dữ liệu ngày tương đối với hôm nay; kịch bản lễ dùng ngày lễ seed của năm hiện tại / năm sau.

## 5. Dữ liệu kiểm thử
- NV mẫu: BO (vào > 5 năm, vào năm nay), Xoay ca (FO có khai báo ngày nghỉ tuần, FB làm đêm), TBP, HR, GM, Kế toán – tái dùng tài khoản `*.demo` của M3.
- Ngày lễ 2026–2027 đủ 3 loại; tham số mặc định 03 §4.
- Số dư đầu kỳ: 1 NV có tồn năm trước, 1 NV có 2 nguồn nghỉ bù khác hạn.
- Kỳ: tháng trước đã chốt, tháng hiện tại mở.

## 6. Checklist UAT cho HR / Kế toán
- [ ] Danh mục loại nghỉ, giới hạn, ngày lễ năm tới khớp chính sách công ty và thông báo nhà nước.
- [ ] Số dư phép của 10 NV mẫu khớp bảng tính hiện hành (gồm NV năm đầu, NV tròn 5 năm).
- [ ] *(v0.13)* Phép tồn: NV được báo trước (W7005); sau hạn không dùng được; HR chốt năm / chốt tồn, số ngày quy đổi tiền của 10 NV mẫu khớp bảng tính; Kế toán xác nhận đơn giá và thuế / BH (Q-KP-01, Q-KP-02).
- [ ] Phân đoạn OT 8 tình huống mẫu và 1 tháng dữ liệu thật khớp tính tay của Kế toán.
- [ ] Trần OT: phiếu vượt bị chặn; 80% chuyển GM.
- [ ] Nghỉ bù: cộng, dùng, hết hạn đúng; phần chênh hiển thị trong tổng hợp.
- [ ] QĐ thôi việc: số ngày phép / giờ bù thanh toán đúng.
- [ ] Tổng hợp tháng xuất Excel dùng được cho Kế toán.
- [ ] Pháp chế đã xác nhận các mục ⚖️ (Q-4C-02, 03, 04, 11, 12, 14) hoặc đã đổi tham số theo ý kiến.
