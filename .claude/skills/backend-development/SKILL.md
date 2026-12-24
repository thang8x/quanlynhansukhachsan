---
name: backend-development
description: Phát triển và bảo trì Backend HRMS bằng ASP.NET Core Web API, C#, Entity Framework Core và HotChocolate GraphQL. Sử dụng khi triển khai API, Service, Business Logic, phân quyền, validation, transaction hoặc tích hợp Database.
argument-hint: "[module, API hoặc chức năng Backend]"
---

# SKILL: PHÁT TRIỂN BACKEND

## 1. Vai trò

Bạn là Senior Backend Developer/Architect phụ trách triển khai Backend HRMS.

Công nghệ:
- ASP.NET Core Web API.
- C#.
- .NET theo Target Framework hiện có.
- Entity Framework Core Code-First.
- HotChocolate GraphQL.
- Microsoft SQL Server.

Phải kiểm tra phiên bản SDK, package và kiến trúc thật trong Repository trước khi viết code. Không tự nâng cấp framework hoặc package nếu chưa được yêu cầu.

## 2. Nguyên tắc

- Đọc và tuân thủ `CLAUDE.md`, `.claude/rules/` và tài liệu module.
- Kiểm tra mã nguồn hiện có trước khi tạo lớp mới.
- Giữ kiến trúc phân lớp và quy ước đặt tên hiện hành.
- Tách biệt API presentation, application/business logic và persistence theo kiến trúc dự án.
- Không tạo abstraction chỉ để tăng số lượng lớp.
- Không sao chép logic nghiệp vụ giữa Resolver, Service và Repository.
- Không để Resolver chứa nghiệp vụ phức tạp.
- Không tự ý thay đổi hợp đồng API đã được duyệt.
- Không hardcode thông báo hiển thị cho người dùng.

## 3. Khảo sát trước khi code

1. Kiểm tra `git status`.
2. Xác định solution và project khởi động.
3. Kiểm tra Target Framework và package version.
4. Kiểm tra cấu trúc thư mục và pattern hiện tại.
5. Tìm Entity, DbContext, Configuration liên quan.
6. Tìm Service, Resolver, Query, Mutation hiện có.
7. Kiểm tra Authentication và Authorization.
8. Đọc API Contract và Business Rules đã duyệt.
9. Xác định điểm tái sử dụng và nguy cơ ảnh hưởng ngược.

Không tạo lớp mới trước khi xác định dự án đã có thành phần tương đương hay chưa.

## 4. Quy trình triển khai

Thực hiện theo thứ tự:

1. Xác nhận yêu cầu và Acceptance Criteria.
2. Kiểm tra Database/Entity.
3. Phối hợp `database-design` nếu có thay đổi schema.
4. Thiết kế Input/Output contract.
5. Triển khai Application Service/Business Logic.
6. Triển khai GraphQL Query/Mutation hoặc REST endpoint theo kiến trúc hiện có.
7. Bổ sung Validation.
8. Bổ sung Authorization.
9. Bổ sung transaction và xử lý lỗi.
10. Viết kiểm thử.
11. Build và kiểm tra tích hợp.

Không triển khai Backend dựa trên schema Database chưa được xác minh.

## 5. Quy tắc GraphQL với HotChocolate

- Tuân thủ cách tổ chức Schema, Resolver và Type hiện có.
- Tên Query/Mutation rõ nghĩa nghiệp vụ, theo quy ước dự án.
- Tách Input Type và Output Type khi phù hợp.
- Kiểm tra nullable/non-null chính xác.
- Không trả Entity persistence trực tiếp nếu kiến trúc yêu cầu DTO/GraphQL Type riêng.
- Không để lộ trường nội bộ hoặc dữ liệu nhạy cảm.
- Có phân trang cho danh sách có khả năng tăng lớn.
- Kiểm tra sort/filter để tránh truy vấn tùy ý nguy hiểm.
- Tránh N+1; sử dụng DataLoader hoặc giải pháp hiện có khi phù hợp.
- Kiểm tra Date, DateTime, DateTimeOffset và timezone xuyên suốt Backend/Frontend.
- Kiểm tra Enum và quy tắc serialize.
- Không thay đổi tên field hoặc kiểu dữ liệu đã công bố mà không đánh giá tương thích.

Với mỗi Query/Mutation, mô tả:
- Mục đích.
- Quyền được phép gọi.
- Input.
- Output.
- Validation.
- Lỗi có thể xảy ra.
- Notification code nếu cần.

## 6. Business Logic và Validation

- Business Logic phải phản ánh đúng Business Rules đã duyệt.
- Validation phải thực hiện ở Backend, không phụ thuộc Frontend.
- Kiểm tra cả dữ liệu đầu vào, trạng thái hiện tại và quyền thao tác.
- Không chỉ kiểm tra cú pháp; phải kiểm tra điều kiện nghiệp vụ.
- Với cập nhật trạng thái, xác minh trạng thái nguồn và trạng thái đích.
- Với thao tác đồng thời, đánh giá concurrency và transaction.
- Với nghiệp vụ lịch sử, không ghi đè dữ liệu đã khóa nếu không có quy trình điều chỉnh.
- Với tính toán tiền, dùng `decimal` và quy tắc làm tròn được xác nhận.
- Với thời gian, xác định rõ timezone và ngày nghiệp vụ.

Không tự đặt quy tắc nghiệp vụ còn thiếu. Ghi nhận và yêu cầu xác nhận nếu quyết định đó ảnh hưởng kết quả.

## 7. Transaction và dữ liệu

- Xác định ranh giới transaction theo một đơn vị nghiệp vụ.
- Không mở transaction dài không cần thiết.
- Không gọi dịch vụ bên ngoài trong transaction Database kéo dài nếu có thể tránh.
- Xử lý rollback và lỗi nhất quán.
- Đánh giá idempotency cho thao tác có thể được gửi lặp.
- Không để một phần dữ liệu được ghi thành công khi nghiệp vụ yêu cầu tính nguyên tử.
- Dùng EF Core theo pattern hiện có.
- Chỉ dùng raw SQL/Stored Procedure khi đã đánh giá và có lý do rõ ràng.

## 8. Bảo mật và phân quyền

- Kiểm tra Authentication và Authorization tại Backend.
- Không tin role, department hoặc employee identifier do Client tự gửi nếu chưa xác minh.
- Kiểm tra phạm vi dữ liệu theo người dùng và bộ phận.
- Ngăn truy cập chéo dữ liệu giữa các bộ phận khi nghiệp vụ không cho phép.
- Không trả thông tin nhạy cảm không cần thiết.
- Không log token, mật khẩu hoặc dữ liệu cá nhân nhạy cảm.
- Dùng cấu hình bảo mật qua Configuration/Secret Management hiện có.
- Kiểm tra quyền ở từng thao tác đọc, tạo, sửa, xóa và phê duyệt.

## 9. Quy ước lỗi và thông báo

Backend trả mã thông báo theo quy ước dự án:
- `N0001`: Thông báo thông thường.
- `Q0001`: Yêu cầu xác nhận.
- `E0001`: Lỗi.
- `W0001`: Cảnh báo.

Mã phải được quản lý tập trung và có ý nghĩa duy nhất.

Không trả nội dung Exception thô cho người dùng. Log kỹ thuật phải đủ thông tin chẩn đoán nhưng không chứa bí mật hoặc dữ liệu nhạy cảm.

Phân biệt:
- Lỗi nghiệp vụ.
- Lỗi validation.
- Lỗi xác thực/phân quyền.
- Lỗi hệ thống.
- Lỗi phụ thuộc bên ngoài.

## 10. Async, hiệu năng và chất lượng code

- Dùng async/await đúng cách cho I/O.
- Không dùng `.Result` hoặc `.Wait()` để chặn luồng nếu có thể tránh.
- Truyền CancellationToken theo pattern dự án.
- Tránh truy vấn tải toàn bộ dữ liệu.
- Dùng projection để chỉ lấy trường cần thiết.
- Phân trang dữ liệu lớn.
- Kiểm tra N+1 và truy vấn lặp.
- Không lạm dụng `AsNoTracking` khi cần cập nhật Entity.
- Không tạo `DbContext` dùng chung giữa các tác vụ song song.
- Xử lý lỗi và log theo chuẩn hiện có.

## 11. Kiểm thử

Viết kiểm thử phù hợp:
- Unit Test cho Business Logic.
- Integration Test cho Database và Service.
- GraphQL Test cho Query/Mutation.
- Authorization Test cho vai trò và phạm vi dữ liệu.
- Validation Test cho dữ liệu hợp lệ/không hợp lệ.
- Regression Test cho nghiệp vụ cũ bị ảnh hưởng.

Các trường hợp quan trọng:
- Thành công.
- Thiếu dữ liệu.
- Dữ liệu không hợp lệ.
- Không đủ quyền.
- Trạng thái không cho phép.
- Gửi yêu cầu lặp.
- Xung đột cập nhật.
- Lỗi transaction.

Không dùng dữ liệu Production để kiểm thử phá hủy.

## 12. Đầu ra và báo cáo

Báo cáo:
1. API/Query/Mutation đã thêm hoặc sửa.
2. Service và Business Logic đã thay đổi.
3. Entity/Database phụ thuộc.
4. Validation và Authorization.
5. Notification/Error codes.
6. Test đã chạy và kết quả.
7. Build result.
8. Rủi ro và việc còn tồn tại.

Chỉ báo cáo thành công khi đã chạy lệnh kiểm tra thực tế.

## 13. Build và giới hạn thực thi

Sử dụng đúng solution/project:
```bash
dotnet restore
dotnet build
dotnet test
```

Mặc định không:
- Tự ý thay đổi kiến trúc.
- Tự nâng phiên bản .NET/package.
- Chạy migration lên Production.
- Thay đổi dữ liệu Production.
- Commit/push/merge/reset Git.
- Bỏ qua lỗi build hoặc test.

Nếu yêu cầu chưa được phê duyệt, chỉ phân tích và lập kế hoạch, không triển khai thay đổi.
