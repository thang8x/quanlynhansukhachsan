# HRMS Azure Deployment — Phase 2: Azure Architecture & Deployment Plan

> **Ngày lập:** 2026-12-27  
> **Trạng thái:** ✅ **Đã duyệt toàn bộ (2026-12-27)** – áp dụng các phương án khuyến nghị ở §9 (Cách A, B1 + SQL Basic/S0, các mục §6). Bước tiếp theo: [PHASE-03-DEPLOYMENT-READINESS.md](./PHASE-03-DEPLOYMENT-READINESS.md).  
> **Cơ sở:** Kết quả kiểm toán [PHASE-01-REPOSITORY-AUDIT.md](./PHASE-01-REPOSITORY-AUDIT.md) và các quyết định đã được người dùng phê duyệt ngày 2026-12-27.

---

## 1. Các quyết định đã chốt

| Hạng mục | Quyết định |
|---|---|
| Phạm vi Phase 2 | Chỉ viết tài liệu kiến trúc & kế hoạch triển khai; chưa chỉnh sửa source code hay tạo Azure resources |
| Hosting | **Azure Static Web Apps (Standard)** + **Linked Backend** tới **Azure App Service Linux (`.NET 10`, 1 instance)** |
| Lưu trữ tệp & xuất PDF | Dùng **App Service persistent disk** (`/home/site/App_Data/tep`, 1 instance); **tắt xuất PDF** (`InVanBan__BoChuyenPdf=""`, chỉ xuất `.docx`) |
| Database & Region | **Southeast Asia**, 1 môi trường **Production** đợt đầu, **Azure SQL Database** xác thực bằng **Microsoft Entra ID / Managed Identity** |
| Nhánh Git nguồn CD | Nhánh **`main`** (merge từ `develop`); tạo `staging` sau khi cần |

---

## 2. Phát hiện kỹ thuật quan trọng (SWA Linked Backend Routing)

> [!IMPORTANT]
> **Giới hạn nền tảng của Azure Static Web Apps Linked Backend:**  
> Azure Static Web Apps (Standard) khi dùng tính năng *Linked Backend* **chỉ proxy duy nhất tiền tố `/api/*`** sang backend được liên kết. `staticwebapp.config.json` **không** hỗ trợ rewrite các đường dẫn gốc tùy biến như `/graphql`, `/tep/*`, hay `/health` sang backend.

Do đó, trước khi triển khai ở Phase 3, cần chốt **1 trong 2 cách xử lý định tuyến** (tài liệu này mặc định thiết kế theo **Cách A** vì giữ đúng lợi thế same-origin của SWA Linked Backend và không phát sinh thêm chi phí Azure Front Door/APIM):

| Phương án | Thay đổi cần thực hiện ở Phase 3 | Ưu điểm | Nhược điểm |
|---|---|---|---|
| **Cách A (Khuyến nghị — đúng tinh thần same-origin SWA Linked Backend)** | Map thêm (hoặc chuyển) route backend dưới `/api`: `/api/graphql`, `/api/tep/{loai}/{id:int}` (giữ `/health` trên App Service cho Health Check); đặt `VITE_GRAPHQL_URL=/api/graphql`; cho `useTepBaoMat.ts` / backend `DuongDanTep.cs` dùng `/api/tep/...` (hoặc rewrite prefix trên frontend) | **Same-origin tuyệt đối**, không phụ thuộc CORS trình duyệt, không tốn chi phí gateway ngoài (APIM/Front Door) | Cần chỉnh nhỏ route mapping & đường dẫn tệp (không ảnh hưởng business logic/schema) |
| **Cách B (Không đổi route backend)** | Dùng SWA không gắn Linked Backend; bật CORS `Cors__Origins__0` trên App Service; sửa frontend thêm `VITE_API_BASE_URL` ghép vào cả `/graphql` và `/tep/...` *(hoặc thêm Azure Front Door)* | Không đổi route backend `/graphql`, `/tep` | Cross-origin (cần CORS chuẩn + preflight), hoặc tốn thêm phí Azure Front Door |

---

## 3. Sơ đồ kiến trúc tổng thể (Production — Southeast Asia)

```mermaid
flowchart LR
    User["Người dùng (Trình duyệt)"] -->|"HTTPS (Same-Origin)"| SWA["Azure Static Web Apps (Standard)\nVue 3 SPA (frontend/dist)\nSPA Fallback -> /index.html"]
    SWA -->|"/api/* (Linked Backend)"| API["Azure App Service Linux\n.NET 10 (DOTNETCORE|10.0)\n1 Instance (Always On)"]
    API -->|"System-assigned Managed Identity\n(Entra ID Auth, không mật khẩu)"| SQL["Azure SQL Database\n(Southeast Asia)\n21 migrations + 3 views"]
    API -->|"Đọc/ghi tệp\n/home/site/App_Data/tep"| Disk["App Service Persistent Storage\n(/home)"]
    API -->|"Get Secret (Managed Identity)"| KV["Azure Key Vault\nJwt__SigningKey\nSeed__AdminMatKhau"]
    API -->|"Logs & Metrics"| Mon["Log Analytics / App Insights"]
    GH["GitHub Actions (OIDC)\nbranch: main"] -->|"Deploy SPA"| SWA
    GH -->|"DB Migration (sqlcmd -I -b)"| SQL
    GH -->|"Deploy API (.NET 10)"| API
```

### Quy ước đặt tên Azure Resources đề xuất (tham khảo)

> Thay `<org>` hoặc `<suffix>` bằng tiền tố/hậu tố thực tế để đảm bảo tên global-unique cho SWA, App Service, SQL Server và Key Vault.

| Resource | Loại | Tên đề xuất | Region | SKU / Tier đợt đầu |
|---|---|---|---|---|
| Resource Group | `Microsoft.Resources/resourceGroups` | `rg-hotelhr-prod-sea` | Southeast Asia | — |
| Frontend SPA | `Microsoft.Web/staticSites` | `swa-hotelhr-prod-sea` | East Asia / Southeast Asia *(SWA global)* | **Standard** *(bắt buộc cho Linked Backend)* |
| App Service Plan | `Microsoft.Web/serverfarms` | `asp-hotelhr-prod-sea` | Southeast Asia | **Linux B1** (hoặc **S1** nếu cần deployment slot/backup) |
| Backend API | `Microsoft.Web/sites` | `app-hotelhr-api-prod-sea-<suffix>` | Southeast Asia | Runtime `DOTNETCORE\|10.0` (Ubuntu LTS), **1 instance**, Always On = `true` |
| SQL Server (logical) | `Microsoft.Sql/servers` | `sql-hotelhr-prod-sea-<suffix>` | Southeast Asia | Entra-only authentication (khuyến nghị) |
| SQL Database | `Microsoft.Sql/servers/databases` | `sqldb-hotelhr-prod` | Southeast Asia | **Basic (5 DTU)** hoặc **S0 (10 DTU)** cho khởi đầu; nâng **S1/S2** theo tải thực tế |
| Key Vault | `Microsoft.KeyVault/vaults` | `kv-hotelhr-prod-<suffix>` | Southeast Asia | Standard (RBAC authorization mode) |
| Log Analytics + App Insights | `Microsoft.OperationalInsights` / `Microsoft.Insights` | `log-hotelhr-prod-sea` / `appi-hotelhr-prod-sea` | Southeast Asia | Pay-as-you-go (retention 30 ngày) |

---

## 4. Chi tiết cấu hình từng thành phần

### 4.1 Azure Static Web Apps (Frontend)

- **Nguồn build:** `frontend/` → output `frontend/dist` (`npm run build`).
- **Build-time env vars:**
  - `VITE_GRAPHQL_URL=/api/graphql` *(theo Cách A; nếu Cách B: `https://<app-hostname>/graphql`)*
  - `VITE_TEN_KHACH_SAN=<tên chính thức do user xác nhận>`
  - `VITE_AN_MUC_SAP_CO=true` *(tùy chọn, nếu muốn ẩn menu "Sắp có" trên Production)*
- **Cấu hình `staticwebapp.config.json` cần tạo ở Phase 3:**
  - `navigationFallback`: rewrite mọi route chưa khớp file tĩnh về `/index.html`, loại trừ `/api/*`, `/assets/*`, `/favicon.svg`.
  - `globalHeaders`: bổ sung header bảo mật cơ bản (`X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: strict-origin-when-cross-origin`, `Strict-Transport-Security`, và `Content-Security-Policy` phù hợp với Vite + Apollo).
- **Linked Backend:** Liên kết tới `app-hotelhr-api-prod-sea-<suffix>` (môi trường `Production`).

### 4.2 Azure App Service Linux (Backend API)

- **Runtime stack:** `DOTNETCORE|10.0` (chạy trên nền **Ubuntu LTS**, có sẵn múi giờ `Asia/Ho_Chi_Minh`).
- **Quy mô:** **Cố định 1 instance** (không bật autoscale) để bảo vệ:
  - 5 `BackgroundService` job hằng ngày (`00:15`, `00:30`, `00:45`, `01:00`, `01:15` GMT+7) không chạy trùng.
  - `KhoTepXuat` (lưu tệp xuất 1 lần trong bộ nhớ `ConcurrentDictionary`).
  - `KiemTraPhienService` (`IMemoryCache` 30s).
- **Always On:** **Bắt buộc `true`** (đặc biệt để 5 background job hằng ngày chạy đúng giờ mà không bị App Service ngủ).
- **HTTPS Only:** `true` · **Minimum TLS Version:** `1.2` · **HTTP/2:** bật · **FTP/FTPS:** `Disabled` · **Basic Auth SCM:** `Disabled` (nếu deploy bằng OIDC).
- **Health Check:** Trỏ tới `/health` (kiểm tra kết nối EF Core SQL Server). Lưu ý rủi ro R6 từ Phase 1: nếu SQL tạm nghẽn, không dùng `/health` ở ngưỡng quá gắt tránh restart loop; ở Phase 3 có thể cân nhắc tách `/health/live`.
- **Managed Identity:** Bật **System-assigned Managed Identity** cho App Service để:
  1. Truy cập **Azure Key Vault** (role `Key Vault Secrets User`).
  2. Đăng nhập **Azure SQL Database** không cần mật khẩu (`Authentication=Active Directory Default;`).
- **Persistent Storage (`LuuTruTepCucBo`):**
  - App Service Linux lưu bền thư mục `/home` giữa các lần restart/redeploy.
  - Đặt `LuuTruTep__ThuMucGoc=/home/site/App_Data/tep` (nằm ngoài thư mục deploy `/home/site/wwwroot` nên **không bị xóa khi deploy bản mới**!).
  - Cần lên kế hoạch **backup định kỳ** `/home/site/App_Data/tep` (vì không tự động geo-replicate như Blob Storage).

### 4.3 Azure SQL Database & Microsoft Entra ID

- **Authentication:** Bật **Microsoft Entra-only authentication** (đặt tài khoản admin Entra ID hoặc nhóm DBA làm Entra Admin của logical SQL Server).
- **Firewall / Network:**
  - Tắt public access rộng (`0.0.0.0/0`); chỉ cho phép *Allow Azure services and resources to access this server* (hoặc Private Endpoint nếu nâng cấp bảo mật mạng về sau).
  - Với GitHub Actions runner chạy migration: mở rule tạm thời theo IP runner (hoặc dùng Managed Identity trên self-hosted runner) rồi xóa ngay sau step migration.
- **Connection string cho App Service (Managed Identity):**
  ```text
  Server=tcp:sql-hotelhr-prod-sea-<suffix>.database.windows.net,1433;Database=sqldb-hotelhr-prod;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;Authentication=Active Directory Default;
  ```
  > `Azure.Core.dll` và `Azure.Identity.dll` đã có sẵn trong publish output của `HotelHR.Api` (đã xác nhận ở Phase 1).
- **Cấp quyền SQL tối thiểu cho Managed Identity của App Service** (chạy một lần bởi Entra Admin sau khi tạo DB):
  - `CREATE USER [app-hotelhr-api-prod-sea-<suffix>] FROM EXTERNAL PROVIDER;`
  - Gán `db_datareader`, `db_datawriter` (và `db_ddladmin` **chỉ nếu** dùng cùng identity cho migration — **khuyến nghị tách riêng**: runtime chỉ `db_datareader`/`db_datawriter`, pipeline migration dùng service principal riêng có quyền DDL).
- **Chiến lược Migration:**
  - **Không** bật `Seed:TuDongMigrate` ở Production (đã bị chặn sẵn bằng `!env.IsProduction()` trong code).
  - Pipeline chạy `database/schema.sql` (idempotent, 21 migrations, 3 views `EXEC(N'...')`) bằng `sqlcmd -I -b -f 65001` **trước khi** deploy/restart App Service.
  - Tuyệt đối **không** chạy `database/seed/*.sql` trên Production (script đã có guard `IF DB_NAME() <> N'HotelHR_Dev'`).
- **Tạo tài khoản `admin` ban đầu:**
  - Lần deploy đầu: bật `Seed__ChayKhiKhoiDong=true` và truyền `Seed__AdminMatKhau` từ Key Vault reference.
  - Sau khi đăng nhập lần đầu và **đổi mật khẩu admin**, gỡ/đổi secret hoặc đặt `Seed__ChayKhiKhoiDong=false` (tránh lưu mật khẩu khởi tạo lâu dài).

### 4.4 App Settings & Key Vault Mapping (Production)

| App Setting trên App Service | Giá trị / Nguồn |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `WEBSITES_PORT` | `8080` *(mặc định của .NET 8+/10 Linux container trên App Service)* |
| `ConnectionStrings__HotelHR` | Chuỗi kết nối Entra ID (`Authentication=Active Directory Default;`) |
| `Jwt__SigningKey` | `@Microsoft.KeyVault(VaultName=kv-hotelhr-prod-<suffix>;SecretName=Jwt-SigningKey)` (tối thiểu 32 ký tự ngẫu nhiên) |
| `Jwt__Issuer` | `HotelHR` *(hoặc domain chính thức)* |
| `Jwt__Audience` | `HotelHR.Web` *(hoặc domain chính thức)* |
| `Cors__Origins__0` | `https://<swa-or-custom-domain>` *(chỉ cần thiết khi dùng Cách B hoặc test từ origin riêng)* |
| `Seed__ChayKhiKhoiDong` | `true` (lần đầu) → cân nhắc `false` sau khi đã tạo admin |
| `Seed__AdminTenDangNhap` | `admin` |
| `Seed__AdminHoTen` | `Quản trị hệ thống` |
| `Seed__AdminMatKhau` | `@Microsoft.KeyVault(VaultName=kv-hotelhr-prod-<suffix>;SecretName=Seed-AdminMatKhau)` *(chỉ dùng khởi tạo lần đầu)* |
| `LuuTruTep__ThuMucGoc` | `/home/site/App_Data/tep` |
| `InVanBan__BoChuyenPdf` | `""` *(tắt xuất PDF, chỉ `.docx`)* |
| `AllowedHosts` | `<swa-or-custom-domain>;<app-service-hostname>` *(thay vì `"*"`)* |
| `ReverseProxy__KnownProxies__*` | Kiểm tra log header thực tế sau deploy (App Service Linux đứng sau Azure frontend proxy) |

> **Lưu ý về `appsettings.Development.json` & `appsettings.E2E.json`:** Ở Phase 3, thêm `<CopyToPublishDirectory>Never</CopyToPublishDirectory>` hoặc loại trừ 2 tệp này trong bước publish của CI/CD để không đưa cấu hình dev/E2E lên Production.

---

## 5. Thiết kế CI/CD Pipeline (GitHub Actions + OIDC)

### 5.1 Chiến lược nhánh Git

1. Merge/dọn sạch các thay đổi Module 5 hiện có trên `develop`.
2. Tạo nhánh **`main`** từ `develop` làm nhánh Production (bật branch protection: bắt buộc PR + status checks CI xanh).
3. Cập nhật `.github/workflows/ci.yml` để chạy cả trên `push` vào `[main, develop]` (giữ kiểm tra sớm ở `develop`).
4. Quy ước **không** giữ `loc-graph.yml` nếu không sử dụng (chờ user chốt khi sang Phase 3).

### 5.2 Xác thực GitHub → Azure (OIDC, không lưu client secret dài hạn)

- Tạo App Registration / User-assigned Managed Identity cho GitHub Actions với **Federated Credential** ràng buộc:
  - Repo: `thang8x/quanlynhansukhachsan`
  - Environment: `production` (hoặc branch `refs/heads/main`)
- GitHub Environment `production` bật **Required reviewers** (manual approval gate trước khi chạy migration & deploy Production).
- GitHub Environment variables/secrets cần có (chỉ ID/tên không nhạy cảm khi dùng OIDC):
  - `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID`
  - `AZURE_WEBAPP_NAME`, `AZURE_STATIC_WEB_APPS_API_TOKEN` *(secret của SWA)*
  - `AZURE_SQL_SERVER`, `AZURE_SQL_DATABASE`

### 5.3 Luồng pipeline dự kiến (`.github/workflows/deploy-prod.yml`)

```mermaid
flowchart TD
    T["Push main / workflow_dispatch"] --> CI["Job 1: Verify & Build\n- Backend: .NET 10, build, test, has-pending-model-changes\n- Publish API (loại appsettings.Dev/E2E)\n- Frontend: Node 24, npm ci, codegen diff, build, test"]
    CI --> GATE["GitHub Environment Gate\n(production — chờ phê duyệt)"]
    GATE --> DB["Job 2: Deploy Database\n- Azure Login (OIDC)\n- Mở firewall tạm IP runner -> Azure SQL\n- Chạy database/schema.sql (sqlcmd -I -b -f 65001, Entra token)\n- Đóng firewall tạm (if: always())"]
    DB --> BE["Job 3: Deploy Backend API\n- Deploy artifact lên App Service Linux\n- Smoke test GET /health (retry tới Healthy)"]
    BE --> FE["Job 4: Deploy Frontend SPA\n- Deploy frontend/dist + staticwebapp.config.json\n  lên Azure Static Web Apps (Standard)\n- Smoke test GET / & /api/graphql"]
```

---

## 6. Checklist chuẩn bị trước khi sang Phase 3 (Code & Config Readiness)

Mọi mục dưới đây **chỉ thực hiện khi người dùng phê duyệt Phase 3**:

- [ ] **Sửa B1:** Khắc phục lỗi `vue-tsc -b` tại `frontend/e2e/07-mau-truong-la.e2e.ts(34,46)` (tách config TypeScript cho `e2e/` hoặc bổ sung lib `DOM` phù hợp).
- [ ] **Xử lý B2 (theo Cách A):** Hỗ trợ route `/api/graphql` và `/api/tep/{loai}/{id:int}` + cập nhật đường dẫn phía frontend (hoặc chốt Cách B nếu không muốn đổi route).
- [ ] **Sửa B4:** Tạo `frontend/public/staticwebapp.config.json` (SPA fallback + security headers).
- [ ] **Loại trừ config dev/E2E khi publish (R3):** Cập nhật `HotelHR.Api.csproj` hoặc step CI để không đưa `appsettings.Development.json` / `appsettings.E2E.json` vào artifact Production.
- [ ] **Ghim SDK (R8):** Thêm `backend/global.json` ghim `.NET 10.0.x` (`rollForward: latestFeature`).
- [ ] **Dọn workflow & Git:** Chốt nhánh `main`, commit sạch Module 5, xử lý `loc-graph.yml`, và kiểm tra 2 file `.docx` đang tracked trong `backend/src/HotelHR.Api/App_Data/tep/`.
- [ ] **Tùy chọn (khuyến nghị):** Tách endpoint `/health/live` (R6) và bổ sung backup script/policy cho `/home/site/App_Data/tep`.

---

## 7. Runbook triển khai theo từng Phase tiếp theo

| Phase | Nội dung | Kết quả đầu ra |
|---|---|---|
| **Phase 1** *(Hoàn tất)* | Kiểm toán repository | `docs/deployment/PHASE-01-REPOSITORY-AUDIT.md` |
| **Phase 2** *(Hoàn tất)* | Thiết kế kiến trúc Azure & kế hoạch triển khai | `docs/deployment/PHASE-02-AZURE-ARCHITECTURE.md` |
| **Phase 3** *(Đã lập tài liệu – chờ phê duyệt)* | Sửa blockers code/config nhỏ (B1, B2, B4, R3, R8) + viết `deploy-prod.yml` & tài liệu Bicep/Azure CLI script | PR chuẩn bị triển khai, CI xanh trên `develop`/`main` |
| **Phase 4** *(Chờ phê duyệt)* | Tạo Azure resources (Southeast Asia), cấu hình Entra ID/Key Vault/Managed Identity, cấu hình GitHub OIDC & Environments | Hạ tầng Production sẵn sàng |
| **Phase 5** *(Chờ phê duyệt)* | Dry-run migration `schema.sql`, deploy API + SPA, smoke test (`/health`, đăng nhập admin, đổi MK, tải tệp `/api/tep`, in `.docx`), cấu hình alert & backup | Go-live Production |

---

## 8. Ước tính hạng mục chi phí cần lưu ý (không thay thế báo giá Azure)

Các thành phần **có phí cố định hằng tháng** ở Southeast Asia:
- **Azure Static Web Apps Standard:** Có phí cố định mỗi app/tháng (cần thiết để dùng *Linked Backend* và tính năng nâng cao).
- **Azure App Service Plan Linux B1** (hoặc S1 nếu cần slot/backup): Tính phí theo giờ/tháng liên tục (vì bật Always On 24/7).
- **Azure SQL Database (Basic / S0):** Phí thấp nhất ở tier Basic/S0; lưu ý backup point-in-time mặc định của Azure SQL.
- **Key Vault & Log Analytics / App Insights:** Mức dùng thấp (app nội bộ khách sạn) thường rất nhỏ/trong ngưỡng free tier của Log Analytics.

> Vui lòng kiểm tra giá thực tế theo Azure Pricing Calculator cho subscription của bạn tại region `Southeast Asia`.

---

## 9. Cần xác nhận trước khi bắt đầu Phase 3

1. **Xử lý routing SWA Linked Backend (§2):** Bạn chọn **Cách A** (dùng tiền tố `/api/graphql` và `/api/tep/...` để giữ same-origin trên SWA Linked Backend) hay **Cách B** (không đổi route backend, chấp nhận cross-origin + `VITE_API_BASE_URL` hoặc thêm Front Door)?
2. **Custom domain & tên hiển thị:** Đã có tên miền riêng (VD: `hr.<khachsan>.vn`) và giá trị `VITE_TEN_KHACH_SAN` chưa?
3. **Xác nhận chỉnh sửa ở Phase 3:** Đồng ý thực hiện các mục ở §6 (sửa `vue-tsc` B1, thêm `staticwebapp.config.json`, loại `appsettings.Dev/E2E` khỏi publish, thêm `global.json`, tạo workflow CD) và xác nhận giữ hay gỡ `loc-graph.yml` + 2 file `.docx` trong `App_Data/tep/`?
4. **Tier App Service & Azure SQL:** Khởi đầu bằng **App Service Linux B1** + **Azure SQL Basic/S0** (hoặc muốn nâng lên **S1** ngay để có deployment slot & backup tự động của App Service)?
