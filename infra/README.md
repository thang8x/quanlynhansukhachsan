# infra – Hạ tầng Azure dưới dạng mã (Bicep)

Thiết kế: [docs/deployment/PHASE-02-AZURE-ARCHITECTURE.md](../docs/deployment/PHASE-02-AZURE-ARCHITECTURE.md).
Triển khai thật thuộc **Phase 4** – chỉ chạy khi người dùng phê duyệt.

| File | Nội dung |
|---|---|
| `main.bicep` | Log Analytics, App Insights, App Service Plan Linux + Web App .NET 10 (MI, Always On, HTTPS only, Health Check `/health/live`), Azure SQL Entra-only, Key Vault (RBAC), SWA Standard + Linked Backend |
| `main.prod.bicepparam` | Tham số Production (không secret) – điền `<...>` trước khi chạy |
| `role-sql-firewall-operator.json` | Custom role tối thiểu cho GitHub Actions mở/đóng firewall SQL tạm |
| `sql/cap-quyen.sql` | Tạo user Entra cho MI App Service (đọc/ghi) và identity GitHub Actions (DDL) |

## Thứ tự Phase 4 (tham khảo)

```bash
# 0. Kiểm tra cú pháp
az bicep build --file infra/main.bicep

# 1. Resource group
az group create -n rg-hotelhr-prod-sea -l southeastasia

# 2. Xem trước thay đổi rồi mới triển khai
az deployment group what-if  -g rg-hotelhr-prod-sea -p infra/main.prod.bicepparam
az deployment group create   -g rg-hotelhr-prod-sea -p infra/main.prod.bicepparam

# 3. Secret – nhập giá trị tại prompt, KHÔNG ghi vào file / lịch sử shell
#    Jwt-SigningKey: chuỗi ngẫu nhiên >= 32 ký tự. Người chạy cần role "Key Vault Secrets Officer".
read -rs JWT && az keyvault secret set --vault-name <kv> -n Jwt-SigningKey --value "$JWT" --output none; unset JWT
read -rs PW  && az keyvault secret set --vault-name <kv> -n Seed-AdminMatKhau --value "$PW" --output none; unset PW

# 4. Cấp quyền SQL: Entra Admin chạy sql/cap-quyen.sql trên sqldb-hotelhr-prod

# 5. GitHub: App Registration + Federated Credential
#    subject = repo:thang8x/quanlynhansukhachsan:environment:production
#    Environment "production": Required reviewers + vars (bảng dưới) + secret AZURE_STATIC_WEB_APPS_API_TOKEN
```

## Biến GitHub Environment `production`

| Tên | Loại | Ví dụ / nguồn |
|---|---|---|
| `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID` | var | App Registration OIDC |
| `AZURE_RESOURCE_GROUP` | var | `rg-hotelhr-prod-sea` |
| `AZURE_WEBAPP_NAME` | var | output `webAppName` |
| `AZURE_SQL_SERVER` | var | output `sqlServerName` (không kèm `.database.windows.net`) |
| `AZURE_SQL_DATABASE` | var | `sqldb-hotelhr-prod` |
| `API_HEALTH_URL` | var | `https://<swaHostName>/api/health` (nếu App Service chặn truy cập trực tiếp sau khi liên kết SWA) |
| `SWA_URL` | var | `https://<swaHostName>` hoặc custom domain |
| `VITE_TEN_KHACH_SAN` | var | Tên khách sạn chính thức |
| `AZURE_STATIC_WEB_APPS_API_TOKEN` | **secret** | Deployment token của SWA |

Identity GitHub Actions cần custom role **HotelHR SQL Firewall Operator** (`role-sql-firewall-operator.json`) trên SQL server
để mở/đóng firewall tạm, và **Website Contributor** trên Web App để deploy (lệnh ở Phase 4 – S5).

## Lưu ý
- Không bật `Seed:TuDongMigrate`, không chạy `database/seed/*.sql` trên Production.
- Sau khi admin đăng nhập lần đầu và đổi mật khẩu: đặt `seedChayKhiKhoiDong = false` (hoặc app setting
  `Seed__ChayKhiKhoiDong=false`) và vô hiệu secret `Seed-AdminMatKhau`.
- Backup thư mục tệp `/home/site/App_Data/tep` theo Runbook (`docs/deployment/RUNBOOK-PROD.md`).
