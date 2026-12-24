# Phân tích API – Tra cứu hợp đồng (Đợt 3B)

## 1. Thông tin tài liệu

| Thuộc tính | Giá trị |
|---|---|
| Module / chức năng | M3 – Danh sách, đếm tab, chi tiết, tóm tắt, HĐ của NV, HĐ của tôi, HĐ hiện hành trên NV |
| Mã tài liệu | M3-3B-API-TRACUU |
| Phiên bản / ngày | v0.1 – 2026-12-23 |
| Trạng thái | **Approved** 2026-12-23 |
| Người lập | Claude Code |
| Task | B3B.3, F3B.1, F3B.3 · FR-HD-16…18, FR-CN-01, FR-TH-04 (một phần) · BR-44 |

## 2. Tổng quan

- **Mục đích:** HR / GM / Kế toán / TBP / NV xem HĐ đúng phạm vi dữ liệu, đúng quyền xem lương.
- **Cơ cấu lương:** lương thỏa thuận = lương cơ bản + lương hiệu quả (L1–L3, [khái quát §8a](khai-quat-chuc-nang-dot-3b.md)); mọi trường lương cùng bị ẩn theo BR-44.
- **Hai lớp quyền:** (1) **bản ghi** theo `HOP_DONG.XEM` + phạm vi (T/B/C) qua `IPhamViDuLieuService`; (2) **trường lương** theo `HOP_DONG.XEM_LUONG` + phạm vi – thiếu quyền ⇒ `anLuong = true`, `luongCoBan / luongDongBaoHiem / luongChinhThucDuKien = null`, `phuCap = []` (BR-44). Ẩn ở **resolver / service**, không chỉ ở UI.
- **Ngoài phạm vi 3B:** `luongApDung*`, `phuLuc`, `lichSuIn`, `banScan`, `nguoiKyDaiDien`, `hopDongSapHetHan` – các trường này có trong type `HopDong` (04 §1) nhưng do 3C/3D cung cấp; 3B **không lộ** chúng (hoặc trả rỗng – V-TC-01).

## 3. Danh sách API

| Mã | API | Loại | Mục đích | Quyền | Trạng thái |
|---|---|---|---|---|---|
| API-HD-201 | `danhSachHopDong` | Query, cursor | Danh sách + lọc + tìm | `HOP_DONG.XEM` (phạm vi) | **Planned** |
| API-HD-202 | `demHopDongTheoTrangThai` | Query | Số lượng theo tab | như 201 | **Planned** |
| API-HD-203 | `chiTietHopDong(id)` | Query | Chi tiết + `hanhDongDuocPhep` + `lichSuXuLy` | `HOP_DONG.XEM` (phạm vi) hoặc chính NV | **Planned** |
| API-HD-204 | `tomTatHopDong(id)` | Query | Payload nhẹ cho drawer | như 203 | **Planned** |
| API-HD-205 | `hopDongCuaNhanVien(nhanVienId)` | Query | Tab "Hợp đồng" hồ sơ NV | `HOP_DONG.XEM` (phạm vi) | **Planned** |
| API-HD-206 | `hopDongCuaToi` | Query | HĐ của tôi | đăng nhập + liên kết NV | **Planned** |
| API-HD-207 | `NhanVien.hopDongHienHanh` | Field (DataLoader) | HĐ `HIEU_LUC` của NV | như quyền xem HĐ | **Planned** |

Source dự kiến: `Api/GraphQL/Queries/HopDongQueries.cs`, `Types/HopDongType.cs` (ẩn trường, DataLoader `nhanVien`, `chucDanh`, `boPhan`), `Application/Services/HopDongLaoDong/HopDongTruyVanService.cs` (khuôn `QuyetDinhTruyVanService`, *Đã xác minh*).

## <a id="kiểu-hopdong"></a>4. Kiểu `HopDong` dùng trong 3B

| Field | GraphQL | Nullable | Nguồn | Ghi chú |
|---|---|---:|---|---|
| `id` | `Int!` | Không | `HopDong.Id` | |
| `soHopDong` | `String!` | Không | cột | |
| `nhanVien` | `NhanVien!` (hoặc `NhanVienTomTat`) | Không | DataLoader `INhanVienTomTatTheoIdDataLoader` (đã dùng ở 3A) | V-TC-02 |
| `loai` | `LoaiHopDong!` | Không | enum | **mới lộ ra schema** – FE thay union tạm trong `utils/hopDong.ts` |
| `trangThai` | `TrangThaiHopDong!` | Không | enum | như trên |
| `nguonTao` | `NguonTaoHopDong!` | Không | cột mới | |
| `ngayKy`, `ngayHieuLuc` | `LocalDate!` | Không | `date` | `ngayKy` = dự kiến trước `DA_KY` |
| `ngayHetHan` | `LocalDate` | Có | | null với KXĐTH |
| `chucDanh`, `boPhan` | type tóm tắt | Không | DataLoader | |
| `hinhThucTraLuong` | `HinhThucTraLuong!` | Không | enum mới lộ | |
| `anLuong` | `Boolean!` | Không | tính | true khi thiếu `XEM_LUONG` |
| `luongCoBan`, `luongDongBaoHiem`, `luongChinhThucDuKien` | `Decimal` | **Có** | cột | null khi `anLuong` (dù DB non-null) |
| `luongHieuQua` | `Decimal` | **Có** | cột mới (L1) | mức chuẩn hệ số 1.0; null khi `anLuong` |
| `luongThoaThuan` | `Decimal` | **Có** | tính = cơ bản + hiệu quả | null khi `anLuong` |
| `phuCap` | `[HopDongPhuCap!]!` | Không | `HopDongPhuCap` gốc (`PhuLucHopDongId IS NULL`) | `[]` khi `anLuong` |
| `diaDiemLamViec`, `thoiGioLamViec`, `ghiChu` | `String` | Có | cột mới | |
| `hopDongTruoc` | `HopDong` | Có | `HopDongTruocId` | chỉ id + số HĐ đủ dùng (V-TC-03) |
| `soLanXacDinhThoiHanLienTiep` | `Int!` | Không | tính theo chuỗi | |
| `nguoiDuyet` | `NguoiDungTomTat` | Có | `NguoiDuyetId` | |
| `ngayDuyet` | `DateTime` | Có | `datetime2` UTC | |
| `lyDoTraLai`, `lyDoHuy` | `String` | Có | cột mới | |
| `lichSuXuLy` | `[LichSuXuLyHopDong!]!` | Không | bảng mới | chỉ ở chi tiết |
| `hanhDongDuocPhep` | `[HanhDongHopDong!]!` | Không | máy trạng thái ∩ quyền | |
| `rowVersion` | `String!` | Không | base64 | |

`HopDongPhuCap`: `loaiPhuCap { id ma ten chiuThue tinhBaoHiem cachTinh }`, `soTien: Decimal!`, `ngayHieuLuc: LocalDate!`.

## 5. Chi tiết

### API-HD-201 — `danhSachHopDong`

**Đầu vào** – 04 thiết kế `boLoc: BoLocHopDongInput`; code M2 dùng **tham số rời** (vd `danhSachQuyetDinh(timKiem, loai, trangThai, …)`, *Đã xác minh*). Đề xuất theo code (V-TC-04):

| Tham số | GraphQL | Nullable | Ý nghĩa / validation |
|---|---|---:|---|
| `timKiem` | `String` | Có | Số HĐ / họ tên / mã NV, **không dấu** (`ChuoiTiengViet`) |
| `trangThai` | `[TrangThaiHopDong!]` | Có | Tab; null = tất cả |
| `loai` | `[LoaiHopDong!]` | Có | |
| `boPhanId` | `Int` | Có | Phải trong phạm vi (ngoài ⇒ rỗng) |
| `nhanVienId` | `Int` | Có | |
| `sapHetHanTrongNgay` | `Int` | Có | Tab "Sắp hết hạn": `HIEU_LUC` và `NgayHetHan ≤ hôm nay + n`; mặc định FE = `HD_CANH_BAO_HET_HAN_NGAY` |
| `first`, `after` | cursor | – | `[UsePaging(IncludeTotalCount = true, DefaultPageSize = 25, MaxPageSize = 100)]` như M2 |

**Sắp xếp:** `NgayHieuLuc` giảm dần, rồi `Id` giảm dần (ổn định khi phân trang) – *Suy luận* theo khuôn QĐ.

**Phạm vi:** `LayBoPhanTrongPhamViAsync(HOP_DONG.XEM)` (null = toàn KS) ⇒ lọc `BoPhanId` **của HĐ** hay **của NV hiện tại**? – V-TC-05 (đề xuất: bộ phận hiện tại của NV, khớp cách M2 lọc hồ sơ). Phạm vi C (NV) ⇒ chỉ HĐ của mình và áp luật FR-CN-01.

**Tab đề xuất (05 §2):** Tất cả · Nháp · Chờ duyệt · Chờ ký · Hiệu lực · Sắp hết hạn · Đã kết thúc (`HET_HAN`, `CHAM_DUT`, `DA_HUY`).

### API-HD-202 — `demHopDongTheoTrangThai`
Cùng bộ lọc trừ `trangThai`; trả `[SoLuongHopDongTheoTrangThai { trangThai, soLuong }]` (khuôn `soLuongQuyetDinh`) + số "Sắp hết hạn" (đề xuất trường riêng `sapHetHan: Int!` – V-TC-06). Một truy vấn `GROUP BY`.

### API-HD-203 — `chiTietHopDong(id: Int!)`
- Tải HĐ (`AsNoTracking`, projection); kiểm phạm vi (`DamBaoTrongPhamViAsync`) **hoặc** NV là chủ HĐ.
- Chủ HĐ (không có phạm vi rộng hơn) không xem được `NHAP`, `CHO_DUYET`, `DA_HUY` ⇒ `KHONG_DU_QUYEN` (04 §2) – TC-CN-01 / FR-CN-01.
- `hanhDongDuocPhep`: lấy hành động hợp lệ từ `MayTrangThaiHopDong.May` tại trạng thái hiện tại, giữ hành động người gọi có quyền: QUAN_LY → `CAP_NHAT, TRINH_DUYET, THU_HOI, HUY` (+ `IN_TRINH_KY, XAC_NHAN_DA_KY, KICH_HOAT, CHAM_DUT, TAI_KY` từ 3C/3D); DUYET → `DUYET, TRA_LAI`. 3B chỉ trả hành động đã có API (V-TC-07).
- Không tìm thấy ⇒ `KHONG_TIM_THAY` (E0012).

### API-HD-204 — `tomTatHopDong(id: Int!)`
Như 203 nhưng không có `lichSuXuLy`; drawer cần: số HĐ, NV (mã, tên, bộ phận), loại, `soLanXacDinhThoiHanLienTiep` / tối đa, thời hạn, trạng thái, lương (ẩn theo BR-44), tổng phụ cấp, tiến trình. "Phụ lục gần nhất" (FR-HD-17) – 3D. Đề xuất **không** tạo type riêng: FE dùng fragment nhỏ trên cùng `chiTietHopDong` (V-TC-08) để giảm API.

### API-HD-205 — `hopDongCuaNhanVien(nhanVienId: Int!)`
Danh sách (không phân trang) HĐ của NV, mới nhất trước; quyền `HOP_DONG.XEM` + `DamBaoTrongPhamViAsync(nhanVienId)`. Dùng cho tab "Hợp đồng" của `ChiTietNhanVienView` (hiện là `WinEmptyState` "Sắp có" gắn cứng tiếng Việt – *Đã xác minh* dòng 121–122) + nút "Lập HĐ" / "Tái ký" (chỉ khi có `HOP_DONG.QUAN_LY`).

### API-HD-206 — `hopDongCuaToi`
Không tham số; `user.NhanVienId` null ⇒ danh sách rỗng (khuôn `quyetDinhCuaToi`). Loại `NHAP`, `CHO_DUYET`, `DA_HUY`. Lương hiển thị theo `XEM_LUONG` phạm vi C (NV có `6C` – *Đã xác minh* seed 3A). Quyền: 04 ghi "đăng nhập, có NV"; khuôn M2 dùng `[Authorize(Policy = …Xem)]` – đề xuất `HOP_DONG.XEM` (NV có `6C`) cho thống nhất (V-TC-09).

### API-HD-207 — `NhanVien.hopDongHienHanh`
Trường mới trên type `NhanVien` (04 §8): HĐ `HIEU_LUC` duy nhất (unique index đảm bảo), DataLoader theo `NhanVienId`. Trả null khi người gọi không có quyền xem HĐ của NV đó (*Suy luận* – V-TC-10). Ở 3B luôn null với dữ liệu tạo qua UI (chưa có kích hoạt).

## 6. Ma trận quyền & dữ liệu

| Vai trò | Danh sách / chi tiết | Phạm vi | Thấy lương | Trạng thái thấy được | Bằng chứng |
|---|---|---|---|---|---|
| HR | ✔ | T | ✔ | Tất cả | seed `HOP_DONG.XEM` 2T, `XEM_LUONG` 2T |
| GM | ✔ | T | ✔ | Tất cả | 5T / 5T |
| Kế toán | ✔ | T | ✔ | Tất cả | 4T / 4T |
| Admin | ✔ | T | ✔ | Tất cả | 1T / 1T |
| TBP | ✔ | B | ✖ | Tất cả? – **Q6** | 3B, không có `XEM_LUONG` |
| NV | Chỉ của mình | C | ✔ (của mình) | Trừ `NHAP`, `CHO_DUYET`, `DA_HUY` | 6C / 6C |

## 7. Lỗi

| Trường hợp | Mã BE | Mã FE |
|---|---|---|
| HĐ không tồn tại | `KHONG_TIM_THAY` | E0012 |
| Ngoài phạm vi / NV xem HĐ người khác / NV xem nháp của mình | `KHONG_DU_QUYEN` | (đã ánh xạ) |
| Thiếu `HOP_DONG.XEM` | lỗi auth | (chung) |

## 8. Hợp đồng Frontend

- `graphql/hopDong.ts`: fragment `HopDongFields` (danh sách / tóm tắt), `HopDongChiTietFields` (+ `lichSuXuLy`, `hanhDongDuocPhep`); query `DanhSachHopDong`, `DemHopDongTheoTrangThai`, `ChiTietHopDong`, `HopDongCuaNhanVien`, `HopDongCuaToi`.
- `composables/useHopDong.ts` (danh sách, đếm, "tải thêm" cursor như M2), `useChiTietHopDong.ts`.
- `HopDongView` + `BangHopDong` (cột lương hiển thị **lương thỏa thuận**, ẩn khi mọi dòng `anLuong`; tiền qua `dinhDangTien`, canh phải `tabular-nums`), `TomTatHopDongDrawer` (chỉ đọc – D11), `ChiTietHopDongView` (tab Thông tin / Lịch sử ở 3B; "Lương & phụ lục", "Bản in" ở 3C/3D), `TabHopDongNhanVien`, `ca-nhan/HopDongCuaToiView`.
- Menu: bỏ `sapCo` của `nhan-su.hop-dong`; thêm "Hợp đồng của tôi" nhóm Cá nhân (`ca-nhan/hop-dong`).
- `utils/hopDong.ts`: thay union tạm bằng type codegen (đã ghi ở TIEN_DO 3A).

## 9. Test đề xuất

TC-HD-16 (phạm vi), TC-HD-20 (TBP: chỉ F&B, `anLuong = true`, `luongCoBan = null`), TC-HD-21 (`hanhDongDuocPhep`), TC-CN-01; NV xem HĐ người khác ⇒ `KHONG_DU_QUYEN`; tìm không dấu ("nguyen thi lan"); phân trang ổn định 2 trang; đếm tab khớp tổng.

## 10. Vấn đề & câu hỏi

> **Đã chốt 2026-12-23:** người dùng đồng ý mọi đề xuất trong bảng dưới; nội dung đã cập nhật vào PRD v0.7 và 01–07.

| ID | Vấn đề | Mức | Đề xuất |
|---|---|---|---|
| Q6 | TBP có thấy HĐ `NHAP`/`CHO_DUYET` của bộ phận? | Medium | Không – chỉ từ `CHO_KY` |
| V-TC-01 | Trường 3C/3D trong type `HopDong` (04 §1) | Low | 3B không khai báo; thêm dần theo đợt |
| V-TC-02 | `nhanVien: NhanVien!` đầy đủ hay type tóm tắt? Type `NhanVien` có trường nhạy cảm theo quyền riêng | Medium | Dùng type tóm tắt (như `NguoiKyDaiDien.nhanVien` ở 3A) |
| V-TC-03 | `hopDongTruoc: HopDong` đệ quy | Low | Cho phép, FE chỉ lấy `id soHopDong` |
| V-TC-04 | 04 `boLoc: BoLocHopDongInput` khác khuôn tham số rời đang dùng | Low | Theo khuôn code |
| V-TC-05 | Phạm vi bộ phận theo HĐ hay theo NV hiện tại | Medium | Theo NV hiện tại |
| V-TC-06 | Số "Sắp hết hạn" trong đếm tab | Low | Trường riêng `sapHetHan` |
| V-TC-07 | `hanhDongDuocPhep` ở 3B chỉ gồm hành động có API | Low | Đồng ý; mở rộng theo đợt |
| V-TC-08 | Có cần query riêng `tomTatHopDong`? | Low | Bỏ, dùng `chiTietHopDong` với fragment nhỏ (cần duyệt vì khác 04) |
| V-TC-09 | Quyền `hopDongCuaToi`: chỉ đăng nhập hay `HOP_DONG.XEM` | Low | `HOP_DONG.XEM` (NV có 6C) |
| V-TC-10 | `hopDongHienHanh` khi người gọi không có quyền | Medium | Trả null |

## 11. Bằng chứng

| Kết luận | Nguồn | Trạng thái |
|---|---|---|
| Khuôn danh sách cursor + đếm tab + "của tôi" | `Api/GraphQL/Queries/QuyetDinhQueries.cs` | Đã xác minh |
| Lọc phạm vi | `Services/PhanQuyen/PhamViDuLieuService.cs` | Đã xác minh |
| Ma trận `HOP_DONG.XEM`, `XEM_LUONG` | `Seed/VaiTroMacDinh.cs`, 03 §6 | Đã xác minh |
| Tab HĐ hồ sơ NV đang là chỗ giữ | `frontend/src/views/nhan-su/ChiTietNhanVienView.vue:121` | Đã xác minh |
| DataLoader NV tóm tắt | `Types/CauHinhHopDongTypes.cs` | Đã xác minh |
| Ẩn lương `anLuong` | 01 BR-44, 04 §1 | Theo tài liệu |
