# Phân tích API – Cấu hình lương (khoản lương, biểu thuế TNCN, tham số lương / BH / thuế)

| Thuộc tính | Giá trị |
|---|---|
| Module | M6 – Tính lương |
| Chức năng | Kế toán / Admin quản lý danh mục khoản lương, biểu thuế TNCN lũy tiến và tham số tính lương theo ngày hiệu lực |
| Mã tài liệu | M6-AN-01 |
| Phiên bản / ngày | v0.1 · 2026-12-27 |
| Trạng thái | **Đã duyệt** (2026-12-27) – mọi câu hỏi Q-AN / quyết định KT theo đề xuất BA |
| Thực hiện | Claude Code (skill `business-analyze`) |
| Phạm vi khảo sát | Nhánh `develop` sau commit `f0e8dde`; `backend/src`, `backend/schema.graphql`, `frontend/src` |
| Liên quan | PRD §7.3, §1.4 · [khai quát M6](khai-quat-chuc-nang-m6.md) §7, §12, §14 · [M6-AN-07 engine](engine-tinh-luong-hieu-nang.md) |
| Đợt dự kiến | **6A** |

> **Lưu ý trạng thái API:** toàn bộ API trong tài liệu này là **Planned (Đề xuất)**. Không tìm thấy Query / Mutation / REST nào về khoản lương, biểu thuế hay tham số hệ thống trong `backend/schema.graphql` và `backend/src/HotelHR.Api` (đã grep `KhoanLuong`, `BieuThue`, `ThamSo` – 2026-12-27). Tên operation lấy theo khai quát §14 (đã nêu cho người dùng ở bước G0/G1), **chưa được duyệt**.

## 1. Tổng quan chức năng

| Nội dung | Mô tả |
|---|---|
| Mục đích | Cho phép thay đổi quy tắc tính lương **không cần sửa code**: thêm khoản thưởng / khấu trừ, cập nhật biểu thuế khi luật đổi, cập nhật tỷ lệ BH, lương cơ sở, giảm trừ gia cảnh theo **ngày hiệu lực** |
| Người dùng | Kế toán, Admin (quyền `CAU_HINH.SUA_LUONG`); HR / GM chỉ xem (đề xuất – xem §6) |
| Điều kiện trước | Có seed khoản lương hệ thống, biểu thuế 5 bậc hiệu lực 01/01/2026, tham số lương (*chưa có* – đợt 6A seed) |
| Đầu vào | Mã, tên, loại, cờ chịu thuế / tính BH, cách tính khoản; các bậc thuế; giá trị tham số + ngày hiệu lực |
| Đầu ra | Danh mục để engine dùng (M6-AN-07), lưới biến động (M6-AN-02), phiếu lương (M6-AN-05) |
| Trạng thái chính | Khoản: `DangHoatDong` true/false; biểu thuế / tham số: phiên bản theo `NgayHieuLuc` |
| Ngoài phạm vi | Công thức tự do (`CachTinh = CongThuc`) do người dùng soạn – xem Q-AN01-03; cấu hình loại phụ cấp HĐ (đã có ở M3: `LoaiPhuCap`) |

### 1.1 Hiện trạng đã xác minh

| # | Kết luận | Nguồn | Trạng thái |
|---|---|---|---|
| H1 | `KhoanLuong`: `Ma` (≤ 30, unique khi chưa xóa), `Ten` (≤ 200), `Loai`, `ChiuThue`, `TinhBaoHiem`, `CachTinh` (mặc định `NhapTay`), `CongThuc` (≤ 1000), `ThuTuHienThi`, `LaHeThong`, `DangHoatDong` (mặc định true) | `Domain/Entities/Luong/KhoanLuong.cs`; `LuongConfiguration.cs:52-62` | Đã xác minh |
| H2 | `BieuThueTNCN`: `NgayHieuLuc`, `Bac` (≥ 1), `ThuNhapTu` (≥ 0), `ThuNhapDen` (null = bậc cao nhất, > `ThuNhapTu`), `ThueSuat` (0–100, dạng phần trăm); unique `(NgayHieuLuc, Bac)` | `BieuThueTNCN.cs`; `LuongConfiguration.cs:118-130` | Đã xác minh |
| H3 | `ThamSoHeThong`: `Ma`, `GiaTri` (chuỗi), `NgayHieuLuc`, `MoTa`; index `(Ma, NgayHieuLuc)`; đọc qua `IThamSoService` (bản ghi `NgayHieuLuc` lớn nhất ≤ ngày) – **mỗi lần gọi một truy vấn** | `ThamSoHeThong.cs`; `ThamSoService.cs:26-34`; migration `KhoiTao` `IX_ThamSoHeThong_Ma_NgayHieuLuc` | Đã xác minh |
| H4 | `MaThamSo` đã có OT (`OT_HE_SO_*`, `OT_PHU_TROI_DEM`, `OT_PHU_TROI_DEM_OT`, `OT_GIO_CHUAN_NGAY`), `BH_NGUONG_TAM_DUNG_NGAY`, `CC_TRU_TOAN_BO_KHI_VUOT_DUNG_SAI`; **chưa có** mã BH / thuế / giảm trừ / lương cơ sở / SVC / đoàn phí | `Domain/Common/MaThamSo.cs` | Đã xác minh |
| H5 | Chưa có GraphQL nào đọc / sửa `ThamSoHeThong` (tham số hiện chỉ seed) | `schema.graphql` – không có `thamSo` | Đã xác minh |
| H6 | Quyền `CAU_HINH.SUA_LUONG` đã khai báo, gán mặc định Admin + Kế toán | `DanhSachQuyen.cs`, `VaiTroMacDinh.cs` | Đã xác minh |
| H7 | Enum `LoaiKhoanLuong` (ThuNhap, KhauTru), `CachTinhKhoanLuong` (CoDinh, TheoCong, NhapTay, CongThuc) có trong Domain nhưng **chưa** xuất hiện trong schema GraphQL | `Domain/Enums`; `schema.graphql` | Đã xác minh |
| H8 | Danh mục lương tối thiểu vùng đã có API (`danhSachLuongToiThieuVung`, `themLuongToiThieuVung`, `capNhatLuongToiThieuVung`) – **dùng lại**, không tạo tham số trùng | `schema.graphql:74, 768-771` | Đã xác minh |

## 2. Quy trình nghiệp vụ

```mermaid
flowchart LR
    A[Kế toán mở<br/>Cấu hình lương] --> B{Tab}
    B --> C[Khoản lương<br/>danhSachKhoanLuong]
    B --> D[Biểu thuế<br/>bieuThueTNCN]
    B --> E[Tham số<br/>thamSoLuong]
    C --> C1[taoKhoanLuong /<br/>capNhatKhoanLuong]
    D --> D1[capNhatBieuThue<br/>bộ bậc mới + ngày hiệu lực]
    E --> E1[capNhatThamSo<br/>giá trị mới + ngày hiệu lực]
    C1 & D1 & E1 --> F[(KhoanLuong · BieuThueTNCN ·<br/>ThamSoHeThong)]
    F --> G[Engine tinhLuongThang<br/>nạp theo ngày cuối kỳ]
```

**Nguyên tắc phiên bản (Đề xuất BR-CH-01):** biểu thuế và tham số **không sửa tại chỗ** bản ghi đã có hiệu lực ≤ ngày cuối của một kỳ lương đã khóa; thay đổi luật = thêm **phiên bản mới** có `NgayHieuLuc` mới. Bảng lương đã khóa vẫn đúng nhờ `ThamSoSnapshot` (khai quát §9 bước 21).

## 3. Danh sách API

Không tìm thấy REST endpoint trong phạm vi khảo sát; chức năng này không cần REST (quy tắc `graphql-api.md`: REST chỉ cho tệp).

| Mã | Tên API (đề xuất) | Loại | Mục đích | Quyền (đề xuất) | Trạng thái | Vị trí dự kiến |
|---|---|---|---|---|---|---|
| API-LUONG-CH-01 | `danhSachKhoanLuong` | Query | Danh mục khoản lương | `BANG_LUONG.XEM` hoặc `CAU_HINH.SUA_LUONG` | Planned | `Api/GraphQL/Queries/CauHinhLuongQueries.cs` |
| API-LUONG-CH-02 | `taoKhoanLuong` | Mutation | Thêm khoản không phải hệ thống | `CAU_HINH.SUA_LUONG` | Planned | `Api/GraphQL/Mutations/CauHinhLuongMutations.cs` |
| API-LUONG-CH-03 | `capNhatKhoanLuong` | Mutation | Sửa tên / cờ / thứ tự / ngừng dùng | `CAU_HINH.SUA_LUONG` | Planned | như trên |
| API-LUONG-CH-04 | `bieuThueTNCN` | Query | Các phiên bản biểu thuế (theo ngày hiệu lực) | `BANG_LUONG.XEM` hoặc `CAU_HINH.SUA_LUONG` | Planned | `CauHinhLuongQueries.cs` |
| API-LUONG-CH-05 | `capNhatBieuThue` | Mutation | Thêm / thay bộ bậc thuế cho một ngày hiệu lực | `CAU_HINH.SUA_LUONG` | Planned | `CauHinhLuongMutations.cs` |
| API-LUONG-CH-06 | `thamSoLuong` *(khai quát ghi `thamSoHeThong` – xem Q-AN01-01)* | Query | Tham số nhóm lương / BH / thuế, lịch sử hiệu lực | `BANG_LUONG.XEM` hoặc `CAU_HINH.SUA_LUONG` | Planned | `CauHinhLuongQueries.cs` |
| API-LUONG-CH-07 | `capNhatThamSo` | Mutation | Thêm giá trị mới có ngày hiệu lực cho một mã | `CAU_HINH.SUA_LUONG` | Planned | `CauHinhLuongMutations.cs` |

Service dự kiến: `Application/Services/Luong/CauHinh/KhoanLuongService.cs`, `BieuThueService.cs`, `ThamSoLuongService.cs` (mỗi file ≤ 300 dòng).

## 4. Quy ước chung cho mọi API trong tài liệu (áp dụng mục 7.3 / 7.8 / 7.10 của mẫu)

| Nội dung | Quy định (đã xác minh từ API hiện có) |
|---|---|
| Endpoint | `POST /graphql` (production qua SWA: `/api/graphql` – Phase 3) |
| Xác thực | JWT Bearer (ASP.NET Identity); thiếu / hết hạn token ⇒ lỗi `AUTH_NOT_AUTHENTICATED` của HotChocolate |
| Phân quyền | `[Authorize(Policy = DanhSachQuyen.Xxx)]` – policy sinh bởi `QuyenPolicyProvider`; thiếu quyền ⇒ GraphQL error `AUTH_NOT_AUTHORIZED` (FE đã xử lý chung) |
| Mutation | Input `XxxInput`, payload `{ ketQua, loi }`; lỗi nghiệp vụ `LoiNghiepVuException(ma, …)` ⇒ `loi[].ma` (UPPER_SNAKE) – FE ánh xạ sang mã E/W trong `frontend/src/i18n/maThongBao.ts` |
| Khóa lạc quan | Mutation sửa nhận `rowVersion` (base64) – `DongThoi` ⇒ `DU_LIEU_DA_THAY_DOI` |
| Kiểm tra chuỗi | `KiemTra.BatBuoc / TuyChon` ⇒ `DU_LIEU_KHONG_HOP_LE` |
| Kiểu | `DateOnly` → `LocalDate` (ngày nghiệp vụ, không múi giờ, `yyyy-MM-dd`); `decimal` → `Decimal`; `DateTime` UTC → `DateTime` |
| Audit | `BaseEntity` tự ghi `AuditLog` khi thêm / sửa (không cần code thêm) |
| Mã thông báo | Mã lỗi `ma` dưới đây là **đề xuất**; số E/W/N (dải **9xxx**) gán ở tài liệu 04 – chưa xác định |

## 5. Phân tích chi tiết từng API

### API-LUONG-CH-01 — `danhSachKhoanLuong`

#### 7.1 Thông tin định danh
| Thuộc tính | Giá trị |
|---|---|
| Loại / operation | GraphQL Query · `DanhSachKhoanLuong` |
| Mục đích | Liệt kê khoản lương cho tab cấu hình, lưới biến động (chọn khoản `NhapTay`), cột bảng lương |
| Trạng thái | Planned |
| Backend | `CauHinhLuongQueries.GetDanhSachKhoanLuongAsync` → `IKhoanLuongService.DanhSachAsync` (dự kiến) |
| Frontend | Chưa triển khai – dự kiến `frontend/src/graphql/luong/cauHinhLuong.graphql` |
| Authorization | Đề xuất: người có **một trong** `CAU_HINH.SUA_LUONG`, `BANG_LUONG.XEM`, `BANG_LUONG.TINH` (danh mục không nhạy cảm) – Q-AN01-02 |

#### 7.2 Quy tắc nghiệp vụ
- Sắp theo `Loai` (Thu nhập trước), rồi `ThuTuHienThi`, rồi `Ma`.
- Mặc định chỉ khoản `DangHoatDong`; tham số `baoGomNgungDung` cho tab cấu hình.
- Không trả `CongThuc` nếu Q-AN01-03 chọn bỏ `CachTinh = CongThuc`.

#### 7.3 Cách gọi (đề xuất)
```graphql
query DanhSachKhoanLuong($loai: LoaiKhoanLuong, $cachTinh: [CachTinhKhoanLuong!], $baoGomNgungDung: Boolean) {
  danhSachKhoanLuong(loai: $loai, cachTinh: $cachTinh, baoGomNgungDung: $baoGomNgungDung) {
    id ma ten loai chiuThue tinhBaoHiem cachTinh thuTuHienThi laHeThong dangHoatDong rowVersion
  }
}
```

#### 7.4 Tham số đầu vào
| Field | Backend | GraphQL | Nullable | Required | Default | Validation | Ý nghĩa |
|---|---|---|---:|---:|---|---|---|
| `loai` | `LoaiKhoanLuong?` | `LoaiKhoanLuong` | Có | Không | null = tất cả | enum hợp lệ (schema) | Lọc thu nhập / khấu trừ |
| `cachTinh` | `IReadOnlyList<CachTinhKhoanLuong>?` | `[CachTinhKhoanLuong!]` | Có | Không | null = tất cả | enum | Lưới biến động truyền `[NHAP_TAY]` |
| `baoGomNgungDung` | `bool?` | `Boolean` | Có | Không | `false` | — | Tab cấu hình truyền `true` |

#### 7.5 Kết quả – `[KhoanLuong!]!`
| Field | Kiểu | Nullable | Ý nghĩa | Nguồn |
|---|---|---:|---|---|
| `id` | `Int!` | Không | Khóa | `KhoanLuong.Id` |
| `ma` | `String!` | Không | Mã ổn định (engine dùng mã hệ thống) | `Ma` |
| `ten` | `String!` | Không | Tên hiển thị (không dịch – dữ liệu người dùng; khoản hệ thống: FE có thể dịch theo `ma`, Q-AN01-04) | `Ten` |
| `loai` | `LoaiKhoanLuong!` | Không | `THU_NHAP` / `KHAU_TRU` | `Loai` |
| `chiuThue` | `Boolean!` | Không | Cộng vào TNCT | `ChiuThue` |
| `tinhBaoHiem` | `Boolean!` | Không | Thông tin; lương đóng BH lấy từ HĐ (xem Q-AN01-05) | `TinhBaoHiem` |
| `cachTinh` | `CachTinhKhoanLuong!` | Không | | `CachTinh` |
| `thuTuHienThi` | `Int!` | Không | | `ThuTuHienThi` |
| `laHeThong` | `Boolean!` | Không | Khoản engine tính – khóa sửa mã / loại / cách tính | `LaHeThong` |
| `dangHoatDong` | `Boolean!` | Không | | `DangHoatDong` |
| `rowVersion` | `String!` | Không | base64 cho `capNhatKhoanLuong` | `RowVersion` |

#### 7.6 Flow
Frontend → JWT → policy → resolver → `KhoanLuongService.DanhSachAsync` → `db.KhoanLuong.AsNoTracking().Where(...).OrderBy(...).Select(dto)` → trả list. Không transaction.

#### 7.7 Điều kiện biên
Danh mục rỗng (chưa seed) ⇒ trả `[]`; FE hiển thị empty state "chưa cấu hình" và engine báo lỗi cấu hình (M6-AN-03).

#### 7.8 Authorization
Chức năng: policy như 7.1. Dữ liệu: không có phạm vi bản ghi (danh mục dùng chung).

#### 7.9 Database
| Entity | Thao tác | Field | Mục đích |
|---|---|---|---|
| `KhoanLuong` | SELECT | tất cả cột trên | Danh mục |

Global filter `DaXoa = 0` tự áp.

#### 7.10 Lỗi
| Trường hợp | Hành vi | Mã |
|---|---|---|
| Thiếu quyền | GraphQL error | `AUTH_NOT_AUTHORIZED` (có sẵn) |
| Enum sai | Lỗi validation schema HotChocolate | — |

#### 7.11 Hợp đồng FE
Composable dự kiến `useKhoanLuong()`; cache Apollo `cache-first` (danh mục ít đổi), refetch sau CH-02 / CH-03. Hiển thị cờ bằng badge Fluent + text (không chỉ màu).

#### 7.12 Pagination
Không áp dụng – danh mục < 100 dòng.

#### 7.13 Kiểm thử đề xuất
TC-CH01-01 lọc `cachTinh=[NHAP_TAY]` chỉ trả khoản nhập tay · TC-CH01-02 mặc định ẩn khoản ngừng dùng · TC-CH01-03 NV (vai trò 6) gọi ⇒ `AUTH_NOT_AUTHORIZED` · TC-CH01-04 thứ tự sắp ổn định.

#### 7.14 Bằng chứng
| Kết luận | Nguồn | Trạng thái |
|---|---|---|
| Cấu trúc field | `KhoanLuong.cs` | Đã xác minh |
| Tên API | khai quát §14 | Theo tài liệu (Draft) |
| Quyền đọc mở rộng cho `BANG_LUONG.XEM` | — | Suy luận cần xác nhận (Q-AN01-02) |

#### 7.15 Câu hỏi
Xem §8 (Q-AN01-02, 03, 04).

---

### API-LUONG-CH-02 — `taoKhoanLuong`

#### 7.1 Thông tin định danh
| Thuộc tính | Giá trị |
|---|---|
| Loại / operation | GraphQL Mutation · `TaoKhoanLuong` |
| Mục đích | Thêm khoản **không phải hệ thống** (VD thưởng lễ, phụ cấp điện thoại nhập tay, khấu trừ đồng phục) |
| Trạng thái | Planned |
| Backend | `CauHinhLuongMutations.TaoKhoanLuongAsync` → `KhoanLuongService.TaoAsync` |
| Authorization | `CAU_HINH.SUA_LUONG` |

#### 7.2 Quy tắc nghiệp vụ (đề xuất)
- BR-CH-02: Khoản tạo qua API luôn `LaHeThong = false` (không nhận từ client).
- BR-CH-03: `CachTinh` chỉ cho `NHAP_TAY` hoặc `CO_DINH` (số tiền cố định mỗi kỳ cho mọi NV áp dụng? – **chưa rõ ý nghĩa** `CoDinh` / `TheoCong` cho khoản người dùng tạo ⇒ Q-AN01-03). Phiên bản đầu đề xuất **chỉ `NHAP_TAY`**: giá trị đến từ `BienDongLuong`.
- BR-CH-04: `Ma` chữ hoa, số, gạch dưới, 2–30 ký tự, duy nhất (kể cả so với khoản hệ thống).
- BR-CH-05: Khoản `KHAU_TRU` thì `chiuThue` phải `false`; khấu trừ không giảm TNCT (trừ BH bắt buộc – do engine) – ⚖️ cần Kế toán xác nhận.

#### 7.3 Cách gọi
```graphql
mutation TaoKhoanLuong($input: TaoKhoanLuongInput!) {
  taoKhoanLuong(input: $input) {
    ketQua { id ma ten loai chiuThue tinhBaoHiem cachTinh thuTuHienThi laHeThong dangHoatDong rowVersion }
    loi { ... on LoiNghiepVu { ma thongDiep chiTiet } }
  }
}
```

#### 7.4 Input `TaoKhoanLuongInput`
| Field | Backend | GraphQL | Nullable | Required | Default | Validation | Ý nghĩa |
|---|---|---|---:|---:|---|---|---|
| `ma` | `string` | `String!` | Không | Có | — | trim, upper, regex `^[A-Z0-9_]{2,30}$`, unique (service + unique index `Ma` filter `DaXoa=0`) | |
| `ten` | `string` | `String!` | Không | Có | — | `KiemTra.BatBuoc`, ≤ 200 | |
| `loai` | `LoaiKhoanLuong` | `LoaiKhoanLuong!` | Không | Có | — | enum | |
| `chiuThue` | `bool` | `Boolean!` | Không | Có | — | BR-CH-05 | |
| `tinhBaoHiem` | `bool` | `Boolean!` | Không | Có | — | Q-AN01-05 | |
| `cachTinh` | `CachTinhKhoanLuong` | `CachTinhKhoanLuong!` | Không | Có | — | BR-CH-03 | |
| `thuTuHienThi` | `int` | `Int!` | Không | Có | — | 0–9999 | |

#### 7.5 Kết quả
`TaoKhoanLuongPayload { ketQua: KhoanLuong, loi: [TaoKhoanLuongError!] }` – `ketQua` như CH-01.

#### 7.6 Flow
Resolver → `KhoanLuongService.TaoAsync`: chuẩn hóa → kiểm tra regex / độ dài → `AnyAsync(Ma)` → `Add` → `LuuCoKiemTraAsync` (bắt `LaLoiTrungKhoa` ⇒ `KHOAN_LUONG_TRUNG_MA` khi đua) → DTO.

#### 7.7 Điều kiện biên
Trùng mã với khoản đã **xóa mềm**: unique index có filter `DaXoa=0` ⇒ cho phép tạo lại – đề xuất **chặn** để tránh nhầm lịch sử (service kiểm `IgnoreQueryFilters`) – Q-AN01-06.

#### 7.8 Authorization
`CAU_HINH.SUA_LUONG` (Admin, Kế toán). Không phạm vi bản ghi.

#### 7.9 Database
| Entity | Thao tác | Field |
|---|---|---|
| `KhoanLuong` | INSERT | tất cả; `LaHeThong=false`, `DangHoatDong=true`, `CongThuc=null` |
| `AuditLog` | INSERT | tự động |

Transaction: một `SaveChanges`. Retry tạo trùng ⇒ unique index chặn.

#### 7.10 Lỗi (mã đề xuất)
| Trường hợp | Mã `loi.ma` |
|---|---|
| Thiếu / quá dài tên, mã sai định dạng | `DU_LIEU_KHONG_HOP_LE` (có sẵn) |
| Trùng mã | `KHOAN_LUONG_TRUNG_MA` |
| Cách tính không cho phép | `KHOAN_LUONG_CACH_TINH_KHONG_HO_TRO` |
| Khấu trừ chịu thuế | `KHOAN_LUONG_KHAU_TRU_CHIU_THUE` |

#### 7.11 FE
Dialog Fluent "Thêm khoản lương"; mã tự viết hoa khi gõ; refetch CH-01; toast N-code thành công.

#### 7.12 Pagination – Không áp dụng.

#### 7.13 Kiểm thử
Happy path · trùng mã (kể cả khác hoa thường) · mã có dấu / khoảng trắng · `loai=KHAU_TRU, chiuThue=true` bị chặn · NV / HR (không quyền) bị chặn · client cố gửi `laHeThong` ⇒ schema không có field.

#### 7.14 Bằng chứng
Index unique `Ma` filter `ChuaXoa`: `LuongConfiguration.cs:60` (Đã xác minh). BR-CH-02..05: Đề xuất.

#### 7.15 Câu hỏi – Q-AN01-03, 05, 06.

---

### API-LUONG-CH-03 — `capNhatKhoanLuong`

#### 7.1 Thông tin định danh
| Thuộc tính | Giá trị |
|---|---|
| Loại / operation | GraphQL Mutation · `CapNhatKhoanLuong` |
| Mục đích | Sửa tên, cờ, thứ tự; ngừng / bật lại khoản |
| Trạng thái | Planned |
| Authorization | `CAU_HINH.SUA_LUONG` |

#### 7.2 Quy tắc (đề xuất)
- BR-CH-06: `ma` **không đổi** sau khi tạo (engine, biến động, snapshot tham chiếu theo mã).
- BR-CH-07: Khoản `LaHeThong`: chỉ sửa `ten`, `thuTuHienThi`; **không** sửa `loai`, `cachTinh`, `chiuThue`, `tinhBaoHiem`, `dangHoatDong` (cờ thuế / BH của khoản hệ thống là quy định pháp lý – đổi qua tham số, xem CH-07).
- BR-CH-08: Ngừng dùng khoản đang có `BienDongLuong` ở kỳ **chưa khóa** ⇒ chặn (`KHOAN_LUONG_DANG_DUNG`); kỳ đã khóa không ảnh hưởng (bảng lương lưu `KhoanLuongDong` + snapshot).
- BR-CH-09: Đổi `chiuThue` của khoản người dùng chỉ ảnh hưởng **lần tính sau**; bảng Nháp hiện có được đánh dấu cần tính lại (M6-AN-03 §cờ `CanTinhLai`).
- Không có API xóa: dùng ngừng dùng (`dangHoatDong=false`) – đúng quy tắc không xóa cứng bản ghi nghiệp vụ.

#### 7.4 Input `CapNhatKhoanLuongInput`
| Field | Backend | GraphQL | Nullable | Required | Validation |
|---|---|---|---:|---:|---|
| `id` | `int` | `Int!` | Không | Có | tồn tại |
| `rowVersion` | `string` | `String!` | Không | Có | `DongThoi` |
| `ten` | `string` | `String!` | Không | Có | ≤ 200 |
| `chiuThue` | `bool` | `Boolean!` | Không | Có | BR-CH-05, BR-CH-07 (khoản hệ thống phải giữ nguyên) |
| `tinhBaoHiem` | `bool` | `Boolean!` | Không | Có | BR-CH-07 |
| `thuTuHienThi` | `int` | `Int!` | Không | Có | 0–9999 |
| `dangHoatDong` | `bool` | `Boolean!` | Không | Có | BR-CH-07, BR-CH-08 |

`loai`, `cachTinh`, `ma` **không có** trong input (không cho sửa).

#### 7.5 Kết quả
`CapNhatKhoanLuongPayload { ketQua: KhoanLuong, loi }`.

#### 7.6 Flow
`TrongTransactionAsync` → load tracking → `db.KiemTra(entity, rowVersion)` → BR-CH-07 → nếu ngừng dùng: `BienDongLuong.Any(KhoanLuongId == id && KyLuong.TrangThai != DaKhoa)` → gán → nếu đổi cờ thuế: `BangLuong` Nháp ⇒ `CanTinhLai = true` → `LuuCoKiemTraAsync`.

#### 7.9 Database
`KhoanLuong` UPDATE; `BienDongLuong` SELECT (đếm); `BangLuong` UPDATE `CanTinhLai` (cột *đề xuất mới* – khai quát §12).

#### 7.10 Lỗi
`DU_LIEU_DA_THAY_DOI` · `DU_LIEU_KHONG_HOP_LE` · `KHOAN_LUONG_KHONG_TON_TAI` · `KHOAN_LUONG_HE_THONG_KHONG_SUA` · `KHOAN_LUONG_DANG_DUNG`.

#### 7.11 FE
Cùng dialog với CH-02 ở chế độ sửa; với khoản hệ thống: các field khóa có biểu tượng ổ khóa + tooltip i18n.

#### 7.12 Pagination – Không áp dụng.

#### 7.13 Kiểm thử
Sửa tên khoản hệ thống OK · đổi `chiuThue` khoản hệ thống bị chặn · ngừng khoản đang có biến động kỳ mở bị chặn · rowVersion cũ ⇒ `DU_LIEU_DA_THAY_DOI` · sau khi đổi cờ thuế, bảng Nháp có `canTinhLai = true`.

#### 7.14 Bằng chứng
`DongThoi`, `TrongTransactionAsync` có sẵn (`IAppDbContext.cs:99`) – Đã xác minh. BR-CH-06..09 – Đề xuất.

#### 7.15 Câu hỏi – Q-AN01-07.

---

### API-LUONG-CH-04 — `bieuThueTNCN`

#### 7.1 Thông tin định danh
| Thuộc tính | Giá trị |
|---|---|
| Loại / operation | GraphQL Query · `BieuThueTNCN` |
| Mục đích | Xem các phiên bản biểu thuế; FE nhóm theo `ngayHieuLuc` |
| Trạng thái | Planned |
| Authorization | như CH-01 |

#### 7.3 / 7.4 Cách gọi, input
```graphql
query BieuThueTNCN($ngay: LocalDate) {
  bieuThueTNCN(ngay: $ngay) { ngayHieuLuc dangApDung bac { id bac thuNhapTu thuNhapDen thueSuat } }
}
```
| Field | Backend | GraphQL | Nullable | Default | Ý nghĩa |
|---|---|---|---:|---|---|
| `ngay` | `DateOnly?` | `LocalDate` | Có | null = trả **mọi** phiên bản | Có ⇒ chỉ phiên bản hiệu lực tại ngày (`NgayHieuLuc` lớn nhất ≤ ngày) |

#### 7.5 Kết quả – `[PhienBanBieuThue!]!`
| Field | Kiểu | Nullable | Ý nghĩa |
|---|---|---:|---|
| `ngayHieuLuc` | `LocalDate!` | Không | Ngày nghiệp vụ, không múi giờ |
| `dangApDung` | `Boolean!` | Không | Là phiên bản hiệu lực hôm nay (giờ địa phương – `NgayGio`) |
| `bac` | `[BacThue!]!` | Không | Sắp theo `bac` |
| `bac[].thuNhapTu` / `thuNhapDen` | `Decimal!` / `Decimal` | Không / **Có** | null = không giới hạn trên |
| `bac[].thueSuat` | `Decimal!` | Không | **Phần trăm** (5.00 = 5 %) – FE không nhân 100 |

#### 7.6 Flow
`db.BieuThueTNCN.AsNoTracking()` → group theo `NgayHieuLuc` trong bộ nhớ (≤ vài chục dòng).

#### 7.7–7.12
Không phạm vi dữ liệu; không phân trang; lỗi chỉ thiếu quyền.

#### 7.13 Kiểm thử
`ngay` trước phiên bản đầu ⇒ `[]` · hai phiên bản ⇒ `dangApDung` đúng một · `thuNhapDen` null ở bậc cuối.

#### 7.14 Bằng chứng
Ý nghĩa `ThueSuat` dạng % và `ThuNhapDen` null: comment `BieuThueTNCN.cs:5, 11` – Đã xác minh.

---

### API-LUONG-CH-05 — `capNhatBieuThue`

#### 7.1 Thông tin định danh
| Thuộc tính | Giá trị |
|---|---|
| Loại / operation | GraphQL Mutation · `CapNhatBieuThue` |
| Mục đích | Ghi **cả bộ bậc** cho một `ngayHieuLuc` (thêm phiên bản mới hoặc thay phiên bản chưa dùng) |
| Trạng thái | Planned |
| Authorization | `CAU_HINH.SUA_LUONG` |

#### 7.2 Quy tắc (đề xuất)
- BR-CH-10: Bậc liên tục: bậc 1 `thuNhapTu = 0`; `thuNhapTu[i+1] = thuNhapDen[i]`; chỉ bậc cuối `thuNhapDen = null`; `thueSuat` tăng dần, 0–100; số bậc 1–10.
- BR-CH-11: Chỉ thay bộ bậc của `ngayHieuLuc` khi **chưa có bảng lương DaKhoa** nào có ngày cuối kỳ ≥ `ngayHieuLuc` dùng phiên bản đó; nếu đã dùng ⇒ `BIEU_THUE_DA_DUNG` (phải tạo phiên bản ngày khác).
- BR-CH-12: Thay bộ bậc = **xóa mềm** dòng cũ cùng ngày + thêm dòng mới trong một transaction (unique `(NgayHieuLuc, Bac)` filter `DaXoa=0` cho phép).
- Bảng lương Nháp có ngày cuối kỳ ≥ `ngayHieuLuc` ⇒ `CanTinhLai = true`.
- Ngày hiệu lực ⚖️ thường là ngày 01 của tháng – đề xuất **bắt buộc ngày 01** để một kỳ lương chỉ dùng một biểu (engine lấy theo ngày cuối kỳ).

#### 7.4 Input `CapNhatBieuThueInput`
| Field | Backend | GraphQL | Nullable | Required | Validation |
|---|---|---|---:|---:|---|
| `ngayHieuLuc` | `DateOnly` | `LocalDate!` | Không | Có | ngày 01 của tháng |
| `bac` | `IReadOnlyList<BacThueInput>` | `[BacThueInput!]!` | Không | Có | 1–10 phần tử, BR-CH-10 |
| `bac[].thuNhapTu` | `decimal` | `Decimal!` | Không | Có | ≥ 0 |
| `bac[].thuNhapDen` | `decimal?` | `Decimal` | Có | bậc cuối = null | > `thuNhapTu` |
| `bac[].thueSuat` | `decimal` | `Decimal!` | Không | Có | 0–100, ≤ 2 chữ số thập phân |

Số bậc được đánh lại theo thứ tự `thuNhapTu` (client không gửi `bac`).

#### 7.5 Kết quả
`CapNhatBieuThuePayload { ketQua: PhienBanBieuThue, loi }`.

#### 7.6 Flow
`TrongTransactionAsync` → `KhoaUngDungAsync("BieuThue")` → kiểm BR-CH-10 → kiểm BR-CH-11 (`BangLuong` join `KyLuong` `DaKhoa` và `DenNgay ≥ ngayHieuLuc` và không có phiên bản khác xen giữa) → xóa mềm dòng cũ → thêm dòng mới → đánh dấu bảng Nháp → lưu.

#### 7.9 Database
`BieuThueTNCN` UPDATE (`DaXoa`) + INSERT; `BangLuong` / `KyLuong` SELECT; `BangLuong.CanTinhLai` UPDATE. Check constraint DB (`CK_BieuThueTNCN_*`) là lớp bảo vệ cuối.

#### 7.10 Lỗi
`DU_LIEU_KHONG_HOP_LE` · `BIEU_THUE_BAC_KHONG_LIEN_TUC` · `BIEU_THUE_NGAY_KHONG_HOP_LE` · `BIEU_THUE_DA_DUNG`.

#### 7.11 FE
Bảng chỉnh sửa inline Fluent; nút "Thêm phiên bản" sao chép phiên bản hiện hành làm mẫu; hiển thị trước "kiểm tra liên tục" ở FE nhưng BE vẫn kiểm.

#### 7.13 Kiểm thử
Seed 5 bậc PRD §1.4 hợp lệ · bậc hở / chồng ⇒ lỗi · thay phiên bản đã dùng cho kỳ khóa ⇒ `BIEU_THUE_DA_DUNG` · thêm phiên bản 01/07 không làm đổi bảng đã khóa (snapshot) · tính thuế mẫu TNTT 25tr ⇒ 0,5tr + 1,5tr = 2tr (khớp biểu PRD §1.4).

#### 7.14 Bằng chứng
Check constraint `CK_BieuThueTNCN_*`: `LuongConfiguration.cs:122-127` – Đã xác minh. BR-CH-10..12 – Đề xuất.

---

### API-LUONG-CH-06 — `thamSoLuong`

#### 7.1 Thông tin định danh
| Thuộc tính | Giá trị |
|---|---|
| Loại / operation | GraphQL Query · `ThamSoLuong` |
| Mục đích | Liệt kê tham số **thuộc nhóm lương / BH / thuế** kèm lịch sử hiệu lực |
| Trạng thái | Planned |
| Authorization | như CH-01 |

#### 7.2 Quy tắc
- BR-CH-13: Chỉ trả mã nằm trong **danh sách trắng** nhóm lương khai báo ở code (`MaThamSo` nhóm M6, xem §7). Không mở API đọc / sửa mọi `ThamSoHeThong` (tránh sửa nhầm tham số M3–M5 ngoài thẩm quyền Kế toán) – Q-AN01-01.
- Mỗi mã kèm metadata ở code: kiểu (`SO_THAP_PHAN`, `SO_NGUYEN`, `TY_LE`, `BOOL`, `LUA_CHON`), đơn vị, min / max – để FE dựng form và BE kiểm.

#### 7.3 Cách gọi
```graphql
query ThamSoLuong($ngay: LocalDate) {
  thamSoLuong(ngay: $ngay) {
    ma kieu donVi giaTriHienHanh ngayHieuLucHienHanh
    lichSu { id giaTri ngayHieuLuc moTa rowVersion }
  }
}
```

#### 7.4 Input
| Field | Backend | GraphQL | Nullable | Default | Ý nghĩa |
|---|---|---|---:|---|---|
| `ngay` | `DateOnly?` | `LocalDate` | Có | hôm nay (giờ địa phương) | Ngày tính "giá trị hiện hành" |

#### 7.5 Kết quả – `[ThamSoLuong!]!`
| Field | Kiểu | Nullable | Ý nghĩa |
|---|---|---:|---|
| `ma` | `String!` | Không | FE dịch nhãn theo `ma` (i18n `thamSoLuong.<ma>`) |
| `kieu` | `KieuThamSo!` | Không | enum mới (đề xuất) |
| `donVi` | `String` | Có | `VND`, `%`, `lan`… (mã, FE dịch) |
| `giaTriHienHanh` | `String` | **Có** | null = chưa cấu hình (engine sẽ báo lỗi cấu hình) |
| `ngayHieuLucHienHanh` | `LocalDate` | Có | |
| `lichSu` | `[GiaTriThamSo!]!` | Không | Sắp `ngayHieuLuc` giảm dần |

`giaTri` giữ **chuỗi InvariantCulture** (dấu chấm) đúng như `ThamSoService` đang parse – FE định dạng theo locale khi hiển thị, gửi lại dạng invariant.

#### 7.6 Flow
Một truy vấn `ThamSoHeThong.Where(Ma in danhSachTrang)` → group trong bộ nhớ.

#### 7.13 Kiểm thử
Không trả mã ngoài danh sách trắng (VD `TEP_DUOI_CHO_PHEP`) · mã chưa có giá trị ⇒ `giaTriHienHanh = null` · hiện hành đổi khi `ngay` qua ngày hiệu lực mới.

---

### API-LUONG-CH-07 — `capNhatThamSo`

#### 7.1 Thông tin định danh
| Thuộc tính | Giá trị |
|---|---|
| Loại / operation | GraphQL Mutation · `CapNhatThamSo` |
| Mục đích | Thêm giá trị mới (có ngày hiệu lực) cho một mã tham số lương; sửa giá trị phiên bản chưa dùng |
| Trạng thái | Planned |
| Authorization | `CAU_HINH.SUA_LUONG` |

#### 7.2 Quy tắc (đề xuất)
- BR-CH-14: `ma` phải thuộc danh sách trắng nhóm lương (BR-CH-13) ⇒ ngoài danh sách: `THAM_SO_KHONG_DUOC_SUA`.
- BR-CH-15: Giá trị kiểm theo `kieu`: số parse InvariantCulture; `TY_LE` trong 0–100; tiền ≥ 0; `BOOL` `true/false`; `LUA_CHON` thuộc tập cho phép.
- BR-CH-16: Cùng `(ma, ngayHieuLuc)` đã tồn tại ⇒ **sửa** bản ghi đó nếu chưa được kỳ lương khóa nào dùng (như BR-CH-11), ngược lại `THAM_SO_DA_DUNG`.
- BR-CH-17: `ngayHieuLuc` đề xuất bắt buộc ngày 01 với tham số tiền lương (lương cơ sở, giảm trừ…) – một kỳ một giá trị.
- Đánh dấu `CanTinhLai` cho bảng Nháp bị ảnh hưởng.

#### 7.4 Input `CapNhatThamSoInput`
| Field | Backend | GraphQL | Nullable | Required | Validation |
|---|---|---|---:|---:|---|
| `ma` | `string` | `String!` | Không | Có | BR-CH-14 |
| `ngayHieuLuc` | `DateOnly` | `LocalDate!` | Không | Có | BR-CH-17 |
| `giaTri` | `string` | `String!` | Không | Có | BR-CH-15, ≤ 500 |
| `moTa` | `string?` | `String` | Có | Không | ≤ 500; ghi căn cứ pháp lý (VD "NĐ 73/2024") |
| `rowVersion` | `string?` | `String` | Có | Khi sửa bản ghi cùng ngày | `DongThoi` |

#### 7.5 Kết quả
`CapNhatThamSoPayload { ketQua: ThamSoLuong, loi }` (trả cả mã sau cập nhật).

#### 7.6 Flow
`TrongTransactionAsync` → `KhoaUngDungAsync("ThamSo:" + ma)` → kiểm → upsert → đánh dấu bảng Nháp → lưu.

#### 7.9 Database
`ThamSoHeThong` INSERT / UPDATE; `BangLuong`, `KyLuong` SELECT; `BangLuong.CanTinhLai` UPDATE.

#### 7.10 Lỗi
`THAM_SO_KHONG_DUOC_SUA` · `THAM_SO_GIA_TRI_KHONG_HOP_LE` · `THAM_SO_DA_DUNG` · `DU_LIEU_DA_THAY_DOI`.

#### 7.13 Kiểm thử
Sửa `TEP_DUOI_CHO_PHEP` qua API ⇒ chặn · tỷ lệ "8,5" (dấu phẩy) ⇒ lỗi định dạng (FE phải chuẩn hóa) · thêm lương cơ sở mới 01/07 ⇒ kỳ 06 dùng giá trị cũ, kỳ 07 dùng mới · sửa phiên bản đã dùng cho kỳ khóa ⇒ `THAM_SO_DA_DUNG`.

## 6. Ma trận quyền (đề xuất – dựa trên quyền đã có)

| Vai trò | Xem cấu hình | Sửa cấu hình | Bằng chứng / căn cứ |
|---|---|---|---|
| Admin | ✓ | ✓ | `CAU_HINH.SUA_LUONG` (VaiTroMacDinh) |
| Kế toán | ✓ | ✓ | `CAU_HINH.SUA_LUONG`, `BANG_LUONG.TINH` |
| HR | ✓ | — | `BANG_LUONG.XEM` (đề xuất cho xem) |
| GM | ✓ | — | `BANG_LUONG.XEM` |
| TBP, NV | — | — | Không có quyền lương |

## 7. Danh sách tham số lương đề xuất (seed 6A – chưa duyệt)

| Mã đề xuất | Kiểu | Giá trị seed (PRD §1.4, 2026) | Dùng ở bước engine |
|---|---|---|---|
| `LUONG_CO_SO` | Tiền | 2.530.000 *(PRD; ⚖️ xác nhận mức hiện hành)* | Trần BHXH/BHYT |
| `BH_TRAN_HE_SO` | Số | 20 | Trần = 20 × lương cơ sở / 20 × TTV |
| `BH_TY_LE_BHXH_NLD` / `BH_TY_LE_BHYT_NLD` / `BH_TY_LE_BHTN_NLD` | Tỷ lệ | 8 / 1,5 / 1 | Bước 15 |
| `BH_TY_LE_DN_*` (3 quỹ + TNLĐ) | Tỷ lệ | tổng 21,5 | Báo cáo chi phí (M7 kê khai) |
| `LUONG_VUNG_KHACH_SAN` | Lựa chọn I–IV | Q-M6-06 | Trần BHTN, cảnh báo lương đóng BH < TTV (dùng bảng `LuongToiThieuVung` có sẵn) |
| `THUE_GIAM_TRU_BAN_THAN` / `THUE_GIAM_TRU_NPT` | Tiền | 15.500.000 / 6.200.000 | Bước 17 |
| `THUE_TY_LE_KHONG_CU_TRU` | Tỷ lệ | 20 | Bước 18 |
| `THUE_TY_LE_KHAU_TRU_10` / `THUE_NGUONG_KHAU_TRU_10` | Tỷ lệ / Tiền | 10 / 2.000.000 | Bước 18 |
| `THUE_MIEN_AN_CA_TOI_DA` | Tiền | Q-M6-04 | Bước 16 |
| `DOAN_PHI_BAT` / `DOAN_PHI_TY_LE` / `DOAN_PHI_TRAN` | Bool / Tỷ lệ / Tiền | false / 1 / Q-M6-07 | Bước 19 |
| `LUONG_GIO_CHUAN_NGAY` | Số | **dùng lại** `OT_GIO_CHUAN_NGAY` (đã có) | Bước 3 |
| `LUONG_PHU_CAP_DEM_TY_LE` | Tỷ lệ | **dùng lại** `OT_PHU_TROI_DEM` (đã có) | Bước 8 |
| `LUONG_TRU_DI_MUON` | Bool | false (Q-M6-01) | Bước 4 (nếu chọn trừ) |
| `LUONG_LAM_TRON` | Lựa chọn | `DONG_HALF_AWAY` (Q-M6-14) | Mọi bước |

## 8. Vấn đề & câu hỏi cần xác nhận

| ID | Vấn đề / câu hỏi | Mức | Ảnh hưởng | Bằng chứng | Đề xuất |
|---|---|---|---|---|---|
| Q-AN01-01 | Khai quát đặt tên `thamSoHeThong` / `capNhatThamSo` (gợi ý API chung mọi tham số). Có mở cho mọi tham số hệ thống hay chỉ nhóm lương? | High | Bảo mật cấu hình | H5 – chưa có API tham số | **Chỉ nhóm lương** với tên `thamSoLuong`; API cấu hình chung (nếu cần) là việc của Admin module khác |
| Q-AN01-02 | Ai được xem cấu hình lương? | Low | UX | H6 | Người có `CAU_HINH.SUA_LUONG` hoặc `BANG_LUONG.XEM` |
| Q-AN01-03 | Ý nghĩa `CachTinh = CoDinh / TheoCong / CongThuc` với khoản người dùng tạo? Có cần trình soạn công thức? | High | Phạm vi, rủi ro bảo mật (biểu thức tự do) | H7, `CongThuc ≤ 1000` | Phiên bản đầu **chỉ `NhapTay`** cho khoản người dùng; `CoDinh` / `TheoCong` chỉ cho khoản hệ thống (phụ cấp HĐ đã nằm ở M3); `CongThuc` để backlog |
| Q-AN01-04 | Tên khoản hệ thống hiển thị theo ngôn ngữ (vi/en/fr)? | Low | i18n phiếu lương | CLAUDE.md §8 | FE dịch khoản hệ thống theo `ma`; khoản người dùng hiển thị `ten` |
| Q-AN01-05 | Cờ `TinhBaoHiem` trên khoản có tác dụng gì khi PRD §7.2 lấy BH theo "lương đóng BH" trên HĐ? | Medium | Engine bước 15 | PRD §7.2, `LuongApDungView.LuongDongBaoHiem` | Engine **chỉ** dùng `LuongDongBaoHiem` của HĐ; cờ dùng để cảnh báo (khoản tính BH nhưng không có trong HĐ) và cho M7 |
| Q-AN01-06 | Cho tạo lại mã đã xóa mềm? | Low | Truy vết | Index filter `DaXoa=0` | Không (khoản không xóa, chỉ ngừng dùng) |
| Q-AN01-07 | Khoản khấu trừ có bao giờ giảm TNCT (ngoài BH bắt buộc)? VD quỹ hưu trí tự nguyện, từ thiện | Medium | Thuế | PRD §1.4 | Phiên bản đầu: không; ghi backlog |
| R-AN01-01 | `IThamSoService` truy vấn mỗi lần gọi ⇒ engine không được gọi trong vòng lặp NV | High | Hiệu năng | H3 | Nạp một lần theo ngày cuối kỳ – M6-AN-07 §4 |
