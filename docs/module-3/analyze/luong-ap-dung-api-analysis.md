# Phân tích API – Lương áp dụng theo ngày / theo khoảng

| Thuộc tính | Giá trị |
|---|---|
| Module / chức năng | M3 – Lương áp dụng (nguồn dữ liệu cho M5) |
| Mã tài liệu | AN-M3-3D-02 |
| Ngày / trạng thái | 2026-12-23 · **Approved** (Q-3D-01…17 theo đề xuất) |
| Người lập | Claude Code (Opus 5.5) – skill `business-analyze` |
| Phạm vi khảo sát | `HopDong.cs`, `HopDongPhuCap.cs`, `PhuLucHopDong.cs`, `LoaiPhuCap.cs`, `DinhNghiaView.cs`, `TaoCsdlTest.cs`, `GoiYHopDongService.cs`, `schema.graphql` |
| Liên quan | 01 FR-LG-01…02, BR-44, BR-45, FR-HD-13 · 02 §11 · 03 §5 · 04 §1 (`LuongApDung`, `DoanLuongApDung`), §2 · 07 TC-LG-01…07 |

## 1. Tổng quan

- **Mục đích:** trả lời "tại ngày D nhân viên X hưởng mức lương nào, theo văn bản nào" và "trong khoảng [từ, đến] các đoạn mức lương không đổi" – nguồn duy nhất cho bảng lương M5, form phụ lục (cột "đang áp dụng"), tái ký (FR-HD-13) và tab "Lương & phụ lục".
- **Người dùng:** HR, kế toán (`HOP_DONG.XEM_LUONG` theo phạm vi), nhân viên (chính mình), M5 (gọi service nội bộ).
- **Hiện trạng:** chưa có view / service / query nào (*Đã xác minh* – `DinhNghiaView` chỉ có `vw_KpiNhanSu`, `vw_TienDoTuyenDung`). Gợi ý tái ký đang chép lương từ **HĐ gốc** (`GoiYHopDongService`) – sau 3D phải đổi sang lương đang áp dụng.

## 2. Quy tắc tính (02 §11 – *Theo tài liệu*, hiệu chỉnh)

1. **HĐ áp dụng tại D:** HĐ của NV có `TrangThai ∈ {HieuLuc, HetHan, ChamDut}`, `DaXoa = 0`, `NgayHieuLuc ≤ D ≤ COALESCE(NgayChamDut, NgayHetHan, ∞)`. Unique "một HĐ hiệu lực / NV" + HĐ thay thế chấm dứt ngày trước ⇒ tối đa một HĐ (*Suy luận* – cần test khi HĐ cũ `HetHan` và HĐ mới hiệu lực trùng ngày).
2. **Phụ lục:** chỉ phụ lục `HieuLuc` của HĐ đó có `NgayHieuLuc ≤ D` (FR-PL-05 – `DaKy` chưa tính).
3. **Coalesce từng trường:** `LuongCoBan`, `LuongHieuQua`, `LuongDongBaoHiem`, `ChucDanhId` = giá trị khác null của phụ lục mới nhất có trường đó, nếu không thì của HĐ. `HinhThucTraLuong` luôn từ HĐ (phụ lục không có cột này).
4. **Lương thỏa thuận** = `LuongCoBan + LuongHieuQua` (BR-45, tính, không lưu).
5. **HĐ thử việc:** `LuongCoBan`, `LuongHieuQua` của HĐ đã là mức thử việc (= chính thức × tỷ lệ – *Đã xác minh* chú thích `HopDong.cs`) ⇒ dùng trực tiếp.
6. **Phụ cấp:** mỗi `LoaiPhuCapId` lấy dòng `HopDongPhuCap` có `NgayHieuLuc ≤ D` mới nhất của HĐ đó; bỏ dòng có mức 0 (`SoTien = 0` hoặc `TyLe = 0` – "bỏ phụ cấp"). Trả `soTien` **hoặc** `tyLe` + `cachTinh`, `coSoTinh`, `chiuThue`, `tinhBaoHiem` của loại; **không** quy đổi % ra tiền (M5 tính).
7. **Đoạn (theo khoảng):** ranh giới đoạn = `NgayHieuLuc` HĐ, mọi `NgayHieuLuc` phụ lục `HieuLuc`, mọi `NgayHieuLuc` dòng `HopDongPhuCap`, ngày kết thúc HĐ; cắt theo [tuNgay, denNgay]; ngày không có HĐ ⇒ không có đoạn (không trả đoạn rỗng).

## 3. `vw_LuongApDung` (03 §5 – hiệu chỉnh theo quy ước dự án)

- **Quy ước hiện có (*Đã xác minh* `DinhNghiaView.cs` đầu tệp):** view viết **cú pháp chung** SQL Server + SQLite (test chạy `DinhNghiaView.TaoTatCa` sau `EnsureCreated`), **không `TOP`, không hàm riêng SQL Server**. 03 §5 đề xuất `OUTER APPLY (SELECT TOP 1 …)` ⇒ **trái quy ước**.
- **Đề xuất:** mỗi trường coalesce bằng truy vấn con tương quan theo `MAX(NgayHieuLuc)`:
  `COALESCE((SELECT p.LuongCoBanMoi FROM PhuLucHopDong p WHERE p.HopDongId = d.HopDongId AND p.TrangThai = 2 AND p.DaXoa = 0 AND p.LuongCoBanMoi IS NOT NULL AND p.NgayHieuLuc = (SELECT MAX(q.NgayHieuLuc) FROM PhuLucHopDong q WHERE q.HopDongId = d.HopDongId AND q.TrangThai = 2 AND q.DaXoa = 0 AND q.LuongCoBanMoi IS NOT NULL AND q.NgayHieuLuc <= d.TuNgay)), h.LuongCoBan)` – chạy được trên cả hai (unique `(HopDongId, NgayHieuLuc)` bảo đảm một dòng).
- **`DenNgay`** = ngày hiệu lực đoạn kế tiếp − 1 (truy vấn con `MIN(NgayHieuLuc) > TuNgay`), chặn bởi `COALESCE(NgayChamDut, NgayHetHan)`; phép "− 1 ngày" khác nhau giữa SQL Server (`DATEADD`) và SQLite (`date(x,'-1 day')`) ⇒ **không viết chung được**. Phương án: (a) view trả `TuNgay` + `TuNgayKeTiep` (exclusive), service / M5 tự trừ 1; hoặc (b) hai định nghĩa riêng theo provider. **Đề xuất (a)** – Q-3D-15.
- **Cột:** `NhanVienId, HopDongId, PhuLucHopDongId (null = gốc HĐ), TuNgay, TuNgayKeTiep (null = tới hết HĐ), NgayKetThucHopDong, LuongCoBan, LuongHieuQua, LuongDongBaoHiem, ChucDanhId, HinhThucTraLuong`.
- Phụ cấp **không** đưa vào view (đã theo ngày ở `HopDongPhuCap`) – service đọc riêng.
- Migration `MoRongPhuLucHopDong` thêm `CREATE VIEW` qua `migrationBuilder.Sql(DinhNghiaView.TaoLuongApDung)`, `Down` drop view.

## 4. Danh sách API

| Mã | Tên | Loại | Quyền | Trạng thái |
|---|---|---|---|---|
| API-LG-001 | `luongApDungTheoNgay(nhanVienId: Int!, ngay: LocalDate!): LuongApDung` | Query | `HOP_DONG.XEM_LUONG` (phạm vi) hoặc chính NV | Planned (04 §2) |
| API-LG-002 | `luongApDungTheoKhoang(nhanVienId: Int!, tuNgay: LocalDate!, denNgay: LocalDate!): [DoanLuongApDung!]!` | Query | như trên | Planned (04 §2) |
| API-LG-003 | `ILuongApDungService` (nội bộ: M5, form phụ lục, gợi ý tái ký) | Service | – | Planned |

Không có REST.

### API-LG-001 — `luongApDungTheoNgay`

| Thuộc tính | Giá trị |
|---|---|
| Input | `nhanVienId: Int!` (NV tồn tại, trong phạm vi); `ngay: LocalDate!` (ngày nghiệp vụ, không giờ, không múi giờ) |
| Output | `LuongApDung` **nullable** – null khi ngày không thuộc HĐ nào (TC-LG-02) |
| `LuongApDung` (04 §1) | `ngay: LocalDate!`, `hopDong: HopDong!`, `phuLucNguon: PhuLucHopDong` (phụ lục mới nhất ≤ D, null = gốc HĐ), `luongCoBan / luongHieuQua / luongThoaThuan / luongDongBaoHiem: Decimal!`, `hinhThucTraLuong: HinhThucTraLuong!`, `chucDanh: ChucDanh!`, `phuCap: [PhuCapApDung!]!` |
| `PhuCapApDung` (hiệu chỉnh) | `loaiPhuCap: LoaiPhuCap!`, `soTien: Decimal`, `tyLe: Decimal` (đúng một khác null – 3B+), `tuNgay: LocalDate!`, `nguon: PhuLucHopDong` (null = HĐ). 04 chỉ ghi `soTien` ⇒ **sai lệch tài liệu – cần thêm `tyLe`** |
| Quyền | Người gọi là chính NV ⇒ cho phép; ngược lại cần `HOP_DONG.XEM_LUONG` và NV trong phạm vi quyền đó; thiếu ⇒ `KHONG_DU_QUYEN` (TC-LG-06) – **không** trả null để tránh lộ thông tin |
| Kiểm tra tại | Service (không chỉ `@authorize`) vì có nhánh "chính NV" |
| DB | SELECT `vw_LuongApDung` (lọc `NhanVienId`, `TuNgay ≤ D < COALESCE(TuNgayKeTiep, ∞)`, `D ≤ NgayKetThucHopDong`), SELECT `HopDongPhuCap` + `LoaiPhuCap` |
| Lỗi | NV không tồn tại / ngoài phạm vi ⇒ `KHONG_TIM_THAY` (như 3B) |
| Test | TC-LG-01, 02, 03, 05, 06, 07 |

### API-LG-002 — `luongApDungTheoKhoang`

| Thuộc tính | Giá trị |
|---|---|
| Input | `tuNgay ≤ denNgay` (sai ⇒ lỗi khoảng ngày – dùng lại mã chung khoảng ngày nếu có, *Chưa xác định*); giới hạn độ dài khoảng (đề xuất ≤ 366 ngày – *Suy luận*, chống truy vấn lớn) |
| Output | `[DoanLuongApDung!]!` = `{ tuNgay: LocalDate!, denNgay: LocalDate! (inclusive), luong: LuongApDung! }`, sắp theo `tuNgay`; rỗng khi không có HĐ |
| Quy tắc | Gộp hai đoạn liền kề nếu mọi trường (gồm phụ cấp) giống nhau? – 01 FR-LG-02 ghi "mức không đổi" ⇒ **đề xuất gộp** (Q-3D-16) |
| Test | TC-LG-04 (07/2027 với phụ lục 16/07 ⇒ 01–15, 16–31); khoảng vắt qua HĐ cũ `HetHan` và HĐ mới; phụ cấp đổi giữa tháng không có phụ lục (dòng phụ cấp từ HĐ thay thế) |

### API-LG-003 — `ILuongApDungService`

`TheoNgayAsync(nhanVienId, ngay)`, `TheoKhoangAsync(nhanVienId, tuNgay, denNgay)`, `TheoNhieuNhanVienAsync(dsNhanVienId, tuNgay, denNgay)` (M5 – tránh N+1); **không kiểm quyền** (resolver / service gọi kiểm). Thay nguồn lương trong `GoiYHopDongService` (tái ký) bằng `TheoNgayAsync(nv, ngayHetHanHĐ)` – FR-HD-13 "sao chép lương, phụ cấp hiện áp dụng gồm phụ lục".

## 5. Ẩn lương & dữ liệu nhạy cảm

- Field `HopDong.luongApDung` **không** thêm (tránh lộ qua `HopDong` khi `anLuong`) – chỉ hai query riêng có kiểm quyền.
- Log không ghi số tiền.

## 6. Hợp đồng Frontend

| Nội dung | Quy định |
|---|---|
| Composable | `useLuongApDung` (`theoNgay`, `theoKhoang`) trong `src/composables/` |
| Tài liệu GraphQL | `src/graphql/luongApDung.ts`, fragment `LuongApDungFields`, `PhuCapApDungFields` |
| Màn hình | Tab "Lương & phụ lục" (chi tiết HĐ, hồ sơ NV): `DongThoiGianLuong` – các đoạn của HĐ từ ngày hiệu lực tới nay / ngày kết thúc, mỗi đoạn hiện nguồn (HĐ / số phụ lục), CB, HQ, thỏa thuận, BH, phụ cấp; ô chọn ngày tra cứu nhanh |
| Hiển thị | `dinhDangTien`, `dinhDangPhanTram` cho phụ cấp %; ngày `dinhDangNgay`; cột số canh phải `tabular-nums` |
| Trạng thái | Đang tải `WinSkeleton`; rỗng `WinEmptyState` ("Chưa có hợp đồng hiệu lực trong khoảng này"); lỗi quyền ⇒ ẩn tab (UI) – BE vẫn chặn |
| Cache | Refetch sau kích hoạt HĐ / phụ lục |

## 7. Kiểm thử đề xuất

TC-LG-01…07 + bổ sung: phụ cấp % giữ nguyên `tyLe`; HĐ `ChamDut` giữa tháng (đoạn dừng đúng ngày); HĐ thay thế (đoạn chuyển HĐ); view trên SQLite và SQL Server cho cùng kết quả (test chạy SQLite; SQL Server kiểm bằng script tay sau migration); quyền NV / TBP / HR.

## 8. Bằng chứng

| Kết luận | Nguồn | Mức |
|---|---|---|
| View phải cú pháp chung, test dùng chung định nghĩa | `DinhNghiaView.cs` dòng 3–7; `tests/.../TaoCsdlTest.cs` dòng 6–18 | Đã xác minh |
| Phụ cấp có `SoTien` hoặc `TyLe`, theo ngày | `HopDongPhuCap.cs` | Đã xác minh |
| Lương thử việc lưu sẵn ở `LuongCoBan` / `LuongHieuQua` | `HopDong.cs` dòng 41–47 | Đã xác minh |
| `PhuCapApDung` thiếu `tyLe` trong 04 | 04 §1 dòng 77 | Đã xác minh (sai lệch tài liệu) |
| Hai query & quyền | 04 §2 dòng 137–138 | Theo tài liệu |

## 9. Vấn đề cần xác nhận

| ID | Vấn đề | Mức | Đề xuất |
|---|---|---|---|
| Q-3D-15 | `vw_LuongApDung`: view trả `TuNgayKeTiep` (exclusive) để giữ một định nghĩa chung, hay viết hai định nghĩa theo provider | Medium | View chung + `TuNgayKeTiep`; service tính `DenNgay` |
| Q-3D-16 | `luongApDungTheoKhoang` gộp đoạn liền kề có mức giống hệt? | Low | Gộp |
| LG-01 | Giới hạn độ dài khoảng truy vấn | Low | ≤ 366 ngày cho GraphQL; service nội bộ không giới hạn |
