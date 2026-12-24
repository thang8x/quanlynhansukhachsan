# Kiến trúc tầng – Backend

Hướng phụ thuộc: `Api → Application → Domain`; `Infrastructure` hiện thực interface của `Application`.
`Domain` không tham chiếu framework (EF, HotChocolate, ASP.NET).

## Trách nhiệm
- **Api (GraphQL resolver, endpoint)**: nhận input, gắn `[Authorize]`, gọi service, trả kết quả. Không chứa nghiệp vụ,
  không truy vấn `DbContext` trực tiếp ngoài DataLoader/field resolver đơn giản.
- **Application (service)**: toàn bộ nghiệp vụ, kiểm tra dữ liệu, máy trạng thái, lọc theo phạm vi người dùng.
  Dùng `IAppDbContext` (không phụ thuộc `AppDbContext` cụ thể) và `ICurrentUser` cho người dùng hiện tại.
- **Infrastructure**: cấu hình EF (`IEntityTypeConfiguration<T>`), migration, định nghĩa view/SP, Identity/JWT.

## Dùng lại tiện ích sẵn có (không viết lại)
| Việc | Dùng |
|---|---|
| Kiểm tra input (bắt buộc, độ dài…) | `Application/Common/KiemTra` – lỗi `DU_LIEU_KHONG_HOP_LE` |
| Khóa lạc quan (`rowVersion` base64) | `DongThoi` – lỗi `DU_LIEU_DA_THAY_DOI` |
| Tham số hệ thống theo ngày hiệu lực (tỷ lệ BH, giảm trừ, giờ ca chuẩn…) | `IThamSoService` |
| Sinh mã chứng từ | `MaTuSinhService` |
| Chuyển trạng thái hợp lệ | `MayTrangThaiExtensions` |
| Xử lý chuỗi tiếng Việt (bỏ dấu, chuẩn hóa) | `ChuoiTiengViet` |
| Ngày giờ địa phương / UTC | `NgayGio` |

## Entity
- Entity nghiệp vụ kế thừa `BaseEntity` ⇒ tự có audit (UTC), soft delete (`DaXoa`, global filter), `RowVersion`, `AuditLog`.
  Không tự set các trường audit, không xóa cứng bản ghi nghiệp vụ.
- Service mới đăng ký DI theo cách các service cùng phân hệ đang làm.
