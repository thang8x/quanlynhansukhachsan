# Runbook vận hành Production – HRMS trên Azure

> **Trạng thái:** Draft (Phase 3). Hoàn thiện số liệu thật (tên resource, URL) sau Phase 4; diễn tập ở Phase 5.  
> **Kiến trúc:** [PHASE-02-AZURE-ARCHITECTURE.md](./PHASE-02-AZURE-ARCHITECTURE.md) · **Hạ tầng:** [`infra/`](../../infra/README.md) · **Workflow:** `.github/workflows/deploy-prod.yml`

---

## 1. Phát hành bản mới

1. Trên máy dev: `dotnet test`, `npm run build`, `npm test`, `npm run e2e` (E2E chưa có trong CI) đều đạt.
2. Tạo PR `develop` → `main`; chờ `CI / backend` và `CI / frontend` xanh; review rồi merge.
3. Workflow **Deploy Production** tự chạy job `build`; job `deploy` dừng chờ duyệt ở Environment `production`.
4. Người duyệt kiểm tra: commit, thay đổi `database/schema.sql` (migration mới có phá dữ liệu không?), rồi **Approve**.
5. Job `deploy` lần lượt: schema DB → API → smoke `/health` → SPA → smoke `/`, deep link, `/api/health`.
6. Sau khi xanh, kiểm tra tay 5 phút: đăng nhập, mở 1 màn hình mỗi phân hệ chính, tải 1 tệp (ảnh đại diện / tài liệu).

> Migration có thao tác xóa/đổi cột (`DROP`, `ALTER COLUMN` thu hẹp) **không** được duyệt qua luồng thường: lập kế hoạch chuyển dữ liệu riêng và sao lưu trước (§4).

## 2. Lần triển khai đầu tiên

1. Phase 4 hoàn tất: resource, secret Key Vault, quyền SQL (`infra/sql/cap-quyen.sql`), OIDC, Environment.
2. Chạy workflow (`workflow_dispatch`). `schema.sql` tạo toàn bộ 21 migration + 3 view; app khởi động seed vai trò/quyền và tài khoản `admin` (vì `Seed__ChayKhiKhoiDong=true`).
3. Đăng nhập `admin` bằng mật khẩu trong secret `Seed-AdminMatKhau` → hệ thống bắt đổi mật khẩu → đổi ngay.
4. Đặt `Seed__ChayKhiKhoiDong=false`, vô hiệu secret `Seed-AdminMatKhau` (`az keyvault secret set-attributes --enabled false`).
5. Nhập dữ liệu nền thật (đơn vị, bộ phận, nhân viên…) qua giao diện. **Không** chạy `database/seed/*.sql`.

## 3. Rollback

| Thành phần | Cách làm |
|---|---|
| API / SPA | Chạy lại `Deploy Production` bằng `workflow_dispatch` trên commit trước đó (hoặc revert commit trên `main`) |
| Database | `schema.sql` chỉ đi tiến. Migration mới thường chỉ thêm (bản cũ của API vẫn chạy được). Nếu dữ liệu hỏng: **Point-in-time restore** Azure SQL sang DB mới → kiểm tra → đổi `ConnectionStrings__HotelHR` |
| Tệp người dùng | Khôi phục từ bản sao lưu `/home/site/App_Data/tep` (§4) |

## 4. Sao lưu

- **Azure SQL:** PITR mặc định (Basic 7 ngày, S0 tối đa 35 ngày – chỉnh `retentionDays`). Trước migration rủi ro: `az sql db copy` thành bản sao có ngày.
- **Tệp `/home/site/App_Data/tep`:** không tự geo-replicate. Đợt đầu: tải định kỳ qua Kudu/SCM bằng tài khoản Entra (zip thư mục) và lưu ở Storage riêng; khi lên S1 dùng App Service Backup. Lộ trình dài hạn: chuyển sang Azure Blob Storage (Phase 1 §10).

## 5. Giám sát & cảnh báo (cấu hình ở Phase 5)

| Tín hiệu | Ngưỡng gợi ý | Nguồn |
|---|---|---|
| Health Check `/health/live` lỗi | 2 lần liên tiếp | App Service Health Check |
| `/health` (có DB) Unhealthy | 5 phút | Availability test App Insights |
| HTTP 5xx | > 5 / 5 phút | App Service metrics |
| DTU SQL | > 80% trong 15 phút | Azure SQL metrics |
| Job nền hằng ngày (00:15–01:15 GMT+7) | Không có log "hoàn tất" trong ngày | Log Analytics (Serilog Console → App Service logs) |

## 6. Sự cố thường gặp

| Triệu chứng | Nguyên nhân hay gặp | Xử lý |
|---|---|---|
| App không khởi động, log `InvalidOperationException` về vai trò hệ thống | Chưa chạy `schema.sql` trước khi deploy API | Chạy lại job (bước schema chạy trước) |
| `/health` Unhealthy, `/health/live` OK | SQL tạm nghẽn / firewall / quyền MI | Kiểm tra Azure SQL, user `FROM EXTERNAL PROVIDER`, rule *Allow Azure services* |
| App setting hiện `@Microsoft.KeyVault(...)` không phân giải | MI thiếu role `Key Vault Secrets User` hoặc secret bị tắt | Gán role / bật secret; restart Web App |
| Đăng nhập được nhưng mọi API trả 401 qua SWA | SWA ghi đè header `Authorization` (rủi ro P3-R1) | Xem Phase 3 §8 – chuyển Cách B bằng biến build |
| Tải lại trang con bị 404 | `staticwebapp.config.json` thiếu trong `dist` | Kiểm tra bước `test -f dist/staticwebapp.config.json` |

## 7. Bảo mật định kỳ

- Xoay `Jwt-SigningKey` khi nghi lộ (mọi phiên phải đăng nhập lại): đặt version secret mới → restart Web App.
- Rà Required reviewers của Environment `production` và quyền identity GitHub mỗi quý.
- Không bao giờ mở firewall SQL `0.0.0.0–255.255.255.255`; rule tạm `gh-<run_id>` phải bị xóa sau mỗi lần chạy.
