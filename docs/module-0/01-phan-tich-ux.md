# 01 – Phân tích UX/UI: Đăng nhập · Khung ứng dụng · Dashboard

> Thuộc [Module 0](README.md) · Chuẩn giao diện: skill `win11-fluent-ui` (Mica/Acrylic, accent `#0067C0`, Segoe UI Variable, icon `lucide-vue-next` stroke 1.75)

## 1. Người dùng & bối cảnh sử dụng

| Persona | Nhóm giao diện | Thiết bị chính | Việc cần làm ngay sau đăng nhập | Hệ quả thiết kế |
|---|---|---|---|---|
| **HR** (chị Nhân Sự) | `QUAN_TRI` | Desktop, màn 1080p, cả ngày | Xem HĐ sắp hết hạn, đơn chờ, biến động nhân sự trong tháng | Dashboard dày thông tin, menu đầy đủ, tìm nhanh bằng bàn phím (Ctrl+K) |
| **Admin** | `QUAN_TRI` | Desktop, thỉnh thoảng | Quản trị tài khoản, cấu hình | Cụm "Hệ thống" ở chân sidebar, tách khỏi nghiệp vụ |
| **Trưởng bộ phận** (anh Trưởng ca) | `QUAN_LY` | **Điện thoại** giữa ca, máy trạm quầy | Duyệt đơn, xem lịch ca bộ phận | Hàng chờ duyệt đặt cao, nút Duyệt/Từ chối ≥ 44px, layout 1 cột mobile |
| **GM / Kế toán** | `QUAN_LY` | Laptop | Xem tổng quan toàn KS, duyệt bảng lương/OT vượt mức | KPI toàn khách sạn, hàng chờ cấp 2 |
| **Nhân viên** (chị Lễ tân) | `NHAN_VIEN` | **Điện thoại**, ít khi dùng | Xem ca tuần này, số dư phép, gửi đơn | Thẻ cá nhân to, ít mục menu, lối tắt "Gửi đơn" |

Nguyên tắc rút ra:
1. **Một khung, nhiều mật độ**: cùng layout nhưng nội dung lọc theo quyền – không làm 3 ứng dụng riêng.
2. **Mobile-first cho TBP & NV**, desktop-dense cho HR/Kế toán.
3. **Không bao giờ hiện thứ người dùng không bấm được** – trừ mục "Sắp có" (có chủ đích, để người dùng biết lộ trình).

## 2. Luồng người dùng

### 2.1 Đăng nhập & điều hướng ban đầu
```mermaid
flowchart TD
    A[Mở ứng dụng / route bất kỳ] --> B{Có refresh token<br/>trong storage?}
    B -- Không --> L[/dang-nhap?quayLai=route/]
    B -- Có --> C[lamMoiToken]
    C -- Lỗi --> X[Xóa phiên] --> L
    C -- OK --> D{batBuocDoiMatKhau?}
    L --> E[Nhập tên đăng nhập + mật khẩu] --> F[dangNhap]
    F -- DANG_NHAP_THAT_BAI / TAI_KHOAN_BI_KHOA --> G[InfoBar lỗi, giữ tên đăng nhập,<br/>xóa mật khẩu, focus ô mật khẩu] --> E
    F -- OK --> D
    D -- Có --> P[/doi-mat-khau<br/>không menu, chỉ có Đăng xuất/]
    P -- doiMatKhau OK --> R
    D -- Không --> R{quayLai hợp lệ<br/>và có quyền?}
    R -- Có --> Q[Trang quayLai]
    R -- Không --> H[Dashboard /]
```

### 2.2 Phiên làm việc
```mermaid
sequenceDiagram
    participant UI as Tab A
    participant L as Web Lock
    participant S as Storage
    participant BE as GraphQL
    Note over UI: Hẹn giờ: trước hạn access token 60s
    UI->>L: request("hotelhr-lam-moi-token")
    L-->>UI: cấp khóa
    UI->>S: đọc refresh token mới nhất
    UI->>BE: lamMoiToken(refreshToken)
    BE-->>UI: cặp token mới
    UI->>S: ghi refresh token mới
    UI->>L: nhả khóa
    Note over UI,BE: Request bị AUTH_NOT_AUTHENTICATED → dùng chung 1 lần làm mới (single-flight) rồi thử lại 1 lần
```
- **Đăng xuất** ở tab A → gọi `dangXuat`, xóa storage, phát `BroadcastChannel('hotelhr-phien')` → tab B xóa phiên, về `/dang-nhap`.
- **Ghi nhớ đăng nhập** bỏ chọn → refresh token ở `sessionStorage`: mở tab mới phải đăng nhập lại (chấp nhận, ghi chú dưới checkbox: *"Chỉ chọn trên máy cá nhân"*).
- **Truy cập trái quyền** (gõ URL) → trang 403 với nút "Về Tổng quan"; **không** đá ra trang đăng nhập.

### 2.3 Tình huống lỗi phiên
| Tình huống | Hành vi |
|---|---|
| Refresh token hết hạn / bị thu hồi | Toast "Phiên đã hết hạn, vui lòng đăng nhập lại" → `/dang-nhap?quayLai=<route hiện tại>` |
| Mất mạng khi đang làm mới | Không xóa phiên; InfoBar trên cùng "Mất kết nối máy chủ – đang thử lại", thử lại theo backoff 2s/5s/10s |
| Tài khoản bị vô hiệu hóa giữa phiên | Lần làm mới kế tiếp thất bại → như dòng 1 |

## 3. Màn hình Đăng nhập (`/dang-nhap`)

```
┌──────────────────────────────────────────────────────────────────────┐
│  Nền Mica #F3F3F3 + ảnh/gradient thương hiệu KS mờ 8% (góc phải dưới)│
│                                                                      │
│               ┌────────────────────────────────────┐                 │
│               │  [Logo]  Tên khách sạn              │  card 400px    │
│               │          Hệ thống Quản lý Nhân sự   │  bo 8px        │
│               │                                    │  bóng 0 8 32   │
│               │  ┌ InfoBar lỗi (ẩn khi không lỗi) ┐ │  aria-live     │
│               │  └────────────────────────────────┘ │                │
│               │  Tên đăng nhập                      │                │
│               │  [_______________________________]  │ autofocus      │
│               │  Mật khẩu                           │                │
│               │  [___________________________ 👁 ]  │ hiện/ẩn        │
│               │  ⚠ Caps Lock đang bật               │ chỉ khi bật    │
│               │  ☐ Ghi nhớ đăng nhập                │                │
│               │     Chỉ chọn trên máy cá nhân       │ chữ phụ 12px   │
│               │  [        Đăng nhập        ]        │ accent, 40px   │
│               │  Quên mật khẩu? Liên hệ phòng Nhân sự│               │
│               └────────────────────────────────────┘                 │
│                        Hotel HR · v1.0.0 · Development               │
└──────────────────────────────────────────────────────────────────────┘
```
- Tên khách sạn & logo: `VITE_TEN_KHACH_SAN`, `/logo.svg` (đã dùng `VITE_TEN_KHACH_SAN` trong router).
- Footer gọi `phienBanHeThong` (không cần đăng nhập); lỗi thì ẩn footer, không báo lỗi.
- Nút *Đăng nhập*: disabled khi thiếu trường; khi gửi → spinner + chữ "Đang đăng nhập…", chặn bấm lặp; Enter ở bất kỳ ô nào đều gửi.
- Sai thông tin: giữ tên đăng nhập, xóa mật khẩu, focus lại ô mật khẩu, rung nhẹ card (≤ 200ms, tắt khi `prefers-reduced-motion`).
- Mobile (< 480px): card full-width, bỏ bóng, lề 16px.

## 4. Màn hình Đổi mật khẩu (`/doi-mat-khau`)
Dùng cho 2 ngữ cảnh: **bắt buộc** (sau đăng nhập, không có menu) và **tự nguyện** (từ flyout tài khoản – hiển thị trong layout).

```
┌────────────────────────────────────────┐
│  Đổi mật khẩu                           │  tiêu đề 24px
│  ┌ InfoBar (bắt buộc): Đây là lần đăng ┐│  severity=warning
│  │ nhập đầu / mật khẩu vừa được đặt lại│
│  └─────────────────────────────────────┘│
│  Mật khẩu hiện tại   [______________👁] │
│  Mật khẩu mới        [______________👁] │
│   ✓ Ít nhất 8 ký tự                     │  checklist realtime
│   ✓ Có chữ hoa  ✓ Có chữ thường ○ Có số │  ✓ xanh #107C10 / ○ xám
│   ○ Khác mật khẩu hiện tại              │
│  Nhập lại mật khẩu   [______________👁] │
│  [  Đổi mật khẩu  ]   [ Đăng xuất ]     │  Đăng xuất chỉ ở chế độ bắt buộc
└────────────────────────────────────────┘
```
- Thành công: toast "Đã đổi mật khẩu. Các thiết bị khác đã được đăng xuất." → chuyển `quayLai` hoặc Dashboard.

## 5. Khung ứng dụng (sau đăng nhập)

```
┌──────────────────────────────────────────────────────────────────────────┐
│ ☰ [Logo] Tên khách sạn                          🌓   🔔   (TN) Trần T.N ▾ │ Title bar 48px, Acrylic
├───────────────────────┬──────────────────────────────────────────────────┤
│ 🔍 Tìm chức năng  ⌃K  │  Tổng quan                                       │ Tiêu đề 24px semibold
│                       │  Chào buổi sáng, Trần Thị Nhân Sự                │
│ ▍⊞ Tổng quan          │  Thứ Năm, 17/12/2026 · [Toàn khách sạn]          │ chip phạm vi
│                       │ ┌──────────────────────────────────────────────┐ │
│ CÁ NHÂN               │ │                                              │ │
│   👤 Hồ sơ của tôi Sắp│ │          Vùng nội dung – cuộn độc lập        │ │
│ NHÂN SỰ               │ │                                              │ │
│   👥 Nhân viên    Sắp │ │                                              │ │
│   …                   │ │                                              │ │
│                       │ └──────────────────────────────────────────────┘ │
│ ───────────────────── │                                                  │
│ HỆ THỐNG              │                                                  │
│   ⓘ Thông tin hệ thống│                                                  │
└───────────────────────┴──────────────────────────────────────────────────┘
  Sidebar 260px Acrylic                    nền Mica, padding 24px (mobile 16px)
```
- **Title bar**: ☰ (thu/mở sidebar), logo + tên KS, nút giao diện Sáng/Tối/Hệ thống (`useTheme`), chuông thông báo (M0: ẩn – bật từ M4), avatar chữ cái đầu + tên rút gọn → **flyout tài khoản**: họ tên, tên đăng nhập, vai trò (tên hiển thị), bộ phận (nếu có) · *Đổi mật khẩu* · *Đăng xuất*.
- **Sidebar**: chi tiết ở [02-cau-truc-menu.md](02-cau-truc-menu.md).
- **Vùng nội dung**: tiêu đề trang 24px lấy từ `route.meta.tieuDe`; trang con (từ M2) có breadcrumb 12px phía trên tiêu đề.

## 6. Dashboard (`/`)

### 6.1 Biến thể theo nhóm giao diện
**Quản trị (HR/Admin) & Quản lý toàn KS (GM, Kế toán)**
```
Chào buổi sáng, … · Thứ Năm, 17/12/2026 · [Toàn khách sạn]
┌──────────┐┌──────────┐┌──────────┐┌──────────┐
│Đang làm  ││Mới tháng ││Nghỉ việc ││Thử việc  │   KPI 4 thẻ (≥1280: 4 cột · 768: 2 cột · <768: 2 cột nhỏ)
│   128    ││    5     ││ 2 · 1,6% ││    9     │
└──────────┘└──────────┘└──────────┘└──────────┘
┌──────────────────────────┐┌────────────────────────┐
│ Cảnh báo hợp đồng (7)    ││ Hàng chờ duyệt (12)    │   2 cột ≥1024, 1 cột dưới
│ [Sắp hết] Nguyễn A · HĐ… ││ Nghỉ phép 5 · OT 4 ... │
│ [Đã hết]  Trần B · ATTP  ││ • Đơn nghỉ – Lê C  [✓][✕]│
└──────────────────────────┘└────────────────────────┘
┌──────────────────────────┐┌────────────────────────┐
│ Cơ cấu nhân sự           ││ Lối tắt                │
│ theo bộ phận / BO–Xoay ca││ [+ Nhân viên] [Duyệt đơn]│
└──────────────────────────┘└────────────────────────┘
```
**Trưởng bộ phận**: giống trên, chip phạm vi = *"Bộ phận: Lễ tân"*; trên mobile thứ tự **Hàng chờ duyệt → KPI → Cảnh báo** (việc cần làm lên trước).

**Nhân viên**
```
Chào buổi sáng, Phạm Thị Lễ Tân · [Cá nhân]
┌──────────────────────────────────────────────┐
│ Thẻ cá nhân: Lễ tân · Nhân viên lễ tân        │
│ Vào làm 01/03/2024 · Phép còn 8 ngày · Bù 4h  │
└──────────────────────────────────────────────┘
┌──────────────────────┐┌───────────────────────┐
│ Đơn của tôi          ││ HĐ & chứng chỉ của tôi│
└──────────────────────┘└───────────────────────┘
Lối tắt: [Gửi đơn nghỉ] [Lịch của tôi] [Phiếu lương]
```

### 6.2 Các khối
| Khối | Hiển thị khi | Nguồn | Tương tác |
|---|---|---|---|
| **Lời chào + chip phạm vi** | Luôn | `toi` + `tongQuanDashboard.phamVi` | Lời chào theo giờ máy khách: < 11h sáng, < 13h trưa, < 18h chiều, còn lại tối |
| **KPI nhân sự** | `kpiNhanSu != null` | `kpiNhanSu` | Bấm thẻ → danh sách NV đã lọc (từ M2) |
| **Thẻ cá nhân** | `theCaNhan != null` | `theCaNhan` | Bấm → Hồ sơ của tôi (M2) |
| **Cảnh báo hợp đồng** | Luôn | `canhBaoHopDong` | Badge `#FFF4CE/#9D5D00` *Sắp hết*, đỏ *Đã hết*; tối đa 5 dòng + "Xem tất cả" |
| **Hàng chờ duyệt / Đơn của tôi** | Luôn | `hangChoDuyet.cheDo` quyết định tiêu đề | Chip đếm theo loại; Duyệt/Từ chối nhanh (từ M4) |
| **Cơ cấu nhân sự** | `kpiNhanSu.daTrienKhai` | `theoBoPhan`, `theoNhomLaoDong` | Thanh ngang, không cần thư viện biểu đồ |
| **Lối tắt** | Có ≥ 1 lối tắt đủ quyền | Registry menu (`loiTat: true`) | Mục "Sắp có" không hiện ở lối tắt |

### 6.3 Trạng thái của mọi khối
| Trạng thái | Hiển thị |
|---|---|
| Đang tải | `WinSkeleton` đúng hình dạng nội dung (thẻ số, 3 dòng danh sách) |
| `daTrienKhai = false` | `WinEmptyState` icon mờ + "Dữ liệu sẽ có khi triển khai phân hệ *Hợp đồng* (M3)" |
| Rỗng thật (`daTrienKhai = true`, 0 mục) | Thông điệp tích cực: "Không có hợp đồng nào sắp hết hạn 🎉" (không emoji trong bản in) |
| Lỗi | Nội dung khối thay bằng `WinInfoBar` error "Không tải được khối này" + nút *Thử lại* (chỉ refetch khối đó) |

## 7. Responsive & Accessibility

| Bề rộng | Sidebar | Dashboard |
|---|---|---|
| ≥ 1280px | Đầy đủ 260px, ghim | KPI 4 cột, khối 2 cột |
| 768–1279px | Thanh icon 48px (tooltip tên mục), ☰ mở rộng dạng overlay | KPI 2 cột, khối 2 cột từ 1024px |
| < 768px | Ẩn; ☰ mở drawer overlay + lớp phủ, đóng khi chọn mục / Esc / vuốt | 1 cột, KPI 2×2 |

- Trạng thái thu/mở sidebar lưu `localStorage` (try/catch).
- Bàn phím: `Ctrl+K` / `/` focus ô tìm; ↑↓ duyệt kết quả, Enter mở; Tab thứ tự hợp lý; focus ring 2px accent.
- `aria-current="page"` cho mục active; drawer mobile dùng `useFocusTrap` có sẵn.
- Form: `autocomplete="username"` / `current-password` / `new-password`; label gắn `for`; lỗi gắn `aria-describedby`.
- Tương phản badge đạt WCAG AA (bảng màu skill `win11-fluent-ui`); vùng chạm ≥ 44px trên mobile.
- Tôn trọng `prefers-reduced-motion` (tắt rung, tắt trượt drawer).

## 8. Microcopy & thông điệp

| Mã / tình huống | Nơi hiện | Thông điệp |
|---|---|---|
| `DANG_NHAP_THAT_BAI` | InfoBar form đăng nhập | Tên đăng nhập hoặc mật khẩu không đúng. |
| `TAI_KHOAN_BI_KHOA` | InfoBar | Tài khoản tạm khóa 15 phút do đăng nhập sai 5 lần. Vui lòng thử lại sau hoặc liên hệ phòng Nhân sự. |
| `REFRESH_TOKEN_KHONG_HOP_LE` | Toast + trang đăng nhập | Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại. |
| `LOI_KET_NOI` | InfoBar | Không kết nối được máy chủ. Kiểm tra mạng và thử lại. |
| `MAT_KHAU_CU_KHONG_DUNG` | Dưới ô *Mật khẩu hiện tại* | Mật khẩu hiện tại không đúng. |
| `MAT_KHAU_KHONG_DAT_YEU_CAU` | Dưới ô *Mật khẩu mới* | Mật khẩu cần ít nhất 8 ký tự, gồm chữ hoa, chữ thường và chữ số. |
| `MAT_KHAU_MOI_TRUNG_CU` | Dưới ô *Mật khẩu mới* | Mật khẩu mới phải khác mật khẩu hiện tại. |
| Nhập lại không khớp (FE) | Dưới ô *Nhập lại* | Mật khẩu nhập lại không khớp. |
| 403 | Trang `/403` | **Bạn không có quyền truy cập trang này.** Nếu cần quyền, hãy liên hệ quản trị hệ thống. [Về Tổng quan] |
| Mục "Sắp có" | Tooltip | Chức năng sẽ có ở giai đoạn M3 – Hợp đồng lao động. |
| Trang "Sắp có" | `SapCoView` | **{Tên chức năng}** đang được xây dựng và sẽ có ở giai đoạn {Mx}. |
| Đăng xuất | Toast | Đã đăng xuất. |
