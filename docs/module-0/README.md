# Module 0 – Đăng nhập · Khung ứng dụng & Menu · Dashboard

> Tham chiếu: [PRD §2](../PRD.md#2-vai-trò-phân-quyền-đăng-nhập--màn-hình-chính) · [ROADMAP M1.2–M1.3](../ROADMAP.md#m1--dựng-khung-dự-án-foundation) · Quy tắc: [CLAUDE.md](../../CLAUDE.md)
> Ngày lập: 2026-12-17 · Trạng thái: **Thiết kế đã chốt – sẵn sàng triển khai**

Module 0 là "cửa ngõ" của hệ thống: mọi phân hệ nghiệp vụ (M2–M6) đều cắm vào khung đăng nhập, phân quyền, menu và Dashboard được dựng ở đây. Làm đúng một lần để các milestone sau chỉ việc **thêm một dòng vào registry menu + một route**.

## 1. Bộ tài liệu

| File | Nội dung | Người đọc chính |
|---|---|---|
| [01-phan-tich-ux.md](01-phan-tich-ux.md) | Persona, luồng người dùng, wireframe, trạng thái, responsive, accessibility, microcopy | Thiết kế, FE |
| [02-cau-truc-menu.md](02-cau-truc-menu.md) | Registry menu theo quyền, bảng menu đầy đủ M0–M6, quy tắc hiển thị, ma trận vai trò × menu | FE, BA |
| [03-backend.md](03-backend.md) | Task B1–B6: quyền người dùng, token, policy, nhật ký đăng nhập, đổi mật khẩu, contract GraphQL | BE |
| [04-frontend.md](04-frontend.md) | Task F1–F7: codegen, phiên đăng nhập, Apollo, router guard, layout, màn hình, Dashboard | FE |
| [05-kiem-thu-nghiem-thu.md](05-kiem-thu-nghiem-thu.md) | Kịch bản kiểm thử, ma trận tài khoản demo, checklist nghiệm thu | QA, cả nhóm |
| [TIEN_DO.md](TIEN_DO.md) | **Báo cáo tiến trình**: trạng thái 14 task, nhật ký từng task, nợ kỹ thuật chuyển tiếp | Cả nhóm |

## 2. Phạm vi

**Trong phạm vi**
- ROADMAP **M1.2** (Đăng nhập, quản lý phiên, route guard, layout) và **M1.3** (Dashboard, trang Thông tin hệ thống).
- Kéo từ **M2.9** sang (đã chốt 2026-12-17):
  1. Ghi **nhật ký đăng nhập** (`NhatKyDangNhap`) + cập nhật `LanDangNhapCuoi`.
  2. **Bắt buộc đổi mật khẩu** (`BatBuocDoiMatKhau`) + mutation `doiMatKhau` + màn hình đổi mật khẩu.
  3. **Nhóm giao diện đọc từ bảng `VaiTro`** (bỏ ánh xạ cứng theo tên vai trò) và **quyền người dùng** (mã + phạm vi) trả về FE.

**Ngoài phạm vi** (giữ ở M2.9 hoặc sau)
- UI quản lý tài khoản, vai trò, ma trận quyền, xem nhật ký đăng nhập.
- Quên mật khẩu tự phục vụ (email/OTP), xác thực 2 lớp, SSO.
- Dữ liệu thật của các khối Dashboard (nối dần ở M2–M5 tại các `TODO(Mx)`).

## 3. Quyết định thiết kế

| # | Quyết định | Lý do |
|---|---|---|
| D1 | **Menu và route guard dựa trên mã quyền + phạm vi** (`NHAN_VIEN.XEM`, `BO_PHAN`…), không dựa trên 3 nhóm giao diện | PRD §2.4 đã có phân quyền động: Admin chỉnh ma trận hoặc tạo vai trò tùy biến thì menu tự đúng, không phải sửa code FE |
| D2 | `nhomGiaoDien` **chỉ quyết định bố cục Dashboard** (KPI hay thẻ cá nhân, hàng chờ "cần tôi duyệt" hay "đơn của tôi") | Bố cục cần ổn định theo "loại người dùng"; quyền chi tiết thì quá vụn để chọn bố cục |
| D3 | Nhóm giao diện và quyền **đọc từ DB** (`VaiTro.NhomGiaoDien`, `VaiTroQuyen`), gộp nhiều vai trò: nhóm cao nhất, phạm vi rộng nhất | Vai trò tùy biến ("Giám sát buồng phòng") phải hoạt động ngay |
| D4 | Access token **mang claim quyền** (`quyen = MA:PHAM_VI`) và `nhom` | Policy BE kiểm tra không cần truy vấn DB; khớp PRD "thay đổi ma trận có hiệu lực ở lần làm mới token kế tiếp (≤ 15 phút)" |
| D5 | Tài khoản **bắt buộc đổi mật khẩu** nhận token **không có quyền nào** | BE tự chặn mọi nghiệp vụ, không cần middleware đặc biệt; chỉ `toi`, `doiMatKhau`, `dangXuat` dùng được |
| D6 | **Một registry menu duy nhất** (`frontend/src/config/menu.ts`) dùng chung cho sidebar, tìm kiếm, lối tắt Dashboard và route guard | Menu và quyền truy cập không bao giờ lệch nhau |
| D7 | Mỗi khối Dashboard **tự truy vấn** phần của mình | Tải, lỗi, thử lại độc lập (PRD §2.3 "lỗi một khối không ảnh hưởng khối khác") |
| D8 | Làm mới token **tuần tự giữa các tab** (Web Locks) và đồng bộ đăng xuất (BroadcastChannel) | Refresh token xoay vòng + phát hiện dùng lại: 2 tab làm mới song song sẽ khiến BE thu hồi **toàn bộ** phiên |
| D9 | Không cần migration | Bảng/cột cần dùng (`NhatKyDangNhap`, `BatBuocDoiMatKhau`, `LanDangNhapCuoi`, `VaiTro.NhomGiaoDien`, `VaiTroQuyen`) đã có từ migration `ThemTaiKhoanVaDanhMuc` |

## 4. Trình tự triển khai

```mermaid
flowchart LR
    subgraph BE[Backend]
        B1[B1 Quyền người dùng<br/>từ DB] --> B2[B2 Token + ICurrentUser]
        B2 --> B3[B3 Policy theo mã quyền]
        B1 --> B4[B4 Nhật ký đăng nhập]
        B2 --> B5[B5 doiMatKhau]
        B3 --> B6[B6 Contract, Dashboard,<br/>seed, schema.graphql]
        B4 --> B6
        B5 --> B6
    end
    subgraph FE[Frontend]
        F1[F1 GraphQL + codegen] --> F2[F2 Store phiên + useQuyen]
        F2 --> F3[F3 Apollo làm mới token]
        F2 --> F4[F4 Router + guard]
        F4 --> F5[F5 Registry menu + Layout]
        F4 --> F6[F6 Đăng nhập, Đổi MK,<br/>403, Sắp có, Thông tin HT]
        F5 --> F7[F7 Dashboard]
        F6 --> F7
    end
    B6 --> F1
    F3 --> T[T Kiểm thử & nghiệm thu]
    F7 --> T
```

| Thứ tự | Task | Đầu ra chính | Tiêu chí xong |
|---|---|---|---|
| 1 | [B1](03-backend.md#b1--quyền-người-dùng-từ-db) | `IQuyenNguoiDungService`, `PhanQuyenGiaoDien` thuần | Unit test gộp quyền/nhóm/phạm vi pass |
| 2 | [B2](03-backend.md#b2--token--ngữ-cảnh-người-dùng) | Claim `quyen`/`nhom`, `ICurrentUser` mở rộng | Test claim token; token rỗng quyền khi bắt buộc đổi MK |
| 3 | [B3](03-backend.md#b3--policy-theo-mã-quyền) | Policy provider động | `tongQuanDashboard` trả `AUTH_NOT_AUTHORIZED` khi thiếu `DASHBOARD.XEM` |
| 4 | [B4](03-backend.md#b4--nhật-ký-đăng-nhập) | Ghi `NhatKyDangNhap`, `LanDangNhapCuoi` | Test 3 tình huống (thành công / sai MK / bị khóa) |
| 5 | [B5](03-backend.md#b5--đổi-mật-khẩu) | Mutation `doiMatKhau` | Test 3 mã lỗi + thu hồi refresh token |
| 6 | [B6](03-backend.md#b6--contract-graphql-dashboard-seed) | `schema.graphql` mới, Dashboard theo quyền, seed `kt.demo`, `gm.demo` | `dotnet build` + `dotnet test` xanh |
| 7 | [F1](04-frontend.md#f1--graphql--codegen) | Operation + type sinh lại | `npm run codegen` không lỗi |
| 8 | [F2](04-frontend.md#f2--phiên-đăng-nhập--quyền) | `useXacThucStore`, `phienDangNhap`, `useQuyen` | F5 khôi phục phiên |
| 9 | [F3](04-frontend.md#f3--apollo-tự-làm-mới-token) | Error link + single-flight | Token hết hạn → request vẫn thành công |
| 10 | [F4](04-frontend.md#f4--router--guard) | Route tree + guard | Chưa đăng nhập → `/dang-nhap`; thiếu quyền → 403 |
| 11 | [F5](04-frontend.md#f5--registry-menu--layout) | `config/menu.ts`, `AppLayout` + sidebar | Mỗi vai trò thấy đúng menu (bảng ở [02](02-cau-truc-menu.md#5-ma-trận-kiểm-chứng-vai-trò--menu)) |
| 12 | [F6](04-frontend.md#f6--các-màn-hình) | 5 màn hình | Đủ trạng thái + microcopy ở [01](01-phan-tich-ux.md#8-microcopy--thông-điệp) |
| 13 | [F7](04-frontend.md#f7--dashboard) | Dashboard 3 biến thể + 5 khối | Mỗi khối có skeleton/empty/lỗi riêng |
| 14 | [T](05-kiem-thu-nghiem-thu.md) | Biên bản nghiệm thu | Toàn bộ checklist ✅, CI xanh |

> Theo CLAUDE.md: làm **theo chiều dọc** – xong B1→B6 (có test) mới sang FE; trước khi đóng mỗi task chạy `dotnet build` / `npm run build`.

## 5. Definition of Done – Module 0
- [ ] `dotnet build` + `dotnet test` pass (gồm test mới của B1–B6).
- [ ] `backend/schema.graphql` xuất lại; `npm run codegen` không tạo diff ngoài ý muốn; `npm run build` (type-check) pass.
- [ ] Không có migration mới (nếu phát sinh: theo skill `ef-sql-sync`, cập nhật `/database/schema.sql`).
- [ ] Kiểu `LocalDate` / `DateTime` / `Decimal` / non-null khớp giữa schema và operation FE (PRD §9.1).
- [ ] Giao diện tuân thủ skill `win11-fluent-ui` (Mica/Acrylic, bo góc, vạch active, light/dark).
- [ ] 6 tài khoản demo đạt toàn bộ kịch bản ở [05-kiem-thu-nghiem-thu.md](05-kiem-thu-nghiem-thu.md).
- [ ] ROADMAP M1.2/M1.3 đánh dấu hoàn thành; mục chuyển từ M2.9 đánh dấu đã làm.

## 6. Rủi ro & cách xử lý

| Rủi ro | Ảnh hưởng | Xử lý |
|---|---|---|
| 2 tab làm mới token cùng lúc | BE coi là dùng lại refresh token → thu hồi mọi phiên | Web Locks `hotelhr-lam-moi-token` + đọc lại storage trong lock (D8) |
| Trình duyệt không hỗ trợ Web Locks | Như trên | Fallback: khóa bằng `localStorage` có TTL 10s; trình duyệt mục tiêu (Edge/Chrome/Safari hiện hành) đều hỗ trợ |
| Token phình to do nhiều claim quyền | Header lớn | 44 quyền × ~25 ký tự ≈ 1,1 KB – chấp nhận được; nếu vượt 100 quyền chuyển sang claim phiên bản quyền + cache |
| Ma trận quyền đổi nhưng người dùng chưa thấy | Nhầm lẫn khi demo | Ghi rõ "hiệu lực ≤ 15 phút" trong UI ma trận (M2.9); `toi` luôn đọc từ token mới nhất |
| Menu "Sắp có" quá nhiều gây rối | UX kém | Nhóm toàn mục "Sắp có" thu gọn mặc định; có thể tắt bằng `VITE_AN_MUC_SAP_CO=true` |
