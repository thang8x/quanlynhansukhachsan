# Phân tích kỹ thuật – Engine tính lương & tối ưu hiệu năng

| Thuộc tính | Giá trị |
|---|---|
| Module | M6 – Tính lương |
| Nội dung | Kiến trúc engine `tinhLuongThang`, kế hoạch nạp dữ liệu, tính toán số học, ghi dữ liệu, đồng thời, chỉ số hiệu năng và kế hoạch đo |
| Mã tài liệu | M6-AN-07 |
| Phiên bản / ngày | v0.1 · 2026-12-27 |
| Trạng thái | **Đã duyệt** (2026-12-27) – mọi câu hỏi Q-AN / quyết định KT theo đề xuất BA |
| Thực hiện | Claude Code (skill `business-analyze`) |
| Liên quan | PRD §7.2, §10 · [khai quát](khai-quat-chuc-nang-m6.md) §9, §9.1 · [M6-AN-03](tinh-luong-thang-api-analysis.md) (API) · `backend/.claude/rules/data-access.md`, `architecture.md`, `testing.md` · `docs/deployment/PHASE-02-AZURE-ARCHITECTURE.md` |

## 1. Mục tiêu & ràng buộc

| # | Ràng buộc | Nguồn | Trạng thái |
|---|---|---|---|
| C1 | 500 NV tính xong **< 30 s** | PRD §10 | Theo tài liệu |
| C2 | Engine lương / thuế phải có **unit test** | PRD §10 | Theo tài liệu |
| C3 | EF Core là chính; SP / view cho nghiệp vụ nặng khi có lý do; **không** ADO.NET thuần (`SqlConnection`, `SqlBulkCopy`…) | `data-access.md`, `backend/CLAUDE.md` | Đã xác minh |
| C4 | Test chạy SQLite in-memory: view cú pháp chung, SP phải sau interface | `data-access.md`, `testing.md` | Đã xác minh |
| C5 | File code ≤ 300 dòng; `decimal(18,2)`; async + `CancellationToken` | `coding-conventions` | Đã xác minh |
| C6 | Production: App Service Linux **1 instance**; Azure SQL tier hiện chọn **S0** (người dùng đặt lại trong `infra/main.prod.bicepparam`) | Phase 2 / 3 | Đã xác minh (file bicepparam) |
| C7 | Production đi qua SWA linked backend (`/api`) – proxy có **giới hạn thời gian request** | Phase 2 | *Suy luận cần xác nhận*: giới hạn cụ thể của SWA → backend (tài liệu Azure nêu khoảng 45 s) – xác minh ở Phase 5 smoke test |

**Mục tiêu thiết kế (đề xuất):** P95 **< 10 s** cho 500 NV trên SQL S0 (dư 3× so với C1 và an toàn với C7). Vượt 25 s ⇒ chuyển sang chạy nền (KT-09).

## 2. Ước lượng khối lượng dữ liệu (một kỳ, 500 NV)

| Dữ liệu | Số dòng ước tính | Ghi chú |
|---|---|---|
| `BangCong` | 500 | 1 / NV / kỳ (unique `(KyLuongId, NhanVienId)` – đã xác minh) |
| `NgayCong` | ~15.500 | 500 × 31; chỉ cần khi NV có **> 1 đoạn lương** trong kỳ (tách công theo ngày) |
| `PhieuOTPhanDoan` (đã duyệt, trong kỳ) | ~2.000–5.000 | 500 NV × vài phiếu × 1–3 đoạn |
| `LuongApDungView` (đoạn giao kỳ) | ~550 | phần lớn 1 đoạn / NV |
| `HopDongPhuCap` | ~1.000–2.000 | |
| `BienDongLuong` | ~500–1.500 | |
| `NguoiPhuThuoc` | ~500 | |
| Tham số + biểu thuế + khoản | < 100 | |
| **Ghi** `BangLuongChiTiet` | 500 | |
| **Ghi** `KhoanLuongDong` | ~6.000–9.000 | 12–18 khoản phát sinh / NV |
| **Ghi** `AuditLog` (nếu giữ hành vi hiện tại) | **~6.500–9.500** | 1 dòng / bản ghi thêm, JSON toàn bộ cột – xem §6 |

Bộ nhớ tiến trình: < 50 MB cho toàn bộ dữ liệu nạp ⇒ tính hoàn toàn trong bộ nhớ là khả thi.

## 3. Kiến trúc engine (đề xuất)

```mermaid
flowchart LR
    subgraph Application/Services/Luong/TinhLuong
      A[TinhLuongService<br/>điều phối + transaction] --> B[NapDuLieuLuong<br/>~12 truy vấn lô]
      B --> C[(DuLieuKy<br/>record bất biến +<br/>Dictionary theo NhanVienId)]
      C --> D[EngineLuong<br/>hàm thuần, đồng bộ]
      D --> E[(KetQuaKy<br/>DongLuong + KhoanTinh + CanhBao)]
      E --> F[GhiBangLuong<br/>xóa nháp + chèn lô]
    end
    D --> D1[BuocCong / DoanLuong]
    D --> D2[BuocOT / PhuCap / AnCa]
    D --> D3[PhanBoSVC<br/>toàn kỳ]
    D --> D4[BuocBaoHiem]
    D --> D5[TinhThueTNCN]
    D --> D6[LamTron]
```

| Thành phần | Trách nhiệm | Quy tắc |
|---|---|---|
| `TinhLuongService` | Kiểm trạng thái, khóa, transaction, gọi 3 bước, audit tổng hợp | Không chứa công thức |
| `NapDuLieuLuong` | Đọc mọi đầu vào của kỳ bằng **số truy vấn cố định** (không phụ thuộc số NV) | `AsNoTracking`, projection sang record, `ToDictionary` / `ToLookup` |
| `DuLieuKy` | Ảnh chụp đầu vào bất biến | Không tham chiếu entity EF (tránh lazy / tracking) |
| `EngineLuong` | Chuỗi bước PRD §7.2 cho từng NV + bước toàn kỳ (SVC) | **Thuần**: không I/O, không `DateTime.Now`, không `IThamSoService`; nhận mọi thứ qua `DuLieuKy` ⇒ unit test không cần DB |
| `TinhThueTNCN` | Lũy tiến / 10 % / 20 % | Hàm thuần, test riêng từng bậc |
| `PhanBoSVC` | Chia quỹ theo điểm, xử lý phần lẻ | Tổng phân bổ **=** quỹ (bất biến kiểm trong test) |
| `LamTron` | Một điểm duy nhất cho quy tắc làm tròn | Q-M6-14 |
| `GhiBangLuong` | Xóa nháp cũ, chèn lô, cập nhật tiêu đề | §6 |

Mỗi lớp một file ≤ 300 dòng; engine chia theo bước (`BuocXxx.cs`). DI: đăng ký như các service phân hệ hiện có (scoped); lớp thuần có thể `static`.

## 4. Kế hoạch nạp dữ liệu (đề xuất – xác minh index ở tài liệu 03)

Nguyên tắc:
- **N1** – Số truy vấn **cố định** (~12), không vòng lặp theo NV (tránh N+1: 500 NV × 10 truy vấn = 5.000 round-trip ≈ 25–50 s trên S0).
- **N2** – Lọc theo **kỳ / khoảng ngày** thay vì danh sách 500 id khi có thể. Khi buộc dùng danh sách id: EF Core 10 dịch `ids.Contains(x)` thành tham số JSON (`OPENJSON` trên SQL Server, `json_each` trên SQLite) – không vướng giới hạn 2.100 tham số. *Suy luận cần xác nhận* bằng log SQL khi triển khai.
- **N3** – Projection chỉ các cột cần; không `Include` đồ thị entity.
- **N4** – Tham số: **một** truy vấn `ThamSoHeThong.Where(Ma in danhSach && NgayHieuLuc <= denNgay)` rồi chọn bản mới nhất trong bộ nhớ – **không** gọi `IThamSoService` từng mã (mỗi lần gọi một truy vấn – `ThamSoService.cs:26-34`, đã xác minh).
- **N5** – Mọi truy vấn chạy **tuần tự** trên cùng `DbContext` (DbContext không thread-safe – `backend-development` §10); không `Task.WhenAll` trên một context.

| # | Truy vấn | Bộ lọc | Index cần | Trạng thái index |
|---|---|---|---|---|
| Q1 | `KyLuong` + `BangLuong` | `Id` | PK, unique `BangLuong.KyLuongId` | Đã có |
| Q2 | `BangCong` (đã chốt) | `KyLuongId` | `(KyLuongId, NhanVienId)` unique | Đã có |
| Q3 | Tập NV + HĐ giao kỳ (`HopDong` + `NhanVien`: mã, tên, cư trú, đoàn viên, ngân hàng, số TK, ngày nghỉ việc) | `NgayHieuLuc ≤ DenNgay AND (NgayKetThuc IS NULL OR ≥ TuNgay)`, trạng thái hiệu lực | HĐ `(NhanVienId, NgayHieuLuc)` / theo trạng thái | Cần xác minh |
| Q4 | `LuongApDungView` | đoạn giao kỳ (`TuNgay ≤ DenNgay AND (TuNgayKeTiep IS NULL OR TuNgayKeTiep > TuNgay)`) | trên bảng nền view | Cần xác minh – view là nguồn rủi ro hiệu năng nhất, xem kế hoạch thực thi |
| Q5 | `HopDongPhuCap` + `LoaiPhuCap` | `HopDongId IN (Q3)` | FK index `HopDongId` (EF tạo mặc định cho FK) | Suy luận (EF tạo index FK) |
| Q6 | `PhieuOT` + `PhieuOTPhanDoan` | phiếu đã duyệt / xác nhận giờ, `NgayLich` trong kỳ | `(NgayLich)` hoặc `(NhanVienId, NgayLich)` | Cần xác minh |
| Q7 | `NgayCong` | **chỉ** NV có > 1 đoạn lương (thường < 5 % NV), `Ngay` trong kỳ | `(NhanVienId, Ngay)` | Cần xác minh |
| Q8 | `BienDongLuong` + `HeSoHieuQuaThang`* | `KyLuongId` | `(KyLuongId, NhanVienId)` | Đã có (biến động) |
| Q9 | `NguoiPhuThuoc` (đăng ký giảm trừ hiệu lực trong kỳ) | theo ngày đăng ký / hết hạn | `(NhanVienId)` | Cần xác minh |
| Q10 | `SoDuNghi` bút toán thanh toán (nghỉ việc, quy đổi phép tồn – `KyPhepNam.KyLuongQuyDoiId`) | theo kỳ / `MaNguon` | | Cần xác minh |
| Q11 | `CapBac.HeSoDiemSVC`, `BoPhan.HuongServiceCharge`, bộ phận / chức danh hiện tại của NV | toàn bảng nhỏ / theo NV | | Bảng nhỏ |
| Q12 | `KhoanLuong`, `BieuThueTNCN` (phiên bản ≤ `DenNgay`), `ThamSoHeThong` (N4), `LuongToiThieuVung`, `HoSoThueNam` (cam kết 08, năm của kỳ) | | `(Ma, NgayHieuLuc)` đã có | Phần lớn đã có |

Thời gian dự kiến nạp: 12 truy vấn × 50–300 ms trên S0 ≈ **1–3 s**.

## 5. Tính toán trong bộ nhớ

### 5.1 Số học
- Toàn bộ `decimal` (C#) – không `double`. Cột DB `decimal(18,2)` (`coding-conventions`).
- **Không làm tròn trung gian** (đơn giá ngày / giờ giữ đủ độ chính xác `decimal` 28 chữ số); làm tròn **một lần** ở số tiền mỗi khoản (`KhoanLuongDong.SoTien`) bằng `LamTron.Tien(x)` = `Math.Round(x, 0, MidpointRounding.AwayFromZero)` (đề xuất Q-M6-14: đến đồng). Tổng = cộng các khoản đã làm tròn ⇒ phiếu lương cộng khớp từng đồng.
- Đơn giá lưu snapshot (`DonGiaNgay`, `DonGiaGio` – `decimal(18,2)`) chỉ để hiển thị; tính toán dùng giá trị chưa làm tròn ⇒ cần ghi rõ trên phiếu "đơn giá làm tròn hiển thị" (Q-AN07-01) **hoặc** quy ước làm tròn đơn giá trước khi nhân (nếu Kế toán làm vậy trong Excel – phải khớp cách Kế toán đang tính).
- Thuế lũy tiến: tính theo bậc (Σ phần thu nhập trong bậc × thuế suất), **không** dùng công thức rút gọn có hằng số trừ (tránh sai khi biểu thuế đổi). Thuế làm tròn theo Q-M6-14.
- Trần BH: `min(LuongDongBH, tran)` từng quỹ (BHXH/BHYT trần 20 × lương cơ sở; BHTN trần 20 × lương TTV vùng).

### 5.2 Thứ tự tính & phụ thuộc
1. Pha 1 – theo NV, độc lập: bước 1–10, 12–13 (công, đoạn lương, OT, phụ cấp, ăn ca, thanh toán nghỉ, biến động) + tính **điểm SVC**.
2. Pha 2 – toàn kỳ: `PhanBoSVC` (cần tổng điểm mọi NV hưởng) – bước 11.
3. Pha 3 – theo NV: bước 14–21 (tổng thu nhập, BH, TNCT, TNTT, thuế, đoàn phí, thực lĩnh, snapshot, cảnh báo).

Pha 1 / 3 có thể chạy song song (`Parallel.ForEach`) vì thuần – **không cần** ở quy mô 500 NV (tổng tính toán dự kiến < 200 ms); giữ tuần tự để kết quả tất định và dễ debug (KT-06).

### 5.3 Phân bổ SVC tất định
- `TienSVC_i = LamTron(Quy × Diem_i / ΣDiem)`; chênh lệch `Quy − Σ TienSVC_i` (vài đồng) cộng cho NV có điểm lớn nhất, hòa thì `NhanVienId` nhỏ nhất (đề xuất Q-M6-14). Bất biến kiểm trong test: `Σ = Quy`.
- `ΣDiem = 0` (không ai hưởng) và `Quy > 0` ⇒ cảnh báo `CHAN` "quỹ SVC chưa phân bổ".

### 5.4 Cảnh báo
Engine trả danh sách `CanhBao(NhanVienId?, Ma, MucDo, ThamSo[])`; không ném exception cho dữ liệu nghiệp vụ thiếu (trừ thiếu cấu hình – dừng cả lần tính). Mã cảnh báo đề xuất: `THIEU_BANG_CONG` (CHAN), `THUC_LINH_AM` (CHAN), `QUY_SVC_CHUA_PHAN_BO` (CHAN), `OT_CHUA_PHIEU`, `LUONG_BH_DUOI_TOI_THIEU_VUNG`, `THIEU_TAI_KHOAN`, `GIO_OT_LECH_BANG_CONG`, `NHIEU_HOP_DONG_TRONG_KY`.

## 6. Ghi dữ liệu – điểm nghẽn chính

### 6.1 Hiện trạng đã xác minh ảnh hưởng hiệu năng
| # | Hành vi | Nguồn | Tác động khi ghi ~9.000 dòng |
|---|---|---|---|
| W1 | `AuditableEntityInterceptor.TruocKhiLuu` duyệt **mọi** entry, chụp JSON toàn bộ cột cho bản ghi `BaseEntity` thêm mới | `AuditableEntityInterceptor.cs:68-98, 122-129` | Serialize ~9.000 object (gồm `ThamSoSnapshot` JSON lồng trong JSON) |
| W2 | Sau lưu, thêm ~9.000 `AuditLog` và gọi **`SaveChangesAsync` lần 2** | `:46-50, 103-119` | Gấp đôi số lệnh INSERT; `AuditLog` phình ~9.000 dòng / lần tính; tính lại 5 lần ⇒ 45.000 dòng |
| W3 | `Remove` entity `ISoftDelete` → đổi thành UPDATE `DaXoa = 1` | `:73-78` | Tính lại giữ toàn bộ dòng cũ (xóa mềm) ⇒ bảng phình; xóa mềm `BangLuongChiTiet` **không** cascade sang `KhoanLuongDong` |
| W4 | FK `KhoanLuongDong → BangLuongChiTiet` và `BangLuongChiTiet → BangLuong` cấu hình **Cascade** ở DB | `LuongConfiguration.cs:98, 113` | Xóa cứng chi tiết ⇒ DB tự xóa khoản (một lệnh) |
| W5 | Unique `(BangLuongId, NhanVienId)` và `(BangLuongChiTietId, KhoanLuongId)` có filter `DaXoa = 0` | `:96, 112` | Xóa mềm vẫn hợp lệ về ràng buộc, nhưng index lớn dần |

### 6.2 Phương án ghi đề xuất

| Bước | Cách làm | Lý do |
|---|---|---|
| G1 | `db.BangLuongChiTiet.Where(x => x.BangLuongId == id).ExecuteDeleteAsync()` (**xóa cứng**, chỉ khi bảng `Nhap`) | Một lệnh SQL, cascade `KhoanLuongDong` ở DB (W4); `ExecuteDelete` **không** đi qua interceptor ⇒ không sinh audit / không bị đổi thành xóa mềm. Cần duyệt ngoại lệ "không xóa cứng bản ghi nghiệp vụ" – **KT-01 / Q-M6-16** |
| G2 | Tạo đồ thị `BangLuongChiTiet` + `KhoanLuongDong` (navigation) rồi `AddRange` + **một** `SaveChangesAsync` | EF Core gộp lệnh (SQL Server: lô mặc định ~42 câu / round-trip, dùng `MERGE … OUTPUT` lấy Id) ⇒ ~9.000 dòng ≈ 220 round-trip; có thể tăng `MaxBatchSize` cho context (cấu hình chung – đánh giá ở 03) |
| G3 | Tắt audit từng dòng cho entity **kết quả tính** (`BangLuongChiTiet`, `KhoanLuongDong`) – ví dụ marker interface `IKhongAuditTungDong` mà interceptor bỏ qua; thay bằng 1 `AuditLog` tổng hợp / lần tính (BR-TL-09) | Bỏ W1 / W2 cho ~9.000 dòng – **KT-02** (đổi hành vi hạ tầng dùng chung ⇒ cần duyệt) |
| G4 | `ThamSoSnapshot` chung (tham số, biểu thuế, hệ số OT…) lưu **một lần** ở `BangLuong` (cột mới); dòng NV chỉ lưu phần riêng (đoạn lương, NPT, cư trú, cảnh báo) | Giảm dung lượng ~500× cho phần trùng – **KT-03** |
| G5 | `ChangeTracker.AutoDetectChangesEnabled = false` trong lúc `AddRange` lô lớn rồi bật lại trước `SaveChanges` | Giảm chi phí DetectChanges O(n²) khi add nhiều – *suy luận*, đo trước khi áp |
| G6 | Không dùng `SqlBulkCopy` / thư viện bulk bên thứ ba | C3 – cấm ADO.NET thuần / thư viện truy cập dữ liệu chưa duyệt |

Thời gian ghi dự kiến (S0, có G1–G4): **2–5 s**. Không có G3: có thể **gấp 2–3 lần** (ước tính, cần đo).

### 6.3 Phương án đã cân nhắc và không khuyến nghị
| Phương án | Lý do loại |
|---|---|
| Lưu các khoản dạng JSON trên `BangLuongChiTiet` thay cho bảng `KhoanLuongDong` | Đổi mô hình đã có; báo cáo theo khoản (M6-AN-06) và M7 cần truy vấn theo khoản |
| Upsert so khác biệt (chỉ cập nhật dòng thay đổi) | Phức tạp, dễ sai; xóa + chèn lại đơn giản và đủ nhanh ở quy mô này |
| Stored procedure tính toàn bộ | Xem §9 |

## 7. Đọc dữ liệu (xem bảng lương, phiếu, báo cáo)

| API | Kỹ thuật | Index / ghi chú |
|---|---|---|
| `bangLuong.dong` (M6-AN-03) | `IQueryable` projection + `UsePaging` cursor; tổng theo bộ phận = 1 `GroupBy` | Đề xuất index `BangLuongChiTiet(BangLuongId, BoPhanId)` – KT-07 |
| `chiTietBangLuong`, `phieuLuong` | 1 truy vấn dòng + 1 truy vấn khoản | unique `(BangLuongChiTietId, KhoanLuongId)` đã có – dùng được cho lọc theo chi tiết |
| `phieuLuongCuaToi` | lọc `NhanVienId` + trạng thái bảng | Đề xuất index `BangLuongChiTiet(NhanVienId)` (EF có index FK `NhanVienId` – *suy luận*, xác minh) |
| `baoCaoQuyLuong` (12 kỳ) | `GroupBy` trên dòng + khoản | Đề xuất index `KhoanLuongDong(KhoanLuongId)` (FK index – xác minh) **hoặc** cột tổng sẵn trên `BangLuongChiTiet` (`TongOT`, `TongPhuCap`, `TienSVC`…) để báo cáo không cần join khoản – **KT-08** |
| Mọi type lồng (bộ phận, chức danh) | Projection join, không resolver riêng | Tránh N+1; nếu cần field resolver ⇒ DataLoader (`GraphQL/DataLoaders`) |

## 8. Đồng thời, transaction, timeout

| Chủ đề | Đề xuất |
|---|---|
| Khóa | `KhoaUngDungAsync($"BangLuong:{kyLuongId}")` trong transaction cho: tính lương, nhập / import biến động, quỹ SVC, hệ số, trình / duyệt / trả lại / khóa. `moKhoaBangCong` (M5) lấy thêm khóa này sau khóa `KyDonTu:` (thứ tự cố định tránh deadlock) |
| Transaction | Một transaction cho nạp → tính → ghi (đảm bảo đầu vào nhất quán với kết quả). Thời gian giữ < 10 s. Nạp dữ liệu trong transaction dùng isolation mặc định (READ COMMITTED; nếu DB bật RCSI thì không chặn người đọc) – *cần xác minh cấu hình Azure SQL (mặc định bật RCSI)* |
| Command timeout | Mặc định EF / SqlClient 30 s / lệnh – đủ cho từng lệnh; **không** tăng toàn cục. Nếu G2 lô lớn chậm: đặt `Database.SetCommandTimeout(120)` chỉ trong service tính lương |
| Request timeout | Giữ tổng < 25 s (C7). Có `CancellationToken` từ request – hủy ⇒ rollback |
| Gửi lặp | Nút FE vô hiệu khi đang chạy; BE khóa ⇒ yêu cầu thứ hai chờ rồi chạy lại (kết quả giống – BR-TL-07) |
| Idempotency | Tính lại bao nhiêu lần cũng cho cùng kết quả (tất định) |

## 9. Quyết định C# service vs Stored procedure vs View (CLAUDE.md §6)

| Tiêu chí | C# service (khuyến nghị) | Stored procedure | View |
|---|---|---|---|
| Logic thuế lũy tiến, SVC, tách đoạn, nhiều nhánh pháp lý | Dễ đọc, chia file theo bước | T-SQL dài, khó bảo trì | Không phù hợp |
| Unit test (PRD §10, C2) | Hàm thuần – test không cần DB | SQLite không chạy SP (C4) ⇒ chỉ test trên SQL Server | — |
| Hiệu năng 500 NV | Nạp 12 truy vấn + tính bộ nhớ < 1 s + ghi 2–5 s | Nhanh hơn ở phần ghi (set-based) | — |
| Tham số theo ngày, snapshot JSON | Tự nhiên | Phức tạp | — |
| Tái dùng logic M4 / M5 có sẵn ở C# | Có | Không | — |
| Kết luận | **Chọn** | Chỉ xem xét nếu đo thực tế vượt mục tiêu và nút thắt ở phần ghi | Chỉ cho báo cáo tổng hợp nếu LINQ sinh SQL kém (cú pháp chung) |

## 10. Quyết định kỹ thuật cần duyệt

| ID | Quyết định đề xuất | Ảnh hưởng | Liên quan |
|---|---|---|---|
| **KT-01** | Tính lại bảng **Nháp**: xóa **cứng** chi tiết + khoản cũ bằng `ExecuteDeleteAsync` (ngoại lệ có kiểm soát cho dữ liệu tính toán chưa duyệt) | Ngoại lệ quy tắc "không xóa cứng bản ghi nghiệp vụ" (`architecture.md`) | Q-M6-16 |
| **KT-02** | Entity kết quả tính (`BangLuongChiTiet`, `KhoanLuongDong`) **không** audit từng dòng; ghi 1 `AuditLog` tổng hợp mỗi lần tính / chuyển trạng thái | Sửa `AuditableEntityInterceptor` (hạ tầng dùng chung – thêm cơ chế loại trừ, không đổi hành vi entity khác) | W1, W2 |
| **KT-03** | Thêm `BangLuong.ThamSoSnapshot` (chung cả kỳ); `BangLuongChiTiet.ThamSoSnapshot` chỉ giữ dữ liệu riêng NV | Thêm cột (add-only) | W1 |
| **KT-04** | Engine là **hàm thuần** trong Application, nạp lô cố định ~12 truy vấn, không gọi `IThamSoService` trong vòng lặp | Kiến trúc | §3, §4 |
| **KT-05** | Làm tròn một lần ở số tiền từng khoản, half away from zero, đến đồng | Kết quả tiền | Q-M6-14 |
| **KT-06** | Tính tuần tự (không song song) | Đơn giản, tất định | §5.2 |
| **KT-07** | Thêm index `BangLuongChiTiet(BangLuongId, BoPhanId)` | Migration add-only | §7 |
| **KT-08** | Thêm cột tổng nhóm trên `BangLuongChiTiet` (OT, phụ cấp, SVC, lương thời gian) phục vụ báo cáo | Migration add-only, dư thừa có kiểm soát | §7 |
| **KT-09** | Phương án dự phòng: nếu đo > 25 s, chuyển `tinhLuongThang` sang **chạy nền** (BackgroundService + trạng thái `DangTinh`, FE thăm dò) – **không** làm ở bản đầu | Thêm trạng thái, phức tạp UX | C7 |
| **KT-10** | Ghi log Serilog thời gian từng pha (nạp / tính / ghi), số NV, số dòng – **không** log số tiền | Quan sát vận hành | §11 |

## 11. Kế hoạch đo & kiểm thử hiệu năng

| # | Việc | Môi trường | Tiêu chí |
|---|---|---|---|
| P1 | Bộ sinh dữ liệu mẫu 500 NV (BO + xoay ca, 10 % tăng lương giữa kỳ, 30 % có OT, 5 % nghỉ việc giữa kỳ, NPT, SVC) – dùng lại `Common/*Mau.cs` của test | Code test | Tái lập được |
| P2 | Đo trên **SQL Server local** (HotelHR_E2E – không đụng HotelHR_Dev đang dùng) – 5 lần, lấy P95 | Local | < 10 s |
| P3 | Đo trên Azure SQL **S0** (sau Phase 5, dữ liệu mẫu, môi trường không phải Production thật hoặc trước go-live) | Azure | < 10 s; nếu > 15 s đánh giá nâng tier hoặc KT-09 |
| P4 | Log SQL (EF `LogTo` ở Development) để xác nhận **số truy vấn nạp cố định** khi tăng 100 → 500 NV | Local | Số truy vấn không đổi |
| P5 | Kiểm kế hoạch thực thi truy vấn Q3, Q4 (view `LuongApDung`), Q6 | Local SQL Server | Không table scan lớn |
| P6 | Test tự động trên SQLite **không** dùng làm tiêu chí thời gian (không đại diện); chỉ kiểm đúng đắn | CI | — |

Kiểm thử đúng đắn (bổ sung cho M6-AN-03 §7.13):
- **Golden cases**: ≥ 20 tình huống Kế toán cung cấp (Excel) ⇒ unit test so từng khoản, từng đồng.
- **Bất biến** (property-style): Σ SVC = quỹ; thực lĩnh = Σ thu nhập − Σ khấu trừ; thuế ≥ 0; BH ≤ trần × tỷ lệ; đảo thứ tự NV ⇒ kết quả không đổi; tính 2 lần ⇒ giống hệt.
- **Biên thuế**: TNTT đúng bằng ranh giới từng bậc (10tr, 30tr, 60tr, 100tr) và ±1 đồng.

## 12. Rủi ro kỹ thuật

| Rủi ro | Mức | Giảm thiểu |
|---|---|---|
| SQL S0 (DTU thấp) làm phần ghi chậm hơn ước tính | High | KT-01..03 giảm ghi; đo P3 sớm; nâng tier trước go-live nếu cần (đã ghi ở kế hoạch Phase 5) |
| View `LuongApDung` chậm khi lọc theo khoảng | Medium | P5; nếu cần, truy vấn bảng nền trực tiếp trong `NapDuLieuLuong` |
| Không khớp cách làm tròn Excel của Kế toán | High | KT-05 + golden cases trước 6B |
| Sửa interceptor dùng chung (KT-02) gây hồi quy audit module khác | Medium | Cơ chế opt-out theo interface; test audit hiện có (`tests/Infrastructure` audit) phải giữ xanh |
| Request vượt giới hạn proxy SWA | Medium | Mục tiêu < 10 s; KT-09 dự phòng |
| `KhoTepXuat` in-memory khi scale-out | Low | Giữ 1 instance (M6-AN-06 R-AN06-01) |

## 13. Câu hỏi

| ID | Câu hỏi | Mức | Đề xuất |
|---|---|---|---|
| Q-AN07-01 | Kế toán làm tròn đơn giá ngày / giờ trước khi nhân (trong Excel hiện tại) hay không? | High | Lấy file Excel lương thực tế 1–2 tháng gần nhất để đối chiếu cách làm tròn trước khi viết engine |
| Q-AN07-02 | Duyệt KT-01..KT-10 | High | Duyệt theo khuyến nghị; KT-09 chỉ ghi nhận |
| Q-AN07-03 | Có chấp nhận đo hiệu năng trên DB `HotelHR_E2E` (local) và một DB Azure tạm trước go-live? | Medium | Có; không đo trên Production thật có dữ liệu thật |
