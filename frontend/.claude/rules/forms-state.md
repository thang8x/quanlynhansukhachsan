# Form, state, routing & phân quyền – Frontend

## Form
- Model form giữ **chuỗi** cho mọi ô nhập (kể cả số, ngày) – chuyển kiểu khi gửi đi.
  Logic dựng/kiểm tra/chuyển đổi đặt trong `src/utils/form<PhanHe>.ts` (thuần TS, có unit test), không nhét vào component.
- Đọc số: tiền `docSoTien`, thập phân `docSoThapPhan`, số nguyên `loiSoNguyen` – dùng lại, không viết hàm mới.
- Kiểm tra phía client để phản hồi nhanh; backend vẫn là nơi kiểm tra cuối. Lỗi backend gắn với trường
  được ánh xạ về đúng ô (bảng `MA_LOI_THEO_TRUONG` trong component/utils).
- Lỗi hiển thị dưới ô qua prop `error`; lỗi không thuộc trường nào hiển thị bằng `WinInfoBar` đầu form.

## State (Pinia)
- Chỉ dùng store cho trạng thái toàn ứng dụng: phiên đăng nhập (`useXacThucStore`), thông báo (`useThongBaoStore`).
- Dữ liệu nghiệp vụ lấy qua composable + cache Apollo; không sao chép vào store.
- Store mới đặt tên `useXxxStore.ts`, chỉ tạo khi thật sự cần chia sẻ trạng thái giữa nhiều màn hình.

## Routing & quyền
- Route của mục menu lấy `meta` từ registry `src/config/menu.ts` (`metaTuMenu`) – không khai báo lại điều kiện quyền.
- `RouteMeta` (`types/router.d.ts`): `tieuDe`, `congKhai`, `chiKhach`, `dieuKien`, `anTieuDe`.
- Guard trong `router/index.ts` đã xử lý: chưa đăng nhập, bắt buộc đổi mật khẩu, thiếu quyền ⇒ không lặp lại trong view.
- Kiểm tra quyền trong UI bằng `useQuyen()` / `coQuyen(nguoiDung, ma, phamViToiThieu)`; mã quyền khớp
  `DanhSachQuyen` của backend (VD `TO_CHUC.QUAN_LY`, `BANG_LUONG.XEM`).
- Ẩn nút/cột theo quyền chỉ là trải nghiệm; quyền thật do backend chặn.

## Test
- Logic trong `utils/` và `i18n/` có unit test Vitest tại `__tests__/*.spec.ts`; thêm/sửa logic ⇒ thêm test tương ứng.
- Kịch bản E2E Playwright (bước 5 trong quy trình ở root) – chưa có cấu hình trong repo; khi thêm thì đặt trong `/frontend`.
