# Frontend – Hotel HR

Vue 3 (`<script setup>`) · TypeScript strict · Vite · TailwindCSS v4 · Vue Router · Pinia · Apollo Client 3 + `@vue/apollo-composable` · vee-validate + zod · `lucide-vue-next`.
Giao diện theo skill **win11-fluent-ui** (Mica/Acrylic, accent `#0067C0`, Segoe UI Variable) – bộ component `Win*` tự dựng, không dùng thư viện UI ngoài.

## Chạy local

Yêu cầu Node.js ≥ 20.19. Backend chạy ở `http://localhost:5188` (xem `backend/README.md`); Vite proxy `/graphql` sang đó nên không cần cấu hình CORS khi dev.

```bash
npm install
npm run dev          # http://localhost:5173
```

- Thư viện giao diện (chỉ dev): http://localhost:5173/thu-vien-giao-dien – xem mọi component ở chế độ Sáng/Tối.
- Ghi đè cấu hình bằng `.env.local`: `VITE_GRAPHQL_URL`, `VITE_TEN_KHACH_SAN`, `VITE_API_PROXY_TARGET`.

| Việc | Lệnh |
|---|---|
| Sinh type GraphQL từ `../backend/schema.graphql` | `npm run codegen` |
| Kiểm tra type | `npm run type-check` |
| Build (gồm type-check) | `npm run build` |

## Cấu trúc `src/`

```
assets/main.css        Design token Win11 (biến --win-*, Light/Dark) → utility Tailwind: bg-mica, bg-card, border-stroke, text-fg, bg-accent…
components/ui/         Component dùng chung Win* (import từ '@/components/ui')
components/thu-vien/   Mẫu minh họa cho trang Thư viện giao diện
components/<module>/   Component đặc thù phân hệ (hop-dong/, nhan-vien/…)
composables/           useDataTable, useFocusTrap, useTheme…
graphql/               Query/Mutation theo module (xacThuc.ts, heThong.ts); generated/ = output codegen (không sửa tay)
plugins/               apollo.ts (client + header Authorization), zod.ts (thông điệp lỗi tiếng Việt)
router/                Route + meta (tieuDe, congKhai, nhomGiaoDien)
stores/                Pinia: useThongBaoStore (toast)…
types/                 graphql.ts (re-export type sinh tự động), ui.ts (TableColumn, SortState…), router.d.ts
utils/                 dinhDang.ts (tiền VND, dd/MM/yyyy), loi.ts (moPayload, chuanHoaLoi)
views/                 Trang theo route (XxxView.vue)
```

## Quy ước

- **GraphQL**: viết operation bằng `graphql(\`...\`)` từ `@/graphql/generated`, chạy `npm run codegen` → có type đầy đủ. Scalar: `DateTime`/`LocalDate`/`LocalTime` → `string`, `Decimal` → `number`. CI chạy lại codegen và báo lỗi nếu `generated/` lệch schema.
- **Lỗi**: mutation trả `{ ketQua, loi }` → dùng `moPayload(data.xxx)` (ném `LoiUngDung { ma, message }`); lỗi Apollo/mạng → `chuanHoaLoi(e)`. UI hiển thị `message` (backend đã trả tiếng Việt), có thể ghi đè theo mã trong `utils/loi.ts`.
- **Ngày giờ**: luôn hiển thị qua `dinhDangNgay`/`dinhDangNgayGio`; `LocalDate` được parse thủ công để không lệch ngày theo múi giờ. Gửi lên dùng `sangLocalDate(date)`.
- **Đặt tên**: API của component `Win*` (props/emits/slots, type trong `types/ui.ts`) bằng tiếng Anh vì là thành phần kỹ thuật; logic nghiệp vụ, store, tiện ích định dạng bằng tiếng Việt không dấu; nội dung hiển thị tiếng Việt có dấu.

## Component `@/components/ui`

| Component | Dùng cho | Điểm chính |
|---|---|---|
| `WinButton` | Nút | `variant` accent/standard/subtle/danger, `size`, `icon`, `loading` (chặn bấm lặp), `iconOnly` + `ariaLabel` |
| `WinTextBox` | Ô nhập | `v-model`, `label`, `hint`, `error`, `icon`, `clearable`; `type="password"` có nút hiện/ẩn; emit `enter` |
| `WinCheckbox` | Ô chọn | `v-model` boolean, `label` |
| `WinCard` | Layer card | `title`, `subtitle`, `icon`, `padding`; slot `actions`, `footer` |
| `WinBadge` | Trạng thái | `variant` success/warning/danger/info/accent/brass/neutral, `dot`, `icon` |
| `WinDataTable` | Bảng | `columns: TableColumn<T>[]`, `rows`, `rowKey`, `v-model:sort/page/page-size`, `total`, `loading` (skeleton); slot `toolbar`, `cell-<key>`, `empty` |
| `WinPagination` | Phân trang | Dùng sẵn trong bảng; dùng riêng được |
| `WinModal` | Hộp thoại chung | `v-model:open`, `title`, `size`, `persistent`; Esc/nền để đóng, giữ focus, khóa cuộn; slot `footer` |
| `WinDialog` | Xác nhận | `title`, `message`, `tone="danger"`, `loading`; emit `confirm`/`cancel` |
| `WinEmptyState` | Không có dữ liệu | `title`, `description`, `icon`, `compact`; slot `action` |
| `WinSkeleton` | Đang tải | `shape` text/rect/circle, `lines`, `width`, `height` |
| `WinInfoBar` | Thông báo nội tuyến | `severity`, `title`, `message`, `closable` |
| `WinSpinner` | ProgressRing | `size` |
| `WinToastHost` | Toast | Đã gắn trong `App.vue`; gọi `useThongBaoStore().thanhCong(...)` |

Bảng phía client: `const { search, sort, page, pageSize, total, pageRows } = useDataTable(rows, { columns })` – tìm kiếm không phân biệt dấu (“nguyen” khớp “Nguyễn”).
