---
name: ef-sql-sync
description: Tạo hoặc sửa Entity C#, chạy EF Core Migration và xuất script SQL thuần sang thư mục /database.
---
Mỗi khi có thay đổi về bảng dữ liệu hoặc thêm phân hệ mới:
1. Kiểm tra kỹ các ràng buộc khóa ngoại, kiểu dữ liệu `decimal(18,2)` cho tiền lương/thuế, và `DateTimeOffset`/`DateTime` cho ca làm việc qua đêm.
2. Chạy lệnh `dotnet ef migrations add <TenMigration>` trong thư mục `/backend`.
3. Chạy lệnh `dotnet ef migrations script -o ../database/latest_schema.sql --idempotent` để luôn giữ file SQL thuần cập nhật mới nhất.
