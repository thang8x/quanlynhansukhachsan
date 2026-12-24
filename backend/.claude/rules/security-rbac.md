# Bảo mật, JWT & phân quyền (RBAC) – Backend

## Xác thực
- ASP.NET Identity + JWT Bearer. Claim chính: `sub`, `name`, `ho_ten`, `role`, và claim quyền đã mã hóa (`TenClaim.Quyen`).
- Khóa ký, chuỗi kết nối, mật khẩu seed chỉ đọc từ cấu hình/biến môi trường – không viết vào code hay commit.

## Phân quyền
- Mã quyền khai báo tập trung ở `Domain/Common/DanhSachQuyen.cs` (VD `TO_CHUC.QUAN_LY`, `TUYEN_DUNG.DUYET`).
  Quyền mới ⇒ thêm vào đây (FE dùng cùng mã trong `config/menu.ts`, `coQuyen`).
- Resolver gắn `[Authorize(Policy = DanhSachQuyen.Xxx)]`; policy được sinh động bởi `Api/Auth/QuyenPolicyProvider`.
  Chỉ dùng `Roles` khi thật sự là quyền theo vai trò hệ thống, không thay cho mã quyền nghiệp vụ.
- **Phạm vi dữ liệu** (cá nhân / bộ phận / toàn bộ): service đọc `ICurrentUser.PhamVi(maQuyen)` / `CoQuyen(...)`
  và lọc dữ liệu tương ứng. Attribute chỉ chặn truy cập; lọc theo phạm vi là trách nhiệm của service.
- Trường nhạy cảm (lương, khung lương…) trả giá trị trung tính hoặc ẩn khi thiếu quyền xem
  (tham khảo `CapBacService`: chỉ trả lương khi có quyền).

## Dữ liệu trả về
- Không trả hash mật khẩu, token, chi tiết exception, đường dẫn file nội bộ.
- File tải về kiểm tra quyền trên từng bản ghi trước khi trả nội dung.
