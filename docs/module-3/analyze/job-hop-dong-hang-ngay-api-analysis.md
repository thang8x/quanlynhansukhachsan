# Phân tích – Job hợp đồng hằng ngày (kích hoạt & hết hạn)

| Thuộc tính | Giá trị |
|---|---|
| Module / chức năng | M3 – Job `HopDongHangNgayJob` (B3E.1) |
| Mã tài liệu | M3-AN-3E-01 |
| Phiên bản / ngày | v0.1 – 2026-12-23 |
| Trạng thái | **Approved** 2026-12-23 – người dùng đồng ý toàn bộ đề xuất Q-3E-01…17, Q-3F-01…09; đã đồng bộ PRD v0.11 và 01–07 |
| Người lập | Claude Code (Opus 5.5) |
| Liên quan | 01 FR-CB-01 · 02 §2, §6, §9 · 07 TC-CB-01, TC-CB-02 · [khai-quat-chuc-nang-dot-3e.md](khai-quat-chuc-nang-dot-3e.md) · [xac-nhan-ky-kich-hoat-api-analysis.md](xac-nhan-ky-kich-hoat-api-analysis.md) |

## 1. Tổng quan

- **Mục đích**: mỗi ngày đưa HĐ / phụ lục về đúng trạng thái theo ngày: kích hoạt bản đã ký đến ngày hiệu lực; chuyển `HET_HAN` HĐ hiệu lực đã quá ngày hết hạn.
- **Đối tượng**: hệ thống (không có người dùng gọi). Không có GraphQL API. Kích hoạt thủ công (`kichHoatHopDong`, `kichHoatPhuLuc`) đã phân tích ở 3C/3D.
- **Ngoài phạm vi**: tự chuyển HĐ XĐTH thành KXĐTH khi quá 30 ngày; gửi thông báo.

## 2. Danh sách API / thành phần

| Mã | Thành phần | Loại | Mục đích | Quyền | Trạng thái | Source |
|---|---|---|---|---|---|---|
| JOB-HD-01 | `HopDongHangNgayJob.ExecuteAsync` | `BackgroundService` | Lập lịch 00:30 theo `HopDong:MuiGio` | Không qua RBAC | Existing | `backend/src/HotelHR.Infrastructure/Jobs/HopDongHangNgayJob.cs` |
| JOB-HD-02 | `HopDongHangNgayJob.ChayAsync` – bước 1 kích hoạt HĐ | Hàm tĩnh (test gọi trực tiếp) | `IKyHopDongService.DsDenHanKichHoatAsync` → `KichHoatTuDongAsync` | – | Existing | như trên; `Application/Services/HopDongLaoDong/InVanBan/KyHopDongService.cs:90` |
| JOB-HD-03 | Bước 2 kích hoạt phụ lục | như trên | `IKyPhuLucService.DsDenHanKichHoatAsync` → `KichHoatTuDongAsync` | – | Existing | `PhuLuc/KyPhuLucService.cs:83-96` |
| JOB-HD-04 | Bước 3 **chuyển hết hạn** | như trên | HĐ `HieuLuc` có `NgayHetHan < hôm nay` ⇒ `HetHan` | – | **Planned** | – |

Không tìm thấy REST endpoint hoặc GraphQL operation liên quan trong phạm vi khảo sát. Hiện không có API "chạy job thủ công" và tài liệu cũng không yêu cầu.

## 3. JOB-HD-04 – Chuyển HĐ hết hạn

### 3.1 Định danh

| Thuộc tính | Giá trị |
|---|---|
| Trigger | Lượt job hằng ngày, **sau** bước 1 và 2 (02 §9 – thứ tự v0.9) |
| Cấu hình | `HopDong:BatKichHoatTuDong` (true), `GioKichHoatTuDong` "00:30", `MuiGio` "Asia/Ho_Chi_Minh" – `appsettings.json:32-36`, `InVanBan/HopDongOptions.cs` |
| Đăng ký | `Program.cs:46` `AddHostedService<HopDongHangNgayJob>()` (Existing) |
| Đề xuất hiện thực | Hai phương thức mới trên service HĐ (vd. `IKyHopDongService.DsDenHanHetHanAsync` / `HetHanTuDongAsync`), gọi qua `ChayLoAsync` hiện có – **tên chờ BE đặt, không phải hợp đồng công khai** |

### 3.2 Quy tắc nghiệp vụ

| # | Quy tắc | Nguồn | Trạng thái |
|---|---|---|---|
| R1 | Chọn HĐ `TrangThai = HieuLuc`, `NgayHetHan IS NOT NULL`, `NgayHetHan < hôm nay` (ngày theo `MuiGio`). Ngày hết hạn là **ngày làm việc cuối cùng** (inclusive) ⇒ hết hạn từ ngày kế tiếp | 01 FR-CB-01, 02 §9.3 | Theo tài liệu |
| R2 | Chuyển `HieuLuc --HetHan--> HetHan` qua `MayTrangThaiHopDong`; ghi `LichSuXuLyHopDong` hành động `HetHan`, người xử lý = hệ thống | `MayTrangThaiHopDong.cs:29`; `LichSuHopDong.HopDong(...)` | Đã xác minh (máy trạng thái) |
| R3 | "Trừ khi có HĐ kế tiếp `DaKy`": HĐ kế tiếp `DaKy` có `NgayHieuLuc ≤ hôm nay` đã được bước 1 kích hoạt, và bước kích hoạt đã chuyển HĐ cũ sang `HetHan` / `ChamDut` ⇒ bước 3 không còn thấy HĐ đó. HĐ kế tiếp `DaKy` với ngày hiệu lực **tương lai** (có khoảng trống) ⇒ HĐ cũ vẫn `HetHan` | `KichHoatHopDong.cs:63-70`; 02 §9 | Đã xác minh + Suy luận |
| R4 | Không đổi `NhanVien.TrangThai`, bộ phận, chức danh | Q-3E-01 | Suy luận – cần xác nhận |
| R5 | Không sinh biến động `Giam` | Q-3E-02 (khác 02 §10 dòng cuối) | **Chưa xác định** |
| R6 | HĐ `ThuViec` hết hạn không có HĐ kế tiếp ⇒ cũng `HetHan`; NV vẫn `ThuViec` ⇒ xuất hiện cảnh báo quá hạn | Suy luận | Cần xác nhận |
| R7 | Phụ lục của HĐ vừa hết hạn: phụ lục `HieuLuc` giữ nguyên (lịch sử); phụ lục `DaKy` / `ChoKy` / `ChoDuyet` / `Nhap` có ngày hiệu lực > ngày hết hạn HĐ ⇒ **không** tự hủy (HR xử lý) | Chưa có tài liệu | **Chưa xác định** – Q-3E-15b |
| R8 | Idempotent: lần chạy 2 không còn HĐ thỏa R1 | 01 FR-CB-01 | Theo tài liệu |

### 3.3 Flow đề xuất

```mermaid
sequenceDiagram
    participant J as HopDongHangNgayJob
    participant S as Service HĐ (scope riêng)
    participant DB as AppDbContext
    J->>S: Lấy danh sách id HĐ HIEU_LUC có NgayHetHan < hôm nay
    S->>DB: SELECT Id ... ORDER BY NgayHetHan, Id (AsNoTracking)
    loop mỗi HĐ (scope DI + transaction riêng)
        J->>S: Hết hạn tự động(id)
        S->>DB: Nạp HĐ trong transaction, kiểm lại điều kiện (bỏ qua nếu đã đổi)
        S->>DB: TrangThai = HetHan + LichSuXuLyHopDong
        S->>DB: SaveChanges (RowVersion)
    end
    J->>J: Log tổng số thành công / lỗi
```

### 3.4 Dữ liệu và tác động

| Bảng | Thao tác | Trường |
|---|---|---|
| `HopDong` | SELECT, UPDATE | `TrangThai`, audit (`NgaySua`, `NguoiSua` do `BaseEntity`) |
| `LichSuXuLyHopDong` | INSERT | hành động `HetHan`, trạng thái trước / sau |
| `vw_LuongApDung` | gián tiếp | Đoạn lương dừng ở `COALESCE(NgayChamDut, NgayHetHan)` – view đã lấy trạng thái 2, 3, 4 nên dữ liệu lương cũ không mất (`DinhNghiaView.cs:85-92`) |

- Transaction: mỗi HĐ một giao dịch (`TrongTransactionAsync`) như bước kích hoạt.
- Đồng thời: người dùng tái ký / chấm dứt cùng lúc ⇒ khóa lạc quan `RowVersion`; job nạp lại trong transaction và kiểm tra lại trạng thái trước khi đổi.
- **Phát hiện**: `ChayLoAsync` chỉ bắt `LoiNghiepVuException`. Lỗi khác, ví dụ `DbUpdateConcurrencyException`, làm dừng **cả lô còn lại**; lô được chạy lại vào ngày hôm sau. Đề xuất (Low): bước 3 bắt thêm lỗi đồng thời cho từng HĐ.

### 3.5 Lỗi và thông báo

Job không trả mã cho người dùng. Lỗi chỉ ghi log (`LogKetQua` / `LogLoi`, Serilog). Không có mã thông báo mới.

### 3.6 Kiểm thử đề xuất

| TC | Nội dung | Kết quả mong đợi |
|---|---|---|
| TC-CB-01 (07) | HĐ quá hạn + HĐ `DA_KY` đến ngày + phụ lục đến ngày; `ChayAsync` 2 lần | Đúng trạng thái; lần 2 không thay đổi, không thêm lịch sử |
| TC-CB-02 (07) | HĐ hết hạn hôm qua + HĐ kế tiếp `DA_KY` hiệu lực hôm nay | Mới `HIEU_LUC`, cũ `HET_HAN` (bởi bước 1), không `Giam` |
| TC-CB-01b (đề xuất) | `NgayHetHan = hôm nay` | Chưa hết hạn |
| TC-CB-01c (đề xuất) | HĐ KXĐTH (`NgayHetHan` null) | Không bị chọn |
| TC-CB-01d (đề xuất) | HĐ kế tiếp `DA_KY` hiệu lực ngày mai | Cũ `HET_HAN` hôm nay; ngày mai kích hoạt mới (không lỗi `HOP_DONG_HIEU_LUC_DA_TON_TAI`) |
| Hồi quy | `InVanBanKyHopDongServiceTests`, `KyPhuLucLuongApDungTests` (đang gọi `ChayAsync`) | Vẫn pass |

Test chạy trên SQLite với `TimeProvider` giả (đồng hồ host 2026-12-17).

### 3.7 Bằng chứng

| Kết luận | Nguồn | Trạng thái |
|---|---|---|
| Job hiện chỉ kích hoạt, chưa có bước hết hạn | `HopDongHangNgayJob.cs:13-15, 51-56` | Đã xác minh |
| Lịch chạy 00:30 sau job QĐ 00:15 | `HopDongOptions.cs:10-11` | Đã xác minh |
| Kích hoạt HĐ kế tiếp tự kết thúc HĐ cũ | `KichHoatHopDong.cs:31-35, 63-90` | Đã xác minh |
| Có chuyển trạng thái `HieuLuc → HetHan` | `MayTrangThaiHopDong.cs:29` | Đã xác minh |

### 3.8 Câu hỏi

| ID | Vấn đề | Mức | Ảnh hưởng | Đề xuất |
|---|---|---|---|---|
| Q-3E-01 | HĐ hết hạn, NV vẫn làm (BLLĐ 2019 Đ.20 k.2: sau 30 ngày không ký HĐ mới thì HĐ XĐTH trở thành KXĐTH) | High | Tính lương / công khi NV không có HĐ hiệu lực | Job chỉ `HET_HAN`, không đổi NV; cảnh báo quá hạn kèm số ngày, nhấn mạnh khi quá 30 ngày |
| Q-3E-02 | Job có sinh `Giam` không | High | Kê khai BH | Không – xem [bien-dong-bhxh-tu-hop-dong-api-analysis.md](bien-dong-bhxh-tu-hop-dong-api-analysis.md) |
| Q-3E-15 | Thứ tự bước trong lượt | Low | Đúng/sai trạng thái khi cùng ngày | Giữ: HĐ → phụ lục → hết hạn |
| Q-3E-15b | Phụ lục chưa hiệu lực có ngày hiệu lực sau ngày hết hạn HĐ | Low | Phụ lục treo | Không tự hủy; `KiemTraPhuLuc` đã chặn ngày ngoài thời hạn khi lập, nên hiếm gặp |
