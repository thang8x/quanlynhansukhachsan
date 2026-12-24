# Kiểm thử – Backend

Dự án test duy nhất: `tests/HotelHR.Tests` (xUnit). Chạy: `dotnet test` trong `/backend`.

| Thư mục | Nội dung |
|---|---|
| `Infrastructure/` | Test service nghiệp vụ chạy trên CSDL SQLite in-memory (`XxxServiceTests`), phạm vi dữ liệu, audit, JWT |
| `Application/` | Unit test logic thuần không cần CSDL (cây bộ phận, chuỗi tiếng Việt, gộp/mã hóa quyền) |
| `Domain/` | Máy trạng thái |
| `Api/` | Integration test GraphQL qua HTTP (`HotelHRApiFactory`, fixture theo phân hệ), test policy quyền |
| `Common/` | Host SQLite (`SqliteTestHost`, `TaoCsdlTest`), dữ liệu mẫu (`*Mau.cs`), tài khoản demo, test double |

## Quy tắc
- Service mới/sửa ⇒ có test ở `Infrastructure/<Ten>ServiceTests.cs`; logic thuần ⇒ `Application/`;
  mutation/query mới ⇒ có test GraphQL ở `Api/` gồm trường hợp thiếu quyền và lỗi nghiệp vụ (`loi.ma`).
- Dùng lại dữ liệu mẫu trong `Common/` thay vì dựng tay trong từng test.
- Test chạy trên SQLite: view phải viết cú pháp chung; SP được thay bằng test double (xem `data-access.md`).
- Báo cáo đúng kết quả `dotnet test` đã chạy – không suy đoán.
