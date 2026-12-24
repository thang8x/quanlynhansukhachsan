# Phân tích API – Tích hợp quyết định (M2), chấm dứt hợp đồng, tiếp nhận ứng viên

| Thuộc tính | Giá trị |
|---|---|
| Module / chức năng | M3 ↔ M2 – Quyết định nhân sự sinh phụ lục / chấm dứt HĐ; tiếp nhận sinh HĐ nháp |
| Mã tài liệu | AN-M3-3D-03 |
| Ngày / trạng thái | 2026-12-23 · **Approved** (Q-3D-01…17 theo đề xuất) |
| Người lập | Claude Code (Opus 5.5) – skill `business-analyze` |
| Phạm vi khảo sát | `Services/QuyetDinh/*` (`KiemTraQuyetDinh`, `ApDungTheoLoai`, `ApDungQuyetDinhService`, `QuyetDinhService`), `MayTrangThaiQuyetDinh.cs`, `QuyetDinhNhanSu.cs`, `QuyetDinhPhuCap.cs`, `TiepNhanService.cs`, `HuyTiepNhanService.cs`, `DeNghiTuyenDung.cs`, `HopDongService.cs`, `KichHoatHopDong.cs`, `frontend/src/composables/useQuyetDinh.ts`, `schema.graphql` |
| Liên quan | 01 FR-TH-01…03, FR-HD-15, FR-PL-04, 08, BR-43 · 02 §7, §8, §12 · 04 §8, §9 (E6016–E6018) · 07 TC-TH-01…04, TC-PL-03, 06, 07 |

## 1. Tổng quan

Ba điểm nối giữa M2 và M3 hiện còn `TODO(M3)` hoặc bị chặn:

| Điểm nối | Hiện trạng (*Đã xác minh*) | Mục tiêu 3D |
|---|---|---|
| QĐ `ThayDoiLuong` | Chặn ngay khi lập: `KiemTraQuyetDinh.GanAsync` ném `LOAI_CHUA_HO_TRO` ("sẽ hỗ trợ cùng M3"); `ApDungTheoLoai` rơi `default` ⇒ cùng lỗi; FE đánh dấu `LOAI_CHUA_HO_TRO = ['THAY_DOI_LUONG']` | Lập / ký / áp dụng được; sinh phụ lục `ChoKy` |
| QĐ `BoNhiem` / `MienNhiem` / `DieuChuyen` | Cập nhật NV / nhiệm kỳ / lịch sử công tác; **không đụng HĐ**; `QuyetDinhPhuCap` có bảng nhưng không API nào ghi | Có lương / phụ cấp / chức danh mới ⇒ sinh phụ lục `ChoKy` |
| QĐ `ThoiViec` | Cập nhật NV nghỉ việc, đóng nhiệm kỳ, vô hiệu tài khoản; `TODO(M3): chấm dứt hợp đồng` | Chấm dứt HĐ hiệu lực, hủy HĐ / phụ lục chưa hiệu lực |
| Tiếp nhận ứng viên | Tạo NV + QĐ tiếp nhận nháp; `TODO(M3): sinh HĐ thử việc / chính thức nháp` | Sinh 1 HĐ `Nhap`, `NguonTao = TuyenDung` |
| Hủy tiếp nhận | Chặn khi QĐ tiếp nhận `DaApDung`; `TODO(M3/M4/M5)`; NV mới bị xóa mềm | Chặn khi HĐ `DaKy`/`HieuLuc`; HĐ `Nhap…ChoKy` → `DaHuy` |
| Chấm dứt HĐ trực tiếp (FR-HD-15) | Chưa có API; **06 không có task** | `chamDutHopDong` (Q-3D-12) |

**Ràng buộc quan trọng (*Đã xác minh* `MayTrangThaiQuyetDinh.cs`):** `Nhap → DaKy → DaApDung`, hủy chỉ từ `Nhap` / `DaKy`; `DaApDung` là trạng thái cuối. Job M2 áp dụng QĐ `DaKy` khi `NgayHieuLuc ≤ hôm nay` (`ApDungQuyetDinhService` dòng 41).

## 2. Danh sách API

| Mã | Tên | Loại | Thay đổi | Quyền | Trạng thái |
|---|---|---|---|---|---|
| API-TH-001 | `taoQuyetDinh` / `capNhatQuyetDinh` | Mutation (M2) | Mở `THAY_DOI_LUONG`; thêm input lương + phụ cấp | Quyền QĐ M2 (không đổi) | Existing – mở rộng |
| API-TH-002 | `kyQuyetDinh` | Mutation (M2) | Sinh phụ lục `ChoKy` **nếu Q-3D-01 chọn "khi ký"** | như M2 | Existing – mở rộng |
| API-TH-003 | `apDungQuyetDinh` + job áp dụng | Mutation / job (M2) | Thay đổi lương; thôi việc ⇒ chấm dứt HĐ; (sinh phụ lục nếu Q-3D-01 giữ "khi áp dụng") | như M2 | Existing – mở rộng |
| API-TH-004 | `huyQuyetDinh` | Mutation (M2) | QĐ `DaKy` hủy ⇒ phụ lục sinh từ QĐ chưa hiệu lực → `DaHuy` | như M2 | Existing – mở rộng |
| API-TH-005 | `chamDutHopDong` | Mutation (M3) | Mới | `HOP_DONG.QUAN_LY` | Planned (04 §3) |
| API-TH-006 | `tiepNhanUngVien` | Mutation (M2) | Sinh HĐ nháp; payload trả thêm HĐ? (đề xuất `NhanVien.hopDong` đủ – *Suy luận*) | như M2 | Existing – mở rộng |
| API-TH-007 | `huyTiepNhanUngVien` | Mutation (M2) | Chặn / hủy HĐ | như M2 | Existing – mở rộng |

Tên `huyTiepNhanUngVien` (*Đã xác minh* schema) khác 04 §8 ghi `huyTiepNhan` – sai lệch tài liệu, giữ tên trong code.

## 3. Chi tiết

### API-TH-001 — `taoQuyetDinh` / `capNhatQuyetDinh` (mở rộng)

**Input hiện có (*Đã xác minh*):** `TaoQuyetDinhInput { loai, nhanVienId, ngayHieuLuc, ngayHetHieuLuc, soQuyetDinh, noiDung, boPhanMoiId, chucDanhMoiId, capBacMoiId, nhomLaoDongMoi, chucVuId, boPhanChucVuId, laKiemNhiem, lyDoNghiViecId, soTien }`. Entity đã có `LuongCoBanMoi`, `LuongDongBaoHiemMoi` nhưng **input chưa có**.

**Đề xuất thêm vào input (cả tạo / sửa):**

| Field | GraphQL | Null | Dùng cho loại | Validation |
|---|---|---|---|---|
| `luongCoBanMoi` | `Decimal` | Có | `THAY_DOI_LUONG`, `DIEU_CHUYEN`, `BO_NHIEM` | ≥ 0 |
| `luongHieuQuaMoi` | `Decimal` | Có | như trên | ≥ 0 – **cần cột mới `QuyetDinhNhanSu.LuongHieuQuaMoi`** (BR-45) |
| `luongDongBaoHiemMoi` | `Decimal` | Có | như trên | ≥ lương tối thiểu vùng tại ngày hiệu lực |
| `phuCap` | `[PhuCapInput!]` | Có | `THAY_DOI_LUONG`, `BO_NHIEM`, `MIEN_NHIEM`, `DIEU_CHUYEN` (Q-3D-14) | Như 3B+ (đơn vị, một dòng / loại); mức 0 = cắt |

**Quy tắc:**
- Bỏ chặn `LOAI_CHUA_HO_TRO` cho `ThayDoiLuong`; `ThayDoiLuong` phải có ít nhất một trong lương / phụ cấp ⇒ nếu không: dùng lại `PHU_LUC_KHONG_CO_THAY_DOI` (E6021) hoặc mã QĐ riêng (*Chưa xác định*).
- NV phải có HĐ `HieuLuc` (hoặc `DaKy` có hiệu lực ≤ ngày QĐ) **bao phủ ngày hiệu lực QĐ** ⇒ nếu không `NHAN_VIEN_CHUA_CO_HOP_DONG` (E6017 – TC-TH-01). Áp cho `ThayDoiLuong`; với bổ nhiệm / điều chuyển chỉ khi có nội dung lương / phụ cấp / đổi chức danh (*Suy luận*).
- HĐ thử việc: QĐ thay đổi lương trên NV đang thử việc ⇒ theo Q-3D-04 (đề xuất chặn).
- `QuyetDinhPhuCap` thay toàn bộ khi sửa (QĐ `Nhap`).
- Quyền đọc: lương trong QĐ chỉ hiện với `HOP_DONG.XEM_LUONG` (hoặc quyền lương tương ứng) – **chưa có cơ chế ẩn trường lương trên `QuyetDinh` type** (*Đã xác minh* schema `QuyetDinh` không có `anLuong`) ⇒ cần bổ sung (Q-3D-17).

### API-TH-002 / 003 / 004 — Sinh phụ lục từ QĐ

**Điều kiện sinh** (02 §12, FR-PL-04): QĐ thuộc `ThayDoiLuong`, `BoNhiem`, `MienNhiem`, `DieuChuyen` **và** có ít nhất một: lương mới, `QuyetDinhPhuCap`, `ChucDanhMoiId` khác chức danh trên HĐ đang áp dụng.

**Phụ lục sinh ra:** `TrangThai = ChoKy` (bỏ duyệt GM vì QĐ đã ký), `NguonTao = QuyetDinh`, `QuyetDinhId`, `NgayHieuLuc` = QĐ.NgayHieuLuc, `NgayKy` = QĐ.NgayKy, lương / phụ cấp / chức danh chép từ QĐ (phụ cấp vào `PhuLucPhuCapDeXuat`), `NoiDung` = "Theo QĐ {số}". Liên kết hai chiều `QuyetDinhNhanSu.PhuLucHopDongId` (cột đã có).

**Thời điểm sinh – Q-3D-01:**

| Phương án | Ưu | Nhược |
|---|---|---|
| A. Khi QĐ **áp dụng** (02 §12 hiện tại) | Đúng câu chữ tài liệu | Ngày hiệu lực đã tới ⇒ phụ lục luôn ký trễ; lương áp dụng đổi hồi tố khi ký xong; quy tắc "hủy QĐ ⇒ hủy phụ lục" vô hiệu (QĐ `DaApDung` không hủy được) |
| **B. Khi QĐ `DaKy`** (đề xuất) | Phụ lục được in / ký trước ngày hiệu lực; hủy QĐ `DaKy` ⇒ hủy phụ lục có nghĩa | Sửa luồng `kyQuyetDinh` M2; QĐ ký rồi mới sinh ⇒ phụ lục không sửa được, muốn đổi phải hủy QĐ |

Với B: `huyQuyetDinh` (QĐ `DaKy`) ⇒ phụ lục `ChoKy/DaKy` → `DaHuy` + bản in vô hiệu (TC-PL-07); phụ lục đã `HieuLuc` không thể xảy ra vì QĐ chưa tới ngày.

**FR-PL-08 – không cập nhật NV lần hai:** QĐ điều chuyển cập nhật chức danh / bộ phận NV + lịch sử công tác khi **áp dụng** (M2 – *Đã xác minh* `CongTacAsync`). Kích hoạt phụ lục có `QuyetDinhId` ⇒ bỏ qua bước cập nhật NV. Lưu ý: kích hoạt **HĐ** (3C) cũng cập nhật chức danh NV – không xung đột vì HĐ và phụ lục là hai bước khác nhau.

**Giao dịch:** sinh phụ lục chạy **trong cùng giao dịch** của `kyQuyetDinh` (B) hoặc `ApDungQuyetDinhService` (A) – lỗi sinh phụ lục ⇒ rollback QĐ. Với job áp dụng, lỗi ghi vào `QuyetDinhNhanSu.LoiApDung` như hiện nay.

### API-TH-003 — QĐ thôi việc ⇒ chấm dứt HĐ (FR-TH-03, BR-43)

Thay `TODO(M3)` trong `ApDungTheoLoai.ThoiViecAsync` bằng gọi dịch vụ dùng chung `ChamDutHopDong.TheoQuyetDinhAsync(nv, qd)` (chưa SaveChanges, cùng giao dịch):

1. HĐ `HieuLuc` của NV → `ChamDut`; `NgayChamDut` = QĐ.NgayHieuLuc (**Q-3D-10**), `LyDoChamDutLoai` = loại tương ứng (*Chưa xác định* – map từ `LyDoNghiViecId` hay một giá trị "Theo QĐ thôi việc"), `QuyetDinhChamDutId` = QĐ.Id (*Đã xác minh* cột `NgayChamDut`, `LyDoChamDut`, `LyDoChamDutLoai`, `QuyetDinhChamDutId` có trong `HopDong.cs` dòng 70–75).
2. Phụ lục `Nhap…DaKy` của HĐ đó → `DaHuy`; HĐ khác của NV ở `Nhap…DaKy` → `DaHuy` (Q-3D-11), lý do hệ thống "Thôi việc theo QĐ {số}"; bản in vô hiệu.
3. NV không có HĐ hiệu lực ⇒ vẫn cho áp dụng QĐ (không lỗi).
4. Điểm móc BHXH `Giam` – để trống tới 3E.
5. `LichSuXuLyHopDong` hành động `ChamDut` / `Huy`, người thực hiện = người áp dụng (job: hệ thống).

### API-TH-005 — `chamDutHopDong` (FR-HD-15)

| Field | GraphQL | Validation |
|---|---|---|
| `id`, `rowVersion` | `Int!`, `String!` | HĐ `HieuLuc`, trong phạm vi |
| `ngayChamDut` | `LocalDate!` | ≥ ngày hiệu lực HĐ, ≤ ngày hết hạn (nếu có) |
| `lyDoLoai` | `LyDoChamDutHopDong!` | Lý do **làm NV nghỉ việc** (NLĐ / NSDLĐ đơn phương, nghỉ hưu, hết hạn không tái ký…) ⇒ `CAN_QUYET_DINH_THOI_VIEC` (E6016 – BR-43); chỉ cho lý do không làm nghỉ việc (vd thỏa thuận chuyển sang HĐ mới) |
| `lyDo` | `String` | Bắt buộc khi `lyDoLoai = KHAC` (*Suy luận*) |

Tác dụng: như bước 1–2 của API-TH-003 (dùng chung `ChamDutHopDong`), **không** đổi trạng thái NV. Enum `LyDoChamDutHopDong` (*Đã xác minh*): `HetHanKhongTaiKy, NldDonPhuong, NsdldDonPhuong, ThoaThuan, NghiHuu, ThayThe, ChuyenChinhThuc, KyLuatSaThai, Khac`. Đề xuất phân loại (Q-3D-12): **cho chấm dứt trực tiếp** `ChuyenChinhThuc`, `Khac` (có lý do); **bắt buộc QĐ thôi việc** `HetHanKhongTaiKy, NldDonPhuong, NsdldDonPhuong, NghiHuu, KyLuatSaThai`; `ThayThe` chỉ hệ thống dùng; `ThoaThuan` – cần HR chốt (thỏa thuận chấm dứt để ký HĐ mới hay để nghỉ việc).

### API-TH-006 — Tiếp nhận ⇒ HĐ nháp (FR-TH-02, NK-05)

Thay `TODO(M3)` trong `TiepNhanService` (sau khi tạo NV, trước QĐ tiếp nhận), cùng giao dịch:

| Trường HĐ | Nguồn | Mức |
|---|---|---|
| `Loai` | `DeNghi.SoNgayThuViec > 0` ⇒ `ThuViec`; ngược lại `XacDinhThoiHan` 12 tháng (02 §12) | Theo tài liệu |
| `NgayKy` / `NgayHieuLuc` | `NgayVaoLam` (lệnh tiếp nhận) | Suy luận |
| `NgayHetHan` | Thử việc: `NgayVaoLam + SoNgayThuViec − 1` (ngày lịch – quyết định 3B); XĐTH: `+ 12 tháng − 1 ngày` | Suy luận |
| `ChucDanhId`, `BoPhanId`, `NhomLaoDong` | Lệnh tiếp nhận / đề nghị | Theo tài liệu |
| Thử việc: `LuongCoBanChinhThuc` / `LuongHieuQuaChinhThuc` / `TyLeLuongThuViec` | `LuongChinhThuc` / 0 / `round(LuongThuViec ÷ LuongChinhThuc × 100, 2)` kẹp [tham số `HD_TY_LE_LUONG_THU_VIEC`, 100] ⇒ `LuongCoBan`, `LuongHieuQua` tự tính như 3B+ | **Q-3D-09** |
| XĐTH: `LuongCoBan`, `LuongHieuQua` | `LuongChinhThuc`, 0 (02 §12: HR tự tách CB / HQ) | Theo tài liệu |
| `LuongDongBaoHiem` | max(lương CB chính thức, lương tối thiểu vùng tại ngày hiệu lực) | **Q-3D-09** |
| `HinhThucTraLuong` | Mặc định hiện có của form HĐ (*Chưa xác định* giá trị) | Q-3D-09 |
| `PhuCap` | Rỗng | Suy luận |
| `DiaDiemLamViec`, `ThoiGioLamViec` | Mặc định `ThongTinDonVi` theo nhóm lao động (như form 3B) | Suy luận |
| `NguonTao` | `TuyenDung` | Theo tài liệu |

- **Kiểm tra BR:** sinh nháp **không** chạy kiểm tra chặn (BR-31…36, lương tối thiểu vùng) để không làm hỏng tiếp nhận; mọi kiểm tra chạy lại khi HR sửa / trình (3B đã kiểm khi trình). Cảnh báo (nếu có) không trả về tiếp nhận.
- **Quyền:** người tiếp nhận có thể không có `HOP_DONG.QUAN_LY` – HĐ do hệ thống sinh, không kiểm quyền HĐ.
- **Tái tuyển** (NV cũ quay lại): HĐ mới gắn NV cũ, không đặt `HopDongTruocId` (khác tái ký) – *Suy luận*.
- **Test:** TC-TH-02 (thử việc 60 ngày / không thử việc), tỷ lệ thử việc < sàn bị kẹp, tái tuyển.

### API-TH-007 — Hủy tiếp nhận

Thay `TODO(M3/M4/M5)` trong `HuyTiepNhanService`:
- Có HĐ của NV ở `DaKy` / `HieuLuc` (hoặc sau đó) ⇒ `DA_CO_HOP_DONG_KY` (E6018 – TC-TH-03). Thực tế QĐ tiếp nhận `DaApDung` đã bị chặn trước, nên trường hợp còn lại là HĐ được ký **trước** ngày vào làm.
- HĐ `Nhap…ChoKy` → `DaHuy` (lý do "Hủy tiếp nhận: {lý do}"), bản in vô hiệu; NV mới vẫn xóa mềm như hiện tại (HĐ `DaHuy` giữ lại để truy vết – FK `Restrict` không cản vì NV chỉ xóa mềm).

## 4. Ma trận trạng thái liên quan

| Sự kiện M2 | HĐ | Phụ lục |
|---|---|---|
| Ký QĐ lương / bổ nhiệm / miễn nhiệm / điều chuyển (B) | – | Sinh `ChoKy` |
| Hủy QĐ `DaKy` (B) | – | `ChoKy/DaKy` → `DaHuy` |
| Áp dụng QĐ thôi việc | `HieuLuc` → `ChamDut`; `Nhap…DaKy` → `DaHuy` | `Nhap…DaKy` → `DaHuy` |
| Tiếp nhận | Sinh `Nhap` | – |
| Hủy tiếp nhận | `Nhap…ChoKy` → `DaHuy`; `DaKy+` ⇒ chặn | – |

## 5. Dữ liệu & tác động

| Bảng | Thay đổi |
|---|---|
| `QuyetDinhNhanSu` | Thêm `LuongHieuQuaMoi` (đề xuất); dùng `LuongCoBanMoi`, `LuongDongBaoHiemMoi`, `PhuLucHopDongId` (đã có) |
| `QuyetDinhPhuCap` | Bắt đầu ghi; đề xuất `TyLeMoi`, `SoTienMoi` nullable (Q-3D-03) |
| `PhuLucHopDong`, `PhuLucPhuCapDeXuat` | INSERT khi sinh từ QĐ |
| `HopDong` | UPDATE trạng thái chấm dứt / hủy; INSERT nháp khi tiếp nhận |
| `LichSuXuLyHopDong`, `LichSuInVanBan` | Ghi lịch sử; vô hiệu bản in |

Mọi thay đổi nằm trong giao dịch sẵn có của M2 (*Đã xác minh* `ApDungQuyetDinhService` dòng 32, 51; `TiepNhanService` dòng 42; `HuyTiepNhanService` dòng 28 đều dùng `TrongTransactionAsync`). Hàm này `ChangeTracker.Clear()` trước khi chạy – bài học 3C: nạp HĐ / phụ lục **bên trong** lambda.

## 6. Hợp đồng Frontend (F3D.2)

| Nội dung | Quy định |
|---|---|
| Form QĐ M2 | Bỏ `THAY_DOI_LUONG` khỏi `LOAI_CHUA_HO_TRO`; khối "Lương & phụ cấp mới" (`WinNumberBox` CB / HQ / BH + bảng phụ cấp dùng lại component 3B+) hiện cho `THAY_DOI_LUONG`, `BO_NHIEM`, `MIEN_NHIEM`, `DIEU_CHUYEN`; hiện "Lương đang áp dụng" từ `luongApDungTheoNgay(nv, ngayHieuLuc − 1)` khi có quyền |
| Chi tiết QĐ | Liên kết "Phụ lục {số}" (trạng thái) khi `phuLucHopDong` có |
| Tiếp nhận | Kết quả tiếp nhận hiện liên kết HĐ nháp (mở `FormHopDongView` sửa) |
| Chấm dứt | `ChamDutHopDongView` (trang riêng, dialog xác nhận cuối) – nếu Q-3D-12 đồng ý |
| Mã | E6016, E6017, E6018 (+ E6019–E6021 dùng chung phụ lục) – thêm vào `maThongBao.ts` + 3 `thongBao.ts` (*Đã xác minh* chưa có) |

## 7. Kiểm thử đề xuất

TC-TH-01…04, TC-PL-03, 06, 07 + bổ sung: QĐ bổ nhiệm chỉ có phụ cấp ⇒ phụ lục chỉ phụ cấp; QĐ điều chuyển không đổi chức danh / lương ⇒ không sinh phụ lục; job áp dụng QĐ thôi việc khi NV không có HĐ; chấm dứt trực tiếp với lý do nghỉ việc ⇒ E6016; hủy tiếp nhận khi HĐ `ChoKy` đã in ⇒ bản in vô hiệu; tái tuyển sinh HĐ cho NV cũ; hồi quy toàn bộ test M2 quyết định / tuyển dụng.

## 8. Bằng chứng

| Kết luận | Nguồn | Mức |
|---|---|---|
| `ThayDoiLuong` bị chặn khi lập | `Services/QuyetDinh/KiemTraQuyetDinh.cs` dòng 25–27 | Đã xác minh |
| Áp dụng theo loại không có nhánh `ThayDoiLuong` | `Services/QuyetDinh/ApDungTheoLoai.cs` dòng 20–40 | Đã xác minh |
| `TODO(M3)` thôi việc / tiếp nhận / hủy tiếp nhận | `ApDungTheoLoai.cs` dòng 159; `TiepNhanService.cs` dòng 113; `HuyTiepNhanService.cs` dòng 44 | Đã xác minh |
| QĐ `DaApDung` không hủy được | `Domain/Common/MayTrangThaiQuyetDinh.cs` dòng 15–17 | Đã xác minh |
| `QuyetDinhPhuCap` chưa được dùng, không có `TyLe` | `QuyetDinhPhuCap.cs`; grep `Services/QuyetDinh` | Đã xác minh |
| Input QĐ chưa có trường lương | `schema.graphql` `TaoQuyetDinhInput` | Đã xác minh |
| FE đánh dấu loại chưa hỗ trợ | `frontend/src/composables/useQuyetDinh.ts` dòng 39 | Đã xác minh |
| Đề nghị có `LuongThuViec`, `LuongChinhThuc`, `SoNgayThuViec` | `Domain/Entities/TuyenDung/DeNghiTuyenDung.cs` | Đã xác minh |

## 9. Vấn đề cần xác nhận

| ID | Vấn đề | Mức | Đề xuất |
|---|---|---|---|
| Q-3D-01, 03, 04, 09, 10, 11, 12, 14 | Xem [khái quát](khai-quat-chuc-nang-dot-3d.md#10-câu-hỏi-cần-chốt-tổng-hợp) | – | – |
| Q-3D-17 | Lương trên QĐ thay đổi lương hiển thị cho ai (quyền QĐ M2 hiện không có khái niệm ẩn lương) | High | Ẩn các trường lương / phụ cấp trên `QuyetDinh` khi không có `HOP_DONG.XEM_LUONG` (thêm `anLuong` như HĐ) |
| TH-01 | `LyDoChamDutLoai` khi chấm dứt theo QĐ thôi việc: enum chưa có giá trị "theo QĐ" | Low | Ánh xạ từ danh mục lý do nghỉ việc của QĐ (`LyDoNghiViecId`) sang enum, không khớp ⇒ `Khac`; luôn ghi `QuyetDinhChamDutId` |
| TH-02 | 04 §8 ghi `huyTiepNhan`, code là `huyTiepNhanUngVien` | Low | Sửa tài liệu theo code |
