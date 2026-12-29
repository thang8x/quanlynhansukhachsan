# 05 – Thiết kế giao diện – Module 6: Tính lương

> Căn cứ: [01](01-dac-ta-yeu-cau.md), [04](04-thiet-ke-api.md); skill `win11-fluent-ui`; `frontend/.claude/rules/*`.
> Khuôn: giữ cấu trúc AppLayout / sidebar / trang hiện có (giống M5); dùng bộ `Win*`; không thêm thư viện UI.
> Trạng thái: **Đã duyệt G3** (2026-12-28) + CR-M6-01.

## 1. Quy tắc tương tác chung
- Bảng là trung tâm; cột tiền canh phải, `tabular-nums`, hiển thị qua `dinhDangTien`.
- Mọi thao tác ghi gắn `rowVersion`; lỗi `DU_LIEU_DA_THAY_DOI` ⇒ thông báo + tải lại.
- Trạng thái bảng lương luôn hiện ở đầu trang (badge + thanh hành động chỉ gồm `hanhDongDuocPhep` do backend trả).
- Thao tác không thể hoàn tác (tính lại, khóa) dùng `WinDialog` xác nhận (Q9001, Q9002).
- Số tiền lương **không** hiển thị ở Dashboard / thông báo; chỉ trong trang M6 cho người có quyền.

## 2. Sitemap & route

| Route | Name | Quyền (registry `menu.ts`) | Trang |
|---|---|---|---|
| `/luong/bang-luong` | `luong.bang-luong` | `BANG_LUONG.XEM` (đổi `sapCo` → sẵn sàng) | Danh sách kỳ + bảng lương kỳ chọn |
| `/luong/bang-luong/:kyLuongId` | `luong.bang-luong.ky` | `BANG_LUONG.XEM` | Không gian làm việc của kỳ (tab) |
| `/luong/bao-cao` | `luong.bao-cao` | `BANG_LUONG.XEM` | Báo cáo quỹ lương |
| `/luong/cau-hinh` | `luong.cau-hinh` | `CAU_HINH.SUA_LUONG` hoặc `BANG_LUONG.XEM` (chỉ xem) | 3 tab: Khoản lương / Biểu thuế / Tham số |
| `/ca-nhan/phieu-luong` | `ca-nhan.phieu-luong` | `PHIEU_LUONG.XEM` (canNhanVien) | Phiếu lương của tôi |
| `/luong/phieu-luong/:id` | `luong.phieu-luong` | `PHIEU_LUONG.XEM` | Xem một phiếu (cũng mở từ chi tiết dòng) |

Menu nhóm "Lương & phúc lợi": thêm mục `luong.bao-cao`, `luong.cau-hinh` vào registry (tuKhoa: `bang luong`, `phieu luong`, `bieu thue`, `service charge`).

## 3. Wireframe

### 3.1 Danh sách kỳ – `/luong/bang-luong`
```
Bảng lương                                        [Năm ▾ 2026]
┌──────────────────────────────────────────────────────────────┐
│ Kỳ      │ Công      │ Bảng lương      │ Số NV │ Thực lĩnh    │
│ 12/2026 │ Đã chốt   │ ● Nháp (cần TL) │  487  │ 4.215.300.000│ ›
│ 11/2026 │ Đã khóa   │ ● Đã khóa       │  482  │ 4.180.000.000│ ›
│ 10/2026 │ Mở        │ — chưa tính     │   —   │       —      │
└──────────────────────────────────────────────────────────────┘
```

### 3.2 Không gian kỳ – `/luong/bang-luong/:kyLuongId`
```
← Bảng lương  Kỳ 12/2026  [● Nháp] [⚠ Cần tính lại]
Thanh hành động: [Tính lương] [Trình duyệt] [Xuất Excel] [Lịch sử]   (theo hanhDongDuocPhep)
WinInfoBar: lý do trả lại / cảnh báo cấp bảng / "cần tính lại"
Thẻ tổng: Số NV · Tổng thu nhập · BH NLĐ · Thuế TNCN · Thực lĩnh
Tabs: [Bảng lương] [Biến động] [Quỹ SVC & hệ số HQ] [Tổng bộ phận]

Tab Bảng lương:
[Bộ phận ▾] [Tìm NV…] [☐ Chỉ dòng cảnh báo]
│ Mã │ Họ tên │ BP │ Công HL │ Lương TG │ OT │ PC │ SVC │ Tổng TN │ BH │ Thuế │ Thực lĩnh │ ⚠ │
  click dòng ⇒ WinDrawer "Chi tiết lương" (rộng)
```

### 3.3 Drawer chi tiết dòng
- Đầu: NV, HĐ, hình thức trả lương, cảnh báo (`WinInfoBar` theo mức).
- Nhóm "Công": bảng `CongTomTat`; nhóm "Đoạn lương" (khi > 1).
- Nhóm "Thu nhập" / "Khấu trừ": bảng `Khoản | SL | Đơn giá | Hệ số | Số tiền | Ghi chú`.
- Nhóm "Thuế": TNCT, miễn thuế, giảm trừ (bản thân, NPT × n), TNTT, thuế.
- Chân: Thực lĩnh (nổi bật); nếu `CHI_RIENG`: tách 2 dòng "Chuyển khoản lương" / "Chuyển khoản SVC"; liên kết "Xem phiếu lương".
- Mục gập "Tham số áp dụng" (từ snapshot).

### 3.4 Tab Biến động
- Thanh công cụ: [Thêm] [Import Excel] [Tải mẫu]; lọc Bộ phận / Khoản / Nguồn; tìm NV.
- Lưới cursor paging 50; chân lưới: tổng theo khoản (chip).
- Form `WinDrawer`: NV (autocomplete), Khoản (`WinComboBox` chỉ khoản nhập tay), Số tiền (`WinNumberBox` ₫), Kỳ gốc (hiện khi khoản truy thu/lĩnh), Ghi chú.
- Import: `WinModal` 2 bước – chọn tệp ⇒ **Kiểm tra** (bảng lỗi / cảnh báo theo dòng) ⇒ **Ghi** (chỉ bật khi 0 lỗi).
- Khóa toàn bộ khi bảng ≥ Chờ duyệt (`WinInfoBar` giải thích).

### 3.5 Tab Quỹ SVC & hệ số HQ
- Nhãn "Hình thức chi SVC: Gộp kỳ lương / Chi riêng" (theo tham số ngày cuối kỳ, liên kết trang Tham số).
- Ô quỹ SVC (`WinNumberBox` ₫) + nút Lưu; dòng tóm tắt "Phân bổ cho N NV, tổng điểm X" sau khi tính.
- Lưới hệ số: NV, lương HQ, hệ số (`WinNumberBox decimals=2`, bước 0,05), ghi chú; ô đã sửa tô nhấn; hỗ trợ dán cột từ Excel; [Lưu thay đổi] gửi theo lô ≤ 500.

### 3.5a Xuất file chi trả
`WinModal`: kỳ `GOP_KY_LUONG` ⇒ xuất ngay 1 file; kỳ `CHI_RIENG` ⇒ chọn [Lương] / [SVC] (`WinComboBox`), hiện số dòng và tổng tiền dự kiến của từng loại.

### 3.6 Cấu hình – `/luong/cau-hinh`
- Tab Khoản lương: bảng (mã, tên, loại, chịu thuế, tính BH, hệ thống 🔒, trạng thái) + drawer thêm/sửa.
- Tab Biểu thuế: chọn phiên bản theo ngày hiệu lực; bảng bậc; [Tạo phiên bản mới] mở drawer lưới bậc (thêm/xóa dòng, kiểm liên tục phía client).
- Tab Tham số: bảng `Tên | Giá trị hiện hành | Hiệu lực từ` ; drawer "Thêm giá trị mới" (ngày 01, control theo `kieu`), lịch sử giá trị.
- Người chỉ có `BANG_LUONG.XEM`: chế độ chỉ đọc.

### 3.7 Báo cáo – `/luong/bao-cao`
- Bộ lọc một hàng: Từ kỳ / Đến kỳ / Nhóm theo / (Kế toán) ☐ gồm bảng Nháp; [Xem] [Xuất Excel].
- Bảng kết quả + dòng tổng; biểu đồ cột (thực lĩnh theo kỳ hoặc bộ phận) – tuân skill `dataviz`, có tooltip, một trục.

### 3.8 Phiếu lương của tôi – `/ca-nhan/phieu-luong`
```
Phiếu lương của tôi                          [Năm ▾]
┌ 12/2026 ┐┌ 11/2026 ┐┌ 10/2026 ┐ …  (thẻ: tháng, thực lĩnh)
Chi tiết phiếu (bên phải / dưới trên mobile):
  Thông tin NV · Công · Thu nhập · Khấu trừ · Thực lĩnh (kỳ CHI_RIENG: + Lương / SVC chi riêng) · TK ****1234
  [Tải PDF]  (ẩn khi duongDanPdf = null)
```
- Thực lĩnh mặc định **che** (••••) với nút hiện/ẩn (tránh lộ khi chia sẻ màn hình).
- Phiếu Nháp (chỉ người xem toàn bộ thấy) có badge "Nháp".

### 3.9 Dashboard
Hàng chờ có sẵn: thêm loại `BANG_LUONG` – "Bảng lương 12/2026 chờ duyệt / chờ khóa / bị trả lại" → liên kết trang kỳ. `trangThai` hiển thị qua i18n (không dùng chuỗi tiếng Việt từ backend).

## 4. Badge trạng thái
| Trạng thái | Nền / chữ |
|---|---|
| Nháp | `#F3F3F3` / `#5C5C5C` |
| Cần tính lại | `#FFF4CE` / `#9D5D00` |
| Chờ GM duyệt | `#E0EFFF` / `#0067C0` |
| Đã duyệt | `#DFF6DD` / `#107C10` |
| Đã khóa | `#E8E3F4` / `#5C2E91` + biểu tượng khóa |
| CHAN / CANH_BAO | `#FDE7E9` / `#C42B1C` · `#FFF4CE` / `#9D5D00` – luôn kèm icon + nhãn |

## 5. Thành phần FE

| Loại | Tên |
|---|---|
| GraphQL | `src/graphql/luong.ts` (fragment `KhoanLuongFields`, `DongBangLuongFields`, `ChiTietBangLuongFields`, `PhieuLuongFields`) |
| Composable | `useCauHinhLuong`, `useBienDongLuong`, `useImportBienDongLuong`, `useBangLuong`, `useDuyetBangLuong`, `usePhieuLuong`, `useBaoCaoLuong` |
| Utils (có unit test) | `formKhoanLuong.ts`, `formBieuThue.ts` (kiểm liên tục), `formBienDongLuong.ts`, `formHeSoHieuQua.ts` (dán Excel), `hienThiLuong.ts` (che số TK, nhóm khoản) |
| View | `views/luong/DanhSachKyLuong.vue`, `KyLuongView.vue`, `CauHinhLuongView.vue`, `BaoCaoLuongView.vue`, `PhieuLuongView.vue`, `views/ca-nhan/PhieuLuongCuaToi.vue` |
| Component | `components/luong/` – `ThanhHanhDongBangLuong`, `LuoiBangLuong`, `DrawerChiTietLuong`, `BangKhoanLuong`, `LuoiBienDong`, `FormBienDong`, `ModalImportBienDong`, `LuoiHeSoHieuQua`, `TheTongLuong`, `BadgeTrangThaiBangLuong`, `NoiDungPhieuLuong` (dùng chung web) |
| Router | `router/routeLuong.ts` |

Mỗi file ≤ 300 dòng; không `any`.

## 6. i18n
- File mới `locales/{vi,en,fr}/luong.ts` (nhãn trang, cột, khoản hệ thống theo mã, cảnh báo, trạng thái, hành động).
- `thongBao.ts`: E9001–E9027, E9030–E9032, W9001, W9030–W9036, N9001–N9005, Q9001–Q9002 – đủ 3 ngôn ngữ.
- `maThongBao.ts`: ánh xạ các mã BE ở [04 §6](04-thiet-ke-api.md).
- Tên khoản: khoản hệ thống dịch theo mã (`luong.khoan.LUONG_TG`), khoản người dùng hiển thị `ten` từ DB.

## 7. Trạng thái màn hình
| Tình huống | Hiển thị |
|---|---|
| Đang tải | `WinSkeleton` lưới / thẻ |
| Kỳ chưa chốt công | `WinEmptyState` + liên kết bảng công M5; nút Tính bị khóa |
| Chưa tính | `WinEmptyState` "Chưa có bảng lương" + [Tính lương] (nếu có quyền) |
| Đang tính | nút Tính ở trạng thái bận + `WinSpinner`; chặn gửi lặp; W9001 ⇒ thông báo thử lại |
| Không có quyền | guard router; trong trang ẩn hành động |
| Lỗi | `WinInfoBar` lỗi + [Thử lại] |
| Phiếu rỗng (NV mới) | `WinEmptyState` "Chưa có phiếu lương" |

## 8. Khả năng truy cập
- Bảng có tiêu đề cột thật (`th scope`), drawer quản lý focus, phím Esc đóng.
- Trạng thái / cảnh báo không chỉ bằng màu (icon + chữ).
- Nút che / hiện thực lĩnh có `aria-pressed` và nhãn.
