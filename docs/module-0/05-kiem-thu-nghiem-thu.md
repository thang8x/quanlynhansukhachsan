# 05 – Kiểm thử & nghiệm thu Module 0

> Thuộc [Module 0](README.md) · Tài khoản demo: [03 §B6](03-backend.md#b6--contract-graphql-dashboard-seed) (mật khẩu `Demo@12345`, chỉ môi trường Development)

## 1. Kịch bản theo tài khoản

| # | Tài khoản | Kỳ vọng sau đăng nhập | Menu (xem [02 §5](02-cau-truc-menu.md#5-ma-trận-kiểm-chứng-vai-trò--menu)) | Dashboard | URL thử bị 403 |
|---|---|---|---|---|---|
| A1 | `admin` | Dashboard, chip *Toàn khách sạn* | Nghiệp vụ trừ Bảng công/Duyệt đơn/Lương/BH/Thuế/Kê khai; Hệ thống đủ 5 mục | KPI + Cảnh báo; **không** có Hàng chờ | `/luong/bang-luong` |
| A2 | `hr.demo` | Như trên | Gần như đủ; không có *Vai trò & phân quyền* | KPI + Cảnh báo + Hàng chờ "Cần tôi duyệt" + Lối tắt | `/he-thong/vai-tro` |
| A3 | `tbp.demo` | Chip *Bộ phận* | Nhân sự, Ca & chấm công, Duyệt đơn; không có Lương & phúc lợi, Hệ thống | KPI bộ phận; mobile: Hàng chờ lên đầu | `/he-thong/thong-tin` |
| A4 | `kt.demo` | Chip *Toàn khách sạn* | Lương & phúc lợi, Kê khai, Cấu hình; không có Duyệt đơn, Quyết định | KPI + Cảnh báo; **không** có Hàng chờ | `/don-tu/duyet` |
| A5 | `gm.demo` | Chip *Toàn khách sạn* | Rộng; không có Kê khai, Tài khoản, Danh mục | KPI + Cảnh báo + Hàng chờ | `/he-thong/tai-khoan` |
| A6 | `nv.demo` | Chip *Cá nhân* | Chỉ *Tổng quan* (nhóm Cá nhân ẩn vì chưa liên kết hồ sơ NV – hết giới hạn này ở M2) | Thẻ cá nhân + Cảnh báo (của tôi) + "Đơn của tôi" | `/nhan-su/nhan-vien` |
| A7 | `moi.demo` | Bị chuyển `/doi-mat-khau` (không menu) | – | – | Mọi URL khác → về `/doi-mat-khau` |

Mọi khối Dashboard ở M0 hiển thị trạng thái *"Dữ liệu sẽ có khi triển khai phân hệ …"* (`daTrienKhai = false`).

## 2. Kịch bản phiên & điều hướng

| # | Kịch bản | Bước | Kỳ vọng |
|---|---|---|---|
| S1 | Sai mật khẩu | Nhập sai 1 lần | InfoBar `DANG_NHAP_THAT_BAI`, giữ tên đăng nhập, focus ô mật khẩu; có 1 dòng `NhatKyDangNhap` thất bại |
| S2 | Khóa tài khoản | Sai 5 lần liên tiếp, lần 6 nhập đúng | Lần 6 báo `TAI_KHOAN_BI_KHOA`; nhật ký ghi `TAI_KHOAN_BI_KHOA` |
| S3 | Tên không tồn tại | `khong.co` | `DANG_NHAP_THAT_BAI`; nhật ký `NguoiDungId = null` |
| S4 | Khôi phục phiên (Ghi nhớ) | Đăng nhập có *Ghi nhớ* → đóng trình duyệt → mở lại | Vào thẳng, không hỏi đăng nhập |
| S5 | Không Ghi nhớ | Đăng nhập không *Ghi nhớ* → mở tab mới cùng URL | Tab mới về `/dang-nhap` |
| S6 | Hết hạn access token | Dev: `Jwt:AccessTokenPhut=1`; chờ 70s rồi bấm menu | Không bị đá ra; Network thấy 1 lần `lamMoiToken` |
| S7 | Request đồng thời khi hết hạn | Dashboard (4 query) sau khi token hết hạn | Chỉ **1** lần `lamMoiToken`, 4 query thành công |
| S8 | Hai tab cùng làm mới | 2 tab cùng phiên (*Ghi nhớ*), token hết hạn, thao tác đồng thời | Cả 2 tab tiếp tục hoạt động; BE **không** thu hồi toàn bộ phiên |
| S9 | Đăng xuất đồng bộ | Đăng xuất ở tab A | Tab B tự về `/dang-nhap` trong ≤ 1s; refresh token cũ dùng lại → `REFRESH_TOKEN_KHONG_HOP_LE` |
| S10 | `quayLai` hợp lệ | Chưa đăng nhập mở `/he-thong/thong-tin` (hr.demo) | Sau đăng nhập về đúng `/he-thong/thong-tin` |
| S11 | `quayLai` độc hại | `/dang-nhap?quayLai=//evil.com` | Sau đăng nhập về `/` |
| S12 | `quayLai` không đủ quyền | `/dang-nhap?quayLai=/he-thong/vai-tro` với nv.demo | Về `/403` (hoặc `/` – chấp nhận cả hai, không lỗi) |
| S13 | Đã đăng nhập vào `/dang-nhap` | Gõ URL | Về `/` |
| S14 | Bắt buộc đổi MK | `moi.demo`: đăng nhập → đổi MK sai (trùng cũ, thiếu chữ số, sai MK cũ) → đổi đúng | 3 thông điệp đúng trường; đổi đúng → Dashboard; tài khoản đăng nhập lại bằng MK mới không bị chuyển nữa |
| S15 | Token khi bắt buộc đổi MK | Dùng access token của `moi.demo` (trước khi đổi) gọi `tongQuanDashboard` | `AUTH_NOT_AUTHORIZED` |
| S16 | Đổi MK tự nguyện | hr.demo: flyout → Đổi mật khẩu | Trong layout; thành công → thiết bị/tab khác bị đăng xuất ở lần làm mới kế tiếp |
| S17 | Vai trò tùy biến | Tạo bằng SQL vai trò `GiamSatBuongPhong` (nhóm `QuanLy`, quyền `DASHBOARD.XEM:B`, `LICH.XEM:B`), gán cho 1 tài khoản | Đăng nhập: nhóm `QUAN_LY`, menu chỉ *Tổng quan* + *Lịch phân ca (Sắp có)* |
| S18 | Mất mạng | Tắt BE khi đang ở Dashboard, thao tác | InfoBar lỗi kết nối; không xóa phiên; bật lại BE → hoạt động |

## 3. Giao diện & accessibility

- [ ] Light/Dark/Hệ thống đổi tức thì, đúng token màu skill `win11-fluent-ui`; sidebar & title bar có Acrylic.
- [ ] 3 bề rộng (1440 / 1024 / 390px): sidebar đủ / icon / drawer; Dashboard 4→2→1 cột như [01 §7](01-phan-tich-ux.md#7-responsive--accessibility).
- [ ] Toàn bộ luồng đăng nhập → điều hướng → đăng xuất làm được **chỉ bằng bàn phím**; `Ctrl+K` focus tìm kiếm.
- [ ] Tìm "nhan vien", "hop dong" (không dấu) ra đúng mục.
- [ ] Mục "Sắp có": mờ, có badge, tooltip đúng mốc, mở `SapCoView`.
- [ ] Mỗi khối Dashboard: skeleton khi tải; chặn 1 request (DevTools → Block request URL theo operationName) ⇒ chỉ khối đó báo lỗi + *Thử lại* hoạt động.
- [ ] `prefers-reduced-motion`: không rung form, không trượt drawer.

## 4. Kiểm thử tự động (bắt buộc)

| Tầng | Bộ test | Nội dung |
|---|---|---|
| BE – Application | `GopQuyenTests`, `MaHoaPhanQuyenTests`, `DashboardServiceTests` | Gộp nhóm/phạm vi nhiều vai trò, mã hóa claim, phạm vi + chế độ hàng chờ theo quyền |
| BE – Infrastructure | `QuyenNguoiDungServiceTests` (mới) | Đọc từ DB, vai trò tùy biến |
| BE – Infrastructure | `JwtTokenServiceTests` | Claim `quyen`, `nhom`, `doi_mk` |
| BE – Infrastructure | `AuthServiceTests` | 5 tình huống nhật ký; `LanDangNhapCuoi`; `doiMatKhau` 3 lỗi + thu hồi |
| BE – Api | `XacThucGraphQLTests` | `toi` trả `quyen`, `batBuocDoiMatKhau`; `doiMatKhau` qua HTTP |
| BE – Api | `DashboardGraphQLTests` | 6 tài khoản demo + tài khoản bắt buộc đổi MK (403); `hangChoDuyet` null với Admin/Kế toán |
| FE | `npm run build` (vue-tsc) | Type khớp schema |
| FE (khuyến nghị) | Vitest cho `utils/quyen.ts` (`thoaMan`) và `laDuongDanNoiBo` | Hàm thuần, dễ test – thêm Vitest nếu chưa có |

## 5. Checklist build & CI
- [x] `cd backend && dotnet build && dotnet test` – 0 warning, 110/110 (2026-12-18)
- [x] Xuất `backend/schema.graphql` (lệnh trong [backend/README.md](../../backend/README.md))
- [x] `cd frontend && npm run codegen && npm run build` – vue-tsc + vite build sạch (2026-12-18)
- [ ] `git status` sạch ở `frontend/src/graphql/generated/` sau codegen (CI kiểm tra)
- [ ] GitHub Actions ([ci.yml](../../.github/workflows/ci.yml)) xanh cả BE và FE

## 6. Biên bản nghiệm thu

| Hạng mục | Người kiểm | Ngày | Kết quả | Ghi chú |
|---|---|---|---|---|
| Kịch bản tài khoản A1–A7 | | | ☐ Đạt ☐ Không đạt | |
| Kịch bản phiên S1–S18 | | | ☐ Đạt ☐ Không đạt | |
| Giao diện & accessibility | | | ☐ Đạt ☐ Không đạt | |
| Kiểm thử tự động + CI | | | ☐ Đạt ☐ Không đạt | |

Đạt toàn bộ ⇒ đánh dấu ROADMAP M1.2, M1.3 ✅ và các mục chuyển từ M2.9 ✅; bắt đầu M2.

## 7. Kết quả tiền kiểm (tự động, 2026-12-18)

Chạy trên môi trường Development thật (SQL Server Express + API `:5188` + Vite `:5173`), trình duyệt Edge headless điều khiển qua DevTools Protocol. **Chưa thay thế biên bản §6** – người nghiệm thu vẫn cần chạy các mục còn lại.

| Kịch bản | Cách kiểm | Kết quả |
|---|---|---|
| A1–A6 menu | Đăng nhập từng tài khoản, mở mọi nhóm sidebar, so `href` với ma trận [02 §5](02-cau-truc-menu.md#5-ma-trận-kiểm-chứng-vai-trò--menu) | ✅ 6/6 khớp tuyệt đối (13/18/10/13/14/1 mục) |
| A1–A7 dashboard | API thật: nhóm, phạm vi, `hangChoDuyet`, KPI/thẻ cá nhân; UI: chip phạm vi, khối hiển thị/ẩn | ✅ (admin, kt.demo không có Hàng chờ; moi.demo `AUTH_NOT_AUTHORIZED`) |
| S1 | UI: sai mật khẩu ⇒ InfoBar, xóa ô mật khẩu | ✅ |
| S2, S3, S15 | Test tích hợp BE (`NhatKyDangNhapTests`, `DashboardGraphQLTests`) | ✅ |
| S6, S7 (rút gọn) | Ghi đè access token bằng giá trị hỏng rồi mở Dashboard ⇒ error link làm mới 1 lần, các khối tải thành công, refresh token đã xoay | ✅ |
| S8 | 2 tab cùng phiên *Ghi nhớ*, gọi làm mới đồng thời; 42 vòng có ghi log mạng | ✅ 42/42 – các request tuần tự, mỗi tab gửi token mới nhất. ⚠️ 1 lần lỗi đơn lẻ trước đó không tái hiện được – xem [TIEN_DO §3](TIEN_DO.md#3-nợ-kỹ-thuật--việc-chuyển-tiếp) |
| S9 | Đăng xuất tab A ⇒ tab B | ✅ về `/dang-nhap`, storage sạch |
| S5 (F5) | Không *Ghi nhớ*, tải lại trang | ✅ giữ phiên (sessionStorage) |
| S10, S11 | `quayLai` hợp lệ / `//evil…` | ✅ / ✅ |
| S14 (một phần) | moi.demo bị giữ ở `/doi-mat-khau` kể cả khi gõ `/`; checklist realtime | ✅ – **chưa bấm đổi** để không thay dữ liệu dev; luồng đổi thành công đã có test HTTP `DoiMatKhauGraphQLTests` |
| 403 | tbp.demo mở `/he-thong/thong-tin` | ✅ `/403?tu=…` |
| Responsive | Ảnh chụp 1440 / 1024 / 390px | ✅ sidebar đủ / icon 48px / drawer |
| Tìm kiếm | "luong" ⇒ *Bảng lương* | ✅ |

**Còn cho người nghiệm thu**: S4 (đóng hẳn trình duyệt), S12, S13, S16, S17 qua UI, S18 (tắt BE), toàn bộ §3 (bàn phím, Dark mode, `prefers-reduced-motion`, chặn request từng khối), S14 bấm đổi thật, và CI GitHub Actions.
