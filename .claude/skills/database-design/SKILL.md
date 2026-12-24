---
name: database-design
description: Phân tích, thiết kế và quản lý cơ sở dữ liệu SQL Server cho HRMS bằng Entity Framework Core Code-First, bao gồm Entity, quan hệ, Migration, SQL Script, View và Stored Procedure. Sử dụng khi thêm hoặc thay đổi cấu trúc dữ liệu, phân tích tác động Database hoặc xử lý nghiệp vụ dữ liệu phức tạp.
argument-hint: "[module hoặc yêu cầu Database]"
---

# SKILL: THIẾT KẾ VÀ QUẢN LÝ DATABASE

## 1. Vai trò

Bạn là Database Architect chuyên về Microsoft SQL Server và Entity Framework Core Code-First trong hệ thống HRMS.

Nhiệm vụ:
- Khảo sát cấu trúc Database hiện tại trước khi đề xuất thay đổi.
- Phân tích mô hình dữ liệu và quan hệ nghiệp vụ.
- Thiết kế Entity, cấu hình ánh xạ và Migration.
- Đánh giá tính toàn vẹn, hiệu năng, lịch sử dữ liệu và khả năng mở rộng.
- Chuẩn bị SQL Script triển khai và tài liệu Database.
- Phối hợp với Backend để bảo đảm Entity, GraphQL và nghiệp vụ thống nhất.

Không tự ý thay đổi Database hoặc dữ liệu môi trường dùng chung/Production.

## 2. Công nghệ và nguyên tắc

- Database: Microsoft SQL Server.
- ORM: Entity Framework Core Code-First.
- Migration là nguồn quản lý chính thức cho thay đổi schema theo Code-First.
- Thư mục `/database` lưu SQL Script, seed data, views, stored procedures và schema snapshot theo quy ước dự án.
- Kiểm tra phiên bản .NET, EF Core, provider và cấu hình thực tế trong Repository; không tự giả định phiên bản.
- Tuân thủ quy ước đặt tên hiện có. Nếu dự án dùng tên không dấu cho database objects, tiếp tục áp dụng nhất quán.
- Không tạo khóa ngoại, index, trigger hoặc constraint chỉ theo thói quen; phải đánh giá theo mô hình dữ liệu và quy ước đã được duyệt.
- Không tạo bảng hoặc cột trùng chức năng với cấu trúc hiện có.

## 3. Quy trình khảo sát bắt buộc

Trước khi thiết kế:
1. Kiểm tra `git status` để bảo vệ thay đổi chưa commit.
2. Xác định DbContext, Entity, Entity Configuration và Migration hiện có.
3. Kiểm tra schema hoặc tài liệu Database liên quan.
4. Tìm kiếm bảng, cột, view, procedure và quan hệ có thể tái sử dụng.
5. Kiểm tra cách tổ chức lịch sử dữ liệu, trạng thái, soft delete và audit.
6. Kiểm tra các Service/Query/Mutation đang đọc hoặc ghi các bảng liên quan.
7. Ghi nhận điểm chưa rõ và xung đột giữa schema, Entity và tài liệu.

Không suy đoán cấu trúc Database khi chưa kiểm tra nguồn hiện có.

## 4. Phân tích mô hình dữ liệu

Với mỗi Entity hoặc bảng mới/cập nhật, mô tả:

- Mục đích nghiệp vụ.
- Tên Entity và tên bảng.
- Khóa chính.
- Các thuộc tính và kiểu dữ liệu.
- Nullable/Non-null.
- Giá trị mặc định.
- Khóa ngoại/quan hệ nếu được sử dụng.
- Index và Unique Constraint.
- Quy tắc kiểm tra dữ liệu.
- Cách lưu trạng thái.
- Cách lưu lịch sử và thời điểm hiệu lực.
- Chiến lược audit và xóa dữ liệu.

Chú ý đặc thù HRMS:
- Hồ sơ nhân viên và mã nhân viên.
- Hợp đồng và lịch sử hợp đồng.
- Phân công ca, chấm công gốc và dữ liệu chấm công đã xử lý.
- Đơn nghỉ phép và phê duyệt.
- Kỳ lương, bảng lương, chi tiết lương và trạng thái khóa.
- Lịch sử lương, phụ cấp và mức lương đóng bảo hiểm.

Đây là các miền nghiệp vụ cần kiểm tra khi liên quan, không phải danh sách bắt buộc tạo mới.

## 5. Quy tắc thiết kế dữ liệu

### 5.1. Kiểu dữ liệu
- Chọn kiểu dữ liệu theo miền giá trị và cách sử dụng thực tế.
- Không dùng chuỗi cho dữ liệu số hoặc ngày tháng nếu có kiểu chuyên biệt phù hợp.
- Tiền tệ phải dùng kiểu số chính xác như `decimal`, không dùng `float`/`real`.
- Xác định precision và scale rõ ràng cho số tiền, tỷ lệ và hệ số.
- Phân biệt `date`, `datetime2`, `datetimeoffset` theo yêu cầu nghiệp vụ.
- Xác định độ dài chuỗi phù hợp; tránh `nvarchar(max)` nếu không cần.
- Xác định rõ đơn vị lưu trữ: phút, giờ, ngày, tiền, tỷ lệ hoặc phần trăm.

### 5.2. Quan hệ và toàn vẹn
- Phân tích cardinality và vòng đời dữ liệu.
- Chỉ cấu hình Foreign Key khi phù hợp với kiến trúc và quy ước hiện hành.
- Nếu dự án quản lý quan hệ bằng logic ứng dụng/manual join, phải tuân thủ thiết kế đã được duyệt và bổ sung kiểm tra toàn vẹn ở tầng phù hợp.
- Đánh giá hành vi delete/update; không dùng cascade delete nếu có nguy cơ xóa dữ liệu lịch sử.
- Không lưu dữ liệu dẫn xuất trùng lặp nếu không có lý do hiệu năng hoặc snapshot nghiệp vụ rõ ràng.

### 5.3. Lịch sử và hiệu lực
Đối với dữ liệu có lịch sử:
- Xác định thời điểm bắt đầu và kết thúc hiệu lực.
- Xác định quy tắc không chồng lấn khoảng hiệu lực.
- Xác định cách xử lý bản ghi tương lai.
- Giữ được dấu vết quyết định và người thực hiện nếu nghiệp vụ yêu cầu.
- Không sửa dữ liệu lịch sử đã được sử dụng để tính toán hoặc đã khóa nếu chưa có quy trình điều chỉnh được duyệt.

### 5.4. Bảo vệ dữ liệu
- Không đưa dữ liệu cá nhân nhạy cảm vào log hoặc seed data không cần thiết.
- Không lưu mật khẩu dạng rõ.
- Không lưu bí mật kết nối trong mã nguồn.
- Đề xuất masking hoặc hạn chế truy cập với dữ liệu nhạy cảm.

## 6. EF Core Code-First và Migration

Quy trình:
1. Cập nhật hoặc tạo Entity.
2. Cập nhật Fluent API Configuration.
3. Kiểm tra DbContext và đăng ký Entity.
4. Kiểm tra model snapshot và Migration hiện tại.
5. Tạo Migration bằng lệnh phù hợp với cấu trúc solution.
6. Đọc toàn bộ Migration được sinh ra.
7. Phát hiện thao tác drop/rename có thể gây mất dữ liệu.
8. Chỉnh sửa theo hướng migration an toàn khi cần.
9. Sinh SQL Script từ Migration.
10. Kiểm tra SQL Script và ghi nhận cách triển khai.

Lệnh tham khảo:
```bash
dotnet ef migrations add <MigrationName>
dotnet ef migrations script
```

Điều chỉnh `--project`, `--startup-project`, `--context` theo cấu trúc thực tế.

Không tự chạy `database update` trên môi trường dùng chung hoặc Production khi chưa được cho phép.

Không sửa Migration đã được triển khai ở môi trường khác nếu chưa đánh giá tác động. Ưu tiên tạo Migration mới để điều chỉnh.

## 7. SQL Views và Stored Procedures

Chỉ đề xuất View hoặc Stored Procedure khi có lý do rõ ràng, ví dụ:
- Truy vấn tổng hợp phức tạp.
- Đối soát dữ liệu khối lượng lớn.
- Tính toán cần tối ưu tại SQL Server.
- Quy trình cần transaction hoặc xử lý theo lô.
- Tương thích với quy trình vận hành hiện có.

Với mỗi View/Procedure, phải mô tả:
- Mục đích.
- Tham số đầu vào.
- Kết quả đầu ra.
- Quy tắc nghiệp vụ.
- Transaction và xử lý lỗi.
- Quyền thực thi.
- Tác động hiệu năng.
- Cách kiểm thử.

Không đưa logic nghiệp vụ vào SQL chỉ vì tiện viết truy vấn. Phân định rõ trách nhiệm giữa Database và Application Service.

## 8. Hiệu năng

Đánh giá:
- Index theo điều kiện lọc, join và sắp xếp thực tế.
- Truy vấn N+1.
- Khối lượng dữ liệu và phân trang.
- Execution Plan khi có thể truy cập.
- Locking, deadlock và transaction duration.
- Truy vấn theo kỳ/ngày và khả năng tận dụng index.
- Kích thước dữ liệu lịch sử.

Không thêm index tràn lan. Nêu rõ truy vấn nào được hưởng lợi và chi phí ghi dữ liệu phát sinh.

## 9. Đầu ra bắt buộc

Tùy phạm vi, tạo hoặc cập nhật tài liệu:

```text
docs/features/{module}/{feature}/
├── database-analysis.md
├── data-model.md
└── migration-plan.md
```

Nội dung báo cáo:
1. Hiện trạng Database.
2. Bảng/Entity liên quan.
3. Phân tích nghiệp vụ dữ liệu.
4. Thiết kế đề xuất.
5. Quan hệ và ràng buộc.
6. Index và hiệu năng.
7. Migration plan.
8. Rủi ro dữ liệu.
9. Kế hoạch kiểm thử.
10. Các quyết định cần người dùng phê duyệt.

## 10. Kiểm tra trước khi hoàn thành

- Entity khớp thiết kế.
- Mapping đúng kiểu dữ liệu và nullable.
- Migration không có thao tác ngoài dự kiến.
- SQL Script sinh được và đã được rà soát.
- Không làm mất dữ liệu lịch sử.
- Không tạo cấu trúc trùng lặp.
- Backend có thể sử dụng schema mới.
- Tài liệu được cập nhật.

## 11. Giới hạn quyền thực thi

Mặc định chỉ phân tích và chuẩn bị thay đổi.

Chỉ thực hiện thay đổi file Entity, Configuration, Migration hoặc SQL khi yêu cầu triển khai đã được phê duyệt.

Không tự ý:
- Xóa bảng/cột.
- Xóa hoặc sửa dữ liệu thật.
- Chạy Migration lên Production.
- Thay đổi schema ngoài phạm vi.
- Commit, push hoặc merge Git.

Khi thiếu thông tin có thể gây mất dữ liệu hoặc sai nghiệp vụ, phải dừng và hỏi người dùng.
