# Báo cáo tiến trình – Module 0

> Thuộc [Module 0](README.md) · Cập nhật sau mỗi task · Trình tự gốc: [README §4](README.md#4-trình-tự-triển-khai)
> Ký hiệu: ✅ xong · 🔄 đang làm · ⏳ chưa bắt đầu · ⚠️ có vướng mắc

## 1. Tổng quan

| Thứ tự | Task | Trạng thái | Bắt đầu | Hoàn thành | Test BE (pass/tổng) | Ghi chú |
|---|---|---|---|---|---|---|
| 1 | [B1](03-backend.md#b1--quyền-người-dùng-từ-db) Quyền người dùng từ DB | ✅ | 2026-12-17 | 2026-12-18 | 64/64 (+11) | Giữ tạm API ánh xạ theo tên vai trò đến B6 |
| 2 | [B2](03-backend.md#b2--token--ngữ-cảnh-người-dùng) Token & ngữ cảnh người dùng | ✅ | 2026-12-18 | 2026-12-18 | 87/87 (+23) | Token mang quyền đọc từ DB; `ICurrentUser` có `CoQuyen`/`PhamVi` |
| 3 | [B3](03-backend.md#b3--policy-theo-mã-quyền) Policy theo mã quyền | ✅ | 2026-12-18 | 2026-12-18 | 95/95 (+8) | Làm sớm seed `kt/gm/moi.demo` của B6 |
| 4 | [B4](03-backend.md#b4--nhật-ký-đăng-nhập) Nhật ký đăng nhập | ✅ | 2026-12-18 | 2026-12-18 | 100/100 (+5) | Ghi cả lần thất bại; `LanDangNhapCuoi` |
| 5 | [B5](03-backend.md#b5--đổi-mật-khẩu) Đổi mật khẩu | ✅ | 2026-12-18 | 2026-12-18 | 109/109 (+9) | Mutation `doiMatKhau`; schema export ở B6 |
| 6 | [B6](03-backend.md#b6--contract-graphql-dashboard-seed) Contract GraphQL, Dashboard, seed | ✅ | 2026-12-18 | 2026-12-18 | 110/110 (+1 net) | Bỏ ánh xạ cứng theo tên vai trò; xuất `schema.graphql` |
| 7 | [F1](04-frontend.md#f1--graphql--codegen) GraphQL & codegen | ✅ | 2026-12-18 | 2026-12-18 | – | 4 query Dashboard riêng; type khớp schema |
| 8 | [F2](04-frontend.md#f2--phiên-đăng-nhập--quyền) Phiên đăng nhập & quyền | ✅ | 2026-12-18 | 2026-12-18 | – | Web Locks + BroadcastChannel |
| 9 | [F3](04-frontend.md#f3--apollo-tự-làm-mới-token) Apollo tự làm mới token | ✅ | 2026-12-18 | 2026-12-18 | – | Đã đo: BE trả HTTP 200 + mã trong `errors` |
| 10 | [F4](04-frontend.md#f4--router--guard) Router & guard | ✅ | 2026-12-18 | 2026-12-18 | – | Chống open redirect |
| 11 | [F5](04-frontend.md#f5--registry-menu--layout) Registry menu & layout | ✅ | 2026-12-18 | 2026-12-18 | – | Ma trận menu 6/6 khớp |
| 12 | [F6](04-frontend.md#f6--các-màn-hình) Các màn hình | ✅ | 2026-12-18 | 2026-12-18 | – | |
| 13 | [F7](04-frontend.md#f7--dashboard) Dashboard | ✅ | 2026-12-18 | 2026-12-18 | – | |
| 14 | [T](05-kiem-thu-nghiem-thu.md) Kiểm thử & nghiệm thu | 🔄 | 2026-12-18 | | 110/110 | Tiền kiểm tự động xong ([05 §7](05-kiem-thu-nghiem-thu.md#7-kết-quả-tiền-kiểm-tự-động-2026-12-18)); chờ người nghiệm thu ký §6 |

**Tiến độ chung**: 13/14 task (backend 6/6 ✅ · frontend 7/7 ✅ · nghiệm thu 🔄 chờ người kiểm).

## 2. Nhật ký chi tiết

### T – Tiền kiểm tự động 🔄
Chạy hệ thống thật (SQL Server Express + API + Vite) và lái Edge headless qua DevTools Protocol: 17 kịch bản UI, ma trận menu 6 tài khoản, 9 kịch bản phiên đa tab, 42 vòng làm mới đồng thời. Kết quả chi tiết và phần còn lại cho người nghiệm thu: [05 §7](05-kiem-thu-nghiem-thu.md#7-kết-quả-tiền-kiểm-tự-động-2026-12-18).

**Lỗi phát hiện & đã sửa khi tiền kiểm**
- Màn đổi mật khẩu báo lỗi đỏ ngay lúc đang gõ, trùng checklist ⇒ trường mật khẩu mới/nhập lại chỉ validate khi rời ô hoặc gửi.
- (Trong lúc viết) `autofocus` rơi vào `div` bọc ngoài `WinTextBox`; keyframes rung trong `<style scoped>` bị Vue đổi tên ⇒ focus bằng `ref`, animation đặt trong class scoped.

### F1 → F7 – Frontend ✅
**Kết quả**: `npm run codegen` + `npm run build` (vue-tsc strict) sạch; mọi file ≤ 300 dòng.

| Task | File chính |
|---|---|
| F1 | [xacThuc.ts](../../frontend/src/graphql/xacThuc.ts) (+5 field, `DoiMatKhauMutation`), **mới** [dashboard.ts](../../frontend/src/graphql/dashboard.ts) (4 query) |
| F2 | **Mới** [phienDangNhap.ts](../../frontend/src/services/phienDangNhap.ts), [useXacThucStore.ts](../../frontend/src/stores/useXacThucStore.ts), [quyen.ts](../../frontend/src/utils/quyen.ts), [useQuyen.ts](../../frontend/src/composables/useQuyen.ts), [thongDiep.ts](../../frontend/src/utils/thongDiep.ts); [loi.ts](../../frontend/src/utils/loi.ts) thêm thông điệp mã lỗi Module 0 |
| F3 | [apollo.ts](../../frontend/src/plugins/apollo.ts): `errorLink` (làm mới 1 lần/operation, bỏ qua DangNhap/LamMoiToken/DangXuat), `dangKyLamMoiToken`, `typePolicies.TongQuanDashboard` singleton |
| F4 | [router/index.ts](../../frontend/src/router/index.ts) (guard 6 bước), [router.d.ts](../../frontend/src/types/router.d.ts) (`dieuKien`, `chiKhach`, `anTieuDe`), [App.vue](../../frontend/src/App.vue) tự về `/dang-nhap` khi phiên kết thúc |
| F5 | **Mới** [menu.ts](../../frontend/src/config/menu.ts), [AppLayout.vue](../../frontend/src/layouts/AppLayout.vue), `components/layout/{AppTitleBar,AppSidebar,SidebarMucMenu,SidebarTimKiem,FlyoutTaiKhoan}.vue`, [useCheDoSidebar.ts](../../frontend/src/composables/useCheDoSidebar.ts) |
| F6 | **Mới** `views/xac-thuc/{DangNhapView,DoiMatKhauView}.vue`, `KhongCoQuyenView`, `SapCoView`, `he-thong/ThongTinHeThongView`, [matKhau.ts](../../frontend/src/utils/matKhau.ts) |
| F7 | **Mới** [DashboardView.vue](../../frontend/src/views/DashboardView.vue), `components/dashboard/{KhungKhoi,KhoiKpiNhanSu,KhoiTheCaNhan,KhoiCoCauNhanSu,KhoiCanhBaoHopDong,KhoiHangChoDuyet,KhoiLoiTat}.vue`, [useKhoiDashboard.ts](../../frontend/src/composables/useKhoiDashboard.ts); **xóa** `TrangChuView.vue` |

**Điều chỉnh so với thiết kế [04-frontend.md](04-frontend.md)** (đã cân nhắc, không ảnh hưởng nghiệm thu):
- `/doi-mat-khau` là **một route ngoài layout** cho cả 2 chế độ (chế độ suy từ `batBuocDoiMatKhau`; tự nguyện có nút *Hủy*) thay vì route trong layout cho chế độ tự nguyện – đơn giản hơn, guard không cần phân nhánh.
- Avatar + flyout tài khoản chỉ đặt ở **title bar** (không lặp ở chân sidebar); nút giao diện ở title bar xoay vòng Sáng → Tối → Hệ thống.
- Điều hướng khi phiên kết thúc đặt ở `App.vue` (theo dõi `daDangNhap`) thay vì trong store/apollo ⇒ store không phụ thuộc router; chỉ giữ `quayLai` khi **hết hạn**, không giữ khi người dùng chủ động đăng xuất.
- Khối KPI / Thẻ cá nhân chọn theo phạm vi `DASHBOARD.XEM` trong token ⇒ không nháy giao diện khi tải.
- Kiểu `DieuKienTruyCap` khai báo ở `utils/quyen.ts` (registry re-export) để tránh import vòng router ↔ menu ↔ store.

### B6 – Contract GraphQL, Dashboard, seed ✅
**Kết quả**: build 0 warning · **110/110 pass** (thêm 9 test, xóa 8 test của API cũ đã bỏ) · `schema.graphql` xuất lại, diff khớp SDL thiết kế.

| File | Thay đổi |
|---|---|
| [IAuthService.cs](../../backend/src/HotelHR.Application/Services/XacThuc/IAuthService.cs) | `ThongTinNguoiDung` thêm `VaiTroHienThi`, `NhomGiaoDien` (truyền vào, hết suy từ tên vai trò), `BatBuocDoiMatKhau`, `NhanVienId`, `TenBoPhan`, `Quyen`; `LayNguoiDungAsync(id, quyenHienTai)` |
| [AuthService.cs](../../backend/src/HotelHR.Infrastructure/Identity/AuthService.cs) | `TaoThongTinAsync`: vai trò sắp theo `ThuTu`, tên bộ phận của hồ sơ NV; `nguoiDung` trong `dangNhap/lamMoiToken/doiMatKhau` dựng từ đúng dữ liệu ký token |
| [XacThucQueries.cs](../../backend/src/HotelHR.Api/GraphQL/Queries/XacThucQueries.cs) | `toi`: hồ sơ từ DB, nhóm + quyền từ access token hiện tại |
| [DashboardService.cs](../../backend/src/HotelHR.Application/Services/Dashboard/DashboardService.cs) | `TaoTongQuan(ICurrentUser)`: phạm vi = phạm vi `DASHBOARD.XEM`; `XacDinhCheDoHangCho` theo 6 quyền duyệt / `DON.TAO`; `hangChoDuyet` = null khi không có quyền nào |
| [DashboardModels.cs](../../backend/src/HotelHR.Application/Services/Dashboard/DashboardModels.cs), [TongQuanDashboardType.cs](../../backend/src/HotelHR.Api/GraphQL/Types/TongQuanDashboardType.cs) | `TongQuanDashboard.CheDoHangCho` (nội bộ, ẩn khỏi schema) |
| [PhanQuyenGiaoDien.cs](../../backend/src/HotelHR.Application/Services/PhanQuyen/PhanQuyenGiaoDien.cs) | **Xóa** 2 dictionary ánh xạ cứng + `XacDinhNhom(string)`/`XacDinhPhamVi`; xóa `PhanQuyenGiaoDienTests.cs` |
| [schema.graphql](../../backend/schema.graphql) | +`doiMatKhau`, +`QuyenCuaToi`, +5 field `ThongTinNguoiDung`, policy `DASHBOARD.XEM` |
| Test | [DashboardServiceTests.cs](../../backend/tests/HotelHR.Tests/Application/DashboardServiceTests.cs) viết lại theo `FakeCurrentUser` (11); [DashboardGraphQLTests.cs](../../backend/tests/HotelHR.Tests/Api/DashboardGraphQLTests.cs) thêm `kt.demo`, `gm.demo`, 2 test `toi` |

**Kịch bản đã kiểm chứng**: 6 tài khoản demo × (nhóm, phạm vi, chế độ hàng chờ) qua HTTP – `admin`, `kt.demo` ⇒ `hangChoDuyet = null`; vai trò tùy biến có `DASHBOARD.XEM` toàn KS ⇒ phạm vi toàn KS dù không trùng tên vai trò hệ thống; `toi` của `tbp.demo` trả `vaiTroHienThi = ["Trưởng bộ phận"]`, quyền `DASHBOARD.XEM:BO_PHAN`; `toi` của `moi.demo` ⇒ `quyen = []`.

**Thay đổi phá vỡ contract (FE cần biết ở F1)**: `admin`/Kế toán nhận `hangChoDuyet: null` (trước đây `CAN_TOI_DUYET`).

### B5 – Đổi mật khẩu ✅
**Kết quả**: build 0 warning · **109/109 pass** (+9).

| File | Thay đổi |
|---|---|
| [IAuthService.cs](../../backend/src/HotelHR.Application/Services/XacThuc/IAuthService.cs) | Thêm `DoiMatKhauAsync(nguoiDungId, matKhauCu, matKhauMoi)` |
| [AuthService.cs](../../backend/src/HotelHR.Infrastructure/Identity/AuthService.cs) | Cài đặt: kiểm trùng cũ → khóa → `ChangePasswordAsync` (đổi SecurityStamp) → tắt cờ → `AuditLog` (không lưu mật khẩu) → thu hồi mọi refresh token → phát hành token mới có quyền |
| [ChinhSachMatKhau.cs](../../backend/src/HotelHR.Infrastructure/Identity/ChinhSachMatKhau.cs) | **Mới** – diễn giải lỗi chính sách Identity sang tiếng Việt, ngưỡng đọc từ cấu hình |
| [XacThucMutations.cs](../../backend/src/HotelHR.Api/GraphQL/Mutations/XacThucMutations.cs) | Mutation `doiMatKhau(input: { matKhauCu, matKhauMoi })` – `[Authorize]` (không đòi quyền) |
| Test | **Mới** [DoiMatKhauTests.cs](../../backend/tests/HotelHR.Tests/Infrastructure/DoiMatKhauTests.cs) (7), [DoiMatKhauGraphQLTests.cs](../../backend/tests/HotelHR.Tests/Api/DoiMatKhauGraphQLTests.cs) (2 HTTP, fixture riêng vì đổi mật khẩu `moi.demo`) |

**Kịch bản đã kiểm chứng**: trùng mật khẩu cũ; sai mật khẩu cũ (tăng bộ đếm sai); 3 kiểu không đạt chính sách (không thay đổi gì trong DB); thành công ⇒ cờ tắt, phiên cũ bị thu hồi, đăng nhập lại bằng mật khẩu mới, audit có bản ghi; end-to-end `moi.demo` đổi mật khẩu xong gọi được `tongQuanDashboard`; chưa đăng nhập ⇒ `AUTH_NOT_AUTHENTICATED`.

### B4 – Nhật ký đăng nhập ✅
**Kết quả**: build 0 warning · **100/100 pass** (+5).

| File | Thay đổi |
|---|---|
| [IThongTinYeuCau.cs](../../backend/src/HotelHR.Application/Common/IThongTinYeuCau.cs) | **Mới** – trừu tượng `DiaChiIP`, `UserAgent` (Application không phụ thuộc HttpContext) |
| [HttpThongTinYeuCau.cs](../../backend/src/HotelHR.Api/Auth/HttpThongTinYeuCau.cs) | **Mới** – đọc `RemoteIpAddress` + header `User-Agent` |
| [AuthService.cs](../../backend/src/HotelHR.Infrastructure/Identity/AuthService.cs) | `DangNhapAsync` ghi `NhatKyDangNhap` mọi lần; thất bại ⇒ `SaveChanges` **trước** khi ném lỗi; thành công ⇒ cập nhật `LanDangNhapCuoi`, lưu chung transaction với refresh token; mã nội bộ `TAI_KHOAN_VO_HIEU_HOA` (người dùng vẫn nhận `DANG_NHAP_THAT_BAI`); cắt chuỗi theo độ dài cột |
| [Program.cs](../../backend/src/HotelHR.Api/Program.cs) | Đăng ký `IThongTinYeuCau`; `UseForwardedHeaders` chỉ tin proxy trong `ReverseProxy:KnownProxies` |
| Test | **Mới** [NhatKyDangNhapTests.cs](../../backend/tests/HotelHR.Tests/Infrastructure/NhatKyDangNhapTests.cs) (5); `FakeThongTinYeuCau` trong [TestDoubles.cs](../../backend/tests/HotelHR.Tests/Common/TestDoubles.cs) |

**Kịch bản đã kiểm chứng**: thành công (IP/UA/`LanDangNhapCuoi`); sai mật khẩu; tên không tồn tại (`NguoiDungId = null`); tài khoản vô hiệu hóa (ghi lý do thật, trả lỗi chung); tài khoản bị khóa; `lamMoiToken` **không** sinh nhật ký.

### B3 – Policy theo mã quyền ✅
**Kết quả**: build 0 warning · **95/95 pass** (+8).

| File | Thay đổi |
|---|---|
| [QuyenPolicyProvider.cs](../../backend/src/HotelHR.Api/Auth/QuyenPolicyProvider.cs) | **Mới** – kế thừa `DefaultAuthorizationPolicyProvider`; tên policy ∈ `DanhSachQuyen` ⇒ policy "đã đăng nhập + có claim `quyen` đúng mã" (so khớp mã chính xác, không theo tiền tố), cache theo tên |
| [JwtAuthenticationSetup.cs](../../backend/src/HotelHR.Api/Auth/JwtAuthenticationSetup.cs) | Đăng ký provider |
| [DashboardQueries.cs](../../backend/src/HotelHR.Api/GraphQL/Queries/DashboardQueries.cs) | `[Authorize(Policy = DanhSachQuyen.DashboardXem)]` |
| [DbInitializer.cs](../../backend/src/HotelHR.Infrastructure/Data/DbInitializer.cs) | `TaiKhoanMau.BatBuocDoiMatKhau` *(kéo sớm từ B6)* |
| [appsettings.Development.json](../../backend/src/HotelHR.Api/appsettings.Development.json) | Thêm `kt.demo`, `gm.demo`, `moi.demo` (bắt buộc đổi MK) *(kéo sớm từ B6)* |
| Test | **Mới** [QuyenPolicyProviderTests.cs](../../backend/tests/HotelHR.Tests/Api/QuyenPolicyProviderTests.cs) (7); [DashboardGraphQLTests.cs](../../backend/tests/HotelHR.Tests/Api/DashboardGraphQLTests.cs) +1 HTTP; [TaiKhoanDemo.cs](../../backend/tests/HotelHR.Tests/Common/TaiKhoanDemo.cs) 6 tài khoản; [DbInitializerTests.cs](../../backend/tests/HotelHR.Tests/Infrastructure/DbInitializerTests.cs) kiểm cờ đổi MK |

**Kịch bản đã kiểm chứng**: `moi.demo` (bắt buộc đổi MK) gọi `tongQuanDashboard` ⇒ `AUTH_NOT_AUTHORIZED`, nhưng `toi` vẫn chạy; claim `NHAN_VIEN.XEM.TAO:…` **không** thỏa policy `NHAN_VIEN.XEM`; chưa xác thực ⇒ từ chối dù có claim; tên policy lạ ⇒ không tự sinh; 6 tài khoản demo seed đúng vai trò/cờ.

### B2 – Token & ngữ cảnh người dùng ✅
**Các bước đã làm**
1. ✅ Baseline: 64/64 pass.
2. ✅ Viết test trước – xác nhận RED (thiếu `MaHoaPhanQuyen`, `TenClaim.Quyen/Nhom/BatBuocDoiMatKhau`, thành viên mới của `ICurrentUser`, chữ ký `TaoAccessToken`).
3. ✅ Cài đặt → GREEN.
4. ✅ `dotnet build`: 0 warning, 0 error · `dotnet test`: **87/87 pass**.

**File thay đổi**
| File | Thay đổi |
|---|---|
| [MaHoaPhanQuyen.cs](../../backend/src/HotelHR.Application/Services/PhanQuyen/MaHoaPhanQuyen.cs) | **Mới** – quy ước chuỗi claim: quyền `MA:PHAM_VI`, nhóm `QUAN_TRI\|QUAN_LY\|NHAN_VIEN`; giải mã an toàn (chuỗi lỗi ⇒ bỏ qua, nhóm lạ ⇒ `NhanVien`) |
| [JwtOptions.cs](../../backend/src/HotelHR.Infrastructure/Identity/JwtOptions.cs) | `TenClaim` thêm `Quyen` (`quyen`), `Nhom` (`nhom`), `BatBuocDoiMatKhau` (`doi_mk`) |
| [JwtTokenService.cs](../../backend/src/HotelHR.Infrastructure/Identity/JwtTokenService.cs) | `TaoAccessToken(nguoiDung, vaiTro, quyen)`: luôn gắn `nhom`; bắt buộc đổi MK ⇒ chỉ `doi_mk=1`, **không** gắn quyền |
| [AuthService.cs](../../backend/src/HotelHR.Infrastructure/Identity/AuthService.cs) | Inject `IQuyenNguoiDungService`; đọc lại quyền từ DB **mỗi lần** phát hành token (đăng nhập, làm mới) |
| [ICurrentUser.cs](../../backend/src/HotelHR.Application/Common/ICurrentUser.cs) | Thêm `Quyen`, `NhomGiaoDien`, `BatBuocDoiMatKhau`; `PhamVi(ma)`, `CoQuyen(ma, toiThieu)` dạng default interface method |
| [HttpCurrentUser.cs](../../backend/src/HotelHR.Api/Auth/HttpCurrentUser.cs) | Đọc claim mới; parse quyền 1 lần/request, cache `HttpContext.Items` |
| [TestDoubles.cs](../../backend/tests/HotelHR.Tests/Common/TestDoubles.cs) | `FakeCurrentUser` thêm `DsQuyen`, `NhomGiaoDien`, `BatBuocDoiMatKhau` |
| [MaHoaPhanQuyenTests.cs](../../backend/tests/HotelHR.Tests/Application/MaHoaPhanQuyenTests.cs) | **Mới** – 16 test mã hóa/giải mã, chuỗi sai định dạng |
| [JwtTokenServiceTests.cs](../../backend/tests/HotelHR.Tests/Infrastructure/JwtTokenServiceTests.cs) | +2 test: claim quyền/nhóm; token rỗng quyền khi bắt buộc đổi MK |
| [HttpCurrentUserTests.cs](../../backend/tests/HotelHR.Tests/Api/HttpCurrentUserTests.cs) | **Mới** – 3 test: đọc quyền/phạm vi/`CoQuyen`, cờ đổi MK, chưa đăng nhập |
| [AuthServiceTests.cs](../../backend/tests/HotelHR.Tests/Infrastructure/AuthServiceTests.cs) | +2 test tích hợp SQLite (xem dưới) |

**Kịch bản đã kiểm chứng**
- Đăng nhập `admin` ⇒ token có `nhom=QUAN_TRI`, `VAI_TRO.QUAN_LY:TOAN_KHACH_SAN`, **không** có `BANG_LUONG.XEM`.
- Xóa mềm quyền `DANH_MUC.QUAN_LY` của Admin trong ma trận ⇒ token sau `lamMoiToken` **không còn** quyền đó (đúng PRD "hiệu lực ở lần làm mới kế tiếp").
- Tài khoản `BatBuocDoiMatKhau` đăng nhập ⇒ 0 claim `quyen`, có `doi_mk=1`, vẫn có `nhom`.
- `CoQuyen(DASHBOARD.XEM, ToanKhachSan)` với phạm vi `BoPhan` ⇒ false; claim rác bị bỏ qua không làm lỗi request.

**Ảnh hưởng bên ngoài**: token phát hành từ nay **có thêm claim** (`quyen`, `nhom`, có thể `doi_mk`) – không phá client hiện có. Schema GraphQL **không đổi**; chưa policy nào dùng quyền (B3). Token cũ (phát hành trước B2) thiếu claim mới ⇒ đọc ra nhóm `NhanVien`, 0 quyền cho đến lần làm mới kế tiếp (≤ 15 phút) – chấp nhận được ở môi trường dev.

### B1 – Quyền người dùng từ DB ✅
**Các bước đã làm**
1. ✅ Baseline: `dotnet test` → 53/53 pass.
2. ✅ Viết test trước (TDD) – xác nhận RED (lỗi biên dịch `QuyenNguoiDung` chưa tồn tại).
3. ✅ Cài đặt code → GREEN.
4. ✅ `dotnet build`: 0 warning, 0 error · `dotnet test`: **64/64 pass**.

**File thay đổi**
| File | Thay đổi |
|---|---|
| [IQuyenNguoiDungService.cs](../../backend/src/HotelHR.Application/Services/PhanQuyen/IQuyenNguoiDungService.cs) | **Mới** – record `QuyenCuaToi(Ma, PhamVi)`, `QuyenNguoiDung(NhomGiaoDien, Quyen)`, interface `IQuyenNguoiDungService.LayAsync` |
| [PhanQuyenGiaoDien.cs](../../backend/src/HotelHR.Application/Services/PhanQuyen/PhanQuyenGiaoDien.cs) | Thêm hàm thuần `XacDinhNhom(IEnumerable<NhomGiaoDien>)`, `GopQuyen(...)`; API cũ theo tên vai trò đánh dấu **TẠM GIỮ đến B6** |
| [QuyenNguoiDungService.cs](../../backend/src/HotelHR.Infrastructure/Identity/QuyenNguoiDungService.cs) | **Mới** – 2 truy vấn: `NguoiDungVaiTro → VaiTro.NhomGiaoDien` và `VaiTroQuyen → Quyen.Ma` (global filter loại dòng xóa mềm) |
| [DependencyInjection.cs](../../backend/src/HotelHR.Infrastructure/DependencyInjection.cs) | Đăng ký `IQuyenNguoiDungService` (scoped) |
| [GopQuyenTests.cs](../../backend/tests/HotelHR.Tests/Application/GopQuyenTests.cs) | **Mới** – 6 test hàm thuần (nhóm cao nhất, phạm vi rộng nhất, sắp theo mã, rỗng) |
| [QuyenNguoiDungServiceTests.cs](../../backend/tests/HotelHR.Tests/Infrastructure/QuyenNguoiDungServiceTests.cs) | **Mới** – 5 test trên SQLite |

**Kịch bản đã kiểm chứng**
- TBP + NhanVien ⇒ nhóm `QuanLy`; `DASHBOARD.XEM`, `DON.TAO` = `BoPhan`; `PHIEU_LUONG.XEM` = `CaNhan` (chỉ đến từ vai trò NhanVien); không trùng mã.
- Vai trò tùy biến "Giám sát buồng phòng" (nhóm `QuanLy`, chỉ `LICH.XEM:BoPhan`) ⇒ nhóm `QuanLy`, đúng 1 quyền – **lỗi cũ "vai trò tùy biến rơi về nhóm Nhân viên" đã được xử lý ở tầng dữ liệu**.
- Không có vai trò ⇒ nhóm `NhanVien`, 0 quyền.
- Admin ⇒ không có `BANG_LUONG.XEM`, luôn có `TAI_KHOAN.QUAN_LY` + `VAI_TRO.QUAN_LY` toàn KS.
- Dòng ma trận bị xóa mềm ⇒ quyền mất hiệu lực.

**Chưa thay đổi hành vi bên ngoài**: service mới chưa được gọi ở đâu (token, `toi`, Dashboard vẫn như cũ) – sẽ nối ở B2 và B6. Schema GraphQL không đổi.

## 3. Nợ kỹ thuật / việc chuyển tiếp

| Phát sinh ở | Nội dung | Xử lý ở |
|---|---|---|
| B1 | ~~`PhanQuyenGiaoDien.XacDinhNhom(IEnumerable<string>)` / `XacDinhPhamVi(...)` (ánh xạ cứng theo tên vai trò)~~ | ✅ **Đã xử lý ở B6** |
| B5 | Access token cũ còn hiệu lực ≤ 15 phút sau khi đổi mật khẩu (không có danh sách đen access token) | Chấp nhận ở M0; cân nhắc kiểm `SecurityStamp` trong `OnTokenValidated` nếu yêu cầu bảo mật tăng |
| T | ⚠️ 1 lần (trong lần chạy đầu) tab A trả `lamMoi() = false` sau vòng làm mới đồng thời 2 tab; **không tái hiện** qua 3 lần chạy lại + 42 vòng có ghi log mạng (khóa Web Locks và việc đọc lại token luôn đúng). Lúc đó Vite vừa tối ưu lại dependency ⇒ nghi do môi trường dev | Đã thêm `console.warn` (chỉ dev) ghi mã lỗi mỗi lần làm mới thất bại; người nghiệm thu chạy lại S8 bằng tay |
| T | BE: `LamMoiTokenAsync` không khóa dòng – 2 request **cùng** refresh token đến đồng thời có thể cùng thành công (FE đã tuần tự hóa nên không gặp) | Cân nhắc thêm concurrency token (`RowVersion`) cho `RefreshToken` – cần migration, để M2.9 |
| T | FE chưa có Vitest cho hàm thuần `thoaMan`, `laDuongDanNoiBo` | Thêm khi dựng hạ tầng test FE |
| B6 | Tài khoản demo chưa liên kết hồ sơ `NhanVien` ⇒ `nhanVienId`/`tenBoPhan` = null, nhóm menu *Cá nhân* ẩn | **M2.1** (đã ghi ROADMAP) |
