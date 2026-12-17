---
name: coding-conventions
description: Quy chuẩn viết code, đặt tên, cấu trúc file và xử lý lỗi cho toàn bộ dự án Hotel HR (ASP.NET Core GraphQL, EF Core SQL Server và Vue 3 TypeScript). Tự động áp dụng mọi lúc khi tạo mới hoặc chỉnh sửa code.
---

# Bộ Quy chuẩn Viết Code (Coding Conventions) - Hotel HR System

Mọi file code được sinh ra hoặc chỉnh sửa trong `/backend` và `/frontend` bắt buộc tuân thủ các quy tắc sau:

## 1. Quy tắc Chung & Quản lý Độ phức tạp
* **Giới hạn kích thước file:** Không viết file quá **300 dòng** (đối với Vue component hoặc C# Service). Nếu dài hơn, bắt buộc tách nhỏ thành các sub-components, composables hoặc helper classes.
* **Ngôn ngữ trong code:** Tên nghiệp vụ (class, property, bảng/cột DB, GraphQL Query/Mutation/Type, enum) viết bằng **Tiếng Việt không dấu** theo CLAUDE.md (VD: `HopDongLaoDong`, `LichLamViec`, `NghiBu`, mutation `taoHopDongLaoDong`). Từ khóa kỹ thuật thuần (`Service`, `Repository`, `Dto`, `Options`, `DbContext`, component UI `WinButton`...) giữ tiếng Anh. Nội dung hiển thị UI và thông báo lỗi trả về người dùng viết Tiếng Việt có dấu.
* **Tuyệt đối không Hardcode:** Không nhúng trực tiếp chuỗi kết nối DB, JWT Secret, tỷ lệ đóng BHXH, mức giảm trừ thuế TNCN hay số giờ ca chuẩn (`8h`) vào logic code; phải đọc từ `appsettings.json` hoặc bảng cấu hình hệ thống (`ThamSoHeThong`, có ngày hiệu lực).

---

## 2. Quy chuẩn Backend (ASP.NET Core + HotChocolate GraphQL + EF Core)

### Cấu trúc thư mục chuẩn trong `/backend`
* `/Domain/Entities`: Các class ánh xạ bảng SQL Server (kế thừa từ `BaseEntity` chứa `Id`, `NgayTao`, `NguoiTao`, `NgayCapNhat`, `NguoiCapNhat`, `DaXoa`, `RowVersion`).
* `/Domain/Enums`: Các Enum nghiệp vụ (`NhomLaoDong`, `TrangThaiHopDong`, `LoaiCa`, `NguonTangCa`, `NhomGiaoDien`).
* `/Application/Services`: Chứa toàn bộ logic nghiệp vụ (Tính công ca đêm, đối soát vân tay, tính lương). Không viết logic nghiệp vụ trong GraphQL Query/Mutation.
* `/GraphQL/Queries` & `/GraphQL/Mutations`: Chỉ làm nhiệm vụ nhận input, kiểm tra quyền (`[Authorize]`), gọi Service và trả kết quả.
* `/Infrastructure/Data`: `AppDbContext`, cấu hình `IEntityTypeConfiguration<T>`, và `DbInitializer`.

### Quy tắc Đặt tên & Kiểu dữ liệu C#
* **PascalCase:** Class, Method, Property, Enum, Namespace.
* **camelCase:** Biến cục bộ, tham số hàm. Private field dùng `_camelCase` (VD: `_dbContext`).
* **Kiểu dữ liệu tài chính & thời gian:**
  * Tiền lương, phụ cấp, thuế, hệ số: Bắt buộc dùng `decimal` (cấu hình SQL `decimal(18,2)`), tuyệt đối không dùng `float` hoặc `double`.
  * Thời gian ca làm việc & chấm công: Lưu trữ thống nhất theo chuẩn `DateTimeOffset` hoặc `DateTime` (UTC/Local rõ ràng) để xử lý chính xác ca đêm qua ngày (`Cross-midnight`).
* **Xử lý Bất đồng bộ:** Mọi thao tác I/O với Database đều phải dùng `async/await` và kết thúc tên hàm bằng `Async` (VD: `TinhLuongThangAsync`).

### Quy chuẩn GraphQL (HotChocolate)
* **Naming:** Query dùng danh từ (VD: `danhSachNhanVien`, `chiTietHopDong`, `bangCongThang`); Mutation dùng động từ + đối tượng (VD: `taoHopDongLaoDong`, `duyetDon`, `sinhLichTheoMau`). Trong C#, method resolver đặt `Get...`/`...Async` – HotChocolate tự bỏ tiền tố/hậu tố.
* **Error Handling:** Sử dụng chuẩn Payload Pattern hoặc `GraphQLException` với mã lỗi rõ ràng dạng `UPPER_SNAKE_CASE` tiếng Việt không dấu (VD: `HOP_DONG_HET_HAN`, `TRUNG_CA`, `KHONG_DU_SO_DU_PHEP`); lỗi nghiệp vụ ném `LoiNghiepVuException(ma, thongDiep)` và trả trong trường `loi` của payload để Frontend dễ bắt lỗi.

---

## 3. Quy chuẩn Frontend (Vue 3 + TypeScript + Win11 Fluent UI)

### Cấu trúc thư mục chuẩn trong `/frontend/src`
* `/views`: Các trang chính tương ứng với Route (VD: `DangNhapView.vue`, `LichLamViecView.vue`).
* `/components/ui`: Các component dùng chung theo style Win11 (`WinButton.vue`, `WinCard.vue`, `WinModal.vue`, `WinDataTable.vue`, `WinDialog.vue`).
* `/components/<module>`: Các component đặc thù của từng phân hệ (VD: `/components/hop-dong/HopDongDrawer.vue`).
* `/composables`: Logic tái sử dụng (VD: `useKiemTraPhanCa.ts`, `useDinhDangTien.ts`).
* `/stores`: Pinia stores (`useXacThucStore.ts`, `useThongBaoStore.ts`).
* `/graphql`: Tách riêng file `.graphql` hoặc `.ts` chứa các câu Query/Mutation và fragment theo từng module.
* `/types`: Định nghĩa TypeScript `interface` và `enum` khớp 100% với GraphQL Schema.

### Quy tắc Viết Code Vue 3 & TypeScript
* **Cú pháp bắt buộc:** Dùng `<script setup lang="ts">`. Không dùng Options API (`data()`, `methods:`).
* **Strict TypeScript:** Cấm dùng kiểu `any`. Mọi `props`, `emits`, biến `ref`/`reactive` và dữ liệu trả về từ GraphQL đều phải khai báo kiểu rõ ràng.
* **Quy tắc đặt tên file:**
  * Component Vue: `PascalCase.vue` (VD: `TongHopLuongCard.vue`).
  * Composable: `camelCase.ts` bắt đầu bằng `use` (VD: `useXacThuc.ts`).
  * Store Pinia: `camelCase.ts` bắt đầu bằng `use` và kết thúc bằng `Store` (VD: `useBangLuongStore.ts`).
* **Tách biệt API khỏi UI:** Không gọi trực tiếp GraphQL client bên trong thẻ `<script setup>` của View nếu logic phức tạp; nên đóng gói vào Composable hoặc Store để giữ giao diện gọn gàng.
