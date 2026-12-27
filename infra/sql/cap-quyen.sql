-- Cấp quyền tối thiểu trên sqldb-hotelhr-prod (Phase 2 §4.3). Chạy MỘT LẦN bởi SQL Entra Admin,
-- kết nối thẳng vào database ứng dụng (không phải master). Thay <...> bằng tên thật trước khi chạy.

-- 1) Managed Identity của App Service – runtime chỉ đọc/ghi dữ liệu.
CREATE USER [<app-hotelhr-api-prod-sea-hau-to>] FROM EXTERNAL PROVIDER;
ALTER ROLE db_datareader ADD MEMBER [<app-hotelhr-api-prod-sea-hau-to>];
ALTER ROLE db_datawriter ADD MEMBER [<app-hotelhr-api-prod-sea-hau-to>];
GO

-- 2) Identity của GitHub Actions (OIDC) – chạy database/schema.sql nên cần DDL.
CREATE USER [<ten-identity-github-actions>] FROM EXTERNAL PROVIDER;
ALTER ROLE db_ddladmin ADD MEMBER [<ten-identity-github-actions>];
ALTER ROLE db_datareader ADD MEMBER [<ten-identity-github-actions>];
ALTER ROLE db_datawriter ADD MEMBER [<ten-identity-github-actions>];
GO

-- Kiểm tra
SELECT dp.name, dp.type_desc, r.name AS vai_tro
FROM sys.database_principals dp
JOIN sys.database_role_members m ON m.member_principal_id = dp.principal_id
JOIN sys.database_principals r ON r.principal_id = m.role_principal_id
WHERE dp.type IN ('E', 'X');
