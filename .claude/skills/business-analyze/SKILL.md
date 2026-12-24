# HƯỚNG DẪN PHÂN TÍCH CHI TIẾT API THEO CHỨC NĂNG

> **Mục đích tài liệu:** Quy định cách AI Agent khảo sát mã nguồn Backend, tài liệu nghiệp vụ và hợp đồng API để tạo tài liệu phân tích API đầy đủ, chính xác, có thể dùng trực tiếp cho Frontend và kiểm thử.  
> **Phạm vi áp dụng:** Toàn bộ module/chức năng trong dự án HRMS.  
> **Đối tượng thực hiện:** Claude Code, GitHub Copilot hoặc AI Agent khác được giao nhiệm vụ phân tích API.  
> **Nguyên tắc quan trọng:** Phân tích dựa trên bằng chứng từ repository và tài liệu hiện có; không tự suy diễn API, field, validation, quyền hạn hoặc flow chưa được xác nhận.

---

## 1. Mục tiêu và kết quả cần đạt

Với mỗi chức năng có một hoặc nhiều API, AI Agent phải tạo một tài liệu Markdown riêng mô tả:

1. Bối cảnh nghiệp vụ và phạm vi chức năng.
2. Danh sách đầy đủ API liên quan, phân biệt GraphQL Query, GraphQL Mutation và REST endpoint.
3. Hợp đồng request/input và response/output của từng API.
4. Quy tắc validation, nullable/non-null, kiểu dữ liệu, ngày giờ và định dạng dữ liệu.
5. Flow xử lý từ API Resolver/Controller qua Service, Repository/DbContext đến Database và các thành phần liên quan.
6. Authentication, authorization, phạm vi dữ liệu và quy tắc phân quyền.
7. Quy tắc nghiệp vụ, trạng thái, transaction, xử lý lỗi và tác động dữ liệu.
8. Hợp đồng tích hợp Frontend: tên operation, input, output, enum, notification code và lưu ý khi gọi API.
9. Các điểm chưa rõ, mâu thuẫn hoặc thiếu trong mã nguồn/tài liệu cần người dùng xác nhận.

Tài liệu phải đủ rõ để:
- Frontend Developer triển khai màn hình và gọi API mà không phải tự đoán hợp đồng.
- Backend Developer hiểu luồng xử lý và các quy tắc cần bảo toàn.
- QA xây dựng test case tích cực, tiêu cực, phân quyền và hồi quy.
- BA/HR rà soát được API có phản ánh đúng quy trình nghiệp vụ hay không.

---

## 2. Nguồn thông tin và thứ tự ưu tiên

AI Agent phải khảo sát các nguồn theo thứ tự phù hợp, không chỉ đọc tên file hoặc DTO rồi kết luận.

### 2.1. Nguồn cần kiểm tra

| Nguồn | Nội dung cần khảo sát |
|---|---|
| `CLAUDE.md` tại root | Quy tắc dự án, đặc biệt quy tắc đặt tên Query/Mutation, nullable và Date/DateTime tại quy tắc 2 |
| `.claude/rules/` | Các quy tắc Backend, Database, GraphQL, bảo mật, kiểm thử và quy trình |
| `.claude/skills/coding-conventions/` | Quy ước đặt tên, kiểu dữ liệu, validation, xử lý lỗi và chuẩn code |
| Skill `business-analysis` | Quy trình phân tích nghiệp vụ và mô hình hóa flow |
| Skill `backend-development` | Kiến trúc và quy tắc triển khai Backend |
| Skill `database-design` | Entity, mapping, quan hệ và quy tắc Database |
| Tài liệu trong `docs/` | PRD, mô tả module, flow nghiệp vụ, quyết định đã được duyệt |
| Backend source code | GraphQL Types, Query, Mutation, Resolver, Controller, Service, Repository, DbContext, Entity, DTO, Validator, Middleware, Authorization |
| Database | EF Core configuration, migration, view, stored procedure, index, constraint và script liên quan |
| Frontend source code | GraphQL documents, REST client, TypeScript types, composables/services và cách xử lý response hiện tại |
| Tests | Unit tests, integration tests, API tests và test data thể hiện hành vi thực tế |

### 2.2. Nguyên tắc ưu tiên khi có mâu thuẫn

1. Quy tắc trong `CLAUDE.md` root và `.claude/rules/` là quy định quản trị dự án; không tự ý bỏ qua.
2. Quyết định nghiệp vụ đã được người dùng/BA xác nhận là căn cứ cho nghiệp vụ.
3. Mã nguồn Backend hiện tại phản ánh hành vi đang được triển khai, nhưng không mặc nhiên chứng minh hành vi đó đúng nghiệp vụ.
4. Migration, Entity configuration và Database object giúp xác minh cấu trúc dữ liệu thực tế.
5. Frontend hiện tại giúp nhận diện hợp đồng đang được sử dụng, nhưng không được lấy cách gọi API cũ làm chuẩn nếu Backend đã thay đổi.
6. Test phản ánh hành vi được kiểm chứng trong phạm vi test; cần ghi rõ nếu test chưa bao phủ đầy đủ.
7. Khi các nguồn mâu thuẫn, phải ghi nhận mâu thuẫn và dẫn nguồn; không tự chọn một phương án rồi trình bày như sự thật.

### 2.3. Phân biệt trạng thái thông tin

Mỗi kết luận quan trọng cần được phân loại:

- **Đã xác minh:** Có bằng chứng trực tiếp từ source code, schema, migration, test hoặc tài liệu được duyệt.
- **Theo tài liệu nghiệp vụ:** Có trong tài liệu nghiệp vụ nhưng chưa xác minh được bằng source code.
- **Suy luận cần xác nhận:** Có căn cứ gián tiếp nhưng chưa đủ bằng chứng.
- **Chưa xác định:** Không tìm thấy thông tin hoặc các nguồn mâu thuẫn.

Không biến giả định thành đặc tả chính thức. Với thông tin chưa xác định, ghi `TBD` hoặc đưa vào mục câu hỏi cần xác nhận.

---

## 3. Quy tắc bắt buộc

### 3.1. Không tự tạo API

- Chỉ liệt kê API tìm thấy trong Backend hoặc được mô tả rõ trong tài liệu thiết kế đã duyệt.
- Không tự đặt tên Query, Mutation, REST route, DTO, field, enum hoặc notification code.
- Nếu nghiệp vụ cần API nhưng hiện chưa có, đưa vào mục **API còn thiếu/đề xuất**, đánh dấu là đề xuất, không đưa vào danh sách API hiện hữu.
- Phân biệt rõ API đang hoạt động, API đang phát triển, API cũ/deprecated và API chỉ có trong tài liệu.

### 3.2. Tuân thủ quy tắc đặt tên

- Quy tắc đặt tên GraphQL Query/Mutation phải tuân thủ `CLAUDE.md` root, quy tắc 2 và skill `coding-conventions`.
- Không tự tạo một bộ quy tắc đặt tên thay thế.
- Trong tài liệu phải ghi đúng tên operation, field, argument, input type, output type và enum đang có trong schema.
- Nếu tên trong source code không tuân thủ quy tắc dự án, ghi nhận là **phát hiện sai lệch**; không tự đổi tên trong tài liệu phân tích.
- REST method và route phải ghi đúng theo Controller/route attribute hoặc endpoint mapping thực tế.

### 3.3. Nullable, Non-null và kiểu dữ liệu

Với từng field/argument/property, phải ghi:
- Tên field.
- Kiểu dữ liệu Backend.
- Kiểu dữ liệu GraphQL/JSON.
- Có nullable hay không.
- Có bắt buộc khi tạo/cập nhật hay không.
- Giá trị mặc định nếu có.
- Quy tắc validation.
- Quy tắc chuyển đổi/serialize nếu có.

Không suy ra rằng một field GraphQL nullable thì nghiệp vụ luôn cho phép bỏ trống; cần phân biệt:
- Nullable của schema.
- Required của validation.
- Required theo ngữ cảnh tạo mới/cập nhật.
- Ý nghĩa của `null`, không truyền field và giá trị mặc định.

Ví dụ bảng mô tả:

| Field | GraphQL/JSON type | Nullable | Required theo nghiệp vụ | Validation | Ghi chú |
|---|---|---:|---:|---|---|
| `id` | `ID!` | Không | Có/tuỳ operation | Phải tồn tại và đúng phạm vi truy cập | Xác minh theo API |
| `ghiChu` | `String` | Có | Không | Giới hạn độ dài nếu có | `null` khác chuỗi rỗng |

### 3.4. Ngày giờ và múi giờ

Phải tuân thủ quy tắc Date/DateTime tại `CLAUDE.md` root, quy tắc 2 và `coding-conventions`.

Với mỗi trường ngày giờ, xác định:
- Kiểu dữ liệu trong Database (`date`, `datetime2`, ...).
- Kiểu .NET (`DateOnly`, `DateTime`, `DateTimeOffset`, ...).
- Scalar GraphQL hoặc JSON representation.
- Đây là ngày nghiệp vụ hay thời điểm tuyệt đối.
- Có chứa giờ/phút/giây hay không.
- Múi giờ được sử dụng và cách chuyển đổi.
- Quy tắc inclusive/exclusive ở khoảng ngày.
- Quy tắc ngày bắt đầu/kết thúc, qua ngày và qua tháng nếu có.

Không tự kết luận định dạng ngày chỉ từ tên field. Nếu chưa xác minh được timezone hoặc serializer, ghi rõ chưa xác định.

### 3.5. Không thay đổi mã nguồn khi đang phân tích

- Nhiệm vụ phân tích mặc định chỉ đọc và tạo tài liệu.
- Không sửa Backend, Frontend, Database, migration hoặc cấu hình.
- Không chạy lệnh làm thay đổi dữ liệu hoặc môi trường.
- Không tạo migration mới trong giai đoạn phân tích.
- Không commit, push, merge hoặc reset Git.
- Nếu phát hiện lỗi hoặc đề xuất cải tiến, ghi vào tài liệu; chỉ thực hiện khi người dùng yêu cầu riêng.

---

## 4. Quy trình phân tích

### Bước 1. Xác định chức năng và phạm vi

1. Xác định module, chức năng và mục tiêu nghiệp vụ.
2. Đọc tài liệu module trong `docs/`.
3. Xác định vai trò người dùng tham gia: Admin, HR Admin, trưởng bộ phận, nhân viên hoặc vai trò khác có trong dự án.
4. Xác định các thao tác nghiệp vụ: xem danh sách, xem chi tiết, tạo, cập nhật, xoá, duyệt, từ chối, import, export, thống kê...
5. Xác định trạng thái nghiệp vụ và các quy tắc chuyển trạng thái.
6. Xác định chức năng liên quan và dữ liệu phụ thuộc.

Không mặc định mọi chức năng đều có đủ CRUD. Chỉ mô tả thao tác có căn cứ.

### Bước 2. Khảo sát Backend

Tìm theo luồng thực thi, không chỉ tìm theo tên chức năng:

`GraphQL Query/Mutation hoặc REST Controller`
→ `Resolver/Controller`
→ `Application Service/Business Service`
→ `Repository/DbContext`
→ `Entity/Database View/Stored Procedure`
→ `Response/GraphQL Type`

Kiểm tra thêm:
- Middleware và exception handler.
- Validation attributes hoặc validator.
- Authentication/Authorization policy.
- Transaction và Unit of Work nếu có.
- Background worker/event/message nếu API kích hoạt.
- Logging/audit trail.
- File storage hoặc dịch vụ bên ngoài.
- Cache nếu có.

Ghi chính xác tên class, method và đường dẫn file khi có thể.

### Bước 3. Khảo sát schema và Database

- Xác minh Entity, property, mapping và migration liên quan.
- Xác minh PK, FK (nếu có), unique index, check constraint và quan hệ.
- Xác định dữ liệu được đọc/ghi.
- Xác định soft delete/hard delete.
- Xác định lịch sử thay đổi và audit.
- Xác định view, stored procedure hoặc truy vấn SQL được gọi.
- Xác định transaction boundary và nguy cơ cập nhật một phần.
- Xác định dữ liệu bị ảnh hưởng khi thao tác thành công.

Không giả định Database có FK hoặc quan hệ chỉ vì tên property; phải kiểm tra mapping/schema thực tế.

### Bước 4. Khảo sát Frontend contract

Nếu Frontend đã có:
- Tìm GraphQL document hoặc REST call tương ứng.
- Xác minh operation name, variables, fields được query và kiểu TypeScript.
- Kiểm tra cách xử lý loading, empty state, error, validation và notification.
- Kiểm tra pagination, sorting, filtering và refresh/cache.
- Kiểm tra format Date/DateTime, tiền tệ, số lượng và enum.
- Ghi nhận khác biệt giữa Frontend đang gọi và Backend đang cung cấp.

Nếu Frontend chưa triển khai, mô tả contract đề xuất chỉ khi có đủ căn cứ từ Backend; đánh dấu phần chưa có bằng chứng.

### Bước 5. Lập danh sách API

Nhóm API theo:
- GraphQL Query.
- GraphQL Mutation.
- REST GET.
- REST POST.
- REST PUT/PATCH.
- REST DELETE.
- File upload/download hoặc endpoint đặc biệt.
- API tích hợp bên ngoài (nếu có).

Mỗi API có mã định danh tài liệu nội bộ ổn định, ví dụ `API-EMP-001`. Mã này chỉ dùng để tham chiếu tài liệu, không phải tên API thực tế.

### Bước 6. Phân tích từng API

Sử dụng mẫu tại mục 7. Không bỏ qua phần không áp dụng; ghi `Không áp dụng` và giải thích ngắn gọn.

### Bước 7. Đối chiếu và kiểm tra chéo

- API trong danh sách phải có phần phân tích chi tiết.
- API được nhắc trong flow phải tồn tại trong danh sách hoặc được ghi rõ là API bên ngoài.
- Input/Output phải khớp schema hiện tại.
- Field được mô tả phải khớp kiểu và nullability.
- Flow phải khớp thứ tự xử lý trong source.
- Quyền phải có căn cứ từ policy/attribute/logic.
- Validation phải có căn cứ từ validator, service hoặc tài liệu nghiệp vụ.
- Không mô tả một API là REST nếu thực tế chỉ có GraphQL, hoặc ngược lại.
- Ghi rõ những phần chưa thể xác minh.

### Bước 8. Tạo tài liệu và báo cáo kết quả

Tạo file theo quy tắc ở mục 6. Sau khi tạo, báo cáo:
- File đã tạo.
- Các API đã phân tích.
- Những nguồn code/schema quan trọng đã khảo sát.
- Điểm chưa rõ hoặc mâu thuẫn.
- API thiếu hoặc sai lệch được phát hiện.
- Các mục cần người dùng/BA xác nhận.

---

## 5. Nội dung bắt buộc của tài liệu một chức năng

Mỗi file chức năng phải có các phần sau.

### 5.1. Thông tin tài liệu

- Module.
- Chức năng.
- Mã tài liệu.
- Phiên bản/ngày phân tích.
- Trạng thái: Draft / Reviewed / Approved.
- Người/Agent thực hiện.
- Phạm vi source code/commit hoặc phiên bản được khảo sát nếu xác định được.
- Tài liệu liên quan.

### 5.2. Tổng quan chức năng

Mô tả:
- Mục đích.
- Đối tượng sử dụng.
- Phạm vi chức năng.
- Điều kiện trước khi thực hiện.
- Dữ liệu đầu vào/đầu ra ở cấp nghiệp vụ.
- Các trạng thái chính.
- Các chức năng phụ thuộc.
- Những nội dung ngoài phạm vi.

### 5.3. Quy trình nghiệp vụ

Mô tả flow theo trình tự:
1. Người dùng thực hiện thao tác.
2. Frontend gửi request.
3. Backend xác thực và phân quyền.
4. Backend kiểm tra dữ liệu.
5. Backend thực hiện nghiệp vụ.
6. Backend đọc/ghi dữ liệu.
7. Backend trả response.
8. Frontend cập nhật giao diện/thông báo.

Chỉ mô tả bước thực sự có trong hệ thống. Có thể dùng Mermaid để biểu diễn flow nếu giúp làm rõ.

### 5.4. Danh sách API

Dùng bảng:

| Mã | Tên API thực tế | Loại | Mục đích | Quyền truy cập | Trạng thái | Vị trí source |
|---|---|---|---|---|---|---|
| API-XXX-001 | Tên chính xác từ source | GraphQL Query/Mutation hoặc REST | Mô tả ngắn | Policy/Role đã xác minh | Existing/Planned/Deprecated | `path/to/file.cs` |

Quy định:
- Không điền tên giả để làm đầy bảng.
- Nếu không tìm thấy REST API, ghi rõ `Không tìm thấy REST endpoint trong phạm vi khảo sát`.
- Nếu API chỉ có trong tài liệu thiết kế, ghi `Planned`, không ghi là API hiện hữu.
- Nếu chưa xác minh quyền, ghi `Chưa xác định`.

### 5.5. Phân tích chi tiết từng API

Mỗi API phải có cấu trúc ở mục 7.

### 5.6. Ma trận quyền và dữ liệu

| Vai trò | Thao tác | Phạm vi dữ liệu | Điều kiện | Bằng chứng |
|---|---|---|---|---|
| Vai trò thực tế | Xem/tạo/sửa/duyệt... | Toàn hệ thống/phòng ban/cá nhân... | Điều kiện đã xác minh | Policy/service/file |

Không suy đoán quyền từ tên Role. Phải kiểm tra authorization policy và logic giới hạn dữ liệu.

### 5.7. Ma trận trạng thái nghiệp vụ

| Trạng thái hiện tại | Thao tác | Trạng thái tiếp theo | Vai trò được phép | Điều kiện | API |
|---|---|---|---|---|---|

Chỉ đưa trạng thái có trong code hoặc tài liệu nghiệp vụ được duyệt.

### 5.8. Quy tắc dữ liệu và tác động

Nêu:
- Bảng/Entity được đọc.
- Bảng/Entity được thêm/sửa/xoá.
- View/SP được sử dụng.
- Dữ liệu lịch sử/audit.
- Ràng buộc duy nhất và toàn vẹn.
- Tác động dây chuyền đến module khác.
- Transaction và rollback.
- Quy tắc soft delete/hard delete.
- Khả năng chạy lặp và xử lý request trùng nếu có.

### 5.9. Hợp đồng Frontend

Tóm tắt:
- GraphQL operation/REST route.
- Variables/body/query parameters.
- Response shape.
- Enum và mapping.
- Nullability.
- Date/DateTime.
- Pagination/filter/sort.
- Notification/error handling.
- Quy tắc refresh/cache sau mutation.
- Các lưu ý khi tích hợp.

### 5.10. Điểm cần xác nhận và đề xuất

Phân loại:
- Thiếu thông tin nghiệp vụ.
- Thiếu API.
- Sai lệch giữa Frontend và Backend.
- Sai lệch giữa tài liệu và source.
- Rủi ro bảo mật/phân quyền.
- Rủi ro dữ liệu.
- Đề xuất cải tiến.

Mỗi mục cần có mức độ `Critical / High / Medium / Low`, bằng chứng, ảnh hưởng và câu hỏi/đề xuất cụ thể. Không tự sửa.

---

## 6. Quy tắc lưu trữ và đặt tên file

### 6.1. Vị trí

Lưu tại:

```text
docs/
└── module-xxx/
    └── analyze/
        ├── README.md
        ├── <ten-chuc-nang-1>-api-analysis.md
        ├── <ten-chuc-nang-2>-api-analysis.md
        └── ...
```

Ví dụ:

```text
docs/
└── module-employee/
    └── analyze/
        ├── README.md
        ├── employee-list-api-analysis.md
        ├── employee-profile-api-analysis.md
        └── employee-contract-api-analysis.md
```

`module-xxx` phải sử dụng tên module thực tế theo cấu trúc tài liệu dự án. Không tự tạo module mới nếu dự án đã có quy ước.

### 6.2. Quy tắc tên file

- Dùng chữ thường, không dấu.
- Dùng kebab-case.
- Mỗi chức năng một file.
- Hậu tố thống nhất `-api-analysis.md`.
- Không gộp nhiều chức năng độc lập vào một file.
- Nếu một chức năng có nhiều API, tất cả API của chức năng đó nằm trong cùng file.
- Chỉ tách file khi đó thực sự là các chức năng độc lập hoặc tài liệu quá lớn và người dùng/kiến trúc dự án chấp thuận.

### 6.3. README của thư mục analyze

`README.md` nên có:
- Mục lục tài liệu chức năng.
- Mô tả ngắn từng tài liệu.
- Trạng thái Draft/Reviewed/Approved.
- Liên kết tài liệu nghiệp vụ liên quan.
- Ngày cập nhật gần nhất.

---

## 7. MẪU PHÂN TÍCH CHI TIẾT MỘT API

Sao chép cấu trúc dưới đây cho từng API.

### API-XXX-001 — [Tên API thực tế]

#### 7.1. Thông tin định danh

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | API-XXX-001 |
| Tên API | Tên chính xác trong source/schema |
| Loại | GraphQL Query / GraphQL Mutation / REST |
| GraphQL operation | Tên operation nếu áp dụng |
| REST method + route | Method và route nếu áp dụng |
| Mục đích | Mô tả ngắn |
| Trạng thái | Existing / Planned / Deprecated / Unknown |
| Backend source | Đường dẫn file và class/method |
| Frontend usage | Đường dẫn file hoặc `Chưa triển khai` |
| Authorization | Policy/Role đã xác minh hoặc `Chưa xác định` |

#### 7.2. Mục đích và quy tắc nghiệp vụ

- Mục đích của API.
- Ai được phép sử dụng.
- Khi nào được gọi.
- Điều kiện trước khi gọi.
- Quy tắc nghiệp vụ liên quan.
- Những trường hợp không được phép thực hiện.
- Tác động nghiệp vụ khi thành công.

#### 7.3. Endpoint và cách gọi

**Nếu là GraphQL:**
- Endpoint GraphQL thực tế theo cấu hình dự án.
- Operation type: Query hoặc Mutation.
- Operation name.
- Field name trong schema.
- Input type và output type.
- Resolver/handler tương ứng.
- GraphQL document mẫu chỉ được viết theo schema đã xác minh.

Ví dụ minh họa cấu trúc, phải thay bằng schema thật:

```graphql
query TenOperation($input: TenInput!) {
  tenQuery(input: $input) {
    # Chỉ liệt kê field thực tế trong schema
  }
}
```

**Nếu là REST:**
- HTTP method.
- Route đầy đủ.
- Path parameters.
- Query parameters.
- Headers.
- Content-Type / Accept.
- Request body.
- Response status code.
- Controller/action tương ứng.

Ví dụ minh họa cấu trúc:

```http
GET /api/resource/{id}
Authorization: Bearer <token>
Accept: application/json
```

Không đưa token thật, secret hoặc thông tin nhạy cảm vào tài liệu.

#### 7.4. Tham số đầu vào

Lập bảng cho toàn bộ input, kể cả nested input:

| Field | Kiểu Backend | Kiểu GraphQL/JSON | Nullable | Required | Default | Validation | Ý nghĩa |
|---|---|---|---:|---:|---|---|---|
| `fieldName` | Kiểu thực tế | Kiểu thực tế | Có/Không | Có/Không | Giá trị thực tế | Rule thực tế | Mô tả |

Phải mô tả riêng:
- Path parameter.
- Query parameter.
- Header.
- GraphQL argument/variables.
- Request body.
- Nested object/list.
- Enum.
- File input nếu có.

Với mỗi validation, ghi:
- Điều kiện.
- Nơi kiểm tra: schema, Data Annotation, FluentValidation, service, database hay nơi khác.
- Nội dung lỗi/notification code nếu xác minh được.
- Kiểm tra ở Frontend có hay không; lưu ý Backend vẫn phải là nơi bảo vệ dữ liệu.

#### 7.5. Kết quả trả về

**GraphQL:**

| Field | Kiểu | Nullable | Ý nghĩa | Nguồn dữ liệu |
|---|---|---:|---|---|

Ghi rõ:
- Output type.
- Nested object.
- List.
- Enum.
- Pagination structure nếu có.
- Field có thể null.
- Field chỉ trả về khi có điều kiện nếu có.

**REST:**

| Thành phần | Kiểu/định dạng | Ý nghĩa |
|---|---|---|
| HTTP status | Status code thực tế | Kết quả xử lý |
| Response body | DTO/JSON thực tế | Dữ liệu trả về |
| Error body | Format thực tế | Thông tin lỗi |

Không tự giả định response luôn có dạng `{ success, data, message }`; phải đọc response thực tế.

#### 7.6. Flow xử lý chi tiết

Mô tả tuần tự:

1. Frontend gửi request.
2. Middleware xử lý authentication (nếu áp dụng).
3. Authorization kiểm tra quyền và phạm vi dữ liệu.
4. Resolver/Controller nhận request.
5. Input validation.
6. Service thực hiện nghiệp vụ.
7. Repository/DbContext truy vấn hoặc cập nhật dữ liệu.
8. Các quy tắc nghiệp vụ bổ sung được thực thi.
9. Transaction commit/rollback nếu có.
10. Mapping sang output DTO/GraphQL type.
11. Backend trả response.
12. Frontend xử lý kết quả.

Với từng bước, ghi tên class/method/file thực tế. Nếu không có bước nào, ghi rõ `Không áp dụng` hoặc `Chưa xác minh`.

Có thể dùng Mermaid:

```mermaid
flowchart TD
    A[Frontend] --> B[API endpoint]
    B --> C[Authentication / Authorization]
    C --> D[Validation]
    D --> E[Business Service]
    E --> F[Database]
    F --> G[Response]
    G --> A
```

Sơ đồ trên chỉ là khung minh họa; phải điều chỉnh theo flow thật.

#### 7.7. Quy tắc nghiệp vụ và điều kiện biên

Liệt kê các rule mà API phải bảo đảm:
- Điều kiện dữ liệu hợp lệ.
- Điều kiện trạng thái.
- Quy tắc ngày giờ/khoảng thời gian.
- Quy tắc trùng lặp.
- Quy tắc phạm vi phòng ban/nhân viên.
- Quy tắc duyệt.
- Quy tắc khóa dữ liệu.
- Quy tắc lịch sử.
- Quy tắc tính toán nếu có.
- Điều kiện race condition/concurrent update nếu có.

Với mỗi rule, nêu nguồn xác minh. Không áp dụng các rule HRMS chung vào API nếu chức năng đó không liên quan.

#### 7.8. Authentication và Authorization

| Nội dung | Kết quả |
|---|---|
| Có yêu cầu đăng nhập? | Có/Không/Chưa xác minh |
| Cơ chế | JWT/cơ chế thực tế |
| Policy/Role | Tên chính xác |
| Phạm vi dữ liệu | Phạm vi đã xác minh |
| Kiểm tra quyền tại | Middleware/Attribute/Resolver/Service... |
| Hành vi khi không đủ quyền | Status/error thực tế |

Phân tích riêng quyền truy cập chức năng và quyền truy cập bản ghi/dữ liệu. Không chỉ dựa vào việc ẩn nút trên Frontend.

#### 7.9. Database và tác động dữ liệu

| Entity/Table/View/SP | Thao tác | Field liên quan | Mục đích |
|---|---|---|---|
| Tên thực tế | SELECT/INSERT/UPDATE/DELETE/EXEC | Field thực tế | Mô tả |

Bổ sung:
- Transaction boundary.
- Có ghi audit/history không.
- Có ảnh hưởng dữ liệu module khác không.
- Có soft delete không.
- Có kiểm tra concurrency không.
- Có thể tạo dữ liệu trùng khi retry không.
- Cơ chế rollback khi lỗi.
- Các ràng buộc Database liên quan.

#### 7.10. Xử lý lỗi và thông báo

| Trường hợp | Điều kiện | Backend behavior | HTTP/GraphQL error | Notification code | Frontend behavior |
|---|---|---|---|---|---|
| Dữ liệu không hợp lệ | Rule thực tế | Thực tế | Thực tế | Nếu có | Hiển thị theo quy ước |
| Không có quyền | Rule thực tế | Thực tế | Thực tế | Nếu có | Thực tế |

Quy tắc notification:
- Tuân thủ quy ước mã thông báo của dự án.
- Các nhóm mã hiện được quy định: `N` thông báo thông thường, `Q` xác nhận, `E` lỗi, `W` cảnh báo; tiếp theo là 4 chữ số, ví dụ `N0001`, `Q0001`, `E0001`, `W0001`.
- Backend trả code theo cách triển khai hiện tại; Frontend map code sang nội dung theo locale tập trung.
- Không tự đặt mã mới trong tài liệu phân tích. Nếu chưa có mã, ghi `Chưa xác định/chưa triển khai`.
- Không ghi nội dung lỗi nhạy cảm hoặc stack trace ra giao diện người dùng.

#### 7.11. Hợp đồng tích hợp Frontend

| Nội dung | Quy định |
|---|---|
| Client service/composable | Đường dẫn thực tế hoặc đề xuất |
| Operation/route | Tên chính xác |
| Input type | Kiểu tương ứng |
| Output type | Kiểu tương ứng |
| Null handling | Cách xử lý null/field không có |
| Date handling | Quy tắc serialize/format |
| Loading | Cách hiển thị |
| Empty state | Cách hiển thị |
| Error | Cách xử lý |
| Notification | Mapping code |
| Cache/refresh | Quy tắc sau thao tác |
| Permission UI | Chỉ hỗ trợ UI; Backend vẫn phải kiểm tra quyền |

Nếu đưa ra TypeScript interface hoặc GraphQL document:
- Phải khớp schema Backend đã xác minh.
- Không tự thêm field.
- Không đổi nullable thành non-null hoặc ngược lại.
- Phân biệt field không được gửi với field được gửi `null`.
- Không tự đổi `Date` sang `string` nếu chưa xác định serializer; ghi rõ representation thực tế.

#### 7.12. Pagination, filtering và sorting

Nếu API có danh sách, phải xác minh:
- Pagination kiểu offset/page hay cursor.
- Tên field page/pageSize/skip/take/cursor thực tế.
- Giá trị mặc định và giới hạn tối đa.
- Sorting field và chiều sort.
- Filtering/search fields.
- Quy tắc tổng số bản ghi.
- Cách xử lý filter không hợp lệ.
- Quy tắc bảo đảm thứ tự ổn định khi phân trang.

Nếu API không có, ghi `Không áp dụng`.

#### 7.13. Kiểm thử đề xuất

Tối thiểu xem xét các nhóm:
- Happy path.
- Required/null/empty/invalid input.
- ID không tồn tại.
- Không đủ quyền.
- Ngoài phạm vi dữ liệu được phép.
- Sai trạng thái nghiệp vụ.
- Dữ liệu trùng.
- Ngày bắt đầu/kết thúc và ranh giới thời gian.
- Danh sách rỗng và phân trang.
- Lỗi Database/transaction.
- Gửi request lặp/concurrent nếu có nguy cơ.
- Regression với chức năng liên quan.

Chỉ ghi test case phù hợp API; không bắt buộc mọi nhóm nếu không liên quan.

#### 7.14. Bằng chứng và mức độ xác minh

| Kết luận | Nguồn file/class/method/schema/test | Trạng thái |
|---|---|---|
| Mô tả kết luận | `path/to/file.cs`, `Class.Method` | Đã xác minh/Theo tài liệu/Suy luận/Chưa xác định |

Ưu tiên ghi đường dẫn tương đối trong repository và tên symbol. Nếu có thể, ghi số dòng hoặc vị trí khai báo để người khác truy vết.

#### 7.15. Vấn đề và câu hỏi cần xác nhận

| ID | Vấn đề/câu hỏi | Mức độ | Ảnh hưởng | Bằng chứng | Đề xuất |
|---|---|---|---|---|---|

Không tự giải quyết các câu hỏi nghiệp vụ chưa được phê duyệt.

---

## 8. Quy tắc phân tích GraphQL

Khi chức năng sử dụng HotChocolate GraphQL, cần kiểm tra:

1. Schema thực tế được đăng ký và expose.
2. Query/Mutation field name.
3. Operation name phía Client (nếu có).
4. Resolver và handler.
5. Input object và output object.
6. Scalar và enum.
7. Nullable/non-null của mọi field quan trọng.
8. List và nested object.
9. Pagination/filter/sort conventions.
10. Authorization attribute/policy và logic lọc dữ liệu.
11. Error propagation và GraphQL error extensions nếu có.
12. Middleware/interceptor nếu có.
13. N+1 query/DataLoader nếu liên quan.
14. Cách mapping giữa Entity, DTO và GraphQL type.
15. Date/DateTime scalar, serialize và timezone.

Phân biệt:
- GraphQL field name trong schema.
- Operation name trong GraphQL document.
- Resolver method name trong C#.

Ba tên này có thể khác nhau; phải ghi đúng từng loại.

Không chỉ dựa vào GraphQL document phía Frontend để kết luận schema. Phải đối chiếu với schema/configuration Backend.

---

## 9. Quy tắc phân tích REST API

Khi chức năng có REST endpoint, cần kiểm tra:

1. HTTP method và route template.
2. Route prefix/versioning.
3. Path/query parameters.
4. Request headers.
5. Content-Type và Accept.
6. Request DTO/body.
7. Model binding và validation.
8. Authentication/authorization.
9. Response DTO/body.
10. HTTP status code.
11. Error response format.
12. File upload/download nếu có.
13. Cancellation token/timeout nếu có.
14. Pagination/filter/sorting nếu có.
15. Idempotency và retry behavior nếu có.
16. Rate limit/caching nếu có.

Không suy luận status code theo thông lệ REST nếu code thực tế trả về khác. Ghi riêng hành vi hiện tại và khuyến nghị chuẩn hóa nếu cần.

---

## 10. Quy tắc dữ liệu HRMS cần chú ý

Đây là danh sách kiểm tra theo đặc thù HRMS, không phải quy tắc mặc định áp dụng cho mọi API. Chỉ sử dụng mục liên quan và phải xác minh theo nghiệp vụ/source:

- Nhân viên thuộc bộ phận nào tại thời điểm thao tác.
- Vai trò HR Admin, Admin và trưởng bộ phận có phạm vi dữ liệu khác nhau không.
- Dữ liệu lịch sử và hiệu lực từ ngày nào.
- Trạng thái hợp đồng/quyết định/đơn từ.
- Kỳ chấm công và kỳ lương.
- Dữ liệu đã khóa có được sửa không.
- Dữ liệu đã duyệt có cần quy trình điều chỉnh không.
- Phân công ca, chấm công, nghỉ phép, tăng ca và dữ liệu qua đêm.
- Ngày lễ, ngày nghỉ và ranh giới tháng.
- Tính toán lương, phụ cấp, BHXH, thuế TNCN và Service Charge.
- Làm tròn số, tiền tệ, tỷ lệ và đơn vị thời gian.
- Lịch sử thay đổi và người thực hiện.
- Tính toàn vẹn giữa dữ liệu nhân viên, hợp đồng, chấm công và bảng lương.

Không tự áp dụng các quy tắc cụ thể của chấm công/lương vào API khác. Những quy tắc nghiệp vụ chưa có tài liệu hoặc chưa xác nhận phải được đưa vào danh sách câu hỏi.

---

## 11. Checklist chất lượng trước khi hoàn tất

### 11.1. Phạm vi và nguồn

- [ ] Đã đọc `CLAUDE.md` root và rules liên quan.
- [ ] Đã đọc `coding-conventions` và các skill cần thiết.
- [ ] Đã xác định đúng module/chức năng.
- [ ] Đã khảo sát Backend source.
- [ ] Đã khảo sát Database/migration liên quan.
- [ ] Đã đối chiếu Frontend nếu đã tồn tại.
- [ ] Đã kiểm tra tests nếu có.

### 11.2. Danh sách API

- [ ] Đã tìm đủ Query.
- [ ] Đã tìm đủ Mutation.
- [ ] Đã tìm đủ REST endpoint.
- [ ] Đã phân biệt API hiện hữu và API đề xuất.
- [ ] Không tự tạo tên API.
- [ ] Mỗi API trong danh sách có phần phân tích riêng.

### 11.3. Hợp đồng API

- [ ] Tên API chính xác.
- [ ] Input đầy đủ.
- [ ] Output đầy đủ.
- [ ] Nullable/non-null chính xác.
- [ ] Kiểu dữ liệu chính xác.
- [ ] Date/DateTime và timezone đã được xác minh hoặc đánh dấu chưa rõ.
- [ ] Validation có nguồn.
- [ ] Enum và giá trị mặc định có nguồn.
- [ ] Pagination/filter/sort đã được phân tích nếu có.

### 11.4. Nghiệp vụ và bảo mật

- [ ] Flow xử lý khớp source.
- [ ] Quy tắc nghiệp vụ có nguồn.
- [ ] Authentication/authorization đã kiểm tra.
- [ ] Phạm vi dữ liệu đã phân tích.
- [ ] Database read/write đã xác định.
- [ ] Transaction và tác động dữ liệu đã phân tích.
- [ ] Error/notification đã đối chiếu.
- [ ] Không tiết lộ secret hoặc dữ liệu cá nhân nhạy cảm.

### 11.5. Frontend và QA

- [ ] Hợp đồng Frontend có thể triển khai.
- [ ] Null và optional field được mô tả rõ.
- [ ] Date/DateTime được mô tả rõ.
- [ ] Loading/empty/error/notification được đề cập.
- [ ] Có test scenario phù hợp.
- [ ] Các sai lệch và câu hỏi cần xác nhận được liệt kê.

### 11.6. Tài liệu

- [ ] File nằm đúng `docs/module-xxx/analyze/`.
- [ ] Tên file đúng kebab-case.
- [ ] Một chức năng một file.
- [ ] Có trạng thái tài liệu.
- [ ] Có nguồn/bằng chứng.
- [ ] Không có nội dung suy đoán được trình bày như sự thật.
- [ ] Markdown và Mermaid hợp lệ.

Chỉ đánh dấu hoàn tất khi các mục áp dụng đã được kiểm tra. Những mục chưa xác minh phải được ghi rõ, không đánh dấu hoàn thành giả tạo.

---

## 12. Prompt mẫu để giao nhiệm vụ cho Claude Code

Có thể dùng prompt sau khi muốn phân tích một chức năng cụ thể:

```text
Hãy sử dụng hướng dẫn tại:
- docs/API_ANALYSIS_GUIDE.md
- CLAUDE.md tại root
- các .claude/rules liên quan
- skill coding-conventions
- skill business-analysis
- skill backend-development
- skill database-design

NHIỆM VỤ:
Phân tích chi tiết toàn bộ API của chức năng: [TÊN CHỨC NĂNG]
Thuộc module: [TÊN MODULE]

YÊU CẦU:
1. Chỉ phân tích, không sửa source code, Database, migration hoặc cấu hình.
2. Khảo sát Backend source để tìm toàn bộ GraphQL Query, Mutation và REST endpoint thực sự liên quan.
3. Truy vết từ API đến Resolver/Controller, Service, DbContext/Repository, Entity và Database object.
4. Đối chiếu Frontend để xác định hợp đồng đang sử dụng nếu Frontend đã có.
5. Tuân thủ tuyệt đối quy tắc đặt tên Query/Mutation và nullable/Date tại CLAUDE.md root (quy tắc 2) và skill coding-conventions.
6. Không tự tạo API, field, enum, validation, permission hoặc notification code.
7. Phân biệt rõ thông tin đã xác minh, theo tài liệu, suy luận cần xác nhận và chưa xác định.
8. Phân tích từng API theo đầy đủ cấu trúc trong mục 7 của API_ANALYSIS_GUIDE.md.
9. Tạo đúng một file Markdown cho chức năng tại:
   docs/module-xxx/analyze/<ten-chuc-nang>-api-analysis.md
10. Cập nhật README.md trong thư mục analyze nếu thư mục này có README.
11. Không ghi đè tài liệu hiện hữu khi chưa kiểm tra nội dung và lịch sử quyết định.
12. Không commit/push Git.

TRÌNH TỰ:
A. Đọc các quy tắc và tài liệu liên quan.
B. Xác định phạm vi nghiệp vụ.
C. Khảo sát toàn bộ API trong Backend.
D. Truy vết flow và Database.
E. Đối chiếu Frontend và tests.
F. Lập danh sách API.
G. Phân tích chi tiết từng API.
H. Kiểm tra chéo bằng checklist mục 11.
I. Tạo tài liệu Markdown.
J. Báo cáo file đã tạo, API đã phân tích, nguồn đã khảo sát, vấn đề và câu hỏi cần xác nhận.

Nếu phát hiện thiếu thông tin hoặc mâu thuẫn nghiệp vụ:
- Không tự quyết định.
- Ghi rõ bằng chứng và ảnh hưởng.
- Đưa thành câu hỏi cần người dùng/BA xác nhận.

Trước khi kết thúc, xác nhận rằng nhiệm vụ chỉ tạo/cập nhật tài liệu phân tích và không thay đổi source code hay Database.
```

---

## 13. Cách tích hợp vào dự án

### 13.1. Vị trí khuyến nghị

Lưu file này tại:

```text
docs/API_ANALYSIS_GUIDE.md
```

Nếu dự án đã có cấu trúc tài liệu hướng dẫn chung, đặt tại vị trí tương ứng nhưng phải thống nhất đường dẫn được tham chiếu trong prompt/skill.

### 13.2. Liên kết với `CLAUDE.md`

Không cần tạo lại `CLAUDE.md`. Chỉ bổ sung một dòng tham chiếu trong phần tài liệu/quy trình phù hợp:

```md
- Khi được yêu cầu phân tích chi tiết API của một chức năng, phải tuân thủ `docs/API_ANALYSIS_GUIDE.md`.
- Mỗi chức năng lưu một file phân tích API tại `docs/module-xxx/analyze/`.
- Nhiệm vụ phân tích API mặc định chỉ đọc source và tạo tài liệu; không sửa code hoặc Database.
```

### 13.3. Liên kết với Skill

Nên để Skill điều phối quy trình phát triển hoặc Skill phân tích nghiệp vụ tham chiếu tài liệu này, thay vì sao chép toàn bộ nội dung vào nhiều file.

- `business-analysis`: chịu trách nhiệm phân tích nghiệp vụ và flow; tham chiếu hướng dẫn API khi cần đi sâu đến hợp đồng API.
- `backend-development`: sử dụng tài liệu API đã được duyệt làm căn cứ triển khai Backend.
- `frontend-development`: sử dụng tài liệu API đã được duyệt làm hợp đồng tích hợp.
- `testing-qa`: dùng danh sách API, validation, quyền và error cases để lập test.
- `coding-conventions`: tiếp tục là nguồn quy tắc đặt tên, nullable và Date/DateTime; không nhân bản quy tắc này trong nhiều nơi.

---

## 14. Ranh giới giữa phân tích, đề xuất và triển khai

Để tránh AI Agent tự ý chuyển từ phân tích sang code, áp dụng ba trạng thái công việc:

| Trạng thái | Được phép | Không được phép |
|---|---|---|
| Analyze | Đọc source, truy vết, đối chiếu, tạo tài liệu, nêu vấn đề | Sửa source/DB/migration |
| Review | Đọc và nhận xét tài liệu/code, lập danh sách sai lệch | Tự sửa nếu chưa được yêu cầu |
| Implement | Thực hiện thay đổi trong phạm vi đã được duyệt | Tự mở rộng phạm vi hoặc thay đổi nghiệp vụ chưa duyệt |

Tài liệu phân tích ban đầu có trạng thái `Draft`. Chỉ chuyển sang `Reviewed` hoặc `Approved` khi có người có thẩm quyền rà soát/xác nhận. AI Agent không tự đánh dấu `Approved` chỉ vì đã hoàn thành việc viết tài liệu.

---

## 15. Tiêu chí nghiệm thu tài liệu

Một tài liệu API Analysis được xem là đạt khi:

1. Bao phủ các API hiện hữu tìm thấy trong phạm vi chức năng.
2. Mỗi API có input, output, validation, flow, quyền và lỗi được mô tả ở mức có thể truy vết.
3. GraphQL/REST contract khớp với Backend source/schema.
4. Nullable, kiểu dữ liệu và Date/DateTime được kiểm tra.
5. Các tác động Database và quy tắc nghiệp vụ được mô tả có bằng chứng.
6. Frontend có đủ thông tin để tích hợp mà không cần tự đoán.
7. QA có thể dựa vào tài liệu để xây dựng test scenario.
8. Mọi điểm chưa rõ, mâu thuẫn và đề xuất đều được phân biệt với hành vi hiện tại.
9. Không có thay đổi source code hoặc Database ngoài phạm vi.
10. Tài liệu được lưu đúng cấu trúc và có thể được cập nhật ở các lần phát triển tiếp theo.

**Nguyên tắc cuối cùng:** Tài liệu phải mô tả trung thực hệ thống đang có, chỉ rõ khoảng cách với nghiệp vụ mong muốn và cung cấp hợp đồng đủ rõ cho các giai đoạn tiếp theo. Không đánh đổi tính chính xác để có một tài liệu trông đầy đủ.
