# Phân tích API – Mẫu văn bản & trộn dữ liệu (đợt 3C)

## 5.1 Thông tin tài liệu

| Thuộc tính | Giá trị |
|---|---|
| Module / chức năng | 3 – Hợp đồng lao động / Quản lý mẫu văn bản .docx, danh mục trường trộn, xem trước |
| Mã tài liệu | AN-M3-3C-01 |
| Phiên bản / ngày | v0.1 – 2026-12-23 |
| Trạng thái | **Draft** – chờ review |
| Người lập | Claude Code |
| Phạm vi khảo sát | `develop` working tree 2026-12-23 |
| Liên quan | 01 FR-MAU-01…07, BR-40, NFR-32/34/35 · 02 §4 · 03 §3.5, §7 · 04 §1, §2, §5, §6, §7, §9 · 05 §3.7 · 06 B3C.0–B3C.2, F3C.1, D3C.1 · 07 TC-MAU-01…07, TC-IN-02…04 · [khái quát 3C](khai-quat-chuc-nang-dot-3c.md) |

## 5.2 Tổng quan

- **Mục đích**: HR / Admin quản lý mẫu Word (.docx) có trường `{{…}}`; hệ thống kiểm tra mẫu khi tải, giữ phiên bản, chọn mẫu mặc định theo (loại văn bản, loại HĐ) để in (D4, D6).
- **Người dùng**: quyền `MAU_VAN_BAN.QUAN_LY` (Admin, HR); HR (`HOP_DONG.QUAN_LY`) được **đọc** danh sách mẫu để chọn khi in.
- **Điều kiện**: thông tin đơn vị và người ký đã cấu hình (3A) để xem trước có dữ liệu.
- **Ngoài phạm vi**: mẫu quyết định; sửa nội dung mẫu trên web (HR sửa trong Word rồi tải phiên bản mới).
- **Hiện trạng**: *Đã xác minh* – chưa có entity, service, GraphQL, package OpenXML. Enum `LoaiVanBan` có. Mọi API dưới đây **Planned**.

## 5.3 Quy trình

```mermaid
sequenceDiagram
    actor HR
    participant FE as Trang mẫu văn bản
    participant API as GraphQL / TepEndpoints
    participant S as MauVanBanService
    participant T as TronVanBanService
    participant L as ILuuTruTep
    HR->>FE: chọn .docx + tên, loại, mặc định
    FE->>API: taiLenMauVanBan(input, tep: Upload)
    API->>S: kiểm quyền MAU_VAN_BAN.QUAN_LY
    S->>S: đuôi .docx, ≤ TEP_DUNG_LUONG_MB
    S->>T: PhanTich(stream) – mở OpenXML, chuẩn hóa run, quét {{…}}
    T-->>S: trường hợp lệ / lạ / lỗi vòng lặp
    S->>L: lưu tệp đã chuẩn hóa (mau-van-ban/…)
    S->>S: MauVanBan + PhienBan 1 (+ bỏ mặc định mẫu cũ cùng nhóm)
    S-->>FE: MauVanBan + canhBao [W6003 …]
    FE-->>HR: N6012, hiện trường lạ
```

## 5.4 Danh sách API

| Mã | Tên API | Loại | Mục đích | Quyền | Trạng thái | Vị trí dự kiến |
|---|---|---|---|---|---|---|
| API-MAU-201 | `danhSachMauVanBan` | Query | Danh sách mẫu (lọc loại, trạng thái) | `HOP_DONG.QUAN_LY` **hoặc** `MAU_VAN_BAN.QUAN_LY` (kiểm ở service – như `NguoiKyDaiDienService.DanhSachAsync`) | Planned | `Api/GraphQL/Queries/MauVanBanQueries.cs` |
| API-MAU-202 | `chiTietMauVanBan` | Query | Mẫu + phiên bản + trường | `MAU_VAN_BAN.QUAN_LY` | Planned | như trên |
| API-MAU-203 | `truongTronMauVanBan` | Query | Danh mục trường theo loại văn bản | `HOP_DONG.QUAN_LY` hoặc `MAU_VAN_BAN.QUAN_LY` | Planned | như trên |
| API-MAU-211 | `taiLenMauVanBan` | Mutation | Tạo mẫu + phiên bản 1 | `MAU_VAN_BAN.QUAN_LY` | Planned | `Mutations/MauVanBanMutations.cs` |
| API-MAU-212 | `taiLenPhienBanMauVanBan` | Mutation | Phiên bản +1 | `MAU_VAN_BAN.QUAN_LY` | Planned | như trên |
| API-MAU-213 | `capNhatMauVanBan` | Mutation | Sửa tên, loại HĐ, ghi chú | `MAU_VAN_BAN.QUAN_LY` | Planned | như trên |
| API-MAU-214 | `datMauVanBanMacDinh` | Mutation | Đặt mặc định trong nhóm | `MAU_VAN_BAN.QUAN_LY` | Planned | như trên |
| API-MAU-215 | `doiTrangThaiMauVanBan` | Mutation | Ngừng / dùng lại | `MAU_VAN_BAN.QUAN_LY` | Planned | như trên |
| API-MAU-216 | `xoaMauVanBan` | Mutation | Xóa mềm mẫu chưa từng in | `MAU_VAN_BAN.QUAN_LY` | Planned | như trên |
| API-MAU-217 | `xemTruocMauVanBan` | Mutation | Trộn thử, watermark, không ghi lịch sử | `MAU_VAN_BAN.QUAN_LY` | Planned | như trên |
| API-MAU-221 | `GET /tep/mau-van-ban/{phienBanId}` | REST (tệp) | Tải tệp mẫu một phiên bản | `MAU_VAN_BAN.QUAN_LY` | Planned | `NguonTepMauVanBan : INguonTep` |
| API-MAU-222 | `GET /tep/mau-khoi-dau/{loaiVanBan}` | REST (tệp) | .docx khởi đầu sinh từ danh mục trường | `MAU_VAN_BAN.QUAN_LY` | Planned – **đổi route** so với 04 §6 (Q-MAU-03) | `NguonTepMauKhoiDau` |

Không có REST CRUD (đúng `graphql-api.md`). `xemTruocMauVanBan` là mutation vì sinh tệp tạm (04 §5).

## 5.5 Phân tích chi tiết

### API-MAU-201 — `danhSachMauVanBan`

| 7.x | Nội dung |
|---|---|
| 7.2 Nghiệp vụ | Bảng 05 §3.7; trang in dùng để chọn mẫu (lọc `dangHoatDong: true`, `loaiVanBan`, `loaiHopDong` – mẫu có `loaiHopDong = null` áp mọi loại) |
| 7.4 Input | `loaiVanBan: LoaiVanBan` (null = tất cả), `loaiHopDong: LoaiHopDong` (null = không lọc; khi lọc trả cả mẫu áp mọi loại), `dangHoatDong: Boolean` (null = tất cả) |
| 7.5 Output | `[MauVanBan!]!` (04 §1): `id`, `ten`, `loaiVanBan`, `loaiHopDong`, `laMacDinh`, `dangHoatDong`, `phienBanHienTai`, `soLanDaIn: Int!` (đếm `LichSuInVanBan` qua phiên bản), `ghiChu`, `rowVersion`; `phienBan` chỉ nạp ở chi tiết |
| 7.6 Flow | Resolver `[Authorize]` → service kiểm "HOP_DONG.QUAN_LY hoặc MAU_VAN_BAN.QUAN_LY" (`KHONG_DU_QUYEN`) → `AsNoTracking` projection, sắp `LoaiVanBan, LoaiHopDong, LaMacDinh desc, Ten` |
| 7.12 Phân trang | Không – số mẫu nhỏ (< 50) |
| 7.13 Test | Lọc loại HĐ trả cả mẫu chung; NV / TBP → lỗi quyền |

### API-MAU-202 — `chiTietMauVanBan(id: Int!)`
Trả `MauVanBan` + `phienBan: [MauVanBanPhienBan!]!` giảm dần (`phienBan`, `tenFile`, `kichThuoc: Long!`, `ngayTao: DateTime!` UTC, `nguoiTao`, `truongHopLe`, `truongKhongNhanDien`, `ghiChuThayDoi` – đọc từ JSON `DanhSachTruong`). Không tồn tại ⇒ `KHONG_TIM_THAY` (E0012). Quyền `MAU_VAN_BAN.QUAN_LY` (attribute).

### API-MAU-203 — `truongTronMauVanBan(loaiVanBan: LoaiVanBan!)`
Trả `[TruongTron!]!` (`ma`, `nhom`, `moTa`, `viDu`, `batBuoc`, `laVongLap`, `dinhDangHoTro`) từ **danh mục trong code** `DanhMucTruongTron` (06 B3C.1 – nguồn sự thật, không lưu DB). `HopDong` ⇒ nhóm `DonVi, NguoiKy, NLD, HD, #PhuCap, HeThong`; `PhuLuc` ⇒ thêm `PL`, `#PL.PhuCap`. `moTa` là **khóa i18n** FE (`hopDong.truongTron.<ma>`), không trả câu chữ (BE trả mã). Danh mục đề xuất chỉnh: §5.10 Q-MAU-01.

### API-MAU-211 — `taiLenMauVanBan`

| 7.x | Nội dung |
|---|---|
| 7.3 Gọi | `mutation TaiLenMauVanBan($input: TaiLenMauVanBanInput!)` – multipart (`Upload` đã bật – *Đã xác minh* `HoSoDinhKemMutations` nhận `IFile`) |
| 7.4 Input | `ten: String!` (≤ 200, trim, bắt buộc) · `loaiVanBan: LoaiVanBan!` · `loaiHopDong: LoaiHopDong` (null = mọi loại; phải null khi `PHU_LUC`) · `laMacDinh: Boolean!` · `ghiChu: String` (≤ 1000) · `tep: Upload!` |
| 7.5 Output | `{ ketQua: KetQuaLuuMauVanBan { mauVanBan: MauVanBan!, canhBao: [String!]! } , loi }` – `canhBao` chứa `TRUONG_KHONG_NHAN_DIEN` (W6003) kèm danh sách ở `mauVanBan.phienBan[0].truongKhongNhanDien` |
| 7.7 Quy tắc | Đuôi `.docx` (chặn `.doc`, `.docm`, `.dotx`) ⇒ `MAU_KHONG_PHAI_DOCX` E6022 · dung lượng ≤ `TEP_DUNG_LUONG_MB` ⇒ `TEP_VUOT_DUNG_LUONG` (mã đang dùng, 04 ghi `TEP_QUA_LON` – §5.10) · OpenXML mở lỗi / có macro (`vbaProject`) ⇒ `MAU_KHONG_DOC_DUOC` E6023 · vòng lặp / điều kiện mở-đóng lệch hoặc lồng sai ⇒ `MAU_VONG_LAP_KHONG_HOP_LE` E6024 · trường lạ ⇒ cảnh báo, **không chặn** (giữ nguyên khi in) · `laMacDinh` ⇒ bỏ mặc định mẫu khác cùng nhóm (cùng transaction, như `NguoiKyDaiDienService.DatMacDinhAsync`) |
| 7.6 Flow | Kiểm input → `TronVanBanService.PhanTichAsync(stream)` (Infrastructure, timeout 20 s – NFR-34) trả tệp đã chuẩn hóa run + `DanhSachTruong` → `luuTru.LuuAsync("mau-van-ban", …)` → transaction: (bỏ mặc định cũ) + `MauVanBan` + `MauVanBanPhienBan(PhienBan=1, BamSha256)` → lưu; DB lỗi ⇒ xóa tệp vừa ghi (khuôn `TaiLieuService`) |
| 7.9 DB | INSERT `MauVanBan`, `MauVanBanPhienBan`; UPDATE `MauVanBan.LaMacDinh` mẫu cũ; unique lọc `UX_MauVanBan_MacDinh (LoaiVanBan, LoaiHopDong)` – SQL Server unique với cột null: mẫu "mọi loại" coi như một nhóm riêng (03 dùng `ISNULL(LoaiHopDong,0)` – EF không tạo index trên biểu thức ⇒ dùng **cột tính** hoặc filter tách 2 index; §5.10 Q-MAU-04) |
| 7.10 Lỗi | E6022, E6023, E6024, `TEP_VUOT_DUNG_LUONG` (E đã có M1), `DU_LIEU_KHONG_HOP_LE`, `AUTH_NOT_AUTHORIZED` |
| 7.11 FE | Trang `FormMauVanBanView` (D11 – không drawer) · `WinFileUpload accept=".docx"` · thành công: N6012 `{ten, pb}` + InfoBar W6003 nếu có · refetch `danhSachMauVanBan` |
| 7.13 Test | TC-MAU-01 (.doc/.docm/quá dung lượng), TC-MAU-02 (run tách 3 → 1 trường, giữ đậm), TC-MAU-03 (vòng lặp không đóng, `{{TenNV}}` lạ), đặt mặc định thay mẫu cũ, tệp DB lỗi không để rác |

### API-MAU-212 — `taiLenPhienBanMauVanBan(mauVanBanId: Int!, rowVersion: String!, tep: Upload!, ghiChuThayDoi: String)`
Như 211 (kiểm tệp, phân tích) → `PhienBan = PhienBanHienTai + 1`, cập nhật `MauVanBan.PhienBanHienTai`; phiên bản cũ **giữ nguyên, chỉ đọc** (FR-MAU-03, BR-40). Mẫu ngừng hoạt động vẫn cho tải phiên bản mới (*Suy luận* – Q-MAU-05). `DU_LIEU_DA_THAY_DOI` khi rowVersion lệch. Test TC-MAU-04: in bằng v1 → tải v2 → tải lại bản in cũ băm SHA không đổi; in mới dùng v2.

### API-MAU-213 — `capNhatMauVanBan(id, rowVersion, ten, loaiHopDong, ghiChu)`
Chỉ metadata, không đổi tệp. Đổi `loaiHopDong` của mẫu đang mặc định ⇒ kiểm unique nhóm mới (trùng mặc định ⇒ bỏ cờ mặc định của mẫu này – *Suy luận*, Q-MAU-06). Không đổi `loaiVanBan` (khác loại ⇒ tạo mẫu mới).

### API-MAU-214 — `datMauVanBanMacDinh(id, rowVersion)`
Mẫu phải `DangHoatDong` ⇒ khác: `CHUYEN_TRANG_THAI_KHONG_HOP_LE`. Transaction: bỏ cờ mẫu cũ cùng (`LoaiVanBan`, `LoaiHopDong`) → lưu → đặt cờ mẫu mới (khuôn người ký). TC-MAU-05. FE: N6013.

### API-MAU-215 — `doiTrangThaiMauVanBan(id, rowVersion, dangHoatDong: Boolean!)`
Ngừng mẫu đang mặc định ⇒ tự bỏ mặc định (khác người ký – mẫu không bắt buộc luôn có mặc định; trang in báo W6004 khi loại HĐ không còn mẫu). Dialog Q6008. Bản in cũ không ảnh hưởng.

### API-MAU-216 — `xoaMauVanBan(id, rowVersion)`
Xóa mềm khi **chưa có** `LichSuInVanBan` nào dùng phiên bản của mẫu; có ⇒ `MAU_DA_DUOC_SU_DUNG` E6025 (FR-MAU-07, TC-MAU-07). Không xóa vật lý tệp (03 §7).

### API-MAU-217 — `xemTruocMauVanBan`

| 7.x | Nội dung |
|---|---|
| 7.4 Input | `mauVanBanId: Int!` · `phienBan: Int` (null = hiện tại) · `hopDongId: Int` (bắt buộc ở 3C; `phuLucId` từ 3D) · `dinhDang: DinhDangIn!` |
| 7.5 Output | `KetQuaInVanBan { lichSuIn: null, duongDanTai: String!, tenFile: String!, canhBao: [String!]! }` – đổi `maTaiTep` (04) thành `duongDanTai` theo Q-3C-03 |
| 7.7 Quy tắc | Dùng chung bộ trộn của in (API-IN-302) với cờ `XemTruoc`: watermark "BẢN XEM TRƯỚC", chân trang "Lần in –", **không** ghi `LichSuInVanBan`, không kiểm trạng thái HĐ; HĐ phải trong phạm vi `HOP_DONG.XEM` + có `XEM_LUONG` (văn bản chứa lương); trường bắt buộc thiếu ⇒ **không chặn**, để trống và trả `THIEU_DU_LIEU_IN` trong `canhBao` (khác in thật – *Suy luận*, Q-MAU-07); người ký = mặc định hiện hành |
| 7.9 DB | Chỉ đọc; tệp giữ trong `KhoTepXuat` (bộ nhớ, 1 lần, chỉ người tạo) |
| 7.13 Test | TC-MAU-06 – số dòng `LichSuInVanBan` không đổi; có watermark |

### API-MAU-221 / 222 — tải tệp mẫu, mẫu khởi đầu
`NguonTepMauVanBan` (`Loai = "mau-van-ban"`, id = `MauVanBanPhienBan.Id`) kiểm `MAU_VAN_BAN.QUAN_LY` ⇒ thiếu: `KHONG_DU_QUYEN` → 403 (*Đã xác minh* cơ chế `TepEndpoints`). Mẫu khởi đầu: `GET /tep/mau-khoi-dau/{loaiVanBan:int}` sinh .docx trong bộ nhớ (`ThongTinTep.NoiDung`) gồm bảng toàn bộ trường của loại + ví dụ vòng lặp; 04 §6 ghi `/tep/mau-van-ban/mau-khoi-dau?loai=` – không khớp route `/tep/{loai}/{id:int}` hiện có.

## 5.6 Ma trận quyền

| Vai trò | Xem DS mẫu | Chi tiết / trường | Tải lên / sửa / mặc định / ngừng / xóa | Xem trước | Tải tệp mẫu |
|---|---|---|---|---|---|
| Admin (`MAU_VAN_BAN.QUAN_LY`) | ✔ | ✔ | ✔ | ✔ nếu có `HOP_DONG.XEM` + `XEM_LUONG` (Admin có cả hai – *Đã xác minh* ma trận) | ✔ |
| HR (cả hai quyền) | ✔ | ✔ | ✔ | ✔ | ✔ |
| GM, KT, TBP, NV | ✖ | ✖ | ✖ | ✖ | ✖ |

## 5.7 Trạng thái mẫu

| Hiện tại | Thao tác | Kết quả | Điều kiện |
|---|---|---|---|
| Hoạt động | Ngừng | Ngừng (mất mặc định) | – |
| Ngừng | Dùng lại | Hoạt động (không tự mặc định) | – |
| Hoạt động | Đặt mặc định | Mặc định nhóm | mẫu khác mất mặc định |
| Bất kỳ | Xóa | Xóa mềm | chưa từng in (BR-40) |
| Bất kỳ | Tải phiên bản | PhienBanHienTai + 1 | phiên bản cũ bất biến |

## 5.8 Dữ liệu & tác động
- Bảng mới `MauVanBan`, `MauVanBanPhienBan` (03 §3.5); tệp ngoài DB `mau-van-ban/yyyy/MM/guid.docx` (đường dẫn do `ILuuTruTep` sinh – khác mẫu đường dẫn 03 §7, không ảnh hưởng nghiệp vụ).
- Audit: kế thừa `BaseEntity` + `AuditLog`. Không xóa cứng. Tải lại cùng tệp sinh phiên bản mới (không chống trùng – *Suy luận*: có thể so `BamSha256` với phiên bản hiện tại và trả cảnh báo, Q-MAU-08).

## 5.9 Hợp đồng Frontend (tóm tắt)
- `graphql/mauVanBan.ts` (fragment `MauVanBanFields`), composable `useMauVanBan`. Route `/hop-dong/mau-van-ban`, `/hop-dong/mau-van-ban/tai-len`, `/hop-dong/mau-van-ban/:id` (05 §2). Bảng trường trộn có nút sao chép (N6017).
- Ngày `ngayTao` là `DateTime` UTC ⇒ hiển thị theo giờ địa phương. `kichThuoc` scalar `Long`.
- Mã mới cần ánh xạ `maThongBao.ts`: `MAU_KHONG_PHAI_DOCX`→E6022, `MAU_KHONG_DOC_DUOC`→E6023, `MAU_VONG_LAP_KHONG_HOP_LE`→E6024, `MAU_DA_DUOC_SU_DUNG`→E6025, `TRUONG_KHONG_NHAN_DIEN`→W6003, `CHUA_CO_MAU`→W6004.

## 5.10 Điểm cần xác nhận và đề xuất

| ID | Vấn đề | Mức | Bằng chứng | Đề xuất |
|---|---|---|---|---|
| Q-MAU-01 | Danh mục trường 04 §7 lệch entity: `NLD.DiaChiHienTai` (entity: `DiaChiTamTru`), `NLD.SoSoBHXH` (`MaSoBHXH`), `NLD.TrinhDo` (`TrinhDoHocVan` – danh mục), `NLD.NoiSinh` (`NoiSinhChiTiet` + `NoiSinhTinhThanh`), `NguoiKy.QuocTich` (không có cột) | Medium | `Domain/Entities/NhanSu/NhanVien.cs`, `NguoiKyDaiDien.cs` | Đổi tên trường theo entity (`NLD.DiaChiTamTru`, `NLD.MaSoBHXH`, `NLD.TrinhDoHocVan`); bỏ `NguoiKy.QuocTich` |
| Q-MAU-02 | Thiếu trường của điều chỉnh 3B+: `HD.NhomLaoDong`, `HD.LuongCoBanChinhThuc`, `HD.LuongHieuQuaChinhThuc`; `#PhuCap` cần `DonViTinh`, `TyLe`, `CoSoTinh`, `KyChiTra` và `GiaTri` (hiển thị "30% lương cơ bản" hoặc "500.000 đ/tháng") | High | AN-M3-3B-04; `HopDongPhuCap.SoTien` nullable | Bổ sung; `SoTien` rỗng với phụ cấp % – dùng `GiaTri` |
| Q-MAU-03 | Route mẫu khởi đầu không khớp `/tep/{loai}/{id:int}` | Low | `TepEndpoints.cs` | `GET /tep/mau-khoi-dau/{loaiVanBan}` |
| Q-MAU-04 | Unique "một mặc định / (loại VB, loại HĐ)" với `LoaiHopDong` null | Medium | 03 §3.5 dùng `ISNULL` | Index lọc trên (LoaiVanBan, LoaiHopDong) + index thứ hai cho `LoaiHopDong IS NULL`; test SQLite |
| Q-MAU-05 | Tải phiên bản mới cho mẫu đang ngừng? | Low | 01 không nói | Cho phép |
| Q-MAU-06 | Đổi loại HĐ của mẫu đang mặc định gây trùng mặc định nhóm mới | Low | – | Bỏ cờ mặc định của mẫu bị đổi |
| Q-MAU-07 | Xem trước khi thiếu trường bắt buộc: chặn hay để trống | Low | FR-MAU-06 không nói | Để trống + cảnh báo |
| Q-MAU-08 | Mã lỗi tệp: 04 ghi `TEP_QUA_LON`/`TEP_KHONG_HO_TRO`, code dùng `TEP_VUOT_DUNG_LUONG`/`TEP_SAI_DINH_DANG` | Low | `KiemTraTepService.cs` | Dùng mã đang chạy, sửa 04 |
| Q-MAU-09 | Thêm package `DocumentFormat.OpenXml` vào `HotelHR.Infrastructure` | High (chặn triển khai) | csproj chưa có | Duyệt thêm (D4) – = Q-3C-02 |
