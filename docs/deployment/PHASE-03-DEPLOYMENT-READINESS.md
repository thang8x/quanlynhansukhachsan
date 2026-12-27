# HRMS Azure Deployment — Phase 3: Chuẩn bị mã nguồn, CI/CD và hạ tầng dưới dạng mã

> **Ngày lập:** 2026-12-27  
> **Trạng thái:** ✅ **Đã duyệt theo khuyến nghị (2026-12-27)** và đã triển khai – kết quả: [PHASE-03-REPORT.md](./PHASE-03-REPORT.md). Chưa tạo Azure resources, chưa deploy, chưa commit.  
> **Cơ sở:** [PHASE-01-REPOSITORY-AUDIT.md](./PHASE-01-REPOSITORY-AUDIT.md), [PHASE-02-AZURE-ARCHITECTURE.md](./PHASE-02-AZURE-ARCHITECTURE.md) (người dùng duyệt toàn bộ ngày 2026-12-27).  
> **Nhánh khảo sát:** `develop` @ `c5b980f` (đã gồm toàn bộ Module 5).

---

## 1. Quyết định kế thừa từ Phase 2

"Duyệt tất cả Phase 2" được hiểu là chấp nhận các phương án **khuyến nghị** trong Phase 2 §9:

| Câu hỏi Phase 2 §9 | Áp dụng ở Phase 3 |
|---|---|
| 1. Định tuyến SWA Linked Backend | **Cách A**: backend phục vụ thêm tiền tố `/api` (`/api/graphql`, `/api/tep/...`, `/api/health`) |
| 2. Custom domain & `VITE_TEN_KHACH_SAN` | Chưa có giá trị → để **biến GitHub Environment** (`vars.VITE_TEN_KHACH_SAN`), domain điền ở Phase 4/5. Không chặn Phase 3 |
| 3. Các sửa đổi ở Phase 2 §6 | Đồng ý: B1, B2, B4, R3, R8, CI, workflow CD, tách `/health/live` |
| 4. Tier | **App Service Linux B1** + **Azure SQL Basic/S0** (ghi vào tham số Bicep, đổi được) |

Hai mục Phase 2 chưa có khuyến nghị cụ thể, Phase 3 đề xuất mặc định (xem §10, cần xác nhận): **gỡ `loc-graph.yml`**, và **bỏ theo dõi Git 2 tệp `.docx`** trong `App_Data/tep/`.

---

## 2. Phạm vi

**Trong phạm vi Phase 3** (chỉ thay đổi trong repo, kiểm chứng bằng build/test cục bộ + CI):

1. Sửa các blocker B1, B2, B4 và rủi ro R3, R6, R8 từ Phase 1.
2. Cập nhật `ci.yml`, tạo `deploy-prod.yml` (chưa chạy được thật vì chưa có Azure – Phase 4).
3. Viết hạ tầng dưới dạng mã `infra/` (Bicep + script cấp quyền SQL) – **chỉ viết và `az bicep build`/lint, không deploy**.
4. Dọn repo: `loc-graph.yml`, 2 tệp `.docx` tracked.

**Ngoài phạm vi:** tạo resource Azure, cấu hình Entra/Key Vault/OIDC (Phase 4); chạy migration Production, go-live (Phase 5); đổi nghiệp vụ, schema DB, hợp đồng GraphQL (không có thay đổi nào).

---

## 3. Phát hiện mới khi khảo sát lại repo

| # | Phát hiện | Bằng chứng | Hệ quả cho thiết kế |
|---|---|---|---|
| F1 | Máy dev **chỉ có SDK 11.0.101** (không có SDK 10), VS đang build `net10.0` bằng SDK 11 | `dotnet --list-sdks` | Ghim `global.json` kiểu `10.0.x + latestFeature` sẽ **làm hỏng build cục bộ** → cần chọn chính sách ghim (Q3) |
| F2 | URL tệp do backend sinh ra luôn là `/tep/...` (`DuongDanTep.Tep`, `InVanBanService.cs:139`, `InPhuLucService.cs:129`) và 5 test backend assert chuỗi `/tep/...` | grep | Không đổi URL backend; FE thêm tiền tố khi gọi (`VITE_API_PREFIX`) → không phá test, không phá dữ liệu cũ |
| F3 | Dev (Vite proxy), E2E (5189/5174) và integration test đều gọi `/graphql`, `/tep`, `/health` không tiền tố | `vite.config.ts:19-24`, `playwright.config.ts`, `Api/*Tests.cs` | Chọn **phục vụ song song** có và không có `/api` (dùng `UsePathBase`) thay vì đổi route |
| F4 | `WEBSITES_PORT=8080` trong Phase 2 §4.4 chỉ có tác dụng với **container**; deploy code (.NET runtime stack) không cần | Tài liệu App Service | Bỏ khỏi Bicep; ghi chú đính chính, không ảnh hưởng gì khác |
| F5 | `frontend/.env` tracked chỉ chứa giá trị mặc định không nhạy cảm | `frontend/.env` | Giữ nguyên; biến Production truyền lúc build trong CI |

---

## 4. Danh sách thay đổi (WBS Phase 3)

| Mã | Hạng mục | File | Xử lý Phase 1/2 |
|---|---|---|---|
| P3.1 | Sửa `vue-tsc -b` | `frontend/tsconfig.node.json` | B1 |
| P3.2 | Backend phục vụ tiền tố `/api` + `/health/live` | `backend/src/HotelHR.Api/Program.cs` | B2, R6 |
| P3.3 | FE gắn tiền tố khi tải tệp | `frontend/src/utils/duongDanApi.ts` (mới), `composables/useTepBaoMat.ts` | B2 |
| P3.4 | SPA fallback + header bảo mật | `frontend/public/staticwebapp.config.json` (mới) | B4 |
| P3.5 | Loại cấu hình dev/E2E khỏi publish | `backend/src/HotelHR.Api/HotelHR.Api.csproj` | R3 |
| P3.6 | Ghim SDK | `backend/global.json` (mới) | R8 |
| P3.7 | CI chạy cả `develop` | `.github/workflows/ci.yml` | B6 |
| P3.8 | Workflow CD Production | `.github/workflows/deploy-prod.yml` (mới) | Phase 2 §5 |
| P3.9 | Hạ tầng dưới dạng mã | `infra/` (mới) | Phase 2 §3–4 |
| P3.10 | Dọn repo | `loc-graph.yml`, `.gitignore`, 2 `.docx` | R7 |
| P3.11 | Test bổ sung | `backend/tests/.../Api/DuongDanApiTests.cs`, `frontend/src/utils/__tests__/duongDanApi.spec.ts` | — |
| P3.12 | Tài liệu vận hành | `docs/deployment/RUNBOOK-PROD.md` (mới) | Phase 2 §7 |

### P3.1 — Sửa B1 (`vue-tsc -b`)
`tsconfig.node.json` bao gồm `e2e/**/*.ts`, nơi code chạy trong `page.evaluate` dùng `navigator.clipboard`. Thêm thư viện kiểu DOM:
```jsonc
"lib": ["ES2023", "DOM"],
```
Phương án thay thế (tách `e2e/tsconfig.json`) phức tạp hơn mà không có lợi ích thêm. **Kiểm chứng:** `npm run build` chạy hết `vue-tsc -b` + `vite build`.

### P3.2 — Backend: tiền tố `/api` + liveness
`UsePathBase("/api")` chuyển phần `/api` sang `PathBase` khi request có tiền tố; request không tiền tố giữ nguyên. Một dòng làm mọi endpoint (`/graphql`, `/tep/{loai}/{id}`, `/health`) dùng được ở cả hai dạng. Với minimal hosting phải gọi `UseRouting()` **ngay sau** `UsePathBase`.
```csharp
app.UseForwardedHeaders();
app.UsePathBase("/api");   // SWA Linked Backend chỉ proxy /api/* (Phase 2 §2 – Cách A)
app.UseRouting();
app.UseSerilogRequestLogging();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");                                        // readiness: có kiểm tra SQL
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false }); // liveness: không chạm DB
app.MapGraphQL();
app.MapTepEndpoints();
```
- Không đổi tên/kiểu GraphQL → **không** cần xuất lại `schema.graphql`/codegen.
- Health Check của App Service trỏ `/health/live` để tránh vòng restart khi SQL chập chờn (R6); smoke test sau deploy dùng `/health` (có DB).

### P3.3 — Frontend: tiền tố cho tải tệp
`utils/duongDanApi.ts` (thuần TS, có unit test):
```ts
/** Gắn tiền tố API (VITE_API_PREFIX, VD "/api" trên SWA) cho URL tương đối do backend trả về. */
export function duongDanApi(duongDan: string, tienTo: string = import.meta.env.VITE_API_PREFIX ?? ''): string {
  if (!tienTo || !duongDan.startsWith('/') || duongDan.startsWith(`${tienTo}/`)) return duongDan
  return `${tienTo.replace(/\/$/, '')}${duongDan}`
}
```
`useTepBaoMat.ts` → `fetch(duongDanApi(duongDan), …)`. GraphQL dùng biến sẵn có `VITE_GRAPHQL_URL=/api/graphql` (không sửa `apollo.ts`). Dev/E2E không đặt `VITE_API_PREFIX` → hành vi như cũ.

### P3.4 — `frontend/public/staticwebapp.config.json`
Vite copy `public/` vào `dist/` nên file đi cùng artifact SPA.
```json
{
  "navigationFallback": {
    "rewrite": "/index.html",
    "exclude": ["/api/*", "/assets/*", "/favicon.svg"]
  },
  "globalHeaders": {
    "X-Content-Type-Options": "nosniff",
    "X-Frame-Options": "DENY",
    "Referrer-Policy": "strict-origin-when-cross-origin",
    "Strict-Transport-Security": "max-age=31536000; includeSubDomains",
    "Permissions-Policy": "camera=(), microphone=(), geolocation=()",
    "Content-Security-Policy": "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; img-src 'self' data: blob:; font-src 'self' data:; connect-src 'self'; frame-ancestors 'none'; base-uri 'self'; form-action 'self'"
  },
  "routes": [
    { "route": "/assets/*", "headers": { "Cache-Control": "public, max-age=31536000, immutable" } },
    { "route": "/index.html", "headers": { "Cache-Control": "no-cache" } }
  ]
}
```
- `style-src 'unsafe-inline'`: ECharts và một số binding `:style` của Vue ghi style inline.
- `img-src blob:`: ảnh đại diện bảo mật hiển thị qua blob URL (`useAnhBaoMat`).
- CSP được kiểm lại trên môi trường thật ở Phase 5 (console trình duyệt không có lỗi `Refused to …`).

### P3.5 — Loại `appsettings.Development.json` / `appsettings.E2E.json` khỏi publish
```xml
<ItemGroup>
  <Content Update="appsettings.Development.json;appsettings.E2E.json" CopyToPublishDirectory="Never" />
</ItemGroup>
```
Không ảnh hưởng `dotnet run` (dev, E2E) hay `WebApplicationFactory` (test đọc từ thư mục nguồn). CI kiểm thêm: artifact **không** chứa 2 file này (P3.8).

### P3.6 — `backend/global.json`
Phương án đề xuất (vì F1):
```json
{ "sdk": { "version": "10.0.100", "rollForward": "latestMajor", "allowPrerelease": false } }
```
- Cục bộ: SDK 11 vẫn dùng được (target vẫn là `net10.0`).
- CI: `setup-dotnet` cài `10.0.x` → build bằng SDK 10 như hiện nay.
- Phương án chặt hơn (`latestFeature`) đòi cài SDK 10 lên máy dev → Q3.

### P3.7 — `ci.yml`
- `push.branches: [main, develop]` (bỏ `master` – repo không dùng).
- Thêm `concurrency: { group: ci-${{ github.ref }}, cancel-in-progress: true }`.
- Thêm bước backend `dotnet publish` + kiểm không có `appsettings.Development.json`/`appsettings.E2E.json`.
- Giữ nguyên các bước hiện có (build, test, `has-pending-model-changes`, codegen diff, `npm run build`, `npm test`).
- E2E Playwright **không** đưa vào CI đợt này (cần SQL Server; 27 kịch bản ~15 phút) → chạy cục bộ trước merge vào `main`.

### P3.10 — Dọn repo
- Xóa `.github/workflows/loc-graph.yml` (ngôn ngữ `Python,Swift` không khớp stack, có `contents: write` chạy cron hằng ngày).
- `.gitignore`: đổi dòng `backend/src/HotelHR.Api/App_Data/tep-e2e/` thành `backend/src/HotelHR.Api/App_Data/` (bao cả `tep/` và `tep-e2e/`).
- `git rm --cached` 2 tệp `.docx` (tệp vẫn nằm trên đĩa). Lịch sử Git cũ vẫn còn tệp – nếu nội dung nhạy cảm cần xử lý riêng (Q2).

---

## 5. Thiết kế `deploy-prod.yml` (P3.8)

Một job `deploy` duy nhất sau cổng duyệt → chỉ **một lần phê duyệt** cho mỗi lần phát hành; DB → API → SPA chạy tuần tự, mở/đóng firewall trong cùng job.

```yaml
name: Deploy Production
on:
  push: { branches: [main] }
  workflow_dispatch:
permissions: { contents: read, id-token: write }
concurrency: { group: deploy-prod, cancel-in-progress: false }

jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with: { dotnet-version: 10.0.x }
      - name: Backend – build, test, kiểm migration, publish
        working-directory: backend
        run: |
          dotnet restore
          dotnet build --no-restore -c Release
          dotnet test --no-build -c Release
          dotnet tool restore
          dotnet ef migrations has-pending-model-changes -p src/HotelHR.Infrastructure -s src/HotelHR.Api
          dotnet publish src/HotelHR.Api -c Release --no-build -o ../out/api
      - name: Artifact không chứa cấu hình dev/E2E
        run: test ! -e out/api/appsettings.Development.json && test ! -e out/api/appsettings.E2E.json
      - uses: actions/setup-node@v4
        with: { node-version: 24, cache: npm, cache-dependency-path: frontend/package-lock.json }
      - name: Frontend – codegen diff, build, test
        working-directory: frontend
        env:
          VITE_GRAPHQL_URL: /api/graphql
          VITE_API_PREFIX: /api
          VITE_TEN_KHACH_SAN: ${{ vars.VITE_TEN_KHACH_SAN }}
          VITE_AN_MUC_SAP_CO: 'true'
        run: |
          npm ci
          npm run codegen && git diff --exit-code -- src/graphql/generated
          npm run build
          npm test
          test -f dist/staticwebapp.config.json
      - uses: actions/upload-artifact@v4
        with: { name: api, path: out/api }
      - uses: actions/upload-artifact@v4
        with: { name: spa, path: frontend/dist }
      - uses: actions/upload-artifact@v4
        with: { name: db, path: database/schema.sql }

  deploy:
    needs: build
    runs-on: ubuntu-latest
    environment: production          # Required reviewers = cổng phê duyệt G8
    env:
      RG: ${{ vars.AZURE_RESOURCE_GROUP }}
      SQL_SERVER: ${{ vars.AZURE_SQL_SERVER }}
      SQL_DB: ${{ vars.AZURE_SQL_DATABASE }}
      WEBAPP: ${{ vars.AZURE_WEBAPP_NAME }}
    steps:
      - uses: actions/download-artifact@v4
      - uses: azure/login@v2
        with:
          client-id: ${{ vars.AZURE_CLIENT_ID }}
          tenant-id: ${{ vars.AZURE_TENANT_ID }}
          subscription-id: ${{ vars.AZURE_SUBSCRIPTION_ID }}
      - name: Mở firewall SQL tạm cho IP runner
        run: |
          IP=$(curl -fsS https://api.ipify.org)
          az sql server firewall-rule create -g "$RG" -s "$SQL_SERVER" -n "gh-${{ github.run_id }}" \
            --start-ip-address "$IP" --end-ip-address "$IP"
      - name: Áp dụng database/schema.sql (idempotent)
        run: |
          # go-sqlcmd – ghim phiên bản khi triển khai; xác thực Entra qua phiên az login (OIDC)
          sqlcmd -S "tcp:${SQL_SERVER}.database.windows.net,1433" -d "$SQL_DB" \
            --authentication-method ActiveDirectoryDefault -I -b -i db/schema.sql
      - name: Đóng firewall SQL tạm
        if: always()
        run: az sql server firewall-rule delete -g "$RG" -s "$SQL_SERVER" -n "gh-${{ github.run_id }}" || true
      - uses: azure/webapps-deploy@v3
        with: { app-name: ${{ env.WEBAPP }}, package: api }
      - name: Smoke API – /health (Healthy, thử lại tối đa 10 lần)
        run: |
          for i in $(seq 1 10); do
            curl -fsS "${{ vars.API_HEALTH_URL }}" | grep -q Healthy && exit 0; sleep 15
          done; exit 1
      - uses: Azure/static-web-apps-deploy@v1
        with:
          azure_static_web_apps_api_token: ${{ secrets.AZURE_STATIC_WEB_APPS_API_TOKEN }}
          action: upload
          app_location: spa
          skip_app_build: true
          api_location: ''
      - name: Smoke SPA – trang gốc, deep link, /api/health
        run: |
          curl -fsS "${{ vars.SWA_URL }}/" >/dev/null
          curl -fsS "${{ vars.SWA_URL }}/nhan-su" >/dev/null
          curl -fsS "${{ vars.SWA_URL }}/api/health" | grep -q Healthy
```
Ghi chú:
- Biến/Secret chỉ khai báo ở GitHub Environment `production` (Phase 4). Secret duy nhất là token SWA; mọi thứ khác là ID không nhạy cảm (OIDC).
- Federated credential subject: `repo:thang8x/quanlynhansukhachsan:environment:production`.
- Identity của GitHub chỉ có quyền DDL trên DB (Phase 2 §4.3), App Service runtime chỉ `db_datareader`/`db_datawriter`.
- Workflow **không** chạy `database/seed/*.sql`, không bật `Seed:TuDongMigrate`.
- Rollback: API – deploy lại artifact của run trước (`workflow_dispatch` trên commit cũ); DB – `schema.sql` chỉ thêm, không có bước hạ cấp tự động (khôi phục bằng Point-in-time restore của Azure SQL nếu cần – Runbook).

---

## 6. Hạ tầng dưới dạng mã – `infra/` (P3.9)

Chỉ viết + kiểm tra cú pháp (`az bicep build`, `az bicep lint`). Triển khai thật ở Phase 4 bằng `az deployment group create`.

| File | Nội dung |
|---|---|
| `infra/main.bicep` | Log Analytics + App Insights; App Service Plan Linux (`B1`, tham số); Web App `DOTNETCORE\|10.0`, `alwaysOn`, `httpsOnly`, `minTlsVersion 1.2`, `ftpsState Disabled`, `http20Enabled`, `healthCheckPath /health/live`, `appCommandLine dotnet HotelHR.Api.dll`, System-assigned MI, app settings theo Phase 2 §4.4 (Key Vault reference); SQL logical server Entra-only + DB (`Basic`/`S0`, tham số) + rule *Allow Azure services*; Key Vault (RBAC) + role `Key Vault Secrets User` cho MI; SWA `Standard` + linked backend |
| `infra/main.prod.bicepparam` | Giá trị Production: region `southeastasia`, hậu tố tên, SKU, Entra admin (objectId nhóm DBA – **điền ở Phase 4**, không commit secret) |
| `infra/sql/cap-quyen.sql` | `CREATE USER [<webapp>] FROM EXTERNAL PROVIDER` + `db_datareader`/`db_datawriter`; `CREATE USER [<gh-identity>]` + `db_ddladmin`/`db_datareader`/`db_datawriter` – chạy một lần bởi Entra Admin |
| `infra/README.md` | Thứ tự lệnh Phase 4, kiểm tra trước (`what-if`), cách tạo secret Key Vault bằng CLI (giá trị nhập tay, không lưu vào file) |

Secret (`Jwt-SigningKey`, `Seed-AdminMatKhau`) **không** có trong Bicep/param; tạo tay bằng `az keyvault secret set` ở Phase 4.

---

## 7. Kế hoạch kiểm chứng Phase 3

| # | Kiểm tra | Lệnh | Kỳ vọng |
|---|---|---|---|
| V1 | Backend build + test | `dotnet build -c Release` · `dotnet test -c Release --no-build` | 0 lỗi; 864 + test mới đều đạt |
| V2 | Test mới tiền tố `/api` | `DuongDanApiTests`: `GET /api/health` 200, `GET /health/live` 200, `POST /api/graphql` trả dữ liệu như `/graphql`, `GET /api/tep/tai-lieu/1` không token → 401 | Đạt |
| V3 | Publish sạch | `dotnet publish -c Release -o <scratch>` | Không có `appsettings.Development.json`/`appsettings.E2E.json` |
| V4 | Migration khớp model | `dotnet ef migrations has-pending-model-changes` | Sạch (không đổi schema) |
| V5 | Frontend | `npx vue-tsc -b` · `npx vitest run` · `npm run build` | Hết lỗi `clipboard`; 249 + spec mới đạt; `dist/staticwebapp.config.json` có mặt |
| V6 | Build với biến Production | `VITE_GRAPHQL_URL=/api/graphql VITE_API_PREFIX=/api npm run build` rồi kiểm bundle chứa `/api/graphql` | Đạt |
| V7 | Hồi quy E2E (cổng 5189/5174, DB `HotelHR_E2E`) | `npm run e2e` | Không phát sinh lỗi mới so với 24/27 hiện tại (E2E-35, 43/45 là tồn tại cũ) |
| V8 | Workflow & Bicep | `actionlint` (nếu có) · `az bicep build --file infra/main.bicep` | Không lỗi cú pháp |
| V9 | CI thật | Push lên `develop` (khi người dùng cho phép) | `ci.yml` xanh |

Không chạm DB `HotelHR_Dev`, không dừng VS (5188) / Vite (5173).

---

## 8. Rủi ro & điểm cần kiểm chứng ở Phase 4/5

| # | Rủi ro | Mức | Giảm thiểu |
|---|---|---|---|
| P3-R1 | SWA Linked Backend có thể **ghi đè/loại bỏ header `Authorization`** của client khi chuyển tiếp (đã có báo cáo với Functions tích hợp; với App Service liên kết chưa xác minh) → JWT Bearer không tới API | **High** | Spike ngay đầu Phase 4: gọi `/api/graphql` có token qua SWA. Nếu bị ghi đè: chuyển Cách B (CORS + `VITE_GRAPHQL_URL` tuyệt đối, `VITE_API_PREFIX` = origin App Service) – code Phase 3 đã hỗ trợ cả hai bằng biến build, không phải sửa lại |
| P3-R2 | Liên kết SWA bật xác thực App Service chỉ cho SWA → smoke `API_HEALTH_URL` trực tiếp bị 401/403 | Medium | Đặt `API_HEALTH_URL` = `<SWA>/api/health`, hoặc loại trừ `/health*` khỏi xác thực |
| P3-R3 | Giới hạn proxy SWA (timeout, kích thước body) với upload tệp / xuất Excel lớn | Medium | Kiểm thử upload tệp hồ sơ và xuất Excel ở Phase 5 |
| P3-R4 | `go-sqlcmd` – cờ `-I`, xác thực `ActiveDirectoryDefault` và mã hóa UTF-8 của `schema.sql` (chuỗi `N'…'` tiếng Việt) | Medium | Dry-run trên DB Azure trống ở Phase 5 trước khi chạy Production; đối chiếu 21 dòng `__EFMigrationsHistory` + 3 view |
| P3-R5 | `UsePathBase` làm mọi đường dẫn `/api/...` khớp lại endpoint gốc (VD `/api/api/...` không khớp; `/api/graphql` = `/graphql`) | Low | Có test V2; không có route nào khác bắt đầu bằng `/api` |
| P3-R6 | Header `X-Forwarded-For` qua SWA + App Service (R4 Phase 1) | Medium | Ghi log IP thực tế sau deploy rồi cấu hình `ReverseProxy:KnownProxies` (Phase 5) |
| P3-R7 | CSP chặn tài nguyên chưa lường trước | Low | Kiểm console ở smoke Phase 5; nới đúng chỉ thị bị chặn |

---

## 9. Tiêu chí hoàn thành Phase 3 (Definition of Done)

- [ ] P3.1–P3.12 thực hiện; V1–V8 đạt, kết quả ghi vào `docs/deployment/PHASE-03-REPORT.md`.
- [ ] Không thay đổi schema DB, hợp đồng GraphQL hay nghiệp vụ.
- [ ] Không secret nào trong repo (rà `git diff` trước khi người dùng commit).
- [ ] Người dùng tự commit/push; tạo nhánh `main` từ `develop` + bật branch protection (bắt buộc PR, status check `CI / backend`, `CI / frontend`).
- [ ] Người dùng duyệt G5/G6 cho Phase 3 → sang Phase 4 (tạo hạ tầng).

---

## 10. Cần xác nhận trước khi thực hiện

1. **Phê duyệt Phase 3** theo phạm vi §2 và WBS §4 (gồm cách làm `UsePathBase` + `VITE_API_PREFIX` thay vì đổi route backend).
2. **Hai tệp `.docx`** trong `backend/src/HotelHR.Api/App_Data/tep/` là dữ liệu thử nghiệm (không nhạy cảm)? Nếu có: bỏ theo dõi Git là đủ. Nếu nhạy cảm: cần thêm việc xóa khỏi lịch sử Git (viết lại lịch sử – thao tác riêng, phải được bạn cho phép).
3. **Ghim SDK:** `rollForward: latestMajor` (giữ SDK 11 trên máy dev – khuyến nghị) hay `latestFeature` (cài thêm SDK 10 lên máy dev)?
4. **Gỡ `loc-graph.yml`**: đồng ý?
5. **E2E trong CI**: giữ chạy cục bộ trước khi merge vào `main` (khuyến nghị đợt đầu), hay muốn bổ sung job E2E với SQL Server container ở đợt sau?
