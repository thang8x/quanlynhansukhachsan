# Phân tích API – Xác nhận đã ký, bản scan, kích hoạt, nhập HĐ đã ký (đợt 3C)

## 5.1 Thông tin tài liệu

| Thuộc tính | Giá trị |
|---|---|
| Module / chức năng | 3 – Hợp đồng lao động / Xác nhận đã ký + scan, thay scan, kích hoạt (thủ công + job), nhập HĐ đã ký |
| Mã tài liệu | AN-M3-3C-03 |
| Phiên bản / ngày | v0.1 – 2026-12-23 |
| Trạng thái | **Draft** – chờ review |
| Người lập | Claude Code |
| Phạm vi khảo sát | `develop` working tree 2026-12-23 |
| Liên quan | 01 FR-IN-05, 06, FR-HD-10…12, BR-34, BR-39, D2, D3 · 02 §2, §5, §6, §9, §13 · 03 §2, §3.1, §7 · 04 §1, §3, §6, §9 · 05 §3.4, §3.6, §3.9, §6 · 07 TC-IN-07, 08, E2E-33/37 · [in trình ký](in-trinh-ky-api-analysis.md) |

## 5.2 Tổng quan

- **Mục đích**: ghi nhận bản giấy đã được hai bên ký (bản scan, ngày ký thực tế, lần in đã ký) và đưa HĐ vào hiệu lực đúng ngày (BR-39: chỉ hiệu lực khi **có scan và đến ngày hiệu lực**).
- **Người dùng**: HR (`HOP_DONG.QUAN_LY`); hệ thống (job); NV tải bản scan HĐ của mình.
- **Kết quả kích hoạt** (FR-HD-11, phần 3C): HĐ → `HIEU_LUC`; HĐ hiệu lực cũ của NV → `CHAM_DUT` / `HET_HAN`; hồ sơ NV cập nhật chức danh / bộ phận / nhóm lao động + lịch sử công tác; NV `THU_VIEC → CHINH_THUC` khi HĐ không phải thử việc. **Không** sinh biến động BHXH ở 3C (06: "kích hoạt cơ bản, chưa BHXH" – 3E).
- **Hiện trạng**: *Đã xác minh* – chưa có cột scan / in trên `HopDong`, chưa có API, chưa có job HĐ. Máy trạng thái đã có `ChoKy→DaKy (XacNhanDaKy)`, `DaKy→HieuLuc (KichHoat)`, `HieuLuc→ChamDut`, `HieuLuc→HetHan`. Khuôn job: `Infrastructure/Jobs/ApDungQuyetDinhJob.cs`. Khuôn cập nhật NV + `LichSuCongTac`: `Application/Services/QuyetDinh/ApDungTheoLoai.cs`.

## 5.3 Quy trình

```mermaid
flowchart TD
    A[HR: /hop-dong/:id/xac-nhan-ky<br/>chọn lần in · ngày ký thực tế · scan] --> B[xacNhanDaKyHopDong]
    B --> C{CHO_KY · scan hợp lệ ·<br/>ngày ký ∈ ngày duyệt..hôm nay ·<br/>lần in thuộc HĐ, còn hiệu lực}
    C -- lỗi --> E[E6013 / E6014 / …]
    C -- ok --> D[GD1: TaiLieu scan · HĐ DA_KY,<br/>NgayKy = thực tế, NguoiKy, LichSuInDaKy · lịch sử]
    D --> F{NgayHieuLuc ≤ hôm nay?}
    F -- không --> G[Trả DA_KY · N6009 'tự hiệu lực ngày …']
    F -- có --> H[GD2: KichHoat]
    H -- lỗi --> I[Giữ DA_KY · canhBao mã lỗi kích hoạt]
    H -- ok --> J[HIEU_LUC · N6008]
    K[[Job 00:30 hằng ngày]] --> L[HĐ DA_KY, NgayHieuLuc ≤ hôm nay<br/>theo ngày tăng dần, mỗi HĐ một GD] --> H
    M[HR: kichHoatHopDong] --> H
```

**KichHoat (02 §6)** – một transaction:
1. HĐ X `DA_KY` và `NgayHieuLuc ≤ hôm nay` (ngày địa phương `Asia/Ho_Chi_Minh`) – khác ⇒ `CHUA_DEN_NGAY_HIEU_LUC` E6015.
2. NV có HĐ Y `HIEU_LUC`: Y = `X.HopDongTruoc` ⇒ Y `CHAM_DUT`, `NgayChamDut = X.NgayHieuLuc − 1`, lý do `ChuyenChinhThuc` (Y thử việc, X không) hoặc `ThayThe`; Y không liên quan nhưng `Y.NgayHetHan < X.NgayHieuLuc` ⇒ Y `HET_HAN`; còn lại ⇒ `HOP_DONG_HIEU_LUC_DA_TON_TAI` E6009.
3. X → `HIEU_LUC` (unique `UX_HopDong_MotHopDongHieuLuc` bảo vệ đồng thời – FR-HD-12).
4. NV: chức danh / bộ phận / nhóm lao động khác HĐ ⇒ cập nhật + 1 dòng `LichSuCongTac` (Q-KY-05); `TrangThai = ThuViec` và X không thử việc ⇒ `ChinhThuc`; NV `DaNghiViec` ⇒ `NHAN_VIEN_DA_NGHI_VIEC` (E2008).
5. `LichSuXuLyHopDong` cho X (`KichHoat`) và Y (`ChamDut`/`HetHan`); audit tự động.

## 5.4 Danh sách API

| Mã | Tên API | Loại | Mục đích | Quyền | Trạng thái | Vị trí dự kiến |
|---|---|---|---|---|---|---|
| API-KY-401 | `xacNhanDaKyHopDong` | Mutation | Xác nhận đã ký + scan (+ kích hoạt nếu đến ngày) | `HOP_DONG.QUAN_LY` | Planned | `Mutations/KyHopDongMutations.cs` → `KyHopDongService` |
| API-KY-402 | `thayBanScanHopDong` | Mutation | Thay scan, giữ bản cũ | `HOP_DONG.QUAN_LY` | Planned | như trên |
| API-KY-403 | `kichHoatHopDong` | Mutation | Kích hoạt thủ công `DA_KY` đã đến ngày | `HOP_DONG.QUAN_LY` | Planned | `KichHoatHopDongService` |
| API-KY-404 | `nhapHopDongDaKy` | Mutation | FR-HD-10 – HĐ ký ngoài hệ thống | `HOP_DONG.QUAN_LY` | Planned (B3B.4) | `HopDongService` + `KyHopDongService` |
| API-KY-405 | `HopDong.banScan` | Field | Thông tin bản scan hiện hành | `chiTietHopDong` + quyền tải (Q-3C-04) | Planned | `Types/HopDongType.cs` |
| API-KY-406 | `GET /tep/hop-dong-scan/{hopDongId}` | REST tệp | Tải bản scan hiện hành | `HOP_DONG.XEM_LUONG` (phạm vi) **hoặc** chính NV | Planned – thay cho "cơ chế `TaiLieu`" của 04 §6 (Q-3C-04) | `NguonTepScanHopDong : INguonTep` |
| JOB-KY-407 | `HopDongHangNgayJob` – bước kích hoạt | Job nền | Kích hoạt `DA_KY` đến ngày | hệ thống | Planned (Q-3C-06) | `Infrastructure/Jobs/` |
| API-NV-408′ | `taiLenTaiLieu`, `xoaTaiLieu`, danh sách tài liệu NV | Mutation/Field | **Sửa**: cấm loại `HopDongDaKy`/`PhuLucDaKy`; ẩn khỏi danh sách hoặc che tải | `NHAN_VIEN.SUA` | Existing – sửa | `TaiLieuService`, `NguonTepTaiLieu` |

## 5.5 Phân tích chi tiết

### API-KY-401 — `xacNhanDaKyHopDong`

| 7.x | Nội dung |
|---|---|
| 7.3 | Multipart; `xacNhanDaKyHopDong(input: { id, rowVersion, ngayKyThucTe, lichSuInId, tepScan })` → `{ ketQua: KetQuaXacNhanKy { hopDong: HopDong!, daKichHoat: Boolean!, canhBao: [String!]! }, loi }` |
| 7.4 Input | `id: Int!` · `rowVersion: String!` · `ngayKyThucTe: Date!` (`LocalDate`, ngày nghiệp vụ) · `lichSuInId: Int` (null ⇒ lần in mới nhất `ConHieuLuc`) · `tepScan: Upload` – **nullable ở schema**, thiếu ⇒ `THIEU_BAN_SCAN` E6013 trong `loi` (theo cách `lyDo` 3B; 04 ghi `Upload!`) |
| 7.7 Quy tắc | (1) `CHO_KY` – `NHAP`/`CHO_DUYET` ⇒ E6012; khác ⇒ `CHUYEN_TRANG_THAI_KHONG_HOP_LE` · (2) scan: đuôi `pdf, jpg, jpeg, png` (FR-IN-05 – chặt hơn `TEP_DUOI_CHO_PHEP` đang gồm docx, xlsx) ⇒ `TEP_SAI_DINH_DANG` E2101; dung lượng ⇒ `TEP_VUOT_DUNG_LUONG` E2102 · (3) `ngayKyThucTe ≤ hôm nay` và `≥ ngày địa phương của NgayDuyet` (UTC → `Asia/Ho_Chi_Minh`) ⇒ `NGAY_KY_KHONG_HOP_LE` E6014 · (4) `ngayKyThucTe > NgayHieuLuc`? – lập HĐ đang chặn `NgayKy > NgayHieuLuc` (*Đã xác minh* `KiemTraHopDong.cs:85`) nhưng thực tế có thể ký trễ ⇒ Q-KY-02 · (5) lần in thuộc HĐ và `ConHieuLuc` ⇒ khác: **chưa có mã** (đề xuất `BAN_IN_KHONG_HOP_LE`, E6039) · (6) HĐ chưa từng in ⇒ chặn (D3: phải in trình ký) – cùng mã (5) |
| 7.6 Flow | Quyền → tải HĐ, phạm vi, `KiemTra(rowVersion)` → kiểm (1)–(6) → `luuTru.LuuAsync("hop-dong-scan", …)` → **GD1**: `TaiLieu { NhanVienId, Loai = HopDongDaKy, TenFile, DuongDan, KichThuoc, MoTa = SoHopDong }`; HĐ: `TrangThai = DaKy`, `NgayKy = ngayKyThucTe`, `NgayXacNhanKy = UtcNow`, `LichSuInDaKyId`, `NguoiKyDaiDienId = lichSuIn.NguoiKyDaiDienId`, `BanScanTaiLieu`; lịch sử `XacNhanDaKy` (ý kiến "Lần in n") → commit (lỗi ⇒ xóa tệp) → nếu `NgayHieuLuc ≤ hôm nay` ⇒ **GD2** `KichHoatAsync`; lỗi nghiệp vụ ⇒ `canhBao` chứa mã (vd `HOP_DONG_HIEU_LUC_DA_TON_TAI`), `daKichHoat = false` (đề xuất Q-3C-07) |
| 7.9 DB | INSERT `TaiLieu`, `LichSuXuLyHopDong`; UPDATE `HopDong` (cột mới 03 §3.1); `CK_HopDong_Scan` bảo đảm `DA_KY` có scan. GD2 xem §5.3 |
| 7.10 Lỗi | E6012, E6013, E6014, E2101, E2102, (đề xuất) E6039, `DU_LIEU_DA_THAY_DOI`, `KHONG_DU_QUYEN`, `CHUYEN_TRANG_THAI_KHONG_HOP_LE` |
| 7.11 FE | `XacNhanKyView` (`/hop-dong/:id/xac-nhan-ky`, 05 §3.6): bước 1 lần in (mặc định mới nhất còn hiệu lực), bước 2 ngày ký (mặc định hôm nay, `min` = ngày duyệt), bước 3 `WinFileUpload accept=".pdf,.jpg,.jpeg,.png"`; InfoBar "sẽ có hiệu lực ngay" / "tự kích hoạt ngày …"; dialog Q6004 → N6008 / N6009 / cảnh báo kích hoạt; về trang chi tiết |
| 7.13 Test | TC-IN-07 (tương lai ⇒ `DA_KY`; hôm nay ⇒ `HIEU_LUC`), TC-IN-08 (ngày > hôm nay, < ngày duyệt), thiếu scan, scan `.docx`, lần in vô hiệu, HĐ chưa in, rowVersion cũ, NV khác bộ phận ngoài phạm vi, kích hoạt lỗi vẫn `DA_KY` |

### API-KY-402 — `thayBanScanHopDong(id, rowVersion, tepScan: Upload, lyDo: String)`
Trạng thái `DA_KY`, `HIEU_LUC`, `HET_HAN`, `CHAM_DUT` (FR-IN-06). Tạo `TaiLieu` mới, HĐ trỏ bản mới; bản cũ **giữ** (không xóa mềm) để tra lịch sử. Lịch sử xử lý: chưa có `HanhDongHopDong` phù hợp (`CapNhat` chỉ ở `Nhap`) ⇒ đề xuất nối enum `ThayBanScan = 13` (không chuyển trạng thái, không vào máy trạng thái – Q-KY-03). `lyDo` bắt buộc? – đề xuất bắt buộc (`THIEU_LY_DO` E6011). Test: thay 2 lần ⇒ 3 `TaiLieu`, HĐ trỏ bản cuối.

### API-KY-403 — `kichHoatHopDong(id, rowVersion)`
Cho HR khi job chưa chạy / sau khi gỡ lỗi kích hoạt. Quy tắc §5.3. Lỗi: E6015, E6009, E2008, `CHUYEN_TRANG_THAI_KHONG_HOP_LE`, `DU_LIEU_DA_THAY_DOI`. FE: nút "Kích hoạt" (dialog) khi `hanhDongDuocPhep` có `KICH_HOAT` – chỉ trả khi `DA_KY` **và** đã đến ngày (lọc thêm ngày trong `HanhDongDuocPhep`). Test: kích hoạt sớm; HĐ thử việc → HĐ XĐTH: NV chính thức, HĐ thử việc `CHAM_DUT` lý do `ChuyenChinhThuc` (01 FR-HD-11); hai kích hoạt đồng thời chỉ một thành công (FR-HD-12).

### API-KY-404 — `nhapHopDongDaKy`
Input = `TaoHopDongInput` (đầy đủ trường lập HĐ, gồm điều chỉnh 3B+) + `ngayKyThucTe: Date!` + `tepScan: Upload`. Bỏ duyệt & in; **áp mọi BR lập HĐ** (BR-31…36) trừ BR in; `NguonTao = NhapLieu`; số HĐ: sinh tự động hoặc nhập số HĐ giấy cũ (Q-KY-04). Tạo HĐ `DA_KY` rồi kích hoạt như 401 (ngày hiệu lực đã qua ⇒ `HIEU_LUC`; HĐ đã hết hạn trong quá khứ ⇒ đề xuất cho nhập thẳng `HET_HAN` – Q-KY-04). Lịch sử: `CapNhat` (tạo, `TuTrangThai = null`) + `XacNhanDaKy` + `KichHoat`. Máy trạng thái ghi "tạo thẳng HieuLuc – không qua bảng" (*Đã xác minh* comment) – đề xuất đi qua `DaKy → KichHoat` để dùng chung logic kích hoạt. FE: trang lập HĐ có chế độ "Nhập HĐ đã ký" (thêm ngày ký thực tế + scan, ẩn "trình duyệt").

### API-KY-405 / 406 — bản scan
`HopDong.banScan: TaiLieuHopDong { id, tenFile, kichThuoc, ngayTao, duongDanTai }` – `null` khi chưa có hoặc người xem không có quyền tải. Tải: nguồn riêng `hop-dong-scan` (id = `HopDongId`) kiểm `HOP_DONG.XEM_LUONG` trong phạm vi **hoặc** `hd.NhanVienId == user.NhanVienId` và HĐ ≥ `DA_KY` (FR-CN-01 "tải bản đã ký"); TBP (không `XEM_LUONG`) ⇒ 403.

### API-NV-408′ — chặn đường vòng qua tài liệu NV (*rủi ro bảo mật*)
*Đã xác minh*: `TaiLieu` có `NhanVienId`; `NguonTepTaiLieu` cho tải khi có `NHAN_VIEN.XEM` trong phạm vi (TBP có `B`); `TaiLieuService.XoaAsync` / `TaiLenAsync` chỉ kiểm `DamBaoDuocSuaHoSoAsync` (NV có `NHAN_VIEN.SUA` cá nhân – *Đã xác minh* ma trận `2T 6C`). Nếu lưu scan vào `TaiLieu` mà không chặn: TBP tải được HĐ có lương (vi phạm BR-44); NV tự xóa / tự thêm "HĐ đã ký". Đề xuất: `TaiLenAsync` từ chối loại 7–8; `XoaAsync` từ chối tài liệu được `HopDong.BanScanTaiLieuId` tham chiếu hoặc loại 7–8; `NguonTepTaiLieu` + danh sách tài liệu NV áp quy tắc của 406 cho loại 7–8 (hoặc ẩn). Phương án thay thế: bảng riêng `BanScanHopDong` không gắn tab tài liệu (đổi 03 §2 "hiện luôn trong tab Tài liệu NV").

### JOB-KY-407 — `HopDongHangNgayJob`
Khuôn `ApDungQuyetDinhJob`: `HopDongOptions { BatKichHoatTuDong, GioKichHoatTuDong = "00:30", MuiGio }` (02 §9 – sau job QĐ 00:15). Mỗi lần chạy: HĐ `DA_KY` có `NgayHieuLuc ≤ hôm nay` sắp tăng dần, **mỗi HĐ một transaction**, lỗi ghi log + bỏ qua, idempotent (HĐ đã `HIEU_LUC` không còn trong tập). Người thực hiện: hệ thống (`NguoiThucHienId = null`, audit theo cách job QĐ). Bước hết hạn & phụ lục để 3E / 3D. Test: dùng `FakeTimeProvider` như test job QĐ (*Đã xác minh* có `ThoiDiemChayKe` test được).

## 5.6 Ma trận quyền

| Vai trò | Xác nhận ký / thay scan / kích hoạt / nhập HĐ đã ký | Tải scan | Thấy `banScan` |
|---|---|---|---|
| HR | ✔ (T) | ✔ | ✔ |
| GM, KT, Admin | ✖ | ✔ (`XEM_LUONG` T) | ✔ |
| TBP | ✖ | ✖ | ✖ (null) |
| NV | ✖ | ✔ HĐ của mình ≥ `DA_KY` | ✔ HĐ của mình |
| Job | Kích hoạt | – | – |

## 5.7 Ma trận trạng thái

| Hiện tại | Thao tác | Sau | Ai | Điều kiện | API |
|---|---|---|---|---|---|
| `CHO_KY` | Xác nhận ký | `DA_KY` | HR | scan, ngày ký, lần in | 401 |
| `DA_KY` | Kích hoạt | `HIEU_LUC` | HR / job | đến ngày; không xung đột HĐ hiệu lực | 401 (tự), 403, 407 |
| `HIEU_LUC` (HĐ cũ Y) | (theo X kích hoạt) | `CHAM_DUT` / `HET_HAN` | hệ thống | Y là HĐ trước / hết hạn trước | 401, 403, 407 |
| `DA_KY`…`CHAM_DUT` | Thay scan | (giữ) | HR | lý do | 402 |
| – | Nhập HĐ đã ký | `DA_KY` → `HIEU_LUC` | HR | BR lập HĐ + scan | 404 |
| `DA_KY` | Hủy | `DA_HUY` | HR | lý do; bản in vô hiệu | `huyHopDong` (3B, sửa ở AN-M3-3C-02) |

## 5.8 Dữ liệu & tác động
- Ghi: `HopDong` (X, Y), `TaiLieu`, `NhanVien` (`ChucDanhId`, `BoPhanId`, `NhomLaoDong`, `TrangThai`), `LichSuCongTac`, `LichSuXuLyHopDong`, `AuditLog`.
- **Tác động module khác**: NV `ChinhThuc` ảnh hưởng chấm công / lương (M4–M5) và phạm vi dữ liệu (bộ phận đổi ⇒ TBP mới thấy NV). Chưa sinh `BienDongBaoHiem` – HR phải kê khai tay cho tới 3E (ghi rủi ro).
- Đổi bộ phận / chức danh qua HĐ trùng vai trò QĐ điều chuyển (PRD §3.6). Nếu QĐ đã áp dụng trước thì hồ sơ đã khớp ⇒ không ghi gì (Q-KY-05).
- `LichSuCongTac` không có cột `HopDongId` ⇒ ghi nguồn vào `GhiChu` hoặc thêm cột (Q-KY-05).
- Không xóa cứng; tệp không xóa vật lý.

## 5.9 Hợp đồng Frontend (tóm tắt)
- `graphql/kyHopDong.ts`: `XacNhanDaKyHopDong`, `ThayBanScanHopDong`, `KichHoatHopDong`, `NhapHopDongDaKy`; fragment `banScan` trong chi tiết. Upload theo cách `taiLenTaiLieu` hiện có (Apollo upload link – *Đã xác minh* M2 dùng).
- Mã: `THIEU_BAN_SCAN`→E6013, `NGAY_KY_KHONG_HOP_LE`→E6014, `CHUA_DEN_NGAY_HIEU_LUC`→E6015, (đề xuất) `BAN_IN_KHONG_HOP_LE`→E6039; thông báo N6008, N6009, Q6004 đã có trong 05 §6. Mã mới cần đủ vi/en/fr.
- Sau mutation: refetch `chiTietHopDong`, `danhSachHopDong`, `demHopDongTheoTrangThai`, hồ sơ NV (trạng thái / chức danh đổi).
- "HĐ của tôi" + tab HĐ hồ sơ NV: nút "Tải bản đã ký" khi `banScan` khác null.

## 5.10 Điểm cần xác nhận và đề xuất

| ID | Vấn đề | Mức | Bằng chứng | Đề xuất |
|---|---|---|---|---|
| Q-KY-01 | Lưu scan trong `TaiLieu` hồ sơ NV gây lộ lương / cho NV tự xóa | **High** | `NguonTepTaiLieu.cs`, `TaiLieuService.cs`, ma trận `NHAN_VIEN.SUA 6C` | Giữ `TaiLieu` + chặn như API-NV-408′ (= Q-3C-04) |
| Q-KY-02 | Ngày ký thực tế sau ngày hiệu lực (ký trễ) có cho phép? | Medium | `KiemTraHopDong.cs:85` chặn khi lập | Cho phép khi xác nhận (bản giấy là sự thật), cảnh báo W mới |
| Q-KY-03 | Lịch sử "thay scan" cần hành động mới | Low | `HanhDongHopDong.cs` (1–12) | Nối `ThayBanScan = 13` |
| Q-KY-04 | Nhập HĐ đã ký: số HĐ tự sinh hay nhập số giấy; HĐ đã hết hạn trong quá khứ có nhập được không | Medium | FR-HD-10 | Cho nhập số giấy (unique); HĐ quá khứ nhập thẳng `HET_HAN` để làm lịch sử (BR-33 đếm XĐTH) |
| Q-KY-05 | Kích hoạt cập nhật bộ phận / chức danh / nhóm lao động NV (trùng QĐ điều chuyển); `LichSuCongTac` thiếu `HopDongId` | Medium | 02 §6, `LichSuCongTac.cs` | Cập nhật khi khác (02 §6), 1 dòng lịch sử, nguồn ghi `GhiChu` "Theo HĐ {so}" – không thêm cột |
| Q-KY-06 | Kích hoạt lỗi trong lúc xác nhận | Medium | – | Giữ `DA_KY` + cảnh báo (= Q-3C-07) |
| Q-KY-07 | BHXH chưa sinh ở 3C | Medium | 06 B3C.3 | Chấp nhận; ghi nợ tới 3E |
| Q-KY-08 | Mã cho lần in không hợp lệ / HĐ chưa in | Low | 04 §9 không có | `BAN_IN_KHONG_HOP_LE` E6039 (mới) |
| Q-KY-09 | `tepScan` nullable ở schema (khác 04 `Upload!`) | Low | khuôn `lyDo` 3B | Nullable + `THIEU_BAN_SCAN` |
