# 03 – Backend: trình tự task B1 → B6

> Thuộc [Module 0](README.md) · Stack: .NET 10, HotChocolate 16, ASP.NET Identity, EF Core · Quy chuẩn: skill `coding-conventions`
> **Không cần migration** (D9). Mỗi task kết thúc bằng `dotnet build` + `dotnet test`.

## Hiện trạng & khoảng trống

| Thành phần | Hiện tại | Cần đạt |
|---|---|---|
| [PhanQuyenGiaoDien.cs](../../backend/src/HotelHR.Application/Services/PhanQuyen/PhanQuyenGiaoDien.cs) | Dictionary **cứng** vai trò → nhóm/phạm vi | Đọc `VaiTro.NhomGiaoDien` + `VaiTroQuyen.PhamVi` từ DB; hàm thuần chỉ còn logic gộp |
| [AuthService.cs](../../backend/src/HotelHR.Infrastructure/Identity/AuthService.cs) | Không ghi nhật ký, không cập nhật `LanDangNhapCuoi`, bỏ qua `BatBuocDoiMatKhau` | Ghi `NhatKyDangNhap` mọi lần; token rỗng quyền khi bắt buộc đổi MK |
| [JwtTokenService.cs](../../backend/src/HotelHR.Infrastructure/Identity/JwtTokenService.cs) | Claim `sub`, `name`, `ho_ten`, `role` | Thêm `quyen` (`MA:PHAM_VI`), `nhom` |
| [HttpCurrentUser.cs](../../backend/src/HotelHR.Api/Auth/HttpCurrentUser.cs) | `Id`, `TenDangNhap`, `VaiTro`, `CoVaiTro` | Thêm `Quyen`, `CoQuyen`, `PhamVi`, `NhomGiaoDien` |
| [JwtAuthenticationSetup.cs](../../backend/src/HotelHR.Api/Auth/JwtAuthenticationSetup.cs) | `AddAuthorization()` mặc định | Policy động theo mã quyền |
| [DashboardService.cs](../../backend/src/HotelHR.Application/Services/Dashboard/DashboardService.cs) | Phạm vi theo tên vai trò | Phạm vi theo quyền `DASHBOARD.XEM` |
| Mutation đổi mật khẩu | Chưa có | `doiMatKhau` |

---

## B1 – Quyền người dùng từ DB

**Mục tiêu**: một chỗ duy nhất tính "người dùng X có quyền gì, phạm vi nào, nhóm giao diện nào".

**File**
- `Application/Services/PhanQuyen/IQuyenNguoiDungService.cs` (mới)
  ```csharp
  public sealed record QuyenCuaToi(string Ma, PhamViDuLieu PhamVi);
  public sealed record QuyenNguoiDung(NhomGiaoDien NhomGiaoDien, IReadOnlyList<QuyenCuaToi> Quyen);
  public interface IQuyenNguoiDungService
  {
      Task<QuyenNguoiDung> LayAsync(int nguoiDungId, CancellationToken ct = default);
  }
  ```
- `Application/Services/PhanQuyen/PhanQuyenGiaoDien.cs` (sửa) – bỏ 2 dictionary, còn hàm thuần:
  - `NhomGiaoDien XacDinhNhom(IEnumerable<NhomGiaoDien> nhomCuaCacVaiTro)` – lấy `Max`, rỗng ⇒ `NhanVien`.
  - `IReadOnlyList<QuyenCuaToi> GopQuyen(IEnumerable<(string Ma, PhamViDuLieu PhamVi)> cap)` – group theo mã, lấy phạm vi `Max`, sắp theo mã.
- `Infrastructure/Identity/QuyenNguoiDungService.cs` (mới) – 2 truy vấn projection: `NguoiDungVaiTro` → `VaiTro.NhomGiaoDien` và `VaiTroQuyen` → `Quyen.Ma` + `PhamVi` (global filter loại dòng xóa mềm); đăng ký trong [Infrastructure/DependencyInjection.cs](../../backend/src/HotelHR.Infrastructure/DependencyInjection.cs).
- API cũ ánh xạ theo **tên** vai trò được **tạm giữ** đến B6 (còn dùng bởi `DashboardService` và `ThongTinNguoiDung`) – theo dõi trong [TIEN_DO.md](TIEN_DO.md#3-nợ-kỹ-thuật--việc-chuyển-tiếp).

**Quy tắc**
- Nhiều vai trò: nhóm **cao nhất** (`QuanTri > QuanLy > NhanVien`), mỗi quyền lấy **phạm vi rộng nhất**.
- Vai trò tùy biến dùng đúng `NhomGiaoDien` đã chọn khi tạo (không còn rơi về `NhanVien`).

**Test** (`tests/HotelHR.Tests/Application/PhanQuyenGiaoDienTests.cs` – viết lại; `Infrastructure/QuyenNguoiDungServiceTests.cs` – mới, SQLite như [SqliteTestHost.cs](../../backend/tests/HotelHR.Tests/Common/SqliteTestHost.cs))
- TBP + NhanVien ⇒ `DASHBOARD.XEM:BO_PHAN`, có `PHIEU_LUONG.XEM:CA_NHAN`, nhóm `QUAN_LY`.
- Vai trò tùy biến "Giám sát buồng phòng" (`QuanLy`, chỉ `LICH.XEM:BO_PHAN`) ⇒ nhóm `QUAN_LY`, đúng 1 quyền.
- Người không có vai trò ⇒ nhóm `NHAN_VIEN`, danh sách quyền rỗng.

---

## B2 – Token & ngữ cảnh người dùng

**Mục tiêu**: access token mang đủ thông tin phân quyền để BE kiểm tra không cần DB và FE dựng menu.

**Claim mới** (thêm hằng vào `TenClaim` trong [JwtOptions.cs](../../backend/src/HotelHR.Infrastructure/Identity/JwtOptions.cs)):
| Claim | Giá trị | Ví dụ |
|---|---|---|
| `quyen` (lặp) | `MA:PHAM_VI` (phạm vi viết như enum GraphQL) | `NHAN_VIEN.XEM:BO_PHAN` |
| `nhom` | `QUAN_TRI` \| `QUAN_LY` \| `NHAN_VIEN` | `QUAN_LY` |
| `doi_mk` | `1` khi bắt buộc đổi mật khẩu (không có thì bỏ) | `1` |

**Quy tắc phát hành** (`AuthService.PhatHanhTokenAsync`):
- Gọi `IQuyenNguoiDungService.LayAsync` **mỗi lần** phát hành (đăng nhập, làm mới, đổi mật khẩu) ⇒ thay đổi ma trận có hiệu lực ở lần làm mới kế tiếp (≤ 15 phút).
- `NguoiDung.BatBuocDoiMatKhau = true` ⇒ **không** gắn claim `quyen` nào, gắn `doi_mk=1`. Mọi policy theo mã quyền tự thất bại; `toi`/`doiMatKhau`/`dangXuat` chỉ cần `[Authorize]` nên vẫn chạy (D5).
- Sửa chữ ký: `IJwtTokenService.TaoAccessToken(NguoiDung, IEnumerable<string> vaiTro, QuyenNguoiDung quyen)` – cờ bắt buộc đổi mật khẩu đọc thẳng từ `NguoiDung.BatBuocDoiMatKhau` (một nguồn sự thật).
- Quy ước chuỗi claim nằm ở `Application/Services/PhanQuyen/MaHoaPhanQuyen.cs` (dùng chung cho bên ký và bên đọc); claim sai định dạng bị bỏ qua, nhóm lạ ⇒ `NHAN_VIEN`.

**`ICurrentUser`** ([Application/Common/ICurrentUser.cs](../../backend/src/HotelHR.Application/Common/ICurrentUser.cs)) thêm:
```csharp
IReadOnlyList<QuyenCuaToi> Quyen { get; }
NhomGiaoDien NhomGiaoDien { get; }
bool BatBuocDoiMatKhau { get; }
bool CoQuyen(string ma, PhamViDuLieu toiThieu = PhamViDuLieu.CaNhan);
PhamViDuLieu? PhamVi(string ma);   // null = không có quyền
```
`PhamVi` và `CoQuyen` là **default interface method** (viết một lần, `HttpCurrentUser` và `FakeCurrentUser` không lặp logic) – gọi qua biến kiểu `ICurrentUser`. `HttpCurrentUser` parse claim `quyen` một lần mỗi request và cache trong `HttpContext.Items`.

**Test** – mở rộng [JwtTokenServiceTests.cs](../../backend/tests/HotelHR.Tests/Infrastructure/JwtTokenServiceTests.cs): token chứa đủ claim `quyen`/`nhom`; tài khoản `BatBuocDoiMatKhau` ⇒ 0 claim `quyen` + `doi_mk=1`.

---

## B3 – Policy theo mã quyền

**Mục tiêu**: `[Authorize(Policy = DanhSachQuyen.NhanVienXem)]` dùng được cho mọi resolver từ M2 trở đi.

**File**
- `Api/Auth/QuyenPolicyProvider.cs` (mới) – `IAuthorizationPolicyProvider`: nếu tên policy nằm trong `DanhSachQuyen.TatCa` ⇒ tạo policy `RequireAuthenticatedUser` + `RequireAssertion(ctx => ctx.User có claim quyen bắt đầu bằng "{ma}:")`; ngược lại ủy quyền cho `DefaultAuthorizationPolicyProvider`.
- [JwtAuthenticationSetup.cs](../../backend/src/HotelHR.Api/Auth/JwtAuthenticationSetup.cs): `services.AddSingleton<IAuthorizationPolicyProvider, QuyenPolicyProvider>()`.
- [DashboardQueries.cs](../../backend/src/HotelHR.Api/GraphQL/Queries/DashboardQueries.cs): `[Authorize(Policy = DanhSachQuyen.DashboardXem)]`.

> Policy chỉ kiểm tra **có quyền**; **lọc phạm vi dữ liệu** là trách nhiệm của service (dùng `ICurrentUser.PhamVi(ma)`), làm ở từng phân hệ.

**Test** – [DashboardGraphQLTests.cs](../../backend/tests/HotelHR.Tests/Api/DashboardGraphQLTests.cs): token không có `DASHBOARD.XEM` (vd. tài khoản bắt buộc đổi MK) ⇒ lỗi `AUTH_NOT_AUTHORIZED`; 6 vai trò hệ thống ⇒ thành công.

---

## B4 – Nhật ký đăng nhập

**Mục tiêu**: PRD §2.4 – ghi **mọi** lần đăng nhập thành công/thất bại, giữ ≥ 12 tháng.

**File**
- `Application/Common/IThongTinYeuCau.cs` (mới): `string? DiaChiIP { get; }`, `string? UserAgent { get; }`.
- `Api/Auth/HttpThongTinYeuCau.cs` (mới): đọc `HttpContext.Connection.RemoteIpAddress` và header `User-Agent`; `AuthService` cắt theo độ dài cột (IP 45, User-Agent 500, tên đăng nhập 256). Bật `UseForwardedHeaders` (X-Forwarded-For/Proto) trong [Program.cs](../../backend/src/HotelHR.Api/Program.cs) – chỉ tin proxy khai báo tại `ReverseProxy:KnownProxies` (mặc định chỉ loopback).
- [AuthService.cs](../../backend/src/HotelHR.Infrastructure/Identity/AuthService.cs): hàm riêng `ThemNhatKy(tenDangNhap, nguoiDungId, lyDoThatBai, thoiDiem)` (`ThanhCong = lyDoThatBai is null`) và `TuChoiAsync(...)` (ghi + lưu + ném lỗi).

**Bảng ghi**
| Tình huống | `NguoiDungId` | `ThanhCong` | `LyDoThatBai` | Lỗi trả FE |
|---|---|---|---|---|
| Tên đăng nhập không tồn tại | null | false | `DANG_NHAP_THAT_BAI` | `DANG_NHAP_THAT_BAI` |
| Tài khoản vô hiệu hóa | id | false | `TAI_KHOAN_VO_HIEU_HOA` | `DANG_NHAP_THAT_BAI` (không lộ trạng thái) |
| Đang bị khóa | id | false | `TAI_KHOAN_BI_KHOA` | `TAI_KHOAN_BI_KHOA` |
| Sai mật khẩu (lần thứ 5 làm khóa) | id | false | `DANG_NHAP_THAT_BAI` | `DANG_NHAP_THAT_BAI` |
| Thành công | id | true | null | – (+ cập nhật `LanDangNhapCuoi`) |

- Nhật ký phải được `SaveChangesAsync` **trước** khi `throw LoiNghiepVuException`.
- `lamMoiToken` **không** ghi nhật ký (không phải đăng nhập), chỉ đăng nhập bằng mật khẩu.
- Bảng chỉ ghi thêm – không expose mutation sửa/xóa.

**Test** – [AuthServiceTests.cs](../../backend/tests/HotelHR.Tests/Infrastructure/AuthServiceTests.cs): 4 tình huống trên tạo đúng 1 bản ghi với đúng `LyDoThatBai`; thành công cập nhật `LanDangNhapCuoi`.

---

## B5 – Đổi mật khẩu

**Contract**
```graphql
input DoiMatKhauInput { matKhauCu: String!  matKhauMoi: String! }
type DoiMatKhauPayload { ketQua: KetQuaDangNhap  loi: [DoiMatKhauError!] }
union DoiMatKhauError = LoiNghiepVu
extend type Mutation { doiMatKhau(input: DoiMatKhauInput!): DoiMatKhauPayload! @authorize }
```

**Xử lý** (`IAuthService.DoiMatKhauAsync(int nguoiDungId, string matKhauCu, string matKhauMoi)`; mutation trong [XacThucMutations.cs](../../backend/src/HotelHR.Api/GraphQL/Mutations/XacThucMutations.cs) với `[Authorize]`, `[Error<LoiNghiepVu>]`, `[UseMutationConvention(PayloadFieldName = "ketQua")]`):
1. `matKhauMoi == matKhauCu` ⇒ `MAT_KHAU_MOI_TRUNG_CU`.
2. `userManager.ChangePasswordAsync` – lỗi `PasswordMismatch` ⇒ `MAT_KHAU_CU_KHONG_DUNG`; lỗi chính sách (`PasswordTooShort`, `PasswordRequiresUpper/Lower/Digit`) ⇒ `MAT_KHAU_KHONG_DAT_YEU_CAU`. Chính sách đã cấu hình ở [Infrastructure/DependencyInjection.cs](../../backend/src/HotelHR.Infrastructure/DependencyInjection.cs) (≥ 8 ký tự, mặc định Identity yêu cầu hoa/thường/số).
3. Thành công: `BatBuocDoiMatKhau = false`, **thu hồi mọi refresh token** của người dùng (`ThuHoiTatCaAsync` có sẵn), `UpdateSecurityStamp`, phát hành cặp token mới (đã có đầy đủ quyền) và trả về.
4. Ghi `AuditLog` hành động đổi mật khẩu (không lưu giá trị).

**Chi tiết đã cài đặt**
- Sai mật khẩu cũ ⇒ `AccessFailedAsync` (tính vào ngưỡng khóa – chống dò mật khẩu bằng access token bị lộ); tài khoản đang bị khóa ⇒ `TAI_KHOAN_BI_KHOA`.
- Thông điệp `MAT_KHAU_KHONG_DAT_YEU_CAU` liệt kê đúng các điều kiện còn thiếu, ngưỡng đọc từ `IdentityOptions.Password` ([ChinhSachMatKhau.cs](../../backend/src/HotelHR.Infrastructure/Identity/ChinhSachMatKhau.cs)).
- Không tìm thấy/vô hiệu hóa tài khoản ⇒ `REFRESH_TOKEN_KHONG_HOP_LE` (FE xử lý như hết phiên).
- Access token cũ vẫn hợp lệ tới khi hết hạn (≤ 15 phút) – chấp nhận vì không có danh sách đen access token; refresh token cũ bị thu hồi ngay.

**Test**: 3 mã lỗi; thành công ⇒ refresh token cũ dùng lại bị `REFRESH_TOKEN_KHONG_HOP_LE`, cờ `BatBuocDoiMatKhau` tắt, token mới có claim `quyen`.

---

## B6 – Contract GraphQL, Dashboard, seed

### SDL thay đổi (diff so với [schema.graphql](../../backend/schema.graphql))
```graphql
type ThongTinNguoiDung {
  id: Int!
  tenDangNhap: String!
  hoTen: String!
  vaiTro: [String!]!
  nhomGiaoDien: NhomGiaoDien!
+ vaiTroHienThi: [String!]!          # VaiTro.TenHienThi – dùng cho flyout tài khoản
+ batBuocDoiMatKhau: Boolean!
+ nhanVienId: Int                    # null = tài khoản không liên kết hồ sơ NV
+ tenBoPhan: String                  # bộ phận của hồ sơ NV liên kết (chip phạm vi TBP)
+ quyen: [QuyenCuaToi!]!             # rỗng khi batBuocDoiMatKhau = true
}
+type QuyenCuaToi {
+  ma: String!
+  phamVi: PhamViDuLieu!
+}
+type Mutation { doiMatKhau(input: DoiMatKhauInput!): DoiMatKhauPayload! }   # xem B5
```
- `toi`: thông tin hồ sơ (`hoTen`, `nhanVienId`, `tenBoPhan`, `batBuocDoiMatKhau`) đọc **từ DB**; `quyen` và `nhomGiaoDien` đọc **từ token hiện tại** (`ICurrentUser`) để FE hiển thị đúng thứ BE đang cho phép.
- `dangNhap` / `lamMoiToken` / `doiMatKhau`: `nguoiDung` dựng từ cùng dữ liệu vừa dùng để ký token.
- Record `ThongTinNguoiDung` ([IAuthService.cs](../../backend/src/HotelHR.Application/Services/XacThuc/IAuthService.cs)) bỏ thuộc tính tính toán `NhomGiaoDien` từ tên vai trò; nhận giá trị truyền vào.

### Dashboard
- `IDashboardService.TaoTongQuan(ICurrentUser user)` – phạm vi = `user.PhamVi(DASHBOARD.XEM)`, nhóm = `user.NhomGiaoDien`.
- `kpiNhanSu`: khác null khi phạm vi ≥ `BO_PHAN`; `theCaNhan`: khác null khi phạm vi = `CA_NHAN`.
- `hangChoDuyet.cheDo`:
  - `CAN_TOI_DUYET` nếu có một trong: `DON.DUYET`, `DON.DUYET_CAP2`, `BANG_CONG.XAC_NHAN`, `BANG_CONG.CHOT`, `BANG_LUONG.DUYET`, `QUYET_DINH.KY`;
  - `DON_CUA_TOI` nếu chỉ có `DON.TAO`;
  - trả **null** nếu không có quyền nào ở trên (FE ẩn khối – vd. Admin, Kế toán đơn vai trò).
- Giữ nguyên các `TODO(Mx)` nối dữ liệu thật.

### Seed tài khoản demo (chỉ `appsettings.Development.json`)
| Tài khoản | Vai trò | Ghi chú |
|---|---|---|
| `admin` | Admin | Có sẵn (`Seed:AdminMatKhau`) |
| `hr.demo` | HR | Có sẵn |
| `tbp.demo` | TruongBoPhan | Có sẵn |
| `nv.demo` | NhanVien | Có sẵn |
| `kt.demo` | KeToan | **Mới** |
| `gm.demo` | GM | **Mới** |
| `moi.demo` | NhanVien | **Mới**, `BatBuocDoiMatKhau: true` – kiểm thử luồng bắt buộc đổi MK |

- [DbInitializer.cs](../../backend/src/HotelHR.Infrastructure/Data/DbInitializer.cs): `TaiKhoanMau` thêm `bool BatBuocDoiMatKhau`.
- Liên kết tài khoản demo ↔ hồ sơ `NhanVien` **chưa làm ở M0** (cần seed bộ phận của M2.1) ⇒ nhóm menu *Cá nhân* chưa hiện với tài khoản demo cho đến M2. Ghi vào ROADMAP M2.1.

### Xuất schema
Chạy lệnh xuất schema theo [backend/README.md](../../backend/README.md) → cập nhật `backend/schema.graphql` → FE chạy codegen (F1). CI đã kiểm tra `generated/` khớp schema.

---

## Danh sách mã lỗi Module 0
| Mã | Phát sinh ở | Đã có / Mới |
|---|---|---|
| `DANG_NHAP_THAT_BAI` | `dangNhap` | Có |
| `TAI_KHOAN_BI_KHOA` | `dangNhap` | Có |
| `REFRESH_TOKEN_KHONG_HOP_LE` | `lamMoiToken` | Có |
| `MAT_KHAU_CU_KHONG_DUNG` | `doiMatKhau` | **Mới** |
| `MAT_KHAU_KHONG_DAT_YEU_CAU` | `doiMatKhau` | **Mới** |
| `MAT_KHAU_MOI_TRUNG_CU` | `doiMatKhau` | **Mới** |
| `AUTH_NOT_AUTHENTICATED` / `AUTH_NOT_AUTHORIZED` | HotChocolate (không có token / thiếu policy) | Có sẵn của framework |
| `TAI_KHOAN_VO_HIEU_HOA` | Chỉ ghi nhật ký, **không** trả FE | **Mới** (nội bộ) |
