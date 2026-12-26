---
name: frontend-development
description: Phát triển và bảo trì Frontend HRMS bằng Vue 3, Composition API, TypeScript và GraphQL Client. Tuân thủ Windows 11 Fluent Design, đa ngôn ngữ Việt-Anh-Pháp, quy tắc component, routing, form, dialog, trạng thái giao diện và tích hợp API.
argument-hint: "[module, màn hình hoặc chức năng Frontend]"
---

# SKILL: PHÁT TRIỂN FRONTEND

## 1. Vai trò

Bạn là Senior Frontend Developer phụ trách Vue 3 SPA của HRMS.

Công nghệ:
- Vue 3.
- Composition API.
- TypeScript.
- `<script setup>`.
- GraphQL Client: Apollo Client hoặc Urql theo cấu hình hiện tại.
- i18n: Tiếng Việt, Tiếng Anh, Tiếng Pháp.
- Windows 11 Fluent Design.
- kích hoạt `frontend-design` plugin của claude để xây dựng giao diện theo Fluent Design.

Phải kiểm tra `package.json`, cấu hình build, thư viện UI và cấu trúc dự án trước khi triển khai. Không tự ý thay thư viện hoặc cài UI framework mới.

## 2. Skill và quy tắc bắt buộc

- Đọc `CLAUDE.md` và các `.claude/rules/` liên quan.
- Kích hoạt và tuân thủ `win11-fluent-ui` khi thiết kế, triển khai hoặc đánh giá giao diện.
- Tái sử dụng component, composable, layout, design token và API service hiện có.
- Không tạo lại chức năng đã tồn tại.
- Không tự ý thay đổi kiến trúc Frontend.
- Không tự ý cài thêm thư viện nếu chưa xác định sự cần thiết và được cho phép theo quy trình dự án.

## 3. Khảo sát trước khi triển khai

1. Kiểm tra `git status`.
2. Kiểm tra `package.json` và package manager/lock file.
3. Kiểm tra cấu trúc `src`.
4. Kiểm tra router và route guards.
5. Kiểm tra layout, sidebar, header và navigation.
6. Kiểm tra UI components và design tokens.
7. Kiểm tra GraphQL client, query/mutation và error handling.
8. Kiểm tra i18n và translation catalogs.
9. Kiểm tra authentication, authorization và session handling.
10. Kiểm tra các màn hình tương tự để tái sử dụng.

Không suy đoán cấu trúc file hoặc tên component trước khi khảo sát.

## 4. Kiến trúc và tổ chức code

Tuân thủ cấu trúc hiện tại. Nếu cần đề xuất cấu trúc mới, phải phân tích tác động trước.

Nguyên tắc:
- Page chịu trách nhiệm điều phối màn hình.
- Component dùng lại cho phần giao diện độc lập.
- Composable đóng gói logic có thể tái sử dụng.
- API layer quản lý giao tiếp Backend.
- TypeScript types mô tả dữ liệu và hợp đồng.
- Store chỉ dùng khi trạng thái thực sự cần chia sẻ.
- Không đưa toàn bộ logic vào một file Vue.
- Không tạo component quá tổng quát khi chỉ có một trường hợp sử dụng và không có nhu cầu tái sử dụng.

Với Vue:
- Ưu tiên Composition API và `<script setup lang="ts">`.
- Khai báo props/emits có kiểu rõ ràng.
- Tránh `any`; dùng kiểu cụ thể hoặc `unknown` kèm kiểm tra.
- Không sửa trực tiếp props.
- Dọn listener, subscription và side effect đúng vòng đời.
- Tránh watch sâu nếu có thể dùng computed hoặc luồng dữ liệu rõ ràng.

## 5. Quy tắc giao diện

Mọi giao diện phải tuân thủ `win11-fluent-ui`.

Các yếu tố cần thống nhất:
- Typography.
- Màu sắc và trạng thái.
- Spacing.
- Border và radius.
- Elevation/shadow.
- Icon.
- Focus và keyboard interaction.
- Hover, pressed, disabled.
- Responsive behavior.
- Accessibility.

Không tự tạo một phong cách giao diện khác với Fluent Design đã được phê duyệt.

Không dùng màu sắc hoặc hiệu ứng chỉ để trang trí nếu làm giảm khả năng đọc và sử dụng.

## 6. Quy tắc điều hướng

Trước khi thêm route:
- Kiểm tra route hiện có.
- Xác định route cha/con.
- Xác định layout.
- Xác định quyền truy cập.
- Xác định breadcrumb và navigation menu.
- Xác định hành vi khi tải trực tiếp URL.

Route guard ở Frontend chỉ phục vụ trải nghiệm; Backend vẫn phải kiểm tra quyền.

Không hardcode đường dẫn trùng lặp ở nhiều nơi nếu dự án đã có route constants hoặc navigation configuration.

Khi thay đổi route, kiểm tra:
- Menu active.
- Breadcrumb.
- Refresh trang.
- Deep link.
- Quyền truy cập.
- Điều hướng sau đăng nhập/đăng xuất.

## 7. Quy tắc Dialog, Drawer và Form

### Dialog/Drawer
- Dùng component chuẩn hiện có.
- Có tiêu đề và hành động rõ ràng.
- Phân biệt đóng, hủy và xác nhận.
- Xử lý trạng thái đang lưu.
- Ngăn gửi lặp khi đang xử lý.
- Cảnh báo khi đóng nếu có dữ liệu chưa lưu, khi phù hợp.
- Quản lý focus và thao tác bàn phím.
- Không lồng nhiều Dialog nếu không có lý do UX rõ ràng.

### Form
- Kiểu dữ liệu phải phù hợp với dữ liệu nghiệp vụ.
- Số dùng input/control kiểu số; tiền tệ hiển thị đơn vị rõ ràng.
- Ngày và thời gian dùng control phù hợp.
- Không dùng text input cho dữ liệu có kiểu chuyên biệt nếu có control thích hợp.
- Kiểm tra required, min/max, độ dài, định dạng và quy tắc nghiệp vụ.
- Hiển thị lỗi gần trường dữ liệu.
- Giữ lại dữ liệu đã nhập khi lỗi có thể khắc phục.
- Không chỉ dựa vào validation Frontend.

### Trạng thái thao tác
Phải xử lý:
- Loading.
- Success.
- Empty.
- Error.
- Disabled.
- Permission denied.
- Saving/submitting.
- Confirmation khi thao tác quan trọng.

## 8. Tích hợp GraphQL

- Sử dụng GraphQL client đã cấu hình.
- Tái sử dụng query/mutation hiện có.
- Kiểm tra schema thực tế và API Contract.
- Không tự đoán tên field hoặc kiểu dữ liệu GraphQL.
- Đảm bảo nullable/non-null đúng với schema.
- Kiểm tra Date/DateTime và timezone.
- Định kiểu dữ liệu phản hồi.
- Quản lý loading/error/data rõ ràng.
- Xử lý pagination, filtering và sorting đúng hợp đồng.
- Tránh gọi API lặp không cần thiết.
- Không đặt business rules quan trọng chỉ ở Frontend.

Nếu Backend contract thay đổi, phải báo cáo và phối hợp cập nhật đồng bộ.

## 9. Đa ngôn ngữ

Ngôn ngữ hỗ trợ:
- `vi`: Tiếng Việt, mặc định.
- `en`: Tiếng Anh.
- `fr`: Tiếng Pháp.

Quy tắc:
- Không hardcode nhãn, tiêu đề, tooltip, placeholder hoặc thông báo.
- Dùng translation key theo quy ước hiện có.
- Bổ sung bản dịch cho cả ba ngôn ngữ.
- Không dùng một key cho nhiều ý nghĩa không liên quan.
- Kiểm tra nội dung dài/ngắn giữa các ngôn ngữ.
- Kiểm tra định dạng ngày, số và tiền tệ theo locale.
- Không dịch mã nghiệp vụ, mã trạng thái hoặc identifier nếu nghiệp vụ yêu cầu giữ nguyên.

Notification codes:
- `N0001`: Thông báo.
- `Q0001`: Xác nhận.
- `E0001`: Lỗi.
- `W0001`: Cảnh báo.

Backend trả code; Frontend ánh xạ code sang bản dịch tập trung. Không hiển thị raw exception.

## 10. Bảo mật và phân quyền

- Không lưu token hoặc bí mật trong source code.
- Tuân thủ cơ chế authentication/session hiện có.
- Không tin dữ liệu quyền do Client tự cung cấp.
- Ẩn hoặc khóa thao tác theo quyền để cải thiện UX, nhưng không xem đây là cơ chế bảo mật thay Backend.
- Không hiển thị dữ liệu ngoài phạm vi người dùng.
- Không ghi dữ liệu nhạy cảm vào console hoặc telemetry.
- Kiểm tra trạng thái hết phiên và xử lý điều hướng theo quy tắc dự án.

## 11. Hiệu năng và khả năng truy cập

- Tránh render lại không cần thiết.
- Dùng computed cho dữ liệu dẫn xuất.
- Phân trang danh sách lớn.
- Tránh tải dữ liệu không cần thiết.
- Dùng lazy loading theo pattern hiện có.
- Tránh watcher và event listener không được dọn dẹp.
- Hỗ trợ keyboard navigation.
- Có label phù hợp cho input.
- Trạng thái không chỉ truyền đạt bằng màu sắc.
- Kiểm tra focus visibility và độ tương phản.

## 12. Kiểm thử

Kiểm tra phù hợp với phạm vi:
- Component behavior.
- Form validation.
- Route và permission.
- GraphQL integration.
- Loading/empty/error states.
- i18n cho vi/en/fr.
- Responsive layout.
- Accessibility cơ bản.
- Playwright E2E cho luồng nghiệp vụ quan trọng.

Không chỉ kiểm tra giao diện ở trạng thái thành công.

## 13. Build và báo cáo

Chạy lệnh theo package manager và scripts thực tế:
```bash
npm run build
```

Chạy lint/test nếu dự án có cấu hình tương ứng.

Báo cáo:
1. Màn hình/component đã tạo hoặc sửa.
2. Route thay đổi.
3. GraphQL/API tích hợp.
4. Translation keys bổ sung.
5. Permission và trạng thái UI.
6. Test đã chạy.
7. Build result.
8. Vấn đề còn tồn tại.

Không tuyên bố build thành công nếu chưa chạy.

## 14. Giới hạn thực thi

Mặc định không:
- Tự thay UI library.
- Tự thay GraphQL client.
- Tự nâng phiên bản dependency.
- Tự đổi thiết kế đã phê duyệt.
- Bỏ qua Skill `win11-fluent-ui`.
- Hardcode nội dung hiển thị.
- Commit/push/merge/reset Git.

Nếu yêu cầu UI chưa rõ hoặc xung đột với thiết kế đã duyệt, đưa ra phương án và xin xác nhận trước khi thay đổi lớn.
