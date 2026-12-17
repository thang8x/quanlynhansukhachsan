# Backend – Hotel HR API

ASP.NET Core (.NET 10) · HotChocolate 16 (GraphQL) · EF Core 10 · SQL Server · ASP.NET Identity + JWT.

## Cấu trúc

```
src/
  HotelHR.Domain          Entities/, Enums/, Common/ (BaseEntity, vai trò) – không phụ thuộc framework
  HotelHR.Application     Services/<PhanHe>/ – toàn bộ logic nghiệp vụ (Dashboard, PhanQuyen, XacThuc…), LoiNghiepVuException
  HotelHR.Infrastructure  Data/ (AppDbContext, Configurations, Interceptors, Migrations, DbInitializer), Identity/ (JWT, AuthService)
  HotelHR.Api             GraphQL/Queries, GraphQL/Mutations, GraphQL/Types – chỉ nhận input, [Authorize], gọi service
tests/HotelHR.Tests       Unit test (SQLite in-memory) + integration test qua HTTP
schema.graphql            Schema xuất ra cho frontend codegen
```

## Chạy local

Yêu cầu: .NET SDK 10+ và SQL Server (mặc định `.\SQLEXPRESS`, Windows Authentication – sửa trong `appsettings.Development.json`).

```bash
dotnet tool restore
dotnet ef database update -p src/HotelHR.Infrastructure -s src/HotelHR.Api
dotnet run --project src/HotelHR.Api --launch-profile http
```

- GraphQL + Nitro IDE: http://localhost:5188/graphql · Health: http://localhost:5188/health
- Tài khoản dev (tạo tự động khi khởi động, chỉ cấu hình ở `appsettings.Development.json`):

  | Tài khoản | Mật khẩu | Vai trò | Nhóm giao diện |
  |---|---|---|---|
  | `admin` | `Admin@12345` | Admin | QUAN_TRI |
  | `hr.demo` | `Demo@12345` | HR | QUAN_TRI |
  | `tbp.demo` | `Demo@12345` | TruongBoPhan | QUAN_LY |
  | `nv.demo` | `Demo@12345` | NhanVien | NHAN_VIEN |

## Lệnh thường dùng

| Việc | Lệnh |
|---|---|
| Build / test | `dotnet build` · `dotnet test` |
| Thêm migration | `dotnet ef migrations add <Ten> -p src/HotelHR.Infrastructure -s src/HotelHR.Api -o Data/Migrations` |
| Cập nhật DB | `dotnet ef database update -p src/HotelHR.Infrastructure -s src/HotelHR.Api` |
| Xuất `/database/schema.sql` | `dotnet ef migrations script --idempotent -p src/HotelHR.Infrastructure -s src/HotelHR.Api -o ../database/schema.sql` |
| Xuất schema GraphQL | `dotnet run --project src/HotelHR.Api --no-launch-profile -- schema export --output ../../schema.graphql` |

## Quy ước

- **Entity nghiệp vụ** kế thừa `BaseEntity` → tự có audit (UTC), soft delete (global filter `DaXoa`), `RowVersion`, ghi `AuditLog`.
- **Mutation** dùng mutation conventions: input `XxxInput`, payload `{ ketQua, loi }`; lỗi nghiệp vụ ném `LoiNghiepVuException(ma, thongDiep)` và khai báo `[Error<LoiNghiepVu>]`.
- **Phân quyền**: `[Authorize(Roles = [VaiTroHeThong.HR])]` (HotChocolate.Authorization). Claim: `sub`, `name`, `ho_ten`, `role`.
- **Kiểu dữ liệu**: `DateOnly`→`Date`, `DateTime` (UTC)→`DateTime`, `TimeOnly`→`LocalTime`, `decimal(18,2)`→`Decimal`.
- **Schema services của HotChocolate tách khỏi DI ứng dụng**: service dùng trong error filter/interceptor của schema phải lấy qua `sp.GetRootServiceProvider()`.
- **Production**: đặt `ConnectionStrings__HotelHR`, `Jwt__SigningKey` (≥ 32 ký tự), `Seed__AdminMatKhau` qua biến môi trường; introspection tự tắt ngoài Development.
