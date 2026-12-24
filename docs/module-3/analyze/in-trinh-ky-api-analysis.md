# Phân tích API – In hợp đồng trình ký & lịch sử in (đợt 3C)

## 5.1 Thông tin tài liệu

| Thuộc tính | Giá trị |
|---|---|
| Module / chức năng | 3 – Hợp đồng lao động / In trình ký HĐ, chân trang & mã tra cứu, lịch sử in, tải lại, vô hiệu bản in |
| Mã tài liệu | AN-M3-3C-02 |
| Phiên bản / ngày | v0.1 – 2026-12-23 |
| Trạng thái | **Draft** – chờ review |
| Người lập | Claude Code |
| Phạm vi khảo sát | `develop` working tree 2026-12-23 |
| Liên quan | 01 FR-IN-01…04, BR-41, NFR-31/32/34/35 · 02 §2, §4.2, §5, §13 · 03 §3.1, §3.5, §7 · 04 §1–§3, §6, §9 · 05 §3.4, §3.5 · 07 TC-IN-01…06, 09, 10 · [mẫu văn bản](mau-van-ban-api-analysis.md) · [quy trình duyệt 3B](quy-trinh-duyet-hop-dong-api-analysis.md) |

## 5.2 Tổng quan

- **Mục đích**: từ HĐ `CHO_KY`, HR sinh văn bản trình ký (.docx / .pdf) từ mẫu + dữ liệu tại thời điểm in, có chân trang nhận diện (số HĐ, lần in, mã tra cứu); mỗi lần in được lưu để đối chiếu và tải lại đúng bản (D6, D7).
- **Người dùng**: HR (`HOP_DONG.QUAN_LY`). GM / người ký đại diện **không** thao tác (ký giấy).
- **Điều kiện**: HĐ `CHO_KY`; có mẫu hoạt động phù hợp loại HĐ; người ký đại diện còn hiệu lực tại **ngày ký dự kiến** (`HopDong.NgayKy`); đủ trường bắt buộc.
- **Kết quả**: dòng `LichSuInVanBan` (lần n), tệp lưu ngoài DB, link tải một lần. **Không đổi trạng thái HĐ** (máy trạng thái `ChoKy --InTrinhKy--> ChoKy`, *Đã xác minh* `MayTrangThaiHopDong.cs`).
- **Ngoài phạm vi**: in phụ lục (3D); in hàng loạt.
- **Hiện trạng**: *Đã xác minh* – chưa có service / bảng / API. `HanhDongDuocPhep` hiện chỉ trả `CapNhat, TrinhDuyet, ThuHoi, Huy, Duyet, TraLai` (`HopDongTruyVanService.cs:58-61`) ⇒ 3C bổ sung `InTrinhKy`.

## 5.3 Quy trình

```mermaid
sequenceDiagram
    actor HR
    participant FE as Trang in trình ký
    participant S as InVanBanService
    participant T as TronVanBanService
    participant P as IBoChuyenPdf
    participant DB
    participant K as KhoTepXuat
    HR->>FE: /hop-dong/:id/in
    FE->>S: thongTinIn(hopDongId)
    S-->>FE: mẫu khả dụng + mặc định, người ký + mặc định, truongThieu, lần in trước, coXuatPdf
    HR->>FE: chọn mẫu, người ký, định dạng → In trình ký
    FE->>S: inTrinhKyHopDong(input)
    S->>S: quyền + phạm vi, CHO_KY, mẫu phù hợp, người ký còn hiệu lực
    S->>S: chụp DuLieuTron (JSON), kiểm trường bắt buộc
    S->>T: Tron(phiên bản mẫu, dữ liệu, chân trang lần n + mã)
    opt dinhDang = PDF và có bộ chuyển
        S->>P: Chuyen(docx) – timeout 20 s
    end
    S->>DB: LichSuInVanBan(LanIn n, MaTraCuu, SHA-256, ConHieuLuc=1) + LichSuXuLyHopDong(IN_TRINH_KY)
    S->>K: giữ tệp để tải một lần
    S-->>FE: lichSuIn, duongDanTai, canhBao [W6006?]
    FE->>FE: tự tải tệp · toast N6007 {lan, ma} · gợi ý "Xác nhận đã ký"
```

## 5.4 Danh sách API

| Mã | Tên API | Loại | Mục đích | Quyền | Trạng thái | Vị trí dự kiến |
|---|---|---|---|---|---|---|
| API-IN-301 | `thongTinIn` | Query | Dữ liệu chuẩn bị trang in | `HOP_DONG.QUAN_LY` | Planned | `Queries/InVanBanQueries.cs` |
| API-IN-302 | `inTrinhKyHopDong` | Mutation | Trộn + ghi lịch sử in + link tải | `HOP_DONG.QUAN_LY` | Planned | `Mutations/InVanBanMutations.cs` |
| API-IN-303 | `traCuuBanIn` | Query | Mã chân trang → HĐ + lần in | `HOP_DONG.XEM` (phạm vi) | Planned | `Queries/InVanBanQueries.cs` |
| API-IN-304 | `HopDong.lichSuIn` | Field | Tab "Bản in" chi tiết HĐ | như `chiTietHopDong` + `XEM_LUONG` (Q-IN-04) | Planned | `Types/HopDongType.cs` |
| API-IN-311 | `GET /tep/van-ban-in/{lichSuInId}` | REST tệp | Tải lại bản đã in (kể cả bản vô hiệu) | `HOP_DONG.QUAN_LY` (phạm vi) | Planned | `NguonTepVanBanIn : INguonTep` |
| API-IN-312 | `GET /tep/xuat/{id}` | REST tệp | Tải **một lần** tệp vừa in / xem trước | người tạo, 10 phút | **Existing** (`KhoTepXuat`, `NguonTepXuat`) – dùng lại thay `?ma=` (Q-3C-03) | `Application/Common/Xuat/KhoTepXuat.cs` |
| API-HD-104′ | `thuHoiHopDong` | Mutation | **Sửa**: vô hiệu mọi bản in | `HOP_DONG.QUAN_LY` | Existing (3B) – sửa | `QuyTrinhHopDongService.ThuHoiAsync` |
| API-HD-105′ | `huyHopDong` | Mutation | **Sửa**: vô hiệu mọi bản in | `HOP_DONG.QUAN_LY` | Existing (3B) – sửa | `QuyTrinhHopDongService.HuyAsync` |

## 5.5 Phân tích chi tiết

### API-IN-301 — `thongTinIn(hopDongId: Int!)`

| 7.x | Nội dung |
|---|---|
| 7.2 | Mở trang in; khóa nút "In" khi thiếu dữ liệu (05 §3.5) |
| 7.5 Output | `ThongTinIn { hopDong: HopDong!, dsMau: [MauVanBan!]!, mauMacDinhId: Int, dsNguoiKy: [NguoiKyDaiDien!]!, nguoiKyMacDinhId: Int, truongThieu: [String!]!, lanInTruoc: [LichSuInVanBan!]!, coXuatPdf: Boolean!, canhBao: [String!]! }` – `dsMau` = hoạt động, `LoaiVanBan = HOP_DONG`, `LoaiHopDong ∈ {hd.Loai, null}`; mặc định ưu tiên mẫu đúng loại, rồi mẫu chung; không có mẫu ⇒ `canhBao` `CHUA_CO_MAU` (W6004). `dsNguoiKy` = `DanhSachAsync(conHieuLucNgay: hd.NgayKy)` (*Đã xác minh* có sẵn). `truongThieu` tính với mẫu + người ký mặc định (đổi lựa chọn ⇒ FE gọi lại với `mauVanBanId`, `nguoiKyDaiDienId` tùy chọn) |
| 7.4 Input | `hopDongId: Int!`, `mauVanBanId: Int`, `nguoiKyDaiDienId: Int` |
| 7.6 Flow | Quyền attribute → service: HĐ tồn tại (`KHONG_TIM_THAY`), phạm vi (`KHONG_DU_QUYEN`), trạng thái `CHO_KY` hoặc `DA_KY`/`HIEU_LUC` (chỉ trả `lanInTruoc`); khác ⇒ `HOP_DONG_CHUA_DUYET` |
| 7.7 | Trường bắt buộc = trường `batBuoc` của danh mục **có xuất hiện trong mẫu** (mẫu không dùng `NLD.SoCCCD` ⇒ không bắt) – *Suy luận*, Q-IN-01 |
| 7.13 | NV thiếu CCCD ⇒ `truongThieu` chứa `NLD.SoCCCD`; loại Thời vụ không có mẫu ⇒ W6004 |

### API-IN-302 — `inTrinhKyHopDong`

| 7.x | Nội dung |
|---|---|
| 7.3 | `mutation InTrinhKyHopDong($input: InTrinhKyHopDongInput!) { inTrinhKyHopDong(input: $input) { ketQua { lichSuIn {…} duongDanTai tenFile canhBao } loi { __typename ... on LoiNghiepVu { ma message } } } }` |
| 7.4 Input | `hopDongId: Int!` (04 ghi `doiTuongId` chung HĐ/phụ lục – đề xuất tách mutation theo đối tượng như 04 §4 `inTrinhKyPhuLuc`) · `mauVanBanId: Int!` · `nguoiKyDaiDienId: Int!` · `dinhDang: DinhDangIn!`. Không nhận `rowVersion` (in không sửa HĐ – Q-IN-02) |
| 7.5 Output | `KetQuaInVanBan { lichSuIn: LichSuInVanBan, duongDanTai: String!, tenFile: String!, canhBao: [String!]! }`; `LichSuInVanBan` theo 04 §1 + `daDuocXacNhanKy` (= `HopDong.LichSuInDaKyId == id`). `tenFile` = `{SoHopDong}_lan{n}.{docx|pdf}` |
| 7.7 Quy tắc | (1) `CHO_KY` – `NHAP`/`CHO_DUYET` ⇒ `HOP_DONG_CHUA_DUYET` E6012; `DA_KY`/`HIEU_LUC`/khác ⇒ `CHUYEN_TRANG_THAI_KHONG_HOP_LE` (in lại bản lưu đi API-IN-311) · (2) mẫu hoạt động, `LoaiVanBan = HOP_DONG`, `LoaiHopDong` null hoặc = HĐ ⇒ khác `MAU_KHONG_PHU_HOP_LOAI` E6026 · (3) người ký đang hoạt động và còn hiệu lực tại `NgayKy` ⇒ `NGUOI_KY_HET_HIEU_LUC` E6028 (`KiemTraConHieuLucAsync` *Đã xác minh*) · (4) trường bắt buộc đủ ⇒ `THIEU_DU_LIEU_IN` E6027 (danh sách trường: Q-IN-03) · (5) `LanIn = max + 1` theo HĐ; `MaTraCuu` 8 ký tự từ bảng chữ không nhầm (bỏ 0/O/1/I), sinh ngẫu nhiên bằng RNG mật mã, trùng ⇒ sinh lại · (6) PDF: không cấu hình `InVanBan:BoChuyenPdf` hoặc lỗi / quá 20 s ⇒ trả **.docx** + `canhBao` `KHONG_CHUYEN_DUOC_PDF` (W6006), lịch sử ghi `DinhDang = Docx` (TC-IN-10) · (7) bản in cũ **vẫn hiệu lực** (nhiều bản cùng nội dung) cho tới thu hồi / hủy (02 §5) |
| 7.6 Flow | Resolver → `InVanBanService.InTrinhKyAsync` → tải HĐ + NV + chức danh + bộ phận + phụ cấp (+ loại phụ cấp) + đơn vị + người ký → `DuLieuTronBuilder` (định dạng vi-VN: tiền `12.500.000`, `:chu` qua `SoTienBangChu`, `:ngay-dai` "ngày 05 tháng 01 năm 2027" – NFR-35) → `TronVanBanService.TronAsync` → (PDF) → `luuTru.LuuAsync("van-ban-in", …)` → transaction: `LichSuInVanBan` + `LichSuXuLyHopDong(InTrinhKy, ChoKy→ChoKy, ý kiến "Lần n – mã")` → commit; lỗi DB ⇒ xóa tệp → `KhoTepXuat.Luu` → trả |
| 7.8 Quyền | `[Authorize(Policy = HOP_DONG.QUAN_LY)]` + `DamBaoTrongPhamViAsync(hd.NhanVienId, HOP_DONG.QUAN_LY)` |
| 7.9 DB | INSERT `LichSuInVanBan` (cột 03 §3.5: `HopDongId`, `MauVanBanPhienBanId` = phiên bản **hiện tại** của mẫu, `NguoiKyDaiDienId`, `LanIn`, `MaTraCuu`, `DinhDang`, `TenFile`, `DuongDan`, `BamSha256`, `DuLieuTron`, `ConHieuLuc = 1`), INSERT `LichSuXuLyHopDong`. **Không** cập nhật `HopDong` (02 §5 ghi `HĐ.MauVanBanPhienBanId, NguoiKyDaiDienId` lúc in – mâu thuẫn 03 §3.1 chỉ có `NguoiKyDaiDienId` = người ký của lần in **được xác nhận** ⇒ đề xuất ghi lúc xác nhận ký, Q-IN-05). Đồng thời: unique `(HopDongId, LanIn)` lọc `HopDongId IS NOT NULL` + unique `MaTraCuu`; hai HR in cùng lúc ⇒ một bên vi phạm unique ⇒ thử lại 1 lần với `LanIn` mới |
| 7.10 Lỗi | E6012, E6026, E6027, E6028, W6006 (cảnh báo), `KHONG_TIM_THAY`, `KHONG_DU_QUYEN`, `CHUYEN_TRANG_THAI_KHONG_HOP_LE`, lỗi trộn / timeout ⇒ `MAU_KHONG_DOC_DUOC` (E6023 – *Suy luận*: mẫu đã kiểm khi tải nên hiếm) |
| 7.11 FE | `InHopDongView` (`/hop-dong/:id/in`) + `TrangInVanBan` + `useInVanBan`; thành công ⇒ mở `duongDanTai` (fetch có JWT → blob → tải), toast N6007 `{lan, ma}`, refetch `chiTietHopDong`; W6006 hiện InfoBar |
| 7.13 Test | TC-IN-01 (HĐ nháp), TC-IN-02/03 (lặp phụ cấp 3/0 dòng, điều kiện `{{?HD.NgayHetHan}}` với KXĐTH), TC-IN-05 (in 2 lần: `LanIn` 1, 2; mã khác; chân trang "Lần in 2"), TC-IN-06, TC-IN-10, người ký hết hiệu lực, mẫu phụ lục dùng in HĐ ⇒ E6026, TBP gọi ⇒ lỗi quyền, NFR-31 (< 3 s .docx) |

### API-IN-303 — `traCuuBanIn(maTraCuu: String!)`
Chuẩn hóa (bỏ gạch, in hoa) → tìm `LichSuInVanBan` → HĐ trong phạm vi `HOP_DONG.XEM` (ngoài phạm vi / không có ⇒ trả `null` như nhau – không lộ tồn tại). Output `LichSuInVanBan` + `hopDong { id soHopDong trangThai }`. *Suy luận*: đặt ô tra trên danh sách HĐ (05 chưa vẽ – Q-IN-06).

### API-IN-304 — `HopDong.lichSuIn: [LichSuInVanBan!]!`
DataLoader theo `HopDongId`, sắp `LanIn` giảm dần; `nguoiIn` = `NguoiTao`; `conHieuLuc` hiển thị badge "Vô hiệu". Trả rỗng khi người xem không có `HOP_DONG.QUAN_LY`? – bản in chứa lương ⇒ đề xuất chỉ trả khi có `HOP_DONG.XEM_LUONG` trên NV (giống `anLuong`), Q-IN-04.

### API-IN-311 — `GET /tep/van-ban-in/{lichSuInId}`
`NguonTepVanBanIn` kiểm `HOP_DONG.QUAN_LY` + phạm vi NV của HĐ ⇒ trả tệp đã lưu, **không trộn lại** (02 §5 – ở `DA_KY`/`HIEU_LUC` "In" chỉ tải lại). Bản vô hiệu vẫn tải được (đối chiếu). 404 khi tệp mất.

### API-HD-104′ / 105′ — vô hiệu bản in khi thu hồi / hủy
Trong cùng transaction của `ThuHoiAsync` / `HuyAsync` (*Đã xác minh* chưa làm – comment "bổ sung ở 3C (Q7)"): `UPDATE LichSuInVanBan SET ConHieuLuc = 0 WHERE HopDongId = @id AND ConHieuLuc = 1` (EF `ExecuteUpdateAsync` không chạy được chung `SaveChanges` tracking ⇒ dùng tracked entities – số dòng nhỏ). Hủy từ `DA_KY` cũng vô hiệu (02 §2 `Huy`). FE: N6005 đã có câu "Các bản in trước không còn hiệu lực"; Q6003 đã nhắc.

## 5.6 Ma trận quyền

| Vai trò | `thongTinIn` / in | `traCuuBanIn` | Tab "Bản in" | Tải lại bản in |
|---|---|---|---|---|
| HR | ✔ (T) | ✔ | ✔ | ✔ |
| GM, Kế toán, Admin | ✖ | ✔ (T) | ✔ (có `XEM_LUONG`) | ✖ (Q-IN-04) |
| TBP | ✖ | ✔ (B, HĐ từ `CHO_KY`) | ✖ (không `XEM_LUONG`) | ✖ |
| Nhân viên | ✖ | ✖ (đề xuất: không) | ✖ – NV tải **bản scan đã ký** (AN-M3-3C-03) | ✖ |

## 5.7 Trạng thái

| HĐ | In trình ký (302) | Tải lại (311) | Thu hồi / hủy |
|---|---|---|---|
| `NHAP`, `CHO_DUYET` | E6012 | – (chưa có bản in) | bản in (nếu có từ lần `CHO_KY` trước) đã vô hiệu |
| `CHO_KY` | ✔ lần n+1 | ✔ | vô hiệu tất cả |
| `DA_KY` | ✖ (`CHUYEN_TRANG_THAI…`) | ✔ | hủy ⇒ vô hiệu tất cả |
| `HIEU_LUC`, `HET_HAN`, `CHAM_DUT` | ✖ | ✔ | – |

## 5.8 Dữ liệu & tác động
- `DuLieuTron` (JSON ảnh chụp) cho phép đối chiếu sau này kể cả khi hồ sơ NV đổi; chứa dữ liệu cá nhân (CCCD, lương) ⇒ chỉ đọc qua quyền HR, không trả qua GraphQL (Q-IN-07).
- Tệp: `van-ban-in/yyyy/MM/guid.docx|pdf` – không xóa vật lý (03 §7). Băm SHA-256 tính trên byte đã lưu.
- Không tác động module khác.

## 5.9 Hợp đồng Frontend (tóm tắt)
- `graphql/inVanBan.ts`: `ThongTinIn`, `InTrinhKyHopDong`, `TraCuuBanIn`; fragment `LichSuInVanBanFields` vào `ChiTietHopDong`.
- Tải tệp: `duongDanTai` là đường dẫn tương đối API ⇒ dùng helper tải có Bearer token đang dùng cho xuất Excel (*Đã xác minh* cơ chế `/tep/xuat/{id}` đã có ở FE M2 – cần đối chiếu khi code).
- Mã mới `maThongBao.ts`: `HOP_DONG_CHUA_DUYET`→E6012, `MAU_KHONG_PHU_HOP_LOAI`→E6026, `THIEU_DU_LIEU_IN`→E6027, `NGUOI_KY_HET_HIEU_LUC`→E6028 (đã có từ 3A), `KHONG_CHUYEN_DUOC_PDF`→W6006, `CHUA_CO_MAU`→W6004.
- `hanhDongDuocPhep` thêm `IN_TRINH_KY` (HR, `CHO_KY`) ⇒ nút "In trình ký" mở trang (05 §3.4).

## 5.10 Điểm cần xác nhận và đề xuất

| ID | Vấn đề | Mức | Bằng chứng | Đề xuất |
|---|---|---|---|---|
| Q-IN-01 | Trường bắt buộc: theo toàn danh mục hay chỉ trường có trong mẫu | Medium | 02 §4.2 bước 2 liệt kê cố định | Chỉ trường bắt buộc **xuất hiện trong mẫu** |
| Q-IN-02 | In không nhận `rowVersion` – HĐ có thể bị thu hồi giữa lúc mở trang và bấm in | Low | 04 `InVanBanInput` | Chấp nhận: service kiểm trạng thái lúc in; bản in sau thu hồi không thể xảy ra |
| Q-IN-03 | `THIEU_DU_LIEU_IN` cần danh sách trường nhưng `LoiNghiepVu` chỉ có `ma`, `message` | Medium | `Api/GraphQL/LoiNghiepVu.cs` | Thêm trường **tùy chọn** `chiTiet: [String!]` vào `LoiNghiepVu` (bổ sung, không phá vỡ) – hoặc chỉ dựa `thongTinIn.truongThieu` |
| Q-IN-04 | Ai xem tab "Bản in" / tải lại bản in (chứa lương) | Medium | BR-44 | Tab: cần `XEM_LUONG`; tải lại: chỉ `HOP_DONG.QUAN_LY` |
| Q-IN-05 | Ghi `HopDong.NguoiKyDaiDienId` lúc in (02 §5) hay lúc xác nhận ký (03 §3.1) | Low | 02 vs 03 | Lúc xác nhận ký (lấy từ lần in được chọn); bỏ `MauVanBanPhienBanId` trên HĐ |
| Q-IN-06 | Vị trí giao diện tra mã chân trang | Low | 05 không có | Ô tìm kiếm danh sách HĐ nhận dạng mã 8 ký tự |
| Q-IN-07 | Lưu `DuLieuTron` chứa CCCD, lương dạng JSON thô | Medium | 03 §3.5 | Giữ (yêu cầu đối chiếu), không lộ qua API; cân nhắc mã hóa ở tầng lưu – để sau |
| Q-IN-08 | `tenFile` chứa số HĐ – đủ hay thêm tên NV (không dấu) | Low | – | `HD-2026-00001_NguyenVanA_lan1.docx` |
