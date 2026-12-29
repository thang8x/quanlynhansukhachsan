# Phân tích API – Tính lương tháng & xem bảng lương

| Thuộc tính | Giá trị |
|---|---|
| Module | M6 – Tính lương |
| Chức năng | Kế toán chạy engine tính lương cho kỳ đã chốt công, xem bảng lương nháp theo bộ phận, chi tiết từng NV (các khoản, đơn giá, snapshot), cảnh báo, xuất Excel |
| Mã tài liệu | M6-AN-03 |
| Phiên bản / ngày | v0.1 · 2026-12-27 |
| Trạng thái | **Đã duyệt** (2026-12-27) – mọi câu hỏi Q-AN / quyết định KT theo đề xuất BA |
| Thực hiện | Claude Code (skill `business-analyze`) |
| Liên quan | PRD §7.1, §7.2, §10 · [khai quát](khai-quat-chuc-nang-m6.md) §6, §9 · [M6-AN-01](cau-hinh-luong-api-analysis.md) · [M6-AN-02](bien-dong-luong-api-analysis.md) · [M6-AN-04](duyet-khoa-bang-luong-api-analysis.md) · [M6-AN-07](engine-tinh-luong-hieu-nang.md) |
| Đợt dự kiến | **6B** |

> Tất cả API là **Planned**. Không có Query / Mutation `tinhLuong*`, `bangLuong*` trong `schema.graphql` (2026-12-27). Tên `tinhLuongThang`, `bangLuong`, `chiTietBangLuong` theo ROADMAP / khai quát §14 (CLAUDE.md §7 cũng nêu `tinhLuongNhanVien` làm ví dụ đặt tên – dùng `tinhLuongThang` vì tính theo kỳ cho toàn KS).

## 1. Tổng quan

| Nội dung | Mô tả |
|---|---|
| Mục đích | Sinh / sinh lại `BangLuong` (Nháp) + `BangLuongChiTiet` + `KhoanLuongDong` cho mọi NV thuộc kỳ, theo chuỗi công thức PRD §7.2 (21 bước – khai quát §9) |
| Người dùng | Kế toán tính (`BANG_LUONG.TINH`); HR / GM / Kế toán xem (`BANG_LUONG.XEM`) |
| Điều kiện | `KyLuong.TrangThai = DaChotCong` (M5 đã chốt công); bảng lương chưa có hoặc đang `Nhap`; cấu hình đủ (khoản hệ thống, biểu thuế, tham số hiệu lực ngày cuối kỳ) |
| Đầu vào | M5 `BangCong` (đã chốt), M4 phiếu OT đã duyệt, M3 HĐ / phụ cấp / lương theo đoạn, M2 NV / NPT / ngân hàng, M6-AN-02 biến động / quỹ SVC / hệ số |
| Đầu ra | Bảng lương Nháp + danh sách cảnh báo; tổng thực lĩnh |
| Ngoài phạm vi | Duyệt / khóa (M6-AN-04); phiếu lương (M6-AN-05) |

### 1.1 Hiện trạng đã xác minh

| # | Kết luận | Nguồn | Trạng thái |
|---|---|---|---|
| H1 | `BangLuong`: `KyLuongId` unique (filter `DaXoa=0`), `TrangThai` (mặc định Nhap), `ThoiDiemTinh/Duyet/Khoa` UTC, `NguoiDuyetId` FK AspNetUsers, `TongThucLinh`; `ChiTiet` cascade | `BangLuong.cs`; `LuongConfiguration.cs:77-86` | Đã xác minh |
| H2 | `BangLuongChiTiet`: snapshot (BoPhan, ChucDanh, NhomLaoDong, HinhThucTraLuong, LuongCoBan, LuongDongBaoHiem, NgayCongChuan, DonGiaNgay, DonGiaGio, SoNguoiPhuThuoc, NganHang ≤ 100, SoTaiKhoan ≤ 30) + kết quả (TongThuNhap, ThuNhapChiuThue, ThuNhapTinhThue, KhauTruBaoHiem, ThueTNCN, ThucLinh) + `ThamSoSnapshot` (JSON); unique `(BangLuongId, NhanVienId)`; check `LuongCoBan, LuongDongBaoHiem, KhauTruBaoHiem, ThueTNCN, SoNguoiPhuThuoc ≥ 0` | `BangLuongChiTiet.cs`; `LuongConfiguration.cs:88-104` | Đã xác minh |
| H3 | `KhoanLuongDong`: `SoLuong?`, `DonGia?`, `HeSo?` (**phần trăm**, 150.00 = 150 %), `SoTien`, `GhiChu ≤ 500`; **unique `(BangLuongChiTietId, KhoanLuongId)`** | `KhoanLuongDong.cs`; `LuongConfiguration.cs:106-116` | Đã xác minh |
| H4 | `BangLuongChiTiet.ThucLinh` **không** có check ≥ 0 (cho phép âm để cảnh báo) | `LuongConfiguration.cs:92-93` | Đã xác minh |
| H5 | `BangLuongChiTiet.HopDongId` là **một** HĐ – không biểu diễn được NV có 2 HĐ trong kỳ (tái ký / chuyển loại giữa tháng) | `BangLuongChiTiet.cs:17` | Đã xác minh |
| H6 | `KyLuong` chuyển `DaChotCong` khi `chotBangCong` (M5); `moKhoaBangCong` đưa về `Mo` và **không kiểm tra bảng lương** | `ChotKyService.cs:89, 96-117` | Đã xác minh |
| H7 | Interceptor audit ghi `AuditLog` cho **mọi** bản ghi `BaseEntity` được thêm / sửa (JSON toàn bộ cột) bằng lượt `SaveChanges` thứ hai; `Remove` → xóa mềm | `AuditableEntityInterceptor.cs:68-120` | Đã xác minh |
| H8 | `PhieuOTPhanDoan.HeSo` dạng decimal (thang đo cần đối chiếu với `KhoanLuongDong.HeSo` dạng %) | `PhieuOTPhanDoan.cs:21-22` | Đã xác minh – thang đo **chưa** xác minh |
| H9 | Có tiện ích `KhoaUngDungAsync(taiNguyen)` (khóa ứng dụng trong transaction) và `TrongTransactionAsync` | `IAppDbContext.cs:99, 111`; dùng ở `ChotKyService.cs:39` | Đã xác minh |

## 2. Quy trình

```mermaid
sequenceDiagram
    actor KT as Kế toán
    participant FE as Màn Bảng lương
    participant API as tinhLuongThang
    participant SV as TinhLuongService
    participant EN as Engine (hàm thuần)
    participant DB as SQL Server
    KT->>FE: Chọn kỳ, bấm "Tính lương"
    FE->>API: mutation (kyLuongId, rowVersion?)
    API->>SV: TinhAsync
    SV->>DB: BEGIN TRAN + khóa ứng dụng BangLuong:{ky}
    SV->>DB: kiểm kỳ DaChotCong, bảng Nhap
    SV->>DB: nạp lô (~12 truy vấn, AsNoTracking)
    SV->>EN: Tinh(duLieuKy) – không I/O
    EN-->>SV: dòng lương + khoản + cảnh báo
    SV->>DB: xóa chi tiết Nháp cũ + chèn lô mới
    SV->>DB: COMMIT
    SV-->>API: TomTatBangLuong + cảnh báo
    API-->>FE: payload
    FE->>FE: refetch bangLuong, hiển thị cảnh báo
```

Chi tiết nạp dữ liệu, cấu trúc engine, transaction và mục tiêu hiệu năng: **[M6-AN-07](engine-tinh-luong-hieu-nang.md)**.

## 3. Danh sách API

| Mã | Tên (đề xuất) | Loại | Mục đích | Quyền | Trạng thái |
|---|---|---|---|---|---|
| API-LUONG-TL-01 | `tinhLuongThang` | Mutation | Tính / tính lại bảng Nháp của kỳ | `BANG_LUONG.TINH` | Planned |
| API-LUONG-TL-02 | `bangLuong` | Query | Tiêu đề bảng + tổng theo bộ phận + cảnh báo tổng hợp + danh sách dòng (phân trang) | `BANG_LUONG.XEM` | Planned |
| API-LUONG-TL-03 | `chiTietBangLuong` | Query | Một dòng NV: các khoản, snapshot, cảnh báo | `BANG_LUONG.XEM` | Planned |
| API-LUONG-TL-04 | `xuatBangLuong` | Query → `TepXuat` | Xuất Excel bảng lương đang lọc | `BANG_LUONG.XEM` | Planned – **mới** (khai quát §11 nêu "xuất Excel", chưa đặt tên) |

Không có REST (tải Excel qua `GET /tep/xuat/{id}` có sẵn). Quy ước chung: [M6-AN-01 §4](cau-hinh-luong-api-analysis.md#4-quy-ước-chung-cho-mọi-api-trong-tài-liệu-áp-dụng-mục-73--78--710-của-mẫu).

## 4. Phân tích chi tiết

### API-LUONG-TL-01 — `tinhLuongThang`

#### 7.1 Thông tin định danh
| Thuộc tính | Giá trị |
|---|---|
| Loại / operation | GraphQL Mutation · `TinhLuongThang` |
| Mục đích | Chạy engine cho toàn bộ NV của kỳ (không tính lẻ từng NV ở phiên bản đầu – Q-AN03-01) |
| Trạng thái | Planned |
| Backend | `LuongMutations.TinhLuongThangAsync` → `ITinhLuongService.TinhAsync` → `NapDuLieuLuong` + `EngineLuong` (thuần) + `GhiBangLuong` |
| Frontend | Chưa triển khai |
| Authorization | `BANG_LUONG.TINH` (Kế toán) |

#### 7.2 Quy tắc nghiệp vụ (đề xuất)
- BR-TL-01: Chỉ khi `KyLuong.TrangThai = DaChotCong`. Kỳ `Mo` ⇒ `KY_LUONG_CHUA_CHOT_CONG`; `DaKhoa` ⇒ `KY_LUONG_DA_KHOA`.
- BR-TL-02: Bảng chưa có ⇒ tạo `Nhap`; đang `Nhap` ⇒ **thay toàn bộ** chi tiết; `ChoGMDuyet` / `DaDuyet` / `DaKhoa` ⇒ `BANG_LUONG_DA_TRINH` / `BANG_LUONG_DA_KHOA`.
- BR-TL-03 (tập NV): mọi NV có HĐ lao động (không phải HĐ thử việc riêng? – theo M3 cả HĐ thử việc đều trả lương) hiệu lực ≥ 1 ngày trong `[TuNgay, DenNgay]`, **cộng** NV đã nghỉ việc có biến động / thanh toán nghỉ việc phát sinh trong kỳ.
- BR-TL-04: NV thuộc tập nhưng **không có `BangCong`** của kỳ ⇒ lỗi chặn (cảnh báo mức `CHAN`), vẫn sinh dòng với lương thời gian = 0 để Kế toán thấy (không chặn cả lần tính) – bảng không trình duyệt được khi còn cảnh báo chặn (M6-AN-04).
- BR-TL-05: Thiếu cấu hình (khoản hệ thống, biểu thuế hoặc tham số bắt buộc hiệu lực ngày cuối kỳ) ⇒ **dừng cả lần tính** `CAU_HINH_LUONG_THIEU` kèm `chiTiet` = danh sách mã thiếu.
- BR-TL-06: Mọi tham số, biểu thuế lấy theo **ngày cuối kỳ** (`KyLuong.DenNgay`) – một kỳ một bộ giá trị; trừ lương HĐ tách theo đoạn (bước 2).
- BR-TL-07: Kết quả **tất định**: cùng đầu vào ⇒ cùng kết quả (không phụ thuộc thứ tự NV, giờ chạy). Phần lẻ SVC phân bổ theo quy tắc cố định (Q-M6-14).
- BR-TL-08: Ghi `ThoiDiemTinh` (UTC), reset `CanTinhLai = false`, cập nhật `TongThucLinh`.
- BR-TL-09: Một `AuditLog` tổng hợp cho lần tính (người, thời điểm, số NV, tổng thực lĩnh, số cảnh báo) – thay cho audit từng dòng (quyết định KT-02 ở M6-AN-07).
- BR-TL-10: Tính lại xóa **cứng** chi tiết Nháp cũ (Q-M6-16; KT-01 ở M6-AN-07).

#### 7.3 Cách gọi
```graphql
mutation TinhLuongThang($input: TinhLuongThangInput!) {
  tinhLuongThang(input: $input) {
    ketQua {
      bangLuongId trangThai thoiDiemTinh soNhanVien tongThuNhap tongThucLinh
      canhBao { ma mucDo soNhanVien }
      thoiGianXuLyMs
    }
    loi { ... on LoiNghiepVu { ma thongDiep chiTiet } }
  }
}
```

#### 7.4 Input `TinhLuongThangInput`
| Field | Backend | GraphQL | Nullable | Required | Default | Validation | Ý nghĩa |
|---|---|---|---:|---:|---|---|---|
| `kyLuongId` | `int` | `Int!` | Không | Có | — | tồn tại | |
| `rowVersion` | `string?` | `String` | Có | Khi bảng đã tồn tại | — | `DongThoi` trên `BangLuong` | Chống hai Kế toán tính / duyệt chồng; lần đầu (chưa có bảng) gửi null |

#### 7.5 Kết quả – `TomTatTinhLuong`
| Field | Kiểu | Nullable | Ý nghĩa |
|---|---|---:|---|
| `bangLuongId` | `Int!` | Không | |
| `trangThai` | `TrangThaiBangLuong!` | Không | Luôn `NHAP` |
| `thoiDiemTinh` | `DateTime!` | Không | UTC – FE hiển thị giờ địa phương |
| `soNhanVien` | `Int!` | Không | Số dòng |
| `tongThuNhap`, `tongThucLinh` | `Decimal!` | Không | |
| `canhBao` | `[TongCanhBao!]!` | Không | `ma String!`, `mucDo MucDoCanhBao!` (`CHAN` / `CANH_BAO`), `soNhanVien Int!` |
| `thoiGianXuLyMs` | `Int!` | Không | Đo hiệu năng (PRD §10) |
| `rowVersion` | `String!` | Không | Của `BangLuong` sau tính |

#### 7.6 Flow chi tiết
1. Resolver `[Authorize(Policy = BangLuongTinh)]` → service.
2. `TrongTransactionAsync` → `KhoaUngDungAsync($"BangLuong:{kyLuongId}")` (serialize lần tính / nhập biến động / trình duyệt của cùng kỳ).
3. Kiểm BR-TL-01/02, `DongThoi`.
4. `NapDuLieuLuong.NapAsync(ky)` – nạp lô, `AsNoTracking` + projection (M6-AN-07 §3).
5. Kiểm BR-TL-05 trên dữ liệu đã nạp.
6. `EngineLuong.Tinh(duLieuKy)` – thuần, đồng bộ, không I/O; trả `KetQuaKy { Dong[], CanhBao[] }`.
7. `GhiBangLuong`: tạo / lấy `BangLuong`; `ExecuteDeleteAsync` chi tiết cũ (cascade `KhoanLuongDong` ở DB); `AddRange` chi tiết + khoản; cập nhật tiêu đề; một `SaveChanges` (đã tắt audit dòng – KT-02); thêm một `AuditLog` tổng hợp.
8. Commit; trả `TomTatTinhLuong`.

#### 7.7 Quy tắc biên
- Tăng lương giữa kỳ: 2 đoạn lương ⇒ **một** dòng `LUONG_TG` (unique H3) với `SoTien` = tổng các đoạn, `SoLuong` = tổng công, `DonGia` = **null**, `GhiChu` mô tả đoạn (*đề xuất*); chi tiết đoạn lưu trong snapshot JSON để phiếu lương hiển thị – Q-AN03-02.
- NV có 2 HĐ trong kỳ (H5): `HopDongId` = HĐ hiệu lực **ngày cuối cùng NV làm trong kỳ**; snapshot ghi danh sách HĐ – Q-AN03-03.
- NV nghỉ việc giữa kỳ: lương theo công đến ngày nghỉ + khoản thanh toán nghỉ việc (bước 12); BH: Q-M6-17 / ngưỡng 14 ngày.
- Thực lĩnh âm: lưu âm (H4), cảnh báo `CHAN` (Q-M6-19).
- Hai Kế toán bấm cùng lúc: khóa ứng dụng tuần tự hóa; người thứ hai chạy sau (kết quả giống nhau) hoặc lỗi `DU_LIEU_DA_THAY_DOI` nếu gửi `rowVersion` cũ.
- `moKhoaBangCong` (M5) giữa chừng: sau khi M5 mở khóa, kỳ về `Mo` ⇒ lần tính sau bị chặn BR-TL-01; **cần sửa M5** để chặn mở khóa khi bảng lương đã trình (M6-AN-04 §API-LUONG-DK-06).

#### 7.8 Authorization
| Nội dung | Kết quả |
|---|---|
| Đăng nhập | Có (JWT) |
| Policy | `BANG_LUONG.TINH` |
| Phạm vi dữ liệu | Toàn KS (quyền không có phạm vi bộ phận) – service vẫn kiểm `PhamVi(BangLuongTinh) = ToanBo` để phòng vai trò tùy biến gán phạm vi hẹp ⇒ `KHONG_DU_QUYEN` |
| Hành vi thiếu quyền | `AUTH_NOT_AUTHORIZED` |

#### 7.9 Database
| Entity | Thao tác | Mục đích |
|---|---|---|
| `KyLuong`, `BangCong`, `PhieuOT` + `PhieuOTPhanDoan`, `LuongApDungView`, `HopDong`, `HopDongPhuCap`, `LoaiPhuCap`, `NhanVien`, `NguoiPhuThuoc`, `CapBac`, `BoPhan`, `SoDuNghi`/`KyPhepNam`, `BienDongLuong`, `HeSoHieuQuaThang`*, `KhoanLuong`, `BieuThueTNCN`, `ThamSoHeThong`, `HoSoThueNam` | SELECT | Đầu vào (M6-AN-07 §3) |
| `BangLuong` | INSERT / UPDATE | Tiêu đề |
| `BangLuongChiTiet`, `KhoanLuongDong` | DELETE (cứng, Nháp) + INSERT lô | Kết quả |
| `AuditLog` | INSERT 1 dòng | Truy vết lần tính |

Transaction: toàn bộ bước 2–8 trong **một** transaction; lỗi bất kỳ ⇒ rollback, bảng Nháp cũ giữ nguyên.

#### 7.10 Lỗi (mã đề xuất)
| Trường hợp | `loi.ma` | Frontend |
|---|---|---|
| Kỳ chưa chốt công | `KY_LUONG_CHUA_CHOT_CONG` | Hướng dẫn sang Bảng công (M5) |
| Kỳ đã khóa | `KY_LUONG_DA_KHOA` | |
| Bảng đã trình / duyệt | `BANG_LUONG_DA_TRINH` | |
| Thiếu cấu hình | `CAU_HINH_LUONG_THIEU` (`chiTiet` = mã) | Liên kết sang Cấu hình lương |
| Đua cập nhật | `DU_LIEU_DA_THAY_DOI` | Refetch |
| Lỗi hệ thống / timeout | `LoiHeThongErrorFilter` (không lộ chi tiết) | Thông báo lỗi chung |

Cảnh báo **không** làm mutation lỗi; trả trong `ketQua.canhBao`.

#### 7.11 Hợp đồng FE
| Nội dung | Quy định |
|---|---|
| Nút | "Tính lương" (lần đầu) / "Tính lại" (Nháp); ẩn khi không có `BANG_LUONG.TINH` hoặc trạng thái khác Nháp |
| Xác nhận | Q-code trước khi tính lại ("thay toàn bộ kết quả hiện có") |
| Loading | Overlay + thanh tiến trình bất định; vô hiệu hóa nút (chống gửi lặp); timeout client ≥ 60 s |
| Sau thành công | Refetch `bangLuong`, `danhSachKyLuong`; toast N + tóm tắt cảnh báo; nếu có `CHAN` ⇒ InfoBar đỏ |

#### 7.12 Pagination – Không áp dụng.

#### 7.13 Kiểm thử đề xuất
- Unit (engine thuần – `tests/Application/Luong/`): ≥ 20 tình huống khai quát §16 khớp tính tay; thuế lũy tiến biên mỗi bậc; trần BH; SVC tổng phân bổ = quỹ; tất định (đảo thứ tự NV ⇒ kết quả như nhau).
- Service (SQLite): kỳ Mo bị chặn · kỳ khóa · tính lại thay hết dòng cũ (không còn dòng xóa mềm) · thiếu biểu thuế ⇒ `CAU_HINH_LUONG_THIEU` · NV không bảng công ⇒ cảnh báo CHAN · rollback khi lỗi giữa chừng giữ bảng cũ.
- API: thiếu quyền (HR, GM) · `loi.ma` đúng.
- Hiệu năng: 500 NV dữ liệu mẫu < 30 s trên SQL Server (mục tiêu nội bộ < 10 s) – M6-AN-07 §8.
- Hồi quy: chốt / mở khóa công M5 sau khi đã có bảng Nháp.

#### 7.14 Bằng chứng
| Kết luận | Nguồn | Trạng thái |
|---|---|---|
| Trạng thái kỳ / bảng | `TrangThaiKyLuong`, `TrangThaiBangLuong` enums | Đã xác minh |
| Unique một bảng / kỳ | `LuongConfiguration.cs:82` | Đã xác minh |
| Unique một dòng / khoản / NV | `LuongConfiguration.cs:112` | Đã xác minh |
| Audit mọi dòng | `AuditableEntityInterceptor.cs:96-118` | Đã xác minh |
| Chuỗi công thức | PRD §7.2, khai quát §9 | Theo tài liệu |
| BR-TL-* | — | Đề xuất |

#### 7.15 Câu hỏi – §7.

---

### API-LUONG-TL-02 — `bangLuong`

#### 7.1 Thông tin định danh
| Thuộc tính | Giá trị |
|---|---|
| Loại / operation | Query · `BangLuong(kyLuongId: Int!)` → `BangLuongKy` (nullable – null khi kỳ chưa tính) |
| Authorization | `BANG_LUONG.XEM` (HR, Kế toán, GM – phạm vi toàn bộ) |

#### 7.2 Quy tắc
- Trả tiêu đề + tổng theo bộ phận (từ snapshot `BoPhanId` trên dòng, **không** từ bộ phận hiện tại) + danh sách dòng qua field con có phân trang.
- Cờ `canTinhLai` cho biết đầu vào đã đổi sau lần tính (biến động, cấu hình, công).

#### 7.3 Cách gọi
```graphql
query BangLuong($kyLuongId: Int!, $boPhanId: Int, $timKiem: String, $chiCoCanhBao: Boolean, $first: Int, $after: String) {
  bangLuong(kyLuongId: $kyLuongId) {
    id trangThai thoiDiemTinh thoiDiemDuyet thoiDiemKhoa nguoiDuyet canTinhLai lyDoTraLai
    soNhanVien tongThuNhap tongKhauTruBaoHiem tongThueTNCN tongThucLinh rowVersion
    tongTheoBoPhan { boPhanId tenBoPhan soNhanVien tongThuNhap tongThucLinh }
    canhBao { ma mucDo soNhanVien }
    dong(boPhanId: $boPhanId, timKiem: $timKiem, chiCoCanhBao: $chiCoCanhBao, first: $first, after: $after) {
      totalCount
      pageInfo { hasNextPage endCursor }
      nodes { id nhanVienId maNhanVien hoTen tenBoPhan tenChucDanh nhomLaoDong ngayCongChuan
              congHuongLuong tongThuNhap khauTruBaoHiem thueTNCN thucLinh soCanhBao coCanhBaoChan }
    }
  }
}
```

#### 7.4 Input
| Field | Kiểu | Nullable | Default | Ý nghĩa |
|---|---|---:|---|---|
| `kyLuongId` | `Int!` | Không | — | |
| `dong.boPhanId` | `Int` | Có | null = tất cả | Lọc theo **bộ phận snapshot** |
| `dong.timKiem` | `String` | Có | — | Mã / tên NV không dấu |
| `dong.chiCoCanhBao` | `Boolean` | Có | false | |
| `dong.first/after` | paging | | 50 / max 200 | Sắp `tenBoPhan, maNhanVien` ổn định |

#### 7.5 Kết quả (trích)
| Field | Kiểu | Nullable | Ghi chú |
|---|---|---:|---|
| `trangThai` | `TrangThaiBangLuong!` | Không | enum mới vào schema: `NHAP`, `CHO_GM_DUYET`, `DA_DUYET`, `DA_KHOA` |
| `thoiDiemTinh/Duyet/Khoa` | `DateTime` | Có | UTC |
| `nguoiDuyet` | `String` | Có | Họ tên (không trả id tài khoản) |
| `lyDoTraLai` | `String` | Có | *cột đề xuất mới* |
| `canTinhLai` | `Boolean!` | Không | *cột đề xuất mới* |
| `dong.nodes[].congHuongLuong` | `Decimal!` | Không | Tổng công hưởng lương (bước 4) – đọc từ snapshot |
| `dong.nodes[].coCanhBaoChan` | `Boolean!` | Không | |

#### 7.6 Flow
Policy → service: `BangLuong` AsNoTracking theo kỳ (null ⇒ trả null); tổng theo bộ phận = một truy vấn `GroupBy(BoPhanId)`; cảnh báo tổng hợp từ cột cảnh báo của dòng (*đề xuất* `CanhBao` JSON hoặc bảng con – M6-AN-07 §6); `dong` = `IQueryable` projection, HotChocolate phân trang. Không N+1: tên bộ phận / chức danh join trong projection.

#### 7.8 Authorization
Chức năng: `BANG_LUONG.XEM`. Dữ liệu: toàn KS. **TBP không xem** (không có quyền – khai quát §4). Không có field lương nào lộ qua type khác (VD `NhanVien`) – kiểm khi thiết kế 04.

#### 7.10 Lỗi
`KY_LUONG_KHONG_TON_TAI`; thiếu quyền.

#### 7.11 FE
Trang "Bảng lương": header trạng thái + thanh hành động (M6-AN-04), thẻ tổng theo bộ phận, lưới dòng (cột tiền căn phải, cột cảnh báo icon + tooltip), drawer chi tiết (TL-03). Empty state khi `bangLuong = null`: "Kỳ chưa tính lương" + nút Tính (nếu có quyền). InfoBar vàng khi `canTinhLai`.

#### 7.12 Pagination
Cursor (HotChocolate `UsePaging`), `IncludeTotalCount = true`, mặc định 50, tối đa 200; sắp ổn định `TenBoPhanSnapshot, MaNhanVien, Id`.

#### 7.13 Kiểm thử
Kỳ chưa tính ⇒ null · tổng theo bộ phận = tổng dòng · lọc bộ phận dùng snapshot (NV đổi bộ phận sau khi tính vẫn nằm bộ phận cũ) · TBP bị chặn · phân trang ổn định.

---

### API-LUONG-TL-03 — `chiTietBangLuong`

#### 7.1 Thông tin định danh
| Thuộc tính | Giá trị |
|---|---|
| Loại / operation | Query · `ChiTietBangLuong(id: Int!)` → `DongBangLuong!` |
| Authorization | `BANG_LUONG.XEM` (NV xem phiếu của mình dùng `phieuLuongCuaToi` – M6-AN-05, không dùng API này) |

#### 7.5 Kết quả – `DongBangLuong`
| Nhóm | Field | Kiểu | Nullable |
|---|---|---|---:|
| Định danh | `id`, `bangLuongId`, `nhanVienId`, `maNhanVien`, `hoTen` | | Không |
| Snapshot | `tenBoPhan`, `tenChucDanh`, `nhomLaoDong`, `hinhThucTraLuong`, `soHopDong`, `luongCoBan`, `luongDongBaoHiem`, `ngayCongChuan`, `donGiaNgay`, `donGiaGio`, `soNguoiPhuThuoc` | | Không |
| Snapshot | `nganHang`, `soTaiKhoan` | `String` | **Có** (thiếu ⇒ cảnh báo) |
| Kết quả | `tongThuNhap`, `thuNhapChiuThue`, `thuNhapTinhThue`, `khauTruBaoHiem`, `thueTNCN`, `thucLinh` | `Decimal!` | Không |
| Khoản | `khoan: [KhoanLuongDongDto!]!` – `maKhoan`, `tenKhoan`, `loai`, `soLuong Decimal`, `donGia Decimal`, `heSo Decimal` (**%**), `soTien Decimal!`, `ghiChu String` | | soLuong / donGia / heSo **có** null |
| Đoạn lương | `doanLuong: [DoanLuongDong!]!` – từ snapshot (tuNgay, denNgay `LocalDate!`, luongCoBan, cong, soTien) | | Không |
| Công | `cong: CongTomTat!` – các cột `BangCong` dùng để tính (snapshot) | | Không |
| Cảnh báo | `canhBao: [CanhBaoDong!]!` – `ma`, `mucDo`, `thamSo [String!]!` | | Không |
| Tham số | `thamSoApDung: [ThamSoApDung!]!` – mã, giá trị (đọc từ `ThamSoSnapshot`) | | Không |

`soTaiKhoan`: **che** một phần (`****1234`) cho GM / HR; hiển thị đủ cho Kế toán (`BANG_LUONG.KHOA`)? – Q-AN03-04.

#### 7.6 Flow
Một truy vấn chi tiết + khoản (projection), parse JSON snapshot trong service (không trả chuỗi JSON thô cho FE).

#### 7.10 Lỗi
`BANG_LUONG_DONG_KHONG_TON_TAI`; thiếu quyền.

#### 7.11 FE
Drawer phải 560 px: khối "Thu nhập" / "Khấu trừ" / "Thực lĩnh"; bảng khoản (số lượng × đơn giá × hệ số = số tiền); tab "Đầu vào" (công, đoạn lương, tham số); cảnh báo InfoBar trên cùng.

#### 7.13 Kiểm thử
Tổng khoản thu nhập = `tongThuNhap` · tổng khấu trừ + thực lĩnh = tổng thu nhập · NV 2 đoạn lương hiển thị 2 đoạn · `heSo` OT 150 hiển thị "150 %".

---

### API-LUONG-TL-04 — `xuatBangLuong`

- **7.1:** Query · `XuatBangLuong(kyLuongId: Int!, boPhanId: Int)` → `TepXuat!` · `BANG_LUONG.XEM`. Khuôn `xuatDanhSachHopDong` (`HopDongQueries.cs:32`) + `KhoTepXuat` (tải một lần, 10 phút, chỉ người tạo – đã xác minh).
- **7.2:** Sheet 1: dòng NV × cột khoản (cột động theo khoản có phát sinh, thứ tự `ThuTuHienThi`) + tổng; sheet 2: tổng theo bộ phận; tiêu đề có trạng thái bảng ("NHÁP – chưa duyệt" khi chưa khóa).
- **7.7:** Tệp chứa dữ liệu lương ⇒ không lưu đĩa (đã đúng với `KhoTepXuat`), tên tệp không chứa tên NV.
- **7.9:** SELECT như TL-02 (không phân trang, ≤ 500 dòng).
- **7.10:** `KY_LUONG_KHONG_TON_TAI`, `BANG_LUONG_CHUA_TINH`.
- **7.13:** số cột khớp khoản phát sinh · tổng Excel = `tongThucLinh` · người khác dùng link ⇒ 404.

## 5. Ma trận quyền

| Vai trò | Tính / tính lại | Xem bảng / chi tiết / xuất | Căn cứ |
|---|---|---|---|
| Kế toán | ✓ | ✓ | `BANG_LUONG.TINH`, `BANG_LUONG.XEM` |
| HR | — | ✓ | `BANG_LUONG.XEM` |
| GM | — | ✓ | `BANG_LUONG.XEM` |
| Admin, TBP, NV | — | — | — |

## 6. Ma trận trạng thái (phần của tài liệu này)

| `KyLuong` | `BangLuong` | `tinhLuongThang` | Kết quả |
|---|---|---|---|
| Mo | — | ✗ | `KY_LUONG_CHUA_CHOT_CONG` |
| DaChotCong | (chưa có) | ✓ | Tạo `Nhap` |
| DaChotCong | Nhap | ✓ | Thay chi tiết, `Nhap` |
| DaChotCong | ChoGMDuyet / DaDuyet | ✗ | `BANG_LUONG_DA_TRINH` |
| DaKhoa | DaKhoa | ✗ | `KY_LUONG_DA_KHOA` |

## 7. Vấn đề & câu hỏi

| ID | Vấn đề | Mức | Ảnh hưởng | Bằng chứng | Đề xuất |
|---|---|---|---|---|---|
| Q-AN03-01 | Có cần tính lại **một NV** (nhanh) thay vì cả kỳ? | Low | UX | — | Không ở bản đầu (cả kỳ < 10 s) |
| Q-AN03-02 | Tăng lương giữa kỳ: unique `(ChiTiet, Khoan)` không cho 2 dòng `LUONG_TG` | Medium | Phiếu lương, truy vết | H3 | Gộp 1 dòng + chi tiết đoạn trong snapshot (không sửa index) |
| Q-AN03-03 | NV có 2 HĐ trong kỳ: `HopDongId` chọn HĐ nào? | Medium | Báo cáo, M7 | H5 | HĐ hiệu lực ngày làm việc cuối cùng trong kỳ |
| Q-AN03-04 | Số tài khoản ngân hàng có che với HR / GM? | Low | Bảo mật | security-rbac | Che với người không có `BANG_LUONG.KHOA` |
| Q-AN03-05 | Thang đo `PhieuOTPhanDoan.HeSo` (1.5 hay 150) | Medium | Tiền OT | H8 | Xác minh ở thiết kế 03; engine chuẩn hóa về % khi ghi `KhoanLuongDong.HeSo` |
| F-AN03-01 | `moKhoaBangCong` (M5) không kiểm tra bảng lương ⇒ có thể mở công khi bảng đã trình / duyệt | **High** | Toàn vẹn số liệu lương | H6 | Sửa M5 ở đợt 6C: chặn khi `BangLuong.TrangThai ≥ ChoGMDuyet`; khi `Nhap` ⇒ cho mở + `CanTinhLai = true` (M6-AN-04) |
| F-AN03-02 | Audit từng dòng + lượt `SaveChanges` thứ hai khi chèn ~8.000 bản ghi | **High** | Hiệu năng, phình `AuditLog` | H7 | KT-02 ở M6-AN-07 – **cần duyệt** vì đổi hành vi interceptor dùng chung |
