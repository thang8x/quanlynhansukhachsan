# 05 – Thiết kế giao diện – Module 3

> Đầu vào: [01](01-dac-ta-yeu-cau.md), [04](04-thiet-ke-api.md) · Chuẩn: skill `win11-fluent-ui` (Mica nền, Layer Card, accent `#0067C0`, bo 8px/4px, Segoe UI Variable, icon lucide `stroke-width 1.75`) · Thành phần dùng lại: `WinDataTable`, `WinTabs`, `WinDrawer`, `WinDialog`, `WinFileUpload`, `WinDatePicker`, `WinComboBox`, `WinTextBox`, `WinTextArea`, `WinBadge`, `WinInfoBar`, `WinCursorPager`, `WinEmptyState`, `WinSkeleton`

## 1. Quy tắc tương tác (D11 – yêu cầu người dùng 2026-12-21)

| Tác vụ | Dạng hiển thị | Ví dụ |
|---|---|---|
| **Thêm / sửa** | **Trang riêng** (route), khuôn `FormHoSoView` M2: cột form trái (các mục có tiêu đề), **khung "Trước khi lưu"** dính bên phải (kiểm tra BR trực tiếp, tóm tắt lương), thanh lệnh cuối trang; **hỏi khi rời trang** nếu có thay đổi | Lập HĐ, sửa HĐ, lập phụ lục, chấm dứt HĐ, tải mẫu, sửa người ký |
| **Xóa / hủy / trả lại / thu hồi / duyệt** | `WinDialog` xác nhận (mã Q6xxx), có ô lý do khi bắt buộc | Xóa nháp, hủy HĐ, GM trả lại |
| **Xem tóm tắt** | `WinDrawer` (phải, 440px) – **chỉ đọc**, nút "Mở chi tiết" / hành động điều hướng | Bấm một dòng danh sách HĐ, mẫu, cảnh báo Dashboard |
| **Chi tiết** | Trang riêng có tab | Chi tiết HĐ, chi tiết mẫu |
| **In / xác nhận ký** | Trang riêng (luồng nhiều bước) | `/in`, `/xac-nhan-ky` · *3C bản cơ bản (2026-12-23): In = trang `/in`; xác nhận ký & kích hoạt = dialog trên chi tiết HĐ* |

Danh mục nhỏ (loại phụ cấp: 6 trường) cũng theo quy tắc: thêm / sửa ở trang `/hop-dong/cau-hinh/phu-cap/tao` – **không** ngoại lệ, để đồng nhất.

## 2. Sitemap & route

Tiền tố `nhan-su/hop-dong` (khớp mục menu `nhan-su.hop-dong` đang ở trạng thái "sắp có" mốc M3).

| Route (name) | Trang | Quyền |
|---|---|---|
| `nhan-su/hop-dong` (`nhan-su.hop-dong`) | Danh sách HĐ (tab: Tất cả · Nháp · Chờ duyệt · Chờ ký · Hiệu lực · Sắp hết hạn · Đã kết thúc) – TBP không có tab Nháp / Chờ duyệt | `HOP_DONG.XEM` |
| `nhan-su/hop-dong/tao?nhanVienId=&hopDongTruocId=` | Lập HĐ / tái ký | `HOP_DONG.QUAN_LY` |
| `nhan-su/hop-dong/nhap-da-ky` | Nhập HĐ đã ký (FR-HD-10) | `HOP_DONG.QUAN_LY` |
| `nhan-su/hop-dong/:id` | Chi tiết HĐ | `HOP_DONG.XEM` |
| `nhan-su/hop-dong/:id/sua` | Sửa HĐ | `HOP_DONG.QUAN_LY` |
| `nhan-su/hop-dong/:id/in` | In trình ký HĐ | `HOP_DONG.QUAN_LY` |
| `nhan-su/hop-dong/:id/xac-nhan-ky` | Xác nhận đã ký | `HOP_DONG.QUAN_LY` · *chưa tạo route – thay bằng `DialogXacNhanKy` (2026-12-23)* |
| `nhan-su/hop-dong/:id/cham-dut` | Chấm dứt HĐ | `HOP_DONG.QUAN_LY` · *v0.9: đưa vào đợt 3D* |
| `nhan-su/hop-dong/:id/phu-luc/tao` | Lập phụ lục | `HOP_DONG.QUAN_LY` |
| `nhan-su/hop-dong/phu-luc/:plId` (`/sua`, `/in`, `/xac-nhan-ky`) | Chi tiết / sửa / in / xác nhận phụ lục | như HĐ · *v0.9: không tạo `/xac-nhan-ky` – xác nhận ký / kích hoạt phụ lục là dialog như HĐ 3C* |
| `nhan-su/hop-dong/mau-van-ban` | Danh sách mẫu văn bản | `MAU_VAN_BAN.QUAN_LY` |
| `nhan-su/hop-dong/mau-van-ban/tao` · `/:id` | Tải mẫu mới · chi tiết mẫu (phiên bản, trường, xem trước) | `MAU_VAN_BAN.QUAN_LY` · *đã làm, trừ xem trước* |
| `nhan-su/hop-dong/cau-hinh` | Tab: Người ký đại diện · Loại phụ cấp · Thông tin đơn vị · Lương tối thiểu vùng | `MAU_VAN_BAN.QUAN_LY` / `HOP_DONG.QUAN_LY` / `CAU_HINH.*` |
| `…/cau-hinh/nguoi-ky/tao` · `/:id/sua`, `…/cau-hinh/phu-cap/tao` · `/:id/sua`, `…/cau-hinh/don-vi/sua` | Form trang | như trên |
| `ca-nhan/hop-dong` | HĐ của tôi | đăng nhập |

Menu: "Hợp đồng" (nhân sự) gồm mục con *Danh sách*, *Mẫu văn bản*, *Cấu hình*; "Hợp đồng của tôi" ở nhóm Cá nhân. Tab "Hợp đồng" trong `ChiTietNhanVienView` (đang để trống) dùng `TabHopDongNhanVien`.

## 3. Wireframe

### 3.1 Danh sách HĐ

```
┌ Hợp đồng lao động ────────────────────────── [+ Lập hợp đồng] [⋯ Nhập HĐ đã ký] ┐
│ ⚠ InfoBar: 4 HĐ hết hạn trong 30 ngày · 2 NV thử việc sắp kết thúc  [Xem]        │
│ Tất cả 128 │ Nháp 3 │ Chờ duyệt 2 │ Chờ ký 4 │ Hiệu lực 112 │ Sắp hết hạn 4 │ Đã kết thúc │
│ [🔍 số HĐ, tên, mã NV] [Loại ▾] [Bộ phận ▾]                                      │
│ Số HĐ          Nhân viên         Loại      Hiệu lực → Hết hạn      Lương  Trạng thái│
│ HD-2026-00121  Nguyễn Thị Lan    XĐTH 12th 01/01/27 → 31/12/27  12,5tr  ● Chờ ký   │
│ HD-2026-00118  Trần Văn Minh     Thử việc  15/12/26 → 12/02/27   ~      ● Hiệu lực │
│                                           └ còn 18 ngày (badge cam)                │
└────────────────────────────────────────────────────── [Tải thêm] ───────────────┘
```
- Bấm dòng ⇒ **drawer tóm tắt**; menu ⋯ cuối dòng: Mở chi tiết, In trình ký, Tái ký (điều hướng trang).
- Cột lương hiển thị **lương thỏa thuận** (cơ bản + hiệu quả); ẩn khi `anLuong`. Badge trạng thái theo bảng §4.
- *v0.11 (3E):* tab **Sắp hết hạn** có ô chọn ngưỡng (`WinComboBox` 30 / 60 / 90 ngày, mặc định tham số) ⇒ truyền `sapHetHanTrongNgay`; nút **Xuất Excel** trên thanh công cụ (mọi tab, theo bộ lọc đang chọn) gọi `xuatDanhSachHopDong` rồi tải qua `useTepBaoMat`; dòng có HĐ kế tiếp đang xử lý có biểu tượng phụ (tùy chọn).

### 3.2 Drawer tóm tắt HĐ (chỉ đọc)

```
┌ HD-2026-00121                         ✕ ┐
│ Nguyễn Thị Lan · NV00231 · Buồng phòng  │
│ ● Chờ ký   Xác định thời hạn (lần 1/2)  │
│ ─ Thời hạn ─  01/01/2027 → 31/12/2027   │
│ ─ Lương thỏa thuận ─ 12.500.000         │
│   CB 10.000.000 + HQ 2.500.000 · BH 9tr │
│   + 3 phụ cấp (1.430.000)               │
│ ─ Tiến trình ─ Lập ✓ Duyệt ✓ In (2) ✓ Ký ○ Hiệu lực ○ │
│ ─ Phụ lục gần nhất ─ (chưa có)          │
│ [Mở chi tiết]  [In trình ký →trang]     │
└─────────────────────────────────────────┘
```
- Dùng query `chiTietHopDong` với fragment nhỏ (không có query tóm tắt riêng). Ở 3B chưa có mục In / Phụ lục (3C/3D).

### 3.3 Trang lập / sửa HĐ

```
← Hợp đồng   Lập hợp đồng lao động                                  
┌───────────────────────────────────────────────┐ ┌ Trước khi lưu ───────────┐
│ 1 Người lao động  [Nguyễn Thị Lan ▾] NV00231  │ │ ✓ Thời hạn hợp lệ (12th) │
│   HĐ hiện hành: HD-2025-00090 thử việc        │ │ ✓ Lương BH ≥ tối thiểu   │
│ 2 Loại & thời hạn                             │ │   vùng I (4.960.000)     │
│   (●) XĐTH ( ) KXĐTH ( ) Thử việc ( ) Thời vụ │ │ ⚠ XĐTH lần 2/2 – lần sau │
│   Ký dự kiến [..] Hiệu lực [..] Hết hạn [..]  │ │   phải KXĐTH             │
│ 3 Công việc  Bộ phận [..] Chức danh [..]      │ │ ── Lương thỏa thuận ──   │
│   Địa điểm [..]  Thời giờ làm việc [..]       │ │ 10.000.000 + 2.500.000   │
│ 4 Lương  Hình thức [Tháng ▾]                  │ │ = 12.500.000 (HQ ×1.0)   │
│   Lương cơ bản [..]  Lương hiệu quả [..]      │ │ + phụ cấp 1.430.000      │
│   Lương thỏa thuận 12.500.000 (chỉ đọc)       │ │ = 13.930.000 / tháng     │
│   Lương đóng BH [..] (mặc định = lương CB)    │ │                          │
│ 5 Phụ cấp  [+ Thêm]  Ăn ca 730.000 ✕ …        │ │ [Lưu nháp] [Lưu & trình] │
│ 6 Ghi chú                                     │ └──────────────────────────┘
└───────────────────────────────────────────────┘
```
- Mở từ "Tái ký" ⇒ điền sẵn theo `goiYHopDong` (lương CB, HQ, BH, phụ cấp `*GoiY`); loại bị khóa hiển thị lý do (W6001).
- Lương hiệu quả: chú thích "mức chuẩn ứng với hệ số hiệu quả 1.0; thực nhận theo hệ số tháng". HĐ thử việc thêm ô **Lương thỏa thuận chính thức dự kiến**; khung phải kiểm (CB + HQ) ≥ 85% ô này.
- Khi lưu, `canhBao` (vd W6002) hiển thị InfoBar cảnh báo trên trang chi tiết / toast cảnh báo – HĐ vẫn được lưu.
- Khung phải cập nhật khi đổi trường (kiểm tra phía FE cho BR-31…36 bằng dữ liệu `goiYHopDong`; BE kiểm lại).
- Màn hình hẹp (< 1024px) khung "Trước khi lưu" chuyển xuống cuối, thanh lệnh dính đáy.

### 3.4 Chi tiết HĐ

```
← Hợp đồng   HD-2026-00121 ● Chờ ký        [In trình ký] [Xác nhận đã ký] [⋯ Thu hồi · Hủy]
Tiến trình:  Lập ──✓── Duyệt (GM, 18/12) ──✓── In lần 2 ──●── Ký ──○── Hiệu lực
┌ Thông tin │ Lương & phụ lục │ Bản in │ Lịch sử ┐
Tab "Lương & phụ lục": dòng thời gian ngang theo ngày hiệu lực
   01/01/27 HĐ 12,5tr ─── 01/07/27 PL-01 13tr ●(chờ ký) ─── 31/12/27
   bảng phụ cấp theo đoạn · [+ Lập phụ lục → trang]
Tab "Bản in": lần in, mẫu (phiên bản), người ký, mã tra cứu, người in, ✓ đã ký, [Tải]
*v0.9:* tab "Lương & phụ lục" = `DongThoiGianLuong` từ `luongApDungTheoKhoang` (đoạn đã gộp, nguồn HĐ / số phụ lục, CB · HQ · thỏa thuận · BH, phụ cấp tiền hoặc %) + danh sách phụ lục mọi trạng thái; nút "Lập phụ lục" chỉ khi HĐ `HieuLuc`/`DaKy` và không phải thử việc; ẩn toàn tab lương khi `anLuong`.
Tab "Lịch sử": timeline xử lý (dùng lại khuôn TimelineXuLy M2)
```
Thanh hành động render từ `hanhDongDuocPhep`; hành động mở dialog: Trình duyệt, Duyệt, Trả lại, Thu hồi, Hủy, Kích hoạt; hành động mở trang: Sửa, In, Xác nhận ký, Chấm dứt, Tái ký, Lập phụ lục.

*v0.10 (thực tế triển khai 3D, đã duyệt):* chi tiết HĐ **không chia tab** – bố cục hai cột giữ như 3B/3C: cột trái thông tin HĐ + `DongThoiGianLuong` (12 tháng gần nhất, chỉ khi xem được lương và HĐ `HieuLuc` / `HetHan` / `ChamDut`); cột phải khung **Phụ lục** (`DanhSachPhuLuc`, nút "Lập phụ lục" khi có `HOP_DONG.QUAN_LY` và HĐ `HieuLuc` / `DaKy`, không cho thử việc), Bản in, Lịch sử. HĐ `ChamDut` có InfoBar "Đã chấm dứt từ {ngày}" + loại lý do + liên kết QĐ thôi việc (nếu có). Nút "Chấm dứt" hiện khi `hanhDongDuocPhep` có `CHAM_DUT`. Hồ sơ NV **không** thêm tab "Lương & phụ lục".

### 3.5 Trang in trình ký (bước chính của yêu cầu mới)

```
← HD-2026-00121   In trình ký hợp đồng
┌ 1 Mẫu văn bản ───────────────────────────┐ ┌ Kiểm tra dữ liệu ─────────────┐
│ (●) HĐ xác định thời hạn – chuẩn v3 ★     │ │ ✓ 24/24 trường có dữ liệu      │
│ ( ) HĐ XĐTH – song ngữ v1                 │ │ hoặc                           │
├ 2 Người ký đại diện ──────────────────────┤ │ ✕ Thiếu: Số CCCD, Nơi cấp      │
│ (●) Phạm Quốc Huy – Tổng Giám đốc ★       │ │   [Bổ sung hồ sơ NV →]         │
│ ( ) Lê Thu Hà – Phó TGĐ (UQ 12/2026/UQ)   │ ├ Lần in trước ─────────────────┤
├ 3 Định dạng  (●) Word .docx ( ) PDF       │ │ #1 18/12 – v3 – mã K7Q2-M9XA   │
│   PDF chưa cấu hình trên máy chủ (W6006)  │ │   [Tải lại]                    │
└───────────────────────────────────────────┘ └───────────────────────────────┘
                                   [Xem trước] [In trình ký]
```
- "In trình ký" ⇒ gọi mutation, tự tải tệp bằng `maTaiTep`; toast N6007 có mã tra cứu; gợi ý bước kế "Xác nhận đã ký".
- Trường thiếu ⇒ nút In bị khóa, liên kết tới trang sửa hồ sơ NV (mở tab mới để không mất ngữ cảnh).
- Phụ lục dùng cùng trang (component `TrangInVanBan` nhận `loaiDoiTuong`).

### 3.6 Trang xác nhận đã ký
Bước 1 chọn lần in đã ký (mặc định mới nhất còn hiệu lực) · Bước 2 ngày ký thực tế · Bước 3 `WinFileUpload` bản scan (pdf/jpg/png) có xem trước trang đầu · InfoBar: "HĐ có hiệu lực từ 01/01/2027 – sẽ tự kích hoạt vào ngày đó" hoặc "sẽ có hiệu lực ngay" · [Xác nhận đã ký] ⇒ dialog Q6004. *(3C bản cơ bản 2026-12-23: bỏ Bước 3 bản scan – làm dạng dialog trên trang chi tiết HĐ; scan tạm hoãn)*

### 3.7 Mẫu văn bản
*(3C bản cơ bản: triển khai là tab "Mẫu văn bản" trong màn Cấu hình hợp đồng; chưa có "Xem trước với hợp đồng…")*

```
Mẫu văn bản                                      [Tải mẫu khởi đầu] [+ Tải mẫu mới]
Hợp đồng ▸ Thử việc (1) · XĐTH (2) · KXĐTH (1) · Thời vụ (0 ⚠)   Phụ lục (1)
 Tên                         Áp dụng   Phiên bản  Mặc định  Đã in   Trạng thái
 HĐ XĐTH – chuẩn             XĐTH      v3         ★         42      ● Hoạt động
```
- Bấm dòng ⇒ drawer tóm tắt (phiên bản, trường, số lần in) + "Mở chi tiết".
- **Chi tiết mẫu** (trang): bên trái danh sách phiên bản + tải lên phiên bản mới (trang con); bên phải **bảng trường trộn** theo nhóm (§7 API) có nút sao chép, trường mẫu đang dùng đánh dấu ✓, trường lạ đánh dấu ⚠; khu "Xem trước với hợp đồng…" (`WinComboBox` tìm HĐ) ⇒ tải bản xem trước. *(3C bản cơ bản: chưa có khu xem trước – NK-M3)*
- Loại HĐ chưa có mẫu ⇒ cảnh báo trên danh sách và ở trang in (`W6004`).

### 3.8 Cấu hình
Tab Người ký (danh sách + ★ mặc định; đặt mặc định bằng dialog Q6009), Loại phụ cấp, Thông tin đơn vị (xem; "Sửa" ⇒ trang), Lương tối thiểu vùng (bảng theo vùng & ngày hiệu lực; vùng của KS được tô).

### 3.9 Hợp đồng của tôi / tab hồ sơ NV
- **HĐ của tôi**: thẻ HĐ hiện hành (loại, thời hạn, còn N ngày, lương thỏa thuận = CB + HQ), danh sách phụ lục, HĐ trước; nút tải bản đã ký. Không hiện HĐ `NHAP/CHO_DUYET/DA_HUY`.
- **Tab hồ sơ NV**: bảng HĐ của NV + nút "Lập HĐ" / "Tái ký" (điều hướng trang, mang `nhanVienId`).

### 3.10 Dashboard
`KhoiCanhBaoHopDong` hiện thêm 3 loại HĐ (đã có khung); bấm mục ⇒ drawer tóm tắt HĐ. `KhoiHangChoDuyet` thêm 2 loại (HĐ, phụ lục) cho GM ⇒ điều hướng chi tiết. Sửa nhãn đang gắn cứng tiếng Việt trong `KhoiCanhBaoHopDong.vue` sang i18n (NK-M3-01).

*v0.11 (3E – duyệt Q-3E-08…14):* nhãn loại: *HĐ sắp hết hạn*, *HĐ quá hạn*, *Thử việc sắp kết thúc*, *Chứng chỉ*; mức độ *Sắp hết hạn* (cam) / *Đã hết hạn* (đỏ); phụ đề "còn N ngày" / "quá N ngày" (quá > 30 ngày ⇒ chữ đỏ đậm). Mục có `hopDongId` bấm ⇒ drawer tóm tắt HĐ (§3.2); người có `HOP_DONG.QUAN_LY` thấy nút **Lập HĐ** (route lập HĐ mang `nhanVienId` + `hopDongTruocId`). Cuối khối: liên kết **Xem tất cả** ⇒ danh sách HĐ tab Sắp hết hạn. Mọi nhãn qua i18n (khóa `dashboard.canhBao.*`, vi / en / fr) – đóng NK-M3-01. Không có mã thông báo N/Q/E/W mới.

### 3.11 Phụ lục, chấm dứt, quyết định *(v0.9 – đợt 3D)*
- **Lập / sửa phụ lục** (trang riêng, khuôn `FormHopDongView`): ngày ký, ngày hiệu lực → bảng hai cột "Đang áp dụng" (`luongApDungTheoNgay(nv, ngày hiệu lực − 1)`, chỉ đọc) → "Mới" (`WinNumberBox` CB, HQ, BH; lương thỏa thuận mới chỉ đọc); bảng phụ cấp dùng lại component phụ cấp 3B+ thêm cột mức đang áp dụng; nội dung khác (`WinTextArea`). **Không** có ô chức danh. Đổi ngày hiệu lực ⇒ tải lại cột "Đang áp dụng". Lỗi E6019 / E6020 gắn ô ngày hiệu lực; E6021, E6040 ở `WinInfoBar`.
- **Chi tiết phụ lục**: tiêu đề `HD-…/PL-02` + badge, tiến trình, thanh hành động dùng lại `ThanhHanhDongHopDong` (biến thể phụ lục); phụ lục từ QĐ hiện liên kết "Theo QĐ {số}", không có Sửa / Thu hồi. Tab Thông tin (cũ → mới), Bản in, Lịch sử.
- **Chấm dứt HĐ** (trang riêng): ngày chấm dứt (`WinDatePicker`), loại lý do (`WinComboBox` chỉ `Chuyển chính thức`, `Khác`), diễn giải (bắt buộc với Khác), InfoBar "Nghỉ việc phải lập quyết định thôi việc" + liên kết sang form QĐ; dialog xác nhận cuối Q6006.
- **Form QĐ (M2)**: bỏ `THAY_DOI_LUONG` khỏi `LOAI_CHUA_HO_TRO`; khối "Lương & phụ cấp mới" cho Thay đổi lương / Bổ nhiệm / Miễn nhiệm / Điều chuyển (cùng bố cục cột cũ → mới); khối ẩn khi người dùng không có `HOP_DONG.XEM_LUONG`. Chi tiết QĐ hiện liên kết phụ lục sinh ra.
- **Tiếp nhận**: kết quả tiếp nhận có liên kết "Hợp đồng nháp {so}" mở trang sửa HĐ.
- *v0.10 (thực tế triển khai):* thanh hành động phụ lục là component riêng `ThanhHanhDongPhuLuc` (không biến thể của `ThanhHanhDongHopDong`); chi tiết phụ lục không chia tab (bảng điều chỉnh cũ → mới + nội dung, cột phải Bản in + Lịch sử); phụ lục từ QĐ có nút **In trình ký** như phụ lục tay (phải in trước khi xác nhận ký); hộp thoại duyệt **Q6019**, thu hồi **Q6020**. Ngày chấm dứt giới hạn trong thời hạn HĐ. Khối lương trên form QĐ hiện gợi ý "Hiện tại" theo lương áp dụng tại ngày hiệu lực − 1. Danh sách mẫu văn bản (tab Cấu hình) hiện cả mẫu HĐ và mẫu phụ lục; tải mẫu khởi đầu phụ lục.

## 4. Badge trạng thái

| Trạng thái | Nền / chữ | Ghi chú |
|---|---|---|
| Nháp | `#F3F3F3` / `#5C5C5C` | có lý do trả lại ⇒ thêm icon ↩ |
| Chờ duyệt | `#E5F1FB` / `#0067C0` | |
| Chờ ký | `#FFF4CE` / `#9D5D00` | |
| Đã ký (chờ hiệu lực) | `#E8E4F6` / `#5B3FA8` | |
| Hiệu lực | `#DFF6DD` / `#107C10` | còn ≤ ngưỡng ⇒ phụ "còn N ngày" cam |
| Hết hạn | `#FDE7E9` / `#A4262C` | |
| Chấm dứt | `#EDEBE9` / `#3B3A39` | |
| Đã hủy | `#F3F3F3` / `#8A8886`, chữ gạch | |

Màu do nhãn + chữ đi kèm, không chỉ màu (a11y).

## 5. Thành phần FE

| Nhóm | Thành phần / composable |
|---|---|
| graphql | `graphql/hopDong.ts`, `phuLucHopDong.ts`, `mauVanBan.ts`, `cauHinhHopDong.ts` |
| composables | `useHopDong` (danh sách, đếm tab), `useChiTietHopDong`, `useFormHopDong` (theo khuôn `useFormHoSo` – dirty, leave guard, kiểm tra BR phía FE), `useQuyTrinhHopDong` (mutation trạng thái), `useInVanBan` (thông tin in, in, tải theo mã), `useMauVanBan`, `useLuongApDung` |
| utils | `utils/hopDong.ts` (nhãn, màu, `hanhDong → loại UI`), `formHopDong.ts` (kiểm tra BR thuần – có unit test), `soTienBangChu` **không** ở FE (BE sinh) |
| components/hop-dong | `BangHopDong`, `TomTatHopDongDrawer`, `TienTrinhHopDong` (5 nút như `HanhTrinhUngVien`), `ThanhHanhDongHopDong`, `form-hop-dong/{MucNguoiLaoDong, MucLoaiThoiHan, MucCongViec, MucLuong, MucPhuCap, KhungTruocKhiLuu}`, `DongThoiGianLuong`, `BangLichSuIn`, `TrangInVanBan` (dùng chung HĐ/PL), `BuocXacNhanKy`, `BangTruongTron`, `DialogLyDo` (dùng lại `DialogYKien` M2 nếu phù hợp) |
| views/hop-dong | `HopDongView`, `FormHopDongView`, `ChiTietHopDongView`, `InHopDongView`, `XacNhanKyView`, `ChamDutHopDongView`, `FormPhuLucView`, `ChiTietPhuLucView`, `MauVanBanView`, `FormMauVanBanView`, `ChiTietMauVanBanView`, `CauHinhHopDongView`, `FormNguoiKyView`, `FormLoaiPhuCapView`, `FormThongTinDonViView`; `ca-nhan/HopDongCuaToiView` |
| i18n | `locales/{vi,en,fr}/hopDong.ts` + `thongBao` dải 6xxx |

Mọi file ≤ 300 dòng; view chỉ ghép component + composable.

## 6. i18n & mã thông báo

Mã lỗi E6001–E6030: [04 §9](04-thiet-ke-api.md#9-bảng-mã-lỗi). Bổ sung:

| Mã | Nội dung (vi) |
|---|---|
| N6001 | Đã lưu hợp đồng nháp {so}. |
| N6002 | Đã trình duyệt hợp đồng {so}. |
| N6003 | Đã duyệt hợp đồng {so}. Hợp đồng chuyển sang chờ ký. |
| N6004 | Đã trả lại hợp đồng {so}. |
| N6005 | Đã thu hồi hợp đồng {so} về nháp. Các bản in trước không còn hiệu lực. *(3B chưa có bản in – câu sau vẫn đúng nghĩa, giữ nguyên)* |
| N6006 | Đã hủy hợp đồng {so}. |
| N6007 | Đã in trình ký lần {lan} – mã tra cứu {ma}. |
| N6008 | Đã xác nhận ký. Hợp đồng có hiệu lực từ {ngay}. |
| N6009 | Đã xác nhận ký. Hợp đồng sẽ tự có hiệu lực vào {ngay}. |
| N6010 | Đã chấm dứt hợp đồng {so}. |
| N6011 | Đã lưu phụ lục {so}. |
| N6012 | Đã tải lên mẫu {ten} phiên bản {pb}. |
| N6013 | Đã đặt mẫu mặc định. |
| N6014 | Đã lưu người ký đại diện. |
| N6015 | Đã lưu loại phụ cấp. |
| N6016 | Đã lưu thông tin đơn vị. |
| N6017 | Đã sao chép trường {truong}. |
| N6018 | Đã lưu mức lương tối thiểu vùng. *(bổ sung 3A)* |
| N6019 | Đã đặt {ten} làm người ký mặc định. *(bổ sung 3A)* |
| N6020 | Đã cập nhật trạng thái {ten}. *(bổ sung 3A – ngừng / kích hoạt người ký, loại phụ cấp)* |
| Q6001 | Trình hợp đồng {so} cho Tổng Giám đốc duyệt? |
| Q6002 | Duyệt hợp đồng {so}? Sau khi duyệt, nội dung không sửa được. |
| Q6003 | Thu hồi hợp đồng về nháp? Các bản đã in sẽ không còn hiệu lực. |
| Q6004 | Xác nhận hợp đồng {so} đã được hai bên ký ngày {ngay}? *(3C bản cơ bản: bỏ vế bản scan – scan tạm hoãn)* |
| Q6005 | Hủy hợp đồng {so}? Thao tác không hoàn tác. |
| Q6006 | Chấm dứt hợp đồng {so} từ ngày {ngay}? |
| Q6007 | Xóa hợp đồng nháp {so}? |
| Q6008 | Ngừng sử dụng mẫu {ten}? |
| Q6009 | Đặt {ten} làm người ký mặc định? |
| Q6010 | Bạn có thay đổi chưa lưu. Rời trang? – **3A dùng lại Q5007** của M2, không cấp mã mới |
| Q6011 | Ngừng loại phụ cấp {ten}? Hợp đồng mới sẽ không chọn được loại này. *(bổ sung 3A)* |
| Q6012 | Ngừng người ký {ten}? Bản in đã có không bị ảnh hưởng. *(bổ sung 3A)* |
| E6031–E6032 | Xem [04 §9](04-thiet-ke-api.md#9-bảng-mã-lỗi) *(bổ sung 3A)* |
| E6033 | Giá trị phải lớn hơn 0. *(kiểm tra phía client, 3A)* |
| E6034 | Email không đúng định dạng. *(kiểm tra phía client, 3A)* |
| E6035 | Nhân viên đã thử việc chức danh này – không lập hợp đồng thử việc lần hai. *(bổ sung 3B – BR-31, BE `DA_THU_VIEC_CHUC_DANH`)* |
| N6021 | Đã xóa hợp đồng nháp {so}. *(bổ sung 3B)* |
| E2008 | Dùng lại mã M2 cho `NHAN_VIEN_DA_NGHI_VIEC` (E6002 bỏ trống). *(3B)* |
| W6001 | Nhân viên đã ký {n} hợp đồng xác định thời hạn liên tiếp – lần này phải là hợp đồng không xác định thời hạn. |
| W6002 | Lương đóng BH lớn hơn lương cơ bản cộng phụ cấp tính BH. *(BE `LUONG_DONG_BH_VUOT_LUONG_CO_BAN`, trả trong `canhBao`)* |
| W6003 | Mẫu có trường không nhận diện: {ds}. Các trường này sẽ được giữ nguyên khi in. |
| W6004 | Chưa có mẫu văn bản cho loại {loai}. |
| W6005 | Hợp đồng sẽ hết hạn sau {n} ngày. |
| W6006 | Máy chủ chưa cấu hình xuất PDF – chỉ tải được Word. |
| W6007 | Thử việc của {ten} kết thúc sau {n} ngày – cần đánh giá và lập hợp đồng chính thức. |
| W6010 | Ngày ký thực tế sau ngày hiệu lực của hợp đồng. *(bổ sung 3C)* |
| W6011 | Đã xác nhận ký nhưng chưa kích hoạt được: {lyDo} Hợp đồng giữ trạng thái "Đã ký". *(bổ sung 3C – FE, Q-3C-07)* |
| E6039 | Không có bản in trình ký còn hiệu lực của hợp đồng này. *(bổ sung 3C)* |
| N6022 | Hợp đồng {so} đã có hiệu lực. *(bổ sung 3C – kích hoạt thủ công)* |
| N6023 | Đã xóa mẫu {ten}. *(bổ sung 3C)* |
| Q6013 | Kích hoạt hợp đồng {so} có hiệu lực từ {ngay}? Hợp đồng đang hiệu lực trước đó (nếu có) sẽ kết thúc. *(bổ sung 3C)* |
| Q6014 | Xóa mẫu {ten}? *(bổ sung 3C)* |
| E6040 | Hợp đồng thử việc không lập phụ lục – thu hồi hợp đồng (nếu chưa ký) hoặc lập hợp đồng mới. *(bổ sung 3D)* |
| E6041 | Hợp đồng chưa / không còn hiệu lực – chưa kích hoạt được phụ lục. *(bổ sung 3D)* |
| N6024 | Đã trình duyệt phụ lục {so}. *(dự kiến 3D)* |
| N6025 | Đã duyệt phụ lục {so}. Phụ lục chuyển sang chờ ký. *(dự kiến 3D)* |
| N6026 | Đã trả lại phụ lục {so}. *(dự kiến 3D)* |
| N6027 | Đã thu hồi phụ lục {so} về nháp. Các bản in trước không còn hiệu lực. *(dự kiến 3D)* |
| N6028 | Đã hủy phụ lục {so}. *(dự kiến 3D)* |
| N6029 | Phụ lục {so} đã có hiệu lực. *(dự kiến 3D)* |
| N6030 | Đã xóa phụ lục nháp {so}. *(dự kiến 3D)* |
| Q6015 | Trình phụ lục {so} cho Tổng Giám đốc duyệt? *(dự kiến 3D)* |
| Q6016 | Hủy phụ lục {so}? Thao tác không hoàn tác. *(dự kiến 3D)* |
| Q6017 | Xóa phụ lục nháp {so}? *(dự kiến 3D)* |
| Q6018 | Kích hoạt phụ lục {so} có hiệu lực từ {ngay}? *(dự kiến 3D)* |
| Q6019 | Duyệt phụ lục {so}? Sau khi duyệt, nội dung không sửa được. *(v0.10 – bổ sung khi triển khai 3D, đã duyệt)* |
| Q6020 | Thu hồi phụ lục {so} về nháp? Các bản đã in sẽ không còn hiệu lực. *(v0.10 – bổ sung khi triển khai 3D, đã duyệt)* |

## 7. Trạng thái rỗng / lỗi / tải
- Danh sách trống: `WinEmptyState` "Chưa có hợp đồng nào" + nút "Lập hợp đồng" (nếu có quyền).
- Chưa có mẫu: hướng dẫn 3 bước (Tải mẫu khởi đầu → Sửa trong Word → Tải lên).
- Tải dữ liệu: `WinSkeleton` theo khung trang; lỗi mạng: `WinInfoBar` đỏ + "Thử lại".

## 8. Khả năng tiếp cận & đáp ứng
Tiến trình HĐ có `aria-label` từng bước; focus về tiêu đề trang khi điều hướng form; phím Esc đóng drawer; bảng ≥ 768px, dưới đó chuyển thẻ; tôn trọng `prefers-reduced-motion` cho thanh tiến trình.
