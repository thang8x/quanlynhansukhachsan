# Backend – Hotel HR API

Bổ sung cho `CLAUDE.md` ở root (vẫn áp dụng đầy đủ). File này chỉ chứa phần riêng của `/backend`;
không lặp lại quy tắc chung (đặt tên Query/Mutation, migration + `schema.sql`, SP/view cho nghiệp vụ phức tạp,
backend trả mã thông báo, kiểm tra build).

## Stack thực tế
ASP.NET Core (.NET 10) · C# · HotChocolate 16 (GraphQL) · EF Core 10 (Code-First) · SQL Server ·
ASP.NET Identity + JWT · phân quyền theo mã quyền + phạm vi dữ liệu (RBAC) · Serilog · xUnit.

- **Truy cập dữ liệu: EF Core là chính**, kết hợp **view và stored procedure** cho truy vấn/nghiệp vụ phức tạp
  (đối soát công, tính lương…). Không dùng ADO.NET thuần (`SqlConnection`/`SqlCommand`) – chi tiết trong `data-access.md`.
- **API: GraphQL là chính.** REST chỉ dùng cho tải file/binary (`Api/Endpoints/TepEndpoints.cs`).

## Cấu trúc
| Project | Vai trò |
|---|---|
| `src/HotelHR.Domain` | Entities, Enums, `Common/` (`BaseEntity`, `DanhSachQuyen`, vai trò) – không phụ thuộc framework |
| `src/HotelHR.Application` | `Services/<PhanHe>/` – toàn bộ nghiệp vụ; `Common/` (`IAppDbContext`, `ICurrentUser`, `KiemTra`, `DongThoi`, `ThamSoService`, `LoiNghiepVuException`) |
| `src/HotelHR.Infrastructure` | `Data/` (`AppDbContext`, Configurations, Migrations, `DinhNghiaView`), Identity/JWT |
| `src/HotelHR.Api` | `GraphQL/` (Queries, Mutations, Types, DataLoaders, error filter), `Auth/`, `Endpoints/` |
| `tests/HotelHR.Tests` | xUnit – bố cục và quy tắc trong `testing.md` |

## Lệnh (chạy trong `/backend`)
| Việc | Lệnh |
|---|---|
| Build / test (bắt buộc trước khi báo xong) | `dotnet build` · `dotnet test` |
| Migration | `dotnet ef migrations add <Ten> -p src/HotelHR.Infrastructure -s src/HotelHR.Api -o Data/Migrations` |
| Xuất `database/schema.sql` | `dotnet ef migrations script --idempotent -p src/HotelHR.Infrastructure -s src/HotelHR.Api -o ../database/schema.sql` |
| Xuất schema GraphQL cho FE | `dotnet run --project src/HotelHR.Api --no-launch-profile -- schema export --output ../../schema.graphql` → sau đó FE chạy `npm run codegen` |

Chi tiết chạy local, tài khoản dev: `backend/README.md`.

## Skill liên quan (đã có ở root, không chép lại)
- `ef-sql-sync` – quy trình Entity → migration → script SQL.
- `coding-conventions` – đặt tên, `decimal(18,2)`, async, giới hạn 300 dòng.

## Trình tự thực hiện một BE
1. Thực hiện phân tích chi tiết một module hoặc chức năng trong mỗi module (khi prompt gọi tên chức năng hay giai đoạn tiến trình trong module)
2. Tài liệu liên quan @.claude/skills/business-analyze về skill phân tích chi tiết
3. Duyệt các tài liệu phân tích thiết kế
4. AI sẽ đọc các tài liệu thiết kế để thực hiện code

## Quy tắc chi tiết của Backend
@.claude/rules/architecture.md
@.claude/rules/graphql-api.md
@.claude/rules/data-access.md
@.claude/rules/security-rbac.md
@.claude/rules/testing.md
