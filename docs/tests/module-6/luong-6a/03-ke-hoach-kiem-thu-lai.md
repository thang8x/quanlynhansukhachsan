# Kế hoạch kiểm thử lại – Module 6, đợt 6A (các ca chưa chạy / chưa đạt)

| Thuộc tính | Giá trị |
|---|---|
| Lập ngày | 2026-12-28 |
| Căn cứ | [02-bao-cao-kiem-thu.md](02-bao-cao-kiem-thu.md) §3 · code review 6A (2026-12-28) · [07-ke-hoach-kiem-thu.md](../../../module-6/07-ke-hoach-kiem-thu.md) |
| Thời điểm chạy | Sau khi hoàn thành dự án (trước G8 phát hành) – hoặc sớm hơn khi điều kiện "Phụ thuộc" của từng ca đã đủ |
| Môi trường | SQL Server Dev riêng / DB `HotelHR_E2E` (API 5189, Vite 5174). **Không chạy trên Production** |
| Cách ghi kết quả | Cập nhật cột *Trạng thái*, *Ngày chạy*, *Ghi chú* ngay trong file này; lỗi mới ghi thêm vào §6 |

Trạng thái: ⬜ Chưa chạy · ✅ Đạt · ❌ Không đạt · ⏸ Chờ phụ thuộc

## 1. Ca chưa đạt trong đợt 6A

| Mã | Ca | Hiện tượng | Điều kiện kiểm lại | Kỳ vọng | Trạng thái | Ngày chạy | Ghi chú |
|---|---|---|---|---|---|---|---|
| RT-6A-01 | `TC_IMP_05_hai_nghin_dong_duoi_5_giay` (P5) | Chạy riêng đạt; chạy cùng toàn bộ `dotnet test` trượt (12,4 s) do đo thời gian khi xUnit chạy song song trên SQLite | Đã xử lý review M-01 (tách collection không song song / tag `Perf`) | `dotnet test` toàn bộ đạt, chạy lại 3 lần liên tiếp không trượt | ⬜ | 2026-12-29 | Đã sửa M-01: `TC_IMP_05` đạt trong lượt toàn bộ (1/3 lượt yêu cầu). Lượt đó trượt `TC_TD_08` (M5) – xem RT-6A-27 |
| RT-6A-27 | `PhanCaTuDongTests.TC_TD_08_100_nhan_vien_31_ngay_duoi_5_giay` (M5) | Trượt khi chạy cùng toàn bộ suite, chạy riêng đạt – cùng nguyên nhân M-01 | Áp cách xử lý của M-01 (collection `HieuNang`) – cần người dùng cho phép vì thuộc M5 | `dotnet test` toàn bộ 3 lần liên tiếp không trượt | ❌ | 2026-12-29 | Ngoài phạm vi 6A |

## 2. Ca chưa kiểm thử – thuộc phạm vi 6A

### 2.1 Hiệu năng & đồng thời trên SQL Server thật
Test backend chạy SQLite: bỏ qua `RowVersion`, `KhoaUngDungAsync` là no-op ⇒ các ca dưới đây chỉ kiểm được trên SQL Server.

| Mã | Ca | Phụ thuộc | Bước | Kỳ vọng | Trạng thái | Ngày chạy | Ghi chú |
|---|---|---|---|---|---|---|---|
| RT-6A-02 | P5 – Import 2.000 dòng trên SQL Server Dev | — | Import tệp 2.000 dòng hợp lệ vào kỳ Mở, đo 5 lần | Mỗi lần < 5 s | ⬜ | | |
| RT-6A-03 | Xung đột `rowVersion` khi sửa khoản lương | — | 2 phiên cùng mở drawer một khoản → phiên A lưu → phiên B lưu | B nhận lỗi `DU_LIEU_DA_THAY_DOI` (thông báo đúng mã), dữ liệu là của A | ⬜ | | |
| RT-6A-04 | Xung đột `rowVersion` khi sửa quỹ SVC | — | Như trên với ô quỹ SVC của cùng kỳ | Như trên | ⬜ | | |
| RT-6A-05 | Khóa ứng dụng theo kỳ: import + nhập tay đồng thời | — | Phiên A ghi import lớn, phiên B thêm biến động tay cùng kỳ trong lúc A chạy | Không lỗi deadlock; cả hai được ghi tuần tự; cờ "cần tính lại" đúng | ⬜ | | |
| RT-6A-06 | Sửa biểu thuế / tham số đồng thời | Đã xử lý review M-02 | 2 phiên cùng lưu một phiên bản (cùng ngày hiệu lực) | Hai lần lưu chạy tuần tự (khóa `CauHinhLuong`), không lỗi hệ thống / không vấp unique; giá trị cuối là của phiên lưu sau (thiết kế không có `rowVersion` – 06 §7 dòng 15) | ⬜ | | |
| RT-6A-07 | Sửa cấu hình đúng lúc khóa kỳ | Đợt 6C (thao tác khóa kỳ) + M-02 | Phiên A khóa kỳ T; phiên B đồng thời lưu tham số hiệu lực trong kỳ T | Thay đổi của B bị chặn (`CAU_HINH_DA_SU_DUNG`), kỳ T không bị ảnh hưởng | ⏸ | | |

### 2.2 Giao diện chưa có E2E

| Mã | Ca | Phụ thuộc | Bước | Kỳ vọng | Trạng thái | Ngày chạy | Ghi chú |
|---|---|---|---|---|---|---|---|
| RT-6A-08 | Tab Quỹ SVC & hệ số HQ | — | Kỳ Mở → tab SVC & hệ số → nhập quỹ → Lưu; sửa hệ số 2 NV, dán một cột giá trị → Lưu | Toast N9016 / N9017; dòng đã sửa được đánh dấu; dán điền xuống đúng thứ tự; giá trị ngoài 0–2 bị chặn | ⬜ | | |
| RT-6A-09 | Lưu hệ số HQ > 500 dòng | Dữ liệu > 500 NV | Sửa > 500 dòng → Lưu | Gửi theo lô ≤ 500, tất cả được ghi, một toast tổng | ⬜ | | |
| RT-6A-10 | Biểu thuế: tạo phiên bản mới, sửa phiên bản chưa dùng | — | Tab Biểu thuế → Tạo phiên bản mới từ 01 tháng sau → sửa bậc → Lưu | Toast N9011; "từ" của bậc sau tự nối "đến" bậc trước; bậc không liên tục bị chặn | ⬜ | | |
| RT-6A-11 | Phiên bản biểu thuế đã dùng bị khóa | Đợt 6C (có kỳ đã khóa) | Chọn phiên bản hiệu lực ≤ kỳ khóa cuối | Không có nút "Sửa phiên bản" | ⏸ | | |
| RT-6A-12 | Tham số đã dùng hiển thị khóa | Đợt 6C | Mở drawer tham số có giá trị ≤ kỳ khóa cuối | Dòng lịch sử có biểu tượng khóa; ngày hiệu lực ≤ kỳ khóa bị từ chối (E9005/E9006) | ⏸ | | |
| RT-6A-13 | Biến động truy lĩnh có kỳ gốc | Đợt 6C (kỳ `DA_KHOA`) | Thêm biến động khoản `TRUY_LINH` → chọn kỳ gốc | Combobox chỉ có kỳ đã khóa trước kỳ hiện tại; thiếu kỳ gốc ⇒ lỗi đúng ô | ⏸ | | |
| RT-6A-14 | Chặn nhập liệu khi bảng đã trình / khóa | Đợt 6C | Trình bảng lương → mở tab Biến động / SVC & hệ số | InfoBar "khóa nhập"; nút Thêm / Import / Lưu ẩn hoặc khóa; backend từ chối nếu gọi thẳng | ⏸ | | |
| RT-6A-15 | Import – tệp biên | — | Lần lượt: sai tiêu đề; quá số dòng tối đa; > 5 MB; đuôi không phải `.xlsx`; tệp có dòng trùng | Thông báo đúng mã cho từng loại; dòng trùng chỉ cảnh báo W9037, vẫn ghi được | ⬜ | | |
| RT-6A-16 | Lọc / tìm / phân trang lưới biến động | — | Lọc bộ phận, khoản, nguồn; gõ tên NV; sang trang 2 | Kết quả đúng; chip tổng theo khoản khớp bộ lọc | ⬜ | | |

### 2.3 Phân quyền trên giao diện (E2E đợt 6A chỉ chạy bằng `kt.demo`)

| Mã | Vai trò | Bước | Kỳ vọng | Trạng thái | Ngày chạy | Ghi chú |
|---|---|---|---|---|---|---|
| RT-6A-17 | GM (2T) / vai trò chỉ có `CAU_HINH.XEM` | Mở Cấu hình lương | InfoBar chỉ đọc; không có nút Thêm / Sửa / Lưu | ⬜ | | |
| RT-6A-18 | HR (1T – có `CAU_HINH.SUA_LUONG`, không có `BANG_LUONG.XEM`) | Mở menu Lương | Thấy Cấu hình lương, sửa được; không thấy Bảng lương; vào thẳng URL kỳ ⇒ bị chặn | ⬜ | | |
| RT-6A-19 | Vai trò có `BANG_LUONG.XEM` nhưng không có `BANG_LUONG.TINH` | Mở trang kỳ | Xem được biến động / SVC; không có nút ghi; tải tệp mẫu bị chặn | ⬜ | | |
| RT-6A-20 | Nhân viên thường | Vào thẳng `/luong/bang-luong`, `/luong/cau-hinh` | Bị chặn bởi guard; API trả lỗi quyền | ⬜ | | |

### 2.4 Đa ngôn ngữ & khả năng truy cập

| Mã | Ca | Phụ thuộc | Kỳ vọng | Trạng thái | Ngày chạy | Ghi chú |
|---|---|---|---|---|---|---|
| RT-6A-21 | Đổi en / fr trên Cấu hình lương, Danh sách kỳ, Trang kỳ, form, modal import | — | Không còn chuỗi tiếng Việt cứng (trừ tên khoản / tham số lấy từ DB khi chưa có bản dịch); bố cục không vỡ khi chuỗi dài | ⬜ | | |
| RT-6A-22 | Hộp thoại xác nhận có tên truy cập | Đã xử lý review L-03 (`WinDialog`) | `getByRole('dialog', { name })` tìm được; trả kịch bản E2E-M6-03 về chọn theo tên | ⏸ | | |

## 3. Kiểm lại sau khi sửa các phát hiện code review 6A

| Phát hiện | Ca kiểm lại | Trạng thái | Ngày chạy |
|---|---|---|---|
| M-01 Test hiệu năng chập chờn | RT-6A-01 – đã sửa, đạt 1 lượt toàn bộ; còn chạy đủ 3 lượt | ⬜ | 2026-12-29 |
| M-02 Cấu hình lương không có transaction / khóa | Hồi quy xUnit cấu hình (đạt, SQLite – khóa là no-op); hành vi đồng thời thật: RT-6A-06, RT-6A-07 trên SQL Server | ⬜ | Code đã sửa 2026-12-29; chờ chạy RT-6A-06/07 |
| M-03 Truy vấn lặp danh sách kỳ, FE tải mọi kỳ | `TC_KY_04` + `LuongGraphQLTests` đạt; trang kỳ dùng `chiTietKyLuong`; E2E 16-luong-6a 4/4 | ✅ | 2026-12-29 |
| L-01 Tìm / phân trang trong bộ nhớ | RT-6A-16 + đo với ≥ 5.000 biến động / kỳ | ⬜ | |
| L-02 Thông báo lỗi quỹ SVC | Unit (`docQuySvc`, `TC_KY_02` – E9028) đạt; còn kiểm trên giao diện: nhập quỹ âm / > 100 tỷ ⇒ thông báo E9028 ở cả vi/en/fr | ⬜ | Unit đạt 2026-12-29; UI chưa chạy |
| L-03 `WinDialog` thiếu tên truy cập | RT-6A-22 | ⬜ | |

## 4. UAT liên quan 6A (Kế toán / GM)

| Mã | Nội dung | Trạng thái | Người xác nhận | Ngày |
|---|---|---|---|---|
| RT-6A-23 | Giá trị ⚖️ tham số lương (BH, giảm trừ, trần, đoàn phí, SVC) đúng quy định hiện hành | ⬜ | | |
| RT-6A-24 | Biểu thuế TNCN 5 bậc seed đúng quy định hiện hành | ⬜ | | |
| RT-6A-25 | Danh mục 28 khoản lương seed đủ và đúng tính chất (chịu thuế / tính BH) | ⬜ | | |
| RT-6A-26 | Tệp mẫu import dùng được với dữ liệu Kế toán thực tế | ⬜ | | |

## 5. Ngoài phạm vi 6A (theo dõi ở kế hoạch của đợt tương ứng)
E2E-M6-05..14, golden G01–G29, hiệu năng P1–P4, P6 và TC-TL / TC-DK / TC-PL / TC-XB trong [07](../../../module-6/07-ke-hoach-kiem-thu.md) thuộc 6B–6D. Không lặp lại ở đây.

## 6. Nhật ký lần chạy lại

| Lần | Ngày | Người chạy | Phạm vi | Đạt / Tổng | Lỗi mới |
|---|---|---|---|---|---|
| 1 | 2026-12-29 | Claude (sau sửa review) | `dotnet test` toàn bộ, vitest, build FE, E2E 16-luong-6a | BE 924/925 · FE 272/272 · E2E 4/4 | Không có lỗi mới của 6A; `TC_TD_08` (M5) trượt khi chạy song song → RT-6A-27 |
