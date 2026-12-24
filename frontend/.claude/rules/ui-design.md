# UI & Design – Frontend

Phong cách nền (màu, bo góc, Mica/Acrylic, typography) do skill `win11-fluent-ui` quy định – file này không lặp lại.

## Định hướng giao diện
- Mục tiêu: **ERP doanh nghiệp hiện đại, chuyên nghiệp**, luôn trên nền Windows 11 Fluent.
- **Phase hiện tại: giữ nguyên cấu trúc giao diện đang có** (AppLayout, sidebar, header, cách bố trí trang, drawer/modal).
  Module mới làm theo đúng khuôn của module đã có; không tự ý đổi bố cục hay thêm phong cách mới.
- Thay đổi giao diện lớn chỉ thực hiện ở các module sau, khi có yêu cầu – vẫn trong khuôn Win11.
- ERP chuyên nghiệp nghĩa là: mật độ thông tin vừa phải, bảng là trung tâm, thao tác chính rõ ràng,
  số liệu thẳng cột, không trang trí thừa (gradient, hiệu ứng chuyển động không phục vụ thao tác).

## Dùng bộ Win*
- Luôn dùng component trong `src/components/ui` (import từ `@/components/ui`); thiếu thì bổ sung vào bộ này
  thay vì viết control riêng trong module.
- Thêm/sửa component Win* ⇒ cập nhật mẫu ở `components/thu-vien/` để xem tại `/thu-vien-giao-dien`.
- Form thêm/sửa dùng `WinDrawer` (hoặc `WinModal` cho hộp thoại ngắn); xác nhận dùng `WinDialog`;
  thông báo dùng `useThongBaoStore`; lỗi chung trong form dùng `WinInfoBar`.
- Mỗi màn hình có dữ liệu phải xử lý đủ trạng thái: đang tải (`WinSkeleton`/`WinSpinner`), rỗng (`WinEmptyState`),
  lỗi, thành công.

## Chọn control theo kiểu dữ liệu
| Dữ liệu | Control |
|---|---|
| Tiền, số lượng, số ngày, hệ số (giá trị để tính toán) | `WinNumberBox` – nhóm nghìn theo ngôn ngữ; `decimals` cho số lẻ (khớp `decimal(18,2)`); `suffix` cho đơn vị (`chung.donVi.*`); `spin` cho số nguyên nhỏ |
| Mã định danh chỉ gồm chữ số (CCCD, MST, BHXH, số tài khoản) | `WinTextBox chi-so` + `maxlength` đúng độ dài – **không** dùng NumberBox (mất số 0 đầu) |
| Ngày (`LocalDate`) | `WinDatePicker` |
| Giờ | `WinTextBox type="time"` |
| Chọn từ danh mục / enum | `WinComboBox` |
| Bật/tắt | `WinCheckbox` |
| Văn bản dài | `WinTextArea` |

- **Cấm `type="number"`** cho input (không định dạng được, cuộn chuột làm đổi giá trị).
- Số điện thoại `type="tel"`, email `type="email"`.

## Hiển thị dữ liệu
- Tiền, số, phần trăm, ngày luôn qua `utils/dinhDang.ts` (`dinhDangTien`, `dinhDangSo`, `dinhDangPhanTram`,
  `dinhDangNgay`, `dinhDangNgayGio`) – không in giá trị thô.
- Cột số trong bảng canh phải + `tabular-nums`.
- Dữ liệu nhạy cảm (lương) chỉ hiển thị khi người dùng có quyền tương ứng – xem `forms-state.md`.
