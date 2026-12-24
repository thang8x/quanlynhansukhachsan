# TASK — Module 3 / Đợt 3A (Nền tảng hợp đồng)

## Trạng thái hiện tại

- Nhánh `develop`; giữ nguyên mọi thay đổi M2 chưa commit; không commit/push.
- **B3A.1, B3A.2, B3A.3, F3A.1, F3A.2 xong ở mức code** – chi tiết [TIEN_DO.md](../docs/module-3/TIEN_DO.md).
- Migration `ThemViewKpiNhanSu` + `ThemNenTangHopDong` **đã áp lên DB dev** `.\SQLEXPRESS/HotelHR_Dev` (có bản sao lưu trước khi áp).

## Kiểm chứng lượt này

- Backend: `dotnet build` 0 cảnh báo; `dotnet test` 338/338 (lọc `HopDong` 49/49); `has-pending-model-changes` sạch.
- Frontend: `npm run codegen`; `vue-tsc -b` sạch; `npm test` 101/101 (chạy từ `D:\` viết hoa); `npm run build` đạt (cảnh báo chunk lớn có sẵn).
- Chưa kiểm tra trên trình duyệt / SQL Server dev.

## Việc tiếp theo

1. Khởi động lại API (đang chạy bản build cũ) và chạy thử màn Cấu hình hợp đồng với HR/Admin.
2. Chốt NK-M3-06 (quyền sửa thông tin đơn vị cho HR) và NK-M3-07 (số liệu lương tối thiểu vùng).
3. Đợt 3B: B3B.1–B3B.4, F3B.1–F3B.3 (CRUD hợp đồng nháp, mở mục menu "Hợp đồng").
