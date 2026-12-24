# Phân tích API – Lập / sửa / xóa hợp đồng nháp (Đợt 3B)

## 1. Thông tin tài liệu

| Thuộc tính | Giá trị |
|---|---|
| Module / chức năng | M3 – Hợp đồng lao động / Lập, sửa, xóa HĐ nháp, gợi ý & tái ký |
| Mã tài liệu | M3-3B-API-LAP |
| Phiên bản / ngày | v0.1 – 2026-12-23 |
| Trạng thái | **Approved** 2026-12-23 |
| Người lập | Claude Code |
| Phạm vi khảo sát | `develop` 2026-12-23: `backend/src/**` (Domain/Application/Infrastructure/Api), `backend/schema.graphql`, `frontend/src/**`, `docs/module-3/01…07` |
| Task | B3B.1, F3B.2 · FR-HD-01…05, 13, 14 · BR-31…36, 38 |

## 2. Tổng quan chức năng

- **Mục đích:** HR lập HĐ ở trạng thái `NHAP` cho NV đang làm, được hệ thống gợi ý loại / ngày / lương và chặn các vi phạm luật trước khi trình duyệt.
- **Người dùng:** HR (`HOP_DONG.QUAN_LY`, toàn KS). GM, TBP, Kế toán, NV **không** lập HĐ.
- **Điều kiện trước:** NV tồn tại, `TrangThai ≠ DaNghiViec`; danh mục chức danh / bộ phận / loại phụ cấp; bảng `LuongToiThieuVung` có mức ≤ ngày hiệu lực; tham số `HD_*`.
- **Đầu vào / đầu ra nghiệp vụ:** thông tin HĐ (loại, ngày, công việc, lương, phụ cấp) → HĐ `NHAP` có số HĐ, danh sách cảnh báo (không chặn).
- **Trạng thái liên quan:** `NHAP` (tạo, sửa, xóa). Sửa chỉ khi `NHAP` (kể cả `NHAP` do bị trả lại / thu hồi) – BR-38.
- **Ngoài phạm vi:** `nhapHopDongDaKy` (FR-HD-10, cuối 3C), HĐ nháp sinh từ tiếp nhận ứng viên (`NguonTao = TuyenDung`, 3D), phụ lục.

## 3. Quy trình nghiệp vụ

```mermaid
sequenceDiagram
    actor HR
    participant FE as FormHopDongView
    participant API as GraphQL (HopDongMutations / HopDongQueries)
    participant S as HopDongService + KiemTraHopDong
    participant DB
    HR->>FE: mở /nhan-su/hop-dong/tao?nhanVienId=&hopDongTruocId=
    FE->>API: goiYHopDong(nhanVienId, hopDongTruocId?)
    API->>S: quyền HOP_DONG.QUAN_LY → đọc NV, chuỗi HĐ, tham số, LTTV
    S-->>FE: GoiYHopDong (loại gợi ý / bị khóa, ngày gợi ý, mức tối thiểu…)
    HR->>FE: nhập, FE kiểm BR (utils/formHopDong.ts)
    FE->>API: taoHopDongLaoDong(input)
    API->>S: KiemTra.* → BR-31…36 → sinh số HĐ
    S->>DB: INSERT HopDong(NHAP) + HopDongPhuCap + LichSuXuLyHopDong (1 SaveChanges)
    S-->>FE: { ketQua: { hopDong, canhBao[] } } | { loi: [{ ma, message }] }
    FE-->>HR: toast N6001 + cảnh báo W…; điều hướng chi tiết HĐ
```

## 4. Danh sách API

| Mã | Tên API (dự kiến) | Loại | Mục đích | Quyền | Trạng thái | Vị trí source |
|---|---|---|---|---|---|---|
| API-HD-001 | `goiYHopDong` | GraphQL Query | Gợi ý khi mở form lập / tái ký | `HOP_DONG.QUAN_LY` | **Planned** | Dự kiến `Api/GraphQL/Queries/HopDongQueries.cs` → `Application/Services/HopDongLaoDong/GoiYHopDongService.cs` |
| API-HD-002 | `taoHopDongLaoDong` | GraphQL Mutation | Tạo HĐ nháp | `HOP_DONG.QUAN_LY` | **Planned** | Dự kiến `Mutations/HopDongMutations.cs` → `HopDongService.TaoAsync` |
| API-HD-003 | `capNhatHopDong` | GraphQL Mutation | Sửa HĐ nháp | `HOP_DONG.QUAN_LY` | **Planned** | `HopDongService.CapNhatAsync` |
| API-HD-004 | `xoaHopDong` | GraphQL Mutation | Xóa mềm HĐ nháp | `HOP_DONG.QUAN_LY` | **Planned** | `HopDongService.XoaAsync` |

Không tìm thấy REST endpoint trong phạm vi (REST chỉ dùng cho tệp – `TepEndpoints.cs`). Tên lấy từ 04 §2–§3 (*Theo tài liệu*).

## 5. Chi tiết từng API

### API-HD-001 — `goiYHopDong`

**7.1 Định danh**

| Thuộc tính | Giá trị |
|---|---|
| Loại / field | GraphQL Query `goiYHopDong(nhanVienId: Int!, hopDongTruocId: Int): GoiYHopDong!` |
| Operation FE (đề xuất) | `GoiYHopDong` trong `frontend/src/graphql/hopDong.ts` |
| Authorization | `[Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]` + `DamBaoTrongPhamViAsync(nhanVienId, HOP_DONG.QUAN_LY)` |
| Frontend usage | Chưa triển khai – `useFormHopDong` |

**7.2 Quy tắc nghiệp vụ** (02 §3, FR-HD-13, 14)
1. NV chưa từng có HĐ (không tính `DA_HUY`) và `TrangThai = ThuViec` ⇒ gợi ý `THU_VIEC`.
2. HĐ hiện hành là thử việc ⇒ gợi ý `XAC_DINH_THOI_HAN` (cho phép chọn `KHONG_XAC_DINH_THOI_HAN`).
3. Đếm XĐTH liên tiếp theo chuỗi `HopDongTruocId` (dừng khi gặp loại khác hoặc khoảng nghỉ > 0 ngày; thời vụ không tính): `< HD_XDTH_SO_LAN_TOI_DA` ⇒ XĐTH; `=` ⇒ `KHONG_XAC_DINH_THOI_HAN` và `loaiBiKhoa = [XAC_DINH_THOI_HAN]`, `lyDo = ['W6001']`.
4. Có `hopDongTruocId` (tái ký – FR-HD-13): `ngayHieuLucGoiY = HĐ trước.NgayHetHan + 1`; sao chép lương cơ bản, **lương hiệu quả**, lương đóng BH + phụ cấp **hiện áp dụng** của HĐ trước. Ở 3B chưa có phụ lục ⇒ lấy mức gốc của HĐ trước (*Suy luận* – 3D thay bằng `luongApDungTheoNgay`).
5. `luongToiThieuVung` = `LayLuongToiThieuVungAsync(ngayHieuLucGoiY)` (*Đã xác minh* có ở `LuongToiThieuVungService`); `soNgayThuViecToiDa = ThoiHanThuViec.SoNgayToiDa(chucDanh.TrinhDoYeuCau)` theo chức danh hiện tại của NV.

**7.3 / 7.4 Đầu vào**

| Field | .NET | GraphQL | Nullable | Required | Validation | Ý nghĩa |
|---|---|---|---:|---:|---|---|
| `nhanVienId` | `int` | `Int!` | Không | Có | Tồn tại, trong phạm vi, không `DaNghiViec` | NV lập HĐ |
| `hopDongTruocId` | `int?` | `Int` | Có | Không | Thuộc cùng NV, trạng thái `HIEU_LUC`/`HET_HAN` (hành động `TaiKy`) | Tái ký |

**7.5 Đầu ra `GoiYHopDong`** (04 §1, *Theo tài liệu*)

| Field | Kiểu | Nullable | Ý nghĩa |
|---|---|---:|---|
| `loaiGoiY` | `LoaiHopDong!` | Không | Loại gợi ý |
| `loaiBiKhoa` | `[LoaiHopDong!]!` | Không | Loại không được chọn |
| `lyDo` | `[String!]!` | Không | Mã thông báo W/E (vd `W6001`) |
| `hopDongHienHanh` | `HopDong` | Có | HĐ `HIEU_LUC` hiện tại (3B thường null – xem khái quát §2) |
| `soLanXacDinhThoiHanLienTiep` | `Int!` | Không | Đếm theo quy tắc 3 |
| `ngayHieuLucGoiY` | `LocalDate!` | Không | Hôm nay hoặc hết hạn HĐ trước + 1 |
| `ngayHetHanGoiY` | `LocalDate` | Có | Thử việc: + số ngày tối đa − 1; XĐTH: + 12 tháng − 1; KXĐTH: null |
| `soNgayThuViecToiDa` | `Int!` | Không | 60 / 30 / 6 |
| `luongToiThieuVung` | `Decimal!` | Không | Mức tháng tại `ngayHieuLucGoiY` |
| `luongHienApDung` | `LuongApDung` | Có | **Lệch phạm vi:** type `LuongApDung` thuộc 3D ⇒ 3B đề xuất trả thêm `luongCoBanGoiY`, `luongDongBaoHiemGoiY`, `phuCapGoiY` đơn giản (cần chốt – V-LAP-04) |

Bổ sung đề xuất (không có trong 04, cần duyệt): `luongHieuQuaGoiY: Decimal` (tái ký – L1), `mucGioToiThieuVung: Decimal!` để kiểm `TheoGio` (FR-HD-03), `chucDanhId`, `boPhanId` mặc định từ hồ sơ NV.

**7.6 Flow:** resolver → `GoiYHopDongService.LayAsync` → đọc `NhanVien` (+ `ChucDanh`) → `HopDong` của NV (`AsNoTracking`, không gồm `DaXoa`) → `IThamSoService` (`HD_XDTH_SO_LAN_TOI_DA`) → `ILuongToiThieuVungService` → map DTO. Chỉ đọc, không transaction.

**7.8 Quyền:** chỉ `HOP_DONG.QUAN_LY`; NV ngoài phạm vi ⇒ `KHONG_DU_QUYEN` (mã thực tế của `PhamViDuLieuService.MaLoiKhongDuQuyen`, *Đã xác minh*).

**7.10 Lỗi:** `KHONG_TIM_THAY` (E0012), `KHONG_DU_QUYEN` (đã có ánh xạ FE), `NHAN_VIEN_DA_NGHI_VIEC` (E2008 – xem V-LAP-05), `CHUYEN_TRANG_THAI_KHONG_HOP_LE` khi `hopDongTruocId` không ở trạng thái tái ký được.

**7.13 Test:** TC-HD-17 (tái ký: ngày = hết hạn + 1, sao chép lương/phụ cấp), TC-HD-18 (chuỗi XĐTH, thời vụ không tính, khoảng nghỉ cắt chuỗi), NV mới thử việc ⇒ `THU_VIEC`, NV ngoài phạm vi, NV đã nghỉ.

---

### API-HD-002 — `taoHopDongLaoDong`

**7.1 Định danh**

| Thuộc tính | Giá trị |
|---|---|
| Field | `taoHopDongLaoDong(input: TaoHopDongLaoDongInput!): TaoHopDongLaoDongPayload!` |
| Convention | `[UseMutationConvention(PayloadFieldName = "ketQua")]` + `[Error<LoiNghiepVu>]` – tham số rời, HotChocolate tự sinh `…Input` (*Đã xác minh* khuôn `CauHinhHopDongMutations.cs`) |
| Kết quả | `ketQua: KetQuaLuuHopDong { hopDong: HopDong!, canhBao: [String!]! }` (04 ghi "`HopDong` + `canhBao`" – cách đóng gói là *Suy luận*, cần chốt V-LAP-03) |
| Authorization | `HOP_DONG.QUAN_LY` + phạm vi NV |

**7.2 Quy tắc nghiệp vụ** – kiểm theo thứ tự, lỗi đầu tiên dừng (khuôn `KiemTraQuyetDinh`):

| # | Quy tắc | Nguồn | Mã lỗi BE → FE |
|---|---|---|---|
| R1 | NV tồn tại, trong phạm vi, không `DaNghiViec` | FR-HD-01 | `KHONG_TIM_THAY` E0012 · `KHONG_DU_QUYEN` · `NHAN_VIEN_DA_NGHI_VIEC` E2008 |
| R2 | Chức danh, bộ phận, loại phụ cấp tồn tại và **đang hoạt động**; phụ cấp không trùng loại; `soTien ≥ 0` | FR-PC-02, 01 §5.1 | `DU_LIEU_KHONG_HOP_LE` (+ tên trường) |
| R3 | `ngayKy ≤ ngayHieuLuc`; `ngayHetHan ≥ ngayHieuLuc` (CK sẵn có) | 01 §5.1 | `KHOANG_NGAY_KHONG_HOP_LE` E0011 |
| R4 | Thời hạn theo loại: thử việc ≤ `ThoiHanThuViec.SoNgayToiDa(TrinhDoYeuCau)` và bắt buộc ngày hết hạn; XĐTH > 0 và ≤ `HD_XDTH_THOI_HAN_TOI_DA_THANG` tháng; KXĐTH **không** có ngày hết hạn; thời vụ bắt buộc ngày hết hạn | FR-HD-02, BR-31, BR-33 | `THU_VIEC_VUOT_THOI_HAN` E6003 · `HOP_DONG_VUOT_THOI_HAN_TOI_DA` E6005 · `DU_LIEU_KHONG_HOP_LE` |
| R5 | BR-31: thử việc **một lần** cho một công việc = không có HĐ thử việc khác (trừ `DA_HUY`) cùng chức danh | BR-31 | `DA_THU_VIEC_CHUC_DANH` → E6035 (chốt Q2) |
| R6 | Thử việc: `luongChinhThucDuKien` (= **lương thỏa thuận** chính thức dự kiến) bắt buộc; `luongCoBan + luongHieuQua ≥ HD_TY_LE_LUONG_THU_VIEC % × luongChinhThucDuKien` (quyết định L3) | FR-HD-03, BR-32, L3 | `LUONG_THU_VIEC_DUOI_TY_LE` E6004 |
| R6b | `luongHieuQua ≥ 0` (mức chuẩn ứng với hệ số 1.0 – L1) | L1 | `DU_LIEU_KHONG_HOP_LE` |
| R7 | `luongCoBan > 0`; `luongDongBaoHiem ≥` mức tối thiểu vùng tại `ngayHieuLuc` (`TheoThang` so `MucThang`, `TheoGio` so `MucGio`) | FR-HD-03, BR-36 | `LUONG_DONG_BH_DUOI_TOI_THIEU_VUNG` E6007 |
| R8 | Loại XĐTH khi chuỗi đã đạt `HD_XDTH_SO_LAN_TOI_DA` | FR-HD-14, BR-33 | `VUOT_SO_LAN_HD_XAC_DINH_THOI_HAN` E6006 |
| R9 | Không chồng thời gian với HĐ `HIEU_LUC`/`DA_KY` khác của NV, trừ HĐ thay thế (`hopDongTruocId`) | FR-HD-04, BR-35 | `HOP_DONG_CHONG_THOI_GIAN` E6008 |
| R10 | `hopDongTruocId` (nếu có) thuộc cùng NV, trạng thái `HIEU_LUC`/`HET_HAN` | FR-HD-13 | `DU_LIEU_KHONG_HOP_LE` |
| W1 | `luongDongBaoHiem > luongCoBan + Σ phụ cấp tính BH` ⇒ **cảnh báo, không chặn** – lương hiệu quả **không** cộng vào vế phải (L2) | FR-HD-03, L2 | `LUONG_DONG_BH_VUOT_LUONG_CO_BAN` → W6002 (chốt Q5) |
| W2 | XĐTH là lần cuối được phép ⇒ cảnh báo W6001 (lần sau phải KXĐTH) | 05 §3.3 | W6001 |

Ghi chú tính toán (*Suy luận* – cần xác nhận):
- "Thời hạn thử việc" = `NgayHetHan − NgayHieuLuc + 1` ngày lịch (Q1).
- XĐTH "≤ 36 tháng" = `NgayHetHan ≤ NgayHieuLuc.AddMonths(36).AddDays(−1)`.
- Chồng thời gian dùng khoảng đóng `[NgayHieuLuc, COALESCE(NgayHetHan, max)]`.
- Mức tối thiểu vùng lấy theo vùng **hiện tại** của `ThongTinDonVi` (hàm 3A), không lưu vùng vào HĐ.

**7.4 Đầu vào** (04 §3 + 03 §3.1)

| Field | .NET | GraphQL | Nullable | Required | Default | Validation |
|---|---|---|---:|---:|---|---|
| `nhanVienId` | `int` | `Int!` | Không | Có | – | R1 |
| `loai` | `LoaiHopDong` | `LoaiHopDong!` | Không | Có | – | enum; R4, R8 |
| `hopDongTruocId` | `int?` | `Int` | Có | Không | null | R10 |
| `ngayKy` | `DateOnly` | `LocalDate!` | Không | Có | – | R3 (ngày ký **dự kiến**) |
| `ngayHieuLuc` | `DateOnly` | `LocalDate!` | Không | Có | – | R3 |
| `ngayHetHan` | `DateOnly?` | `LocalDate` | Có | Theo loại | null | R4 |
| `chucDanhId`, `boPhanId` | `int` | `Int!` | Không | Có | FE điền từ hồ sơ NV | R2 |
| `hinhThucTraLuong` | `HinhThucTraLuong` | `HinhThucTraLuong!` (`THEO_THANG`/`THEO_GIO`) | Không | Có | `THEO_THANG` | enum đang có C# (*Đã xác minh*), chưa lộ schema |
| `luongCoBan` | `decimal` | `Decimal!` | Không | Có | – | > 0, `decimal(18,2)` |
| `luongHieuQua` | `decimal` | `Decimal!` | Không | Có | 0 | R6b – mức chuẩn hệ số 1.0, **mới** (L1) |
| `luongChinhThucDuKien` | `decimal?` | `Decimal` | Có | Thử việc | null | R6 – lương thỏa thuận (cơ bản + hiệu quả) chính thức dự kiến |
| `luongDongBaoHiem` | `decimal` | `Decimal!` | Không | Có | FE = lương CB (không gồm lương hiệu quả – L2) | R7 |
| `phuCap` | `List<PhuCapInput>` | `[PhuCapInput!]!` | Không (có thể rỗng) | Có | `[]` | R2 |
| `phuCap[].loaiPhuCapId` | `int` | `Int!` | Không | Có | – | tồn tại, hoạt động, không trùng |
| `phuCap[].soTien` | `decimal` | `Decimal!` | Không | Có | – | ≥ 0 |
| `diaDiemLamViec`, `thoiGioLamViec` | `string?` | `String` | Có | Không | FE lấy `ThongTinDonVi.*MacDinh` | ≤ 300 |
| `ghiChu` | `string?` | `String` | Có | Không | null | ≤ 1000 (cột đang 1000 – *Đã xác minh*) |

Ngày là **ngày nghiệp vụ** (`date`/`DateOnly`/`LocalDate`, chuỗi `yyyy-MM-dd` ở FE – `sangLocalDate`), không múi giờ.

**7.5 Đầu ra:** `HopDong` (04 §1, mô tả đầy đủ ở [tra-cuu](tra-cuu-hop-dong-api-analysis.md#kiểu-hopdong)) với `trangThai = NHAP`, `nguonTao = THU_CONG` (hoặc `TAI_KY` khi có `hopDongTruocId` – *Suy luận*, V-LAP-06), `soHopDong`, `rowVersion`; `canhBao: [String!]!` mã W.

**7.6 Flow**
1. Resolver nhận tham số → `HopDongService.TaoAsync(lenh, ct)`.
2. `KiemTra.BatBuoc/TuyChon` chuỗi; tải NV, chức danh (kèm `TrinhDoYeuCau`), bộ phận, loại phụ cấp, chuỗi HĐ của NV.
3. `KiemTraHopDong` (lớp thuần, tách file, test đơn vị) chạy R3–R10 + W1–W2.
4. Tạo entity `HopDong` (`TrangThai = Nhap`, `NguonTao`), các `HopDongPhuCap` với `NgayHieuLuc = ngayHieuLuc`, ghi `LichSuXuLyHopDong` (`HanhDong` = tạo – xem V-LAP-07).
5. `IMaTuSinhService.LuuVoiMaTuSinhAsync`: sinh `SoHopDong` theo `HD_DINH_DANG_SO` rồi `SaveChanges` (trùng khóa ⇒ sinh lại 1 lần – D7). Một lần `SaveChanges` ⇒ atomic.
6. Trả DTO + cảnh báo; audit tự ghi qua `BaseEntity`.

**7.9 DB:** INSERT `HopDong`, `HopDongPhuCap` (unique `(HopDongId, LoaiPhuCapId, NgayHieuLuc)` lọc chưa xóa – *Đã xác minh*), `LichSuXuLyHopDong`; SELECT `NhanVien`, `ChucDanh`, `BoPhan`, `LoaiPhuCap`, `HopDong`, `ThamSoHeThong`, `LuongToiThieuVung`, `ThongTinDonVi`. Không ảnh hưởng hồ sơ NV ở 3B.

**Sinh số HĐ:** `IMaTuSinhService.SinhMaTiepTheoAsync(nguon, tienTo, soChuSo)` nhận **tiền tố + số chữ số** (*Đã xác minh*) ⇒ cần hàm tách mẫu `HD-{yyyy}-{00000}` thành tiền tố `HD-2026-` + 5 chữ số; nguồn mã dùng `IgnoreQueryFilters()` để không tái sử dụng số của HĐ xóa mềm (BR-01 M2). Năm lấy từ đâu – Q4.

**Hiển thị:** khung "Trước khi lưu" tính **lương thỏa thuận = cơ bản + hiệu quả** và tổng thu nhập dự kiến = thỏa thuận + phụ cấp (hệ số 1.0).

**7.11 Hợp đồng FE:** `useFormHopDong` (khuôn `useFormHoSo` + `useBanNhapForm` + `useHoiKhiRoiTrang` có sẵn) → `moPayload()`; `canhBao` hiện `WinInfoBar` warning; refetch `DanhSachHopDong`, `DemHopDongTheoTrangThai`, `HopDongCuaNhanVien`. Lỗi gắn trường (`MA_LOI_THEO_TRUONG`): E6003/E6005 → `ngayHetHan`, E6004 → `luongCoBan`, E6007 → `luongDongBaoHiem`, E6006 → `loai`, E6008 → `ngayHieuLuc`. Tiền dùng `WinNumberBox` + `docSoTien`.

**7.13 Test:** TC-HD-01…07, 18; TC-FE-01; thiếu quyền (GM/TBP gọi ⇒ lỗi auth); phụ cấp trùng loại; loại phụ cấp đã ngừng; sinh số đồng thời (2 lệnh cùng lúc ⇒ 2 số khác nhau).

---

### API-HD-003 — `capNhatHopDong`

| Thuộc tính | Giá trị |
|---|---|
| Field | `capNhatHopDong(input: CapNhatHopDongInput!)` – như API-HD-002 **trừ `nhanVienId`**, thêm `id: Int!`, `rowVersion: String!` |
| Quyền | `HOP_DONG.QUAN_LY` + phạm vi NV của HĐ |
| Kết quả | như API-HD-002 |

**Quy tắc:** HĐ tồn tại (E0012); `MayTrangThaiHopDong.DuocSua(TrangThai)` – chỉ `NHAP` (*Đã xác minh* hàm có sẵn) ⇒ ngược lại `HOP_DONG_KHONG_THE_SUA` E6010 (BR-38, TC-HD-08); `db.KiemTra(entity, rowVersion)` ⇒ `DU_LIEU_DA_THAY_DOI`; chạy lại toàn bộ R2–R10 (bỏ chính HĐ khỏi kiểm chồng thời gian / đếm chuỗi); giữ nguyên `SoHopDong`, `NguonTao`, `LyDoTraLai` (chỉ xóa khi trình lại – 02 §2).

**Phụ cấp:** thay toàn bộ danh sách phụ cấp của HĐ nháp (xóa mềm dòng cũ, thêm dòng mới cùng `NgayHieuLuc` mới) – *Suy luận*: unique lọc `ChuaXoa` cho phép; nếu `ngayHieuLuc` đổi thì các dòng phải đổi theo.

**Lịch sử:** ghi `CapNhat` (Nhap → Nhap).

**Test:** TC-HD-08; sửa với `rowVersion` cũ; sửa HĐ bị trả lại (giữ lý do trả lại hiển thị tới khi trình lại).

---

### API-HD-004 — `xoaHopDong`

| Thuộc tính | Giá trị |
|---|---|
| Field | `xoaHopDong(input: { id: Int!, rowVersion: String! })` – kết quả `ketQua: Boolean` (*Suy luận*, khuôn `xoa…` M2) |
| Quyền | `HOP_DONG.QUAN_LY` + phạm vi |

**Quy tắc:** chỉ `NHAP` ⇒ ngược lại `HOP_DONG_KHONG_THE_SUA` (FR-HD-05); xóa **mềm** (`DaXoa`) HĐ và `HopDongPhuCap` của HĐ; `LichSuXuLyHopDong` giữ nguyên; số HĐ không tái sử dụng. FE hỏi bằng `WinDialog` mã **Q6007** (05 §6), thành công toast mới (chưa có mã N – V-LAP-08).

**Khác biệt với Hủy:** xóa dùng cho bản nháp nhập nhầm (không còn trong danh sách); hủy (`DA_HUY`) giữ lại hồ sơ có lý do. Có cần cả hai không – V-LAP-09.

## 6. Ma trận quyền

| Vai trò | goiY / tạo / sửa / xóa | Phạm vi | Bằng chứng |
|---|---|---|---|
| HR | ✔ | Toàn KS | `VaiTroMacDinh`: `HOP_DONG.QUAN_LY` = `2T` (*Đã xác minh*) |
| GM, Admin, Kế toán, TBP, NV | ✖ | – | Không có `HOP_DONG.QUAN_LY` |

## 7. Ma trận trạng thái

| Hiện tại | Thao tác | Tiếp theo | Vai trò | API |
|---|---|---|---|---|
| (chưa có) | Tạo | `NHAP` | HR | API-HD-002 |
| `NHAP` | `CapNhat` | `NHAP` | HR | API-HD-003 |
| `NHAP` | Xóa mềm | (không còn) | HR | API-HD-004 |
| Khác `NHAP` | Sửa / xóa | ✖ `HOP_DONG_KHONG_THE_SUA` | – | – |

## 8. Hợp đồng Frontend (tóm tắt)

- `graphql/hopDong.ts`: fragment `HopDongFields` (dùng chung với tra cứu), `GoiYHopDong`, `TaoHopDongLaoDong`, `CapNhatHopDong`, `XoaHopDong`.
- `utils/formHopDong.ts` (thuần, unit test TC-FE-01): model chuỗi, `kiemTraHopDong(form, goiY)` trả `{ ma, thamSo }`, `ngayHetHanGoiY(loai, ngayHieuLuc, soNgayThuViec)`, `inputHopDong(form)`.
- Trang `FormHopDongView` theo khuôn `FormHoSoView` / `TrangFormCauHinh` (D11, không drawer); "Lưu & trình" = gọi tạo/sửa rồi `trinhDuyetHopDong`.
- Route `nhan-su/hop-dong/tao` (query `nhanVienId`, `hopDongTruocId`) và `nhan-su/hop-dong/:id(\\d+)/sua`, quyền `HOP_DONG.QUAN_LY`.

## 9. Vấn đề & câu hỏi cần xác nhận

> **Đã chốt 2026-12-23:** người dùng đồng ý mọi đề xuất trong bảng dưới; nội dung đã cập nhật vào PRD v0.7 và 01–07.

| ID | Vấn đề / câu hỏi | Mức | Ảnh hưởng | Bằng chứng | Đề xuất |
|---|---|---|---|---|---|
| Q1 | Thử việc 6 ngày: ngày làm việc hay ngày lịch? | High | Sai luật nếu hiểu sai | `ThoiHanThuViec.cs` ghi "6 ngày làm việc"; 01 FR-HD-02 ghi "6" | Ngày lịch (chặt hơn) |
| Q2 | BR-31 "thử việc một lần cho một công việc" – điều kiện chặn? | High | Có thể chặn nhầm khi NV chuyển vị trí | 01 BR-31; 04 §9 chưa có mã lỗi | Chặn khi đã có HĐ thử việc khác `DA_HUY` cùng chức danh; cấp mã mới |
| Q3 | Nhận biết HĐ thay thế cho phép chồng thời gian | High | Ảnh hưởng 3C (chấm dứt HĐ cũ) | FR-HD-04 | `hopDongTruocId` = HĐ bị chồng |
| Q4 | Năm trong số HĐ; reset theo năm? | Medium | Định dạng số | 02 §3, tham số `HD_DINH_DANG_SO` | Năm tạo nháp, reset theo năm |
| Q5 | Mã cảnh báo W1 | Medium | FE không có mã hiển thị | 05 §6 đã có W6002 (ghi nhầm "chỉ có W6001") | W6002 – đã chốt |
| V-LAP-03 | Payload tạo/sửa: 04 ghi "`HopDong` + `canhBao`" – cần một type kết quả | Medium | Hình dạng FE | 04 §3 | `KetQuaLuuHopDong { hopDong, canhBao }` |
| V-LAP-04 | `goiYHopDong.luongHienApDung: LuongApDung` thuộc 3D | Medium | Không có ở 3B | 04 §1; 06 (3D) | 3B trả trường gợi ý đơn giản; 3D bổ sung `LuongApDung` |
| V-LAP-05 | 04 §9 gán `NHAN_VIEN_DA_NGHI_VIEC` → E6002, FE đã ánh xạ toàn cục → E2008 | Low | Một mã BE chỉ ánh xạ được một mã FE | `frontend/src/i18n/maThongBao.ts:51` | Dùng lại E2008, bỏ E6002 |
| V-LAP-06 | `nguonTao` khi tái ký: `TAI_KY` hay `THU_CONG`? | Low | Báo cáo nguồn | 03 §2 có `TaiKy 5` | `TAI_KY` khi có `hopDongTruocId` |
| V-LAP-07 | `HanhDongHopDong` không có giá trị "Tạo" ⇒ lịch sử tạo ghi gì? | Low | Dòng đầu timeline | `HanhDongHopDong.cs` (1–12) | Ghi `CapNhat` với `TuTrangThai = null` (khuôn `LichSuTuyenDung` cho phép `truoc` null) |
| V-LAP-08 | Chưa có mã N cho xóa HĐ nháp | Low | Toast | 05 §6 | Cấp N6021 |
| V-LAP-09 | Xóa nháp và Hủy nháp trùng mục đích? | Low | Thao tác thừa | FR-HD-05, FR-HD-09 | Giữ cả hai: xóa = nhập nhầm, hủy = có lý do lưu vết |
| V-LAP-10 | `TheoGio`: so mức giờ – `goiYHopDong` cần trả `mucGioToiThieuVung` | Medium | FE không kiểm được | 04 §1 chỉ có `luongToiThieuVung` | Thêm trường |
| L1–L4 | Cơ cấu lương thỏa thuận = cơ bản + hiệu quả (quyết định người dùng 2026-12-23) – chưa có trong 01/03/04 | High | Thêm cột, trường API, đổi BR-32 | [khái quát §8a](khai-quat-chuc-nang-dot-3b.md#8a-cơ-cấu-lương-thỏa-thuận-bổ-sung-2026-12-23--quyết-định-người-dùng) | Duyệt sửa PRD §4.2, 01, 03, 04 rồi mới tạo migration |
| Q10 | HĐ theo giờ có lương hiệu quả? | Medium | Kiểm R6 | – | Có, mức tháng |
| V-LAP-11 | Mô tả payload lỗi trong 04 (`errors { ma thongDiep truong }`) khác code (`loi { … on LoiNghiepVu { ma message } }`) | Low | Tài liệu sai | `graphql/cauHinhHopDong.ts`, `CauHinhHopDongMutations.cs` | Theo code; cập nhật 04 |

## 10. Bằng chứng

| Kết luận | Nguồn | Trạng thái |
|---|---|---|
| Chưa có API HĐ | `grep` `backend/schema.graphql`, `Api/GraphQL/**` | Đã xác minh |
| Entity `HopDong`, CK thời hạn, unique HĐ hiệu lực, unique số HĐ | `Domain/Entities/HopDong/HopDong.cs`, `Infrastructure/Data/Configurations/HopDongConfiguration.cs` | Đã xác minh |
| Chỉ `NHAP` được sửa | `Domain/Common/MayTrangThaiHopDong.cs` (`DuocSua`) | Đã xác minh |
| Thời hạn thử việc theo trình độ | `Domain/Common/ThoiHanThuViec.cs`, `ChucDanh.TrinhDoYeuCau` | Đã xác minh |
| Sinh mã tiền tố + số, thử lại khi trùng | `Application/Common/MaTuSinhService.cs` | Đã xác minh |
| Tham số `HD_*` | `Domain/Common/MaThamSo.cs`, `Seed/ThamSoMacDinh.cs` | Đã xác minh |
| Lương tối thiểu vùng theo ngày | `Services/HopDongLaoDong/LuongToiThieuVungService.cs` | Đã xác minh |
| BR-31…36, mã E6003–E6008 | 01 §4, 04 §9 | Theo tài liệu |
| Lương thỏa thuận = cơ bản + hiệu quả, 85% trên thỏa thuận, BH trên lương cơ bản | Quyết định người dùng 2026-12-23 (L1–L3) | Đã xác nhận nghiệp vụ, chưa có trong code / 01–04 |
| Cách tính thời hạn, phụ cấp khi sửa, payload kết quả | – | Suy luận |
