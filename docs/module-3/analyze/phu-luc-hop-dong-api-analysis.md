# Phân tích API – Phụ lục hợp đồng (lập, quy trình, in, ký, kích hoạt)

| Thuộc tính | Giá trị |
|---|---|
| Module / chức năng | M3 – Phụ lục hợp đồng |
| Mã tài liệu | AN-M3-3D-01 |
| Ngày / trạng thái | 2026-12-23 · **Approved** (Q-3D-01…17 theo đề xuất) |
| Người lập | Claude Code (Opus 5.5) – skill `business-analyze` |
| Phạm vi khảo sát | `develop` sau 3C; `PhuLucHopDong.cs`, `HopDongConfiguration.cs`, `HopDongService.cs`, `KiemTraHopDong.cs`, `MayTrangThaiHopDong`, `QuyTrinhHopDongService`, `InVanBanService`, `KyHopDongService`, `KichHoatHopDong`, `HopDongHangNgayJob`, `schema.graphql` |
| Liên quan | [khái quát 3D](khai-quat-chuc-nang-dot-3d.md) · 01 FR-PL-01…08, BR-37, BR-44, BR-45 · 02 §7, §9 · 03 §3.2–3.3 · 04 §2, §4, §9 · 05 §2 · 07 TC-PL-01…07 |

**Kết luận chính:** chưa có API phụ lục nào – mọi API dưới đây **Planned** (theo 04 §4). Hạ tầng tái sử dụng được: máy trạng thái HĐ, `LichSuXuLyHopDong` / `LichSuInVanBan` (đã có `PhuLucHopDongId`), bộ trộn OpenXML, `KhoTepXuat`, dialog ký / kích hoạt FE. Thiếu: cột trạng thái / quy trình trên `PhuLucHopDong`, bảng `PhuLucPhuCapDeXuat`, nhóm trường trộn `PL.*`.

## 1. Tổng quan

- **Mục đích:** ghi nhận thay đổi lương cơ bản / lương hiệu quả / lương đóng BH / phụ cấp / (chức danh – Q-3D-07) / nội dung khác **trong thời hạn HĐ**, có ngày hiệu lực riêng, qua cùng quy trình duyệt – in – ký như HĐ.
- **Điều kiện:** HĐ cha `HieuLuc` (hoặc `DaKy` – Q-3D-05), không phải thử việc (Q-3D-04); ngày hiệu lực phụ lục trong [ngày hiệu lực HĐ, ngày hết hạn HĐ] (BR-37).
- **Đầu ra nghiệp vụ:** khi phụ lục `HieuLuc` ⇒ dòng `HopDongPhuCap` mới gắn phụ lục, lương áp dụng đổi từ ngày hiệu lực (AN-M3-3D-02).
- **Ngoài phạm vi:** bản scan, nhập phụ lục đã ký trước go-live, biến động BHXH (3E).

## 2. Máy trạng thái (02 §7 – *Theo tài liệu*)

| Hiện tại | Hành động | Tiếp theo | Vai trò | Điều kiện | API |
|---|---|---|---|---|---|
| (mới) | Lập | `Nhap` | HR | §API-PL-002 | `taoPhuLucHopDong` |
| (mới) | Sinh từ QĐ | `ChoKy` | Hệ thống | Q-3D-01 | (nội bộ, AN-M3-3D-03) |
| `Nhap` | Sửa / Xóa | `Nhap` / xóa mềm | HR | – | `capNhatPhuLucHopDong`, `xoaPhuLucHopDong` |
| `Nhap` | Trình duyệt | `ChoDuyet` | HR | Kiểm lại BR | `trinhDuyetPhuLuc` |
| `ChoDuyet` | Duyệt / Trả lại | `ChoKy` / `Nhap` | GM | Trả lại bắt buộc lý do | `duyetPhuLuc`, `traLaiPhuLuc` |
| `ChoKy` | Thu hồi | `Nhap` | HR | Bản in vô hiệu; **phụ lục từ QĐ không thu hồi được** (không có bước duyệt – *Suy luận*, cần xác nhận cùng Q-3D-01) | `thuHoiPhuLuc` |
| `ChoKy` | In trình ký | (giữ) | HR | Mẫu loại `PhuLuc` | `inTrinhKyPhuLuc` |
| `ChoKy` | Xác nhận đã ký | `DaKy` / `HieuLuc` | HR | Như HĐ 3C | `xacNhanDaKyPhuLuc` |
| `DaKy` | Kích hoạt | `HieuLuc` | HR / job | Ngày hiệu lực ≤ hôm nay **và HĐ cha `HieuLuc`** | `kichHoatPhuLuc` |
| `Nhap…DaKy` | Hủy | `DaHuy` | HR / hệ thống | Lý do; hủy HĐ cha, chấm dứt HĐ, QĐ thôi việc ⇒ hệ thống hủy | `huyPhuLuc` |

`HetHan` / `ChamDut` không dùng cho phụ lục: phụ lục hết tác dụng theo HĐ cha. Dùng lại enum `TrangThaiHopDong`, `HanhDongHopDong` và `MayTrangThaiHopDong` (*Đã xác minh* có các hành động `TrinhDuyet…Huy`), cần thêm chuyển `[*] → ChoKy` cho nguồn QĐ.

## 3. Danh sách API

| Mã | Tên | Loại | Mục đích | Quyền | Trạng thái |
|---|---|---|---|---|---|
| API-PL-001 | `chiTietPhuLuc` + field `HopDong.phuLuc` | Query | Xem phụ lục | `HOP_DONG.XEM` (phạm vi) / chính NV | Planned |
| API-PL-002 | `taoPhuLucHopDong` | Mutation | Lập nháp | `HOP_DONG.QUAN_LY` | Planned |
| API-PL-003 | `capNhatPhuLucHopDong` | Mutation | Sửa nháp | `HOP_DONG.QUAN_LY` | Planned |
| API-PL-004 | `xoaPhuLucHopDong` | Mutation | Xóa nháp | `HOP_DONG.QUAN_LY` | Planned |
| API-PL-005 | `trinhDuyetPhuLuc` · `duyetPhuLuc` · `traLaiPhuLuc` · `thuHoiPhuLuc` · `huyPhuLuc` | Mutation | Quy trình | QUAN_LY / DUYET | Planned |
| API-PL-006 | `thongTinIn(phuLucId)` · `inTrinhKyPhuLuc` | Query / Mutation | In trình ký | `HOP_DONG.QUAN_LY` | Planned (mở rộng API 3C) |
| API-PL-007 | `xacNhanDaKyPhuLuc` · `kichHoatPhuLuc` + job | Mutation / job | Ký & hiệu lực | `HOP_DONG.QUAN_LY` | Planned |
| API-PL-008 | `hangChoDuyet` loại `PHU_LUC_HOP_DONG` (12) | Query (Dashboard) | Hàng chờ GM | `HOP_DONG.DUYET` | Planned (mở rộng) |

Không có REST mới: tải bản in dùng lại `/tep/xuat/{id}` (một lần) và `/tep/van-ban-in/{lichSuInId}` (3C) – cần mở rộng kiểm quyền cho bản in thuộc phụ lục.

## 4. Chi tiết API

### API-PL-001 — `chiTietPhuLuc(id: Int!)` / `HopDong.phuLuc: [PhuLucHopDong!]!`

- **Output** (04 §1, hiệu chỉnh): `id, soPhuLuc, hopDong, trangThai: TrangThaiHopDong!, nguonTao: NguonTaoHopDong!, ngayKy: LocalDate!, ngayHieuLuc: LocalDate!, luongCoBanMoi: Decimal, luongHieuQuaMoi: Decimal, luongDongBaoHiemMoi: Decimal, chucDanhMoi: ChucDanh, phuCapDeXuat: [PhuCapDeXuat!]! (loaiPhuCap, soTienMoi, tyLeMoi), apDungTruoc: LuongApDung, quyetDinh, noiDung, anLuong: Boolean!, lichSuIn, lichSuXuLy, ngayXacNhanKy: DateTime, lichSuInDaKyId: Int, hanhDongDuocPhep, rowVersion`. Bỏ `banScan` (hoãn).
- **Null:** các trường `…Moi` null = không đổi; khi `anLuong = true` (BR-44) mọi trường lương / phụ cấp / `apDungTruoc` trả null.
- **`apDungTruoc`** = `luongApDungTheoNgay(nv, ngayHieuLuc − 1)` để FE hiện cột "đang áp dụng → mới" (*Suy luận*: 04 ghi "để so sánh cũ → mới" không nói ngày; đề xuất ngày liền trước ngày hiệu lực phụ lục).
- **Quyền & phạm vi:** như `chiTietHopDong` (3B): TBP không thấy `Nhap`/`ChoDuyet`; NV chỉ thấy của mình, trừ `Nhap/ChoDuyet/DaHuy`. Phụ lục không tồn tại / ngoài phạm vi ⇒ `KHONG_TIM_THAY`.
- **Thứ tự `HopDong.phuLuc`:** `NgayHieuLuc` giảm dần, sau đó `SoThuTu`; DataLoader theo `HopDongId` (tránh N+1).
- **Test:** TBP xem phụ lục `Nhap` ⇒ không thấy; NV xem phụ lục của mình ⇒ có lương; người có `HOP_DONG.XEM` không `XEM_LUONG` ⇒ `anLuong`.

### API-PL-002 — `taoPhuLucHopDong(input: TaoPhuLucInput!)`

| Field | GraphQL | Null | Bắt buộc | Validation (service) |
|---|---|---|---|---|
| `hopDongId` | `Int!` | Không | Có | HĐ tồn tại, trong phạm vi, `HieuLuc` (hoặc `DaKy` – Q-3D-05), không thử việc (Q-3D-04) |
| `ngayKy` | `LocalDate!` | Không | Có | Ngày ký dự kiến (in vào mẫu); ≤ `ngayHieuLuc`? – *Chưa xác định*, HĐ hiện không ràng buộc |
| `ngayHieuLuc` | `LocalDate!` | Không | Có | Trong [HĐ.NgayHieuLuc, HĐ.NgayHetHan ?? ∞] ⇒ `PHU_LUC_NGOAI_THOI_HAN_HD` (E6019); không trùng phụ lục khác (không `DaHuy`) cùng HĐ ⇒ `PHU_LUC_TRUNG_NGAY_HIEU_LUC` (E6020) |
| `luongCoBanMoi` | `Decimal` | Có | Không | ≥ 0; khác mức đang áp dụng mới tính là thay đổi |
| `luongHieuQuaMoi` | `Decimal` | Có | Không | ≥ 0 (BR-45) |
| `luongDongBaoHiemMoi` | `Decimal` | Có | Không | ≥ lương tối thiểu vùng tại `ngayHieuLuc` (dùng lại `ILuongToiThieuVungService`, mã như HĐ); ≤ lương cơ bản sau thay đổi + phụ cấp tính BH ⇒ cảnh báo như HĐ (3B) |
| `chucDanhMoiId` | `Int` | Có | Không | **Chặn ở phụ lục tay nếu Q-3D-07 đồng ý** |
| `phuCap` | `[PhuCapInput!]!` | Không | Có (có thể rỗng) | Mỗi loại tối đa 1 dòng; đúng đơn vị tính của loại (E6036/E6037 – dùng lại 3B+); `soTien = 0` / `tyLe = 0` = bỏ phụ cấp; chỉ những dòng **khác** mức đang áp dụng mới lưu |
| `noiDung` | `String` | Có | Không | ≤ 4000; có nội dung khác cũng tính là "có thay đổi" |

- **Không có thay đổi** (mọi trường null / bằng mức đang áp dụng, `phuCap` không khác, `noiDung` rỗng) ⇒ `PHU_LUC_KHONG_CO_THAY_DOI` (E6021).
- **Sinh số:** `SoThuTu = max(SoThuTu của HĐ, kể cả DaHuy và xóa mềm) + 1`; `SoPhuLuc` theo tham số `HD_DINH_DANG_SO_PHU_LUC` = `{SoHD}/PL-{00}` (*Đã xác minh* seed) ⇒ `HD-2026-00012/PL-02` (FR-PL-02). Unique `(HopDongId, SoThuTu)` chống trùng khi lập đồng thời ⇒ bắt trùng khóa, thử lại một lần hoặc trả `DU_LIEU_DA_THAY_DOI`.
- **Ghi DB (một giao dịch):** INSERT `PhuLucHopDong` (`TrangThai = Nhap`, `NguonTao = ThuCong`), INSERT `PhuLucPhuCapDeXuat`, INSERT `LichSuXuLyHopDong` (`PhuLucHopDongId`, hành động `CapNhat`/tạo). **Không** ghi `HopDongPhuCap` (03 §3.3: chỉ khi hiệu lực).
- **Output:** `KetQuaLuuPhuLuc { phuLuc: PhuLucHopDong!, canhBao: [String!]! }` (theo khuôn `KetQuaLuuHopDong` 3B – *Suy luận*).
- **Test:** TC-PL-01, 02, 05; phụ lục cho HĐ thử việc (Q-3D-04); phụ cấp % sai đơn vị; lương BH dưới tối thiểu vùng.

### API-PL-003 / 004 — `capNhatPhuLucHopDong` / `xoaPhuLucHopDong`

- `capNhatPhuLucHopDong(input: { id, rowVersion, …như tạo trừ hopDongId })`: chỉ `Nhap`; thay toàn bộ `PhuLucPhuCapDeXuat`; kiểm như tạo (bỏ qua chính nó khi kiểm trùng ngày). Phụ lục `NguonTao = QuyetDinh` **không sửa được** (nội dung theo QĐ) ⇒ `CHUYEN_TRANG_THAI_KHONG_HOP_LE` hoặc mã riêng (*Chưa xác định*).
- `xoaPhuLucHopDong(input: { id, rowVersion })`: chỉ `Nhap`, xóa mềm (`DaXoa`); `SoThuTu` không tái dùng.
- Khóa lạc quan `rowVersion` ⇒ `DU_LIEU_DA_THAY_DOI`.

### API-PL-005 — Quy trình (`trinhDuyetPhuLuc`, `duyetPhuLuc`, `traLaiPhuLuc`, `thuHoiPhuLuc`, `huyPhuLuc`)

- **Input:** cùng hình dạng HĐ 3B (*Đã xác minh* `TrinhDuyetHopDongInput { id, rowVersion, yKien }`, `TraLaiHopDongInput / HuyHopDongInput { id, rowVersion, lyDo }`). `lyDo` nullable trong schema, service bắt buộc ⇒ `THIEU_LY_DO` (E6011).
- **Quy tắc:** trình duyệt kiểm lại toàn bộ API-PL-002; duyệt ghi `NguoiDuyetId`, `NgayDuyet`; thu hồi / hủy ⇒ mọi `LichSuInVanBan` của phụ lục `ConHieuLuc = false` (như HĐ 3C); hủy chỉ `Nhap…DaKy` (BR-42 tương tự).
- **Hệ thống hủy** (không qua API): hủy HĐ cha (`huyHopDong`), chấm dứt HĐ, QĐ thôi việc ⇒ phụ lục `Nhap…DaKy` của HĐ → `DaHuy` với lý do hệ thống – *Theo tài liệu* 02 §7. **Hiện `huyHopDong` 3B chưa hủy phụ lục** (chưa có trạng thái) ⇒ phải bổ sung.
- **Quyền:** trình / thu hồi / hủy `HOP_DONG.QUAN_LY`; duyệt / trả lại `HOP_DONG.DUYET`; phạm vi theo bộ phận NV như HĐ.
- **Hàng chờ (API-PL-008):** `hangChoDuyet` thêm loại `PHU_LUC_HOP_DONG` = 12 (04 §8); đếm phụ lục `ChoDuyet` trong phạm vi.
- **Test:** chuyển sai trạng thái ⇒ `CHUYEN_TRANG_THAI_KHONG_HOP_LE`; trả lại thiếu lý do ⇒ E6011; thu hồi sau khi in ⇒ bản in vô hiệu; hủy HĐ cha ⇒ phụ lục `DaHuy`.

### API-PL-006 — In trình ký phụ lục

- **Hiện trạng (*Đã xác minh*):** `thongTinIn(hopDongId: Int!, mauVanBanId: Int, nguoiKyDaiDienId: Int)` và `InTrinhKyHopDongInput { hopDongId, mauVanBanId, nguoiKyDaiDienId, dinhDang }` chỉ nhận HĐ.
- **Đề xuất:** thêm `thongTinInPhuLuc(phuLucId, mauVanBanId?, nguoiKyDaiDienId?)` và `inTrinhKyPhuLuc(input: { phuLucId, mauVanBanId, nguoiKyDaiDienId, dinhDang })` (tên theo 04 §4) thay vì đổi chữ ký API đang chạy – giữ tương thích FE 3C. Mẫu lọc `LoaiVanBan = PHU_LUC`.
- **Trường trộn:** cần nhóm mới `PL.*` (Q-3D-13) – xem §6; nhóm `HD.*`, `NLD.*`, `DonVi.*`, `NguoiKy.*`, `HeThong.*` dùng lại từ `DuLieuTronHopDong`.
- **Ghi DB:** `LichSuInVanBan` với `PhuLucHopDongId` (CK đúng một nguồn – *Đã xác minh*), `LanIn` đánh theo phụ lục.
- **Lỗi:** dùng lại `THIEU_DU_LIEU_IN` (E6027 + `chiTiet`), `KHONG_CHUYEN_DUOC_PDF` (W6006), `HOP_DONG_CHUA_DUYET` (áp cho phụ lục chưa `ChoKy`).

### API-PL-007 — `xacNhanDaKyPhuLuc` / `kichHoatPhuLuc` / job

- **Input:** như 3C – `{ id, rowVersion, ngayKyThucTe: LocalDate!, lichSuInId: Int }` và `{ id, rowVersion }`. Output `KetQuaXacNhanKy`-tương đương cho phụ lục `{ phuLuc, daKichHoat, canhBao }`.
- **Xác nhận ký:** ngày ký trong [ngày duyệt (hoặc ngày sinh từ QĐ), hôm nay] ⇒ `NGAY_KY_KHONG_HOP_LE`; lần in còn hiệu lực ⇒ `BAN_IN_KHONG_HOP_LE` (E6039); ký sau ngày hiệu lực ⇒ cảnh báo `KY_SAU_NGAY_HIEU_LUC` (W6010); tới ngày ⇒ kích hoạt ngay, lỗi kích hoạt ⇒ giữ `DaKy` + mã trong `canhBao` (FE W6011).
- **Kích hoạt (một giao dịch, nạp dữ liệu bên trong `TrongTransactionAsync` – bài học 3C):**
  1. Phụ lục `DaKy`, `NgayHieuLuc ≤ hôm nay`, HĐ cha `HieuLuc` (nếu không ⇒ lỗi mới, *Chưa xác định* mã – đề xuất dùng `CHUA_DEN_NGAY_HIEU_LUC` / thêm `HOP_DONG_CHUA_HIEU_LUC`).
  2. INSERT `HopDongPhuCap` từ `PhuLucPhuCapDeXuat` (`NgayHieuLuc` = ngày phụ lục, `PhuLucHopDongId`).
  3. Đổi chức danh (chỉ phụ lục từ QĐ có `ChucDanhMoiId` – FR-PL-08: QĐ đã cập nhật NV ⇒ **không** cập nhật lại, không ghi lịch sử công tác lần 2).
  4. Phụ lục → `HieuLuc`; `LichSuXuLyHopDong`.
  5. Điểm móc BHXH (FR-PL-07) – để trống tới 3E.
- **Job (`HopDongHangNgayJob`):** thêm bước kích hoạt phụ lục. **Đề xuất sửa 02 §9:** chạy **HĐ trước, phụ lục sau** (02 hiện ghi ngược) để phụ lục của HĐ vừa hiệu lực cùng ngày được kích hoạt trong cùng lượt.
- **Test:** TC-PL-04 (hiệu lực tương lai không đổi lương áp dụng trước ngày), TC-PL-06 (QĐ bổ nhiệm – không ghi công tác lần 2), kích hoạt khi HĐ cha đã `ChamDut` ⇒ lỗi.

## 5. Ma trận quyền

| Vai trò | Thao tác | Phạm vi | Bằng chứng |
|---|---|---|---|
| HR (`HOP_DONG.QUAN_LY` + `XEM_LUONG`) | Lập, sửa, xóa, trình, thu hồi, hủy, in, ký, kích hoạt | Theo `PhamViDuLieu` của quyền (bộ phận / toàn KS) | `DanhSachQuyen.cs`; khuôn 3B `DamBaoTrongPhamViAsync` |
| GM (`HOP_DONG.DUYET`) | Duyệt, trả lại | Toàn KS | `VaiTroMacDinh.cs` |
| TBP (`HOP_DONG.XEM` bộ phận) | Xem (ẩn lương, không thấy `Nhap/ChoDuyet`) | Bộ phận | Quyết định 3B |
| NV | Xem phụ lục của mình (có lương) trừ `Nhap/ChoDuyet/DaHuy` | Chính mình | 04 §2 `chiTietHopDong` |

## 6. Trường trộn nhóm `PL.*` đề xuất (Q-3D-13)

`PL.So`, `PL.NgayKy` (`:ngay-dai`), `PL.NgayHieuLuc`, `PL.NoiDung`, `PL.LuongCoBanCu` / `PL.LuongCoBanMoi`, `PL.LuongHieuQuaCu` / `PL.LuongHieuQuaMoi`, `PL.LuongThoaThuanMoi`, `PL.LuongDongBaoHiemCu` / `PL.LuongDongBaoHiemMoi`, `PL.ChucDanhMoi`, điều kiện `{{?PL.LuongCoBanMoi}}…{{/PL.LuongCoBanMoi}}` để ẩn dòng không đổi, vòng lặp `{{#PL.PhuCap}}` (`Ten`, `MucCu`, `MucMoi`, `DonVi`). Kèm mẫu khởi đầu phụ lục (`/tep/mau-khoi-dau/2`).

## 7. Dữ liệu & tác động

| Bảng | Thao tác | Khi nào |
|---|---|---|
| `PhuLucHopDong` | INSERT / UPDATE / xóa mềm | Lập, sửa, quy trình, ký, kích hoạt, hủy |
| `PhuLucPhuCapDeXuat` (mới) | INSERT / DELETE (thay toàn bộ) | Lập, sửa |
| `HopDongPhuCap` | INSERT | Kích hoạt |
| `LichSuXuLyHopDong`, `LichSuInVanBan` | INSERT / UPDATE `ConHieuLuc` | Mọi hành động; in; thu hồi / hủy |
| `NhanVien`, `LichSuCongTac` | Không đổi ở phụ lục tay (Q-3D-07) | – |
| `vw_LuongApDung` | Đọc | Form, chi tiết |

Rollback toàn giao dịch khi lỗi; idempotent ở job (chỉ chọn `DaKy`).

## 8. Hợp đồng Frontend

| Nội dung | Quy định |
|---|---|
| Composable | `usePhuLuc` (chi tiết, mutation quy trình), `useFormPhuLuc` (khuôn `useFormHopDong`: dirty, leave guard); in / ký dùng lại `useInVanBan` (thêm biến thể phụ lục) |
| Route (05 §2) | `/nhan-su/hop-dong/:id/phu-luc/tao`, `/nhan-su/hop-dong/phu-luc/:plId`, `/sua`, `/in`; ký / kích hoạt là **dialog** (theo quyết định 3C) |
| Form | Hai cột "Đang áp dụng" (từ `luongApDungTheoNgay(nv, ngayHieuLuc − 1)`) → "Mới" (`WinNumberBox`); phụ cấp dùng lại bảng phụ cấp 3B+ với cột mức cũ; đổi `ngayHieuLuc` ⇒ tải lại cột cũ |
| Lỗi | E6019 → ô ngày hiệu lực; E6020 → ô ngày hiệu lực; E6021 → `WinInfoBar`; phụ cấp E6036/E6037 → bảng phụ cấp |
| Ẩn lương | `anLuong` ⇒ không hiện cột lương (như HĐ) |
| Cache | Sau mutation refetch `chiTietPhuLuc`, `chiTietHopDong` (tab phụ lục), `luongApDung*` |
| i18n | Khóa mới trong `locales/{vi,en,fr}/hopDong.ts` (nhóm `phuLuc`) + mã thông báo mới ở 3 `thongBao.ts` |

## 9. Kiểm thử đề xuất

TC-PL-01…07 (07 §2.4) + bổ sung: phụ lục cho HĐ thử việc (Q-3D-04); phụ cấp % ; sửa phụ lục từ QĐ bị chặn; lập đồng thời hai phụ lục (unique `SoThuTu`); hủy HĐ cha hủy phụ lục; job kích hoạt HĐ + phụ lục cùng ngày; GraphQL: TBP / NV / không đủ quyền.

## 10. Bằng chứng

| Kết luận | Nguồn | Mức |
|---|---|---|
| Entity phụ lục thiếu trạng thái / quy trình | `PhuLucHopDong.cs` | Đã xác minh |
| Lịch sử xử lý / in đã hỗ trợ phụ lục | `HopDongConfiguration.cs` dòng 85–91; `MauVanBan.cs` dòng 47–51 | Đã xác minh |
| Định dạng số phụ lục | `ThamSoMacDinh.cs` dòng 25 | Đã xác minh |
| API phụ lục | 04 §4 | Theo tài liệu |
| `huyHopDong` chưa hủy phụ lục | `QuyTrinhHopDongService` (không tham chiếu `PhuLuc`) – grep | Đã xác minh |
| Thứ tự job 02 §9 gây kẹt | Suy luận từ điều kiện kích hoạt phụ lục cần HĐ `HieuLuc` | Suy luận |

## 11. Vấn đề cần xác nhận

| ID | Vấn đề | Mức | Đề xuất |
|---|---|---|---|
| Q-3D-04, 05, 06, 07, 13 | Xem [khái quát](khai-quat-chuc-nang-dot-3d.md#10-câu-hỏi-cần-chốt-tổng-hợp) | – | – |
| PL-01 | Mã lỗi khi kích hoạt phụ lục mà HĐ cha chưa / không còn `HieuLuc` | Low | Thêm `HOP_DONG_CHUA_HIEU_LUC` (cấp E mới khi triển khai) |
| PL-02 | Sửa phụ lục sinh từ QĐ | Low | Chặn; muốn đổi thì hủy phụ lục + sửa QĐ (nếu QĐ còn `DaKy`) |
| PL-03 | `thongTinIn` / `inTrinhKy` cho phụ lục: API riêng hay mở rộng API HĐ | Low | API riêng (giữ tương thích FE 3C) |
