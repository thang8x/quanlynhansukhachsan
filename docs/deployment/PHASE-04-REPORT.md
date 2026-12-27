# HRMS Azure Deployment — Phase 4: Báo cáo thực hiện

> **Kịch bản:** [PHASE-04-AZURE-PROVISIONING.md](./PHASE-04-AZURE-PROVISIONING.md) · **Người thực hiện:** người dùng (tự chạy lệnh)  
> **Ngày thực hiện:** `<...>` · **Trạng thái:** Đang thực hiện
>
> ⚠️ **Không** ghi secret, token, mật khẩu, deployment token hay connection string có mật khẩu vào file này.

## 1. Điều kiện tiên quyết

| # | Kết quả | Ghi chú |
|---|---|---|
| T1 Quyền subscription | ☐ | |
| T2 Quyền tạo App Registration | ☐ | |
| T3 Nhóm DBA | ☐ | Tên: `<...>` |
| T4 `az` / `bicep` / `gh` / `sqlcmd` | ☐ | Phiên bản: `<...>` |
| T5 Repo public/private + gói | ☐ | Required reviewers khả dụng? `<Có/Không>` |
| T6 Phase 3 đã commit, CI xanh | ☐ | Commit: `<...>` |

## 2. Từng bước

| Bước | Đạt? | Bằng chứng / ghi chú |
|---|---|---|
| S0 Provider registered | ☐ | |
| S1 `bicep build`/`lint`, `actionlint` | ☐ | Cảnh báo: `<...>` |
| S2 Resource Group | ☐ | |
| S3 `what-if` đã xem → `create` Succeeded | ☐ | Tên deployment: `<...>` |
| S4 2 secret + reference resolved | ☐ | |
| S5 App Registration OIDC + 2 role | ☐ | `AZURE_CLIENT_ID`: `<...>` |
| S6 User SQL (5 dòng) + firewall tạm đã xóa | ☐ | |
| S7 Environment `production` (reviewers, `main`, 10 vars, 1 secret) | ☐ | Phương án dự phòng? `<Có/Không>` |
| S8 Spike header `Authorization` | ☐ | Xem §4 |
| S9 Kiểm tra tổng | ☐ | |

## 3. Output Bicep (S3)

| Output | Giá trị |
|---|---|
| `webAppName` | |
| `webAppHostName` | |
| `sqlServerName` / `sqlServerFqdn` | |
| `sqlDatabaseName` | |
| `keyVaultName` | |
| `swaName` / `swaHostName` | |

## 4. Kết luận spike S8

| Lệnh | Header `WWW-Authenticate` / mã HTTP quan sát |
|---|---|
| SWA `/api/tep/tai-lieu/1` + token giả | |
| SWA `/api/tep/tai-lieu/1` không token | |
| Trực tiếp `<webAppHostName>/health/live` | |

**Kết luận:** ☐ Giữ Cách A · ☐ Chuyển Cách B (cần duyệt) · `API_HEALTH_URL` = `<...>`

## 5. Sai lệch so với kịch bản / vấn đề phát sinh

| # | Mô tả | Xử lý |
|---|---|---|
| | | |
