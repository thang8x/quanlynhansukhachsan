# GraphQL & REST – Backend

Quy ước đặt tên Query/Mutation và kiểm tra Non-null/Date ở `CLAUDE.md` root (quy tắc 2) và skill `coding-conventions`.

## Mutation
- Theo mutation conventions của HotChocolate: input `XxxInput`, payload `{ ketQua, loi }`.
- Lỗi nghiệp vụ: service ném `LoiNghiepVuException(ma, thongDiep)`; resolver khai báo `[Error<LoiNghiepVu>]`.
- `ma` dạng `UPPER_SNAKE_CASE` tiếng Việt không dấu, **ổn định** (FE ánh xạ sang mã thông báo trong
  `frontend/src/i18n/maThongBao.ts`). Đổi/xóa mã cũ = breaking change; mã mới ⇒ báo để FE bổ sung ánh xạ.
- Lỗi hệ thống không lộ chi tiết nội bộ – đã có `LoiHeThongErrorFilter`.
- Mutation sửa nhận `rowVersion` và kiểm tra qua `DongThoi`.

## Query & Type
- Type đặt trong `GraphQL/Types`; dùng DataLoader (`GraphQL/DataLoaders`) cho quan hệ để tránh N+1.
- Trường nhạy cảm (lương, giấy tờ cá nhân) chỉ trả khi người dùng đủ quyền – xem `security-rbac.md`.
- Kiểu: `DateOnly`→`LocalDate`, `DateTime` (UTC)→`DateTime`, `TimeOnly`→`LocalTime`, `decimal`→`Decimal`.

## Hợp đồng với Frontend
- Thay đổi schema ⇒ xuất lại `backend/schema.graphql` (lệnh trong `backend/CLAUDE.md`) để FE chạy codegen.
- Không đổi tên/kiểu/nullability của field đang dùng khi chưa rà soát ảnh hưởng tới `frontend/src/graphql`.

## REST
- Chỉ dùng cho file/binary (tải tệp bảo mật – `Api/Endpoints/TepEndpoints.cs`), luôn `RequireAuthorization()`.
- Không thêm REST cho thao tác CRUD/nghiệp vụ – dùng GraphQL.
