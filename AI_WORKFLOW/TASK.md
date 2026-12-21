# TASK — Bàn giao công việc Module 2

## Task hiện tại

Thực hiện bàn giao trạng thái Module 2 (Hồ sơ nhân viên, Bộ phận & Tuyển dụng) cho GitHub Copilot; dừng triển khai tính năng mới. Không commit, push hoặc xóa thay đổi.

## Trạng thái thực tế

- Nhánh: `develop`, theo dõi `origin/develop`.
- Trước cập nhật tài liệu bàn giao: 58 file tracked có thay đổi, 160 file untracked; không có thay đổi staged. Working tree đã có sẵn các thay đổi này; không được giả định chúng thuộc về lượt bàn giao hiện tại.
- `docs/module-2/TIEN_DO.md` ghi tiến độ 46/53 task; các đợt 2A–2E được đánh dấu hoàn thành. Đợt 2F còn 7 task chưa bắt đầu.
- File `frontend/src/views/nhan-su/ToChucView.vue` được gắn thẻ trong yêu cầu nhưng không có thay đổi trong `git status`/diff.
- `TASK.md` và `HANDOFF.md` trước khi thực hiện yêu cầu này đều rỗng.

## Đã hoàn thành

- Kiểm tra hướng dẫn dự án, trạng thái Git, diff, file được gắn thẻ và tài liệu tiến độ.
- Ghi nhận danh sách file mới/sửa, kết quả kiểm thử đã ghi trong nhật ký, các việc còn lại và bước tiếp theo tại [HANDOFF.md](HANDOFF.md).
- Trong lượt bàn giao này chỉ cập nhật tài liệu; không sửa mã nguồn hoặc chạy kiểm thử.

## Chưa hoàn thành / bước tiếp theo

- Chưa xác nhận phạm vi hoặc bắt đầu 2F. Copilot tiếp theo cần đọc [HANDOFF.md](HANDOFF.md), rồi tiếp tục theo thứ tự phù hợp sau khi người dùng xác nhận.
- Còn B2F.1–B2F.3, F2F.1, T2F.1–T2F.3; còn kiểm thử UI trên trình duyệt/backend thật, E2E và UAT.
- Kiểm tra/an toàn dữ liệu và các nợ kỹ thuật được ghi chi tiết trong `docs/module-2/TIEN_DO.md`.

## Kiểm thử

Không chạy kiểm thử trong lượt bàn giao này. Kết quả gần nhất được ghi trong `docs/module-2/TIEN_DO.md`: backend 2E `dotnet build` không cảnh báo, `dotnet test` 284/284; frontend 2E `npm run codegen`, `vue-tsc -b`, `npm run build` đạt và `npm test` 78/78. Đây là kết quả từ nhật ký dự án, không phải kiểm tra được chạy lại trong lượt này.