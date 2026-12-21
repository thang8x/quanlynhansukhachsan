# /database

| File | Nội dung |
|---|---|
| `init_schema.sql` | Script **tạo mới** toàn bộ bảng và dữ liệu gốc (mọi migration) – chạy trên DB trống |
| `schema.sql` | Script **idempotent** sinh từ toàn bộ migration EF Core – chạy lại nhiều lần an toàn; luôn cập nhật sau mỗi migration |
| `seed/*.sql` | Dữ liệu khởi tạo bổ sung (nếu có), chạy theo thứ tự số, idempotent |

Thiết kế chi tiết: [docs/THIET_KE_CSDL.md](../docs/THIET_KE_CSDL.md).

**Dữ liệu gốc nằm sẵn trong migration** (EF `HasData`), nên cả hai script đều có:
- 6 vai trò hệ thống với Id cố định 1–6.
- 48 quyền và ma trận vai trò ↔ quyền mặc định (PRD §2; 129 dòng – gồm tuyển dụng 45–48).
- 10 loại danh mục dùng chung: dân tộc, tôn giáo, quốc tịch, trình độ học vấn, quan hệ gia đình, ngân hàng, lý do nghỉ việc, nguồn tuyển dụng, lý do không tuyển, tiêu chí phỏng vấn.
- View `vw_TienDoTuyenDung` (báo cáo tuyển dụng – tạo trong migration `ThemTuyenDung`, bọc `EXEC`).
- 5 chức vụ quản lý mẫu: Tổng quản lý, Trưởng bộ phận, Phó bộ phận, Trưởng ca, Giám sát.

Tài khoản `admin` **không** seed bằng SQL vì cần băm mật khẩu. Ứng dụng tự tạo tài khoản này từ cấu hình `Seed:AdminMatKhau` khi khởi động.

Sinh lại script (chạy trong `/backend`):

```bash
dotnet ef migrations script --idempotent -p src/HotelHR.Infrastructure -s src/HotelHR.Api -o ../database/schema.sql
dotnet ef migrations script -p src/HotelHR.Infrastructure -s src/HotelHR.Api -o ../database/init_schema.sql
```

Dựng DB thủ công (không qua EF):

```bash
sqlcmd -S .\SQLEXPRESS -E -C -I -Q "IF DB_ID('HotelHR_Dev') IS NULL CREATE DATABASE HotelHR_Dev"
sqlcmd -S .\SQLEXPRESS -E -C -I -d HotelHR_Dev -i schema.sql
```
