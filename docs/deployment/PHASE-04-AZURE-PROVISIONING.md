# HRMS Azure Deployment — Phase 4: Tạo hạ tầng Azure, định danh và cổng phát hành

> **Ngày lập:** 2026-12-27  
> **Trạng thái:** ✅ **Đã duyệt theo khuyến nghị (2026-12-27) – người dùng tự chạy lệnh.** Quyết định §9: (1) người dùng chạy; (3) kiểm tra visibility repo ở T5, nếu không có Required reviewers thì dùng phương án dự phòng ở S7; (4) SQL `Basic` trước go-live, nâng `S0` trước Phase 5; (5) cho phép spike S8. Ghi kết quả vào [PHASE-04-REPORT.md](./PHASE-04-REPORT.md).  
> **Cơ sở:** [PHASE-02](./PHASE-02-AZURE-ARCHITECTURE.md) (kiến trúc), [PHASE-03-REPORT](./PHASE-03-REPORT.md) (G5/G6 đã duyệt 2026-12-27), [`infra/`](../../infra/README.md).

---

## 1. Mục tiêu và phạm vi

**Kết quả cuối Phase 4:** hạ tầng Production rỗng nhưng sẵn sàng. Workflow `Deploy Production` có đủ quyền và biến để chạy, nhưng chưa chạy lần nào. Rủi ro P3-R1 (SWA ghi đè header `Authorization`) đã có kết luận.

| Trong phạm vi | Ngoài phạm vi (Phase 5) |
|---|---|
| Tạo resource bằng `infra/main.bicep` (Southeast Asia) | Chạy `database/schema.sql` lên Azure SQL |
| Secret Key Vault (`Jwt-SigningKey`, `Seed-AdminMatKhau`) | Deploy API/SPA qua workflow, go-live |
| Định danh GitHub Actions (OIDC) + role tối thiểu | Tạo tài khoản admin thật, nhập dữ liệu nền |
| User SQL cho MI App Service và identity GitHub | Cảnh báo, backup tệp, custom domain |
| GitHub Environment `production` (reviewers, vars, secret) | Sửa code (trừ khi spike S8 buộc chuyển Cách B, khi đó phải duyệt riêng) |
| Spike S8: kiểm tra header `Authorization` qua SWA Linked Backend | |

> **Nguyên tắc an toàn:** mọi lệnh tạo hoặc gán quyền đều chạy `what-if` hoặc xem trước khi có thể. Không có secret nào nằm trong repo, file hay lịch sử shell. Không có lệnh xóa resource nếu chưa được phép riêng.

---

## 2. Điều kiện tiên quyết

| # | Điều kiện | Ai chuẩn bị | Kiểm tra |
|---|---|---|---|
| T1 | Azure subscription dùng cho Production; người thực hiện có **Owner** (hoặc Contributor + User Access Administrator) trên subscription hoặc RG | Người dùng | `az role assignment list --assignee <upn> --scope /subscriptions/<id>` |
| T2 | Quyền Entra tạo App Registration (mặc định "Users can register applications", hoặc role *Application Developer*) | Người dùng / IT | `az ad app create` thử ở S5 |
| T3 | **Nhóm Entra DBA** (VD `grp-hotelhr-dba`) có người thực hiện là thành viên, dùng làm SQL Entra Admin | Người dùng / IT | `az ad group show -g grp-hotelhr-dba --query id` |
| T4 | Công cụ: Azure CLI ≥ 2.60 + `az bicep install`; GitHub CLI `gh` đã `gh auth login` (quyền admin repo); `sqlcmd` (go-sqlcmd) | Máy thực hiện | `az version`, `az bicep version`, `gh auth status`, `sqlcmd --version` |
| T5 | Repo `thang8x/quanlynhansukhachsan` hỗ trợ **Required reviewers** cho Environment: repo public, hoặc private trên gói GitHub Pro/Team/Enterprise | Người dùng | Settings → Environments (xem Q3) |
| T6 | Đã commit Phase 3 lên `develop`; CI xanh (V9 của Phase 3) | Người dùng | GitHub Actions |

Máy dev hiện **chưa có** `az`/`bicep`/`actionlint` (Phase 3 V8). Cần cài trước khi làm S1.

---

## 3. Tham số cần điền (không nhạy cảm)

| Tham số | Giá trị | Nơi dùng |
|---|---|---|
| Subscription ID / Tenant ID | `<...>` | `az account set`, GitHub vars |
| `suffix` (3–6 ký tự, chữ thường/số) | `<...>` | `main.prod.bicepparam` – tên global-unique |
| `sqlAdminLogin` / `sqlAdminObjectId` | tên + objectId nhóm DBA (T3) | `main.prod.bicepparam` |
| `sqlSku` | **`Basic`** trước go-live (đã đặt trong `main.prod.bicepparam`), nâng `S0` trước Phase 5 | Q4 |
| `appServiceSku` | `B1` | Đã chốt ở Phase 2 |
| Người duyệt Environment `production` | 1–2 tài khoản GitHub | S7 |
| `VITE_TEN_KHACH_SAN` | Tên khách sạn chính thức | S7 – có thể điền sau, trước Phase 5 |

---

## 4. Các bước thực hiện

Thứ tự bắt buộc: **S0 → S1 → S2 → S3 → S4 → S5 → S6 → S7 → S8 → S9**. Mỗi bước có tiêu chí đạt. Bước nào không đạt thì dừng và báo lại, không làm tiếp.

### S0. Đăng nhập và đăng ký resource provider
> **Chạy trên Windows bằng Git Bash:** đặt `export MSYS_NO_PATHCONV=1` ở đầu phiên. Nếu không, các tham số bắt đầu bằng `/` (VD `--scope /subscriptions/...`, `/api`) bị đổi thành `C:/Program Files/Git/...`. Lệnh trong tài liệu viết cho bash; bước nào cần PowerShell sẽ ghi rõ.

```bash
export MSYS_NO_PATHCONV=1
az login --tenant <tenant-id>
az account set --subscription <subscription-id>
for p in Microsoft.Web Microsoft.Sql Microsoft.KeyVault Microsoft.OperationalInsights Microsoft.Insights; do
  az provider register --namespace $p
done
```
**Đạt khi:** `az provider show -n Microsoft.Web --query registrationState` = `Registered` (với cả 5 provider).

### S1. Kiểm tra cú pháp IaC và workflow (hoàn tất Phase 3 V8)
```bash
az bicep build --file infra/main.bicep --stdout > /dev/null
az bicep lint  --file infra/main.bicep
actionlint .github/workflows/ci.yml .github/workflows/deploy-prod.yml   # nếu đã cài
```
**Đạt khi:** không có lỗi. Cảnh báo lint ghi vào báo cáo Phase 4. Nếu phải sửa Bicep/YAML thì ghi lại thay đổi và để người dùng commit.

### S2. Điền tham số và tạo Resource Group
Điền `<...>` trong `infra/main.prod.bicepparam` theo §3. File này chỉ chứa giá trị không nhạy cảm và có thể commit.
```bash
az group create -n rg-hotelhr-prod-sea -l southeastasia --tags app=hotelhr env=prod
```

### S3. Xem trước rồi tạo resource
```bash
az deployment group what-if -g rg-hotelhr-prod-sea -p infra/main.prod.bicepparam
# Người dùng xem danh sách "Create" (10 resource + 2 publishing-credential policy + 1 role assignment), xác nhận rồi mới chạy:
az deployment group create  -g rg-hotelhr-prod-sea -p infra/main.prod.bicepparam -n hotelhr-prod-$(date +%Y%m%d)
az deployment group show    -g rg-hotelhr-prod-sea -n hotelhr-prod-<ngày> --query properties.outputs
```
Ghi lại các output: `webAppName`, `webAppHostName`, `webAppPrincipalId`, `sqlServerName`, `sqlServerFqdn`, `sqlDatabaseName`, `keyVaultName`, `swaName`, `swaHostName`.

**Đạt khi:** deployment `Succeeded`. Web App đang chạy trang mặc định của App Service (chưa có code). Key Vault reference còn lỗi vì chưa có secret, việc này là bình thường ở bước này.

> Key Vault bật **purge protection**: nếu xóa vault, tên vault bị giữ 90 ngày. Không xóa hoặc tạo lại vault khi chưa cần thiết.

### S4. Secret Key Vault
Người chạy lệnh tự cấp role ghi secret, giới hạn trong phạm vi vault:
```bash
KV=<keyVaultName>; ME=$(az ad signed-in-user show --query id -o tsv)
az role assignment create --assignee-object-id "$ME" --assignee-principal-type User \
  --role "Key Vault Secrets Officer" --scope "$(az keyvault show -n $KV --query id -o tsv)"

# Jwt-SigningKey: sinh ngẫu nhiên 64 byte, không in ra màn hình
az keyvault secret set --vault-name $KV -n Jwt-SigningKey --value "$(openssl rand -base64 64 | tr -d '\n')" --output none

# Seed-AdminMatKhau: nhập tay (không hiện), đáp ứng chính sách mật khẩu Identity của hệ thống
read -rs PW && az keyvault secret set --vault-name $KV -n Seed-AdminMatKhau --value "$PW" --output none; unset PW
```
- Mật khẩu admin khởi tạo được giao cho người quản trị qua kênh riêng. Hệ thống bắt đổi mật khẩu ở lần đăng nhập đầu (Phase 5).
- Restart Web App để phân giải lại reference: `az webapp restart -g rg-hotelhr-prod-sea -n <webAppName>`.

**Đạt khi:** Portal → Web App → Environment variables: `Jwt__SigningKey` và `Seed__AdminMatKhau` hiển thị **Key Vault Reference ✓** (resolved).

### S5. Định danh GitHub Actions (OIDC, không client secret)
```bash
APP_ID=$(az ad app create --display-name gh-hotelhr-deploy-prod --query appId -o tsv)
az ad sp create --id "$APP_ID"
cat > fic.json <<'EOF'
{ "name": "github-production",
  "issuer": "https://token.actions.githubusercontent.com",
  "subject": "repo:thang8x/quanlynhansukhachsan:environment:production",
  "audiences": ["api://AzureADTokenExchange"] }
EOF
az ad app federated-credential create --id "$APP_ID" --parameters fic.json && rm fic.json
```
Quyền tối thiểu cho identity này:

| Phạm vi | Role | Lý do |
|---|---|---|
| Web App | `Website Contributor` | `azure/webapps-deploy` (zip deploy qua Entra, basic auth đã tắt) |
| SQL logical server | **Custom role** `HotelHR SQL Firewall Operator` (`Microsoft.Sql/servers/firewallRules/read`, `/write`, `/delete`, `Microsoft.Sql/servers/read`) | Mở/đóng firewall tạm cho runner. Không dùng `SQL Server Contributor` vì role này quá rộng |
| Database (trong SQL) | `db_ddladmin` + `db_datareader` + `db_datawriter` | Chạy `schema.sql` (S6) |

Lệnh gán role (`<sub>` = subscription ID; sửa `<subscription-id>` trong file JSON trước khi chạy):
```bash
RG_ID=$(az group show -n rg-hotelhr-prod-sea --query id -o tsv)
SP_OID=$(az ad sp show --id "$APP_ID" --query id -o tsv)
az role definition create --role-definition infra/role-sql-firewall-operator.json
az role assignment create --assignee-object-id "$SP_OID" --assignee-principal-type ServicePrincipal \
  --role "Website Contributor" --scope "$(az webapp show -g rg-hotelhr-prod-sea -n <webAppName> --query id -o tsv)"
az role assignment create --assignee-object-id "$SP_OID" --assignee-principal-type ServicePrincipal \
  --role "HotelHR SQL Firewall Operator" --scope "$(az sql server show -g rg-hotelhr-prod-sea -n <sqlServerName> --query id -o tsv)"
```
Custom role mới tạo có thể cần 1–5 phút mới gán được; nếu báo không tìm thấy role thì đợi rồi chạy lại.

Identity này **không** có quyền gì trên Key Vault và **không** có role Owner/Contributor ở cấp RG.

**Đạt khi:** `az ad app federated-credential list --id $APP_ID` có subject đúng; `az role assignment list --assignee $APP_ID --all` chỉ có 2 role trên.

### S6. Cấp quyền trong Azure SQL
1. Mở firewall tạm cho IP của người thực hiện: `az sql server firewall-rule create ... -n tam-dba-<ngày>`.
2. Đăng nhập bằng tài khoản thuộc nhóm DBA (Entra Admin):  
   `sqlcmd -S tcp:<sqlServerFqdn>,1433 -d sqldb-hotelhr-prod --authentication-method ActiveDirectoryInteractive -I`
3. Điền tên thật vào `infra/sql/cap-quyen.sql`: `<webAppName>` và `gh-hotelhr-deploy-prod`. Chạy script, đọc kết quả của câu SELECT kiểm tra ở cuối.
4. **Xóa rule firewall tạm** ngay sau khi xong.

**Đạt khi:** câu SELECT trả về 5 dòng: MI App Service có reader + writer; `gh-hotelhr-deploy-prod` có ddladmin + reader + writer. `az sql server firewall-rule list` chỉ còn `AllowAllWindowsAzureIps`.

### S7. GitHub Environment `production`
```bash
R=thang8x/quanlynhansukhachsan
# Tạo environment + người duyệt + chỉ cho nhánh main (ID người duyệt lấy bằng: gh api users/<login> --jq .id)
gh api -X PUT repos/$R/environments/production --input - <<'EOF'
{ "reviewers": [ { "type": "User", "id": <github-user-id> } ],
  "prevent_self_review": false,
  "deployment_branch_policy": { "protected_branches": false, "custom_branch_policies": true } }
EOF
gh api -X POST repos/$R/environments/production/deployment-branch-policies -f name=main -f type=branch

for kv in "AZURE_CLIENT_ID=<APP_ID>" "AZURE_TENANT_ID=<tenant>" "AZURE_SUBSCRIPTION_ID=<sub>" \
          "AZURE_RESOURCE_GROUP=rg-hotelhr-prod-sea" "AZURE_WEBAPP_NAME=<webAppName>" \
          "AZURE_SQL_SERVER=<sqlServerName>" "AZURE_SQL_DATABASE=sqldb-hotelhr-prod" \
          "SWA_URL=https://<swaHostName>" "API_HEALTH_URL=<theo kết luận S8>" \
          "VITE_TEN_KHACH_SAN=<tên khách sạn>"; do
  gh variable set "${kv%%=*}" --env production --repo $R --body "${kv#*=}"
done

# Secret duy nhất: deployment token của SWA. Đưa thẳng qua pipe, không in ra màn hình.
az staticwebapp secrets list -n <swaName> -g rg-hotelhr-prod-sea --query properties.apiKey -o tsv \
  | gh secret set AZURE_STATIC_WEB_APPS_API_TOKEN --env production --repo $R
```
- `VITE_TEN_KHACH_SAN` chưa có giá trị chính thức thì để tạm `Hotel HR` và cập nhật trước Phase 5.
- `ci.yml` chạy cho push lên `main`/`develop` và mọi PR, không phụ thuộc Environment.
- **Phương án dự phòng (Q3)** nếu lệnh PUT báo lỗi không hỗ trợ `reviewers` (repo private, gói Free): tạo Environment không có reviewers, ghi nhận vào báo cáo. Trước Phase 5 tôi sẽ sửa `deploy-prod.yml` để bỏ trigger `push` (chỉ còn `workflow_dispatch`), lúc đó việc bấm chạy workflow chính là bước duyệt phát hành. Thay đổi này sẽ được trình duyệt riêng.

**Đạt khi:** Settings → Environments → `production` có reviewers, chỉ nhánh `main`, đủ 10 vars và 1 secret.

### S8. Spike P3-R1: header `Authorization` qua SWA Linked Backend
Mục tiêu: xác định JWT của client có tới được API khi đi qua `https://<swa>/api/*` hay không, để chốt giữ **Cách A** hay chuyển **Cách B**. Đây là bước duy nhất của Phase 4 đưa code lên App Service. Bản đưa lên là bản tạm, DB vẫn rỗng, và **cần người dùng cho phép riêng (Q5)**.

1. Tạm đặt `Seed__ChayKhiKhoiDong=false`, vì DB chưa có schema; nếu để `true` app sẽ dừng ở lúc khởi động.
2. Publish cục bộ từ `develop` rồi deploy thủ công (PowerShell, tại thư mục gốc repo; `out/` và `api.zip` để ngoài Git hoặc xóa sau khi dùng):
   ```powershell
   az webapp config appsettings set -g rg-hotelhr-prod-sea -n <webAppName> --settings Seed__ChayKhiKhoiDong=false
   dotnet publish backend/src/HotelHR.Api -c Release -o out/api
   Compress-Archive -Path out/api/* -DestinationPath api.zip -Force
   az webapp deploy -g rg-hotelhr-prod-sea -n <webAppName> --src-path api.zip --type zip
   Remove-Item -Recurse -Force out, api.zip
   ```
3. Gọi một endpoint bắt buộc xác thực, dùng token giả:
   ```bash
   curl -si https://<swaHostName>/api/tep/tai-lieu/1 -H "Authorization: Bearer abc.def.ghi" | grep -i www-authenticate
   curl -si https://<swaHostName>/api/tep/tai-lieu/1                                       | grep -i www-authenticate
   curl -si https://<webAppHostName>/health/live      # truy cập trực tiếp App Service có bị chặn sau khi liên kết SWA?
   ```

| Kết quả quan sát | Kết luận |
|---|---|
| Có token giả → `WWW-Authenticate: Bearer error="invalid_token"`; không token → `WWW-Authenticate: Bearer` | Header **tới được API** → giữ Cách A |
| Cả hai trường hợp chỉ trả `WWW-Authenticate: Bearer` (không có `error=`), hoặc SWA trả 401 kèm trang của SWA | Header **bị SWA ghi đè/chặn** → chuyển Cách B (cần duyệt): bỏ liên kết, bật CORS `Cors__Origins__0`, build với `VITE_GRAPHQL_URL=https://<app>/graphql`, `VITE_API_PREFIX=https://<app>` |
| Gọi trực tiếp `<webAppHostName>/health/live` → 200 | `API_HEALTH_URL=https://<webAppHostName>/health` |
| Gọi trực tiếp bị 401/403 (SWA giới hạn truy cập backend) | `API_HEALTH_URL=https://<swaHostName>/api/health` |

4. Trả `Seed__ChayKhiKhoiDong=true` lại cho lần deploy thật ở Phase 5. Bản API tạm vẫn để trên App Service; workflow ở Phase 5 sẽ ghi đè.

### S9. Kiểm tra tổng và báo cáo
| Kiểm tra | Lệnh / nơi xem | Kỳ vọng |
|---|---|---|
| Web App | `az webapp show --query "{https:httpsOnly,tls:siteConfig.minTlsVersion,alwaysOn:siteConfig.alwaysOn,ftps:siteConfig.ftpsState}"` | `true`, `1.2`, `true`, `Disabled` |
| Managed Identity | `az webapp identity show` | Có `principalId` |
| SQL Entra-only | `az sql server ad-only-auth get` | `azureAdOnlyAuthentication: true` |
| Firewall SQL | `az sql server firewall-rule list` | Chỉ `AllowAllWindowsAzureIps` |
| Key Vault | `az keyvault show --query properties.enableRbacAuthorization` | `true`; 2 secret tồn tại |
| SWA | `az staticwebapp show --query sku.name` | `Standard`, có linked backend |
| Log | App Insights nhận được dữ liệu của Web App | Có request/trace |
| OIDC & Environment | S5, S7 | Như tiêu chí đạt |
| Spike | S8 | Có kết luận A/B |

Kết quả ghi vào `docs/deployment/PHASE-04-REPORT.md`: output Bicep, tên resource, kết luận S8, các sai lệch nếu có. **Không ghi** secret, token hay mật khẩu vào báo cáo.

---

## 5. Bảo mật trong Phase 4

- Người thực hiện dùng tài khoản có MFA. Role Owner chỉ dùng trong thời gian làm Phase 4 (nên dùng PIM nếu tenant có).
- Không có client secret dài hạn: GitHub dùng OIDC; App Service dùng Managed Identity. Secret duy nhất trên GitHub là token SWA, phạm vi Environment.
- Secret Key Vault không đi qua file, không vào lịch sử shell (`read -s`, sinh trực tiếp bằng `openssl`).
- Các rule firewall tạm (`tam-dba-*`, `gh-*`) phải được xóa ngay sau khi dùng.
- `Seed-AdminMatKhau` bị vô hiệu sau khi admin đổi mật khẩu ở Phase 5.

## 6. Chi phí phát sinh từ Phase 4

Phí bắt đầu tính ngay khi S3 xong, dù chưa go-live: App Service B1 (24/7), SWA Standard, Azure SQL S0/Basic. Key Vault và Log Analytics gần như không đáng kể. Có thể để `sqlSku=Basic` đến khi go-live rồi nâng lên. Xem Azure Pricing Calculator (Southeast Asia).

## 7. Hoàn tác

| Tình huống | Cách làm |
|---|---|
| Sai tham số Bicep | Sửa param → `what-if` → `create` lại (Bicep idempotent) |
| Gán nhầm role | `az role assignment delete` đúng assignment |
| Muốn bỏ toàn bộ | `az group delete -n rg-hotelhr-prod-sea`: **thao tác phá hủy, chỉ chạy khi người dùng yêu cầu rõ ràng**. Key Vault vẫn bị giữ tên 90 ngày |
| Spike S8 kết luận Cách B | Không xóa gì; điều chỉnh cấu hình theo kế hoạch Cách B sau khi được duyệt |

## 8. Tiêu chí hoàn thành (Definition of Done)

- [ ] S0–S9 đạt; `PHASE-04-REPORT.md` đã lập.
- [ ] Không secret nào trong repo; `main.prod.bicepparam` đã điền (giá trị không nhạy cảm), người dùng tự commit.
- [ ] Có kết luận S8 (Cách A hoặc B) và `API_HEALTH_URL` đã đặt đúng.
- [ ] Người dùng tạo nhánh `main` từ `develop` + branch protection **sau khi** S7 xong. Nếu tạo trước, push lên `main` sẽ kích hoạt workflow khi Environment chưa đủ biến; workflow vẫn dừng ở cổng duyệt nhưng sẽ báo lỗi.
- [ ] Người dùng duyệt G5 cho Phase 4 → sang **Phase 5** (dry-run `schema.sql`, deploy, smoke, go-live).

## 9. Cần xác nhận trước khi thực hiện

1. **Ai chạy các lệnh Phase 4?** Khuyến nghị: **bạn tự chạy** theo tài liệu này, vì các bước tạo resource tính phí, cấp quyền Entra/Azure và tạo secret đều là thao tác nhạy cảm. Phương án khác: bạn đăng nhập `az`/`gh` trên máy này và cho phép tôi chạy từng bước. Khi đó tôi dừng chờ xác nhận ở S3 (sau `what-if`), S5 và S8.
2. **Subscription, tenant, nhóm DBA và `suffix`** đã sẵn sàng chưa (T1–T3, §3)?
3. **Repo public hay private?** Nếu private trên gói Free, Environment không có Required reviewers. Khi đó cần nâng gói hoặc dùng phương án thay thế (workflow `deploy` chỉ chạy bằng `workflow_dispatch`, giới hạn người có quyền chạy).
4. **Tier SQL lúc chưa go-live:** `Basic` (rẻ hơn, nâng lên S0 trước Phase 5) hay `S0` ngay?
5. **Cho phép spike S8** (deploy tạm bản API lên App Service với DB rỗng, `Seed__ChayKhiKhoiDong=false`)?
