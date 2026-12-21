# Project: Hệ thống Quản lý Nhân sự Khách sạn (Hotel HR Management)

## Tech Stack
- **Frontend**: Vue 3 (Composition API, `<script setup>`), TypeScript, TailwindCSS (hoặc UI library bạn chọn), Apollo Client / Urql (GraphQL), sử dụng đa ngôn ngữ tiếng Anh / Pháp / Việt (mặc định là tiếng Việt).
- **UI Style**: Toàn bộ giao diện Frontend Vue 3 bắt buộc tuân thủ quy chuẩn thiết kế Windows 11 Fluent Design trong skill win11-fluent-ui.
- **Backend**: ASP.NET Core (.NET 8/9/10), GraphQL (HotChocolate), Entity Framework Core (Code-First).
- **Database**: Microsoft SQL Server.

## Folder Structure
- `/backend`: ASP.NET Core Web API + GraphQL Server.
- `/frontend`: Vue 3 SPA.
- `/database`: Lưu trữ script SQL thuần, seed data và backup schema.
- `/docs`: Chứa `PRD.md` và `ROADMAP.md`.

## Quy trình phát triển xây dựng
1. Thực hiện các bước phân tích hệ thống , yêu cầu nghiệp vụ xuất bản các yêu cầu chức năng module, và BE cũng như FE
2. Phân tích flow chart nghiệp vụ hệ thống tức là phần thiết kế chi tiết các chức năng
3. Chuẩn bị kế hoạch phát triển theo chuẩn phát triển phần mềm 
4. Thực hiện code thứ tự từ BE đến FE
5. Thực hiện test playwright xây dựng kịch bản test

## Coding Rules & Guardrails
1. **Database & EF Core**: Luôn tạo Entity ở Backend trước, chạy `dotnet ef migrations add <Name>` để quản lý thay đổi DB, đồng thời xuất bản script SQL cập nhật vào `/database/schema.sql`.
2. **GraphQL Strictness**: Đặt tên Query và Mutation rõ ràng theo nghiệp vụ (ví dụ: `taoHopDongLaoDong`, `phanCaNhanVien`). Luôn kiểm tra kỹ kiểu dữ liệu Non-null (`!`) và `Date`/`DateTime` giữa Schema Backend và Query Frontend để tránh lỗi mismatch.
3. **Workflow**: Không viết code ngay khi nhận yêu cầu lớn. Luôn lên kế hoạch (Plan Mode) và làm từng tính năng theo chiều dọc (DB -> GraphQL -> Vue UI).
4. **Git**: Nhắc người dùng hoặc tự động kiểm tra build (`dotnet build` và `npm run build`) trước khi hoàn thành mỗi task.
5. **Database 2**: Đối với các nghiệp vụ phức tạp như đối soát công, lương, hoặc tính lương đòi hỏi nhiều bảng kết hợp thì chuyển qua store procedure, cần thiết tạo các views để truy vấn trực tiếp.
6. **Fontend**: QUy chuẩn chung là không fixed chữ với label vì sử dụng đa ngôn ngữ, ngoài ra các thông báo đều quy định bằng mã (N = thông báo thông thường, Q = thông báo để xác nhận, E = thông báo lỗi, W = thông báo cảnh báo), mỗi mã quy định từ ký tự đầu tiên xác nhận loại thông báo, tiếp theo gồm 4 chữ số. 
7. **Backend**: nội dung thông báo từ BE cũng là mã qua phía FE sẽ dịch