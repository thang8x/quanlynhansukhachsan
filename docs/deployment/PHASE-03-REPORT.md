# HRMS Azure Deployment — Phase 3: Báo cáo triển khai

> **Ngày:** 2026-12-27 · **Nhánh:** `develop` (chưa commit – người dùng tự commit)  
> **Kế hoạch:** [PHASE-03-DEPLOYMENT-READINESS.md](./PHASE-03-DEPLOYMENT-READINESS.md) – người dùng duyệt "theo khuyến nghị" ngày 2026-12-27  
> **Trạng thái:** ✅ **G5/G6 Phase 3 đã duyệt (2026-12-27).** Bước tiếp theo: [PHASE-04-AZURE-PROVISIONING.md](./PHASE-04-AZURE-PROVISIONING.md).

Quyết định áp dụng theo khuyến nghị (§10 kế hoạch): `UsePathBase` + `VITE_API_PREFIX`; bỏ theo dõi Git 2 tệp `.docx` (không viết lại lịch sử); `global.json` `rollForward: latestMajor`; gỡ `loc-graph.yml`; E2E chạy cục bộ, chưa đưa vào CI.

## 1. Kết quả từng hạng mục

| Mã | Hạng mục | Trạng thái | File |
|---|---|---|---|
| P3.1 | Sửa `vue-tsc -b` (B1) | COMPLETED | `frontend/tsconfig.node.json` (`lib` thêm `DOM`) |
| P3.2 | Tiền tố `/api` + `/health/live` (B2, R6) | COMPLETED | `backend/src/HotelHR.Api/Program.cs` |
| P3.3 | FE gắn tiền tố khi tải tệp (B2) | COMPLETED | `frontend/src/utils/duongDanApi.ts` (mới), `composables/useTepBaoMat.ts`, `env.d.ts` |
| P3.4 | SPA fallback + header bảo mật (B4) | COMPLETED | `frontend/public/staticwebapp.config.json` (mới) |
| P3.5 | Loại appsettings dev/E2E khỏi publish (R3) | COMPLETED | `backend/src/HotelHR.Api/HotelHR.Api.csproj` |
| P3.6 | Ghim SDK (R8) | COMPLETED | `backend/global.json` (mới) |
| P3.7 | CI chạy `main` + `develop`, kiểm artifact | COMPLETED | `.github/workflows/ci.yml` |
| P3.8 | Workflow CD Production | COMPLETED (chưa chạy thật – cần Phase 4) | `.github/workflows/deploy-prod.yml` (mới) |
| P3.9 | IaC Bicep + script quyền SQL | PARTIALLY COMPLETED – đã viết, **chưa kiểm cú pháp** (máy không có `az`/`bicep` CLI) | `infra/main.bicep`, `infra/main.prod.bicepparam`, `infra/sql/cap-quyen.sql`, `infra/README.md` |
| P3.10 | Dọn repo (R7) | COMPLETED | Xóa `loc-graph.yml`; `.gitignore` bỏ qua cả `App_Data/`; `git rm --cached` 2 `.docx` (tệp vẫn còn trên đĩa, lịch sử Git cũ vẫn chứa) |
| P3.11 | Test bổ sung | COMPLETED | `backend/tests/HotelHR.Tests/Api/DuongDanApiTests.cs` (9 test), `frontend/src/utils/__tests__/duongDanApi.spec.ts` (6 test) |
| P3.12 | Runbook vận hành | COMPLETED (Draft) | `docs/deployment/RUNBOOK-PROD.md` |

**Không thay đổi:** schema DB / migration, hợp đồng GraphQL (`schema.graphql` không xuất lại), nghiệp vụ, dữ liệu `HotelHR_Dev`.

## 2. Kiểm chứng

| # | Lệnh | Kết quả |
|---|---|---|
| V1 | `dotnet build tests/HotelHR.Tests -c Release` · `dotnet test -c Release --no-build` | Build 0 cảnh báo / 0 lỗi (SDK 11.0.101 qua `global.json` latestMajor). **873/873 đạt** (864 cũ + 9 mới) |
| V2 | `DuongDanApiTests` | `/health`, `/api/health`, `/health/live`, `/api/health/live` → 200 `Healthy`; đăng nhập qua `/graphql` và `/api/graphql`; `/tep/...` và `/api/tep/...` không token → 401; có token, loại sai → 404 |
| V3 | `dotnet publish src/HotelHR.Api -c Release --no-build -o <scratch>` | 125 tệp; chỉ còn `appsettings.json` (không còn `.Development`/`.E2E`) |
| V4 | `dotnet ef migrations has-pending-model-changes` | "No changes have been made to the model since the last migration." |
| V5 | `npx vue-tsc -b` · `npx vitest run` · `npm run build` | vue-tsc sạch (hết lỗi `clipboard` – **B1 đã khắc phục**); **255/255** (35 file); build OK, `dist/staticwebapp.config.json` có mặt |
| V6 | `VITE_GRAPHQL_URL=/api/graphql VITE_API_PREFIX=/api vite build` (ra thư mục scratch) | Bundle chứa `uri:"/api/graphql"` và tiền tố tệp `"/api"` |
| V7 | `npm run e2e` (5189/5174, DB `HotelHR_E2E`) | **26/27 đạt** (4.0 phút). Lỗi duy nhất: **E2E-35** (`08-phu-luc`, dòng thời gian lương) – lỗi tồn tại từ trước Phase 3, không liên quan; E2E-43/45 lần này đạt |
| V8 | `az bicep build` · `actionlint` | **NOT STARTED** – công cụ chưa cài trên máy; chạy đầu Phase 4 (hoặc cài `az` + `az bicep install`) |
| V9 | CI thật trên GitHub | **NOT STARTED** – cần người dùng commit/push |

Ghi chú khi build cục bộ bằng Git Bash: phải đặt `MSYS_NO_PATHCONV=1`, nếu không `/api` trong biến môi trường bị đổi thành `C:/Program Files/Git/api`. CI chạy Ubuntu nên không bị ảnh hưởng.

## 3. Vấn đề còn tồn tại

| # | Vấn đề | Xử lý đề xuất |
|---|---|---|
| 1 | Bicep/YAML chưa kiểm cú pháp bằng công cụ | Đầu Phase 4: `az bicep build`, `what-if`; `actionlint` cho workflow |
| 2 | Rủi ro P3-R1: SWA có thể ghi đè header `Authorization` | Spike đầu Phase 4; dự phòng Cách B chỉ cần đổi biến build (`VITE_GRAPHQL_URL`, `VITE_API_PREFIX` nhận origin tuyệt đối – đã có test) |
| 3 | Lệnh `go-sqlcmd` (`--authentication-method ActiveDirectoryDefault -I`) chưa chạy thật | Dry-run trên DB Azure trống ở Phase 5 |
| 4 | E2E-35 lỗi tồn tại từ trước | Phiên riêng (ngoài phạm vi deployment) |
| 5 | 2 tệp `.docx` vẫn nằm trong lịch sử Git | Chỉ cần xử lý nếu chứa dữ liệu thật (viết lại lịch sử – cần phép riêng) |

## 4. Việc người dùng cần làm

1. Rà `git diff` và commit (gồm việc xóa khỏi index 2 `.docx` – đã `git rm --cached`).
2. Push `develop` → kiểm `CI` xanh (V9).
3. Tạo nhánh `main` từ `develop`, bật branch protection (bắt buộc PR + check `CI / backend`, `CI / frontend`).
4. Duyệt G5/G6 Phase 3 → sang **Phase 4** (tạo hạ tầng Azure theo `infra/README.md`).
