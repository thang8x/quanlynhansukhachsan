# 07 – Kế hoạch kiểm thử – Module 6: Tính lương

> Căn cứ: [01](01-dac-ta-yeu-cau.md)–[06](06-ke-hoach-trien-khai.md); skill `testing-qa`.
> Trạng thái: **Đã duyệt G4** (2026-12-28) + CR-M6-01. Kết quả chạy ghi vào `docs/tests/module-6/{chuc-nang}/`.

## 1. Phạm vi & chiến lược
| Tầng | Công cụ | Trọng tâm |
|---|---|---|
| Unit engine | xUnit, không DB | Công thức từng bước, làm tròn, thuế, SVC, golden |
| Integration | xUnit + SQLite | Service, khóa, transaction, quyền, phạm vi, trạng thái, audit |
| Hiệu năng | xUnit có tag `Perf` + SQL Server Dev | P1–P6 |
| FE unit | Vitest | `utils/form*Luong`, `hienThiLuong`, i18n đủ khóa |
| E2E | Playwright, API 5189 / Vite 5174, DB `HotelHR_E2E` | Luồng nghiệp vụ chính |
Không chạy test ghi dữ liệu trên Production.

## 2. Golden case engine (≥ 20, khớp từng đồng với bảng tính tay Kế toán)

| ID | Tình huống | BR |
|---|---|---|
| G01 | BO đủ công, không OT, 0 NPT | 02, 03, 12, 14, 15 |
| G02 | Xoay ca đủ công + SVC | 02, 10 |
| G03 | Có lương HQ, hệ số 1,2 | 04 |
| G04 | OT 150/200/300 trả tiền | 05, 06, 13 |
| G05 | OT đêm nhiều hệ số | 06 |
| G06 | OT chọn nghỉ bù (chỉ chênh) | 06 |
| G07 | Phụ cấp đêm ca thường | 07 |
| G08 | Phụ cấp 4 cách tính (tháng / ngày công / giờ / quý – tháng cuối quý & không) | 08 |
| G09 | Ăn ca vượt mức miễn thuế | 09, 13 |
| G10 | SVC phần lẻ, hòa điểm | 10 |
| G11 | Quỹ SVC > 0, không ai đủ điều kiện ⇒ CHAN | 10 |
| G12 | Tăng lương ngày 16 (2 đoạn) | FR-DT-05 |
| G13 | NV vào ngày 10 | 02 |
| G14 | NV nghỉ việc ngày 20 + thanh toán phép, nghỉ bù | 11 |
| G15 | Phép tồn quy đổi vào kỳ | 11 |
| G16 | Lương vượt trần BHXH và BHTN | 12 |
| G17 | Nghỉ không lương ≥ 14 ngày ⇒ BH = 0 | 12 |
| G18 | 2 NPT, 1 NPT hết giảm trừ giữa kỳ | 14 |
| G19 | TNTT rơi đúng ranh giới bậc 2/3 | 15 |
| G20 | HĐ thời vụ ≥ 2tr (10 %) / có cam kết 08 | 15 |
| G21 | Không cư trú 20 % | 15 |
| G22 | Đoàn viên, đoàn phí chạm trần | 16 |
| G23 | Tạm ứng lớn ⇒ thực lĩnh âm ⇒ CHAN | 17 |
| G24 | Lương giờ | FR-DT-03 |
| G25 | Truy lĩnh chịu thuế kỳ nhận | 22 |
| G26 | Tính 2 lần cùng đầu vào ⇒ kết quả giống hệt | 20 |
| G27 | `CHI_RIENG`: thuế như `GOP_KY_LUONG`; `ThucLinhLuong + TienSVCChiRieng = ThucLinh` | 23 |
| G28 | `CHI_RIENG` + tạm ứng lớn ⇒ SVC chi < TongSVC, cảnh báo `SVC_BU_TRU_KHAU_TRU` | 23 |
| G29 | Đổi tham số sang `CHI_RIENG` từ tháng sau ⇒ kỳ hiện tại không đổi, kỳ sau tách | 19, 23 |

## 3. TC ↔ FR

| TC | FR | Loại | Nội dung |
|---|---|---|---|
| TC-CH-01..05 | FR-CH-01..05 | Integration | Trùng mã, khoản hệ thống bị khóa trường, biểu thuế không liên tục, sửa cấu hình đã dùng, đánh dấu cần tính lại |
| TC-BD-01..08 | FR-BD-01..07 | Integration | Thêm/sửa/xóa, kỳ gốc, số tiền biên, NV ngoài kỳ, import lỗi ⇒ không ghi, kiểm tra trước không ghi, chặn khi đã trình, hệ số ngoài khoảng |
| TC-TL-01..08 | FR-TL-01..08 | Integration | Kỳ chưa chốt, tính lại thay Nháp, thiếu cấu hình, cảnh báo, snapshot, đếm ≤ 12 truy vấn, audit 1 dòng tóm tắt, khóa đồng thời (W9001) |
| TC-DK-01..09 | FR-DK-01..07 | Integration | Trình khi CHAN / cần tính lại / rỗng, tự duyệt, trả lại thiếu lý do, khóa sai thứ tự, rowVersion, M5 mở khóa (Nháp ⇒ cờ; đã trình ⇒ chặn), hàng chờ |
| TC-PL-01..06 | FR-PL-01..03 | Integration + REST | NV chỉ thấy phiếu mình + đã khóa; phiếu người khác ⇒ null/404; TBP xem phiếu mình; PDF 3 ngôn ngữ; watermark Nháp; tắt PDF |
| TC-XB-01..07 | FR-XB-01..03 | Integration | Chưa khóa ⇒ E9025; sheet thiếu TK; tổng khớp; > 12 kỳ; Nháp chỉ cho Kế toán; kỳ `GOP_KY_LUONG` xuất SVC ⇒ E9027; kỳ `CHI_RIENG` tổng file Lương + SVC = Σ thực lĩnh |
| TC-Q-01 | toàn bộ | Authorization | Ma trận [04 §7](04-thiet-ke-api.md) – mỗi ô một case âm |

## 4. E2E Playwright

| ID | Mục tiêu | Vai trò | Bước chính | Kỳ vọng | Dọn dẹp |
|---|---|---|---|---|---|
| E2E-M6-01 | Cấu hình khoản | Kế toán | Thêm khoản `PHU_CAP_TET`, sửa tên | Lưu, xuất hiện trong combobox biến động | Ngừng dùng khoản |
| E2E-M6-02 | Tham số mới | Kế toán | Thêm giá trị `THUE_GIAM_TRU_NPT` hiệu lực tháng sau | Lịch sử hiện 2 giá trị | Xóa giá trị qua seed reset |
| E2E-M6-03 | Biến động tay | Kế toán | Thêm thưởng 1.000.000 cho NV seed | Tổng theo khoản cập nhật | Xóa dòng |
| E2E-M6-04 | Import | Kế toán | Tệp có 1 dòng lỗi ⇒ kiểm tra ⇒ sửa ⇒ ghi | Lỗi hiện đúng dòng; ghi đủ dòng | Xóa dòng import |
| E2E-M6-05 | Tính lương | Kế toán | Kỳ seed đã chốt công ⇒ Tính | N9001; bảng Nháp, số NV đúng | Reset DB E2E |
| E2E-M6-06 | Chi tiết dòng | Kế toán | Mở drawer NV golden G04 | Khoản OT khớp số kỳ vọng | — |
| E2E-M6-07 | Cần tính lại | Kế toán | Sửa biến động sau khi tính | Badge "Cần tính lại"; Trình bị khóa | — |
| E2E-M6-08 | Trình → trả lại → trình → duyệt | Kế toán, GM | Đổi vai trò giữa bước | Trạng thái & lịch sử đúng; hàng chờ GM | — |
| E2E-M6-09 | Khóa | Kế toán | Khóa bảng đã duyệt | Q9002; kỳ Đã khóa; biến động bị chặn | Reset DB |
| E2E-M6-10 | Mở khóa công bị chặn | HR/Kế toán | Mở khóa bảng công kỳ đã trình | E9011 | — |
| E2E-M6-11 | Phiếu của tôi | NV | Xem phiếu, hiện thực lĩnh, tải PDF | PDF tải về, tên tệp đúng | — |
| E2E-M6-12 | Phạm vi phiếu | NV | Mở `/luong/phieu-luong/{id người khác}` | Trang không tìm thấy | — |
| E2E-M6-13 | File chi trả & báo cáo | Kế toán | Xuất chi trả (kỳ seed `CHI_RIENG`: cả Lương và SVC); báo cáo 3 kỳ | 2 tệp tải về; bảng báo cáo có dòng tổng | — |
| E2E-M6-14 | i18n | NV | Đổi en / fr trên phiếu | Không còn chuỗi tiếng Việt cứng | — |

## 5. Hiệu năng (M6-AN-07 §8)
| ID | Kịch bản | Ngưỡng |
|---|---|---|
| P1 | Tính 500 NV, dữ liệu tháng đầy đủ, SQL Server Dev | P95 < 10 s (5 lần) |
| P2 | Như P1, tính lại (có xóa Nháp) | < 10 s |
| P3 | Số truy vấn nạp dữ liệu | ≤ 12 |
| P4 | `bangLuong` trang 50 dòng + tổng bộ phận | < 500 ms |
| P5 | Import 2.000 dòng | < 5 s |
| P6 | PDF phiếu / báo cáo 12 kỳ | < 300 ms / < 3 s |
Nếu P1 > 25 s trên Azure S0 ⇒ kích hoạt KT-09 (báo người dùng trước).

## 6. Dữ liệu kiểm thử
- Seed E2E: 1 kỳ đã chốt công (12/2026) với ~20 NV phủ các golden G01–G24; 1 kỳ đã khóa (11/2026) để truy thu / so sánh.
- Bộ sinh dữ liệu 500 NV cho Perf (chỉ trên DB Dev riêng / E2E, không Production).
- Tệp import mẫu: hợp lệ, sai tiêu đề, dòng lỗi, quá dòng.

## 7. UAT checklist (Kế toán / GM)
- [ ] Giá trị ⚖️ (tham số, biểu thuế) đúng quy định hiện hành.
- [ ] Bảng lương 1 tháng thật khớp file Excel Kế toán (chênh = 0 đồng hoặc giải thích được).
- [ ] Danh sách cảnh báo hợp lý, không sót NV.
- [ ] Quy trình trình → duyệt → khóa thuận tiện; hàng chờ đúng người.
- [ ] Phiếu lương PDF in A5 đọc rõ, tiếng Việt đúng dấu.
- [ ] File chi trả nhập được vào ngân hàng đang dùng (hoặc ghi nhận mẫu cần thêm).
- [ ] Báo cáo quỹ lương khớp tổng bảng lương.
- [ ] NV / TBP chỉ thấy phiếu của mình.
