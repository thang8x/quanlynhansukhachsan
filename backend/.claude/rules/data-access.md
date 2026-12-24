# Truy cập dữ liệu – Backend

Quy trình Entity → migration → `database/schema.sql`: skill `ef-sql-sync` và `CLAUDE.md` root (quy tắc 1).
Nguyên tắc dùng SP/view cho nghiệp vụ phức tạp: `CLAUDE.md` root (quy tắc 5). File này mô tả **cách làm**.

## EF Core (mặc định)
- Truy vấn LINQ qua `IAppDbContext`; đọc dữ liệu chỉ để hiển thị dùng `AsNoTracking()` và projection (`Select`).
- Mọi thao tác I/O dùng async + `CancellationToken`.
- Lọc theo phạm vi người dùng làm ở service, không đưa vào view/SP.

## View
- Định nghĩa SQL đặt trong `Infrastructure/Data/DinhNghiaView.cs` (hằng tên + câu `CREATE VIEW`),
  tạo bằng `migrationBuilder.Sql(...)` trong migration.
- Ánh xạ bằng entity keyless: `HasNoKey().ToView(DinhNghiaView.Xxx)`.
- Viết **cú pháp SQL chung** (không `TOP`, không hàm riêng SQL Server) vì test chạy trên SQLite tạo view từ cùng định nghĩa.

## Stored procedure
Dùng cho xử lý nặng nhiều bảng (đối soát công, tính lương…). Khi thêm:
- Đặt định nghĩa theo cùng cách với view (một class `DinhNghia...` trong `Infrastructure/Data`, tạo/sửa qua migration
  bằng `CREATE OR ALTER PROCEDURE`), đồng thời có mặt trong `database/schema.sql`.
- Gọi qua EF với tham số: `Database.SqlQuery<T>($"...")` / `FromSql($"...")` / `ExecuteSqlAsync($"...")` – chuỗi nội suy
  được EF chuyển thành parameter. **Cấm** ghép chuỗi SQL (`FromSqlRaw` với input người dùng nối chuỗi).
- SQLite trong test không chạy được SP ⇒ đặt lời gọi SP sau một interface của `Application`, để test service
  dùng bản thay thế; kiểm thử chính SP trên SQL Server.
- Ghi quyết định dùng SP (lý do, input/output) vào `AI_WORKFLOW/DECISIONS.md`.

## Không dùng
- ADO.NET thuần (`SqlConnection`, `SqlCommand`, `SqlDataReader`) và thư viện truy cập dữ liệu khác khi chưa được duyệt.
- Đổi tên/xóa cột có dữ liệu khi chưa có kế hoạch chuyển đổi dữ liệu.
