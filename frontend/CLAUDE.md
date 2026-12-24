# Frontend – Hotel HR (Vue 3 SPA)

Bổ sung cho `CLAUDE.md` ở root (vẫn áp dụng đầy đủ). File này chỉ chứa phần riêng của `/frontend`;
không lặp lại quy tắc chung (mã thông báo N/Q/E/W, quy trình DB → GraphQL → UI, kiểm tra build).

## Stack thực tế
Vue 3 (`<script setup lang="ts">`) · TypeScript strict · Vite · Tailwind CSS · Pinia · Vue Router ·
Apollo Client (`@vue/apollo-composable`) + GraphQL Codegen · vue-i18n (vi mặc định, en, fr) · Vitest.

Giao diện dùng **bộ component riêng `Win*`** trong `src/components/ui` theo Windows 11 Fluent.
Dự án **không dùng PrimeVue** hay thư viện UI khác – không cài thêm khi chưa được duyệt.

## Bản đồ thư mục `src/`
| Thư mục | Vai trò |
|---|---|
| `components/ui` | Bộ Win* dùng chung (export qua `components/ui/index.ts`) |
| `components/<phan-he>` | Component riêng từng phân hệ |
| `views/` | Trang theo route · `layouts/AppLayout.vue` khung ứng dụng |
| `composables/` | Gọi GraphQL + logic tái sử dụng (`useXxx.ts`) |
| `graphql/` | Query/Mutation/Fragment theo phân hệ · `graphql/generated/` do codegen sinh – **không sửa tay** |
| `stores/` | Pinia: `useXacThucStore`, `useThongBaoStore` |
| `router/`, `config/menu.ts` | Route + registry menu/quyền |
| `utils/` | Định dạng, kiểm tra form, xử lý lỗi, quyền – có unit test trong `utils/__tests__` |
| `i18n/` | Locale vi/en/fr + ánh xạ mã lỗi backend (`maThongBao.ts`) |

## Lệnh
| Việc | Lệnh (chạy trong `/frontend`) |
|---|---|
| Dev | `npm run dev` (port 5173) · xem bộ Win* tại `/thu-vien-giao-dien` (chỉ có ở dev) |
| Kiểm tra kiểu | `npm run type-check` |
| Unit test | `npm test` |
| Build (bắt buộc trước khi báo xong) | `npm run build` |
| Sinh type GraphQL | `npm run codegen` – sau mỗi lần backend xuất lại `backend/schema.graphql` |

## Skill liên quan (đã có ở root, không chép lại)
- `win11-fluent-ui` – màu, bo góc, elevation, typography Win11.
- `coding-conventions` – đặt tên, giới hạn 300 dòng, cấm `any`, cấu trúc thư mục.

## Quy tắc chi tiết của Frontend
@.claude/rules/ui-design.md
@.claude/rules/i18n.md
@.claude/rules/graphql-client.md
@.claude/rules/forms-state.md
