# 08 – Báo cáo phân tích nhu cầu & dự báo tuyển dụng

> Ngày: 2026-12-21 · Trạng thái: **Phân tích đề xuất – chưa triển khai** · Yêu cầu liên quan: [PRD §3.7.6](../PRD.md#376-phân-tích--dự-báo-nhu-cầu-nhân-sự), FR-TD-18
> Phạm vi: bổ sung góc nhìn phân tích cho HR và Trưởng bộ phận (TBP/HOD) trên quy trình tuyển dụng nội bộ của một khách sạn.

## 1. Tóm tắt điều hành

Đề xuất bổ sung khu vực **Phân tích nhu cầu** vào phân hệ Tuyển dụng. Khu vực này tổng hợp vị trí còn thiếu, việc cần xử lý gấp/bình thường và xu hướng nhu cầu tuyển theo tháng. Biểu đồ đường có phần lịch sử và phần dự báo mùa vụ, giúp HR/HOD chuẩn bị kế hoạch tuyển dụng sớm hơn.

Đây là công cụ hỗ trợ quyết định, không tự mở phiếu, duyệt tuyển, thay đổi định biên hoặc khẳng định số nhân viên cần cho một ca. Kết quả phải cho biết nguồn dữ liệu, độ tin cậy và khi nào dữ liệu chưa đủ để dự báo.

## 2. Bối cảnh và mục tiêu

PRD §3.7.5 hiện có báo cáo số phiếu đang tuyển, số vị trí còn thiếu, phễu, thời gian tuyển trung bình và tỷ lệ theo nguồn ứng tuyển. Những số liệu này mô tả hoạt động hiện tại/quá khứ, nhưng chưa giúp người quản lý:

- Nhìn nhanh các nhu cầu tuyển dụng sắp đến hạn và ưu tiên xử lý.
- So sánh nhu cầu tuyển theo bộ phận, chức danh, loại hình làm việc và lý do tuyển.
- Nhận diện tháng cao điểm lặp lại để chuẩn bị nguồn ứng viên, phỏng vấn và thời gian xử lý.
- Phân biệt xu hướng thực tế với số dự báo, tránh xem dự báo như cam kết tuyển dụng.

## 3. Người dùng và phạm vi dữ liệu

| Người dùng | Nhu cầu | Phạm vi đề xuất |
|---|---|---|
| HR | Theo dõi nhu cầu toàn khách sạn, ưu tiên phiếu, chuẩn bị nguồn tuyển và báo cáo cho quản lý | Theo phạm vi `TUYEN_DUNG.XEM` hiện có |
| TBP/HOD | Nắm vị trí còn thiếu và dự báo riêng của bộ phận mình để lập/yêu cầu nhu cầu sớm | Chỉ dữ liệu thuộc bộ phận/phạm vi hiện có của `TUYEN_DUNG.XEM` |

Tái sử dụng quyền và lọc phạm vi hiện hành; không đề xuất quyền mới ở bước phân tích. Không đưa tên, CCCD, điện thoại, email, CV, điểm phỏng vấn hoặc nhận xét ứng viên vào KPI/biểu đồ dự báo.

## 4. Phạm vi chức năng đề xuất

### 4.1 Thẻ chỉ số

| Chỉ số | Cách hiểu |
|---|---|
| Vị trí còn thiếu | Tổng `max(SoLuong - SoDaTiepNhan, 0)` của các phiếu đang tuyển `DangTuyen` |
| Phiếu cần xử lý | Số phiếu còn vị trí ở trạng thái `ChoThamDinh`, `ChoDuyet` hoặc `DangTuyen` |
| Nhu cầu gấp | Số phiếu/vị trí còn thiếu có ngày cần người đã đến hạn hoặc trong ngưỡng cảnh báo |
| Số tiếp nhận theo tháng | Số nhân viên đã tiếp nhận, nhóm theo tháng và bộ lọc |
| Thời gian tuyển trung bình | Giữ cùng định nghĩa đang dùng tại báo cáo tuyển dụng hiện tại |
| Tháng dự báo cao nhất | Tháng có số vị trí dự báo lớn nhất trong khoảng dự báo, kèm mức tin cậy/dải bất định |

Các thẻ cần có trạng thái tải, rỗng, lỗi và thiếu dữ liệu. Không hiển thị giá trị 0 như thể dữ liệu đã được tính thành công nếu nguồn truy vấn lỗi.

### 4.2 Nhãn ưu tiên xử lý

Nhãn ưu tiên là kết quả tính khi xem, không phải trạng thái nghiệp vụ hoặc dữ liệu phê duyệt:

1. Tính số vị trí còn thiếu `conThieu = max(SoLuong - SoDaTiepNhan, 0)`.
2. Chỉ xét các phiếu còn thiếu vị trí ở trạng thái `ChoThamDinh`, `ChoDuyet` hoặc `DangTuyen`.
3. Nếu `NgayCanCo <= hôm nay + ngưỡng cảnh báo`, gắn `Gấp`; nếu ngày cần người ở ngoài ngưỡng, gắn `Bình thường`.
4. Phiếu `TamDung`, `HoanThanh`, `TuChoi`, `DaHuy` không mang nhãn đang cần tuyển; hiển thị trạng thái riêng.
5. Sắp xếp danh sách theo mức ưu tiên, ngày cần người tăng dần, sau đó bộ phận/chức danh.

Đề xuất ngưỡng ban đầu là **30 ngày**, cấu hình được bằng tham số. HR/HOD cần xác nhận ngưỡng trước khi triển khai. Nhãn `Gấp` không tự gửi cảnh báo, không tự chuyển trạng thái và không thay thế quyền duyệt.

### 4.3 Biểu đồ đường theo mùa

- Độ phân giải mặc định: một điểm dữ liệu cho mỗi tháng.
- Bộ lọc: khoảng thời gian, bộ phận, chức danh, lý do tuyển, loại hình làm việc và nhóm lao động; bộ lọc phải tuân theo phạm vi người xem.
- Trục Y: số vị trí tuyển dụng; trục X: tháng.
- Hiển thị các chuỗi riêng biệt:
  - **Nhu cầu đã duyệt trong quá khứ** theo `NgayCanCo`.
  - **Số tiếp nhận thực tế** theo tháng.
  - **Vị trí còn thiếu hiện tại** từ phiếu đang `DangTuyen`.
  - **Dự báo** cho các tháng tương lai, dùng kiểu nét/màu phân biệt và có dải bất định hoặc nhãn độ tin cậy.
- Có chú giải, đơn vị, nguồn/khoảng dữ liệu và thông điệp “Chưa đủ dữ liệu dự báo”. Bảng số liệu thay thế cần truy cập được khi biểu đồ không tải hoặc người dùng cần đọc bằng trình hỗ trợ.
- Khoảng dự báo khởi đầu đề xuất: **12 tháng**, có thể chọn 3/6/12 tháng nếu hiệu năng và dữ liệu đáp ứng.

Không cộng trực tiếp số dự báo với vị trí còn thiếu hiện tại để tạo ra “thiếu hụt định biên”: Module 2 chưa có kế hoạch định biên được phê duyệt làm chuẩn so sánh.

## 5. Nguồn dữ liệu và định nghĩa phân tích

| Nguồn | Trường/ý nghĩa dùng trong báo cáo |
|---|---|
| `PhieuNhuCauTuyenDung` | `BoPhanId`, `ChucDanhId`, `LyDo`, `LoaiHinhLamViec`, `NhomLaoDong`, `NgayCanCo`, `NgayDuyet`, `SoLuong`, `SoDaTiepNhan`, `TrangThai` |
| `HoSoTuyenDung` | `TrangThai`, `NgayKetThuc`, `NhanVienId` để đối chiếu hồ sơ đã tiếp nhận; chỉ dùng dữ liệu tổng hợp |
| `LichSuXuLyTuyenDung` | Xác định chuyển trạng thái, trả lại, hủy hoặc đóng sớm để kiểm tra chất lượng chuỗi lịch sử |
| `NhanVien` / quyết định đã áp dụng | `NgayVaoLam`, quy mô nhân sự hiện tại và trường hợp nghỉ việc đã được xác nhận, chỉ để làm ngữ cảnh nếu báo cáo cần; không thay thế định biên |

Đề xuất quy tắc tập dữ liệu:

- Nhu cầu quá khứ dựa trên phiếu có `NgayDuyet` và ngày cần người; loại phiếu nháp, chờ duyệt, từ chối, hủy và dữ liệu lỗi khỏi chuỗi huấn luyện.
- Nhu cầu đang mở tách riêng khỏi lịch sử; không coi vị trí còn thiếu của phiếu hiện hành là kết quả thực tế của tháng quá khứ.
- Số tiếp nhận thực tế là chuỗi riêng, không dùng thay cho số vị trí đã yêu cầu.
- Phiếu đóng sớm cần được đánh dấu riêng từ lịch sử xử lý. Nếu không phân biệt được đóng sớm với tuyển đủ, không đưa số lượng yêu cầu đó vào tập huấn luyện cho đến khi HR thống nhất cách hiệu chỉnh.
- Dùng `NgayCanCo` làm mốc mùa vụ cho nhu cầu được phê duyệt; dùng `HoSoTuyenDung.NgayKetThuc` của hồ sơ `DaTiepNhan` làm mốc số tiếp nhận thực tế (đối chiếu `NhanVien.NgayVaoLam` khi cần). Bản ghi thiếu ngày phải được báo là thiếu dữ liệu, không tự gán vào tháng khác. Không trộn hai mốc trên cùng một chuỗi.

## 6. Phương pháp dự báo đề xuất

### 6.1 MVP dễ giải thích

1. Tạo chuỗi tháng từ nhu cầu đã duyệt, tổng hợp theo bộ lọc; giữ tháng không phát sinh nhu cầu là 0 chỉ khi xác nhận dữ liệu tháng đó đầy đủ.
2. Với tối thiểu **24 tháng dữ liệu sử dụng được** (hai chu kỳ mùa vụ), dùng đường cơ sở mùa vụ: trung vị nhu cầu của cùng tháng trong các năm trước. Nếu dữ liệu hỗ trợ, có thể so sánh với đường cơ sở xu hướng đơn giản.
3. Đánh giá bằng backtest cuốn chiếu trên các tháng đã biết; chọn phương pháp có sai số tốt hơn so với đường cơ sở đơn giản. Báo cáo sai số và phạm vi ngày kiểm thử.
4. Tạo dải bất định từ sai số lịch sử và làm tròn theo đơn vị vị trí; tránh hiển thị độ chính xác giả như 2,37 nhân viên.
5. Nếu có dưới 24 tháng dữ liệu, tháng bị thiếu nhiều, hoặc backtest không đáng tin cậy, chỉ hiện chuỗi lịch sử và thông báo thiếu dữ liệu; không nội suy rồi trình bày như dự báo mùa vụ.

Đây là đề xuất, chưa chốt thuật toán. Không cần mô hình AI/ML cho phiên bản đầu. Phương pháp cuối cần được kiểm định trên dữ liệu khách sạn và HR/HOD phê duyệt trước khi đưa ra quyết định tuyển dụng dựa trên kết quả.

### 6.2 Ý nghĩa và giới hạn

- Dự báo phản ánh **mẫu nhu cầu tuyển dụng đã được phê duyệt trong quá khứ**, không chứng minh rằng nhu cầu tương lai sẽ giống quá khứ.
- Không có dữ liệu công suất phòng, đặt phòng đoàn, tiệc/sự kiện hoặc kế hoạch ngân sách thì không thể kết luận mùa cao điểm kinh doanh hay nhu cầu định biên chính xác.
- Không dự báo nhu cầu nhân lực theo từng ca/vị trí vận hành. Cần dữ liệu định biên, lịch làm việc và tải công việc từ các phân hệ liên quan (đặc biệt M4) để làm bước phân tích riêng.
- Thay đổi cơ cấu tổ chức, chức danh, chính sách, quy mô kinh doanh hoặc quy trình duyệt có thể làm lịch sử không còn so sánh được; cần ghi chú/loại trừ khoảng dữ liệu bất thường.

## 7. Yêu cầu phi chức năng và vận hành

- Áp dụng xác thực, `TUYEN_DUNG.XEM` và bộ lọc phạm vi ở cả truy vấn tổng hợp; không tải toàn bộ hồ sơ ứng viên lên FE để tính báo cáo.
- Chỉ trả dữ liệu tổng hợp. Export (nếu được duyệt bổ sung) phải giữ nguyên quyền, phạm vi và không chứa dữ liệu cá nhân ứng viên.
- Tính toán không được làm chậm luồng lập/duyệt phiếu; ưu tiên truy vấn tổng hợp/view hoặc cache có hạn dùng rõ ràng sau khi đo trên SQL Server dev.
- Hiển thị thời điểm cập nhật dữ liệu, độ dài lịch sử, phạm vi lọc, phương pháp và mức tin cậy để người dùng hiểu giới hạn.
- Biểu đồ dùng hệ màu theo token của dự án, có tương phản ở sáng/tối, có phân biệt không chỉ bằng màu (nét liền/đứt, chú giải/bảng).

## 8. Tiêu chí nghiệm thu đề xuất

1. HR xem được tổng hợp toàn khách sạn; TBP/HOD chỉ xem được bộ phận trong phạm vi. Truy vấn trực tiếp ngoài phạm vi bị từ chối/lọc ở backend.
2. Bộ lọc cho ra cùng một tập phiếu ở KPI, bảng ưu tiên và biểu đồ; các trạng thái từ chối/hủy/nháp không bị tính thành nhu cầu đã duyệt.
3. Ngưỡng cảnh báo cấu hình được; phiếu đến hạn/đúng ngưỡng được gắn `Gấp`, ngoài ngưỡng là `Bình thường`; phiếu tạm dừng không bị gắn nhãn đang cần tuyển.
4. Dữ liệu lịch sử và số tiếp nhận có mốc ngày/định nghĩa riêng, không cộng lẫn với dự báo.
5. Khi thiếu 24 tháng dữ liệu sử dụng được, giao diện không tạo đường dự báo mùa vụ; thông báo lý do và vẫn cho xem lịch sử.
6. Khi đủ dữ liệu, dự báo có khoảng thời gian, phương pháp, mức tin cậy và kết quả backtest; có bảng truy cập tương đương biểu đồ.
7. Không có dữ liệu định danh ứng viên trong API/biểu đồ/export phân tích.
8. Người dùng xác nhận rằng dự báo không tự duyệt phiếu, không tự thay đổi số lượng tuyển và không đại diện cho kế hoạch định biên.

## 9. Kịch bản kiểm thử cần thực hiện

| Mã | Kịch bản | Kết quả mong đợi |
|---|---|---|
| A1 | Phiếu `DangTuyen`, còn thiếu vị trí, hạn đúng hôm nay hoặc trong ngưỡng | Nhãn `Gấp`, thứ tự theo ngày cần người |
| A2 | Phiếu `ChoThamDinh`/`ChoDuyet` gấp; phiếu `TamDung` cùng hạn | Phiếu chờ duyệt được đánh dấu cần xử lý; phiếu tạm dừng không bị xem là đang tuyển |
| A3 | Trạng thái `DaHuy`, `TuChoi`, `Nhap` và phiếu `HoanThanh` | Không tính vào nhu cầu đang mở; nhu cầu đã duyệt quá khứ theo quy tắc dữ liệu |
| A4 | HR và TBP truy vấn cùng bộ lọc | HR thấy dữ liệu theo quyền; TBP chỉ thấy bộ phận mình và không thể mở rộng bằng tham số |
| A5 | Lịch sử 18 tháng hoặc thiếu các tháng liên tiếp | Không hiển thị dự báo mùa vụ; nêu tình trạng dữ liệu |
| A6 | Lịch sử 24+ tháng, có phiếu hủy/đóng sớm | Hủy bị loại; đóng sớm được gắn cờ hoặc xử lý theo quy tắc HR đã chốt; kết quả có backtest |
| A7 | So sánh biểu đồ và bảng | Điểm dữ liệu, bộ lọc, đơn vị, tháng và chuỗi lịch sử/dự báo khớp nhau |
| A8 | Kiểm tra API/response và export (nếu có) | Không trả tên, thông tin liên lạc, giấy tờ, CV hay nhận xét ứng viên |

Các kịch bản này được tóm tắt trong [TC-TD-18](07-ke-hoach-kiem-thu.md#27-tuyển-dụng). Đây là kế hoạch kiểm thử, chưa phải kết quả đã chạy.

## 10. Câu hỏi cần HR/HOD xác nhận

1. Ngưỡng `Gấp` 30 ngày có phù hợp mọi bộ phận không, hay cần ngưỡng riêng theo nhóm chức danh?
2. Khoảng dự báo mặc định 12 tháng có hữu ích không; có cần xem theo tuần cho nhu cầu thời vụ/tiệc?
3. HR chấp nhận tối thiểu 24 tháng lịch sử để bật dự báo mùa vụ hay muốn chờ 36 tháng?
4. Phiếu đóng sớm được dùng như tín hiệu nhu cầu ban đầu, hiệu chỉnh theo số đã tiếp nhận, hay loại khỏi dự báo?
5. Có nguồn dữ liệu kế hoạch công suất phòng, đoàn/tiệc hoặc ngân sách được phép tích hợp ở giai đoạn sau không?
6. Có cần xuất báo cáo Excel/PDF, hay biểu đồ và bảng trong ứng dụng là đủ cho bản đầu?

## 11. Khuyến nghị triển khai

1. HR/HOD xác nhận thuật ngữ, ngưỡng ưu tiên, ý nghĩa các chuỗi và chính sách dữ liệu đóng sớm.
2. Đo độ đầy đủ của dữ liệu tuyển dụng lịch sử; chạy backtest trước khi cam kết dự báo theo mùa.
3. Thiết kế API tổng hợp và kiểm thử quyền/phạm vi trước; không xử lý suy luận ở UI.
4. Xây giao diện dùng biểu đồ đường và bảng cùng dữ liệu, có giải thích độ tin cậy và trạng thái thiếu dữ liệu.
5. UAT với HR/HOD qua ít nhất một bộ phận vận hành và một bộ phận văn phòng; không dùng dự báo để tự động ra quyết định.

FR-TD-18 là phần mở rộng được ghi nhận trong PRD/SRS. Tài liệu này **không** tự thay đổi trạng thái 2F, ước lượng công việc hay lịch triển khai; cần chủ sở hữu sản phẩm xác nhận khi lập kế hoạch tiếp theo.
