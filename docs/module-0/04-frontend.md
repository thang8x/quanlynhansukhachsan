# 04 – Frontend: trình tự task F1 → F7

> Thuộc [Module 0](README.md) · Stack: Vue 3 `<script setup>`, TS strict, Vite, Tailwind 4, Pinia, Vue Router, Apollo Client 3 + codegen · Giao diện: skill `win11-fluent-ui` · Bắt đầu **sau khi B6 xong** (schema mới).
> Mỗi task kết thúc bằng `npm run build` (gồm type-check).

## Tái sử dụng (đã có từ 1.1 – không viết lại)
| Có sẵn | Dùng cho |
|---|---|
| [plugins/apollo.ts](../../frontend/src/plugins/apollo.ts) – `dangKyNguonAccessToken`, `authLink` | Store gắn nguồn access token; chèn thêm error link |
| [utils/loi.ts](../../frontend/src/utils/loi.ts) – `moPayload`, `chuanHoaLoi`, `LoiUngDung`, `MA_LOI_KET_NOI` | Xử lý `{ ketQua, loi }` và lỗi mạng |
| [utils/dinhDang.ts](../../frontend/src/utils/dinhDang.ts) – `dinhDangNgay`, `dinhDangPhanTram`, `dinhDangSo` | Dashboard (`LocalDate` dạng string, không `new Date()`) |
| [composables/useDataTable.ts](../../frontend/src/composables/useDataTable.ts) – `chuanHoaTimKiem` | Tìm kiếm menu không dấu |
| [composables/useTheme.ts](../../frontend/src/composables/useTheme.ts), [useFocusTrap.ts](../../frontend/src/composables/useFocusTrap.ts) | Nút giao diện, drawer mobile |
| [stores/useThongBaoStore.ts](../../frontend/src/stores/useThongBaoStore.ts) | Toast đăng xuất/hết phiên |
| [plugins/zod.ts](../../frontend/src/plugins/zod.ts) + vee-validate | Form đăng nhập, đổi mật khẩu |
| `components/ui`: `WinButton`, `WinTextBox`, `WinCheckbox`, `WinCard`, `WinBadge`, `WinInfoBar`, `WinSkeleton`, `WinEmptyState`, `WinSpinner`, `WinDialog` | Toàn bộ màn hình |

---

## F1 – GraphQL & codegen
- [graphql/xacThuc.ts](../../frontend/src/graphql/xacThuc.ts): fragment `ThongTinNguoiDungFields` thêm `vaiTroHienThi`, `batBuocDoiMatKhau`, `nhanVienId`, `tenBoPhan`, `quyen { ma phamVi }`; thêm `DoiMatKhauMutation` (cùng dạng `ketQua { ...KetQuaDangNhapFields } loi { ... on LoiNghiepVu { ma message } }`).
- `graphql/dashboard.ts` (mới) – **4 query, mỗi khối một query** (D7):
  - `DashboardPhamVi` → `tongQuanDashboard { phamVi nhomGiaoDien }`
  - `DashboardKpi` → `tongQuanDashboard { kpiNhanSu { … theoBoPhan { ten soLuong } theoNhomLaoDong { ten soLuong } } theCaNhan { … } }`
  - `DashboardCanhBao` → `tongQuanDashboard { canhBaoHopDong { daTrienKhai soNgayCanhBao danhSach { loai mucDo nhanVienId hoTen boPhan noiDung ngayHetHan } } }`
  - `DashboardHangCho` → `tongQuanDashboard { hangChoDuyet { daTrienKhai cheDo tongSo theoLoai { loai soLuong } danhSach { id loai tieuDe nguoiGui ngayGui hanDuyet trangThai } } }`
- `npm run codegen`; kiểm tra kiểu: `ngayHetHan`/`hanDuyet` = `string` (LocalDate), `ngayGui` = `string` (DateTime), `tyLeNghiViec` = `number` (Decimal); `kpiNhanSu`, `theCaNhan`, `hangChoDuyet` **nullable**.
- Cache Apollo: `typePolicies.TongQuanDashboard.keyFields = []` (singleton) + `merge: true` để 4 query gộp an toàn.

**Xong khi**: codegen không lỗi, `generated/` commit, CI check khớp schema xanh.

---

## F2 – Phiên đăng nhập & quyền

### `services/phienDangNhap.ts` (mới, không phụ thuộc Vue)
| Hàm | Mô tả |
|---|---|
| `luuRefreshToken(token, ghiNho)` | `ghiNho` ⇒ `localStorage`, ngược lại `sessionStorage`; xóa ở nơi còn lại. Khóa `hotelhr.refreshToken`. Mọi truy cập bọc try/catch |
| `docRefreshToken()` | Ưu tiên `sessionStorage`, rồi `localStorage` |
| `xoaPhien()` | Xóa cả hai |
| `voiKhoaLamMoi(fn)` | `navigator.locks.request('hotelhr-lam-moi-token', fn)`; fallback khóa `localStorage` TTL 10s nếu không có Web Locks |
| `kenhPhien` | `BroadcastChannel('hotelhr-phien')` – sự kiện `dang-xuat`, `token-moi` |

### `stores/useXacThucStore.ts` (mới, Pinia setup store)
- **State**: `accessToken` (chỉ bộ nhớ), `hetHanLuc`, `nguoiDung: ThongTinNguoiDungFieldsFragment | null`, `trangThai: 'chua-khoi-tao' | 'dang-khoi-tao' | 'da-dang-nhap' | 'chua-dang-nhap'`.
- **Getter**: `daDangNhap`, `batBuocDoiMatKhau`, `quyenTheoMa: Map<string, PhamViDuLieu>`.
- **Action**:
  - `khoiTao()` – chạy **một lần** (memo promise); có refresh token ⇒ `lamMoi()`; ngược lại `chua-dang-nhap`. Router guard `await` hàm này.
  - `dangNhap(tenDangNhap, matKhau, ghiNho)` – gọi `DangNhapMutation` → `moPayload` → `apDungKetQua`.
  - `lamMoi()` – single-flight trong tab (`let dangLamMoi: Promise | null`) + `voiKhoaLamMoi`: trong khóa **đọc lại** refresh token từ storage (tab khác có thể vừa xoay) rồi mới gọi `LamMoiTokenMutation`.
  - `doiMatKhau(cu, moi)` – `DoiMatKhauMutation` → `apDungKetQua`.
  - `dangXuat({ goiServer = true })` – gọi `DangXuatMutation` (bỏ qua lỗi), `xoaPhien()`, `apolloClient.clearStore()`, phát `dang-xuat` qua kênh, reset state.
  - `apDungKetQua(kq)` – lưu token, `nguoiDung`, đặt **hẹn giờ làm mới** tại `hetHanLuc − 60s` (tối thiểu 5s).
- Đăng ký `dangKyNguonAccessToken(() => accessToken.value)` khi tạo store.
- Lắng nghe kênh: `dang-xuat` ⇒ `dangXuat({ goiServer: false })` + `router.replace('/dang-nhap')`.

### `composables/useQuyen.ts` (mới)
```ts
const THU_TU: Record<PhamViDuLieu, number> = { CA_NHAN: 0, BO_PHAN: 1, TOAN_KHACH_SAN: 2 }
coQuyen(ma: string, toiThieu?: PhamViDuLieu): boolean
thoaMan(dk: DieuKienTruyCap): boolean   // OR các mã quyền; phạm vi rộng nhất ≥ toiThieu; nhom; canNhanVien
```
Hàm thuần `thoaMan(dk, nguoiDung)` tách riêng trong `utils/quyen.ts` để router guard dùng được ngoài component.

**Xong khi**: đăng nhập rồi F5 vẫn giữ phiên; bỏ *Ghi nhớ* rồi đóng tab → mất phiên.

---

## F3 – Apollo tự làm mới token
[plugins/apollo.ts](../../frontend/src/plugins/apollo.ts): `from([errorLink, authLink, httpLink])`.
- `errorLink` (`@apollo/client/link/error`): nếu `graphQLErrors` có `extensions.code === 'AUTH_NOT_AUTHENTICATED'` và operation **không** phải `LamMoiToken`/`DangNhap` và chưa thử lại (`context.daThuLai`) ⇒ `fromPromise(store.lamMoi())` → `forward(operation)` với `daThuLai = true`.
- `lamMoi()` thất bại ⇒ `store.dangXuat({ goiServer: false })`, toast `REFRESH_TOKEN_KHONG_HOP_LE`, `router.replace({ name: 'dang-nhap', query: { quayLai: route.fullPath } })`.
- Đảo phụ thuộc vòng (store ↔ apollo): apollo export `dangKyXuLyHetPhien(fn)` giống `dangKyNguonAccessToken`.
- `AUTH_NOT_AUTHORIZED` **không** làm mới token – để view xử lý (hiện lỗi/403).

**Xong khi**: đặt `Jwt:AccessTokenPhut=1` ở dev, để yên > 1 phút rồi thao tác ⇒ request thành công, không bị đá ra.

---

## F4 – Router & guard
[router/index.ts](../../frontend/src/router/index.ts), [types/router.d.ts](../../frontend/src/types/router.d.ts)

**Cây route**
```
/dang-nhap                 DangNhapView           meta { congKhai, chiKhach }
/doi-mat-khau              DoiMatKhauView         meta { khongLayout? }        (bắt buộc: không layout; tự nguyện: trong layout – dùng 1 view, prop cheDo)
/  AppLayout
 ├─ ''                     DashboardView          meta { dieuKien: menu 'tong-quan' }
 ├─ he-thong/thong-tin     ThongTinHeThongView
 ├─ 403                    KhongCoQuyenView
 └─ (tự sinh) mọi MucMenu trangThai 'sap-co' → SapCoView, props { mucMenu }
/thu-vien-giao-dien        (dev, có sẵn)
/:duongDan(.*)*            KhongTimThayView (có sẵn)
```
- `RouteMeta` đổi `nhomGiaoDien?: NhomGiaoDien[]` → `dieuKien?: DieuKienTruyCap` (kiểu import từ `config/menu.ts`) + `chiKhach?: boolean`.
- Route của mục menu lấy `meta.dieuKien` **từ registry** (không khai báo lại).

**Thứ tự guard** (`router.beforeEach`):
1. `await store.khoiTao()`.
2. `meta.congKhai`: nếu `chiKhach` và đã đăng nhập ⇒ về `quayLai` hợp lệ hoặc `/`. Ngược lại cho qua.
3. Chưa đăng nhập ⇒ `{ name: 'dang-nhap', query: { quayLai: to.fullPath } }`.
4. `batBuocDoiMatKhau` và `to.name !== 'doi-mat-khau'` ⇒ `/doi-mat-khau`.
5. `meta.dieuKien` không thỏa ⇒ `{ name: 'khong-co-quyen' }` (giữ URL gốc trong `query.tu` để hiển thị).
6. Cho qua.

**Chống open redirect**: `laDuongDanNoiBo(s)` – chỉ chấp nhận chuỗi bắt đầu bằng `/` và **không** bắt đầu bằng `//` hoặc `/\`; sai ⇒ `/`.

**Xong khi**: kịch bản điều hướng trong [05](05-kiem-thu-nghiem-thu.md#2-kịch-bản-phiên--điều-hướng) đạt.

---

## F5 – Registry menu & layout
- `config/menu.ts` – registry theo [02-cau-truc-menu.md](02-cau-truc-menu.md#2-mô-hình-dữ-liệu-registry); export thêm `taoRouteSapCo()` dùng trong router và `layMenuHienThi(nguoiDung)`.
- `layouts/AppLayout.vue` – grid: title bar 48px trên, sidebar trái, `<main>` cuộn độc lập (`overflow-y-auto`, `h-[calc(100dvh-48px)]`); tiêu đề trang 24px từ `route.meta.tieuDe`.
- `components/layout/`:
  | Component | Trách nhiệm |
  |---|---|
  | `AppTitleBar.vue` | ☰, logo + `VITE_TEN_KHACH_SAN`, nút giao diện (`useTheme`), avatar → `FlyoutTaiKhoan` |
  | `AppSidebar.vue` | 3 chế độ: `day-du` (260px) / `thu-gon` (48px icon + tooltip) / `drawer` (overlay, `useFocusTrap`, Esc đóng); Acrylic `backdrop-filter: blur(20px) saturate(125%)`; nhóm `tren` + cụm `chan` |
  | `SidebarMucMenu.vue` | Một mục: icon lucide `stroke-width="1.75"`, vạch active 3×16px, badge "Sắp có"/đếm, `aria-current` |
  | `SidebarTimKiem.vue` | Ô tìm, `Ctrl+K` / `/`, ↑↓ Enter, highlight, dùng `chuanHoaTimKiem` |
  | `FlyoutTaiKhoan.vue` | Họ tên, tên đăng nhập, `vaiTroHienThi`, `tenBoPhan`; Đổi mật khẩu; Đăng xuất (xác nhận bằng `WinDialog`) |
- `composables/useCheDoSidebar.ts` – theo `matchMedia` (≥1280 / 768–1279 / <768) + trạng thái người dùng (localStorage, try/catch).

**Xong khi**: 6 tài khoản demo thấy đúng ma trận ở [02 §5](02-cau-truc-menu.md#5-ma-trận-kiểm-chứng-vai-trò--menu); 3 bề rộng hiển thị đúng.

---

## F6 – Các màn hình
| View | Điểm chính |
|---|---|
| `views/xac-thuc/DangNhapView.vue` | Wireframe [01 §3](01-phan-tich-ux.md#3-màn-hình-đăng-nhập-dang-nhap); zod: 2 trường bắt buộc; `autocomplete`; Caps Lock (`getModifierState`); lỗi → `WinInfoBar` `aria-live="polite"`; footer `PhienBanHeThongQuery` (lỗi thì ẩn) |
| `views/xac-thuc/DoiMatKhauView.vue` | Prop/route query `cheDo: 'bat-buoc' \| 'tu-nguyen'`; checklist realtime dùng **cùng** schema zod với submit; map lỗi BE vào trường tương ứng; thành công → toast + điều hướng |
| `views/KhongCoQuyenView.vue` | Thông điệp 403 + nút "Về Tổng quan" |
| `views/SapCoView.vue` | Nhận `mucMenu`: icon lớn, tên, "sẽ có ở giai đoạn {moc}", mô tả ngắn từ registry (`moTa?` tùy chọn) |
| `views/he-thong/ThongTinHeThongView.vue` | `PhienBanHeThongQuery`: tên ứng dụng, phiên bản, môi trường (badge: Development = `warning`, Production = `success`), giờ máy chủ (`dinhDangNgayGio`) |

Microcopy: bảng [01 §8](01-phan-tich-ux.md#8-microcopy--thông-điệp) – đặt hằng trong `utils/thongDiep.ts` để tái dùng.

---

## F7 – Dashboard
- `views/DashboardView.vue` thay `TrangChuView.vue` (đã xóa file cũ, route `''` trỏ view mới).
- Header: lời chào theo giờ, `dinhDangNgay` hôm nay + thứ, chip phạm vi (`DashboardPhamVi`: `TOAN_KHACH_SAN` → "Toàn khách sạn", `BO_PHAN` → "Bộ phận: {tenBoPhan ?? 'của bạn'}", `CA_NHAN` → "Cá nhân").
- `components/dashboard/`:
  | Component | Query | Ghi chú |
  |---|---|---|
  | `KhoiKpiNhanSu.vue` | `DashboardKpi` | 4 thẻ; `tyLeNghiViec` qua `dinhDangPhanTram`; null ⇒ không render |
  | `KhoiTheCaNhan.vue` | `DashboardKpi` (cùng query, Apollo dedupe) | null ⇒ không render |
  | `KhoiCoCauNhanSu.vue` | `DashboardKpi` | Thanh ngang CSS thuần; chỉ khi `daTrienKhai` |
  | `KhoiCanhBaoHopDong.vue` | `DashboardCanhBao` | Badge theo `mucDo`; tối đa 5 dòng + "Xem tất cả" (M3) |
  | `KhoiHangChoDuyet.vue` | `DashboardHangCho` | Tiêu đề theo `cheDo`; chip `theoLoai`; null ⇒ không render; nút Duyệt/Từ chối ẩn đến M4 |
  | `KhoiLoiTat.vue` | – | Lọc registry `loiTat && trangThai==='san-sang' && thoaMan` ; rỗng ⇒ không render |
  | `KhungKhoi.vue` | – | Vỏ chung: `WinCard` + tiêu đề + slot; props `dangTai`, `loi`, `daTrienKhai`, `thongDiepChuaTrienKhai`; tự hiện `WinSkeleton` / `WinEmptyState` / `WinInfoBar` + *Thử lại* (`refetch`) |
- Thứ tự khối theo `nhomGiaoDien` (bảng [01 §6.1](01-phan-tich-ux.md#61-biến-thể-theo-nhóm-giao-diện)); TBP trên mobile đưa Hàng chờ lên đầu (CSS `order`).
- Query dùng `errorPolicy: 'all'`, `fetchPolicy: 'cache-and-network'`.

**Xong khi**: mỗi khối có đủ 4 trạng thái (tải / chưa triển khai / rỗng / lỗi), lỗi một khối (giả lập bằng chặn request trong DevTools) không ảnh hưởng khối khác.

---

## Cấu trúc thư mục sau Module 0
```
frontend/src/
├─ config/menu.ts
├─ composables/{useQuyen,useCheDoSidebar}.ts
├─ graphql/{xacThuc,heThong,dashboard}.ts
├─ layouts/AppLayout.vue
├─ components/layout/{AppTitleBar,AppSidebar,SidebarMucMenu,SidebarTimKiem,FlyoutTaiKhoan}.vue
├─ components/dashboard/{KhungKhoi,KhoiKpiNhanSu,KhoiTheCaNhan,KhoiCoCauNhanSu,KhoiCanhBaoHopDong,KhoiHangChoDuyet,KhoiLoiTat}.vue
├─ services/phienDangNhap.ts
├─ stores/useXacThucStore.ts
├─ utils/{quyen,thongDiep}.ts
└─ views/{DashboardView,KhongCoQuyenView,SapCoView}.vue, views/xac-thuc/*, views/he-thong/*
```
