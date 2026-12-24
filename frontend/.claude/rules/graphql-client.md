# GraphQL client – Frontend

Tên Query/Mutation và yêu cầu khớp kiểu Non-null/Date giữa backend và frontend: xem `CLAUDE.md` root (quy tắc 2).

## Tổ chức
- Câu lệnh viết bằng `graphql(...)` (từ `@/graphql/generated`) trong `src/graphql/<phanHe>.ts`; dùng fragment
  `XxxFields` để các màn hình dùng chung một hình dạng dữ liệu.
- Kiểu lấy từ `@/graphql/generated/graphql` (`XxxFieldsFragment`, `XxxInput`, enum dạng union string).
  Không tự khai báo lại interface trùng với schema.
- `src/graphql/generated/` do `npm run codegen` sinh từ `backend/schema.graphql` – **không sửa tay**.
  Schema backend đổi ⇒ chạy codegen rồi `npm run type-check`.

## Gọi API
- View/component không gọi Apollo trực tiếp; đóng gói trong composable `src/composables/useXxx.ts`
  (`useQuery`/`useMutation` của `@vue/apollo-composable`).
- Mutation trả payload `{ ketQua, loi }` ⇒ mở bằng `moPayload()` (`utils/loi.ts`); bắt lỗi bằng `chuanHoaLoi()`
  để có `ma` + `message` đã dịch.
- Mutation sửa gửi kèm `rowVersion` nhận từ query (khóa lạc quan; lỗi `DU_LIEU_DA_THAY_DOI`).
- Upload file qua scalar `Upload` (multipart). Tải file bảo mật qua REST `GET /tep/...` – dùng `useTepBaoMat`.

## Ánh xạ scalar (đã cấu hình trong `codegen.ts`)
| Backend | Frontend | Ghi chú |
|---|---|---|
| `LocalDate` | `string` `yyyy-MM-dd` | Chuyển bằng `sangLocalDate`/`chuyenThanhNgay` – không `new Date('yyyy-MM-dd')` (lệch múi giờ) |
| `DateTime` | `string` ISO-8601 UTC | Hiển thị bằng `dinhDangNgayGio` |
| `LocalTime` | `string` `HH:mm:ss` | |
| `Decimal`, `Long` | `number` | |
