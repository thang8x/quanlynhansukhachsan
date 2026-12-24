# Phân tích – Sinh biến động BHXH từ hợp đồng

| Thuộc tính | Giá trị |
|---|---|
| Module / chức năng | M3 – Biến động BHXH tự động (B3E.3) |
| Mã tài liệu | M3-AN-3E-03 |
| Phiên bản / ngày | v0.1 – 2026-12-23 |
| Trạng thái | **Approved** 2026-12-23 – người dùng đồng ý toàn bộ đề xuất Q-3E-01…17, Q-3F-01…09; đã đồng bộ PRD v0.11 và 01–07 |
| Người lập | Claude Code (Opus 5.5) |
| Liên quan | PRD §4.4, §7.5, §11.2 #7 #15 · 01 FR-BH-01…03, FR-PL-07 · 02 §10 · 07 TC-BH-01…04 · [phu-luc-hop-dong-api-analysis.md](phu-luc-hop-dong-api-analysis.md) · [tich-hop-quyet-dinh-tuyen-dung-api-analysis.md](tich-hop-quyet-dinh-tuyen-dung-api-analysis.md) |

## 1. Tổng quan

- **Mục đích**: khi HĐ / phụ lục thay đổi diện đóng, mức đóng hoặc chức danh, hệ thống tự ghi một dòng `BienDongBaoHiem` ở trạng thái `ChoKeKhai`. Phân hệ BHXH (sau này) lập kê khai từ các dòng này. M3 chỉ **sinh**, không kê khai, sửa hay hủy.
- **Không có GraphQL API mới**: logic nội bộ, chạy trong cùng giao dịch với thao tác nguồn (kích hoạt HĐ, kích hoạt phụ lục, chấm dứt theo QĐ). Các API nguồn đã có (3C/3D): `kichHoatHopDong`, `kichHoatPhuLuc`, job, `apDungQuyetDinh` (THOI_VIEC), `chamDutHopDong`.
- **Ngoài phạm vi**: tạm dừng (thai sản, ốm, không lương), truy thu / thoái thu, kê khai, hủy biến động (FR-BH-03: "chỉ hủy bằng tay ở M BHXH").

## 2. Thành phần

| Mã | Thành phần | Loại | Trạng thái | Source / vị trí gắn |
|---|---|---|---|---|
| BH-01 | Bộ sinh biến động (đề xuất một class Application, vd. `BienDongBaoHiemTuHopDong` – tên theo 06 B3E.3) | Service nội bộ | **Planned** | `Application/Services/HopDongLaoDong/` |
| BH-02 | Gắn vào kích hoạt HĐ | Hook | Planned | `InVanBan/KichHoatHopDong.ThucHienAsync` (trước `LuuCoKiemTraAsync`) |
| BH-03 | Gắn vào kích hoạt phụ lục | Hook | Planned | `PhuLuc/KyPhuLucService.cs` – `KichHoatPhuLuc.ThucHienAsync` |
| BH-04 | Gắn vào chấm dứt theo QĐ thôi việc | Hook | Planned | `ChamDutHopDongService.TheoQuyetDinhAsync` (gọi từ `QuyetDinh/ApDungTheoLoai.cs:162`) |
| BH-05 | Gắn vào chấm dứt trực tiếp | Hook | Planned – **phụ thuộc Q-3E-02** | `ChamDutHopDongService.ChamDutAsync` |
| BH-06 | Hiển thị biến động cho HR / UAT | Query / UI | **Chưa có – Q-3E-17** | – |

Đã xác minh: không có service nào trong `Application` ghi `BienDongBaoHiem` (grep = 0). `DbSet` đã có (`AppDbContext.cs:90`).

## 3. Dữ liệu đích – `BienDongBaoHiem` (Đã xác minh)

| Cột | Kiểu .NET / SQL | Null | Giá trị khi sinh từ HĐ |
|---|---|---:|---|
| `NhanVienId` | int | Không | NV của HĐ |
| `PhuongAn` | `PhuongAnBaoHiem` (int) | Không | `TangMoi=1`, `TangLai=2`, `DieuChinhMucDong=3`, `DieuChinhChucDanh=4`, `Giam=8` |
| `TuThang` | `DateOnly` / `date` | Không | Ngày 01 của tháng áp dụng |
| `DenThang` | `DateOnly?` | Có | null |
| `LuongDongCu` | `decimal(18,2)?` | Có | Lương BH trước thay đổi (điều chỉnh / giảm) |
| `LuongDongMoi` | `decimal(18,2)?` | Có | Lương BH mới (tăng / điều chỉnh) |
| `ChucDanhMoi` | `nvarchar(200)?` | Có | Tên chức danh mới (lưu chuỗi, không FK) |
| `HopDongId` / `PhuLucHopDongId` / `QuyetDinhId` | int? FK Restrict | Có | Nguồn phát sinh |
| `TrangThai` | `TrangThaiBienDongBH` | Không | `ChoKeKhai = 1` |
| `GhiChu` | `nvarchar(1000)?` | Có | vd. "Theo hợp đồng HD-2026-00012" (dữ liệu, không phải thông báo UI) |

Ràng buộc: `CK_BienDongBaoHiem_DenThang`, `CK_BienDongBaoHiem_Luong` (≥ 0); index `(NhanVienId, TuThang)`, `(TrangThai, TuThang)` – `Infrastructure/Data/Configurations/BaoHiemConfiguration.cs:30-49`. Entity kế thừa `BaseEntity` ⇒ audit, soft delete, `RowVersion`.

## 4. Quy tắc sinh

### 4.1 Diện đóng của một HĐ (02 §10.1, PRD §11.2 #7 #15)

| Loại HĐ | Đóng BH khi |
|---|---|
| `KhongXacDinhThoiHan`, `XacDinhThoiHan` | Luôn đóng |
| `ThoiVu` | Thời hạn ≥ 1 tháng (Q-3E-06: `NgayHetHan ≥ NgayHieuLuc.AddMonths(1).AddDays(-1)`) |
| `ThuViec` | Chỉ khi `HD_THU_VIEC_DONG_BH = true` (seed `false` – `ThamSoMacDinh.cs:23`), đọc theo ngày hiệu lực HĐ |

### 4.2 Bảng sự kiện → biến động

| # | Sự kiện (nơi gắn) | Điều kiện | Phương án | `TuThang` | Lương cũ → mới | Nguồn |
|---|---|---|---|---|---|---|
| E1 | Kích hoạt HĐ (BH-02) | HĐ thuộc diện **và** NV "chưa đóng" tại đơn vị (4.3) | `TangMoi` / `TangLai` (4.3) | Tháng `NgayHieuLuc` | – → `HĐ.LuongDongBaoHiem` | 01 FR-BH-01; 02 §10 |
| E2 | Kích hoạt HĐ kế tiếp (BH-02) | Cả HĐ trước và HĐ mới thuộc diện; `LuongDongBaoHiem` khác | `DieuChinhMucDong` | Tháng `NgayHieuLuc` | HĐ trước → HĐ mới | 01 FR-BH-02 |
| E3 | Kích hoạt HĐ kế tiếp (BH-02) | Cả hai thuộc diện; `ChucDanhId` khác | `DieuChinhChucDanh` | Tháng `NgayHieuLuc` | `ChucDanhMoi` = tên mới | 01 FR-BH-02 (Q-3E-07: E2 và E3 là 2 dòng riêng) |
| E4 | Kích hoạt HĐ mới **không** thuộc diện khi NV đang đóng (vd. kế tiếp là thời vụ < 1 tháng) | – | **Chưa xác định** (Q-3E-06b) | | | – |
| E5 | Kích hoạt phụ lục (BH-03) | HĐ cha thuộc diện; `LuongDongBaoHiemMoi` khác lương BH đang áp dụng | `DieuChinhMucDong` | Tháng `pl.NgayHieuLuc` | Lương BH áp dụng ngày `NgayHieuLuc − 1` (`vw_LuongApDung`) → `LuongDongBaoHiemMoi` | 01 FR-PL-07; 07 TC-BH-03 |
| E6 | Kích hoạt phụ lục (BH-03) | `ChucDanhMoiId` có giá trị (chỉ phụ lục sinh từ QĐ – Q-3D-07) | `DieuChinhChucDanh` | Tháng `pl.NgayHieuLuc` | `ChucDanhMoi` | 01 FR-PL-07 |
| E7 | Áp dụng QĐ thôi việc (BH-04) | NV đang đóng (4.3) | `Giam` | Tháng **sau** `NgayChamDut` (HĐ hiệu lực) hoặc sau ngày hiệu lực QĐ (khi HĐ đã `HET_HAN`) | lương BH cuối → – | 01 FR-BH-03; 07 TC-BH-04; Q-3E-02 |
| E8 | Chấm dứt trực tiếp (BH-05) | Lý do chỉ có `ChuyenChinhThuc` / `Khac` (v0.10) – NV không nghỉ việc | Đề xuất **không** sinh `Giam`; HĐ kế tiếp kích hoạt sẽ sinh E1/E2 | – | – | Q-3E-02 |
| E9 | Job chuyển `HET_HAN` | – | Đề xuất **không** sinh (02 §10 dòng cuối ghi `Giam` – cần chốt) | – | – | Q-3E-02 |
| E10 | Kích hoạt HĐ `ChuyenChinhThuc` từ thử việc không đóng | HĐ mới thuộc diện | `TangMoi` / `TangLai` (là E1) | Tháng `NgayHieuLuc` | | 02 §10 dòng 3 |

### 4.3 "NV đang đóng" và `TangMoi` / `TangLai` – **cần xác nhận (Q-3E-03)**

| Khái niệm | 02 §10 | Thực tế nghiệp vụ kê khai | Đề xuất |
|---|---|---|---|
| `TangMoi` vs `TangLai` | `TangMoi` khi NV chưa có mã số BHXH, ngược lại `TangLai` | Thường "tăng lại" dùng cho NV từng bị giảm / tạm dừng **tại chính đơn vị**; NV đã có sổ từ nơi khác vẫn "tăng mới" tại đơn vị | `TangLai` khi NV có biến động `Giam` (không `DaHuy`) trước đó tại đơn vị; ngược lại `TangMoi`. **HR chốt** |
| NV đang đóng | Không định nghĩa | – | Biến động gần nhất (không `DaHuy`, theo `TuThang`, `Id`) thuộc nhóm tăng / điều chỉnh ⇒ đang đóng; không có biến động nào ⇒ dựa `NhanVien.TrangThaiBaoHiem = DangDong` (dữ liệu nhập trước khi có M3) |
| Cập nhật `NhanVien.TrangThaiBaoHiem` | Không nói | – | **Không** cập nhật ở M3 (biến động mới chỉ chờ kê khai) |

### 4.4 Chống trùng và giao dịch

- Sinh trong **cùng giao dịch** với thao tác nguồn: kích hoạt lỗi thì không có biến động, và ngược lại.
- Trước khi thêm, kiểm tra đã có dòng (không `DaHuy`) cùng nguồn (`HopDongId` / `PhuLucHopDongId` / `QuyetDinhId`) và `PhuongAn` ⇒ bỏ qua (idempotent khi job chạy lại sau lỗi tạm thời – `TrongTransactionAsync` có thể chạy lại).
- Tùy chọn (Q-3E-05): index lọc duy nhất `(HopDongId, PhuLucHopDongId, QuyetDinhId, PhuongAn) WHERE TrangThai <> 4 AND DaXoa = 0` – cần migration; SQLite hỗ trợ partial index.

### 4.5 Ngày tháng

- `TuThang` là ngày nghiệp vụ (`date`), luôn ngày 01: `new DateOnly(d.Year, d.Month, 1)`; `Giam`: `AddMonths(1)` của ngày chấm dứt.
- Hiệu lực giữa tháng không đổi `TuThang` (Q-3E-04 – quy định "làm dưới 14 ngày trong tháng không đóng" do HR xử lý khi kê khai).
- Biến động có thể có `TuThang` **trong quá khứ** (kích hoạt muộn). Đây không phải lỗi; phân hệ BHXH xử lý truy thu sau.

## 5. Flow (ví dụ kích hoạt HĐ)

```mermaid
sequenceDiagram
    participant U as HR / Job
    participant K as KichHoatHopDong
    participant B as Bộ sinh biến động BH
    participant DB as AppDbContext
    U->>K: kichHoatHopDong(id) hoặc job
    K->>DB: Transaction: nạp HĐ, HĐ cũ, NV
    K->>DB: Kết thúc HĐ cũ (nếu có), HĐ mới → HIEU_LUC, cập nhật NV
    K->>B: Sinh(HĐ mới, HĐ cũ?, NV)
    B->>DB: Đọc tham số HD_THU_VIEC_DONG_BH, biến động gần nhất của NV
    B->>DB: Add BienDongBaoHiem (ChoKeKhai) nếu chưa có cùng nguồn + phương án
    K->>DB: LuuCoKiemTraAsync + commit
    K-->>U: HĐ đã hiệu lực (không trả biến động)
```

## 6. Quyền

Không có quyền mới. Biến động được sinh ra theo quyền của thao tác nguồn: `HOP_DONG.QUAN_LY` cho kích hoạt và chấm dứt, `QUYET_DINH.*` cho áp dụng QĐ, hoặc hệ thống (job). Dữ liệu lương trong biến động là dữ liệu nhạy cảm; mọi API xem sau này (BH-06) phải ẩn theo `HOP_DONG.XEM_LUONG` hoặc quyền BHXH tương ứng.

## 7. Lỗi

Không có mã lỗi mới, vì sinh biến động không làm chặn thao tác nguồn. Riêng tham số `HD_THU_VIEC_DONG_BH` sai định dạng ⇒ lỗi tham số hiện có của `IThamSoService` (cần xác minh khi code).

## 8. Kiểm thử đề xuất

| TC | Nội dung | Mong đợi |
|---|---|---|
| TC-BH-01 (07) | Kích hoạt HĐ XĐTH đầu tiên, lương BH 8tr (NV chưa có biến động) | 1 dòng `TangMoi`, `ChoKeKhai`, `LuongDongMoi = 8tr`, `TuThang` = 01 tháng hiệu lực, `HopDongId` đúng |
| TC-BH-01b | NV có `Giam` trước đó, ký lại | `TangLai` (theo Q-3E-03) |
| TC-BH-02 (07) | Thử việc với tham số `false`; thời vụ 20 ngày | Không sinh |
| TC-BH-02b | Thử việc → chính thức | 1 dòng `TangMoi` từ HĐ chính thức |
| TC-BH-03 (07) | Phụ lục 8tr → 9tr | `DieuChinhMucDong`, cũ 8tr, mới 9tr, `PhuLucHopDongId` |
| TC-BH-03b | Phụ lục từ QĐ bổ nhiệm đổi chức danh + lương | 2 dòng |
| TC-BH-04 (07) | QĐ thôi việc, chấm dứt 15/08 | `Giam` từ 01/09, `QuyetDinhId` + `HopDongId` |
| TC-BH-04b | QĐ thôi việc khi HĐ đã `HET_HAN` | `Giam` từ tháng sau ngày hiệu lực QĐ (Q-3E-02) |
| TC-BH-05 | Job chạy 2 lần / transaction chạy lại | Không trùng dòng |
| TC-CB-02 (07) | Hết hạn có HĐ kế tiếp | Không `Giam`; chỉ E2/E3 nếu có thay đổi |

## 9. Bằng chứng

| Kết luận | Nguồn | Trạng thái |
|---|---|---|
| Bảng và FK nguồn đã đủ | `BienDongBaoHiem.cs`, `BaoHiemConfiguration.cs` | Đã xác minh |
| Chưa có code sinh biến động | grep `Application` | Đã xác minh |
| Enum phương án đủ 5 giá trị cần | `PhuongAnBaoHiem.cs` | Đã xác minh |
| Chấm dứt theo QĐ chỉ xử lý HĐ `HIEU_LUC` / chưa hiệu lực ⇒ HĐ `HET_HAN` không được đụng tới | `ChamDutHopDongService.cs:64-95` | Đã xác minh – vì vậy mới cần Q-3E-02 |
| Chấm dứt trực tiếp chỉ cho `ChuyenChinhThuc` / `Khac` | `ChamDutHopDongService.cs:39-41` | Đã xác minh |
| Phụ lục tay không đổi chức danh | `PhuLucService.cs:27` (`ChucDanhMoiId = null`) | Đã xác minh |

## 10. Câu hỏi

| ID | Vấn đề | Mức | Ảnh hưởng | Đề xuất |
|---|---|---|---|---|
| Q-3E-02 | `Giam` sinh ở đâu: 02 §10 ghi "chấm dứt / hết hạn không HĐ kế tiếp", trong khi v0.9 bắt buộc QĐ thôi việc cho nghỉ việc | High | Bỏ sót hoặc trùng `Giam` | Chỉ sinh tại áp dụng QĐ thôi việc (E7), kể cả khi HĐ đã `HET_HAN`; job và chấm dứt trực tiếp không sinh |
| Q-3E-03 | `TangMoi` / `TangLai`, "đang đóng" | Medium | Sai phương án kê khai | Như 4.3 – HR chốt |
| Q-3E-04 | `TuThang` khi hiệu lực giữa tháng | Low | Kê khai tháng đầu | Tháng hiệu lực |
| Q-3E-05 | Chống trùng bằng code hay index | Medium | Trùng dòng | Code (bắt buộc) + index (tùy chọn) |
| Q-3E-06 | Cách tính "< 1 tháng" cho thời vụ | Low | Diện đóng | Như 4.1 |
| Q-3E-06b | HĐ kế tiếp không thuộc diện trong khi NV đang đóng | Low | Hiếm | **Chốt:** sinh `Giam` từ tháng hiệu lực HĐ mới (ngoại lệ duy nhất ngoài QĐ thôi việc) |
| Q-3E-07 | Đổi cả lương BH và chức danh | Medium | Số dòng | 2 dòng |
| Q-3E-17 | Xem biến động để UAT | Medium | UAT checklist 07 §6 dòng 6 | (a) danh sách chỉ đọc trong chi tiết HĐ / phụ lục (cần query mới) hoặc (b) đối chiếu SQL khi UAT, UI để M BHXH. Khuyến nghị (b) để giữ phạm vi |
