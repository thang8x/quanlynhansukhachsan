# ROADMAP – Hệ thống Quản lý Nhân sự Khách sạn

> Tham chiếu nghiệp vụ: [PRD.md](PRD.md) · Quy tắc làm việc: [CLAUDE.md](../CLAUDE.md)

## Nguyên tắc chung
- **Cuốn chiếu theo chiều dọc**: mỗi tính năng làm trọn **DB (Entity + Migration) → GraphQL (Query/Mutation + test) → Vue UI** rồi mới sang tính năng kế tiếp.
- Mỗi tính năng lớn: lên kế hoạch (Plan Mode) trước khi code.
- Milestone sau chỉ bắt đầu khi milestone trước đạt Definition of Done.

### Definition of Done (áp dụng mọi milestone)
- [ ] `dotnet build` và `dotnet test` pass.
- [ ] `npm run build` (gồm type-check) pass; type GraphQL sinh lại bằng codegen, không lỗi.
- [ ] Migration EF Core đã tạo (`dotnet ef migrations add <Ten>`) và `/database/schema.sql` đã cập nhật (`dotnet ef migrations script --idempotent`).
- [ ] Seed data cho tính năng mới (nếu có) trong `/database/seed`.
- [ ] Phân quyền đúng ma trận ở PRD §2; dữ liệu `Date`/`DateTime`/non-null khớp giữa schema và query FE.
- [ ] Demo được luồng nghiệp vụ end-to-end trên UI.

```mermaid
flowchart LR
    M1[M1<br/>Khung dự án] --> M2[M2<br/>Hồ sơ NV & Bộ phận]
    M2 --> M3[M3<br/>Hợp đồng LĐ]
    M3 --> M4[M4<br/>Nghỉ phép, Nghỉ bù<br/>& Tăng ca]
    M4 --> M5[M5<br/>Ca xoay vòng<br/>& Chấm công]
    M5 --> M6[M6<br/>Tính lương]
    M6 --> M7[M7<br/>Bảo hiểm & Thuế TNCN<br/>Hoàn thiện, go-live]
```

---

## M1 – Dựng khung dự án (Foundation)
**Mục tiêu**: Có bộ khung chạy được end-to-end (đăng nhập → gọi GraphQL → hiển thị), sẵn sàng thêm phân hệ.

**Backend** (`/backend`) — ✅ hoàn thành 2026-12-17 (16 test pass)
- [x] Solution .NET 10: `HotelHR.Api` (GraphQL host), `HotelHR.Application` (nghiệp vụ, service), `HotelHR.Domain` (entity, enum, quy tắc), `HotelHR.Infrastructure` (EF Core, DbContext, Identity), `HotelHR.Tests`.
- [x] EF Core + SQL Server, `BaseEntity` (Id, audit, soft delete, RowVersion), interceptor tự điền audit + ghi `AuditLog`, global query filter `DaXoa`.
- [x] HotChocolate 16: scalar `Date`/`DateTime`/`LocalTime`/`Decimal`, filtering/sorting/projections, mutation conventions (`{ ketQua, loi }`), error filter → `LoiNghiepVu`, giới hạn độ sâu truy vấn, tắt introspection ngoài Development. *(DataLoader: áp dụng từ M2 khi có quan hệ dữ liệu.)*
- [x] Xác thực: ASP.NET Identity + JWT – `dangNhap`, `lamMoiToken`, `dangXuat`, `toi` (access 15 phút / refresh 7 ngày, xoay vòng + phát hiện dùng lại), khóa tài khoản sau 5 lần sai, 6 vai trò. *(Policy phạm vi bộ phận → chuyển sang M2 vì cần bảng `BoPhan`.)*
- [x] Bảng cấu hình `ThamSoHeThong` (key–value có ngày hiệu lực), `AuditLog`.
- [x] Logging (Serilog), health check `/health`, CORS, `appsettings` theo môi trường.

**Backend bổ sung cho Login & Dashboard** — ✅ hoàn thành 2026-12-17 (tổng 38 test pass)
- [x] Trả thêm `nhomGiaoDien: NhomGiaoDien!` (`QUAN_TRI` | `QUAN_LY` | `NHAN_VIEN`) trong `ThongTinNguoiDung` (cả `toi` và `dangNhap`) – backend là nguồn sự thật duy nhất của ánh xạ vai trò → nhóm (`Application/Services/PhanQuyen/PhanQuyenGiaoDien`).
- [x] Query `tongQuanDashboard: TongQuanDashboard!` [Authorize] gồm `phamVi`, `nhomGiaoDien` và các khối nullable có resolver riêng `kpiNhanSu`, `theCaNhan`, `canhBaoHopDong`, `hangChoDuyet` (lỗi một khối không làm hỏng khối khác); **phạm vi dữ liệu** (`TOAN_KHACH_SAN` / `BO_PHAN` / `CA_NHAN`) tự xác định theo vai trò. Mỗi khối có cờ `daTrienKhai` – M1 trả `false` + dữ liệu rỗng; M2–M5 nối nguồn thật tại các `TODO(Mx)` trong `DashboardService`. Số ngày cảnh báo lấy từ cấu hình `Dashboard:SoNgayCanhBaoHetHan` (30).
- [x] Seed tài khoản mẫu từ cấu hình `Seed:TaiKhoanMau` – **chỉ khai báo trong `appsettings.Development.json`**: `hr.demo` (HR), `tbp.demo` (Trưởng bộ phận), `nv.demo` (Nhân viên), mật khẩu `Demo@12345`.
- [x] Test: ánh xạ vai trò → nhóm/phạm vi (gồm nhiều vai trò, vai trò lạ), DashboardService, seed tài khoản demo, integration test dashboard qua HTTP cho cả 4 tài khoản.

**Frontend** (`/frontend`) — ⏳ đang làm (1.1 ✅ 2026-12-17; xem `frontend/README.md`)

*1.1 Nền tảng* — ✅ hoàn thành 2026-12-17
- [x] Vue 3 (`<script setup>`) + Vite 8 + TypeScript 6 (strict) + TailwindCSS 4, Vue Router 5, Pinia 4. Giao diện theo skill **`win11-fluent-ui`** (Mica/Acrylic, accent `#0067C0`, font Segoe UI Variable, icon `lucide-vue-next` stroke 1.75) – token Light/Dark trong `src/assets/main.css`, tự dựng bộ component `Win*` thay vì thư viện UI bên ngoài.
- [x] Apollo Client 3 (+ `@vue/apollo-composable` 4, bản ổn định) + `@graphql-codegen` client-preset sinh `TypedDocumentNode` từ `backend/schema.graphql`; operation M1 (`dangNhap`, `lamMoiToken`, `dangXuat`, `toi`, `phienBanHeThong`) trong `src/graphql/`. Dev dùng proxy Vite `/graphql` → `:5188`.
- [x] Tiện ích dùng chung: `utils/dinhDang.ts` (tiền VND, ngày `dd/MM/yyyy`, `LocalDate` không lệch múi giờ), `utils/loi.ts` (`moPayload` cho `{ ketQua, loi { ma message } }`, `chuanHoaLoi` cho lỗi Apollo/mạng), `useDataTable` (lọc không dấu/sắp xếp/phân trang), vee-validate + zod (thông điệp tiếng Việt – `plugins/zod.ts`), toast `useThongBaoStore`.
- [x] Component nền `/components/ui`: `WinButton`, `WinTextBox`, `WinCard`, `WinBadge`, `WinDataTable`, `WinModal`, `WinDialog`, `WinEmptyState`, `WinSkeleton` + phụ trợ `WinCheckbox`, `WinPagination`, `WinInfoBar`, `WinSpinner`, `WinToastHost`. Trang xem nhanh (chỉ dev): `/thu-vien-giao-dien`.

> **1.2 + 1.3 = Module 0** – phân tích thiết kế, trình tự task (B1–B6 backend → F1–F7 frontend) và kịch bản nghiệm thu tại [`docs/module-0/`](module-0/README.md). Module 0 kéo thêm từ M2.9: ghi nhật ký đăng nhập, bắt buộc đổi mật khẩu + `doiMatKhau`, nhóm giao diện đọc từ bảng `VaiTro`, quyền người dùng trong token/`toi` (PRD §11.1 #16–17).

*1.2 Màn hình Đăng nhập (JWT), menu theo quyền & khung ứng dụng*

- **Menu và route guard theo mã quyền + phạm vi** (PRD §2.5, bảng đầy đủ: [module-0/02-cau-truc-menu.md](module-0/02-cau-truc-menu.md)); mục của milestone sau hiện dạng *"Sắp có"*. **Nhóm giao diện** (`QUAN_TRI` / `QUAN_LY` / `NHAN_VIEN`, đọc từ `VaiTro.NhomGiaoDien`) chỉ quyết định bố cục Dashboard. Backend kiểm tra bằng **policy theo mã quyền** (`[Authorize(Policy = "MA.QUYEN")]`).
- [ ] **Backend Module 0** (B1–B6 – [module-0/03-backend.md](module-0/03-backend.md)): quyền người dùng từ DB, claim `quyen`/`nhom`, policy provider, nhật ký đăng nhập, `doiMatKhau`, mở rộng `toi`, Dashboard theo quyền `DASHBOARD.XEM`, seed `kt.demo`/`gm.demo`/`moi.demo`.
- [ ] **Màn hình đổi mật khẩu** (bắt buộc sau đăng nhập khi `batBuocDoiMatKhau`, hoặc tự nguyện từ menu tài khoản).
- [ ] **UI màn hình Đăng nhập** (`/dang-nhap`): nền Mica, card trung tâm bo 8px, logo + tên khách sạn; ô *Tên đăng nhập*, *Mật khẩu* (nút hiện/ẩn), checkbox *Ghi nhớ đăng nhập*, nút *Đăng nhập* (trạng thái loading, chặn bấm lặp); hỗ trợ Enter để gửi.
- [ ] **Thông báo lỗi** theo mã: `DANG_NHAP_THAT_BAI` → "Tên đăng nhập hoặc mật khẩu không đúng"; `TAI_KHOAN_BI_KHOA` → "Tạm khóa 15 phút do sai 5 lần"; lỗi mạng → thông báo kết nối.
- [ ] **Quản lý phiên**: access token chỉ giữ trong bộ nhớ (Pinia); refresh token lưu `localStorage` nếu chọn *Ghi nhớ*, ngược lại `sessionStorage`. Khi F5: dùng refresh token gọi `lamMoiToken` để khôi phục phiên.
- [ ] **Tự làm mới token**: Apollo link bắt lỗi `AUTH_NOT_AUTHENTICATED` → gọi `lamMoiToken` **một lần** (gom các request đồng thời), thử lại request; thất bại → xóa phiên, chuyển `/dang-nhap?quayLai=<route>`.
- [ ] **Đăng xuất**: gọi `dangXuat` thu hồi refresh token, xóa cache Apollo + store.
- [ ] **Route guard**: `meta.dieuKien` (quyền + phạm vi, lấy từ registry menu) cho từng route; chưa đăng nhập → `/dang-nhap`; bắt buộc đổi mật khẩu → `/doi-mat-khau`; không đủ quyền → trang 403 *"Bạn không có quyền truy cập"*; đã đăng nhập mà vào `/dang-nhap` → về Dashboard; `quayLai` chỉ nhận đường dẫn nội bộ.
- [ ] **Layout ứng dụng** (sau đăng nhập): sidebar Acrylic 260px (ô tìm nhanh, menu theo nhóm, vạch chỉ báo active), header (tên + vai trò người dùng, menu tài khoản, đăng xuất), vùng nội dung cuộn độc lập với tiêu đề trang 24px.

*1.3 Màn hình chính – Dashboard* (`/`) – wireframe 3 biến thể & trạng thái khối: [module-0/01-phan-tich-ux.md §6](module-0/01-phan-tich-ux.md#6-dashboard-), task F7: [module-0/04-frontend.md](module-0/04-frontend.md#f7--dashboard)

| Khối | Nội dung | Phạm vi theo nhóm | Nguồn dữ liệu có từ |
|---|---|---|---|
| **KPI nhân sự** (hàng thẻ số) | Tổng NV đang làm · NV mới trong tháng · Nghỉ việc trong tháng (tỷ lệ nghỉ việc) · Đang thử việc · Cơ cấu theo bộ phận và nhóm lao động BO/Xoay ca | Quản trị, GM, Kế toán: toàn KS · TBP: bộ phận · Nhân viên: *ẩn*, thay bằng thẻ cá nhân (ngày vào làm, bộ phận, số dư phép) | M2 (số dư phép: M4) |
| **Cảnh báo hợp đồng** | HĐ hết hạn trong ≤ 30 ngày · Thử việc sắp kết thúc · HĐ đã hết hạn chưa xử lý · Chứng chỉ bắt buộc (ATTP, khám sức khỏe) hết hạn ≤ 30 ngày; badge `#FFF4CE/#9D5D00` (sắp hết) và đỏ (đã hết), bấm vào mở chi tiết | Quản trị: toàn KS · TBP: bộ phận · Nhân viên: HĐ/chứng chỉ của chính mình | M3 (chứng chỉ: M2) |
| **Hàng chờ duyệt** | Danh sách đơn nghỉ phép, phiếu OT, đổi ca, giải trình chấm công, bảng công chờ xác nhận, bảng lương chờ duyệt; số lượng theo loại, sắp theo hạn; nút *Duyệt/Từ chối* nhanh | Người có quyền duyệt (HR, TBP, GM, Kế toán) theo luồng PRD §6.3/§7.1 · Nhân viên: *"Đơn của tôi"* + trạng thái | M4 (bảng lương: M5) |

- [ ] Mỗi khối là một component độc lập, có **skeleton** khi tải, **EmptyState** khi chưa có dữ liệu (M1: hiển thị *"Dữ liệu sẽ có khi triển khai phân hệ …"*), lỗi một khối không làm hỏng cả trang.
- [ ] Bố cục: hàng KPI 4 thẻ trên cùng, bên dưới 2 cột (Cảnh báo hợp đồng | Hàng chờ duyệt); responsive 1 cột trên điện thoại (TBP duyệt đơn bằng mobile).
- [ ] Trang **Thông tin hệ thống** (nhóm Quản trị): gọi `phienBanHeThong`, hiển thị phiên bản, môi trường, giờ máy chủ.

**Database & DevOps**
- [x] Migration `KhoiTao`, `/database/schema.sql`, seed tài khoản Admin + vai trò.
- [x] ~~`docker-compose`~~ bỏ qua (máy dev dùng SQL Server Express); hướng dẫn chạy nhanh trong `backend/README.md`.
- [ ] CI (GitHub Actions): ✅ build + test + kiểm tra migration BE · ✅ build FE (npm ci → codegen + kiểm tra `generated/` khớp schema → build) · ⏳ chờ chạy xanh lần đầu trên GitHub.

**Deliverable** (nghiệm thu theo [module-0/05-kiem-thu-nghiem-thu.md](module-0/05-kiem-thu-nghiem-thu.md)): Đăng nhập bằng các tài khoản demo (`admin`, `hr.demo`, `tbp.demo`, `kt.demo`, `gm.demo`, `nv.demo`, `moi.demo`) → mỗi tài khoản thấy đúng menu theo quyền và Dashboard theo nhóm (các khối ở trạng thái EmptyState); truy cập không đủ quyền bị chặn 403; tài khoản bắt buộc đổi mật khẩu bị chuyển tới màn hình đổi mật khẩu; token hết hạn được làm mới trong suốt; trang "Thông tin hệ thống" gọi `phienBanHeThong` thành công; CI xanh (BE + FE).

---

## Mô hình dữ liệu cốt lõi (M2–M7) — ✅ dựng trước 2026-12-17
- [x] Toàn bộ entity, khóa ngoại, ràng buộc cho các phân hệ M2–M6 (35 bảng nghiệp vụ) – migration `ThemMoHinhDuLieuCotLoi`, script `/database/init_schema.sql` + `schema.sql`; thiết kế chi tiết tại [THIET_KE_CSDL.md](THIET_KE_CSDL.md).
- [x] Tài khoản & phân quyền động, danh mục dùng chung – migration `ThemTaiKhoanVaDanhMuc`: đổi tên bảng Identity sang tiếng Việt (`NguoiDung`, `VaiTro`, `NguoiDungVaiTro`…), `Quyen` + `VaiTroQuyen` (ma trận mặc định PRD §2), `NhatKyDangNhap`, `LoaiDanhMuc` + `DanhMuc` (138 mục seed); NV thêm dân tộc, tôn giáo, quốc tịch, học vấn, hôn nhân, quê quán.
- [x] Quyết định nhân sự, BHXH, thuế TNCN, hồ sơ kê khai – migration `ThemQuyetDinhBaoHiemThue` (12 bảng: `ChucVu`, `QuyetDinhNhanSu`, `QuyetDinhPhuCap`, `BoNhiemChucVu`, `HoSoKeKhai`, `BienDongBaoHiem`, `BangDongBaoHiem`, `BangDongBaoHiemChiTiet`, `HoSoHuongCheDo`, `HoSoThueNam`, `QuyetToanThueChiTiet`, `ChungTuKhauTruThue`); 7 quyền mới (Id 38–44); NV đổi `SoSoBHXH` → `MaSoBHXH` + thông tin BH/cư trú/công đoàn.
- Cột **DB** trong bảng lát cắt của M2–M7 đã có sẵn mô hình; mỗi lát cắt vẫn làm tiếp GraphQL → UI → seed và chỉ bổ sung migration khi cần điều chỉnh.

---

## M2 – Hồ sơ nhân viên & Bộ phận
**Mục tiêu**: HR quản lý đầy đủ tổ chức và hồ sơ nhân viên khách sạn.

> **Chi tiết thiết kế & kế hoạch triển khai**: [`docs/module-2/`](module-2/README.md) (SRS, nghiệp vụ, CSDL, API, giao diện, WBS đợt 2A–2F, kế hoạch kiểm thử, tiến độ).

| Lát cắt dọc | DB | GraphQL | UI |
|---|---|---|---|
| 2.0 Danh mục dùng chung | `LoaiDanhMuc`, `DanhMuc` (seed dân tộc, tôn giáo, quốc tịch, học vấn, quan hệ, ngân hàng, lý do nghỉ việc); **mới**: bảng `TinhThanh` (seed 34 hiện hành + 29 tên cũ, `SapNhapVaoId`), NV thêm `NoiSinhTinhThanhId`, `QueQuanTinhThanhId` + chi tiết (cột `QueQuan` hiện có giữ làm chi tiết) – migration `ThemTinhThanh` | `danhSachLoaiDanhMuc`, `danhMucTheoLoai`, `taoDanhMuc`, `capNhatDanhMuc`, `ngungDanhMuc`, `danhSachTinhThanh` | Màn hình danh mục (PRD §3.5); combobox dùng chung cho form NV; combobox tỉnh thành (bật "gồm tên cũ") |
| 2.1 Bộ phận | `BoPhan` (cây, nhóm lao động mặc định, cờ hưởng SVC) + seed Lễ tân, Buồng phòng, F&B, Bếp…; seed dev **liên kết tài khoản demo ↔ hồ sơ NV** (để nhóm menu *Cá nhân* & chip bộ phận của Module 0 hiển thị) | `danhSachBoPhan`, `cayBoPhan`, `taoBoPhan`, `capNhatBoPhan` | Cây bộ phận, form, gán trưởng BP |
| 2.2 Chức danh & cấp bậc | `ChucDanh`, `CapBac` | `danhSachChucDanh`, `taoChucDanh` | Danh mục |
| 2.3 Hồ sơ NV | `NhanVien` (gồm nhóm lao động BO / Xoay ca), `NguoiPhuThuoc` | `danhSachNhanVien` (lọc/tìm/phân trang), `chiTietNhanVien`, `taoNhanVien`, `capNhatNhanVien`, `themNguoiPhuThuoc` | Danh sách, form nhiều tab, ảnh đại diện |
| 2.4 Chứng chỉ & tài liệu | `ChungChi`, `TaiLieu` (lưu file local/blob) | `chungChiSapHetHan`, upload | Tab chứng chỉ, cảnh báo hết hạn |
| 2.5 Điều chuyển & nghỉ việc – *thực hiện qua QĐ (2.10), xem module-2 D2* | `LichSuCongTac` | `dieuChuyenNhanVien`, `choNghiViec` (tiện ích sinh QĐ `Nhap`, không sửa thẳng NV) | Timeline lịch sử công tác |
| 2.6 Self-service | – | `hoSoCuaToi` | Trang "Hồ sơ của tôi" |
| 2.7 Phạm vi bộ phận | Liên kết `NguoiDung` ↔ `NhanVien` | Policy lọc dữ liệu theo `BoPhanId` cho TBP (chuyển từ M1) | – |
| 2.8 Dashboard | – | Nối `kpiNhanSu` + cảnh báo chứng chỉ trong `canhBaoHopDong` | Khối KPI & cảnh báo chứng chỉ hiển thị dữ liệu thật |
| 2.9 Tài khoản & phân quyền động | `NguoiDung`, `VaiTro`, `Quyen`, `VaiTroQuyen`, `NhatKyDangNhap` | `danhSachTaiKhoan`, `taoTaiKhoan`, `khoaTaiKhoan`, `datLaiMatKhau`, `ganVaiTro`, `danhSachVaiTro`, `taoVaiTro` (chọn nhóm giao diện), `maTranQuyen`, `capNhatQuyenVaiTro`, `nhatKyDangNhap` (query xem); ~~`doiMatKhau`~~, ~~ghi nhật ký đăng nhập~~, ~~policy theo mã quyền~~ → **đã chuyển sang Module 0**; áp policy mã quyền + lọc phạm vi cho các resolver M2 | Quản lý tài khoản, ma trận quyền (lưới vai trò × quyền, chọn phạm vi), xem nhật ký đăng nhập; ~~màn hình bắt buộc đổi mật khẩu~~ → Module 0 |
| 2.10 Quyết định nhân sự & bổ nhiệm (phần tổ chức) | `ChucVu`, `QuyetDinhNhanSu`, `BoNhiemChucVu`; `LichSuCongTac.QuyetDinhId` | `danhSachQuyetDinh`, `taoQuyetDinh`, `kyQuyetDinh`, `apDungQuyetDinh` (điều chuyển, bổ nhiệm/miễn nhiệm, thôi việc – chưa gồm lương), `danhSachChucVu`, `nhiemKyChucVu` | Danh sách & form quyết định, luồng ký, timeline chức vụ trong hồ sơ NV |
| 2.11 Tuyển dụng & tiếp nhận (PRD §3.7) – *làm sau 2.3 và 2.10* | **Mới** – migration `ThemTuyenDung`: `PhieuNhuCauTuyenDung`, `HoSoTuyenDung`, `PhongVanUngVien`, `LichSuXuLyTuyenDung`; `NhanVien.HoSoTuyenDungId`; 4 quyền `TUYEN_DUNG.*` (Id 45–48) + ma trận seed; danh mục `NGUON_TUYEN_DUNG`, `LY_DO_KHONG_TUYEN`; tham số thời hạn lưu hồ sơ ứng viên | Query/mutation theo PRD §9.2 (dòng *Tuyển dụng*); **`tiepNhanUngVien`** là một transaction (tạo NV + chứng chỉ + tài liệu + QĐ tiếp nhận nháp); `huyTiepNhanUngVien`; job ẩn danh hóa hồ sơ quá hạn; Dashboard: thêm `TUYEN_DUNG.DUYET` vào chế độ hàng chờ *Cần tôi duyệt* | Menu *Nhân sự › Tuyển dụng*: danh sách & form phiếu nhu cầu + luồng duyệt; bảng hồ sơ ứng viên theo trạng thái (dạng bảng + kanban), lịch & đánh giá phỏng vấn, đề nghị tuyển dụng, form **Tiếp nhận** (điền sẵn, báo trường còn thiếu) |

**Deliverable**: Import/nhập ≥ 50 nhân viên mẫu thuộc các bộ phận; chạy trọn quy trình tuyển dụng (TBP lập phiếu → HR thẩm định → GM duyệt → 2 ứng viên → tiếp nhận 1) tạo ra hồ sơ NV đầy đủ, không nhập lại; nơi sinh/quê quán chọn từ danh mục tỉnh thành; TBP chỉ thấy NV bộ phận mình; dashboard cảnh báo chứng chỉ sắp hết hạn; Admin tạo vai trò tùy biến và chỉnh ma trận quyền có hiệu lực; bổ nhiệm Trưởng bộ phận bằng quyết định cập nhật đúng trưởng BP.

---

## M3 – Hợp đồng lao động
**Mục tiêu**: Quản lý vòng đời hợp đồng (lập → GM duyệt → in trình ký theo mẫu → xác nhận đã ký → hiệu lực) và lịch sử lương – nền tảng dữ liệu cho tính lương.
**Thiết kế chi tiết**: [`docs/module-3/`](module-3/README.md) (cập nhật 2026-12-21 theo PRD v0.6; 2026-12-23 theo PRD v0.7 – lương thỏa thuận = lương cơ bản + lương hiệu quả, đề xuất tăng lương; 2026-12-23 theo PRD v0.8 – 3C bản cơ bản, bản scan tạm hoãn). **Quy tắc UI**: thêm / sửa = trang riêng; drawer chỉ xem tóm tắt; xóa / hủy / duyệt = hộp thoại.

| Lát cắt dọc | Đợt | DB | GraphQL | UI |
|---|---|---|---|---|
| 3.1 Nền tảng | 3A | `LoaiPhuCap` (cờ chịu thuế/tính BH), `ThongTinDonVi`, `LuongToiThieuVung`, `NguoiKyDaiDien`, tham số `HD_*`, quyền `HOP_DONG.DUYET`, `MAU_VAN_BAN.QUAN_LY`, `HOP_DONG.XEM_LUONG` | CRUD phụ cấp, người ký, đơn vị | Trang cấu hình hợp đồng |
| 3.2 Hợp đồng & duyệt | 3B | `HopDong` (trạng thái mở rộng `ChoDuyet/ChoKy/DaKy/DaHuy`, `LuongHieuQua`), `HopDongPhuCap`, `LichSuXuLyHopDong` | `taoHopDongLaoDong`, `trinhDuyetHopDong`, `duyetHopDong`, `traLaiHopDong`, `thuHoiHopDong`, `huyHopDong`, `danhSachHopDong`, `goiYHopDong` | Danh sách + drawer tóm tắt, trang lập/sửa, chi tiết, tab HĐ hồ sơ NV, HĐ của tôi |
| 3.3 Mẫu văn bản & in trình ký *(🟨 bản cơ bản xong 2026-12-23 – BE + FE, test BE 422/422, FE 127/127; chưa: scan (hoãn), xem trước, nhập HĐ đã ký, E2E)* | 3C | `MauVanBan`, `MauVanBanPhienBan`, `LichSuInVanBan`; ~~bản scan~~ (tạm hoãn) | `taiLenMauVanBan`, ~~`xemTruocMauVanBan`~~ (chưa), `truongTronMauVanBan`, `thongTinIn`, `inTrinhKyHopDong`, `xacNhanDaKyHopDong`, `kichHoatHopDong` | Tab "Mẫu văn bản" trong Cấu hình hợp đồng (trường trộn, phiên bản), trang in trình ký (.docx/.pdf), dialog xác nhận đã ký / kích hoạt |
| 3.4 Phụ lục, lương áp dụng & quyết định *(✅ xong 2026-12-23 – BE + FE, migration `MoRongPhuLucHopDong` đã áp DB dev, test BE 443/443, FE 141/141; điểm lệch đã duyệt – PRD v0.10; chưa: E2E)* | 3D | `PhuLucHopDong` (trạng thái; ~~scan~~ hoãn), `PhuLucPhuCapDeXuat`, `vw_LuongApDung`; `QuyetDinhPhuCap`, `PhuLucHopDong.QuyetDinhId` | `taoPhuLucHopDong` (+ quy trình như HĐ), `luongApDungTheoNgay`, `luongApDungTheoKhoang`; `apDungQuyetDinh` mở rộng: QĐ thay đổi lương / bổ nhiệm / miễn nhiệm (cắt phụ cấp chức vụ) sinh phụ lục `ChoKy`; QĐ thôi việc chấm dứt HĐ; tiếp nhận sinh HĐ thử việc nháp | Trang lập phụ lục, dòng thời gian lương & phụ lục |
| 3.5 Job, cảnh báo, BHXH | 3E | – *(v0.11: bỏ `vw_HopDongSapHetHan`; index chống trùng biến động BH tùy chọn)* | Job kích hoạt / hết hạn; ~~`hopDongSapHetHan`~~ ⇒ `xuatDanhSachHopDong`; nối `canhBaoHopDong` (HĐ ≤ 30 ngày, thử việc sắp hết, HĐ quá hạn); biến động BHXH **tăng mới** (kích hoạt HĐ), **điều chỉnh** (đổi lương đóng BH/chức danh), **giảm** (áp dụng QĐ thôi việc – v0.11) | Khối Cảnh báo hợp đồng dữ liệu thật; danh sách HĐ sắp hết hạn |
| 3.6 Dữ liệu mẫu & nghiệm thu | 3F | Seed NV + HĐ mẫu (cờ `Seed:DuLieuMau`, chỉ Development / E2E), 4 mẫu .docx chuẩn, DB `HotelHR_E2E` | – | E2E Playwright, UAT |
| 3.7 Đề xuất tăng lương *(2026-12-23 – chờ phân tích, PRD §4.8, §11.2 #20)* | sau 3D | Hệ số hiệu quả tháng, đề xuất tăng lương (TBD) | Đề xuất → QĐ `ThayDoiLuong` → phụ lục (TBD) | TBD |

**Kiểm thử trọng tâm**: `luongApDungTheoNgay` trả đúng lương khi có nhiều phụ lục (coalesce từng trường); chuyển thử việc → chính thức cập nhật trạng thái NV; quy tắc 2 lần XĐTH / 36 tháng / 85% / lương tối thiểu vùng; trộn mẫu .docx (run Word bị tách, bảng lặp phụ cấp, số tiền bằng chữ); in lại ghi lịch sử & mã tra cứu; quyết định bổ nhiệm có phụ cấp → phụ lục + biến động BHXH đúng tháng hiệu lực; miễn nhiệm đóng nhiệm kỳ và cắt phụ cấp; TBP không thấy lương.

**Deliverable**: 100% NV mẫu có HĐ hiệu lực; in trình ký HĐ & phụ lục từ mẫu Word; tra cứu được lương áp dụng tại một ngày bất kỳ.

---

## Đánh số lại mốc (2026-12-23, PRD v0.12 §11.1 #27)
Nghỉ phép, nghỉ bù & tăng ca tách khỏi mốc Ca & Chấm công và làm **trước**. Mốc M4 tự đủ: tự quản lý ngày lễ, dùng lịch quy ước, có chốt kỳ đơn từ. Ca & Chấm công cắm vào sau qua giao diện nguồn lịch / giờ thực tế.

| Cũ | Mới | Nội dung |
|---|---|---|
| M4 – đợt 4C (nghỉ phép, OT, nghỉ bù) | **M4** | Nghỉ phép, Nghỉ bù & Tăng ca |
| M4 – đợt 4A, 4B và phần bảng công / chốt công của 4C | **M5** | Ca xoay vòng & Chấm công |
| M5 | **M6** | Tính lương |
| M6 | **M7** | Bảo hiểm & Thuế TNCN, Hoàn thiện (go-live) |

> Nợ kỹ thuật: mã nguồn còn ghi mốc cũ (`frontend/src/config/menu.ts` – `moc`, chú thích `TODO(M4/M5/M6)` ở BE / FE). Đồng bộ dần khi triển khai từng mốc ([`module-4/TIEN_DO.md`](module-4/TIEN_DO.md)).

---

## M4 – Nghỉ phép, Nghỉ bù & Tăng ca
**Mục tiêu**: NV gửi đơn nghỉ, TBP lập phiếu OT, duyệt 1–2 cấp. Quỹ phép năm và quỹ nghỉ bù quản lý bằng sổ bút toán, có cấp phép, chuyển năm và hết hạn tự động. Giờ OT được phân đoạn theo loại ngày / đêm, có hệ số snapshot. Cuối tháng chốt kỳ đơn từ và xuất tổng hợp cho Kế toán.
**Thiết kế chi tiết**: [`docs/module-4/`](module-4/README.md) (PRD v0.12 §6; phân tích [khai-quat-chuc-nang-dot-4c.md](module-4/analyze/khai-quat-chuc-nang-dot-4c.md) – chấp nhận theo đề xuất BA, mục ⚖️ chờ pháp chế). **Trạng thái**: 🟨 đang triển khai – thiết kế đã duyệt 2026-12-24; đợt **4A ✅**, **4B ✅** (đã duyệt G5 / G6 2026-12-24), **4C ✅** (đã duyệt G5 / G6 2026-12-25), **4D ✅** (đã duyệt G5 / G6 2026-12-25; phiếu OT dùng mutation riêng `duyetPhieuOT` / `tuChoiPhieuOT` / `huyPhieuOT`), **4E – 4F ✅** (đã duyệt G5 / G6 2026-12-25; BE 661/661, FE vitest 197/197, E2E-41..50).

| Lát cắt dọc | Đợt | DB | GraphQL | UI |
|---|---|---|---|---|
| 4.1 Nền tảng | 4A | `LoaiNghiPhep` (+ seed), `NgayLe.TheoLuat`, định mức phép (`ChucDanh.SoNgayPhepNamCoBan`, `NhanVien.SoNgayPhepNamRieng`), tham số `PHEP_*` / `OT_*` / `NGHI_BU_*` / `DON_*`, quyền `PHEP.QUAN_LY`, HR có `DON.TAO` toàn KS | `danhSachLoaiNghi`, `taoLoaiNghi`, `capNhatLoaiNghi`, `ngungLoaiNghi`, `danhSachNgayLe`, `taoNgayLe`, `capNhatNgayLe`, `xoaNgayLe`, `capNhatDinhMucPhep`; dịch vụ **lịch quy ước** (`ILichLamViecNguon`) | Cấu hình nghỉ phép (loại nghỉ, ngày lễ, tham số) |
| 4.2 Quỹ phép & số dư | 4B | `SoDuNghi` (index chống trùng job); `KyPhepNam`, `KyPhepNamNhanVien` (v0.13) | Engine bút toán; job cấp phép 01/01 + tích lũy tháng năm đầu, job nhắc chốt tồn (v0.13 – không tự hủy); kỳ phép năm: `danhSachKyPhepNam`, `xemTruocChotKyPhep`, `chotNamPhep`, `chotTonPhep` (quy đổi tiền phép tồn), `moLaiKyPhep`, `capNhatHanTonKyPhep`; `capPhepNam`, `dieuChinhSoDuNghi`, `nhapSoDuDauKy`, `soDuNghiCuaToi`, `soDuNghiNhanVien`, `danhSachSoDuNghi`, `soButToanNghi` | Số dư của tôi, danh sách số dư NV, sổ bút toán, import đầu kỳ; thẻ số dư trên Dashboard |
| 4.3 Đơn nghỉ & duyệt | 4C | `DonNghiPhep` (+ `LoaiNghiPhepId`, buổi bắt đầu / kết thúc), `DonNghiPhepNgay`, `DonTu.NguoiLapId`, `DonTu.TaiLieuId` | `tinhSoNgayNghi`, `guiDonNghiPhep` (gồm đơn hộ), `duyetDon`, `tuChoiDon`, `huyDon`, `danhSachDonNghi`, `chiTietDonNghi`, `donCuaToi`, `donChoDuyet`; tín hiệu tạm dừng BHXH | Đơn của tôi, form gửi đơn, hộp duyệt; khối Hàng chờ `NghiPhep` |
| 4.4 Tăng ca | 4D | `PhieuOT` (+ giờ thực tế, `GioCongNhan`), `PhieuOTPhanDoan` | Engine phân đoạn 00:00 / 22:00 / 06:00 + hệ số; trần ngày / tháng / năm; `xemTruocPhieuOT`, `taoPhieuOT`, `xacNhanGioOT`, `danhSachPhieuOT`, `chiTietPhieuOT`, `tongHopGioOT` | Form phiếu OT có xem trước phân đoạn, danh sách, báo cáo giờ OT; khối Hàng chờ `TangCa` |
| 4.5 Nghỉ bù & chốt kỳ | 4E | Bút toán quỹ nghỉ bù (giờ, hạn), `KyLuong` dùng cho chốt kỳ đơn từ | `quyDoiOTSangNghiBu`, nghỉ bù làm lễ / lễ trùng ngày OFF (job), trừ FIFO, job hết hạn ⇒ chuyển tiền; hook QĐ thôi việc; `chotKyDonTu`, `moKhoaKyDonTu`, `trangThaiKyDonTu`, `tongHopNghiVaOTThang` (+ xuất Excel) | Quỹ nghỉ bù theo hạn, màn chốt kỳ, tổng hợp tháng |
| 4.6 Dữ liệu mẫu & nghiệm thu | 4F | Seed loại nghỉ, ngày lễ 2026–2027, số dư / đơn / phiếu mẫu cho NV `DEMO` | – | E2E Playwright, UAT |

**Kiểm thử trọng tâm**: phép năm đầu tích lũy theo tháng và làm tròn; thâm niên +1 ngày / 5 năm; đơn vắt qua 31/03 trừ hai năm phép; job 01/01, 01/04 chạy lặp không trùng; OT ca 22:00 31/12 → 06:00 01/01 tách đoạn đúng hệ số; trần 40h / 200h / ngày; nghỉ bù FIFO, hết hạn; hủy đơn hoàn số dư; kỳ đã chốt chặn thao tác; không tự duyệt; TBP chỉ thấy bộ phận mình.

**Deliverable**: 1 tháng dữ liệu mẫu (đơn nghỉ, phiếu OT, nghỉ bù) → tổng hợp tháng khớp tính tay; số dư phép NV mẫu khớp bảng tính của HR.

---

## M5 – Ca xoay vòng & Chấm công
**Mục tiêu**: Vận hành lịch 24/7 và có **bảng công tháng đã chốt** làm đầu vào cho lương. Thay lịch quy ước của M4 bằng lịch phân ca thật và đối chiếu giờ OT với giờ quét.
**Thiết kế chi tiết**: [docs/module-5/](module-5/README.md) – **đã duyệt G1 → G4** (2026-12-25; Q-M5-01..27 theo đề xuất BA, ⚖️ Q-M5-15 / Q-M5-26 chờ pháp chế trước UAT). **Đang triển khai** (5A–5D ✅; 5F ✅, 5E ✅ một phần). Kế hoạch: [06](module-5/06-ke-hoach-trien-khai.md), tiến độ: [TIEN_DO](module-5/TIEN_DO.md).
**Phụ thuộc M4**: dùng `NgayLe`, `ILichLamViecNguon`, quỹ phép / đơn nghỉ / phiếu OT đã duyệt; chốt bảng công dùng chung cờ chốt kỳ của M4 (một thao tác chốt, `chotKyDonTu` giữ chữ ký).
**Dữ liệu**: dùng lại bảng M5 có sẵn trong migration khởi tạo; một migration add-only `MoRongCaChamCong` ở 5A. Không thêm quyền mới. Mã thông báo dải 8xxx.

| Đợt | Nội dung | Phụ thuộc | Ước lượng | Trạng thái |
|---|---|---|---|---|
| 5A | Ca & danh mục | M4 | ≈ 4 ngày | ✅ G5 / G6 2026-12-25 |
| 5B | Lịch làm việc & đổi ca | 5A | ≈ 7 ngày | ✅ G5 / G6 2026-12-26 |
| 5C | Chấm công | 5B | ≈ 7 ngày | ✅ G5 / G6 2026-12-26 |
| 5X | Sửa BO/HC: NV BO chỉ HC ⇄ OFF, xoay ca không gán HC, ca HC không vào mẫu (D-M5-16) | 5C | ≈ 1 ngày | ✅ G5 / G6 2026-12-26 |
| 5D | Bảng công & chốt | 5C | ≈ 4 ngày | ✅ G5 / G6 2026-12-26 |
| 5F | Định biên theo mùa / tự động, phân ca tự động | 5D | ≈ 9–10 ngày | ✅ G5 / G6 2026-12-27 |
| 5E | Dữ liệu mẫu, E2E-51..61, UAT | 5D | ≈ 3 ngày | ✅ G5 / G6 2026-12-27 (một phần: chưa log mẫu, E2E-53..59 / 61) |

### Đợt 5A – Ca & danh mục
| Lát cắt dọc | DB | GraphQL | UI |
|---|---|---|---|
| Nền tảng | Migration `MoRongCaChamCong`, DbSet M5 trong `IAppDbContext`, seed ca HC / OFF, tham số `CC_*` / `LICH_*` | – | – |
| Định nghĩa ca | `Ca`, `CaDoanGio` (ca gãy, qua đêm) | `danhSachCa`, `chiTietCa`, `taoCa`, `capNhatCa`, `ngungCa` | Danh mục ca, dải thời gian 24h |
| Mẫu xoay vòng & kíp | `MauXoayVong`, `MauXoayVongChiTiet`, `Kip` | `danhSachMauXoayVong`, `taoMauXoayVong`, `capNhatMauXoayVong`, `danhSachKip`, `taoKip`, `capNhatKip`, `ganKipNhanVien` | Trình soạn mẫu theo chu kỳ, form kíp |
| Định biên | `DinhBien` | `danhSachDinhBien`, `luuDinhBien` | Ma trận ca × loại ngày |

### Đợt 5B – Lịch làm việc & đổi ca
| Lát cắt dọc | DB | GraphQL | UI |
|---|---|---|---|
| Lịch làm việc | `LichLamViec` | `lichLamViecBoPhan`, `xemTruocSinhLich`, `sinhLichTheoMau`, `sinhLichHanhChinh` (ca HC cho nhóm **BO**, tự công bố), `phanCaNhanVien`, `congBoLich`, `kiemTraRangBuocLich`, `kiemTraDinhBien`, `lichCuaToi` | **Lưới NV × ngày** sửa tại chỗ có bản nháp, ⛔ / ⚠️ (RB-01..11), hàng định biên; Lịch của tôi |
| Nguồn lịch cho M4 | – | `LichPhanCaNguon : ILichLamViecNguon` (theo NV × ngày, fallback lịch quy ước) | – |
| Đổi ca | `DonTu` (loại đổi ca) | `deNghiDoiCa`, `dongYDoiCa`, `tuChoiNhanCa`, `duyetDoiCa`, `tuChoiDoiCa`, `huyDoiCa` | Luồng A → B đồng ý → TBP duyệt |

### Đợt 5C – Chấm công
| Lát cắt dọc | DB | GraphQL | UI |
|---|---|---|---|
| Log chấm công | `LogChamCong`, `LichSuImportChamCong` | `tepMauImportChamCong`, `importLogChamCong`, `danhSachLichSuImport` | Tải file mẫu, upload **Excel (.xlsx)**, báo cáo dòng lỗi (PRD §5.5) |
| Engine ngày công | `NgayCong` | `bangChamCongNgay`, `chiTietNgayCong`, `congCuaToi`, `tinhLaiNgayCong`; tính lại theo sự kiện + job đêm | Bảng chấm công ngày tô màu, Công của tôi |
| Nhập tay & giải trình | `LogChamCong` (nguồn nhập tay / giải trình) | `nhapChamCongThuCong`, `guiGiaiTrinhChamCong`, `duyetGiaiTrinh`, `tuChoiGiaiTrinh`, `huyGiaiTrinh` | Hộp thoại nhập tay, form giải trình |
| Đối chiếu OT | – | `GioThucTeNguon : IGioThucTeNguon`, `goiYGioOT`; `xacNhanGioOT` (M4) thêm `ghiChu` + W8020 | Gợi ý giờ trên form xác nhận OT |

### Đợt 5D – Bảng công & chốt
| Lát cắt dọc | DB | GraphQL | UI |
|---|---|---|---|
| Bảng công & chốt | `KyLuong`, `BangCong`, `XacNhanBangCongBoPhan` | `bangCongThang` (gộp nghỉ / OT từ M4), `trangThaiBangCong`, `xuatBangCongThang`, `tongHopBangCong`, `xacNhanBangCongBoPhan`, `chotBangCong`, `moKhoaBangCong` (kỳ lương tạo khi cần như M4 – không có `taoKyLuong`) | Bảng công tháng, khối điều kiện chốt, xác nhận / chốt / mở khóa |
| Đối soát | – | `doiSoatBangCong` (ĐS-01..08), `xuatDoiSoatBangCong` | Tab Đối soát |
| Dashboard | – | Bổ sung `hangChoDuyet`: đổi ca, giải trình, bảng công chờ xác nhận | Khối Hàng chờ duyệt |

### Đợt 5E – Dữ liệu mẫu & kiểm thử
Seed Lễ tân 3 ca 4 kíp + Bếp ca gãy (chỉ Dev / E2E), E2E-51..60 trên `HotelHR_E2E`, hồi quy toàn bộ M4, checklist UAT.

**Kiểm thử trọng tâm**: ca qua đêm, ca gãy, OT ngày OFF thực tế theo lịch, chuyển nguồn lịch từ quy ước sang lịch phân ca không đổi số dư đã trừ.

**Deliverable**: Chạy thử 1 tháng dữ liệu mẫu cho Lễ tân (3 ca 4 kíp) & Bếp (ca gãy) → bảng công chốt khớp tính tay.

---

## M6 – Tính lương
**Mục tiêu**: Tính lương tự động, chính xác, có kiểm soát.

**Trạng thái**: 🟡 Đang triển khai – G0–G4 đã duyệt (2026-12-28, kèm CR-M6-01 hình thức chi SVC). Tài liệu: [module-6/](module-6/README.md).
- **Đợt 6A (cấu hình lương + biến động + quỹ SVC + hệ số HQ)**: đã code xong DB → BE → FE → E2E, **G5/G6/G7 đã duyệt** (2026-12-28), code review xong và đã sửa M-01, M-02, M-03, L-02 (2026-12-29). Migration `ThemCauHinhVaBienDongLuong` (chỉ thêm); BE test 924/925 (trượt `TC_TD_08` của M5 – test đo thời gian chập chờn, chạy riêng đạt); FE unit 272/272, build đạt; E2E-M6-01..04 đạt 4/4 – [báo cáo](tests/module-6/luong-6a/02-bao-cao-kiem-thu.md), [ca cần kiểm lại](tests/module-6/luong-6a/03-ke-hoach-kiem-thu-lai.md). Lưu ý cho 6C: thao tác khóa kỳ phải lấy khóa `CauHinhLuong`. Sai lệch so với thiết kế: [module-6/06 §7 – ghi nhận triển khai 6A](module-6/06-ke-hoach-trien-khai.md).
- **Đợt 6B (engine tính lương + bảng nháp + xuất Excel)**: đã code xong DB → BE → FE → E2E (2026-12-29), **chờ duyệt G5/G6/G7**. Migration `MoRongBangLuong` (chỉ thêm); `tinhLuongThang`, `bangLuong` (+ `dong` phân trang), `chiTietBangLuong`, `xuatBangLuong`; E2E-M6-05..07 đạt, hồi quy E2E 6A đạt – [báo cáo](tests/module-6/luong-6b/02-bao-cao-kiem-thu.md). Sai lệch so với thiết kế: [06 §8](module-6/06-ke-hoach-trien-khai.md). Chưa đo hiệu năng P1–P4 (500 NV).
- Kế tiếp: đợt 6C (trình / duyệt / khóa – khóa kỳ lấy khóa `CauHinhLuong`).

| Lát cắt dọc | DB | GraphQL | UI |
|---|---|---|---|
| Cấu hình lương | `KhoanLuong`, `BieuThueTNCN`, tham số BH/giảm trừ (theo ngày hiệu lực) | `thamSoHeThong`, `bieuThueTNCN`, `capNhatThamSo`, `capNhatBieuThue` | Màn hình cấu hình |
| Biến động | `BienDongLuong` (thưởng, phạt, tạm ứng, SVC) | `nhapBienDongLuong` (import Excel) | Nhập/Import |
| Engine tính lương | `BangLuong`, `BangLuongChiTiet`, `KhoanLuongDong` (snapshot tham số) | `tinhLuongThang`, `bangLuong`: ngày công chuẩn theo nhóm lao động, service charge chỉ cho Xoay ca FO/F&B/An ninh/HK, phụ cấp ăn uống cộng vào lương (PRD §7.2); tiền OT từ phân đoạn OT của M4 (gồm phần chênh khi nghỉ bù) | Bảng lương nháp, xem chi tiết từng khoản |
| Duyệt & khóa | Trạng thái, truy thu/truy lĩnh kỳ sau | `duyetBangLuong`, `khoaBangLuong`; nối "bảng lương chờ duyệt" vào `hangChoDuyet` của Dashboard | Luồng duyệt Kế toán → GM |
| Đầu ra | – | `phieuLuongCuaToi`, `xuatFileChiTra`, `baoCaoQuyLuong` | Phiếu lương (PDF), file ngân hàng, báo cáo quỹ lương/OT/BH/thuế |
| Lương cuối khi nghỉ việc | Thanh toán phép năm chưa nghỉ (gồm phép tồn còn hạn) + nghỉ bù chưa dùng (bút toán `ThanhToanNghiViec` của M4) | Tích hợp vào `tinhLuongThang` | – |
| Thuế theo hồ sơ NV | Tình trạng cư trú, cam kết 08, đoàn phí (đoàn viên) | Engine: không cư trú 20% toàn phần; HĐ < 3 tháng khấu trừ 10% trừ khi có cam kết 08; khấu trừ đoàn phí khi bật cấu hình (PRD §7.2) | – |

**Deliverable**: Bảng lương tháng dữ liệu mẫu khớp tính tay của Kế toán (≥ 20 tình huống).

---

## M7 – Bảo hiểm & Thuế TNCN, Hoàn thiện (go-live)
**Mục tiêu**: Hoàn thành nghĩa vụ kê khai với cơ quan nhà nước (BHXH, thuế, lao động) từ dữ liệu lương đã khóa – **điều kiện go-live**; hoàn thiện hệ thống. Chỉ bắt đầu sau khi HR/Kế toán xác nhận **mẫu biểu hiện hành** (PRD §11.2 câu 5).

| Lát cắt dọc | DB | GraphQL | UI |
|---|---|---|---|
| 7.1 Tham số BH & mẫu xuất file | `ThamSoHeThong`: tỷ lệ chi tiết phần DN, KPCĐ, đoàn phí (bật/tắt), kỳ kê khai thuế, thuế suất không cư trú, ngưỡng khấu trừ 10%; bảng ánh xạ mã phương án & cột mẫu Excel | `thamSoHeThong`, `capNhatThamSo` | Màn hình cấu hình BH/thuế, quản lý mẫu Excel |
| 7.2 Hồ sơ kê khai (khung chung) | `HoSoKeKhai` | `danhSachHoSoKeKhai`, `lapHoSoKeKhai`, `chotHoSoKeKhai`, `xuatFileKeKhai`, `ghiNhanNopHoSo`, `ghiNhanKetQuaHoSo`, `lapHoSoBoSung` | Danh sách hồ sơ theo loại/kỳ, vòng đời, đính kèm file nộp/kết quả |
| 7.3 Biến động BHXH & D02-LT | `BienDongBaoHiem` | `bienDongBaoHiemChoKeKhai`, `taoBienDongBaoHiem` (truy thu/thoái thu thủ công); xuất TK1-TS từ hồ sơ NV, D02-LT; biến động tạm dừng / tăng lại từ tín hiệu đơn nghỉ của M4 | Rà soát biến động, gom vào hồ sơ, cảnh báo biến động chưa kê khai trên Dashboard |
| 7.4 Danh sách đóng BH & đối chiếu C12 | `BangDongBaoHiem`, `BangDongBaoHiemChiTiet` | `lapBangDongBaoHiem` (sau khóa lương), `bangDongBaoHiem`, `doiChieuC12` | Bảng đóng BH tháng theo quỹ, nhập số đã nộp/C12, chênh lệch |
| 7.5 Hưởng chế độ BHXH (01B-HSB) | `HoSoHuongCheDo` | `taoHoSoHuongCheDo`, `hoSoHuongCheDo`, `ghiNhanChiTraCheDo` | Danh sách đề nghị theo đợt, theo dõi tiền được duyệt/đã chi NLĐ |
| 7.6 Tờ khai khấu trừ thuế 05/KK | `HoSoKeKhai` (snapshot chỉ tiêu) | `toKhaiKhauTruThue(nam, thang, quy)` | Tờ khai tháng/quý, tờ khai bổ sung |
| 7.7 Quyết toán thuế năm | `HoSoThueNam`, `QuyetToanThueChiTiet` | `capNhatHoSoThueNam` (ủy quyền, cam kết 08), `lapQuyetToanThue`, `quyetToanThueNam`; chênh lệch → khoản `TRUY_THU_THUE`/`HOAN_THUE` kỳ lương sau | Bảng kê 05-1/05-2/05-3, nhắc hạn 31/03 |
| 7.8 Đăng ký NPT & chứng từ khấu trừ | `NguoiPhuThuoc` (trạng thái đăng ký), `ChungTuKhauTruThue` | `dangKyNguoiPhuThuoc` (lô 07/ĐK-NPT), `phatHanhChungTuKhauTru`, `huyChungTuKhauTru`, `chungTuKhauTruCuaToi` | Lô đăng ký NPT, phát hành/in chứng từ; NV xem chứng từ của mình |
| 7.9 Báo cáo lao động 6 tháng/năm | `HoSoKeKhai` | `baoCaoTinhHinhLaoDong(nam, ky)` | Báo cáo tăng/giảm, cơ cấu lao động; lưu bản đã nộp |
| 7.10 Self-service | – | `quaTrinhDongBaoHiemCuaToi`, `quyetDinhCuaToi` | NV xem quá trình đóng BH, quyết định, chứng từ thuế |

**Kiểm thử trọng tâm**: phân rã quỹ BH khớp tỷ lệ & trần; tạm dừng/tăng lại đúng tháng; tờ khai 05/KK khớp tổng bảng lương đã khóa; quyết toán năm (NV đổi số NPT giữa năm, NV vào giữa năm, NV không cư trú) khớp tính tay; hồ sơ đã nộp không sửa được.

**Hoàn thiện hệ thống**
- [ ] Mở rộng Dashboard (đã có từ M1): thêm biểu đồ OT tháng & quỹ lương theo bộ phận.
- [ ] Rà soát bảo mật (phân quyền, ẩn dữ liệu nhạy cảm, giới hạn truy vấn GraphQL, tắt introspection production).
- [ ] Kiểm thử: bộ test case lương do Kế toán xác nhận (≥ 20 tình huống), kiểm thử hiệu năng 500 NV < 30s, E2E luồng chính.
- [ ] Tài liệu hướng dẫn sử dụng theo vai trò; script triển khai, backup/restore DB.
- [ ] UAT với HR/Kế toán trên dữ liệu 1 tháng thực tế → so sánh với bảng lương Excel hiện hành.

**Deliverable**: Bảng lương tháng UAT khớp bảng lương thủ công (chênh lệch giải thích được); danh sách đóng BH khớp C12-TS; file D02-LT và 05/KK nhập được vào phần mềm kê khai đang dùng; go-live.

---

## Sau go-live (Backlog)
- Tích hợp trực tiếp máy chấm công / chấm công bằng app (GPS, QR).
- Onboarding checklist, cổng ứng viên nộp hồ sơ online, đăng tin lên kênh tuyển dụng bên ngoài (phần tuyển dụng nội bộ đã đưa vào **M2.11**); đánh giá hiệu suất, đào tạo.
- Đa chi nhánh / chuỗi khách sạn.
- Xuất XML chuẩn HTKK/I-VAN; gửi hồ sơ BHXH/thuế điện tử trực tiếp; ký số quyết định & chứng từ khấu trừ.
- Thông báo đẩy (email/Zalo) cho lịch ca, đơn duyệt, phiếu lương.
- Tuyển dụng: bắt buộc giấy khám sức khỏe / chứng chỉ ATTP khi tiếp nhận ứng viên vào khối Bếp, F&B (hoãn từ M2.11 – 2026-12-21).
- Hợp đồng: ký số / hợp đồng điện tử thay cho in ký giấy + bản scan; soạn mẫu văn bản trực tiếp trên web; dùng mẫu .docx cho quyết định nhân sự (ngoài phạm vi M3 – 2026-12-21).
