# Báo cáo tiến trình – Module 2 (Hồ sơ nhân viên, Bộ phận & Tuyển dụng)

> Kế hoạch: [06-ke-hoach-trien-khai.md](06-ke-hoach-trien-khai.md) · Tổng quan: [README](README.md) · Cập nhật sau **mỗi task** (trạng thái, file chính, sai khác so với thiết kế, nợ kỹ thuật).
> Ký hiệu: ⬜ chưa bắt đầu · 🔄 đang làm · ✅ xong · ⏸ tạm dừng · ❌ hủy

**Tiến độ chung: 26/53 task** · Thiết kế ✅ (2026-12-18) · 2A ✅ (chờ cổng G1 – HR rà tỉnh thành + seed tổ chức) · 2B ✅ code (chờ kiểm thử UI) · Đợt hiện tại: **2C – xong code, chờ kiểm thử UI trên trình duyệt** · Tiếp theo: **2D**

## 1. Giai đoạn phân tích – thiết kế

| Hạng mục | Trạng thái | Ngày | Ghi chú |
|---|---|---|---|
| PRD v0.4 – tuyển dụng (§3.7), tỉnh thành (§3.5) | ✅ | 2026-12-18 | §11.2 #9–#13 tạm áp dụng phương án mặc định, chờ HR xác nhận |
| Bộ tài liệu `docs/module-2/` (README, 01–07) | ✅ | 2026-12-18 | 65 FR · 27 BR · 53 task · ~73 ngày công |
| Rà danh mục tỉnh thành với văn bản chính thức | 🔄 | – | Cổng G1 – migration `ThemTinhThanh` đã viết, **chưa chạy trên DB dev/production**; HR rà 63 dòng ở `Data/Seed/DuLieuTinhThanh.cs` + seed tổ chức `ToChucMacDinh.cs` |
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
| B2D.1 | Lập, ký, hủy QĐ | ⬜ | | |
| B2D.2 | Áp dụng QĐ (transaction) | ⬜ | | |
| B2D.3 | Job áp dụng + tiện ích điều chuyển / nghỉ việc | ⬜ | | |
| B2D.4 | Chức vụ, nhiệm kỳ, bản scan | ⬜ | | |
| B2D.5 | Test + schema | ⬜ | | |
| F2D.1 | UI quyết định | ⬜ | | |
| F2D.2 | Điều chuyển từ hồ sơ NV, timeline | ⬜ | | |
| F2D.3 | Gợi ý gán vai trò TBP, menu | ⬜ | | |

### Đợt 2E – Tuyển dụng & tiếp nhận
| Task | Nội dung | Trạng thái | Ngày xong | Ghi chú |
|---|---|---|---|---|
| B2E.1 | Entity, migration `ThemTuyenDung`, view | ⬜ | | |
| B2E.2 | Máy trạng thái phiếu / hồ sơ / đề nghị | ⬜ | | |
| B2E.3 | Phiếu nhu cầu | ⬜ | | |
| B2E.4 | Hồ sơ tuyển dụng, phỏng vấn | ⬜ | | |
| B2E.5 | Đề nghị tuyển dụng | ⬜ | | |
| B2E.6 | Tiếp nhận / tái tuyển / hủy tiếp nhận | ⬜ | | |
| B2E.7 | Ẩn danh, báo cáo, hàng chờ Dashboard | ⬜ | | |
| F2E.1 | UI phiếu nhu cầu | ⬜ | | |
| F2E.2 | UI hồ sơ, kanban | ⬜ | | |
| F2E.3 | UI phỏng vấn, lịch của tôi | ⬜ | | |
| F2E.4 | UI đề nghị, tiếp nhận | ⬜ | | |
| F2E.5 | UI báo cáo, menu | ⬜ | | |

### Đợt 2F – Hoàn thiện & nghiệm thu
| Task | Nội dung | Trạng thái | Ngày xong | Ghi chú |
|---|---|---|---|---|
| B2F.1 | Dashboard dữ liệu thật | ⬜ | | |
| B2F.2 | Seed 50 NV + liên kết tài khoản demo | ⬜ | | Đóng NK-01 |
| B2F.3 | Hiệu năng, THIET_KE_CSDL v2.1 | ⬜ | | |
| F2F.1 | UI Dashboard dữ liệu thật | ⬜ | | |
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
