# 01 – Đặc tả yêu cầu (SRS) – Module 6: Tính lương

> Nguồn: PRD §1.4, §7.1–§7.4, §7.6 (khấu trừ tháng), §10 · Phân tích [khai quát M6](analyze/khai-quat-chuc-nang-m6.md) và [M6-AN-01..07](analyze/README.md) – **đã duyệt 2026-12-27** (Q-M6-01..22, Q-AN01..07, KT-01..10 theo *Đề xuất BA*).
> Trạng thái: **Đã duyệt G1** (2026-12-28) + CR-M6-01 (hình thức chi SVC – 2026-12-28).
> ⚖️ = giá trị pháp lý cần Kế toán / pháp chế rà khi UAT; mọi con số là **tham số** ([03 §4](03-thiet-ke-csdl.md)), không viết cứng.

## 1. Tác nhân

Phạm vi: T = toàn khách sạn, C = cá nhân (đã xác minh `VaiTroMacDinh.cs`).

| Tác nhân | Quyền | Việc trong M6 |
|---|---|---|
| Kế toán | `BANG_LUONG.XEM` T, `BANG_LUONG.TINH`, `BANG_LUONG.KHOA`, `PHIEU_LUONG.XEM` T, `CAU_HINH.SUA_LUONG` | Cấu hình, biến động, tính, trình, khóa, file chi trả, báo cáo |
| GM | `BANG_LUONG.XEM` T, `BANG_LUONG.DUYET`, `PHIEU_LUONG.XEM` T | Duyệt / trả lại, xem báo cáo |
| HR | `BANG_LUONG.XEM` T, `PHIEU_LUONG.XEM` T | Xem bảng, phiếu, báo cáo |
| Admin | `CAU_HINH.SUA_LUONG` | Cấu hình lương |
| Nhân viên | `PHIEU_LUONG.XEM` C | Xem / tải phiếu của mình (bảng đã khóa) |
| TBP | — (không xem lương) | Xem phiếu của chính mình **qua vai trò NV** (BR-PL-02) |

## 2. Use case

| Mã | Use case | Tác nhân | Đợt |
|---|---|---|---|
| UC-CH-01 | Quản lý khoản lương | Kế toán, Admin | 6A |
| UC-CH-02 | Cập nhật biểu thuế TNCN (phiên bản theo ngày hiệu lực) | Kế toán, Admin | 6A |
| UC-CH-03 | Cập nhật tham số lương / BH / thuế | Kế toán, Admin | 6A |
| UC-BD-01 | Nhập / sửa / xóa biến động lương | Kế toán | 6A |
| UC-BD-02 | Import biến động từ Excel (kiểm tra trước → ghi) | Kế toán | 6A |
| UC-BD-03 | Nhập quỹ Service Charge kỳ | Kế toán | 6A |
| UC-BD-04 | Nhập hệ số hiệu quả tháng | Kế toán | 6A |
| UC-TL-01 | Tính / tính lại lương tháng | Kế toán | 6B |
| UC-TL-02 | Xem bảng lương, chi tiết dòng, cảnh báo, xuất Excel | Kế toán, HR, GM | 6B |
| UC-DK-01 | Trình GM duyệt | Kế toán | 6C |
| UC-DK-02 | Duyệt / trả lại | GM | 6C |
| UC-DK-03 | Khóa bảng lương | Kế toán | 6C |
| UC-DK-04 | Điều chỉnh sau khóa (truy thu / truy lĩnh kỳ sau) | Kế toán | 6C |
| UC-PL-01 | Xem phiếu lương của tôi + tải PDF | NV (mọi vai trò có NV) | 6D |
| UC-PL-02 | Xem / tải phiếu của NV bất kỳ | Kế toán, HR, GM | 6D |
| UC-XB-01 | Xuất file chi trả ngân hàng | Kế toán | 6D |
| UC-XB-02 | Báo cáo quỹ lương (xem, xuất) | Kế toán, HR, GM | 6D |

## 3. Yêu cầu chức năng

### 3.1 Cấu hình (6A – M6-AN-01)
| Mã | Yêu cầu |
|---|---|
| FR-CH-01 | Danh mục khoản lương: thêm khoản **nhập tay** (thu nhập / khấu trừ), sửa tên / cờ / thứ tự, ngừng dùng; không xóa; không đổi mã |
| FR-CH-02 | Khoản **hệ thống** (seed – 03 §5) chỉ sửa tên hiển thị và thứ tự |
| FR-CH-03 | Biểu thuế: lưu nhiều phiên bản theo ngày hiệu lực (ngày 01); bậc liên tục; không sửa phiên bản đã dùng cho kỳ khóa |
| FR-CH-04 | Tham số lương: chỉ mã trong **danh sách trắng** nhóm lương; thêm giá trị mới theo ngày hiệu lực; không sửa giá trị đã dùng cho kỳ khóa |
| FR-CH-05 | Thay đổi cấu hình ảnh hưởng kỳ chưa khóa ⇒ bảng Nháp được đánh dấu **cần tính lại** |

### 3.2 Biến động (6A – M6-AN-02)
| Mã | Yêu cầu |
|---|---|
| FR-BD-01 | Lưới biến động của kỳ: lọc bộ phận / khoản / nguồn, tìm NV, tổng theo khoản, phân trang |
| FR-BD-02 | Nhập / sửa / xóa (mềm) một dòng; nhiều dòng cùng NV × khoản được phép |
| FR-BD-03 | Truy thu / truy lĩnh bắt buộc **kỳ gốc** (đã khóa) và ghi chú |
| FR-BD-04 | Import `.xlsx` theo mẫu, **kiểm tra trước** rồi ghi; **tất cả hoặc không**; cảnh báo dòng trùng |
| FR-BD-05 | Nhập quỹ SVC của kỳ (phần chia cho NV); hiển thị hình thức chi SVC áp dụng cho kỳ (CR-M6-01) |
| FR-BD-06 | Nhập hệ số hiệu quả tháng (0–2, bước 0,05; mặc định 1,0) cho NV có lương hiệu quả; dán từ Excel vào lưới |
| FR-BD-07 | Chặn mọi nhập liệu khi bảng đã trình / duyệt / khóa |

### 3.3 Tính lương (6B – M6-AN-03, M6-AN-07)
| Mã | Yêu cầu |
|---|---|
| FR-TL-01 | Tính cho toàn bộ NV của kỳ khi kỳ đã **chốt công**; tạo hoặc thay toàn bộ bảng Nháp |
| FR-TL-02 | Chuỗi tính theo PRD §7.2 (21 bước – [02 §4](02-thiet-ke-nghiep-vu.md)) |
| FR-TL-03 | Lưu snapshot đầu vào và tham số để tái hiện kết quả |
| FR-TL-04 | Sinh cảnh báo `CHAN` / `CANH_BAO` theo NV; trả tổng hợp sau khi tính |
| FR-TL-05 | Xem bảng: tiêu đề, tổng theo bộ phận (snapshot), lưới dòng, lọc cảnh báo |
| FR-TL-06 | Xem chi tiết dòng: các khoản (số lượng × đơn giá × hệ số), đoạn lương, công, tham số áp dụng, cảnh báo |
| FR-TL-07 | Xuất Excel bảng lương (cột khoản động + sheet tổng bộ phận) |
| FR-TL-08 | Thiếu cấu hình bắt buộc ⇒ dừng lần tính, báo danh sách mã thiếu |

### 3.4 Duyệt & khóa (6C – M6-AN-04)
| Mã | Yêu cầu |
|---|---|
| FR-DK-01 | Trình duyệt khi không còn cảnh báo `CHAN` và không cần tính lại |
| FR-DK-02 | GM duyệt hoặc trả lại (lý do bắt buộc); người trình không tự duyệt |
| FR-DK-03 | Khóa: bảng + kỳ bất biến; khóa theo thứ tự tháng |
| FR-DK-04 | Lịch sử thao tác bảng lương |
| FR-DK-05 | Hàng chờ Dashboard: GM thấy bảng chờ duyệt; Kế toán thấy bảng chờ khóa / bị trả lại |
| FR-DK-06 | Mở khóa công (M5) bị chặn khi bảng đã trình / duyệt; khi bảng Nháp ⇒ cho mở + đánh dấu cần tính lại |
| FR-DK-07 | Không có mở khóa bảng lương; điều chỉnh qua truy thu / truy lĩnh kỳ sau |

### 3.5 Đầu ra (6D – M6-AN-05, M6-AN-06)
| Mã | Yêu cầu |
|---|---|
| FR-PL-01 | NV xem danh sách phiếu (bảng đã khóa) và chi tiết phiếu |
| FR-PL-02 | Kế toán / HR / GM xem mọi phiếu; phiếu bảng chưa khóa có nhãn / watermark "NHÁP" |
| FR-PL-03 | Tải PDF phiếu sinh ở backend (vi / en / fr, tiếng Việt có dấu), không lưu tệp |
| FR-XB-01 | File chi trả `.xlsx` từ bảng đã khóa; NV thiếu tài khoản ở sheet riêng; tổng khớp bảng |
| FR-XB-03 | Kỳ có hình thức `CHI_RIENG`: xuất **2 file** chi trả – Lương (thực lĩnh trừ phần SVC chi riêng) và SVC; tổng 2 file = tổng thực lĩnh (CR-M6-01) |
| FR-XB-02 | Báo cáo quỹ lương ≤ 12 kỳ, nhóm theo bộ phận / kỳ / khoản; xuất Excel |

### 3.6 Ca đặc thù (6E)
| Mã | Yêu cầu |
|---|---|
| FR-DT-01 | NV nghỉ việc giữa kỳ: lương đến ngày nghỉ + thanh toán phép / nghỉ bù còn lại |
| FR-DT-02 | Quy đổi tiền phép tồn vào kỳ được chọn khi chốt tồn (M4) |
| FR-DT-03 | NV lương giờ: lương = giờ làm thực tế × đơn giá giờ HĐ |
| FR-DT-04 | Thuế không cư trú 20 %; HĐ < 3 tháng / thời vụ 10 % từ ngưỡng trừ khi cam kết 08 |
| FR-DT-05 | Tăng lương giữa kỳ: tách đoạn theo ngày |

## 4. Quy tắc nghiệp vụ (mã giữ theo phân tích)

| Mã | Quy tắc | Nguồn |
|---|---|---|
| BR-L-01 | Không có khoản **phạt tiền** (BLLĐ Đ.127). Đi muộn / về sớm **không trừ** mặc định (tham số `LUONG_TRU_DI_MUON = false`) | Q-M6-01 |
| BR-L-02 | Công chuẩn: BO = số ngày T2–T6 của tháng; Xoay ca = số ngày tháng − số CN; NV vào / nghỉ giữa tháng vẫn dùng công chuẩn cả tháng | PRD §7.2, Q-M6-13 |
| BR-L-03 | Công hưởng lương = công thực tế + phép năm + nghỉ bù + nghỉ lễ + việc riêng có lương | PRD §7.2 |
| BR-L-04 | Lương hiệu quả = `LuongHieuQua × HeSoThang × công hưởng lương / công chuẩn` | Q-M6-08 |
| BR-L-05 | Đơn giá giờ OT = `(LuongCoBan + LuongHieuQua × HeSoThang) / công chuẩn / giờ chuẩn ngày`; phụ cấp không tính ⚖️ | Q-M6-05 |
| BR-L-06 | Tiền OT trả tiền = Σ đoạn `SoGio × DonGiaGioOT × HeSo` (HeSo đã gồm phụ trội đêm – M4). OT chọn **nghỉ bù**: trả phần chênh `SoGio × DonGiaGioOT × (HeSo − 1)` ⚖️ | NĐ 145 Đ.55 |
| BR-L-07 | Phụ cấp đêm ca thường = `GioDem × DonGiaGio × OT_PHU_TROI_DEM` | PRD §7.2 |
| BR-L-08 | Phụ cấp HĐ theo `LoaiPhuCap.CachTinh`: TheoThang (tỷ lệ công hưởng lương / công chuẩn), TheoNgayCong (× công thực tế), TheoGio (× giờ làm), TheoQuy (chỉ tháng cuối quý) | M3 |
| BR-L-09 | Ăn ca theo ngày công thực tế; miễn thuế đến `LoaiPhuCap.MucMienThue`; không tính BH | Q-M6-04 |
| BR-L-10 | SVC chỉ NV Xoay ca thuộc bộ phận `HuongServiceCharge`; điểm = `HeSoDiemSVC × công thực tế / công chuẩn`; phần lẻ cho NV điểm cao nhất (hòa: Id nhỏ nhất); Σ = quỹ | Q-M6-02, 03, 14 |
| BR-L-11 | Thanh toán phép / nghỉ bù khi nghỉ việc và phép tồn quy đổi: `số ngày × DonGiaNgay` / `số giờ × DonGiaGio` ⚖️ | M4, Q-KP-01 |
| BR-L-12 | BH NLĐ = Σ quỹ `min(LuongDongBH, trần quỹ) × tỷ lệ`; trần BHXH/BHYT = 20 × lương cơ sở; BHTN = 20 × TTV vùng; **0** nếu công không lương + ốm / thai sản ≥ `BH_NGUONG_TAM_DUNG_NGAY`; lương đóng BH lấy mức ngày cuối kỳ | Q-M6-17 |
| BR-L-13 | TNCT = Σ thu nhập chịu thuế − phần miễn (chênh OT so với giờ thường, ăn ca trong mức) | PRD §7.2 |
| BR-L-14 | TNTT = max(0, TNCT − BH − giảm trừ bản thân − giảm trừ NPT × số NPT); NPT tính khi `GiamTruTuNgay ≤ cuối kỳ` và (`GiamTruDenNgay` null hoặc ≥ đầu kỳ) và trạng thái ≠ `NgungGiamTru` | Q-M6-18 |
| BR-L-15 | Thuế: cư trú có HĐ ≥ 3 tháng ⇒ lũy tiến; HĐ < 3 tháng / thời vụ ⇒ 10 % × TNCT nếu ≥ 2tr, trừ khi `HoSoThueNam.CamKet08`; không cư trú ⇒ 20 % × TNCT | PRD §1.4 |
| BR-L-16 | Đoàn phí khi `DOAN_PHI_BAT` và NV là đoàn viên: `min(LuongDongBH × tỷ lệ, trần)` | Q-M6-07 |
| BR-L-17 | Thực lĩnh = tổng thu nhập − BH − thuế − đoàn phí − khấu trừ (tạm ứng, truy thu, khác); âm ⇒ cảnh báo **CHAN** | Q-M6-19 |
| BR-L-18 | Làm tròn **một lần** ở số tiền từng khoản, đến đồng, half away from zero; tổng = cộng các khoản | Q-M6-14, KT-05 |
| BR-L-19 | Tham số / biểu thuế lấy theo **ngày cuối kỳ** | KT-04 |
| BR-L-20 | Kết quả tất định | BR-TL-07 |
| BR-L-21 | Một bảng lương / kỳ cho toàn KS | Q-M6-15 |
| BR-L-22 | Truy thu / truy lĩnh tính thuế ở kỳ nhận | Q-AN04-06 |
| BR-L-23 | Hình thức chi SVC (`SVC_HINH_THUC_CHI_TRA`, lấy theo ngày cuối kỳ): `GOP_KY_LUONG` ⇒ SVC trong thực lĩnh; `CHI_RIENG` ⇒ SVC vẫn vào tổng thu nhập, TNCT, thuế, thực lĩnh, nhưng `TienSVCChiRieng = min(TongSVC, max(0, ThucLinh))` chi bằng lệnh riêng; `ThucLinhLuong = ThucLinh − TienSVCChiRieng`. Khấu trừ lớn làm SVC chi < TongSVC ⇒ cảnh báo `SVC_BU_TRU_KHAU_TRU` | CR-M6-01 |
| BR-PL-01 | Phạm vi phiếu: cá nhân chỉ của mình + bảng khóa; toàn bộ xem mọi phiếu; ngoài phạm vi trả như không tồn tại | M6-AN-05 |
| BR-PL-02 | Mọi tài khoản gắn NV có quyền `PHIEU_LUONG.XEM` cá nhân (TBP được xem phiếu của chính mình) | Q-AN05-06 |

## 5. Từ điển dữ liệu form (tóm tắt – chi tiết ở [04](04-thiet-ke-api.md))

| Form | Trường | Kiểu / control | Ràng buộc |
|---|---|---|---|
| Khoản lương | Mã | `WinTextBox` chữ hoa | `^[A-Z0-9_]{2,30}$`, duy nhất |
| | Tên | `WinTextBox` | ≤ 200 |
| | Loại | `WinComboBox` | Thu nhập / Khấu trừ |
| | Chịu thuế, Tính BH | `WinCheckbox` | Khấu trừ ⇒ không chịu thuế |
| | Thứ tự | `WinNumberBox spin` | 0–9999 |
| Biểu thuế | Ngày hiệu lực | `WinDatePicker` | ngày 01 |
| | Thu nhập từ / đến, thuế suất | `WinNumberBox` (₫, %) | liên tục, 0–100 |
| Tham số | Giá trị | theo kiểu tham số | min / max theo metadata |
| Biến động | NV, khoản, số tiền, kỳ gốc, ghi chú | autocomplete, combobox, `WinNumberBox` ₫, combobox kỳ, `WinTextArea` | > 0, ≤ 1 tỷ, số nguyên |
| Quỹ SVC | Số tiền | `WinNumberBox` ₫ | ≥ 0 |
| Hệ số HQ | Hệ số | `WinNumberBox decimals=2` | 0–2, bước 0,05 |
| Trả lại | Lý do | `WinTextArea` | bắt buộc, ≤ 500 |

## 6. Yêu cầu phi chức năng

| Mã | Yêu cầu |
|---|---|
| NFR-01 | Tính 500 NV < 30 s (PRD §10); mục tiêu nội bộ P95 < 10 s trên Azure SQL S0 |
| NFR-02 | Engine tính là hàm thuần có unit test; ≥ 20 tình huống golden khớp từng đồng |
| NFR-03 | Dữ liệu lương chỉ trả cho người đủ quyền; không log số tiền; tệp xuất không lưu đĩa |
| NFR-04 | Bảng đã khóa bất biến qua mọi API |
| NFR-05 | Tham số đổi sau khóa không đổi kết quả bảng cũ (snapshot) |
| NFR-06 | Giao diện Fluent Win11, i18n vi / en / fr, mã thông báo dải **9xxx** |
| NFR-07 | Import biến động 2.000 dòng < 5 s; phiếu PDF < 300 ms; báo cáo 12 kỳ < 3 s |
