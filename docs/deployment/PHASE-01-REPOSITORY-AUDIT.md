# HRMS Azure Deployment — Phase 1: Repository Audit

> **Ngày kiểm toán:** 2026-12-27  
> **Phạm vi:** Chỉ kiểm toán (read-only). Không chỉnh sửa mã nguồn, không thay đổi schema, không tạo Azure resources, không thực hiện deployment.  
> **Nhánh hiện tại:** `develop` (tracking `origin/develop`, commit HEAD: `84eebff m5c`)

---

## 1. Tóm tắt điều hành (Executive Summary)

- **Repository thực tế:** `https://github.com/thang8x/quanlynhansukhachsan.git` (khác tên ngắn `thang8x/quanlynhansu` nêu trong đề bài). Hiện chỉ có duy nhất nhánh `develop` (chưa có `main`/`master` tại local hoặc remote).
- **Sai lệch công nghệ cần lưu ý:** Đề bài ghi frontend dùng PrimeVue, nhưng **mã nguồn thực tế KHÔNG dùng PrimeVue**. Frontend sử dụng **Vue 3 + TypeScript + Tailwind CSS v4 + bộ component nội bộ `Win*`** (Windows 11 Fluent Design).
- **Trạng thái build hiện tại:**
  - **Backend (`net10.0`):** `dotnet build -c Release --no-restore` **ĐẠT** (0 cảnh báo, 0 lỗi). `dotnet publish -c Release --no-build` **ĐẠT** (150 tệp, 119.32 MB).
  - **Frontend (`npm run build`):** **LỖI** ở bước `vue-tsc -b` tại `e2e/07-mau-truong-la.e2e.ts(34,46)` (`error TS2339: Property 'clipboard' does not exist on type 'Navigator'`), do `tsconfig.node.json` bao gồm `e2e/**/*.ts` nhưng chỉ khai báo `"lib": ["ES2023"]` (thiếu `"DOM"`). Vì vậy `vite build` không chạy; thư mục `frontend/dist` hiện có là bản build cũ từ `2026-12-26 19:49:13`.
  - **EF Core model/migrations:** `dotnet ef migrations has-pending-model-changes --no-build` báo **sạch** (21 migrations đồng bộ với model, `schema.sql` và `init_schema.sql`).
- **Working tree hiện tại:** Đang có nhiều thay đổi chưa commit của Module 5 (modified + untracked files) trên nhánh `develop`. Cần chốt/commit sạch trước khi thiết lập pipeline triển khai.

---

## 2. Repository Structure

```text
QuanLyNhanSu/
├── .github/
│   ├── copilot-instructions.md
│   └── workflows/
│       ├── ci.yml                  # CI cho backend & frontend (chỉ push main/master + PR)
│       └── loc-graph.yml           # Workflow tạo LOC graph (Python,Swift - không liên quan stack hiện tại)
├── AI_WORKFLOW/                    # Theo dõi task/handoff/decisions giữa các AI agent
├── backend/
│   ├── Directory.Build.props       # Cấu hình chung: TargetFramework = net10.0, Nullable, ImplicitUsings
│   ├── dotnet-tools.json           # Local tool: dotnet-ef 10.0.16 (rollForward: false)
│   ├── HotelHR.slnx                # Solution mới định dạng .slnx
│   ├── schema.graphql              # GraphQL schema export (dùng cho frontend codegen)
│   ├── schema-settings.json        # Cấu hình export (gitignored)
│   ├── src/
│   │   ├── HotelHR.Api/            # Web API host (.csproj, Program.cs, GraphQL, REST /tep, appsettings*)
│   │   ├── HotelHR.Application/    # Nghiệp vụ, Options, DTO, IAppDbContext
│   │   ├── HotelHR.Domain/         # Entities, Enums, Common (không phụ thuộc framework)
│   │   └── HotelHR.Infrastructure/ # EF Core, SQL Server, Migrations (21), Seed, Identity, Jobs, LuuTru, VanBan
│   └── tests/
│       └── HotelHR.Tests/          # xUnit, SQLite in-memory + WebApplicationFactory
├── database/
│   ├── init_schema.sql             # Script tạo mới DB trống (256,293 bytes, 21 migrations)
│   ├── schema.sql                  # Script idempotent (373,984 bytes, 21 migrations)
│   ├── README.md
│   └── seed/                       # CHỈ dùng cho HotelHR_Dev (có guard IF DB_NAME() <> N'HotelHR_Dev')
│       ├── 01_master.sql
│       ├── 02_operation.sql
│       ├── 03_finance.sql
│       ├── 04_verify.sql
│       ├── 99_rollback.sql
│       ├── test_invalid_constraints.sql
│       └── README.md
├── docs/
│   ├── deployment/                 # Thư mục tài liệu triển khai (nơi lưu file báo cáo này)
│   ├── module-0/ ... module-5/
│   ├── tests/
│   ├── PRD.md, ROADMAP.md, THIET_KE_CSDL.md
├── frontend/
│   ├── .env                        # Tracked trong git (chứa default VITE_GRAPHQL_URL, VITE_TEN_KHACH_SAN)
│   ├── codegen.ts                  # GraphQL Codegen đọc ../backend/schema.graphql
│   ├── dist/                       # Output build Vite (gitignored, hiện đang là bản cũ 3.62 MB)
│   ├── e2e/                        # Playwright E2E tests
│   ├── package.json / package-lock.json
│   ├── playwright.config.ts
│   ├── public/favicon.svg
│   ├── src/
│   ├── tsconfig.json / tsconfig.app.json / tsconfig.node.json
│   └── vite.config.ts
├── .gitignore
├── AGENTS.md
├── AI_WORKFLOWS.md
└── CLAUDE.md
```

**Lưu ý thêm:**
- Không tồn tại `README.md` ở root, không có `Dockerfile`, `docker-compose*`, `staticwebapp.config.json`, `web.config`, `*.bicep`, `*.tf`, `nginx*.conf`, hay `global.json`.
- Không tồn tại `backend/src/HotelHR.Api/wwwroot`.

---

## 3. Frontend Build Configuration

| Hạng mục | Giá trị thực tế | Nguồn |
|---|---|---|
| Project path | `frontend/` | `frontend/package.json` |
| Framework / Stack | Vue `^3.5.47`, TypeScript `~6.0.3`, Vite `^8.4.4`, Tailwind CSS `^4.3.5` (`@tailwindcss/vite`), Pinia `^4.1.1`, Vue Router `^5.7.2`, Apollo Client `~3.14`, `apollo-upload-client` `~18.0.1`, vue-i18n `^11.5.2`, `vee-validate` + `zod`, `echarts`, `lucide-vue-next`, `vuedraggable`. **Không dùng PrimeVue.** | `frontend/package.json` |
| Node.js requirement | `engines.node`: `>=20.19` (CI dùng Node `24`; máy audit có `v26.15.0` / npm `11.21.3`) | `frontend/package.json`, `.github/workflows/ci.yml` |
| Lệnh dev | `npm run dev` (`vite`, port `5173`, `strictPort: true`) | `frontend/package.json`, `frontend/vite.config.ts` |
| Lệnh build | `npm run build` (`vue-tsc -b && vite build`) | `frontend/package.json` |
| Lệnh kiểm tra khác | `npm run type-check`, `npm run codegen`, `npm test` (`vitest run`), `npm run e2e` | `frontend/package.json` |
| Output directory | `frontend/dist` (mặc định của Vite; `vite.config.ts` không ghi đè `build.outDir`) | `frontend/vite.config.ts` |
| Router mode | HTML5 History mode (`createWebHistory(import.meta.env.BASE_URL)`) → **bắt buộc cấu hình SPA fallback** về `/index.html` trên hosting | `frontend/src/router/index.ts:202` |
| Proxy khi dev | `/graphql`, `/health`, `/tep` → `VITE_API_PROXY_TARGET` (mặc định `http://localhost:5188`) | `frontend/vite.config.ts:19-24` |
| GraphQL client URI | `import.meta.env.VITE_GRAPHQL_URL \|\| '/graphql'` kèm header `'GraphQL-preflight': '1'` | `frontend/src/plugins/apollo.ts:65-68` |
| Gọi REST `/tep` | Dùng đường dẫn tương đối `fetch(duongDan, ...)` với Bearer token (ví dụ `/tep/mau-khoi-dau/...`, `/tep/van-ban-in/...`). Không có biến môi trường `VITE_*` prefix cho `/tep`. | `frontend/src/composables/useTepBaoMat.ts:9-13` |
| Kết quả chạy thử `npm run build` | **THẤT BẠI** tại `vue-tsc -b`: `e2e/07-mau-truong-la.e2e.ts(34,46): error TS2339: Property 'clipboard' does not exist on type 'Navigator'.` | Đã chạy thực tế trên máy audit |

**Lưu ý về `frontend/dist` hiện tại:** Thư mục đang tồn tại (3.62 MB, `index.html` ngày `2026-12-26 19:49:13`), là kết quả build cũ trước khi phát sinh lỗi TypeScript.

---

## 4. Backend Build Configuration

| Hạng mục | Giá trị thực tế | Nguồn |
|---|---|---|
| Solution path | `backend/HotelHR.slnx` | `backend/HotelHR.slnx` |
| Web API `.csproj` path | `backend/src/HotelHR.Api/HotelHR.Api.csproj` | `backend/src/HotelHR.Api/` |
| Các project khác | `HotelHR.Domain.csproj`, `HotelHR.Application.csproj`, `HotelHR.Infrastructure.csproj`, `backend/tests/HotelHR.Tests/HotelHR.Tests.csproj` | `backend/HotelHR.slnx` |
| Target Framework | `net10.0` (Nullable enabled, ImplicitUsings enabled, LangVersion latest) | `backend/Directory.Build.props` |
| `global.json` | **Không có** | Đã kiểm tra |
| SDK/Runtime trên máy audit | SDK `11.0.101`; Runtimes: `8.0.34`, `10.0.16`, `11.0.1` (`Microsoft.AspNetCore.App` & `Microsoft.NETCore.App`) | `dotnet --list-sdks`, `dotnet --list-runtimes` |
| SDK trong CI | `10.0.x` | `.github/workflows/ci.yml` |
| Gói NuGet chính | HotChocolate `16.8.2`, EF Core / SqlServer / Design / HealthChecks `10.0.16`, JwtBearer `10.0.16`, `Microsoft.Bcl.Cryptography` `10.0.16`, Serilog.AspNetCore `10.0.0`, DocumentFormat.OpenXml `3.5.1` | `*.csproj` |
| Local .NET tools | `dotnet-ef` `10.0.16` (`rollForward: false`) | `backend/dotnet-tools.json` |
| Kết quả `dotnet build` | `dotnet build backend/HotelHR.slnx -c Release --no-restore` → **0 Warning(s), 0 Error(s)** | Đã chạy thực tế |
| Kết quả `dotnet publish` | `dotnet publish backend/src/HotelHR.Api/HotelHR.Api.csproj -c Release --no-build -o <scratch>` → **THÀNH CÔNG**, **150 tệp**, **119.32 MB** | Đã chạy thực tế |
| Thư viện Azure có sẵn (transitive) | `Azure.Core.dll`, `Azure.Identity.dll` có mặt trong output publish (hỗ trợ sẵn Managed Identity / Entra ID cho Azure SQL nếu cấu hình) | Output publish |
| Nội dung thừa trong publish output | `appsettings.Development.json` và `appsettings.E2E.json` được copy vào output publish | Output publish |
| Nội dung thiếu trong publish output | `App_Data/` **không** được copy vào output publish | Output publish |

### Endpoints & Middleware (`Program.cs`)

- **GraphQL endpoint:** `app.MapGraphQL()` → `/graphql` (`POST`/`GET`, hỗ trợ multipart `Upload` qua `AddUploadType()`, yêu cầu header `GraphQL-preflight: 1`). Giới hạn độ sâu `AddMaxExecutionDepthRule(12)`. Introspection và `IncludeExceptionDetails` tự động tắt khi `!builder.Environment.IsDevelopment()` (`GraphQLSetup.cs:35-36`).
- **REST endpoint:** Duy nhất `GET /tep/{loai}/{id:int}` với `.RequireAuthorization()` (`TepEndpoints.cs:17`). 9 nguồn tệp `INguonTep` đã đăng ký:
  - `anh-dai-dien` (`NguonTepAnhDaiDien`)
  - `xuat` (`NguonTepXuat` — lưu trong bộ nhớ qua `KhoTepXuat`, tải 1 lần, hết hạn 10 phút)
  - `van-ban-in` (`NguonTepVanBanIn`)
  - `mau-van-ban` (`NguonTepMauVanBan`)
  - `mau-khoi-dau` (`NguonTepMauKhoiDau`)
  - `tai-lieu` (`NguonTepTaiLieu`)
  - `giay-to-don` (`NguonTepGiayToDon`)
  - `quyet-dinh` (`NguonTepQuyetDinh`)
  - `ho-so-tuyen-dung` (`NguonTepHoSoTuyenDung`)
- **Health check endpoint:** `GET /health` (`app.MapHealthChecks("/health")`, dùng `AddDbContextCheck<AppDbContext>()`). Trả về kết quả kiểm tra kết nối SQL Server qua EF Core (`Healthy`/`Unhealthy`). Không có endpoint liveness tách riêng (ví dụ `/health/live`).
- **Static files / SPA fallback:** Không có `UseStaticFiles()`, không có `MapFallbackToFile()`, không có Controllers.
- **Background services (`IHostedService` / `BackgroundService`):**
  1. `SeedHostedService` — chạy seed lúc khởi động nếu `Seed:ChayKhiKhoiDong = true`.
  2. `ApDungQuyetDinhJob` — hằng ngày `00:15` (`Asia/Ho_Chi_Minh`).
  3. `HopDongHangNgayJob` — hằng ngày `00:30` (`Asia/Ho_Chi_Minh`).
  4. `NghiPhepHangNgayJob` — hằng ngày `00:45` (`Asia/Ho_Chi_Minh`).
  5. `AnDanhHoSoTuyenDungJob` — hằng ngày `01:00` (`Asia/Ho_Chi_Minh`).
  6. `CaChamCongHangNgayJob` — hằng ngày `01:15` (`Asia/Ho_Chi_Minh`).
  - Tất cả 5 job nghiệp vụ gọi `TimeZoneInfo.FindSystemTimeZoneById(o.MuiGio)` với mặc định `"Asia/Ho_Chi_Minh"`.
- **Pipeline middleware:** `UseForwardedHeaders()` → `UseSerilogRequestLogging()` → `UseCors()` → `UseAuthentication()` → `UseAuthorization()` → `/health`, `/graphql`, `/tep/{loai}/{id:int}`. Không gọi `UseHttpsRedirection()` hay `UseHsts()`.

### CORS Configuration

- Trong `Program.cs:50-51`:
  ```csharp
  var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];
  builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));
  ```
- Không bật `.AllowCredentials()` (phù hợp vì xác thực dùng header `Authorization: Bearer`, refresh token lưu trong `localStorage`/`sessionStorage`, không dùng cookie).
- `appsettings.json` đặt `"Cors:Origins": []` (mặc định chặn mọi cross-origin request).
- `appsettings.Development.json`: `["http://localhost:5173"]`.
- `appsettings.E2E.json`: `["http://localhost:5174"]`.

---

## 5. Database Deployment Requirements

- **DBMS:** Microsoft SQL Server (`Microsoft.EntityFrameworkCore.SqlServer` `10.0.16`, có bật `sql.EnableRetryOnFailure()` trong `DependencyInjection.cs:43`).
- **Migrations hiện có:** **21** migration trong `backend/src/HotelHR.Infrastructure/Data/Migrations/`:
  - Migration đầu: `20261217031705_KhoiTao`
  - Migration cuối: `20261226113826_DinhBienTheoMua`
  - `dotnet ef migrations has-pending-model-changes --no-build` → **Sạch** (không có thay đổi model chưa tạo migration).
- **SQL scripts có sẵn:**
  - `database/init_schema.sql` (256,293 bytes, cập nhật `2026-12-26 18:39:13`): tạo mới cho DB trống (không idempotent). Chứa đủ 21 bản ghi `__EFMigrationsHistory` đến `20261226113826_DinhBienTheoMua`.
  - `database/schema.sql` (373,984 bytes, cập nhật `2026-12-26 18:38:54`): script **idempotent**, chạy lặp lại an toàn. Chứa đủ 21 bản ghi `__EFMigrationsHistory` đến `20261226113826_DinhBienTheoMua`.
- **Views:** `vw_KpiNhanSu`, `vw_TienDoTuyenDung`, `vw_LuongApDung` (`DinhNghiaView.cs`), tạo trong migration bằng `EXEC(N'...')` (`BocExec`) nên tương thích batch/idempotent script của SQL Server.
- **Tương thích Azure SQL Database:** Quét `database/schema.sql` không thấy các từ khóa không tương thích Azure SQL (`USE [`, `CREATE DATABASE`, `xp_cmdshell`, `OPENROWSET`, `sp_configure`, `FILESTREAM`, `FILEGROUP`, `ON [PRIMARY]`, `FULLTEXT`, `TRUSTWORTHY`).
- **Yêu cầu khi chạy script bằng `sqlcmd`:** Bắt buộc bật `QUOTED_IDENTIFIER ON` (cờ `-I`) do schema có nhiều filtered unique index (theo `database/seed/README.md`).
- **Dữ liệu gốc (`HasData` trong migration):** 6 vai trò hệ thống (Id 1–6), 51 quyền và ma trận vai trò–quyền mặc định, 10 loại danh mục dùng chung, 5 chức vụ quản lý mẫu, dữ liệu nền tảng hợp đồng (6 phụ cấp, 7 tham số `HD_*`, dòng `ThongTinDonVi` Id 1, 8 mức lương tối thiểu vùng).
- **Dữ liệu seed khi khởi động (`SeedHostedService` + `DbInitializer`):**
  - `Seed:ChayKhiKhoiDong` mặc định `true` trong `appsettings.json`.
  - `Seed:TuDongMigrate` chỉ chạy khi `!env.IsProduction()`. **Production KHÔNG tự động migrate.**
  - `Seed:DuLieuMau` chỉ chạy khi `!env.IsProduction()`. **Production KHÔNG bao giờ chạy dữ liệu mẫu.**
  - Tài khoản `admin` chỉ được tạo nếu `Seed:AdminMatKhau` khác rỗng.
  - Nếu 6 vai trò hệ thống chưa có trong DB (chưa chạy migration trước khi API khởi động), `DbInitializer` ném `InvalidOperationException` và làm app dừng khởi động.
  - Tính bù `TenKhongDau` cho nhân viên cũ nếu đang rỗng.
- **Script `database/seed/*.sql`:** **KHÔNG dùng cho Production.** Có guard `IF DB_NAME() <> N'HotelHR_Dev' RAISERROR(...)` chặn chạy nhầm.

---

## 6. Environment Variables & Configuration

### 6.1 Backend (ASP.NET Core — dùng `__` cho cấp lồng nhau trên Azure App Service / Container Apps)

| Biến môi trường / Config key | Bắt buộc (Prod) | Mặc định trong `appsettings.json` | Ghi chú |
|---|---:|---|---|
| `ASPNETCORE_ENVIRONMENT` | Có | *(theo host)* | Phải là `Production` để tắt Introspection, Exception Details, AutoMigrate và DuLieuMau |
| `ConnectionStrings__HotelHR` | **Có** | `""` | Chuỗi kết nối SQL Server / Azure SQL. `AddDbContextFactory` báo lỗi nếu null |
| `Jwt__SigningKey` | **Có** | `""` | Tối thiểu **32 ký tự** (`JwtTokenService.TaoKhoaKy`). Nên lưu trong Key Vault |
| `Jwt__Issuer` | Khuyến nghị | `"HotelHR"` | Issuer JWT |
| `Jwt__Audience` | Khuyến nghị | `"HotelHR.Web"` | Audience JWT |
| `Jwt__AccessTokenPhut` | Tùy chọn | `15` | Thời hạn access token (phút) |
| `Jwt__RefreshTokenNgay` | Tùy chọn | `7` | Thời hạn refresh token (ngày) |
| `Cors__Origins__0` (…`__N`) | **Có** (nếu tách origin) | `[]` | Danh sách exact origin frontend được phép gọi API |
| `Seed__ChayKhiKhoiDong` | Tùy chọn | `true` | Nên xác nhận bật ở lần deploy đầu để tạo admin, hoặc tắt sau khi khởi tạo |
| `Seed__AdminTenDangNhap` | Tùy chọn | `"admin"` | Username admin ban đầu |
| `Seed__AdminHoTen` | Tùy chọn | `"Quản trị hệ thống"` | Họ tên admin ban đầu |
| `Seed__AdminMatKhau` | Lần đầu | `""` | Mật khẩu admin ban đầu (nên dùng Key Vault / gỡ sau khi tạo & đổi MK) |
| `LuuTruTep__ThuMucGoc` | **Quan trọng** | `"App_Data/tep"` | Đường dẫn lưu tệp cục bộ (`LuuTruTepCucBo`). Cần mount persistent storage nếu dùng App Service/Container Apps |
| `ReverseProxy__KnownProxies__0` (…`__N`) | Khuyến nghị | `[]` (chỉ loopback) | IP proxy tin cậy để `UseForwardedHeaders()` khôi phục IP thật & `X-Forwarded-Proto` |
| `AllowedHosts` | Khuyến nghị | `"*"` | Nên giới hạn theo domain thực tế |
| `InVanBan__BoChuyenPdf` | Tùy chọn | `""` | Đường dẫn `soffice` (LibreOffice). Để trống → tắt xuất PDF, chỉ trả `.docx` |
| `InVanBan__ThoiGianChoGiay` | Tùy chọn | `20` | Timeout chuyển đổi PDF (giây) |
| `Dashboard__SoNgayCanhBaoHetHan` | Tùy chọn | `30` | Cấu hình dashboard |
| `Dashboard__SoMucToiDa` | Tùy chọn | `10` | Cấu hình dashboard |
| `QuyetDinh__BatApDungTuDong` / `GioApDungTuDong` / `MuiGio` | Tùy chọn | `true` / `"00:15"` / `"Asia/Ho_Chi_Minh"` | Job áp dụng quyết định |
| `HopDong__BatKichHoatTuDong` / `GioKichHoatTuDong` / `MuiGio` | Tùy chọn | `true` / `"00:30"` / `"Asia/Ho_Chi_Minh"` | Job hợp đồng hằng ngày |
| `NghiPhep__BatJobTuDong` / `GioChayJob` / `MuiGio` | Tùy chọn | `true` / `"00:45"` / `"Asia/Ho_Chi_Minh"` | Job nghỉ phép hằng ngày |
| `CaChamCong__BatJobTuDong` / `GioChayJob` / `MuiGio` | Tùy chọn | `true` / `"01:15"` / `"Asia/Ho_Chi_Minh"` | Job ca & chấm công hằng ngày |
| `TuyenDung__BatAnDanhTuDong` / `GioAnDanh` / `MuiGio` | Tùy chọn | `true` / `"01:00"` / `"Asia/Ho_Chi_Minh"` | Job ẩn danh hóa hồ sơ tuyển dụng |
| `Serilog__MinimumLevel__*` | Tùy chọn | `Information` (MS/EF: `Warning`) | Ghi log ra Console (`WriteTo.Console()`) |

### 6.2 Frontend (Vite — build-time variables, nhúng vào bundle JS khi build)

| Biến môi trường | Mặc định | Ghi chú |
|---|---|---|
| `VITE_GRAPHQL_URL` | `/graphql` | Khai báo trong `frontend/.env` (tracked). Nếu deploy tách origin cần override khi build |
| `VITE_TEN_KHACH_SAN` | `Hotel HR` | Khai báo trong `frontend/.env` |
| `VITE_AN_MUC_SAP_CO` | *(không đặt)* | `true` để ẩn menu "Sắp có" |
| `VITE_API_PROXY_TARGET` | `http://localhost:5188` | Chỉ dùng cho Vite dev server proxy |
| `VITE_PORT` | `5173` | Chỉ dùng cho Vite dev server |

---

## 7. Security Requirements

1. **Quản lý secrets:** Tuyệt đối không đưa `ConnectionStrings:HotelHR`, `Jwt:SigningKey` (≥ 32 ký tự), `Seed:AdminMatKhau` vào repo. Đề xuất lưu tại Azure Key Vault (truy cập qua Managed Identity) hoặc GitHub Environment Secrets cho pipeline.
2. **File cấu hình dev/E2E trong publish output:** `appsettings.Development.json` và `appsettings.E2E.json` đang có khóa ký dev/E2E và mật khẩu tài khoản demo (`Admin@12345`, `Demo@12345`) và bị copy vào thư mục `publish/`. Cần đảm bảo `ASPNETCORE_ENVIRONMENT=Production` trên Azure và nên loại trừ 2 tệp này khỏi artifact production.
3. **HTTPS & HSTS:** Backend không gọi `UseHttpsRedirection()` hay `UseHsts()`. Phải cưỡng bức HTTPS-only và HSTS ở tầng Azure ingress (App Service HTTPS Only, Static Web Apps, Application Gateway hoặc Front Door).
4. **Reverse Proxy / Forwarded Headers:** `ReverseProxy:KnownProxies` mặc định rỗng (chỉ tin loopback). Khi chạy sau Azure Front Door / Load Balancer / App Service proxy, cần xác minh cấu hình để nhật ký đăng nhập/audit không ghi IP proxy hoặc bị giả mạo `X-Forwarded-For`.
5. **Authentication & Token storage:**
   - Access token giữ trong memory (`useXacThucStore.ts`), TTL 15 phút, kiểm tra `SecurityStamp` (cache 30s trong `IMemoryCache`).
   - Refresh token lưu trong `localStorage` (khi chọn "Ghi nhớ") hoặc `sessionStorage` → cần áp dụng CSP nghiêm ngặt ở tầng hosting frontend để giảm rủi ro XSS.
6. **GraphQL hardening:** Introspection và exception details tự động tắt ngoài `Development`; max depth = 12; upload dùng `GraphQL-preflight: 1`.
7. **AllowedHosts:** Nên siết từ `"*"` sang hostname production cụ thể.
8. **Tệp mẫu/dữ liệu tracked trong Git:** Có 2 tệp `.docx` đang bị tracked tại `backend/src/HotelHR.Api/App_Data/tep/mau-van-ban/2026/12/eb0157e74ae6442f8b2a6d08cbccbaf6.docx` và `backend/src/HotelHR.Api/App_Data/tep/van-ban-in/2026/12/1cc2b46b107a4c86b030281fe50fde7f.docx` (`.gitignore` chỉ bỏ qua `App_Data/tep-e2e/`). Cần kiểm tra xem có chứa dữ liệu nhạy cảm hay không.
9. **Database least privilege:** Không chạy ứng dụng dưới tài khoản SQL serveradmin/sa. Chỉ cấp quyền tối thiểu (tách tài khoản chạy migration khỏi tài khoản runtime của API nếu muốn tăng cường bảo mật).
10. **Tài khoản `admin` ban đầu:** Đổi mật khẩu ngay sau lần đăng nhập đầu tiên và xóa/vô hiệu giá trị `Seed__AdminMatKhau` khỏi App Settings sau khi đã khởi tạo.

---

## 8. GitHub Actions Workflows hiện có

| File | Trigger | Công việc | Nhận xét cho Azure Deployment |
|---|---|---|---|
| `.github/workflows/ci.yml` | `push` vào `[main, master]`, `pull_request` | Job `backend`: .NET `10.0.x`, restore, Release build, test, `dotnet ef migrations has-pending-model-changes`. Job `frontend`: Node `24`, `npm ci`, `npm run codegen` + `git diff --exit-code -- src/graphql/generated`, `npm run build`, `npm test`. | **Không chạy khi push nhánh `develop`** (hiện repo chỉ có nhánh `develop`). Chưa có workflow CD/deploy. |
| `.github/workflows/loc-graph.yml` | `cron: '0 0 * * *'`, `workflow_dispatch` | `botforge-pro/loc-graph-action@main` với `include_lang: "Python,Swift"` | Không khớp stack của dự án (có vẻ là workflow mẫu còn sót lại). Có `permissions: contents: write`. |

---

## 9. Deployment Blockers & Rủi ro

### Mức độ: BLOCKER (Chặn triển khai hoặc gây lỗi chức năng ngay)

| # | Vấn đề | Chi tiết & Bằng chứng | Ảnh hưởng |
|---|---|---|---|
| B1 | Frontend `npm run build` thất bại | `vue-tsc -b` lỗi `e2e/07-mau-truong-la.e2e.ts(34,46): error TS2339: Property 'clipboard' does not exist on type 'Navigator'` (`tsconfig.node.json` include `e2e/**/*.ts` nhưng thiếu `"DOM"` lib) | CI/CD frontend không build được artifact mới |
| B2 | URL `/tep/...` tương đối (hard-coded relative path) | Backend trả `/tep/{loai}/{id}` (`DuongDanTep.cs:8`, `InVanBanService.cs:139`, `InPhuLucService.cs:129`); frontend `useTepBaoMat.ts` gọi thẳng `fetch(duongDan)` không ghép API base URL | Nếu triển khai tách origin (VD: Azure Static Web Apps + Azure App Service) mà không proxy `/tep` về cùng origin, **tải tệp và ảnh đại diện sẽ lỗi 404** |
| B3 | Lưu trữ tệp cục bộ (`LuuTruTepCucBo`) | Mặc định ghi đĩa tại `App_Data/tep` (`LuuTruTepCucBo.cs:12`). Không có adapter Azure Blob Storage trong repo | Mất tệp khi restart container (Container Apps) hoặc không đồng bộ giữa nhiều instance (scale-out) |
| B4 | Chưa có cấu hình SPA fallback | `createWebHistory` trong `frontend/src/router/index.ts:202`, nhưng chưa có `staticwebapp.config.json` / `web.config` / `nginx.conf` | Reload/truy cập trực tiếp deep-link (VD: `/nhan-su/hop-dong`) trả HTTP 404 |
| B5 | Thứ tự migration vs khởi động API | `Seed:TuDongMigrate` bị tắt ở Production, nhưng `Seed:ChayKhiKhoiDong` mặc định `true` và sẽ throw `InvalidOperationException` nếu thiếu bảng/vai trò 1–6 | App crash lúc startup nếu pipeline không chạy migration trước khi khởi động API |
| B6 | Chưa có nhánh `main`/`master` và nhánh chưa sạch | Repo chỉ có `develop` với nhiều file Module 5 chưa commit; `ci.yml` chỉ trigger push vào `main`/`master` | CI/CD không nhất quán, không rõ nhánh nào dùng làm nguồn deploy |

### Mức độ: HIGH / MEDIUM (Rủi ro vận hành, bảo mật, mở rộng)

| # | Vấn đề | Chi tiết & Bằng chứng |
|---|---|---|
| R1 | Chưa sẵn sàng scale-out (> 1 instance) | `KhoTepXuat` giữ tệp xuất 1 lần trong `ConcurrentDictionary` RAM; `KiemTraPhienService` cache `IMemoryCache` 30s; 5 `BackgroundService` job hằng ngày không có distributed lock (có nguy cơ chạy trùng lặp nếu scale > 1 instance) |
| R2 | Chuyển đổi PDF phụ thuộc LibreOffice | `BoChuyenPdfLibreOffice` gọi tiến trình ngoài `soffice` (`InVanBan:BoChuyenPdf`). Trên App Service mặc định không có sẵn LibreOffice → chỉ xuất được `.docx` |
| R3 | Lộ tệp cấu hình dev/E2E trong publish artifact | `appsettings.Development.json` và `appsettings.E2E.json` nằm trong thư mục output của `dotnet publish` |
| R4 | `AllowedHosts: "*"` và chưa cấu hình `ReverseProxy:KnownProxies` | Làm giảm bảo mật host header và có thể ghi sai IP client trong nhật ký đăng nhập/audit khi sau proxy Azure |
| R5 | Múi giờ Linux container | Cả 5 background job gọi `TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh")`; cần đảm bảo gói `tzdata` có mặt nếu đóng gói container Linux tối giản |
| R6 | Thiếu endpoint liveness tách riêng | `/health` truy vấn SQL Server; nếu SQL Server chập chờn tạm thời, probe liveness dùng chung `/health` có thể gây restart container liên tục |
| R7 | Tệp `.docx` tracked trong Git | 2 tệp trong `backend/src/HotelHR.Api/App_Data/tep/` đang nằm trong Git history |
| R8 | Chưa có `global.json` | Máy dev/build có .NET 11 SDK dễ khác với CI (.NET 10.0.x) nếu không ghim SDK version |

---

## 10. Recommended Deployment Strategy

Dựa trên kiến trúc hiện tại (ASP.NET Core `.NET 10` stateful single-instance jobs + local storage, Vue 3 SPA gọi `/graphql` và `/tep` tương đối, SQL Server EF Core), có 2 phương án khả thi:

### Phương án khuyến nghị cho MVP / Production đầu tiên (Single-origin hoặc Linked Backend, ít thay đổi code nhất)
- **Database:** **Azure SQL Database** (Single Database; tương thích schema đã kiểm tra, hỗ trợ Managed Identity qua `Azure.Identity.dll` có sẵn). Chạy `database/schema.sql` (idempotent, có `QUOTED_IDENTIFIER ON`) trong bước riêng trước khi deploy API.
- **Backend API:** **Azure App Service (Linux, .NET 10)** — **1 instance** (B1/S1+) trong giai đoạn đầu để:
  - Tránh chạy trùng 5 background job in-process.
  - Giữ hoạt động `KhoTepXuat` (in-memory) và `IMemoryCache`.
  - Hỗ trợ lưu trữ persistent tạm thời trên `/home/site/App_Data/tep` (qua `LuuTruTep__ThuMucGoc=/home/site/App_Data/tep`) nếu chưa chuyển sang Azure Blob Storage.
  - *(Nếu cần xuất PDF qua LibreOffice, chuyển sang **App Service Custom Container** có cài LibreOffice + `tzdata`.)*
- **Frontend SPA:** **Azure Static Web Apps (Standard)** kết hợp **Linked Backend** trỏ tới App Service, hoặc dùng **Azure Front Door / Application Gateway** route `/graphql`, `/tep/*`, `/health` về App Service và `/*` về Static Web Apps.
  - **Lợi ích:** Giữ cùng origin → giải quyết ngay blocker B2 (`/tep/...` tương đối), không cần CORS phức tạp, dễ cấu hình `staticwebapp.config.json` cho SPA fallback (B4).
- **Secrets & Monitoring:** Azure Key Vault + Managed Identity (nếu dùng SWA/App Service), Application Insights / Log Analytics (hiện backend mới chỉ ghi Console qua Serilog).
- **CI/CD:** GitHub Actions (dùng OIDC federated credentials thay vì publish profile/secret dài hạn):
  1. Job CI: validate backend (build, test, `has-pending-model-changes`) + frontend (codegen diff, build, test).
  2. Job DB Migration (approval gate cho Prod): chạy `database/schema.sql` bằng `sqlcmd -I -b` (hoặc EF migration bundle).
  3. Job Deploy Backend → smoke test `/health`.
  4. Job Deploy Frontend (sau khi sửa B1 và thêm `staticwebapp.config.json`).

### Lộ trình nâng cấp dài hạn (nếu cần High Availability / Multi-instance)
1. Thay `LuuTruTepCucBo` bằng **Azure Blob Storage** (Managed Identity).
2. Chuyển `KhoTepXuat` sang Blob Storage / Redis (hoặc DB) và chuyển 5 background job sang Azure Functions Timer Trigger / Quartz + distributed lock.
3. Hỗ trợ `VITE_API_BASE_URL` cho `/tep` nếu muốn tách hẳn origin mà không cần reverse proxy.
4. Tách `/health/live` (liveness) và `/health/ready` (DB check).

---

## 11. Những thông tin chưa xác định cần người dùng xác nhận

Trước khi chuyển sang Phase 2 (Thiết kế kiến trúc Azure & viết pipeline/cấu hình), cần người dùng xác nhận:

1. **Azure Subscription, Region, Naming Convention & Ngân sách:** Dự định triển khai tại region nào (ví dụ: `Southeast Asia` / `East Asia`), tier dự kiến (Dev/Staging/Prod), và ngân sách tháng?
2. **Chiến lược Frontend/API origin & Custom domain:** Có dùng domain riêng không? Ưu tiên mô hình **same-origin proxy** (Static Web Apps Linked Backend / Front Door) hay sửa code để tách origin?
3. **Nhu cầu xuất PDF hợp đồng (`InVanBan:BoChuyenPdf`):** Có bắt buộc xuất PDF ở Production ngay đợt đầu không? (Quyết định dùng App Service code deploy thông thường hay Custom Docker Container có LibreOffice).
4. **Chiến lược lưu trữ tệp:** Giai đoạn đầu chấp nhận lưu trên persistent disk App Service (1 instance, `/home/...`) hay triển khai Azure Blob Storage ngay?
5. **Quy mô & SLA:** Có yêu cầu chạy nhiều instance (HA/scale-out) ngay từ đầu không? Nếu có, cần xử lý R1 (5 background job, `KhoTepXuat`, `IMemoryCache`).
6. **Xác thực SQL Server:** Dùng SQL Authentication hay Microsoft Entra ID / Managed Identity?
7. **Nhánh Git & Môi trường triển khai:** Nhánh nào sẽ là nhánh deploy chính (`develop`, `main`?) và có bao nhiêu môi trường (`dev`, `staging`, `prod`)? Khi nào sẽ commit/dọn các thay đổi Module 5 đang nằm trong working tree?
8. **Xử lý lỗi `vue-tsc -b` (B1) và workflow `loc-graph.yml`:** Cho phép tạo PR sửa `tsconfig.node.json` / `e2e/07-mau-truong-la.e2e.ts` ở phase tiếp theo không? Có giữ lại hay gỡ bỏ `loc-graph.yml`?
9. **Tệp mẫu `.docx` trong `backend/src/HotelHR.Api/App_Data/tep/`:** Hai tệp `.docx` đang tracked trong Git là dữ liệu mẫu an toàn hay cần gỡ khỏi Git?
10. **Cấu hình tài khoản `admin` lần đầu & `VITE_TEN_KHACH_SAN`:** Tên khách sạn hiển thị chính thức và quy trình bàn giao/đổi mật khẩu tài khoản `admin` ban đầu.
11. **Phê duyệt sửa đổi nhỏ về kỹ thuật ở Phase tiếp theo:** Xác nhận cho phép thêm `staticwebapp.config.json`, cập nhật workflow `.github/workflows/`, loại trừ `appsettings.Development.json`/`appsettings.E2E.json` khỏi publish output, và cấu hình `global.json` (nếu cần).
