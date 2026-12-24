# 05 – Thiết kế giao diện – Module 2

> Chuẩn bắt buộc: skill `win11-fluent-ui` (Mica `#F3F3F3`/`#202020`, card trắng viền 1px, Acrylic cho sidebar/drawer/flyout, accent `#0067C0`, bo góc 8px card / 4–6px control, vạch active 3×16px, icon lucide `stroke-width 1.75`).
> Kế thừa Module 0: [layout & menu](../module-0/02-cau-truc-menu.md), [trạng thái & microcopy](../module-0/01-phan-tich-ux.md), component `Win*` ở `frontend/src/components/ui/`, registry `frontend/src/config/menu.ts`.

## 1. Sitemap & route

| Route (name) | Đường dẫn | Màn hình | Điều kiện (`meta.dieuKien`) | Đợt |
|---|---|---|---|---|
| `he-thong.danh-muc` | `/he-thong/danh-muc` | Danh mục dùng chung + tab *Tỉnh thành* | `DANH_MUC.QUAN_LY` | 2A |
| `nhan-su.to-chuc` | `/nhan-su/to-chuc` | Cây bộ phận · tab Chức danh · tab Cấp bậc · tab Chức vụ | `TO_CHUC.XEM` | 2A |
| `nhan-su.nhan-vien` | `/nhan-su/nhan-vien` | Danh sách nhân viên | `NHAN_VIEN.XEM` ≥ bộ phận | 2B |
| `nhan-su.nhan-vien.chi-tiet` *(mới, ngoài menu)* | `/nhan-su/nhan-vien/:id` | Chi tiết NV (tab) | `NHAN_VIEN.XEM` ≥ bộ phận | 2B |
| `nhan-su.nhan-vien.tao` *(mới, ngoài menu)* | `/nhan-su/nhan-vien/tao` | Tạo trực tiếp NV | `NHAN_VIEN.TAO` | 2B |
| `ca-nhan.ho-so` | `/ca-nhan/ho-so` | Hồ sơ của tôi | `NHAN_VIEN.XEM` + `canNhanVien` | 2B |
| `he-thong.tai-khoan` | `/he-thong/tai-khoan` | Tài khoản · tab Nhật ký đăng nhập | `TAI_KHOAN.XEM` | 2C |
| `he-thong.vai-tro` | `/he-thong/vai-tro` | Vai trò & ma trận quyền | `VAI_TRO.QUAN_LY` | 2C |
| `nhan-su.quyet-dinh` | `/nhan-su/quyet-dinh` | Danh sách quyết định | `QUYET_DINH.XEM` ≥ bộ phận | 2D |
| `nhan-su.quyet-dinh.chi-tiet` *(mới, ngoài menu)* | `/nhan-su/quyet-dinh/:id` | Chi tiết / ký / áp dụng QĐ | `QUYET_DINH.XEM` ≥ bộ phận | 2D |
| `nhan-su.tuyen-dung` **(mới, trong menu)** | `/nhan-su/tuyen-dung` | Tuyển dụng: tab *Phiếu nhu cầu* · *Hồ sơ ứng viên* · *Lịch phỏng vấn của tôi* · *Báo cáo* | `TUYEN_DUNG.XEM` ≥ bộ phận | 2E |
| `nhan-su.tuyen-dung.phieu` *(mới)* | `/nhan-su/tuyen-dung/phieu/:id` | Chi tiết phiếu nhu cầu | `TUYEN_DUNG.XEM` ≥ bộ phận | 2E |
| `nhan-su.tuyen-dung.ho-so` *(mới)* | `/nhan-su/tuyen-dung/ho-so/:id` | Chi tiết hồ sơ ứng viên | đăng nhập (service kiểm tra) | 2E |
| `ca-nhan.phong-van` **(mới, trong menu Cá nhân)** | `/ca-nhan/phong-van` | Lịch phỏng vấn của tôi | đăng nhập + `canNhanVien` | 2E |

**Thay đổi registry `config/menu.ts`:**
- Thêm mục `nhan-su.tuyen-dung` (icon `UserPlus`, sau *Nhân viên*, `dieuKien: { quyen: ['TUYEN_DUNG.XEM'], phamViToiThieu: 'BO_PHAN' }`, `loiTat: true`, `tuKhoa: ['ung vien', 'phong van', 'nhu cau']`).
- Thêm mục `ca-nhan.phong-van` (icon `CalendarCheck`) – chỉ hiện khi người dùng có lịch phỏng vấn (badge số lịch sắp tới; ẩn khi 0).
- Đổi `sapCo(...)` → mục sẵn sàng cho: Hồ sơ của tôi, Nhân viên, Tổ chức, Quyết định, Tài khoản, Vai trò & phân quyền, Danh mục – **theo đợt** hoàn thành.
- Route chi tiết dùng chung `dieuKien` với mục cha (guard không lệch menu – D6 Module 0).

## 2. Component Win11 mới (đợt 2A, `components/ui/`)

| Component | Mô tả | API chính (props / emit) | Ghi chú Fluent |
|---|---|---|---|
| `WinComboBox` | Ô chọn có tìm kiếm không dấu, hỗ trợ nhóm, tải bất đồng bộ | `modelValue`, `options: { value, label, moTa?, nhom?, voHieu? }[]`, `placeholder`, `clearable`, `loading`, `@search` | Popup Acrylic, bo 8px, mục đang chọn có vạch accent; `role="combobox"` + `aria-activedescendant` |
| `WinDatePicker` | Chọn ngày `dd/MM/yyyy`, giá trị `string` ISO `yyyy-MM-dd` (khớp `LocalDate`) | `modelValue: string \| null`, `min`, `max`, `clearable` | Không dùng `new Date()` cho giá trị (PRD §9.1); nhập tay được |
| `WinTabs` | Tab ngang kiểu Win11 Settings | `modelValue`, `tabs: { ma, ten, icon?, badge?, voHieu? }[]` | Vạch accent dưới tab active; cuộn ngang trên mobile |
| `WinDrawer` | Ngăn kéo phải (form nhanh, xem nhanh) | `open`, `title`, `width` (480/720), `@close` | Acrylic, bóng `0 8px 32px`; focus trap (`useFocusTrap` có sẵn) |
| `WinTreeView` | Cây có mở rộng/thu gọn, chọn một nút, bàn phím ←→↑↓ | `nodes: { id, label, children?, meta? }[]`, `modelValue`, `@select` | Hover bo 4px như File Explorer; `role="tree"` |
| `WinFileUpload` | Kéo-thả / chọn tệp, xem tiến độ, kiểm tra đuôi & dung lượng phía client | `accept`, `maxMb`, `multiple`, `@upload(files)` | Vùng thả viền nét đứt; lỗi dùng `WinInfoBar` |

Thêm trang demo nội bộ `/he-thong/thong-tin#component` (chỉ dev) để nghiệm thu từng component.

## 3. Wireframe

### 3.1 Tổ chức – cây bộ phận (2A)
```
┌ Tổ chức ──────────────────────────────────────────────────────────────────┐
│ [Bộ phận] [Chức danh] [Cấp bậc] [Chức vụ]                     [+ Bộ phận] │
├───────────────────────────────┬───────────────────────────────────────────┤
│ 🔍 Tìm bộ phận                 │  Lễ tân (FO-LT)                  [Sửa]    │
│ ▾ Tiền sảnh            42     │  Thuộc: Tiền sảnh · Nhóm LĐ: Xoay ca      │
│   ┃ Lễ tân             18  ◀──│  Vận hành 24/7 ✓ · Hưởng SVC ✓            │
│     Concierge/Hành lý  14     │  Trưởng bộ phận: Trần Thị B (NV000012)    │
│     Tổng đài           10     │     [Lập QĐ bổ nhiệm]                     │
│ ▸ Buồng phòng          55     │  ───────────────────────────────────────  │
│ ▸ F&B Service          38     │  Chức danh: Nhân viên lễ tân · Trưởng ca  │
│ ▸ Bếp                  27     │  Nhân viên đang làm: 18  [Xem danh sách →]│
│   Kỹ thuật              9     │                                           │
│   …   ☐ Hiện bộ phận đã ngừng │                                           │
└───────────────────────────────┴───────────────────────────────────────────┘
```
- Trái: `WinTreeView` (số = NV đang làm, gồm con). Phải: `WinCard` chi tiết; *Sửa* mở `WinDrawer` 480px.
- Mobile < 768px: cây toàn màn hình, chạm nút → trang chi tiết.

### 3.2 Danh sách nhân viên (2B)
```
┌ Nhân viên ──────────────────────────────────────── [Xuất Excel] [+ Nhân viên] ┐
│ 🔍 Tìm mã, họ tên, SĐT, CCCD…   [Bộ phận ▾] [Trạng thái ▾] [Nhóm LĐ ▾] [Lọc+] │
│ Đang lọc: Bộ phận: Tiền sảnh ✕  Trạng thái: Đang làm ✕          312 kết quả   │
├──────────────────────────────────────────────────────────────────────────────┤
│  Mã NV     Họ tên              Bộ phận    Chức danh     Ngày vào  Trạng thái │
│  NV000124  (ảnh) Nguyễn Văn A  Lễ tân     NV lễ tân     02/01/26  ●Thử việc  │
│  NV000098  (ảnh) Lê Thị C      Concierge  Concierge     15/03/24  ●Chính thức│
│  …                                                                           │
├──────────────────────────────────────────────────────────────────────────────┤
│                                           25 / trang ▾   ‹ Trước   Sau ›     │
└──────────────────────────────────────────────────────────────────────────────┘
```
- `WinDataTable` chế độ server (cursor); trạng thái bằng `WinBadge` (Thử việc: vàng đồng `#D97706` nhạt · Chính thức: xanh `#DFF6DD/#107C10` · Tạm nghỉ: xám · Đã nghỉ: đỏ nhạt).
- Bộ lọc lưu trên query string (`?boPhanId=…`) để chia sẻ link / F5 giữ lọc.
- TBP: ô *Bộ phận* giới hạn trong bộ phận mình; nút *+ Nhân viên* ẩn khi thiếu `NHAN_VIEN.TAO`.
- Mobile: bảng → danh sách thẻ (ảnh, tên, chức danh, badge).

### 3.3 Chi tiết nhân viên (2B, 2D)
```
┌ ‹ Nhân viên ───────────────────────────────────────────────────────────────┐
│ (ảnh)  Nguyễn Văn A   NV000124   ●Thử việc   Lễ tân · Nhân viên lễ tân      │
│        Vào làm 02/01/2026 · Xoay ca · Nguồn: Hồ sơ UV000031 (YCTD-2026-0004)│
│        [Sửa]  [Điều chuyển]  [Cho nghỉ việc]  [⋯]                          │
├─────────────────────────────────────────────────────────────────────────────┤
│ [Thông tin chung] [Nhân thân & giấy tờ] [Liên hệ & ngân hàng] [Công việc]   │
│ [Người phụ thuộc 1] [Chứng chỉ ⚠1] [Tài liệu 4] [Lịch sử công tác] [Chức vụ]│
├─────────────────────────────────────────────────────────────────────────────┤
│  Nơi sinh      Hà Giang (nay là Tuyên Quang) – xã Yên Minh                   │
│  Quê quán      Nam Định (nay là Ninh Bình)                                   │
│  Số CCCD       ••••••••4521  ⓘ Một số thông tin đã được ẩn theo quyền xem    │
│  …                                                                          │
└─────────────────────────────────────────────────────────────────────────────┘
```
- *Sửa* chuyển tab hiện tại sang chế độ sửa tại chỗ; lưu theo tab (input con – [04 §5](04-thiet-ke-api.md#5-nhân-viên-23--27)).
- Tab *Công việc*: ô bộ phận/chức danh/cấp bậc **khóa** kèm InfoBar *"Thay đổi công tác cần lập quyết định"* + nút *Điều chuyển* (trừ khi `duocSuaTruongCongViec`).
- *Điều chuyển* / *Cho nghỉ việc* mở `WinDrawer` 720px tạo QĐ `Nhap` → toast *"Đã tạo quyết định nháp QĐ… – chờ ký"* + liên kết.
- Tab *Lịch sử công tác*: timeline dọc (ngày hiệu lực, loại, cũ → mới, số QĐ liên kết). Tab *Hợp đồng*: "Sắp có (M3)".

### 3.4 Form nhân viên – tạo trực tiếp (2B)
```
┌ Tạo hồ sơ nhân viên ────────────────────────────────────────────────────────┐
│ ⓘ Nhân viên mới nên được tạo từ quy trình Tuyển dụng → Tiếp nhận.           │
│   Chỉ tạo trực tiếp khi khởi tạo dữ liệu nhân viên hiện hữu.  [Đi tới Tuyển dụng]│
│ ① Định danh  ② Nhân thân & giấy tờ  ③ Liên hệ & ngân hàng  ④ Công việc  ⑤ Xác nhận │
├─────────────────────────────────────────────────────────────────────────────┤
│  Họ tên *            [                              ]                       │
│  Giới tính *         (•) Nam  ( ) Nữ  ( ) Khác                              │
│  Ngày sinh *         [dd/mm/yyyy 📅]                                         │
│  Quốc tịch *         [Việt Nam                     ▾]                       │
│  Nơi sinh *          [Chọn tỉnh/thành              ▾] ☐ Gồm tên trước 07/2025│
│                      [Xã/phường, chi tiết…          ]                       │
├─────────────────────────────────────────────────────────────────────────────┤
│                                        [Hủy]   [‹ Quay lại]   [Tiếp ›]      │
└─────────────────────────────────────────────────────────────────────────────┘
```
- Wizard 5 bước (vee-validate + zod theo từng bước, schema chung với form sửa). Bước ⑤: tóm tắt + ô *Lý do khởi tạo* (bắt buộc).
- Cảnh báo trùng CCCD/SĐT hiển thị ngay khi rời ô (gọi kiểm tra), không đợi lưu.

### 3.5 Danh mục & tỉnh thành (2A)
- Bố cục hai cột: trái danh sách loại (kèm số mục), phải `WinDataTable` mục của loại (mã, tên, viết tắt, thứ tự, trạng thái) + *+ Thêm* (ẩn khi loại không cho thêm). Ngừng/kích hoạt bằng nút gạt trên dòng, có `WinDialog` xác nhận.
- Tab *Tỉnh thành*: bảng 63 dòng, lọc *Hiện hành / Đã sáp nhập*, cột *Sáp nhập vào*; sửa trong `WinDrawer`.

### 3.6 Quyết định nhân sự (2D)
```
┌ Quyết định nhân sự ───────────────────────────────────────── [+ Quyết định] ┐
│ [Tất cả] [Nháp 3] [Đã ký – chờ áp dụng 2] [Đã áp dụng] [Đã hủy]             │
│  Số QĐ        Loại         Nhân viên        Hiệu lực     Trạng thái         │
│  —            Điều chuyển  Lê Thị C         01/01/2027   ●Nháp              │
│  15/2026/QĐ   Bổ nhiệm     Trần Thị B       20/12/2026   ●Đã ký             │
└──────────────────────────────────────────────────────────────────────────────┘
```
- Chi tiết QĐ: thẻ *Giá trị cũ → mới* (bộ phận, chức danh, chức vụ…), thanh hành động theo trạng thái & quyền: *Sửa* · *Ký* (GM – mở dialog số QĐ, ngày ký, người ký) · *Áp dụng* (HR, chỉ khi đến ngày hiệu lực) · *Hủy* (dialog lý do) · *Tải bản scan*.
- Áp dụng bổ nhiệm TBP xong → InfoBar *"Gán vai trò Trưởng bộ phận cho tài khoản …?"* [Gán vai trò].

### 3.7 Tài khoản & ma trận quyền (2C)
```
┌ Vai trò & phân quyền ──────────────────────────────────────────────────────┐
│ Vai trò: [Trưởng bộ phận ▾]  Nhóm giao diện: Quản lý   [+ Vai trò tùy biến]│
│ ⓘ Thay đổi có hiệu lực ở lần làm mới phiên kế tiếp (tối đa 15 phút).        │
├─────────────────────────────────────────────────────────────────────────────┤
│ ▾ Nhân viên                                                                 │
│   ☑ Xem hồ sơ nhân viên           Phạm vi: [Bộ phận ▾]                      │
│   ☐ Tạo hồ sơ nhân viên           (toàn khách sạn)                          │
│ ▾ Tuyển dụng                                                                │
│   ☑ Xem phiếu nhu cầu, hồ sơ      Phạm vi: [Bộ phận ▾]                      │
│   ☑ Lập, gửi phiếu nhu cầu        Phạm vi: [Bộ phận ▾]                      │
├─────────────────────────────────────────────────────────────────────────────┤
│ Đã đổi 2 quyền                                   [Hủy thay đổi]  [Lưu]      │
└─────────────────────────────────────────────────────────────────────────────┘
```
- Nhóm theo `PhanHe`; quyền bảo vệ của Admin hiển thị khóa 🔒 + tooltip. Lưu theo lô (diff). Rời trang khi còn thay đổi → `WinDialog` xác nhận.
- Danh sách tài khoản: `WinDataTable` + `WinDrawer` tạo/sửa; sau *Tạo* / *Đặt lại mật khẩu* hiện `WinDialog` mật khẩu tạm **một lần** (nút *Sao chép*, cảnh báo không hiển thị lại).

### 3.8 Tuyển dụng (2E)
**Tab Phiếu nhu cầu**
```
┌ Tuyển dụng ─────────────────────────────────────────────── [+ Phiếu nhu cầu] ┐
│ [Phiếu nhu cầu] [Hồ sơ ứng viên] [Lịch phỏng vấn của tôi] [Báo cáo]          │
│ [Cần tôi xử lý 2] [Đang tuyển 4] [Nháp] [Đã đóng]                            │
│  Số phiếu        Vị trí               Bộ phận  SL    Tiến độ     Cần có     │
│  YCTD-2026-0004  Nhân viên lễ tân      Lễ tân   2    ▓▓▓░ 1/2    05/01/27 ⚠ │
│  YCTD-2026-0005  Commis                Bếp nóng 1    ░░░░ 0/1    20/01/27   │
└──────────────────────────────────────────────────────────────────────────────┘
```
- *Cần tôi xử lý*: HR thấy `ChoThamDinh`, GM thấy `ChoDuyet` + đề nghị chờ duyệt, TBP thấy phiếu bị trả lại.
- Chi tiết phiếu: thông tin, khối *Thẩm định* (NV đang làm theo chức danh, đang tuyển, sắp nghỉ), lịch sử xử lý dạng timeline, danh sách hồ sơ của phiếu; nút theo `hanhDongDuocPhep`.

**Tab Hồ sơ ứng viên – kanban** (chuyển đổi được sang dạng bảng)
```
┌ Phiếu: [YCTD-2026-0004 – NV lễ tân ▾]                 [Bảng | Kanban] [+ Hồ sơ]┐
│ Mới (3)      │ Sàng lọc (2) │ Phỏng vấn (2) │ Đề nghị (1) │ Nhận việc (1)      │
│ ┌──────────┐ │ ┌──────────┐ │ ┌───────────┐ │ ┌─────────┐ │ ┌───────────────┐  │
│ │UV000040  │ │ │UV000037  │ │ │UV000031   │ │ │UV000029 │ │ │UV000025       │  │
│ │Phạm Văn D│ │ │…         │ │ │Vòng 2 ★4,2│ │ │Chờ GM ⏳│ │ │Thiếu 2 mục ⚠  │  │
│ └──────────┘ │ └──────────┘ │ └───────────┘ │ └─────────┘ │ │[Tiếp nhận]    │  │
│                                                            │ └───────────────┘  │
│ Không tuyển (5) ▸                                                              │
└──────────────────────────────────────────────────────────────────────────────┘
```
- Kéo thẻ sang cột = `chuyenTrangThaiHoSoTuyenDung` (chỉ cột hợp lệ sáng lên khi kéo; kéo sang *Không tuyển* mở dialog lý do). Bàn phím: menu *Chuyển sang…* trên thẻ (a11y).
- Chi tiết hồ sơ: tab *Thông tin ứng tuyển* · *Thông tin nhận việc* · *Phỏng vấn* (lịch + điểm theo tiêu chí dạng thanh 1–5) · *Đề nghị* · *Tệp* · *Lịch sử*.

**Form Tiếp nhận** (`WinDrawer` 720px)
```
┌ Tiếp nhận ứng viên – UV000025 Hoàng Thị E ───────────────────────────── ✕ ┐
│ ⚠ Cảnh báo tái tuyển: CCCD trùng NV000071 (đã nghỉ 03/2025).                │
│   Hồ sơ cũ sẽ được dùng lại, giữ mã NV000071.                               │
│ Kiểm tra thông tin bắt buộc                                                 │
│   ✓ Họ tên, ngày sinh, giới tính      ✓ Nơi sinh                            │
│   ✕ Số CCCD – ngày cấp  [Bổ sung]     ✕ Địa chỉ thường trú  [Bổ sung]       │
│ Công việc (điền từ đề nghị lần 1 – đã đồng ý)                               │
│   Bộ phận [Lễ tân ▾]  Chức danh [NV lễ tân ▾]  Cấp bậc [Bậc 1 ▾]            │
│   Ngày vào làm [05/01/2027]  Nhóm LĐ [Xoay ca ▾]  Quản lý trực tiếp [▾]     │
│ Hệ thống sẽ: tạo/cập nhật hồ sơ NV · chuyển 2 chứng chỉ, 3 tệp ·            │
│              tạo quyết định tiếp nhận (nháp) · cập nhật phiếu 1/2 → 2/2     │
├─────────────────────────────────────────────────────────────────────────────┤
│                                              [Hủy]  [Tiếp nhận] (mờ: thiếu) │
└─────────────────────────────────────────────────────────────────────────────┘
```
- Nút *Tiếp nhận* chỉ bật khi `truongConThieuDeTiepNhan` rỗng. Thành công → `WinDialog` kết quả: liên kết *Mở hồ sơ NV*, *Mở QĐ tiếp nhận*, *Tạo tài khoản* / *Mở lại tài khoản* (nếu tái tuyển).

### 3.9 Hồ sơ của tôi (2B)
- Bố cục như chi tiết NV, chỉ đọc; nhóm *Liên hệ* có nút *Cập nhật* (5 trường BR-13) mở `WinDrawer`. Các trường khác có ghi chú *"Liên hệ phòng Nhân sự để thay đổi"*.
- Không che dữ liệu của chính mình. Mobile ưu tiên: thẻ thông tin, chứng chỉ sắp hết hạn, liên hệ.

## 4. Trạng thái & microcopy

| Tình huống | Hiển thị |
|---|---|
| Đang tải danh sách / chi tiết | `WinSkeleton` dòng bảng / khối tab; giữ khung tiêu đề |
| Danh sách rỗng do lọc | `WinEmptyState` *"Không có nhân viên phù hợp bộ lọc"* + *Xóa bộ lọc* |
| Phạm vi bộ phận nhưng chưa liên kết hồ sơ (FR-PV-03) | `WinInfoBar` cảnh báo *"Tài khoản của bạn chưa liên kết hồ sơ nhân viên nên chưa xác định được bộ phận. Liên hệ phòng Nhân sự."* |
| Lỗi nghiệp vụ từ payload | Thông điệp theo mã ([04 §10](04-thiet-ke-api.md#10-bảng-mã-lỗi)); lỗi gắn trường → viền đỏ + chữ dưới ô; lỗi chung → `WinInfoBar` đầu form `aria-live="polite"` |
| `DU_LIEU_DA_THAY_DOI` | Dialog *"Dữ liệu vừa được cập nhật bởi người khác"* [Tải lại] [Giữ bản của tôi để sao chép] |
| Thao tác thành công | Toast 4 giây (`WinToastHost`): *"Đã lưu hồ sơ"*, *"Đã gửi phiếu nhu cầu tới phòng Nhân sự"*, *"Đã tiếp nhận – hồ sơ NV000131 được tạo"* |
| Hành động phá hủy (ngừng bộ phận, hủy QĐ, ẩn danh hồ sơ, hủy tiếp nhận) | `WinDialog` nút đỏ, mô tả hậu quả, bắt buộc lý do khi nghiệp vụ yêu cầu |

## 5. Responsive & truy cập
- ≥ 1280px: bố cục đầy đủ; 768–1279px: bảng ẩn cột phụ (chức danh, ngày vào), drawer 100% chiều cao; < 768px: bảng → thẻ, kanban → danh sách theo cột chọn bằng `WinTabs`, drawer toàn màn hình.
- Mọi ô có `<label>` liên kết; nhóm radio có `fieldset/legend`; lỗi `aria-describedby`; kéo-thả kanban có phương án bàn phím; tương phản badge ≥ 4.5:1.
- Phím tắt: `Ctrl+K` tìm (Module 0), `N` trên danh sách → tạo mới (khi có quyền), `Esc` đóng drawer.

## 6. Cấu trúc thư mục FE dự kiến
```
src/
  graphql/     danhMuc.ts · toChuc.ts · nhanVien.ts · taiKhoan.ts · quyetDinh.ts · tuyenDung.ts
  composables/ useDanhMuc.ts · useTinhThanh.ts · useCayBoPhan.ts · useDanhSachNhanVien.ts · useTepTaiLen.ts · useMayTrangThai.ts
  components/
    ui/        WinComboBox · WinDatePicker · WinTabs · WinDrawer · WinTreeView · WinFileUpload
    to-chuc/   CayBoPhan · BoPhanDrawer · BangChucDanh · BangCapBac
    nhan-vien/ BangNhanVien · BoLocNhanVien · TabThongTinChung · TabNhanThan · TabLienHe · TabCongViec · TabNguoiPhuThuoc · TabChungChi · TabTaiLieu · TimelineCongTac · FormNhanVienBuoc*
    quyet-dinh/ BangQuyetDinh · FormQuyetDinh · DialogKyQuyetDinh
    tai-khoan/ BangTaiKhoan · TaiKhoanDrawer · MaTranQuyen · DialogMatKhauTam
    tuyen-dung/ BangPhieuNhuCau · FormPhieuNhuCau · KanbanHoSo · TheHoSo · TabPhongVan · FormDeNghi · TiepNhanDrawer · BaoCaoTuyenDung
  views/       nhan-su/ (NhanVienView, ChiTietNhanVienView, TaoNhanVienView, ToChucView, QuyetDinhView, ChiTietQuyetDinhView, TuyenDungView, ChiTietPhieuView, ChiTietHoSoView) · ca-nhan/ (HoSoCuaToiView, PhongVanCuaToiView) · he-thong/ (DanhMucView, TaiKhoanView, VaiTroView)
```
Mỗi file ≤ 300 dòng; logic gọi GraphQL đặt trong composable (skill `coding-conventions`).

## 7. Sai khác khi cài đặt đợt 2E (2026-12-21)

| Chủ đề | Thiết kế | Cài đặt |
|---|---|---|
| Tiến độ hồ sơ | Không nêu | **Hành trình ứng viên** (`HanhTrinhUngVien`): 6 chặng dạng viên nang – bản gọn trên thẻ kanban / dòng bảng, bản đầy đủ ở đầu chi tiết hồ sơ (ngày đến từng chặng, tiến độ con trong chặng hiện tại, chặng dừng của hồ sơ không tuyển). Theo yêu cầu người dùng: giao diện hiện đại, có thanh tiến trình, giữ token Win11. |
| Tiến độ phiếu | Thanh `▓▓▓░ 1/2` | **Ghế cần lấp** (`GheTuyenDung`): mỗi vị trí một chấm – đồng = đã tiếp nhận, viền accent = đang ở nhận việc, rỗng = trống; > 12 vị trí ⇒ thanh tỉ lệ. |
| Kanban | 5 cột + "Không tuyển" | 6 cột (thêm "Đã tiếp nhận", khớp 6 chặng) + làn "Không tuyển" thu gọn (vẫn là đích thả). |
| Nhóm phiếu | `[Cần tôi xử lý] [Đang tuyển] [Nháp] [Đã đóng]` | Thêm nhóm "Chờ thẩm định / duyệt"; người có việc chờ mở thẳng "Cần tôi xử lý". |
| Biểu đồ báo cáo | Theo skill `dataviz` | ECharts (renderer SVG) nạp lười; token `--viz-series-1/2`, `--viz-muted` đã kiểm bằng `validate_palette.js` (sáng & tối); thời gian tuyển TB là ô số liệu; mỗi biểu đồ có bảng số liệu. |
| Menu "Lịch phỏng vấn" | Ẩn khi 0 lịch, có badge | Hiện cho mọi NV liên kết tài khoản, chưa có badge (TIEN_DO NK-16). |
| Component mới | – | `WinTextArea` (ô nhiều dòng kiểu Fluent); `WinTextBox` nhận `type="time"`. |
| Thêm / sửa hồ sơ ứng viên | Drawer `FormHoSo` | **Trang riêng** `/nhan-su/tuyen-dung/ho-so/tao?phieu=` và `/ho-so/:id/sua` (`FormHoSoView`, theo yêu cầu người dùng 2026-12-21 – không dùng drawer): form theo khối bên trái (Ứng tuyển · Thông tin ứng viên · Học vấn & kinh nghiệm + chứng chỉ), cột phải dính là khung "trước khi lưu" (vị trí ứng tuyển kèm ghế, kiểm tra trùng trực tiếp, đồng ý xử lý dữ liệu, Lưu); mobile: nút thành thanh dính đáy; rời trang khi chưa lưu ⇒ hỏi lại (Q5007). |
