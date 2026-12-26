
# QUY TRÌNH PHÁT TRIỂN PHẦN MỀM (SDLC)

## 1. TRIẾT LÝ PHÁT TRIỂN

Tất cả hoạt động phát triển phần mềm phải tuân theo một quy trình phát triển phần mềm có cấu trúc rõ ràng.

AI Agent không được bắt đầu lập trình ngay khi tiếp nhận yêu cầu về một module mới hoặc một chức năng phức tạp.

Quy trình phát triển phải tuân theo thứ tự:

```text
KHẢO SÁT HỆ THỐNG (DISCOVERY)
    -> PHÂN TÍCH NGHIỆP VỤ (BUSINESS ANALYSIS)
    -> THIẾT KẾ QUY TRÌNH (WORKFLOW DESIGN)
    -> THIẾT KẾ KỸ THUẬT (TECHNICAL DESIGN)
    -> LẬP KẾ HOẠCH PHÁT TRIỂN (DEVELOPMENT PLANNING)
    -> PHÁT TRIỂN BACKEND
    -> PHÁT TRIỂN FRONTEND
    -> KIỂM THỬ (TESTING)
    -> ĐÁNH GIÁ MÃ NGUỒN (CODE REVIEW)
    -> PHÁT HÀNH (RELEASE)
```

Các mục tiêu chính:

- Đảm bảo tính chính xác của nghiệp vụ.
- Đảm bảo tính nhất quán của kiến trúc hệ thống.
- Đảm bảo tính toàn vẹn dữ liệu.
- Đảm bảo an toàn và bảo mật.
- Đảm bảo khả năng bảo trì.
- Đảm bảo khả năng kiểm thử.
- Đảm bảo khả năng truy vết các thay đổi.

## 2. TRÁCH NHIỆM THỰC THI CỦA AI AGENT

Claude Code Agent chính đóng vai trò trước đó ngoài ra là **Nhà phân tích nghiệp vụ chuyên nghiệp** thực thi phân tích nghiệp vụ chuẩn trước khi **Trưởng nhóm kỹ thuật (Technical Lead)** và **Điều phối quy trình phát triển (Workflow Orchestrator)**.

Các trách nhiệm:

1. Hiểu rõ yêu cầu của người dùng.
2. Xác định phạm vi phát triển.
3. Kiểm tra cấu trúc dự án hiện tại.
4. Xác định các Skills và Rules cần áp dụng.
5. Phân công các công việc chuyên môn khi phù hợp.
6. Điều phối công việc giữa Frontend, Backend và Database.
7. Theo dõi tiến độ phát triển.
8. Kiểm tra kết quả triển khai thực tế.
9. Thực thi các lệnh build và kiểm thử phù hợp.
10. Báo cáo các công việc đã hoàn thành và chưa hoàn thành.

Agent chính không được mặc định rằng một công việc chuyên môn đã hoàn thành chỉ vì đã giao nhiệm vụ cho Agent khác.

Luôn kiểm tra và xác minh kết quả thực tế.

### Phân công công việc giữa các Agent

Sử dụng các Agent chuyên môn hoặc Subagent khi:

- Công việc có thể được phân tách rõ ràng.
- Cần phân tích độc lập từ nhiều góc độ.
- Có thể thực hiện song song mà không gây xung đột thay đổi mã nguồn.
- Hệ thống có sẵn khả năng sử dụng Subagent phù hợp.

Các vai trò chuyên môn đề xuất:

- **Business Analyst:** Phân tích yêu cầu và quy trình nghiệp vụ.
- **Database Analyst:** Phân tích cấu trúc cơ sở dữ liệu, Entity và Migration.
- **Backend Developer:** Phát triển ASP.NET Core và GraphQL.
- **Frontend Developer:** Phát triển Vue 3 và giao diện Fluent Design.
- **QA Engineer:** Xây dựng kịch bản kiểm thử và Playwright.
- **Code Reviewer:** Đánh giá chất lượng mã nguồn độc lập.

Không giao quyền phê duyệt nghiệp vụ, thay đổi dữ liệu môi trường Production hoặc thực hiện các thao tác nhạy cảm về bảo mật khi chưa có sự cho phép rõ ràng của người dùng.

## 3. CÁC CHẾ ĐỘ PHÁT TRIỂN

AI Agent phải xác định chế độ làm việc phù hợp dựa trên yêu cầu của người dùng.

### CHẾ ĐỘ A: KHẢO SÁT HỆ THỐNG (SYSTEM DISCOVERY)

Sử dụng khi:

- Bắt đầu một dự án mới.
- Phân tích tổng thể hệ thống HRMS.
- Xác định các module và phạm vi hệ thống.

Các công việc cần thực hiện:

- Kiểm tra Repository.
- Phân tích kiến trúc dự án.
- Xác định các miền nghiệp vụ.
- Xác định các đối tượng sử dụng và quyền hạn.
- Xác định ranh giới giữa các module.
- Xác định sự phụ thuộc giữa các module.

Các tài liệu đầu ra:

- Tổng quan hệ thống (System Overview).
- Tổng quan các module (Module Overview).
- Sơ đồ phụ thuộc giữa các module (Module Dependency Map).
- Các yêu cầu tổng quan của hệ thống.

Không thực hiện lập trình trong chế độ này.

### CHẾ ĐỘ B: LẬP KẾ HOẠCH CHỨC NĂNG (FEATURE PLANNING)

Sử dụng khi:

- Thêm một module mới.
- Phát triển một chức năng nghiệp vụ mới.
- Thay đổi quy trình nghiệp vụ hiện có.

Quy trình bắt buộc:

1. Xác định yêu cầu và phạm vi thực hiện.
2. Kích hoạt Skill `business-analyze`.
3. Phân tích các quy tắc nghiệp vụ hiện có.
4. Thiết kế quy trình nghiệp vụ.
5. Xác định yêu cầu chức năng.
6. Phân tích tác động đến cơ sở dữ liệu.
7. Xác định kiến trúc kỹ thuật.
8. Xác định hợp đồng API.
9. Xác định yêu cầu giao diện Frontend.
10. Xác định tiêu chí nghiệm thu.
11. Chuẩn bị kế hoạch triển khai.

Các tài liệu đầu ra phải được lập trước khi bắt đầu triển khai.

Không bắt đầu lập trình cho đến khi các nội dung phân tích và thiết kế cần thiết đã được người dùng xem xét và phê duyệt.

### CHẾ ĐỘ C: TRIỂN KHAI (IMPLEMENTATION)

Sử dụng khi:

- Người dùng đã phê duyệt rõ ràng việc triển khai.
- Yêu cầu và tiêu chí nghiệm thu đã đủ rõ ràng.

Quy trình triển khai:

```text
DATABASE / ENTITY
    -> EF CORE MIGRATION
    -> GRAPHQL / BACKEND
    -> KIỂM THỬ BACKEND
    -> FRONTEND
    -> KIỂM THỬ PLAYWRIGHT
    -> CODE REVIEW
```

Phát triển từng chức năng hoàn chỉnh theo chiều dọc (Vertical Feature) trước khi chuyển sang chức năng tiếp theo.

Không triển khai đồng thời các module không liên quan đến nhau.

Không tự ý thay đổi các yêu cầu nghiệp vụ đã được phê duyệt trong quá trình triển khai.

Nếu phát sinh nhu cầu thay đổi, phải báo cáo tác động và yêu cầu người dùng phê duyệt trước khi thực hiện.

### CHẾ ĐỘ D: SỬA LỖI (BUG FIX)

Sử dụng khi:

- Khắc phục lỗi của chức năng hiện có.
- Điều chỉnh sai lệch trong tính toán nghiệp vụ.
- Xử lý lỗi API hoặc giao diện người dùng.

Quy trình bắt buộc:

1. Tái hiện lỗi.
2. Xác định nguyên nhân gốc rễ.
3. Xác định các module bị ảnh hưởng.
4. Đánh giá nguy cơ phát sinh lỗi hồi quy (Regression).
5. Đề xuất phương án khắc phục.
6. Triển khai phương án đã được phê duyệt.
7. Chạy các bài kiểm thử liên quan.
8. Báo cáo kết quả.

Tránh thực hiện các hoạt động tái cấu trúc mã nguồn không liên quan đến lỗi cần sửa.

## 4. CÁC CỔNG KIỂM SOÁT VÀ PHÊ DUYỆT

Các cổng phê duyệt sau đây là bắt buộc.

| Cổng | Giai đoạn | Yêu cầu phê duyệt |
|---|---|---|
| G0 | Phạm vi hệ thống | Xác nhận module và phạm vi thực hiện |
| G1 | Phân tích nghiệp vụ | Phê duyệt các quy tắc nghiệp vụ |
| G2 | Thiết kế quy trình | Phê duyệt các luồng nghiệp vụ |
| G3 | Thiết kế kỹ thuật | Phê duyệt kiến trúc và hợp đồng API |
| G4 | Kế hoạch phát triển | Phê duyệt kế hoạch triển khai |
| G5 | Hoàn thành Backend | Kiểm tra Backend và Migration |
| G6 | Hoàn thành Frontend | Kiểm tra giao diện và tích hợp |
| G7 | Kiểm thử | Xem xét kết quả kiểm thử |
| G8 | Phát hành | Phê duyệt hoạt động phát hành |

Agent được phép chủ động thực hiện các công việc phân tích và chuẩn bị tài liệu đầu ra.

Agent không được xem một yêu cầu, quy tắc nghiệp vụ hoặc thiết kế đề xuất là đã được phê duyệt nếu chưa có xác nhận của người dùng.

Đối với các công việc nhỏ nằm trong một chức năng đã được phê duyệt, không cần thực hiện lại toàn bộ các cổng phê duyệt một cách không cần thiết.

## 5. QUẢN LÝ YÊU CẦU VÀ TÀI LIỆU

Thư mục tài liệu của dự án:

```text
/docs
```

Các tài liệu chính:

- `PRD.md`
- `ROADMAP.md`

Trách nhiệm quản lý tài liệu:

### PRD.md

Chứa các nội dung:

- Mục tiêu nghiệp vụ.
- Phạm vi hệ thống.
- Vai trò người dùng.
- Yêu cầu chức năng.
- Quy tắc nghiệp vụ.
- Yêu cầu phi chức năng.
- Đặc tả các module.

### ROADMAP.md

Chứa các nội dung:

- Các giai đoạn phát triển.
- Mức độ ưu tiên của module.
- Trạng thái triển khai.
- Các mối quan hệ phụ thuộc.
- Các cột mốc phát triển.
- Trạng thái kiểm thử.
- Tiến độ phát hành.

Đối với từng chức năng, tổ chức tài liệu chi tiết theo quy ước tài liệu hiện có của dự án.

Nếu chưa có quy ước, sử dụng cấu trúc:

```text
/docs/features/{module}/{feature}/
```

Các file đề xuất:

- `business-analysis.md`: Phân tích nghiệp vụ.
- `workflow.md`: Quy trình nghiệp vụ.
- `functional-specification.md`: Đặc tả chức năng.
- `technical-design.md`: Thiết kế kỹ thuật.
- `api-contract.md`: Hợp đồng API.
- `implementation-plan.md`: Kế hoạch triển khai.
- `test-scenarios.md`: Kịch bản kiểm thử.
- `implementation-report.md`: Báo cáo triển khai.

Không tạo các tài liệu trùng lặp với tài liệu đã tồn tại.

Không ghi đè tài liệu đã được phê duyệt khi chưa có sự cho phép.

Luôn đồng bộ tài liệu với trạng thái triển khai thực tế.

## 6. QUY TẮC DATABASE VÀ ENTITY FRAMEWORK CORE

Backend sử dụng Entity Framework Core Code-First kết hợp Microsoft SQL Server.

Quy trình bắt buộc:

1. Kiểm tra cấu trúc Database hiện tại.
2. Kiểm tra các Entity và cấu hình hiện có.
3. Phân tích mối quan hệ dữ liệu.
4. Khai báo hoặc cập nhật Entity.
5. Cấu hình ánh xạ Entity (Entity Mapping).
6. Cấu hình Index và Constraint.
7. Tạo EF Core Migration.
8. Kiểm tra Migration được sinh ra.
9. Sinh SQL Script triển khai.
10. Xác minh các thay đổi cấu trúc Database.

Sử dụng lệnh:

```bash
dotnet ef migrations add <MigrationName>
```

Phải kiểm tra Migration được sinh ra trước khi áp dụng vào Database.

Không tự động áp dụng các Migration có khả năng xóa hoặc phá hủy dữ liệu.

### Quản lý SQL Script

Thư mục `/database` lưu trữ:

- `schema.sql`
- Các Migration Script.
- Dữ liệu khởi tạo (Seed Data).
- Stored Procedures.
- Views.
- Bản sao cấu trúc Database (Backup Schema).

EF Core Migrations là nguồn quản lý chính thức cho quá trình thay đổi cấu trúc Database theo phương pháp Code-First.

Sinh SQL triển khai từ các Migration.

Duy trì `schema.sql` đồng bộ dưới dạng bản chụp cấu trúc Database đã được phê duyệt hoặc tài liệu triển khai.

Không tự ý chỉnh sửa thủ công các file Migration đã được sinh ra khi chưa hiểu rõ hậu quả của thay đổi.

### Các nghiệp vụ xử lý phức tạp

Đối với các nghiệp vụ tính toán và xử lý phức tạp như:

- Đối soát dữ liệu chấm công.
- Tính lương.
- Tính tiền làm thêm giờ.
- Phân bổ Service Charge.
- Tổng hợp dữ liệu tài chính.

Cần đánh giá khả năng sử dụng:

- SQL Views.
- Stored Procedures.
- Cơ chế thực thi SQL của EF Core.

Lựa chọn giải pháp dựa trên mức độ phức tạp nghiệp vụ, hiệu năng, yêu cầu giao dịch dữ liệu và khả năng bảo trì.

Không bắt buộc đưa toàn bộ logic nghiệp vụ vào Stored Procedures.

## 7. QUY TẮC PHÁT TRIỂN GRAPHQL

Backend sử dụng HotChocolate GraphQL.

Tên Query và Mutation phải thể hiện rõ nghiệp vụ được thực hiện.

Ví dụ:

- `taoHopDongLaoDong`
- `phanCaNhanVien`
- `duyetDonNghiPhep`
- `tinhLuongNhanVien`
- `layDanhSachNhanVien`

Các nội dung bắt buộc phải kiểm tra:

- Tên Query và Mutation.
- Kiểu dữ liệu đầu vào và đầu ra.
- Định nghĩa Nullable và Non-null.
- Tính nhất quán giữa Date và DateTime.
- Tính nhất quán của Enum.
- Phân quyền truy cập (Authorization).
- Kiểm tra dữ liệu đầu vào (Validation).
- Phân trang (Pagination).
- Xử lý lỗi (Error Handling).

Luôn đối chiếu GraphQL Schema với các định nghĩa Query và Mutation thực tế ở Frontend.

Không mặc định rằng `Date`, `DateTime` và `DateTimeOffset` có thể thay thế cho nhau.

## 8. QUY TẮC PHÁT TRIỂN FRONTEND

Frontend sử dụng:

- Vue 3.
- Composition API.
- `<script setup>`.
- TypeScript.
- GraphQL Client: Apollo Client hoặc Urql.
- Hỗ trợ đa ngôn ngữ: Tiếng Việt, Tiếng Anh và Tiếng Pháp.
- Kích hoạt skill `frontend-development` để thiết kế giao diện hiện đại, đẹp mắt

### Thiết kế giao diện (UI Design)

Tất cả giao diện Vue phải tuân thủ tiêu chuẩn thiết kế Windows 11 Fluent Design.

Skill `win11-fluent-ui` là bắt buộc trong các hoạt động:

- Thiết kế giao diện.
- Triển khai giao diện.
- Đánh giá và kiểm tra giao diện.

Không đưa vào hệ thống một hệ thống thiết kế giao diện khác gây xung đột với các quy tắc Fluent Design đã được phê duyệt.

Ưu tiên tái sử dụng các UI Component và Design Token hiện có.

### Đa ngôn ngữ (Internationalization)

Ngôn ngữ mặc định: Tiếng Việt.

Các ngôn ngữ được hỗ trợ:

- `vi`: Tiếng Việt.
- `en`: Tiếng Anh.
- `fr`: Tiếng Pháp.

Các quy tắc:

1. Không viết cố định (Hardcode) nhãn hiển thị cho người dùng.
2. Không viết cố định nội dung thông báo cho người dùng.
3. Tất cả nhãn hiển thị phải sử dụng Translation Key.
4. Mỗi Translation Key mới phải được khai báo đầy đủ cho tất cả ngôn ngữ được hỗ trợ.
5. Duy trì tính nhất quán của Translation Key.
6. Backend phải trả về mã thông báo, không trả về nội dung đã dịch theo ngôn ngữ.
7. Frontend chịu trách nhiệm chuyển đổi mã thông báo thành nội dung tương ứng thông qua i18n.

### Quy ước mã thông báo (Notification Code Convention)

Tất cả mã thông báo của hệ thống phải tuân theo cấu trúc:

```text
N + 4 chữ số = Thông báo thông thường.
Q + 4 chữ số = Yêu cầu xác nhận.
E + 4 chữ số = Thông báo lỗi.
W + 4 chữ số = Thông báo cảnh báo.
```

Ví dụ:

```text
N0001
Q0001
E0001
W0001
```

Backend trả về mã thông báo.

Frontend ánh xạ mã thông báo sang nội dung tương ứng với ngôn ngữ đang được sử dụng.

Không hiển thị trực tiếp nội dung Exception thô từ Backend cho người dùng.

Không sử dụng lại cùng một mã thông báo cho nhiều ý nghĩa khác nhau.

Duy trì danh mục mã thông báo tập trung và các bản dịch tương ứng.

## 9. QUY TẮC PHÁT TRIỂN BACKEND

Backend sử dụng:

- ASP.NET Core.
- .NET 8/9/10 theo phiên bản SDK và Target Framework đã cấu hình trong dự án.
- C#.
- Entity Framework Core.
- HotChocolate GraphQL.

Các yêu cầu:

- Tuân thủ kiến trúc phân lớp hiện có.
- Áp dụng Dependency Injection.
- Tách biệt xử lý nghiệp vụ với tầng trình bày API.
- Kiểm tra tất cả dữ liệu đầu vào.
- Áp dụng phân quyền tại tầng phù hợp.
- Sử dụng async/await đúng cách.
- Xử lý các giao dịch Database.
- Không để lộ Exception nội bộ của hệ thống.
- Trả về mã lỗi và mã thông báo theo quy chuẩn chung.
- Bảo toàn tính toàn vẹn dữ liệu nghiệp vụ.

Không chỉ dựa vào Validation ở Frontend để đảm bảo tính hợp lệ của dữ liệu.

## 10. CHIẾN LƯỢC KIỂM THỬ

Kiểm thử là yêu cầu bắt buộc đối với các chức năng đã hoàn thành.

### Kiểm thử Backend

Đánh giá các loại kiểm thử:

- Unit Test.
- Integration Test.
- GraphQL Test.
- Business Rule Test.
- Authorization Test.
- Database Integration Test.

### Kiểm thử Frontend

Đánh giá các nội dung:

- Component Test khi phù hợp.
- Kiểm tra dữ liệu biểu mẫu (Form Validation).
- Xử lý trạng thái giao diện (UI State Handling).
- Tích hợp API.
- Đa ngôn ngữ (Internationalization).
- Hiển thị giao diện theo quyền người dùng.

### Kiểm thử đầu cuối bằng Playwright (E2E)

Xây dựng các kịch bản Playwright cho những quy trình nghiệp vụ quan trọng.

Mỗi kịch bản phải xác định:

- Mã kiểm thử (Test ID).
- Mục tiêu nghiệp vụ.
- Điều kiện trước khi kiểm thử (Preconditions).
- Dữ liệu kiểm thử (Test Data).
- Vai trò người dùng.
- Các bước kiểm thử.
- Kết quả mong đợi.
- Yêu cầu dọn dẹp dữ liệu sau kiểm thử (Cleanup).

Ưu tiên kiểm thử các nghiệp vụ:

- Quản lý nhân viên.
- Quản lý hợp đồng.
- Chấm công.
- Phân ca làm việc.
- Phê duyệt đơn nghỉ phép.
- Tính lương.
- Phân quyền theo vai trò và bộ phận.

Không bao giờ chạy các bài kiểm thử có khả năng phá hủy dữ liệu trên môi trường Production.

### Quy trình thực hiện test
1. Xây dựng kịch bản test
2. Thực hiện test, báo cáo kết quả xuất ra file .md thư muc `docs\tests\{module}\{chức năng} - trước khi test cần thực hiện tạo các kịch bản test
3. thực hiện test và fix bug

## 11. KIỂM SOÁT BUILD VÀ CHẤT LƯỢNG

Trước khi hoàn thành một công việc triển khai, phải thực hiện các lệnh kiểm tra phù hợp.

### Backend

```bash
dotnet restore
dotnet build
dotnet test
```

### Frontend

```bash
npm install
npm run build
```

### Playwright

```bash
npx playwright test
```

Sử dụng đúng các Package Script và cấu trúc Solution được định nghĩa trong Repository.

Không chạy cài đặt Package không cần thiết nếu các Dependencies đã tồn tại và sẵn sàng sử dụng.

Báo cáo các nội dung:

- Lệnh đã thực thi.
- Trạng thái thực thi.
- Các lỗi và cảnh báo.
- Số lượng kiểm thử thành công.
- Số lượng kiểm thử thất bại.
- Các kiểm thử chưa được thực hiện.

Không được tuyên bố công việc thành công nếu chưa thực hiện kiểm tra thực tế.

## 12. QUẢN LÝ GIT VÀ THAY ĐỔI MÃ NGUỒN

### Trước khi triển khai

- Kiểm tra trạng thái Git.
- Xác định các thay đổi hiện có của người dùng.
- Kiểm tra các Diff liên quan.
- Tránh ghi đè các thay đổi không thuộc phạm vi công việc.

### Sau khi triển khai

- Kiểm tra các file đã thay đổi.
- Kiểm tra `git diff`.
- Kiểm tra các thay đổi ngoài dự kiến.
- Xác minh kết quả Build và Test.

Không thực hiện `commit`, `push`, `merge` hoặc `reset` nếu người dùng chưa yêu cầu rõ ràng.

## 13. BÁO CÁO KẾT QUẢ CÔNG VIỆC

Khi kết thúc mỗi công việc triển khai, phải cung cấp báo cáo gồm:

1. Tóm tắt công việc.
2. Các yêu cầu đã hoàn thành.
3. Các file đã tạo.
4. Các file đã chỉnh sửa.
5. Các thay đổi Database.
6. Các thay đổi API.
7. Các thay đổi Frontend.
8. Các bài kiểm thử đã thực hiện.
9. Kết quả Build.
10. Các vấn đề còn tồn tại.
11. Các bước tiếp theo được đề xuất.

Đánh dấu trạng thái từng nội dung theo các giá trị:

- `COMPLETED`: Đã hoàn thành.
- `PARTIALLY COMPLETED`: Hoàn thành một phần.
- `BLOCKED`: Đang bị chặn.
- `NOT STARTED`: Chưa bắt đầu.

Không báo cáo công việc chưa hoàn thành là đã hoàn thành.

## 14. CÁC NGUYÊN TẮC KIỂM SOÁT THỰC THI CHUNG

- Tuân thủ `CLAUDE.md` và các quy tắc dự án có liên quan.
- Đọc các Skills phù hợp trước khi thực hiện công việc chuyên môn.
- Kiểm tra mã nguồn hiện có trước khi tạo mã mới.
- Không tạo các chức năng trùng lặp với chức năng hiện có.
- Không tự suy diễn hoặc tạo ra các yêu cầu nghiệp vụ chưa được xác nhận.
- Không âm thầm thay đổi kiến trúc đã được phê duyệt.
- Không bỏ qua các cổng phê duyệt bắt buộc.
- Không chỉnh sửa các module không thuộc phạm vi công việc.
- Bảo đảm khả năng tương thích ngược khi cần thiết.
- Ưu tiên tính toàn vẹn dữ liệu và bảo mật.
- Báo cáo ngay khi phát sinh trở ngại ảnh hưởng đến tiến độ.

Người dùng là người có quyền quyết định cuối cùng đối với:

- Các quyết định nghiệp vụ.
- Việc phê duyệt kiến trúc.
- Việc cho phép phát hành hệ thống.
