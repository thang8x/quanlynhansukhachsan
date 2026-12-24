# Báo cáo tiến trình – Module 2 (Hồ sơ nhân viên, Bộ phận & Tuyển dụng)

> Kế hoạch: [06-ke-hoach-trien-khai.md](06-ke-hoach-trien-khai.md) · Tổng quan: [README](README.md) · Cập nhật sau **mỗi task** (trạng thái, file chính, sai khác so với thiết kế, nợ kỹ thuật).
> Ký hiệu: ⬜ chưa bắt đầu · 🔄 đang làm · ✅ xong · ⏸ tạm dừng · ❌ hủy

**Tiến độ chung: 48/53 task** · Thiết kế ✅ (2026-12-18) · 2A ✅ (chờ cổng G1 – HR rà tỉnh thành + seed tổ chức) · 2B ✅ code (chờ kiểm thử UI) · 2C ✅ code (chờ kiểm thử UI) · 2D ✅ code (chờ kiểm thử UI) · 2E ✅ code (2026-12-21 – chờ kiểm thử UI trên trình duyệt) · 2F 🔄 (B2F.1, F2F.1 code xong; còn seed, đo hiệu năng, E2E và UAT)

## 1. Giai đoạn phân tích – thiết kế

| Hạng mục | Trạng thái | Ngày | Ghi chú |
|---|---|---|---|
| PRD v0.4 – tuyển dụng (§3.7), tỉnh thành (§3.5) | ✅ | 2026-12-18 | §11.2 #9–#13 tạm áp dụng phương án mặc định, chờ HR xác nhận |
| Bộ tài liệu `docs/module-2/` (README, 01–07) | ✅ | 2026-12-18 | 65 FR · 27 BR · 53 task · ~73 ngày công |
| Rà danh mục tỉnh thành với văn bản chính thức | 🔄 | – | Cổng G1 – DB **dev** đã có đủ 8 migration M2 (tới `ThemTuyenDung`, 2026-12-21); **production chưa chạy**; HR rà 63 dòng ở `Data/Seed/DuLieuTinhThanh.cs` + seed tổ chức `ToChucMacDinh.cs` |
| HR xác nhận PRD §11.2 #9–#13 | ⬜ | – | Cổng G5 – muộn nhất khi UAT |

## 2. Trạng thái task

### Đợt 2A – Nền tảng
| Task | Nội dung | Trạng thái | Ngày xong | Ghi chú |
|---|---|---|---|---|
| B2A.4 | Hạ tầng chung (mã tự sinh, máy trạng thái, bỏ dấu, tham số, lưu tệp, Upload) | ✅ | 2026-12-18 | Xem nhật ký |
| B2A.1 | Tỉnh thành + danh mục API (migration `ThemTinhThanh`) | ✅ | 2026-12-18 | Unique `Ma` có lọc (7 mã cũ trùng mã mới) |
| B2A.2 | Seed tổ chức (migration `ThemToChucMacDinh`) | ✅ | 2026-12-18 | Thêm chức danh `AN-TC` (đủ 27) |
| B2A.3 | API tổ chức | ✅ | 2026-12-18 | `danhSachChucVu` làm luôn (chỉ đọc) |
| F2A.1 | 6 component Win11 | ✅ | 2026-12-18 | Demo ở `/thu-vien-giao-dien` |
| F2A.4 | Codegen, upload client, mã lỗi | ✅ | 2026-12-18 | Sửa codegen; dựng Vitest (đóng NK-04) |
| F2A.2 | UI danh mục & tỉnh thành | ✅ | 2026-12-18 |  |
| F2A.3 | UI tổ chức | ✅ | 2026-12-18 |  |

### Đợt 2B – Hồ sơ nhân viên
| Task | Nội dung | Trạng thái | Ngày xong | Ghi chú |
|---|---|---|---|---|
| B2B.1 | Claim `nhan_vien` + phạm vi dữ liệu | ✅ | 2026-12-18 | Đóng NK-06 |
| B2B.2 | Đọc NV + che trường | ✅ | 2026-12-18 | Type `NhanVien` bind entity |
| B2B.3 | Ghi NV, người phụ thuộc, ảnh | ✅ | 2026-12-18 | |
| B2B.4 | Chứng chỉ, tài liệu, xuất Excel | ✅ | 2026-12-18 | xlsx không thêm thư viện |
| B2B.5 | Hồ sơ của tôi | ✅ | 2026-12-18 | Làm cùng B2B.2/B2B.3 |
| B2B.6 | Test phạm vi + schema | ✅ | 2026-12-18 | 215/215 (thêm chốt chặn D4 khi ghi) |
| F2B.1 | UI danh sách NV | ✅ | 2026-12-18 | Phân trang cursor Trước/Sau |
| F2B.2 | UI chi tiết NV | ✅ | 2026-12-18 | Sửa theo nhóm tab bằng drawer |
| F2B.3 | Wizard tạo trực tiếp | ✅ | 2026-12-18 | Kiểm tra bằng TS thuần, không zod |
| F2B.4 | UI hồ sơ của tôi | ✅ | 2026-12-18 | |
| F2B.5 | Menu, guard | ✅ | 2026-12-18 | |

### Đợt 2C – Tài khoản & phân quyền
| Task | Nội dung | Trạng thái | Ngày xong | Ghi chú |
|---|---|---|---|---|
| B2C.1 | Tài khoản | ✅ | 2026-12-18 | Đóng NK-02, NK-03 (không migration) |
| B2C.2 | Vai trò & ma trận quyền | ✅ | 2026-12-18 | Diff + 1 bản ghi audit/lần lưu |
| B2C.3 | Nhật ký đăng nhập | ✅ | 2026-12-18 | Cursor 50/≤200 |
| B2C.4 | Test + schema | ✅ | 2026-12-18 | 227/227 |
| F2C.1 | UI tài khoản | ✅ | 2026-12-18 | Kèm tab nhật ký đăng nhập |
| F2C.2 | UI ma trận quyền | ✅ | 2026-12-18 | |
| F2C.3 | Menu | ✅ | 2026-12-18 | |

### Đợt 2D – Quyết định nhân sự
| Task | Nội dung | Trạng thái | Ngày xong | Ghi chú |
|---|---|---|---|---|
| B2D.1 | Lập, ký, hủy QĐ | ✅ | 2026-12-18 | Migration `BoSungQuyetDinh` |
| B2D.2 | Áp dụng QĐ (transaction) | ✅ | 2026-12-18 | Execution strategy + transaction |
| B2D.3 | Job áp dụng + tiện ích điều chuyển / nghỉ việc | ✅ | 2026-12-18 | Job ở `Infrastructure/Jobs` |
| B2D.4 | Chức vụ, nhiệm kỳ, bản scan | ✅ | 2026-12-18 | |
| B2D.5 | Test + schema | ✅ | 2026-12-18 | 246/246 |
| F2D.1 | UI quyết định | ✅ | 2026-12-18 | Dựng nền i18n + mã thông báo N/Q/E/W trước (quy tắc 6–7) |
| F2D.2 | Điều chuyển từ hồ sơ NV, timeline | ✅ | 2026-12-18 | + tab Chức vụ, miễn nhiệm từ nhiệm kỳ |
| F2D.3 | Gợi ý gán vai trò TBP, menu | ✅ | 2026-12-18 | |

### Đợt 2E – Tuyển dụng & tiếp nhận
| Task | Nội dung | Trạng thái | Ngày xong | Ghi chú |
|---|---|---|---|---|
| B2E.1 | Entity, migration `ThemTuyenDung`, view | ✅ | 2026-12-21 | 7 dòng ma trận (doc ghi 8); view bọc `EXEC` |
| B2E.2 | Máy trạng thái phiếu / hồ sơ / đề nghị | ✅ | 2026-12-21 | Thêm hành động `GuiDuyet` |
| B2E.3 | Phiếu nhu cầu | ✅ | 2026-12-21 | `IQuyTrinhDuyetTuyenDung`; tên người dùng qua DataLoader |
| B2E.4 | Hồ sơ tuyển dụng, phỏng vấn | ✅ | 2026-12-21 | SQLite lưu decimal dạng REAL (test) |
| B2E.5 | Đề nghị tuyển dụng | ✅ | 2026-12-21 | `lyDoCanDuyet` trả mã |
| B2E.6 | Tiếp nhận / tái tuyển / hủy tiếp nhận | ✅ | 2026-12-21 | Phiếu +1 nguyên tử bằng `ExecuteUpdate` có điều kiện |
| B2E.7 | Ẩn danh, báo cáo, hàng chờ Dashboard | ✅ | 2026-12-21 | Hàng chờ: chỉ chế độ + enum (dữ liệu ở B2F.1) |
| F2E.1 | UI phiếu nhu cầu | ✅ | 2026-12-21 | Ghế tuyển thay thanh % |
| F2E.2 | UI hồ sơ, kanban | ✅ | 2026-12-21 | 6 cột theo chặng + làn Không tuyển |
| F2E.3 | UI phỏng vấn, lịch của tôi | ✅ | 2026-12-21 |  |
| F2E.4 | UI đề nghị, tiếp nhận | ✅ | 2026-12-21 |  |
| F2E.5 | UI báo cáo, menu | ✅ | 2026-12-21 | ECharts nạp lười |

### Đợt 2F – Hoàn thiện & nghiệm thu
| Task | Nội dung | Trạng thái | Ngày xong | Ghi chú |
|---|---|---|---|---|
| B2F.1 | Dashboard dữ liệu thật | ✅ | 2026-12-21 | KPI, cảnh báo chứng chỉ, hàng chờ; migration đã sinh, chưa áp dụng DB |
| B2F.2 | Seed 50 NV + liên kết tài khoản demo | ⬜ | | Đóng NK-01 |
| B2F.3 | Hiệu năng, THIET_KE_CSDL v2.1 | ⬜ | | |
| F2F.1 | UI Dashboard dữ liệu thật | ✅ | 2026-12-21 | Kết nối dữ liệu Dashboard hiện có; thêm liên kết chi tiết từ hàng chờ |
| T2F.1 | Dựng Playwright + CI | ⬜ | | |
| T2F.2 | Kịch bản E2E | ⬜ | | |
| T2F.3 | UAT với HR, biên bản | ⬜ | | |

## 3. Nhật ký task

> Mẫu cho mỗi task khi hoàn thành:
>
> **[Mã task] – Tên** · ✅ yyyy-mm-dd
> - **Đã làm**: …
> - **File chính**: …
> - **Kiểm chứng**: `dotnet build` · `dotnet test` (x/y) · `npm run build` · test thủ công …
> - **Sai khác so với thiết kế**: … (cập nhật tài liệu thiết kế tương ứng)
> - **Nợ kỹ thuật phát sinh**: … (thêm vào §4)

**Đợt 2A – Nền tảng** · ✅ 2026-12-18 (8 task, làm theo thứ tự B2A.4 → B2A.1 → B2A.2 → B2A.3 → F2A.1 → F2A.4 → F2A.2 → F2A.3)

**B2A.4 – Hạ tầng chung**
- **Đã làm**: `MayTrangThai<TTrangThai,THanhDong>` (Domain) + `.Chuyen()` ném `CHUYEN_TRANG_THAI_KHONG_HOP_LE`; `IMaTuSinhService` (max+1, unique index, thử lại 1 lần – D7) + `DinhDangMa`; `ChuoiTiengViet` (bỏ dấu, khóa tìm kiếm); `IThamSoService` (theo ngày hiệu lực); `DongThoi` (rowVersion base64 → `DU_LIEU_DA_THAY_DOI`); `KiemTra` (`DU_LIEU_KHONG_HOP_LE`); `ILuuTruTep` + `LuuTruTepCucBo` (chặn path traversal), `KiemTraTepService`, `INguonTep` + endpoint `GET /tep/{loai}/{id}` (D5); scalar `Upload`; `IAppDbContext` cho tầng Application.
- **File chính**: `Application/Common/*`, `Application/Common/Tep/*`, `Infrastructure/LuuTru/LuuTruTepCucBo.cs`, `Api/Endpoints/TepEndpoints.cs`, `Api/GraphQL/HotelHRNamingConventions.cs`.
- **Sai khác**: Application tham chiếu `Microsoft.EntityFrameworkCore` (cần `IQueryable` async) – service đặt ở `Application/Services`. Naming convention bỏ hậu tố `Dto` cho object type (`DanhMucDto` → `DanhMuc`).

**B2A.1 – Tỉnh thành + danh mục API** (migration `ThemTinhThanh`)
- **Đã làm**: entity `TinhThanh` + 63 dòng seed (34 hiện hành theo QĐ 19/2025/QĐ-TTg, 29 tên cũ hết hiệu lực 2025-06-30, chỉ về đơn vị sáp nhập); 4 cột mới trên `NhanVien`; 4 tham số tệp/chứng chỉ; `DbInitializer` bù `TenKhongDau`. API `danhSachLoaiDanhMuc`, `danhMucTheoLoai`, `danhSachTinhThanh`, `tao/capNhat/ngungDanhMuc`, `capNhatTinhThanh`.
- **Sai khác** (đã sửa doc 03/04): unique `TinhThanh.Ma` **có lọc** `ConHieuLuc = 1 AND DaXoa = 0` vì 7 mã cũ trùng mã đơn vị mới; `TenKhongDau` dài 200 (không phải 150); thư mục service `DanhMucChung` (tránh trùng namespace entity `DanhMuc`); thêm mã lỗi `*_KHONG_TON_TAI`, `MA_TINH_THANH_DA_TON_TAI`.

**B2A.2 – Seed tổ chức** (migration `ThemToChucMacDinh`)
- **Đã làm**: 23 bộ phận (9 gốc), 27 chức danh, 6 cấp bậc CB01–CB06 (khung lương 0–0 = chưa cấu hình).
- **Sai khác**: bảng §4.3 doc 03 chỉ liệt kê 26 chức danh dù ghi 27 → bổ sung `AN-TC` *Trưởng ca an ninh* (TC). Test cũ dùng mã `FO`/`LT` đổi sang `T-FO`/`T-LT` để không đụng seed.

**B2A.3 – API tổ chức**
- **Đã làm**: `cayBoPhan`, `danhSachBoPhan`, `danhSachChucDanh(boPhanId)` (gồm chức danh cấp trên – BR-06), `danhSachCapBac` (che khung lương – D4), `danhSachChucVu`; `tao/capNhat/ngungBoPhan` (chống vòng lặp, cha ngừng, còn NV / còn con), `tao/capNhat/ngungChucDanh`, `tao/capNhatCapBac`. DataLoader bộ phận, NV tóm tắt (trưởng BP).
- **Sai khác**: `soNhanVienDangLam` = NV trực tiếp (FE cộng dồn); `danhSachChucVu` làm sớm ở 2A.

**F2A.1 – 6 component Win11**: `WinComboBox`, `WinCalendar` + `WinDatePicker`, `WinTabs`, `WinDrawer`, `WinTreeView`, `WinFileUpload`; demo ở `/thu-vien-giao-dien` (chỉ dev). `utils/chuoi.ts` cùng quy tắc bỏ dấu với backend.

**F2A.4 – Codegen, upload client, mã lỗi**
- **Đã làm**: Apollo dùng `createUploadLink` (`apollo-upload-client`, header `GraphQL-preflight`); `graphql/danhMuc.ts`, `graphql/toChuc.ts`; thông điệp lỗi M2 ở `utils/loi.ts`; proxy dev `/tep`.
- **Sự cố**: `npm run codegen` hỏng (*"path argument … undefined"*) do lệch phiên bản: `@graphql-codegen/cli@5` + `client-preset@7` (thế hệ `plugin-helpers@8`) → nâng `@graphql-codegen/cli` lên `^8.0.0`.
- **Vitest (đóng NK-04)**: `npm test` (`vitest run`), test `utils/__tests__/` (cây bộ phận, đọc số, bỏ dấu, đọc ngày) – 28 test; thêm bước `npm test` vào CI. ⚠️ Trên Windows phải chạy từ đường dẫn ổ **`D:` viết hoa** – nếu shell/IDE đang ở `d:\…`, Vitest 5 nạp 2 bản runner và báo *"Cannot read properties of undefined (reading 'config')"*. CI Linux không bị.
- **Chưa kiểm**: upload thực tế – 2A chưa có mutation nhận `Upload` (ảnh đại diện / tài liệu ở **B2B.3–B2B.4**).

**F2A.2 – UI danh mục & tỉnh thành** (`/he-thong/danh-muc`, quyền `DANH_MUC.QUAN_LY`)
- **Đã làm**: `views/he-thong/DanhMucView.vue` 2 tab. *Danh mục chung*: cột loại (kèm số mục) + bảng mục, thêm/sửa trong `WinDrawer`, ngừng/kích hoạt qua `WinDialog`, ẩn *Thêm* khi loại không cho thêm. *Tỉnh thành*: lọc Hiện hành / Đã sáp nhập / Tất cả, cột *Sáp nhập vào*, sửa trong drawer (bắt buộc ngày hết hiệu lực + đơn vị sáp nhập khi hết hiệu lực). Composable `useDanhMuc`, `useTinhThanh` (có `luaChon` cho form nơi sinh 2B). Menu chuyển *Sẵn sàng*. `WinTextBox` thêm prop `ariaLabel`.

**F2A.3 – UI tổ chức** (`/nhan-su/to-chuc`, quyền `TO_CHUC.XEM`; ghi cần `TO_CHUC.QUAN_LY`)
- **Đã làm**: `views/nhan-su/ToChucView.vue` 4 tab. *Bộ phận*: `WinTreeView` (số NV cộng dồn cấp con, ẩn/hiện bộ phận đã ngừng, tìm không dấu) + thẻ chi tiết (trưởng BP chỉ đọc + link *Lập QĐ bổ nhiệm*, link *Xem danh sách NV*, chức danh riêng / dùng chung từ cấp trên) + drawer thêm/sửa (ô bộ phận cha loại chính nó và hậu duệ). *Chức danh*: bảng lọc theo bộ phận, thêm/sửa/ngừng. *Cấp bậc*: khung lương chỉ hiện khi có quyền xem lương. *Chức vụ*: chỉ đọc. Menu chuyển *Sẵn sàng*.
- **Ghi chú**: link *Lập QĐ bổ nhiệm* và *Xem danh sách* trỏ tới route đang *Sắp có* (2B/2D) – sẽ hoạt động khi làm các đợt đó.

**Kiểm chứng đợt 2A**: `dotnet build` 0 cảnh báo · `dotnet test` **165/165** · nâng cấp script `database/schema.sql` chạy 2 lần trên DB tạm `HotelHR_KiemTraScript_2A` (idempotent; đếm TinhThanh 63 / BoPhan 23 / ChucDanh 27 / CapBac 6 / ThamSo 4; DB tạm đã xóa) · `npm run codegen` · `npm run build` · `npm test` 28/28. **Chưa test giao diện trên trình duyệt với backend thật** (chưa chạy migration lên DB dev) – làm khi qua cổng G1 hoặc ở T2F.2.

**Đợt 2B – Backend** · ✅ 2026-12-18 (B2B.1 → B2B.6)

**B2B.1 – Claim `nhan_vien` + phạm vi dữ liệu (D3, D12, BR-12)**
- **Đã làm**: `TenClaim.NhanVien = "nhan_vien"` phát trong `JwtTokenService` khi tài khoản liên kết hồ sơ; `ICurrentUser.NhanVienId`. `IPhamViDuLieuService` (Application): `PhamVi`, `ChuaLienKetHoSo` (FR-PV-03), `LayBoPhanTrongPhamViAsync`, `LocTheoPhamViAsync`, `DamBaoTrongPhamViAsync` (ngoài phạm vi / không tồn tại ⇒ `KHONG_DU_QUYEN`), `DamBaoDuocSuaHoSoAsync` (phạm vi cá nhân ⇒ `TRUONG_KHONG_DUOC_TU_SUA`). Cache cây bộ phận theo request. `NguonTepTaiLieu` chuyển sang kiểm phạm vi (đóng NK-06).
- **Sai khác**: `LocTheoPhamVi` là **async** (`LocTheoPhamViAsync`) vì phải đọc bộ phận của NV liên kết; service đặt ở Application (chỉ cần `IAppDbContext`) thay vì Infrastructure.

**B2B.2 – Đọc NV + che trường (FR-NV-01/03/08, FR-PV-01/02, FR-CN-01)**
- **Đã làm**: `danhSachNhanVien` (cursor 25/≤100, `totalCount`, `where`/`order` mở tường minh; `hoTen` sắp theo `TenKhongDau`; luôn thêm khóa phụ `Id`, mặc định theo mã NV), `timKiem` không dấu theo mã/họ tên/SĐT (+ CCCD chỉ khi người xem không bị che), `boPhanId` + `gomBoPhanCon`; `chiTietNhanVien`, `hoSoCuaToi`, `lichSuCongTac`. Type `NhanVien` bind **entity** (để HotChocolate phân trang/lọc trên `IQueryable`) với `BindFieldsExplicitly`; 4 trường `soCCCD/maSoThue/maSoBHXH/soTaiKhoan` che bằng resolver (giữ 4 ký tự cuối) + `daCheThongTinNhayCam`; CCCD/MST của người phụ thuộc che theo hồ sơ cha. DataLoader: danh mục, chức danh, cấp bậc, `duocSuaTruongCongViec`, nhóm NPT/chứng chỉ/tài liệu.
- **Sai khác**: thêm các trường Id thô (`boPhanId`, `quocTichId`…) cho form sửa; `chucVuHienTai`, `nguonTuyenDung` **chưa có** – làm ở 2D/2E. Lưu ý kỹ thuật: tiêm `ISortingContext` phải gọi `sorting.Handled(false)` nếu không HotChocolate bỏ qua `order`.
- **Chưa đo**: tiêu chí "500 NV < 1s trên SQL Server dev" – cần dữ liệu mẫu (B2F.2); đo ở cổng G2.

**B2B.3 – Ghi NV, người phụ thuộc, ảnh (FR-NV-04…07, BR-01/02/03/06/08/09)**
- **Đã làm**: `taoNhanVien` (input lồng theo tab, sinh mã `NV`+6 số bỏ qua filter xóa mềm, quốc tịch mặc định VN, nhóm LĐ mặc định theo bộ phận, chủ TK mặc định, audit `LyDoKhoiTao`, không ghi `LichSuCongTac`); `capNhatNhanVien` từng phần (tab null = giữ), BR-09 cho tab công việc; quy tắc chéo tab (dân tộc / nơi sinh / CCCD theo quốc tịch) chỉ áp khi tab liên quan được gửi; `taiLenAnhDaiDien` (+ nguồn tệp `anh-dai-dien`, mọi người đăng nhập xem được); `them/capNhat/ketThucGiamTru/xoaNguoiPhuThuoc`. Record `…Lenh` ⇒ input `…Input` (naming convention).
- **Sai khác**: thêm mã lỗi `CHUA_LIEN_KET_HO_SO` (tự cập nhật khi tài khoản chưa liên kết). Cảnh báo lao động chưa thành niên (15–18 tuổi) để FE hiển thị, backend chỉ chặn < 15.

**B2B.4 – Chứng chỉ, tài liệu, xuất Excel (FR-NV-02/09/10/11)**
- **Đã làm**: `them/capNhat/xoaChungChi`, `chungChiSapHetHan(soNgay)` (mặc định tham số, gồm đã hết hạn, bỏ NV đã nghỉ, theo phạm vi); `taiLenTaiLieuNhanVien` (ghi tệp trước – DB lỗi thì xóa tệp), `xoaTaiLieuNhanVien` (xóa mềm); `xuatDanhSachNhanVien` → `TepXuat { duongDanTai tenFile hetHanLuc }`, tải qua `/tep/xuat/{id}` **một lần**, chỉ người tạo, 10 phút; xlsx ghi bằng `System.IO.Compression` (`XlsxDonGian`) – **không thêm NuGet**; cột nhạy cảm che như màn hình.
- **Sai khác**: `xuatDanhSachNhanVien` nhận tham số lọc tường minh (`trangThai`, `nhomLaoDong`, `chucDanhId`, `loaiHinhLamViec`…) thay vì `where`. Tài liệu không tồn tại: chỉ người phạm vi toàn KS nhận 404, còn lại 403 (không lộ tồn tại).

**B2B.5 – Hồ sơ của tôi**: `hoSoCuaToi` (B2B.2) + `capNhatHoSoCuaToi` 5 trường BR-13 (B2B.3).

**B2B.6 – Test + schema**: fixture `NhanVienApiFixture` liên kết tbp → TBP Tiền sảnh, nv → lễ tân, hr → HCNS; test API: phạm vi 6 tài khoản, che, tìm, lọc, sắp xếp, phân trang, input lồng, upload multipart, tải tệp 200/403, xuất một lần. Test dùng thư mục tệp tạm riêng. `schema.graphql` xuất lại.

**Kiểm chứng backend 2B**: `dotnet build` 0 cảnh báo · `dotnet test` **214/214** (+49) · không có migration mới (entity M2 đã có sẵn).

**Bổ sung backend khi làm FE (chốt chặn D4 khi ghi)**: người không xem được bản rõ (phạm vi < toàn KS) gửi tab `giayTo` / `baoHiemThue` / `nganHang` của `capNhatNhanVien` hoặc `capNhatNguoiPhuThuoc` ⇒ `KHONG_DU_QUYEN`. Lý do: FE nhận chuỗi đã che (`••••0111`), gửi lại sẽ ghi đè dữ liệu thật. Test `Pham_vi_bo_phan_khong_sua_duoc_tab_nhay_cam_nhung_sua_duoc_lien_he`. `dotnet test` **215/215**.

**Đợt 2B – Frontend** · ✅ 2026-12-18 (F2B.1 → F2B.5)

**F2B.1 – Danh sách NV** (`/nhan-su/nhan-vien`): `views/nhan-su/NhanVienView.vue` + `components/nhan-vien/BangNhanVien.vue` (bảng desktop, thẻ trên mobile, badge trạng thái, ảnh đại diện qua endpoint bảo mật) + `BoLocNhanVien.vue` (tìm không dấu debounce 300 ms, bộ phận gồm con, trạng thái – mặc định *đang làm việc*, chức danh, nhóm, loại hình). Composable `useDanhSachNhanVien`: bộ lọc ↔ query string (`docBoLoc`/`ghiBoLoc`), `taoWhere`, `taoOrder`, xuất Excel đúng bộ lọc. InfoBar FR-PV-03 khi phạm vi bộ phận mà tài khoản chưa liên kết hồ sơ. Nút *+ Nhân viên* chỉ với `NHAN_VIEN.TAO`.
- **Sai khác**: phân trang **cursor Trước/Sau** (giữ stack `endCursor`) + 25/50/100 thay vì nhảy số trang – `danhSachNhanVien` là Connection. `WinComboBox` thêm prop `ariaLabel`.

**F2B.2 – Chi tiết NV** (`/nhan-su/nhan-vien/:id`): `ChiTietNhanVienView.vue`, đầu trang `DauTrangNhanVien` (đổi ảnh – cắt vuông 512 px bằng canvas trước khi tải lên, `utils/anh.ts`). Tab: *Hồ sơ* (4 thẻ `TheThongTin`, sửa theo nhóm Cá nhân / Giấy tờ – tài chính / Liên hệ / Công việc qua `SuaHoSoDrawer`), *Người phụ thuộc* (thêm, sửa, kết thúc giảm trừ, xóa khi chưa đăng ký thuế), *Chứng chỉ* (mức *sắp hết hạn* lấy từ `chungChiSapHetHan` – không cố định số ngày ở FE), *Tài liệu* (tải lên/xuống/xóa), *Lịch sử công tác* (dòng thời gian), *Chức vụ* & *Hợp đồng* hiển thị *Sắp có*. Nhóm *Công việc* khóa bộ phận/chức danh/cấp bậc/nhóm khi `duocSuaTruongCongViec = false` (BR-09). Nhóm *Giấy tờ* và sửa NPT ẩn khi `daCheThongTinNhayCam`. `DU_LIEU_DA_THAY_DOI` ⇒ InfoBar + nút *Tải lại hồ sơ*. `KHONG_DU_QUYEN` ⇒ trạng thái rỗng *Không xem được hồ sơ này*.

**F2B.3 – Wizard tạo trực tiếp** (`/nhan-su/nhan-vien/tao`, cần `NHAN_VIEN.TAO`): 5 bước (Cá nhân → Giấy tờ & tài chính → Liên hệ → Công việc → Xác nhận: trạng thái ban đầu + lý do). Lỗi backend theo trường (`CCCD_DA_TON_TAI`…) nhảy về đúng bước. Thành công ⇒ mở chi tiết.
- **Sai khác**: kiểm tra form dùng hàm TS thuần `utils/formNhanVien.ts` (`kiemTraForm` theo tab, khớp regex/ngưỡng backend) **dùng chung** cho drawer sửa và wizard, thay vì schema zod – để chọn kiểm từng tab và test bằng Vitest không cần DOM.

**F2B.4 – Hồ sơ của tôi** (`/ca-nhan/ho-so`): xem hồ sơ (dùng lại thẻ chỉ đọc), người phụ thuộc, chứng chỉ; drawer `CapNhatLienHeDrawer` sửa đúng 5 trường BR-13.

**F2B.5 – Menu, route**: `nhan-su.nhan-vien`, `ca-nhan.ho-so` chuyển *Sẵn sàng*; route chi tiết (`:id(\\d+)`, `NHAN_VIEN.XEM` ≥ bộ phận – phạm vi từng hồ sơ do backend kiểm) và route tạo (`NHAN_VIEN.TAO`). `utils/loi.ts` thêm thông điệp mã lỗi 2B. Codegen map scalar `Upload` → `File`.

**Kiểm chứng FE 2B**: `vue-tsc -b` sạch · `npm run build` ✅ · `npm test` **44/44** (+`formNhanVien.spec.ts`, `boLocNhanVien.spec.ts`). **Chưa kiểm**: chạy thử trên trình duyệt với dữ liệu thật, hiệu năng danh sách 500 NV < 1 s (cần seed 50+ NV – **B2F.2**).

**Đợt 2C – Tài khoản & phân quyền** · ✅ code 2026-12-18 (B2C.1 → F2C.3)

**B2C.1 – Tài khoản (BR-17, BR-18)**: `ITaiKhoanService` (Infrastructure/Identity vì dùng `UserManager`): `danhSachTaiKhoan` (tìm theo tên đăng nhập/họ tên/email, lọc vai trò, trạng thái), `chiTietTaiKhoan`, `taoTaiKhoan` (mật khẩu tạm CSPRNG ≥ 12 ký tự đủ 4 nhóm, bỏ ký tự dễ nhầm; `batBuocDoiMatKhau = true`; họ tên mặc định theo hồ sơ NV), `capNhatTaiKhoan`, `khoaTaiKhoan` / `moKhoaTaiKhoan`, `datLaiMatKhau`, `ganVaiTro` (thay cả tập). Chặn: tự khóa, khóa / gỡ Admin của **Admin hoạt động cuối cùng**, liên kết NV đã nghỉ hoặc đã có tài khoản, mở khóa khi NV đã nghỉ. Audit bảng `NguoiDung` – không bao giờ ghi mật khẩu.
- **NK-02 (đóng)**: refresh token thu hồi bằng `ExecuteUpdate … WHERE Id = @id AND ThuHoiLuc IS NULL` nguyên tử – 0 dòng ⇒ `REFRESH_TOKEN_KHONG_HOP_LE`. **Không cần** cột `RowVersion` / migration như dự kiến.
- **NK-03 (đóng)**: access token mang claim `ss` (16 ký tự đầu SHA-256 của `SecurityStamp`). `OnTokenValidated` gọi `IKiemTraPhienService` (singleton, `IMemoryCache` 30 s) – tài khoản bị khóa hoặc stamp đổi ⇒ 401 `AUTH_NOT_AUTHENTICATED`. Khóa / đặt lại mật khẩu: đổi stamp + thu hồi mọi refresh token + xóa cache ⇒ **hiệu lực ngay** trên instance hiện tại. Gán vai trò: chỉ đổi stamp ⇒ token cũ bị từ chối, client tự làm mới và nhận vai trò mới (không phải đăng nhập lại). Đổi mật khẩu cũng xóa cache.
- **Lưu ý kỹ thuật**: không dùng transaction tường minh (SQL Server bật `EnableRetryOnFailure`) – `taoTaiKhoan` bù trừ: lỗi gán vai trò / audit ⇒ xóa user vừa tạo.

**B2C.2 – Vai trò & ma trận quyền**: `danhSachVaiTro` (kèm `soTaiKhoan`), `danhSachQuyen`, `maTranQuyen(vaiTroId)` (đủ mọi quyền, `duocCap`, `phamVi`, `khoaKhongGo`), `taoVaiTro` / `capNhatVaiTro` / `xoaVaiTro` (vai trò hệ thống chỉ sửa tên hiển thị + mô tả; không xóa vai trò hệ thống hoặc đang gán), `capNhatQuyenVaiTro` nhận **danh sách đầy đủ** ⇒ service tính diff (gỡ = xóa mềm, đổi phạm vi, thêm), 1 bản ghi audit `VaiTro` mỗi lần lưu (không ghi khi không đổi). Quyền `coPhamVi = false` bắt buộc `TOAN_KHACH_SAN`; Admin luôn giữ `TAI_KHOAN.QUAN_LY` + `VAI_TRO.QUAN_LY` ở toàn KS.

**B2C.3 – Nhật ký đăng nhập**: `nhatKyDangNhap(nguoiDungId, tuNgay, denNgay, thanhCong)` cursor 50/≤200, mới nhất trước, `TAI_KHOAN.XEM`.

**B2C.4 – Test + schema**: `TaiKhoanServiceTests` (5), `VaiTroServiceTests` (2), `Api/TaiKhoanGraphQLTests` (5): policy TBP/HR, tạo tài khoản → đăng nhập bằng mật khẩu tạm phải đổi mật khẩu, **khóa ⇒ token cũ 401 ngay + refresh bị từ chối**, **gán vai trò ⇒ token cũ 401, refresh trả vai trò mới**, ma trận Admin khóa 2 quyền + `KHONG_THE_GO_QUYEN_QUAN_TRI`, nhật ký lọc thành công. `schema.graphql` xuất lại.
- **Phát hiện**: `danhSachTaiKhoan(first: 50)` kèm `vaiTro` + `nhanVien` vượt ngưỡng chi phí HotChocolate (1021 > 1000) ⇒ FE dùng trang 25.

**Kiểm chứng backend 2C**: `dotnet build` 0 cảnh báo · `dotnet test` **227/227** (+12) · không có migration.

**F2C.1 – Tài khoản** (`/he-thong/tai-khoan`): `views/he-thong/TaiKhoanView.vue` 2 tab. *Tài khoản* (`components/tai-khoan/BangTaiKhoan.vue`): tìm (debounce 300 ms), lọc vai trò / trạng thái, badge *Hoạt động / Tạm khóa (sai mật khẩu) / Đã khóa / Chờ đổi mật khẩu*, thao tác sửa – đặt lại mật khẩu – khóa / mở khóa (luôn xác nhận; nút khóa vô hiệu với chính mình), nút xem nhật ký. `TaiKhoanDrawer.vue`: tạo / sửa, chọn NV đang làm (tìm trên server qua sự kiện mới `timKiem` của `WinComboBox`), chọn vai trò bằng checkbox – sửa vai trò gọi `ganVaiTro` chỉ khi tập thay đổi. `MatKhauTamDialog.vue`: hiện mật khẩu tạm **một lần**, nút *Sao chép*, chỉ đóng bằng *Tôi đã lưu mật khẩu*. Tab *Nhật ký đăng nhập* (`BangNhatKyDangNhap.vue`): lọc tài khoản (chip), khoảng ngày, kết quả.
**F2C.2 – Vai trò & phân quyền** (`/he-thong/vai-tro`): `VaiTroView.vue` (danh sách vai trò trái + pill, thêm / sửa / xóa vai trò tùy chỉnh qua `VaiTroDrawer.vue`) + `MaTranQuyen.vue`: nhóm theo `phanHe`, checkbox + ô chọn phạm vi cho quyền `coPhamVi` (bật mới mặc định *Cá nhân* – đặc quyền tối thiểu), dòng đã đổi tô nền, quyền bảo vệ của Admin khóa 🔒 + tooltip, thanh dính *Đã đổi N quyền* + Hủy / Lưu, InfoBar *hiệu lực ở lần làm mới phiên kế tiếp (tối đa 15 phút)*. Đổi vai trò / rời trang / đóng tab khi còn thay đổi ⇒ `WinDialog` xác nhận (`onBeforeRouteLeave` + `beforeunload`). Hàm thuần `utils/maTranQuyen.ts` (bản nháp, diff, input) có test.
**F2C.3 – Menu, route**: `he-thong.tai-khoan`, `he-thong.vai-tro` chuyển *Sẵn sàng*; route lấy điều kiện quyền từ menu. Dùng chung: `components/ui/WinCursorPager.vue`, `composables/useTrangCursor.ts`. `utils/loi.ts` thêm thông điệp mã lỗi 2C. Codegen map scalar `Long` → `number`.

**Kiểm chứng FE 2C**: `vue-tsc -b` sạch · `npm run build` ✅ · `npm test` **47/47** (+`maTranQuyen.spec.ts`). **Chưa kiểm**: chạy thử trên trình duyệt.

**Đợt 2D – Backend** · ✅ 2026-12-18 (B2D.1 → B2D.5)

**B2D.1 – Lập, ký, hủy QĐ** (migration `BoSungQuyetDinh`)
- **Đã làm**: `MayTrangThaiQuyetDinh` (Domain/Common) + enum `HanhDongQuyetDinh`; `KiemTraQuyetDinh` gán nội dung theo loại (trường không thuộc loại bỏ thành null, thiếu ⇒ `THIEU_THONG_TIN_QUYET_DINH` kèm tên trường, `ThayDoiLuong` ⇒ `LOAI_QUYET_DINH_CHUA_HO_TRO`, BR-06, BR-16, `DA_CO_QUYET_DINH_CHO_XU_LY`); `QuyetDinhService`: `tao/capNhat/ky/huyQuyetDinh` (ký bắt buộc số duy nhất, người ký, chức vụ, ngày ký ≤ hôm nay; hủy bắt buộc lý do `THIEU_Y_KIEN`).
- **Migration `BoSungQuyetDinh`** (thiết kế 03 không dự kiến): `SoQuyetDinh`, `NgayKy` cho phép null (QĐ nháp từ tiện ích chưa có số); thêm `NhomLaoDongMoi`, `LyDoNghiViecId` (FK `DanhMuc`), `SoTien`, `TenFileBanScan`, `LyDoHuy`, `LoiApDung`; unique số QĐ lọc `IS NOT NULL`; CK đã ký / đã áp dụng phải có số + ngày ký. `schema.sql` chạy 2 lần trên DB tạm `HotelHR_KiemTra2D` (thoát 0, đủ 6 cột, 7 migration; DB tạm đã xóa).

**B2D.2 – Áp dụng QĐ**: `ApDungQuyetDinhService` + `ApDungTheoLoai`. `IAppDbContext.TrongTransactionAsync` (execution strategy + transaction tường minh – SQL Server bật `EnableRetryOnFailure`). Tiếp nhận / điều chuyển: cập nhật NV + `LichSuCongTac` (loại theo thay đổi lớn nhất), đổi bộ phận ⇒ nhóm LĐ mặc định của bộ phận mới nếu QĐ không ghi. Bổ nhiệm: BR-15 (một chức vụ chính đang mở; TBP thuộc bộ phận **hoặc bộ phận con**; một TBP mở / bộ phận) ⇒ `BoNhiemChucVu` + `BoPhan.TruongBoPhanId`. Miễn nhiệm: đóng nhiệm kỳ (`DenNgay` = ngày hiệu lực), gỡ TBP. Thôi việc: NV `DaNghiViec` (ngày nghỉ = ngày hiệu lực), lịch sử `NghiViec`, đóng mọi nhiệm kỳ, `IThuHoiTaiKhoanNhanVien` (Infrastructure) khóa tài khoản + đổi SecurityStamp + thu hồi refresh token trong cùng transaction, xóa cache phiên sau commit. Audit `ApDungQuyetDinh` (`TuDong`).
- **Sai khác**: điều chuyển sang bộ phận không còn thuộc bộ phận của chức vụ đang giữ ⇒ tự đóng nhiệm kỳ đó (gắn QĐ điều chuyển) – thiết kế chưa nêu.

**B2D.3 – Job + tiện ích**: `ApDungQuyetDinhJob` (`BackgroundService`, cấu hình `QuyetDinh:GioApDungTuDong` / `MuiGio` / `BatApDungTuDong`); `ApDungDenHanAsync` mỗi QĐ một transaction, lỗi ⇒ ghi `LoiApDung` + log, không dừng lô. `dieuChuyenNhanVien`, `choNghiViec` sinh QĐ `Nhap`.

**B2D.4 – Chức vụ, nhiệm kỳ, bản scan**: `ChucVuService` (`tao/capNhat/ngungChucVu`; không đổi mã `TRUONG_BO_PHAN`; phụ cấp che D4 và không ghi đè khi người sửa không xem được lương) – `danhSachChucVu` chuyển từ `CapBacService`. `nhiemKyChucVu(boPhanId, nhanVienId, dangMo)`, `quyetDinhCuaToi`, `NhanVien.chucVuHienTai` (DataLoader), `taiLenBanScanQuyetDinh` + nguồn tệp `/tep/quyet-dinh/{id}`.
- **Đọc**: `danhSachQuyetDinh` lọc tường minh (`timKiem, loai, trangThai, nhanVienId, tuNgay, denNgay`), `soLuongQuyetDinh` (đếm cho tab), type `QuyetDinh` có `hanhDongDuocPhep` (máy trạng thái + quyền + ngày hiệu lực), `giaTriCu`, `goiYGanVaiTro`. Phạm vi cá nhân chỉ thấy QĐ đã ký / đã áp dụng.

**B2D.5 – Test + schema**: `QuyetDinhServiceTests` (8), `ApDungQuyetDinhTests` (8 – gồm rollback BR-15, job lỗi một QĐ, giờ chạy job theo múi giờ), `Api/QuyetDinhGraphQLTests` (3 – policy HR/GM, bổ nhiệm TBP trọn luồng, thôi việc ⇒ `DANG_NHAP_THAT_BAI` + token cũ bị từ chối). `schema.graphql` xuất lại.

**Kiểm chứng backend 2D**: `dotnet build` 0 cảnh báo · `dotnet test` **246/246** (+19).

**Đợt 2D – Frontend** · ✅ 2026-12-18 (F2D.1 → F2D.3)

**Nền i18n & mã thông báo** (chốt với người dùng: dựng nền trước, BE giữ mã UPPER_SNAKE – FE ánh xạ)
- `vue-i18n` 11 (composition, `legacy: false`), `src/i18n/locales/{vi,en,fr}/{chung,quyetDinh,thongBao}.ts`; vi mặc định, lưu lựa chọn ở `localStorage['hotelhr.ngonNgu']`; nút đổi ngôn ngữ `ChonNgonNgu.vue` trên thanh tiêu đề.
- Danh mục `thongBao`: mã `[NQEW]` + 4 số theo phân hệ (0xxx chung/xác thực · 1xxx danh mục & tổ chức · 2xxx nhân viên & tệp · 3xxx tài khoản · 4xxx quyết định). `i18n/maThongBao.ts` ánh xạ mã lỗi backend → mã E; `utils/loi.ts` `LoiUngDung` mang `maThongBao` + thông điệp đã dịch; mã chưa ánh xạ ⇒ giữ `message` backend.
- Mã thêm khi làm form: `E0010` (bắt buộc nhập {truong}), `E0011` (khoảng ngày – ánh xạ `KHOANG_NGAY_KHONG_HOP_LE`).

**F2D.1 – UI quyết định**: `QuyetDinhView` (tab theo trạng thái kèm số đếm `soLuongQuyetDinh`, tìm kiếm, lọc loại, phân trang cursor; `?tao=LOAI&nhanVienId=&boPhanId=` mở sẵn form), `ChiTietQuyetDinhView` (đầu trang + badge, thanh hành động theo `hanhDongDuocPhep`, W4001 chờ hiệu lực, W4002 lỗi áp dụng tự động, thẻ thông tin / giá trị cũ → mới / thông tin ký). `FormQuyetDinh` (drawer tạo / sửa nháp) + `TruongTheoLoaiQuyetDinh` (trường theo nhóm: công tác, chức vụ, thôi việc, tiền), `DialogKyQuyetDinh`, `DialogHuyQuyetDinh` (Q4002), xác nhận áp dụng Q4001 / Q4003 (thôi việc), tải lên / tải về bản scan (`taiXuongTep`). Kiểm tra form ở `utils/formQuyetDinh.ts` (trùng quy tắc backend).
- **Sai khác**: loại `THAY_DOI_LUONG` ẩn khỏi form tạo (backend trả `LOAI_QUYET_DINH_CHUA_HO_TRO` – NK-05). Miễn nhiệm chọn từ **nhiệm kỳ đang mở** của NV thay vì chọn chức vụ + bộ phận tự do.

**F2D.2 – Từ hồ sơ NV**: nút *Điều chuyển* / *Cho nghỉ việc* (quyền `QUYET_DINH.QUAN_LY`, NV chưa nghỉ) mở `DrawerCongTacNhanVien` gọi `dieuChuyenNhanVien` / `choNghiViec` ⇒ chuyển tới QĐ nháp vừa tạo. Tab *Chức vụ* (`TabChucVuNhanVien`): nhiệm kỳ đang giữ / đã kết thúc, liên kết QĐ bổ nhiệm – miễn nhiệm, nút lập QĐ bổ nhiệm / miễn nhiệm. Timeline lịch sử công tác liên kết tới QĐ (`quyetDinhId`). Tổ chức → tab Chức vụ: nút *Lập QĐ bổ nhiệm*.

**F2D.3**: `GoiYGanVaiTro` (InfoBar W4003 + nút gán – giữ vai trò hiện tại + thêm vai trò gợi ý, N4007). Menu `nhan-su.quyet-dinh` → `san-sang`; route `/nhan-su/quyet-dinh` và `/nhan-su/quyet-dinh/:id` (`QUYET_DINH.XEM` ≥ bộ phận).

**Kiểm chứng FE 2D**: `npm run codegen` ✅ · `vue-tsc -b` sạch · `npm run build` ✅ · `npm test` **58/58** (+`i18n.spec.ts` – khớp khóa vi/en/fr, định dạng mã, ánh xạ; +`formQuyetDinh.spec.ts`). **Chưa kiểm**: chạy thử trên trình duyệt / Playwright.

**Đợt 2E – Backend** (bắt đầu 2026-12-21; kế hoạch đã duyệt: làm B2E.1 → B2E.7, dừng cho người dùng rà rồi mới làm FE)

**B2E.1 – Entity, migration `ThemTuyenDung`, view** · ✅ 2026-12-21
- **Đã làm**: 8 entity `Domain/Entities/TuyenDung/*` + `NhanVien.HoSoTuyenDungId` (FK vòng Restrict); 9 enum (`TrangThaiPhieuNhuCau`, `LyDoTuyenDung`, `TrangThaiHoSoTuyenDung`, `TrangThaiDeNghi`, `HinhThucPhongVan`, `TrangThaiPhongVan`, `KetQuaPhongVan`, `HanhDongTuyenDung`, `KetQuaThamDinh`) + `LoaiThayDoiCongTac.TaiTuyen = 7`; `TuyenDungConfiguration.cs` (UQ/IX/CK theo 03 §3.3, `UX_DeNghiTuyenDung_MotDeNghiDangMo`, CK lịch sử đúng một đối tượng); quyền 45–48 + ma trận; danh mục 8–10 + `MaDanhMucHeThong` (3 mục không ngừng / không đổi mã – `DANH_MUC_HE_THONG`); tham số `TUYEN_DUNG_THOI_HAN_LUU_THANG`; `Infrastructure/Data/DinhNghiaView.cs` + entity keyless `TienDoTuyenDungView`; test SQLite tạo view qua `Common/TaoCsdlTest.cs`; helper `Common/TuyenDungMau.cs`.
- **Kiểm chứng**: `dotnet build` 0 cảnh báo · `MoHinhTuyenDungTests` 7/7 · `DanhMucServiceTests` 7/7 · `schema.sql` chạy 2 lần trên DB tạm `HotelHR_KiemTra2E` thoát 0 (8 bảng, 48 quyền, 129 `VaiTroQuyen`, 26 mục danh mục mới, 5 tham số, view, 8 migration; DB tạm đã xóa) · `init_schema.sql` sinh lại.
- **Sai khác**: ma trận tuyển dụng là **7** dòng (Id 123–129) – 03 §4.3 ghi nhầm 8 (đã sửa doc). `LY_DO_KHONG_TUYEN` seed **11** mục (10 mục PRD + `KHONG_DEN_NHAN_VIEC`). `GIOI_THIEU_NOI_BO` là mục hệ thống (bắt buộc chọn người giới thiệu). `CREATE VIEW` trong migration bọc `EXEC(N'…')` (script idempotent đặt lệnh trong `IF … BEGIN`). `HanhDongTuyenDung` thêm `CapNhat = 16`, `GhiNhanPhanHoi = 17`, `DatLichPhongVan = 18`, `TaoDeNghi = 19`, `GuiDuyet = 20`.

**B2E.2 – Máy trạng thái** · ✅ 2026-12-21
- **Đã làm**: `Domain/Common/MayTrangThaiTuyenDung.cs`: `MayTrangThaiPhieuNhuCau`, `MayTrangThaiHoSoTuyenDung` (`ChuyenTay` – hành động = trạng thái đích, cho kanban; `NghiepVu` – đặt lịch PV, tạo đề nghị, phản hồi, tiếp nhận, ẩn danh; `DuocSua` BR-27), `MayTrangThaiDeNghi` (`DangMo`).
- **Kiểm chứng**: `MayTrangThaiTuyenDungTests` 6/6 – duyệt **toàn bộ** tích (trạng thái × hành động) so với bảng kỳ vọng chép tay từ 02 §8.
- **Sai khác**: nhánh gửi hai đích tách thành `Gui` / `GuiDuyet` (phiếu do người có `TUYEN_DUNG.QUAN_LY` lập bỏ qua thẩm định; đề nghị `CanDuyet`) để bảng chuyển tất định. Ẩn danh theo yêu cầu chỉ khi hồ sơ đã `KhongTuyen` (02 §8.6 ghi "chưa `DaTiepNhan`") – HR loại hồ sơ (lý do *Ứng viên rút hồ sơ*) trước. Tự `HoanThanh` khi đủ số / quay lại `DangTuyen` khi hủy tiếp nhận do service đặt trực tiếp (điều kiện số lượng), không qua bảng chuyển. Bổ sung khi làm B2E.5: `(DeNghi, TaoDeNghi) → DeNghi` (đề nghị lại sau khi hủy).

**B2E.3 – Phiếu nhu cầu** · ✅ 2026-12-21
- **Đã làm**: `Application/Services/TuyenDung/`: `PhieuNhuCauService` (tạo / sửa / gửi / thẩm định đạt–trả lại–từ chối / duyệt / từ chối / trả lại / tạm dừng / mở lại / đóng / hủy; số `YCTD-<năm>-NNNN` qua `IMaTuSinhService`), `KiemTraPhieuNhuCau` (BR-06, BR-08, BR-19, phạm vi `TUYEN_DUNG.DE_XUAT`), `IQuyTrinhDuyetTuyenDung` (§11.2 #9 – vai trò từng bước), `LichSuTuyenDung` (ghi lịch sử mọi chuyển, bắt buộc ý kiến khi trả lại / từ chối), `PhieuNhuCauTruyVanService` (phạm vi XEM theo bộ phận phiếu, *cần tôi xử lý*, thẩm định, tiến độ từ view, `hanhDongDuocPhep`). `ITenNguoiDungService` (Infrastructure) + DataLoader tên người dùng. GraphQL `PhieuNhuCauQueries/Mutations/Types`.
- **Kiểm chứng**: `PhieuNhuCauServiceTests` 5/5 (TC-TD-01…04: TBP lập bộ phận khác, SL 0, thay thế thiếu NV, số phiếu đánh lại theo năm; trả lại không ý kiến; HR gửi thẳng chờ duyệt; HR duyệt ⇒ `KHONG_DU_QUYEN`; không hủy khi đã tiếp nhận; TBP chỉ thấy phiếu bộ phận mình).

**B2E.4 – Hồ sơ, phỏng vấn** · ✅ 2026-12-21
- **Đã làm**: `HoSoTuyenDungService` (tạo / sửa / chuyển trạng thái kanban / sao chép / thông tin nhận việc), `KiemTraHoSoTuyenDung`, `KiemTraTrungUngVien` (BR-22 – query `kiemTraTrungUngVien` + chặn trong mutation), `TepHoSoTuyenDungService` + `NguonTepHoSoTuyenDung` (`/tep/ho-so-tuyen-dung/{id}`), `PhongVanService` (đặt / hủy lịch – lý do ghi lịch sử hồ sơ, chấm điểm tiêu chí, `lichPhongVanCuaToi`), `HoSoTuyenDungTruyVanService` (phạm vi theo bộ phận phiếu + người phỏng vấn được phân công; `thongTinNhanViec` chỉ HR).
- **Sửa gốc phát hiện khi test**: SQLite lưu `decimal` dạng TEXT ⇒ CHECK `BETWEEN 1 AND 5` / `LuongThuViec <= LuongChinhThuc` so sánh chuỗi. `AppDbContext.ConfigureConventions`: provider ≠ SQL Server ⇒ decimal lưu REAL (không đổi model SQL Server – `has-pending-model-changes` sạch).
- **Kiểm chứng**: `HoSoTuyenDungServiceTests` 5/5 (TC-TD-05, 06, 07, 14, 17 + phạm vi TBP).

**B2E.5 – Đề nghị** · ✅ 2026-12-21
- **Đã làm**: `DeNghiTuyenDungService` (tạo / sửa / gửi – tính lại `CanDuyet` / GM duyệt, trả lại / hủy / ghi nhận phản hồi), `KiemTraDeNghiTuyenDung` (thử việc theo `ThoiHanThuViec`, lương thử việc ≥ 85%, BR-06, BR-23 khung 0–0 bỏ qua), query `deNghiTuyenDungChoDuyet`.
- **Sai khác**: `lyDoCanDuyet` trả mã; `LUONG_DE_NGHI_CAN_DUYET` khi ghi nhận phản hồi lúc còn chờ GM duyệt (04 §14).
- **Kiểm chứng**: `DeNghiTuyenDungServiceTests` 4/4 (TC-TD-08, 09, 10 + đề nghị lại + nhận việc).

**B2E.6 – Tiếp nhận / tái tuyển / hủy tiếp nhận** · ✅ 2026-12-21
- **Đã làm**: `TiepNhanService` (một `TrongTransactionAsync`: BR-24 qua `KiemTraTiepNhan` – mã trường thiếu; BR-22/BR-02 lần cuối; phiếu +1 bằng `ExecuteUpdate … WHERE SoDaTiepNhan < SoLuong` (đủ ⇒ `HoanThanh` trong cùng câu lệnh); NV mới (mã NV) hoặc tái tuyển (giữ mã, snapshot JSON ở `LichSuCongTac.GhiChu` loại `TaiTuyen`); chép chứng chỉ, tài liệu trỏ cùng tệp; QĐ tiếp nhận `Nhap`; gợi ý tạo / mở lại tài khoản). `HuyTiepNhanService` (BR-25: QĐ đã áp dụng ⇒ chặn; tái tuyển khôi phục snapshot + gỡ chứng chỉ / tài liệu phát sinh từ mốc QĐ; NV mới xóa mềm + khóa & gỡ tài khoản; phiếu −1). `ApDungTheoLoai`: QĐ đã có dòng lịch sử (tái tuyển) ⇒ cập nhật, không thêm dòng `TiepNhan`. Đóng 2 `TODO(B2E.6)` (BR-09: NV từ tuyển dụng khóa trường công việc). `NhanVien.nguonTuyenDung`. `IThuHoiTaiKhoanNhanVien` thêm `TaiKhoanCuaNhanVienAsync`, `VoHieuVaGoLienKetAsync`.
- **Kiểm chứng**: `TiepNhanServiceTests` 6/6 (TC-TD-11…13: thiếu trường, chép đủ thông tin, đủ số ⇒ hoàn thành, slot cuối bị chiếm ⇒ `PHIEU_NHU_CAU_DA_DU_SO_LUONG` + rollback, lỗi bước ghi cuối (trigger SQLite) ⇒ rollback toàn bộ, tái tuyển → hủy → tiếp nhận lại → ký & áp dụng QĐ chỉ một dòng lịch sử → không hủy được).
- **Sai khác**: phiếu không theo dõi (ExecuteUpdate) ⇒ `rowVersionPhieu` so tay; xóa mềm NV bằng `DaXoa = true` (Remove() cắt quan hệ bắt buộc với QĐ đang theo dõi). Yêu cầu giấy khám SK khối Bếp / F&B **hoãn** theo người dùng (2026-12-21) – đã gỡ khỏi kiểm tra tiếp nhận.

**B2E.7 – Ẩn danh, báo cáo, hàng chờ** · ✅ 2026-12-21
- **Đã làm**: `AnDanhHoSoTuyenDungService` + `AnDanhHoSoTuyenDungJob` (01:00, `TuyenDung:BatAnDanhTuDong/GioAnDanh/MuiGio`, mỗi hồ sơ một transaction, lỗi một hồ sơ không dừng lô; xóa tệp vật lý sau commit khi không còn ai dùng – `TepDungChung`), mutation `anDanhHoSoTuyenDung`; `BaoCaoTuyenDungService` (view + hồ sơ, phạm vi XEM); `DashboardService.QuyenDuyet` + 4 giá trị `LoaiYeuCauDuyet`.
- **Kiểm chứng**: `AnDanhBaoCaoTuyenDungTests` 2/2 (TC-TD-15: 13 tháng ẩn danh / 11 tháng giữ / đã tiếp nhận không bao giờ, tệp riêng xóa – tệp dùng chung giữ, điểm PV giữ – nhận xét xóa; TC-TD-16: phễu, thời gian TB, nguồn, TBP chỉ thấy bộ phận mình).

**Chốt backend 2E**: `Api/TuyenDungGraphQLTests` 2/2 (trọn luồng GraphQL tbp → hr → gm → người phỏng vấn → hr tiếp nhận, khớp kịch bản E2E `tuyen-dung-tron-quy-trinh`; NV không có quyền ⇒ `AUTH_NOT_AUTHORIZED`). `dotnet build` 0 cảnh báo · `dotnet test` **284/284** (+38) · `has-pending-model-changes` sạch · `schema.graphql` xuất lại · sai khác API ghi ở [04 §14](04-thiet-ke-api.md#14-sai-khác-khi-cài-đặt-đợt-2e--backend-2026-12-21). **Dừng – chờ người dùng rà trước khi làm F2E.1–F2E.5.**

**Rà backend 2E với người dùng (2026-12-21)**: đồng ý 7 điểm diễn giải ở 04 §14, trừ điểm 6 – yêu cầu giấy khám SK / ATTP khi tiếp nhận vào khối Bếp, F&B **hoãn** (đưa vào backlog ROADMAP, README §2 ngoài phạm vi). Đã gỡ khỏi `KiemTraTiepNhan`; `dotnet test` 284/284.

**Đợt 2E – Frontend** · ✅ 2026-12-21 (F2E.1 → F2E.5; skill `frontend-design` + `win11-fluent-ui` + `dataviz`)
- **Hướng thiết kế** (chốt với người dùng: hiện đại, hồ sơ có thanh tiến trình, giữ đồng nhất Win11): giữ nguyên token Win11 (Mica, card, accent, đồng, Segoe UI Variable, bo 8/4px); điểm nhấn duy nhất là **hành trình ứng viên** `HanhTrinhUngVien` – 6 chặng nối liền dạng viên nang, bản gọn (6 vạch 4px trên thẻ kanban / dòng bảng) và bản đầy đủ (đầu chi tiết hồ sơ: ngày đến từng chặng từ lịch sử, tiến độ con trong chặng hiện tại – số lượt phỏng vấn xong, bước đề nghị, số mục đủ để tiếp nhận; hồ sơ bị loại tô đỏ đúng chặng dừng). Tiến độ phiếu là **ghế cần lấp** `GheTuyenDung` (đồng = đã tiếp nhận, viền accent = đang ở nhận việc, rỗng = trống; > 12 vị trí ⇒ thanh). Chuyển động duy nhất: viên nang chặng hiện tại lấp dần (tắt khi `prefers-reduced-motion`).
- **F2E.1**: `TuyenDungView` (4 tab giữ trên `?tab=`), `ChonNhomPhieu` (SelectorBar: cần tôi xử lý / đang tuyển / nháp / chờ / đã đóng – người có việc chờ mở thẳng nhóm "cần tôi xử lý"), `BangPhieuNhuCau` (cột ghế, ⚠ sắp đến ngày cần có người), `FormPhieuNhuCau` (drawer 720px, nhóm LĐ gợi ý theo bộ phận), `ChiTietPhieuView` + `ThanhHanhDongPhieu` (nút theo `hanhDongDuocPhep`; trả lại / từ chối / hủy bắt buộc ý kiến qua `DialogYKien`; đóng phiếu còn hồ sơ mở ⇒ Q5002), `TheThamDinhPhieu`, `TimelineXuLy`, `DeNghiChoDuyet` (GM).
- **F2E.2**: `TabHoSoUngVien` (chọn phiếu, tìm, Kanban ⇄ Bảng nhớ theo người xem), `KanbanHoSo` (`vuedraggable`: 6 cột theo chặng + làn "Không tuyển" thu gọn; chỉ cột backend cho phép (`chuyenSangDuoc`) nhận thả và sáng lên khi kéo; thả vào "Không tuyển" mở `DialogKhongTuyen`, hủy ⇒ thẻ quay về; < 768px chuyển sang tab theo cột), `TheHoSo`, `MenuChuyenSang` (phương án bàn phím), `BangHoSo`, `FormHoSo` + `CanhBaoTrung` (BR-22, trễ 500 ms) + `DanhSachChungChiUngVien`.
- **F2E.3**: `ChiTietHoSoView` (6 tab; người phỏng vấn chỉ thấy Ứng tuyển / Phỏng vấn / Tệp / Lịch sử), `ThanhHanhDongHoSo` (nút chính đổi theo bước: đặt lịch → lập đề nghị → tiếp nhận), `TabPhongVan` (điểm tiêu chí dạng 5 vạch), `DialogDatLich`, `DialogChamDiem` (nhóm radio 1–5, kết quả, điểm TB trực tiếp), `LichPhongVanCuaToi` + `views/ca-nhan/PhongVanCuaToiView`.
- **F2E.4**: `TabDeNghi`, `FormDeNghi` (gợi ý số ngày thử việc tối đa theo trình độ chức danh), `FormThongTinNhanViec`, `TabNhanViec`, `TiepNhanDrawer` (checklist ✓/✕ theo mã backend + nút "Bổ sung" mở đúng form, cảnh báo tái tuyển, "Hệ thống sẽ…", nút chỉ bật khi đủ), `DialogKetQuaTiepNhan`, hủy tiếp nhận, ẩn danh, sao chép.
- **F2E.5**: `BaoCaoTuyenDung` (thời gian tuyển TB là ô số liệu; phễu 1 chuỗi; theo nguồn 2 chuỗi + bảng tỷ lệ; "Xem dạng bảng" cho phễu) qua `BieuDoThanh` (ECharts nhập theo module, renderer SVG, vẽ lại khi đổi sáng/tối). Màu biểu đồ thêm token `--viz-series-1/2`, `--viz-muted` vào `assets/main.css` – **đã chạy `validate_palette.js`**: sáng `#0067C0`/`#D97706`, tối `#3A9FE8`/`#D68A2F` (bản tối gốc `#4CC2FF`/`#F4B56A` trượt dải sáng ⇒ hạ bậc). Báo cáo nạp lười (`defineAsyncComponent`) ⇒ chunk màn Tuyển dụng 714 KB → 196 KB. Menu `nhan-su.tuyen-dung` (UserPlus), `ca-nhan.phong-van` (CalendarCheck, chỉ cần liên kết NV); 3 route mới.
- **Hạ tầng FE**: `graphql/tuyenDung.ts`, `graphql/hoSoTuyenDung.ts`; composable `useTuyenDung`, `useHoSoTuyenDung`, `useQuyTrinhTuyenDung`; hàm thuần `utils/tuyenDung.ts` (hành trình, ghế, kanban), `utils/formPhieuNhuCau.ts`, `utils/formHoSoTuyenDung.ts`; i18n `locales/{vi,en,fr}/tuyenDung.ts` + mã **5xxx** (E5001–E5019 ánh xạ backend, E5101–E5114 kiểm tra client, N5001–N5020, Q5001–Q5006, W5001–W5007); `THIEU_THONG_TIN_TIEP_NHAN` dịch từng mã trường (`dichTruongTiepNhan`). Thêm `WinTextArea` (ô nhiều dòng kiểu Fluent), `WinTextBox` nhận `type="time"`. Nhãn enum mới ở màn cũ: `TAI_TUYEN` (lịch sử công tác), 4 loại hàng chờ Dashboard.
- **Kiểm chứng**: `npm run codegen` · `vue-tsc -b` sạch · `npm run build` ✅ · `npm test` **78/78** (+20: `tuyenDung.spec.ts` 11, `formTuyenDung.spec.ts` 8, i18n +1) · mọi tệp ≤ 300 dòng. **Chưa kiểm**: chạy trên trình duyệt với backend thật (DB dev đã áp dụng migration; cổng G1/production còn chờ HR rà seed), kéo-thả thực tế, chụp màn hình sáng/tối.
- **Trang hồ sơ ứng viên (2026-12-21, theo yêu cầu người dùng)**: thay drawer `FormHoSo` bằng trang riêng `FormHoSoView` (route `nhan-su.tuyen-dung.ho-so.tao` – `?phieu=` – và `nhan-su.tuyen-dung.ho-so.sua`, quyền `TUYEN_DUNG.QUAN_LY`). Logic form tách ra `composables/useFormHoSo.ts`; khối form `components/tuyen-dung/form-ho-so/{MucUngTuyen,MucUngVien,MucHocVan,KhungTruocKhiLuu}.vue`; `CanhBaoTrung` thêm chế độ `luonHien` (gợi ý / không trùng). Lưu xong mở chi tiết hồ sơ; rời trang khi còn thay đổi ⇒ dialog Q5007 (cả đóng tab). Mã mới Q5007, E5115. Kiểm: `vue-tsc -b` sạch · `npm run build` ✅ · `npm test` 80/80. Chưa xem trên trình duyệt.
- **DB dev (2026-12-21, theo yêu cầu người dùng)**: sao lưu `HotelHR_Dev_truoc_ThemTuyenDung_20261221.bak` (thư mục Backup mặc định của SQLEXPRESS) rồi `dotnet ef database update` – áp dụng `ThemTuyenDung` (các migration 2A–2D đã có sẵn trên dev). Kiểm: 8 bảng tuyển dụng, cột `NhanVien.HoSoTuyenDungId`, 48 quyền, 129 `VaiTroQuyen`, 26 mục danh mục 8–10, 5 tham số, `vw_TienDoTuyenDung` truy vấn được. Tài khoản đang đăng nhập cần đăng nhập lại để token nhận quyền `TUYEN_DUNG.*`.
- **Sai khác so với 05 §3.8**: kanban **6 cột** (thêm "Đã tiếp nhận" – khớp 6 chặng hành trình) thay vì 5; menu "Lịch phỏng vấn" hiện cho mọi NV liên kết tài khoản, **chưa có badge số lịch sắp tới** (NK-16); tiến độ phiếu dùng ghế thay thanh `▓▓░`.

**B2F.1 – Dashboard dữ liệu thật** · ✅ 2026-12-21
- **Đã làm**: `KpiNhanSuView` + `vw_KpiNhanSu`; KPI theo `DASHBOARD.XEM`, tính nhân sự mới/nghỉ việc trong tháng và tỷ lệ nghỉ = nghỉ việc / bình quân đầu kỳ-cuối kỳ; cảnh báo chứng chỉ hết hạn/sắp hết hạn; hàng chờ quyết định chờ ký, phiếu chờ thẩm định/duyệt và đề nghị chờ duyệt theo quyền, phạm vi.
- **File chính**: `DashboardService.cs`, `KpiNhanSuView.cs`, `DinhNghiaView.cs`, `ThemViewKpiNhanSu`, `database/schema.sql`, `database/init_schema.sql`.
- **Kiểm chứng**: `dotnet build` 0 cảnh báo · `dotnet test` **288/288** · `has-pending-model-changes` sạch · test KPI/chứng chỉ/hàng chờ trên SQLite · xuất lại 2 script SQL. Migration **chưa áp dụng lên SQL Server dev**. FE: `npm run build` đạt (có cảnh báo chunk lớn hiện hữu), `npm test` **78/78**.
- **Sai khác**: `id` của mục đề nghị tuyển dụng trỏ tới hồ sơ ứng viên để mở đúng trang chi tiết; thẻ cá nhân và hàng chờ M4/M5 tiếp tục chờ các module tương ứng.

**F2F.1 – UI Dashboard dữ liệu thật** · ✅ 2026-12-21 (code)
- **Đã làm**: các khối KPI/cơ cấu/cảnh báo hiện dùng dữ liệu triển khai; liên kết mục hàng chờ tới chi tiết quyết định, phiếu nhu cầu hoặc hồ sơ ứng viên.
- **Kiểm chứng**: `npm run build` · `npm test` **78/78**. Chưa kiểm tra giao diện bằng trình duyệt với DB dev; cần làm sau khi áp migration dev và có seed B2F.2.

## 4. Nợ kỹ thuật & việc chuyển tiếp

| Mã | Nguồn | Nội dung | Xử lý dự kiến |
|---|---|---|---|
| NK-01 | Module 0 · B6 | Tài khoản demo chưa liên kết hồ sơ NV ⇒ nhóm menu *Cá nhân* ẩn, chip bộ phận trống | **B2F.2** (FR-TK-09) |
| ~~NK-02~~ | Module 0 · T | `LamMoiTokenAsync` không khóa dòng – 2 request cùng refresh token có thể cùng thành công | ✅ Đóng ở **B2C.1** – thu hồi nguyên tử bằng `ExecuteUpdate` có điều kiện, không cần migration |
| ~~NK-03~~ | Module 0 · B5 | Access token cũ còn hiệu lực ≤ 15 phút sau đổi mật khẩu – **ảnh hưởng thêm M2**: sau khóa tài khoản / áp dụng QĐ thôi việc, người dùng vẫn gọi API được tối đa 15 phút | ✅ Đóng ở **B2C.1** – claim `ss` + kiểm trong `OnTokenValidated`, cache 30 s. Còn lại: nhiều instance ⇒ instance khác chậm tối đa 30 s (NK-11) |
| ~~NK-04~~ | Module 0 · T | FE chưa có Vitest cho hàm thuần | ✅ Đóng ở **F2A.4** (2026-12-18) – `npm test`, chạy trong CI |
| NK-05 | M2 · thiết kế | Bước sinh HĐ thử việc khi tiếp nhận, QĐ thay đổi lương, kiểm tra phép tồn khi nghỉ việc, chặn kỳ lương đã khóa | `TODO(M3)`, `TODO(M4)`, `TODO(M5)` trong code – ghi vào ROADMAP M3–M5 |
| ~~NK-06~~ | M2 · B2A.4 | `NguonTepTaiLieu` tạm chỉ cho phạm vi toàn KS | ✅ Đóng ở **B2B.1** – kiểm theo phạm vi `NHAN_VIEN.XEM` |
| NK-07 | M2 · B2A.1 | Mã/tên 63 tỉnh thành và seed tổ chức (23 BP, 27 CD, 6 CB) do dev soạn theo QĐ 19/2025 + PRD – chưa được HR/pháp chế xác nhận | Cổng **G1** – HR rà trước khi chạy migration lên DB dùng thật |
| NK-08 | M2 · F2A.4 | Vitest 5 lỗi khi cwd là `d:\` (chữ thường) trên Windows | Chạy từ `D:\…`; theo dõi bản sửa upstream |
| NK-09 | M2 · F2B.2 | Người phạm vi bộ phận xem **hồ sơ của chính mình** thấy bản rõ nên FE hiện nút sửa nhóm *Giấy tờ* / NPT, nhưng backend từ chối (`KHONG_DU_QUYEN`) | Chấp nhận (hiếm); nếu cần: thêm trường `duocSuaNhayCam` vào type `NhanVien` |
| NK-10 | M2 · B2B / F2B | Hiệu năng danh sách 500 NV < 1 s (NFR) chưa đo | **B2F.2** sau khi seed dữ liệu |
| NK-11 | M2 · B2C.1 | Cache kiểm phiên (`IMemoryCache`) theo từng instance – triển khai nhiều instance thì khóa tài khoản có hiệu lực trên instance khác sau ≤ 30 s | Chấp nhận khi chạy 1 instance; nếu scale-out: chuyển `IDistributedCache` / Redis |
| NK-12 | M2 · F2D | Chuẩn i18n + mã thông báo (CLAUDE.md quy tắc 6–7) mới áp cho màn 2D: các màn Module 0 → 2C, menu (`config/menu.ts`), tiêu đề route, component `Win*` (vd. "Đóng thông báo") còn chữ tiếng Việt cố định. Backend: `DU_LIEU_KHONG_HOP_LE` và danh sách trường của `THIEU_THONG_TIN_QUYET_DINH` (E4008) vẫn là chữ tiếng Việt | Đợt chuyển đổi riêng (đề xuất trước 2F): chuyển nhãn sang `t()`, thêm khóa vào `locales/*`; backend trả thêm mã trường thay vì câu chữ |
| ~~NK-13~~ | M2 · B2E.6 | Hằng số khối bắt buộc giấy khám SK (`BEP`, `FB`) | ✅ Gỡ 2026-12-21 – yêu cầu giấy khám SK khi tiếp nhận **hoãn** (ROADMAP backlog, README §2 ngoài phạm vi) |
| NK-14 | M2 · B2E | Kiểm tra HĐ hiệu lực / lịch / công / lương khi hủy tiếp nhận; sinh HĐ thử việc khi tiếp nhận | `TODO(M3/M4/M5)` trong `HuyTiepNhanService`, `TiepNhanService` (gộp NK-05) |
| NK-15 | M2 · B2E.4 | Concurrency trên SQLite (test) không có rowversion ⇒ test đồng thời mô phỏng bằng trạng thái DB; chưa đo trên SQL Server thật | T2F.2 / UAT trên SQL Server dev |
| NK-16 | M2 · F2E.5 | Menu "Lịch phỏng vấn" chưa có badge số lịch sắp tới và hiện cho mọi NV liên kết tài khoản (05 §1 muốn ẩn khi 0) | Theo dõi riêng; không thuộc B2F.1/F2F.1 |
| NK-17 | M2 · F2E | Nhãn 2 mục menu mới (`Tuyển dụng`, `Lịch phỏng vấn`) theo kiểu registry hiện có – chữ tiếng Việt cố định | Gộp vào đợt chuyển đổi NK-12 |
