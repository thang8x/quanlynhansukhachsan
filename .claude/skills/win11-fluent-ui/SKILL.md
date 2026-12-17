---
name: win11-fluent-ui
description: Thiết kế và lập trình giao diện Vue 3 theo phong cách Windows 11 (Microsoft Fluent Design System) với hiệu ứng Mica/Acrylic, bo góc mềm mại, viền mảnh và hệ thống biểu tượng chuẩn Win11.
---

# Quy chuẩn Giao diện Windows 11 (Fluent UI) cho Vue 3

Mỗi khi tạo mới hoặc chỉnh sửa giao diện (`.vue`) trong `/frontend`, bắt buộc tuân thủ các quy tắc thị giác và cấu trúc sau của Windows 11:

## 1. Hệ thống Màu sắc & Bề mặt (Surfaces & Colors)
* **Nền tổng thể (Mica Background):** Sử dụng màu nền xám xanh rất nhạt `#F3F3F3` (Light mode) hoặc `#202020` (Dark mode) thay vì trắng tinh, tạo cảm giác chiều sâu đặc trưng của Windows 11.
* **Thẻ nội dung & Bảng (Layer Card):** Màu trắng `#FFFFFF` (Light) hoặc `#2B2B2B` (Dark), tách biệt với nền bằng đường viền siêu mảnh `1px solid rgba(0, 0, 0, 0.06)` (Light) / `1px solid rgba(255, 255, 255, 0.08)` (Dark).
* **Hiệu ứng kính mờ (Acrylic Effect):** Áp dụng cho Thanh điều hướng (Sidebar), Header trên cùng, Modal và Dropdown menu bằng `backdrop-filter: blur(20px) saturate(125%)` kết hợp nền bán trong suốt (`rgba(243, 243, 243, 0.8)`).
* **Màu nhấn (Accent Color):** Sử dụng màu xanh chuẩn Windows `#0067C0` (hover `#005A9E`) cho nút chính, tab đang chọn và trạng thái focus; kết hợp màu nhấn phụ Vàng đồng `#D97706` cho các huy hiệu đặc thù khách sạn.

## 2. Bo góc, Đổ bóng & Khoảng cách (Geometry & Elevation)
* **Bo góc (Border Radius):**
  * Khung cửa sổ, Card lớn, Modal, Bảng dữ liệu: `8px` (`rounded-lg`).
  * Nút bấm (Button), Ô nhập liệu (Input), Item trong Sidebar: `4px` hoặc `6px` (`rounded` / `rounded-md`).
* **Đổ bóng (Elevation):** Bóng đổ cực nhẹ, mềm và tán rộng (`0 2px 8px rgba(0, 0, 0, 0.04)` cho card thường và `0 8px 32px rgba(0, 0, 0, 0.14)` cho Modal/Popover).
* **Thanh chỉ báo Active (Win11 Pill Indicator):** Ở menu Sidebar hoặc Tab đang chọn, hiển thị một vạch dọc nhỏ bo tròn (`width: 3px; height: 16px; border-radius: 99px; background: #0067C0`) nằm bên trái item đang active.

## 3. Typography & Icons
* **Font chữ:** Ưu tiên `'Segoe UI Variable', 'Segoe UI', system-ui, -apple-system, sans-serif`.
* **Icons:** Sử dụng bộ icon nét mảnh, bo tròn đầu giống Fluent UI Icons (ví dụ: `lucide-vue-next` hoặc `@fluentui/svg-icons` với `stroke-width="1.75"`).

## 4. Quy chuẩn Component Nghiệp vụ Khách sạn theo Style Win11
* **Navigation Layout:** Bố cục dạng Cửa sổ ứng dụng Win11 Settings / Explorer: Sidebar cố định bên trái (rộng `260px`) có ô tìm kiếm nhanh ở trên cùng, vùng nội dung bên phải cuộn độc lập với tiêu đề trang lớn (`24px`, `font-semibold`).
* **Data Table (Bảng nhân sự, hợp đồng, bảng lương):**
  * Header bảng nền nhạt, chữ xám đậm, không kẻ dọc rườm rà, chỉ dùng đường kẻ ngang mảnh `1px`.
  * Hiệu ứng hover từng dòng mượt mà (`transition-colors duration-150`) và bo góc nhẹ hai đầu dòng khi hover giống File Explorer Win11.
* **Form & Input:** Ô nhập liệu có viền đáy đậm hơn một chút (`border-b-2`) khi focus chuyển sang màu `#0067C0` (đặc trưng của Fluent UI TextBox).
* **Badge trạng thái:** Dùng nền pastel nhạt kết hợp chữ đậm cùng tông (VD: Hợp đồng `ACTIVE` nền xanh lá nhạt `#DFF6DD` chữ `#107C10`; Cảnh báo hết hạn nền cam nhạt `#FFF4CE` chữ `#9D5D00`).
