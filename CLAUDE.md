# Project: Hệ thống Quản lý Nhân sự Khách sạn (Hotel HR Management)

## Tech Stack
- **Frontend**: Vue 3 (Composition API, `<script setup>`), TypeScript, TailwindCSS (hoặc UI library bạn chọn), Apollo Client / Urql (GraphQL).
- **UI Style**: Toàn bộ giao diện Frontend Vue 3 bắt buộc tuân thủ quy chuẩn thiết kế Windows 11 Fluent Design trong skill win11-fluent-ui.
- **Backend**: ASP.NET Core (.NET 8/9/10), GraphQL (HotChocolate), Entity Framework Core (Code-First).
- **Database**: Microsoft SQL Server.

## Folder Structure
- `/backend`: ASP.NET Core Web API + GraphQL Server.
- `/frontend`: Vue 3 SPA.
- `/database`: Lưu trữ script SQL thuần, seed data và backup schema.
- `/docs`: Chứa `PRD.md` và `ROADMAP.md`.

## Coding Rules & Guardrails
1. **Database & EF Core**: Luôn tạo Entity ở Backend trước, chạy `dotnet ef migrations add <Name>` để quản lý thay đổi DB, đồng thời xuất bản script SQL cập nhật vào `/database/schema.sql`.
2. **GraphQL Strictness**: Đặt tên Query và Mutation rõ ràng theo nghiệp vụ (ví dụ: `taoHopDongLaoDong`, `phanCaNhanVien`). Luôn kiểm tra kỹ kiểu dữ liệu Non-null (`!`) và `Date`/`DateTime` giữa Schema Backend và Query Frontend để tránh lỗi mismatch.
3. **Workflow**: Không viết code ngay khi nhận yêu cầu lớn. Luôn lên kế hoạch (Plan Mode) và làm từng tính năng theo chiều dọc (DB -> GraphQL -> Vue UI).
4. **Git**: Nhắc người dùng hoặc tự động kiểm tra build (`dotnet build` và `npm run build`) trước khi hoàn thành mỗi task.