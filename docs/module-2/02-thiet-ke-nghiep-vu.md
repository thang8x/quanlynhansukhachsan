# 02 – Thiết kế nghiệp vụ chi tiết – Module 2

> Yêu cầu: [01-dac-ta-yeu-cau.md](01-dac-ta-yeu-cau.md) · CSDL: [03](03-thiet-ke-csdl.md) · API: [04](04-thiet-ke-api.md)
> Mỗi chức năng gồm: **luồng chính**, **luồng thay thế / ngoại lệ** (mã lỗi), sơ đồ. Service nằm ở `HotelHR.Application/Services/<PhanHe>/`, GraphQL chỉ nhận input → gọi service (skill `coding-conventions`).

## 0. Khung xử lý chung của mọi mutation M2

```mermaid
flowchart LR
    A[Mutation GraphQL] --> B{Policy mã quyền<br/>Authorize}
    B -- thiếu --> X1[AUTH_NOT_AUTHORIZED]
    B -- đủ --> C[Service: kiểm tra input<br/>& phạm vi LocTheoPhamVi]
    C -- ngoài phạm vi --> X2[KHONG_DU_QUYEN]
    C --> D[Kiểm tra quy tắc BR-xx<br/>+ máy trạng thái]
    D -- vi phạm --> X3[LoiNghiepVuException<br/>mã UPPER_SNAKE]
    D --> E[Ghi dữ liệu + AuditLog<br/>trong transaction]
    E -- RowVersion lệch --> X4[DU_LIEU_DA_THAY_DOI]
    E --> F[Payload ketQua]
```

- Lỗi nghiệp vụ trả trong `loi` của payload (mutation conventions, Module 0); lỗi quyền là `errors[].extensions.code`.
- `AuditLog` ghi bằng interceptor EF có sẵn (giá trị cũ/mới); hành động đặc biệt (tiếp nhận, áp dụng QĐ, ẩn danh) ghi thêm `GiaTriMoi.HanhDong`.

## 1. Danh mục dùng chung & tỉnh thành

**Luồng chính – thêm/sửa mục danh mục (FR-DM-02):** chọn loại → kiểm tra `LoaiDanhMuc.ChoPhepThem` → mã duy nhất trong loại → lưu.
**Ngoại lệ:** loại không cho thêm → `LOAI_DANH_MUC_KHONG_CHO_THEM`; trùng mã → `MA_DANH_MUC_DA_TON_TAI`.

**Ngừng mục (FR-DM-03):** không kiểm tra tham chiếu (ngừng chỉ ẩn khỏi ô chọn); kích hoạt lại tự do. Không có thao tác xóa.

**Tra cứu tỉnh thành (FR-DM-04):**
```mermaid
flowchart LR
    A[danhSachTinhThanh<br/>baoGomDaSapNhap?] --> B{baoGomDaSapNhap}
    B -- false --> C[ConHieuLuc = 1<br/>34 đơn vị, sắp ThuTu]
    B -- true --> D[63 đơn vị; tên cũ kèm<br/>sapNhapVao.ten]
    D --> E[FE hiển thị<br/>'Hà Giang nay là Tuyên Quang']
```
- Báo cáo theo địa phương: `COALESCE(SapNhapVaoId, Id)` để quy về đơn vị hiện hành.
- **Cập nhật tỉnh thành (FR-DM-05):** đánh dấu hết hiệu lực bắt buộc chọn `SapNhapVaoId` trỏ đơn vị **đang hiệu lực** → ngược lại `TINH_THANH_THIEU_DON_VI_SAP_NHAP`; không được trỏ chính nó hoặc tạo chuỗi (đơn vị đích phải `ConHieuLuc = 1`).

## 2. Tổ chức – bộ phận, chức danh, cấp bậc

**Tạo/sửa bộ phận (FR-TC-02):**
```mermaid
flowchart TD
    A[Nhập mã, tên, cha, cờ 24/7,<br/>nhóm LĐ mặc định, SVC] --> B{Mã trùng?}
    B -- có --> X1[MA_BO_PHAN_DA_TON_TAI]
    B -- không --> C{Có chọn cha?}
    C -- có --> D{Cha đang hoạt động<br/>và không thuộc cây con<br/>của chính nó?}
    D -- không --> X2[BO_PHAN_VONG_LAP /<br/>BO_PHAN_CHA_NGUNG]
    D -- có --> E[Lưu]
    C -- không --> E
```
- Kiểm tra vòng lặp: duyệt ngược từ cha mới lên gốc; gặp chính Id đang sửa → vòng lặp (cây ≤ 50 nút, làm trong bộ nhớ).

**Ngừng bộ phận (FR-TC-03):** đếm NV `TrangThai ≠ DaNghiViec` thuộc bộ phận → > 0 thì `BO_PHAN_CON_NHAN_VIEN`; có con `DangHoatDong` → `BO_PHAN_CON_BO_PHAN_CON`.

**Trưởng bộ phận (FR-TC-04):** form chỉ đọc; nút *Lập QĐ bổ nhiệm* mở form QĐ (§7) điền sẵn loại `BoNhiem`, chức vụ *Trưởng bộ phận*, bộ phận.

**Chức danh (FR-TC-05):** mã duy nhất; `TrinhDoYeuCau` quyết định trần thử việc (`CaoDangTroLen` 60 · `TrungCap` 30 · `PhoThong` 6 ngày – PRD §4.1). Ngừng chức danh còn NV đang giữ → cảnh báo (không chặn) – NV giữ nguyên.

**Cấp bậc (FR-TC-06):** `Bac` duy nhất, khung lương hợp lệ (BR-07). Sửa khung không ảnh hưởng dữ liệu cũ.

## 3. Hồ sơ nhân viên

### 3.1 Sinh mã tự động (D7, BR-01)
```mermaid
sequenceDiagram
    participant S as Service
    participant M as MaTuSinhService
    participant DB as SQL Server
    S->>M: SinhMaAsync(LoaiMa.NhanVien)
    M->>DB: SELECT MAX(MaNhanVien) LIKE 'NV%' (gồm bản ghi đã xóa mềm)
    DB-->>M: NV000123
    M-->>S: NV000124
    S->>DB: INSERT NhanVien (trong transaction)
    alt Trùng unique index (người khác vừa lấy cùng mã)
        DB-->>S: DbUpdateException
        S->>M: Sinh lại 1 lần rồi INSERT
    end
```
- Bỏ qua global query filter `DaXoa` khi lấy MAX (BR-01: không tái sử dụng mã).
- Phiếu nhu cầu: tiền tố `YCTD-<năm>-`, MAX theo năm của `NgayLap`.

### 3.2 Tạo trực tiếp (FR-NV-04)
**Luồng chính:** HR mở *+ Nhân viên* → form nhiều tab (§5.1 SRS) → nhập lý do khởi tạo → lưu:
1. Kiểm tra bắt buộc, định dạng, BR-02 (trùng CCCD/MST/BHXH), BR-03 (tuổi), BR-06, BR-08.
2. Sinh mã NV (§3.1), gán `QuocTichId` mặc định Việt Nam nếu trống, `NhomLaoDong` mặc định theo bộ phận nếu trống, tính `TenKhongDau`.
3. Lưu NV + `AuditLog` (`GiaTriMoi.LyDoKhoiTao`). **Không** tạo `LichSuCongTac` (NV khởi tạo không có QĐ tiếp nhận).

**Ngoại lệ:** `CCCD_DA_TON_TAI`, `MA_SO_THUE_DA_TON_TAI`, `MA_SO_BHXH_DA_TON_TAI`, `CHUA_DU_TUOI_LAO_DONG`, `CHUC_DANH_KHONG_THUOC_BO_PHAN`, `DANH_MUC_SAI_LOAI`, `NOI_SINH_BAT_BUOC`.

### 3.3 Cập nhật hồ sơ (FR-NV-05, BR-09)
```mermaid
flowchart TD
    A[capNhatNhanVien input] --> B{Đổi trường công việc?<br/>bộ phận, chức danh,<br/>cấp bậc, nhóm LĐ, trạng thái}
    B -- không --> E[Kiểm tra BR-02, 08<br/>→ lưu + audit]
    B -- có --> C{NV tạo trực tiếp<br/>và chưa có LichSuCongTac?}
    C -- có --> E
    C -- không --> X[TRUONG_CONG_VIEC_DOI_QUA_QUYET_DINH<br/>FE gợi ý lập QĐ điều chuyển]
```
- Input dạng **cập nhật từng phần theo tab** (mỗi tab một input con, null = không đổi) để form lưu theo tab.
- Kèm `rowVersion`; lệch → `DU_LIEU_DA_THAY_DOI`, FE tải lại và giữ bản nháp người dùng.

### 3.4 Người phụ thuộc (FR-NV-06)
- Thêm: `QuanHeId` thuộc `QUAN_HE_GIA_DINH`, `GiamTruDenNgay ≥ GiamTruTuNgay`.
- Đã `DaDangKy`/`DaCoMST` với cơ quan thuế → không xóa, chỉ **kết thúc giảm trừ** (đặt `GiamTruDenNgay`) → lỗi xóa `NGUOI_PHU_THUOC_DA_DANG_KY`.

## 4. Chứng chỉ & tài liệu

**Upload tệp (FR-NV-10, D5):**
```mermaid
sequenceDiagram
    participant FE as Vue (WinFileUpload)
    participant API as GraphQL (Upload scalar)
    participant S as TaiLieuService
    participant FS as ILuuTruTep
    FE->>API: taiLenTaiLieuNhanVien(nhanVienId, loai, tep) multipart
    API->>S: kiểm tra quyền NHAN_VIEN.SUA + phạm vi
    S->>S: kiểm tra đuôi & dung lượng (tham số)
    S->>FS: LuuAsync(stream) → đường dẫn GUID
    S->>S: INSERT TaiLieu (TenFile gốc, DuongDan, KieuNoiDung, KichThuoc)
    API-->>FE: TaiLieu { id, tenFile, kichThuoc }
    FE->>API: GET /tep/{id} (Bearer token)
    API->>S: kiểm tra quyền xem NV chủ sở hữu
    API-->>FE: stream, Content-Disposition attachment
```
- Ghi tệp trước, lưu DB sau; DB lỗi → xóa tệp vừa ghi (bù trừ). Xóa tài liệu = xóa mềm bản ghi, tệp giữ đến job dọn rác (C – ngoài M2).
- Lỗi: `TEP_SAI_DINH_DANG`, `TEP_VUOT_DUNG_LUONG`, `TEP_KHONG_TON_TAI`.

**Cảnh báo chứng chỉ (FR-NV-11):** `NgayHetHan BETWEEN hôm nay AND hôm nay + N` (N = tham số), chỉ NV chưa nghỉ việc, theo phạm vi `NHAN_VIEN.XEM`; chứng chỉ đã hết hạn hiển thị riêng nhóm *Đã hết hạn*.

## 5. Phạm vi dữ liệu & hồ sơ của tôi

**Thuật toán `LocTheoPhamVi` (D3, BR-12):**
```mermaid
flowchart TD
    A[query NhanVien, maQuyen] --> B{PhamVi của người dùng<br/>với maQuyen}
    B -- null --> X[AUTH_NOT_AUTHORIZED<br/>đã chặn ở policy]
    B -- ToanKhachSan --> R1[query nguyên vẹn]
    B -- BoPhan --> C{NhanVienId của<br/>người dùng?}
    C -- null --> R0[query rỗng + cờ<br/>chuaLienKetHoSo]
    C -- có --> D[Lấy BoPhanId của NV<br/>+ Id các bộ phận con - cache request]
    D --> R2[WHERE BoPhanId IN danh sách]
    B -- CaNhan --> C2{NhanVienId?}
    C2 -- null --> R0
    C2 -- có --> R3[WHERE Id = NhanVienId]
```
- Dùng chung cho: `NhanVien`, `QuyetDinhNhanSu` (qua `NhanVienId`), `PhieuNhuCauTuyenDung` / `HoSoTuyenDung` (qua `BoPhanId` của phiếu), Dashboard.
- Chi tiết theo Id: áp `LocTheoPhamVi` rồi `FirstOrDefault`; null → `KHONG_DU_QUYEN` (không phân biệt "không tồn tại" và "ngoài phạm vi").

**Hồ sơ của tôi (FR-CN-01/02):** `hoSoCuaToi` = NV có `Id = currentUser.NhanVienId` (không che). Tự cập nhật chỉ nhận 5 trường BR-13; input chứa trường khác bị chặn ngay ở schema (input riêng `CapNhatHoSoCuaToiInput`) – lỗi `TRUONG_KHONG_DUOC_TU_SUA` chỉ phát sinh khi gọi `capNhatNhanVien` với phạm vi cá nhân.

## 6. Tài khoản & phân quyền

**Tạo tài khoản (FR-TK-02):**
```mermaid
flowchart TD
    A[Tên đăng nhập, họ tên, email,<br/>NV liên kết?, vai trò] --> B{Tên trùng?}
    B -- có --> X1[TEN_DANG_NHAP_DA_TON_TAI]
    B --> C{NV liên kết: đang làm<br/>và chưa có tài khoản?}
    C -- không --> X2[NHAN_VIEN_DA_CO_TAI_KHOAN /<br/>NHAN_VIEN_DA_NGHI_VIEC]
    C --> D[Sinh mật khẩu tạm theo chính sách<br/>BatBuocDoiMatKhau = true]
    D --> E[Gán vai trò; gợi ý thêm vai trò NhanVien<br/>nếu có liên kết NV - PRD §2.4]
    E --> F[Trả mật khẩu tạm MỘT lần]
```
- Họ tên mặc định lấy từ NV liên kết. Mật khẩu tạm không lưu/log dạng rõ.
- **Khóa (FR-TK-03):** `DangHoatDong = false` + `ThuHoiTatCaAsync` (có sẵn từ Module 0 B5). **Đặt lại mật khẩu (FR-TK-04):** `RemovePassword` + `AddPassword` mật khẩu tạm, bật cờ, thu hồi token, reset lockout.

**Ma trận quyền (FR-TK-07):**
- Lưu theo **lô** (`capNhatQuyenVaiTro(vaiTroId, danhSach[{quyenId, phamVi?}])`): tính diff thêm/sửa/xóa, kiểm tra BR-18, một transaction, một bản ghi audit chứa diff.
- Quyền `CoPhamVi = false` gửi phạm vi khác toàn KS → `PHAM_VI_KHONG_HOP_LE`.
- Hiệu lực: token hiện tại giữ quyền cũ tới lần làm mới (≤ 15 phút) – UI ghi chú rõ.

**Tài khoản demo ↔ NV (FR-TK-09):** seed dev (đợt 2F, sau seed 50 NV) gán `NhanVienId` cho `tbp.demo` (NV thuộc khối Tiền sảnh, là TBP Tiền sảnh qua QĐ bổ nhiệm mẫu), `nv.demo`, `hr.demo`, `kt.demo`, `moi.demo`; `admin`, `gm.demo` có thể không liên kết.

## 7. Quyết định nhân sự

### 7.1 Vòng đời
```mermaid
stateDiagram-v2
    [*] --> Nhap: taoQuyetDinh / dieuChuyenNhanVien / choNghiViec / tiepNhanUngVien
    Nhap --> Nhap: capNhatQuyetDinh
    Nhap --> DaKy: kyQuyetDinh (QUYET_DINH.KY)
    DaKy --> DaApDung: apDungQuyetDinh hoặc job khi đến NgayHieuLuc
    Nhap --> DaHuy: huyQuyetDinh
    DaKy --> DaHuy: huyQuyetDinh
    DaApDung --> [*]
    DaHuy --> [*]
```

### 7.2 Áp dụng quyết định – một transaction (FR-QD-04)
```mermaid
sequenceDiagram
    participant HR as HR / Job
    participant S as QuyetDinhService
    participant DB as DB (transaction)
    HR->>S: apDungQuyetDinh(id)
    S->>S: TrangThai = DaKy? NgayHieuLuc ≤ hôm nay? (BR-14)
    S->>DB: BEGIN
    alt TiepNhan / DieuChuyen
        S->>DB: cập nhật NV (bộ phận, chức danh, cấp bậc, nhóm LĐ)
        S->>DB: INSERT LichSuCongTac (cũ → mới, QuyetDinhId)
    else BoNhiem
        S->>DB: kiểm tra BR-15 → INSERT BoNhiemChucVu
        S->>DB: nếu chức vụ TBP → BoPhan.TruongBoPhanId = NV
    else MienNhiem
        S->>DB: đóng nhiệm kỳ (DenNgay, QuyetDinhMienNhiemId) · TBP → TruongBoPhanId = null
    else ThoiViec
        S->>DB: NV DaNghiViec, NgayNghiViec, LyDoNghiViecId
        S->>DB: đóng mọi nhiệm kỳ đang mở · INSERT LichSuCongTac NghiViec
        S->>DB: NguoiDung.DangHoatDong = false + thu hồi refresh token
    else KhenThuong / KyLuat
        S->>DB: chỉ lưu hồ sơ (khoản tiền → M5 BienDongLuong)
    end
    S->>DB: TrangThai = DaApDung, ThoiDiemApDung
    S->>DB: COMMIT
    S-->>HR: QuyetDinh
```
- Bổ nhiệm TBP: gợi ý (không tự động) gán vai trò `TruongBoPhan` cho tài khoản NV – FE hiện InfoBar có nút *Gán vai trò*.
- **Job áp dụng tự động**: `BackgroundService` chạy 00:15 hằng ngày (giờ `Asia/Ho_Chi_Minh`), áp dụng các QĐ `DaKy` có `NgayHieuLuc ≤ hôm nay`; lỗi từng QĐ ghi log và bỏ qua QĐ đó (không dừng lô).
- `TODO(M3)`: thay đổi lương → sinh phụ lục + `HopDongPhuCap`; `TODO(M5)`: chặn kỳ lương đã khóa; `TODO(M6)`: sinh biến động BHXH.

### 7.3 Điều chuyển & cho nghỉ việc (FR-QD-06/07)
- `dieuChuyenNhanVien(nhanVienId, boPhanMoiId, chucDanhMoiId, capBacMoiId?, nhomLaoDongMoi?, ngayHieuLuc, soQuyetDinh?)` → tạo QĐ `DieuChuyen` `Nhap` (số QĐ để trống được, sinh khi ký).
- `choNghiViec(nhanVienId, ngayNghiViec, lyDoNghiViecId, ghiChu)` → tạo QĐ `ThoiViec` `Nhap`. Kiểm tra BR-16 ngay khi tạo; `TODO(M4)`: hiển thị phép tồn / nghỉ bù cần chốt.
- NV đã có QĐ thôi việc `Nhap`/`DaKy` chưa áp dụng → tạo QĐ thôi việc thứ hai bị chặn `DA_CO_QUYET_DINH_CHO_XU_LY`.

## 8. Tuyển dụng & tiếp nhận

### 8.1 Phiếu nhu cầu tuyển dụng (FR-TD-01…04)
```mermaid
stateDiagram-v2
    [*] --> Nhap: taoPhieuNhuCauTuyenDung
    Nhap --> ChoThamDinh: gui (TBP lập)
    Nhap --> ChoDuyet: gui (HR lập - bỏ qua thẩm định)
    ChoThamDinh --> ChoDuyet: thamDinh dat (HR)
    ChoThamDinh --> Nhap: tra lai (bắt buộc ý kiến)
    ChoDuyet --> DangTuyen: duyet (GM)
    ChoDuyet --> Nhap: tra lai (GM, bắt buộc ý kiến)
    ChoDuyet --> TuChoi: tu choi (GM, bắt buộc lý do)
    ChoThamDinh --> TuChoi: tu choi (HR)
    DangTuyen --> TamDung: tam dung (HR)
    TamDung --> DangTuyen: mo lai (HR)
    DangTuyen --> HoanThanh: tự động khi SoDaTiepNhan = SoLuong / dong som (HR)
    TamDung --> HoanThanh: dong (HR)
    Nhap --> DaHuy: huy (người lập)
    ChoThamDinh --> DaHuy: huy (người lập)
    DangTuyen --> DaHuy: huy (HR, khi SoDaTiepNhan = 0)
    HoanThanh --> [*]
    TuChoi --> [*]
    DaHuy --> [*]
```
- Khi phiếu rời `DangTuyen` sang `HoanThanh`/`DaHuy`: hồ sơ còn mở (`Moi`…`DeNghi`) được cảnh báo cho HR xử lý (không tự loại).
- Thông tin thẩm định hiển thị cho HR: NV đang làm theo chức danh của bộ phận, số đang tuyển ở phiếu khác cùng chức danh, NV sắp nghỉ (có QĐ thôi việc chờ áp dụng).
- Mọi chuyển trạng thái ghi `LichSuXuLyTuyenDung` (hành động, trước/sau, người, ý kiến).
- **Tạm áp dụng §11.2 #9**: luồng duyệt cô lập trong `IQuyTrinhDuyetTuyenDung` – nếu HR chốt "thay thế chỉ cần HR duyệt", chỉ sửa service.

### 8.2 Hồ sơ tuyển dụng (FR-TD-05…07, 14)
```mermaid
stateDiagram-v2
    [*] --> Moi: taoHoSoTuyenDung
    Moi --> SangLoc
    SangLoc --> PhongVan: datLichPhongVan
    PhongVan --> PhongVan: vòng tiếp theo
    PhongVan --> DeNghi: taoDeNghiTuyenDung
    DeNghi --> PhongVan: đề nghị bị hủy, phỏng vấn thêm
    DeNghi --> NhanViec: ghiNhanPhanHoiDeNghi dong y
    NhanViec --> DaTiepNhan: tiepNhanUngVien
    DaTiepNhan --> NhanViec: huyTiepNhanUngVien
    Moi --> KhongTuyen
    SangLoc --> KhongTuyen
    PhongVan --> KhongTuyen
    DeNghi --> KhongTuyen: từ chối đề nghị
    NhanViec --> KhongTuyen: không đến nhận việc
    DaTiepNhan --> [*]
    KhongTuyen --> [*]: ẩn danh sau N tháng
```
**Kiểm tra trùng (BR-22)** – chạy khi lập, khi sửa CCCD/SĐT/email, và lại lúc tiếp nhận:
```mermaid
flowchart TD
    A[CCCD, SĐT, email] --> B{CCCD trùng NV?}
    B -- NV đang làm --> X[Chặn: UNG_VIEN_DANG_LA_NHAN_VIEN]
    B -- NV DaNghiViec --> W1[Cảnh báo tái tuyển<br/>lưu NhanVienCuId gợi ý]
    B -- không --> C{SĐT/email trùng<br/>NV hoặc hồ sơ khác?}
    W1 --> C
    C -- có --> W2[Cảnh báo + danh sách<br/>lịch sử ứng tuyển]
    C -- không --> OK[Hợp lệ]
    W2 --> OK
```
- Query `kiemTraTrungUngVien` trả cả cảnh báo để FE hiển thị trước khi lưu; mutation vẫn kiểm tra lại (không tin FE).
- **Phỏng vấn:** mỗi (vòng, người phỏng vấn) một bản ghi; người được phân công ghi `KetQua`, điểm từng tiêu chí đang hoạt động của `TIEU_CHI_PHONG_VAN` (1–5), nhận xét. Hồ sơ chuyển `DeNghi` khi HR quyết – hệ thống hiển thị điểm trung bình từng vòng làm căn cứ, không tự chuyển.
- **Sao chép sang phiếu khác (FR-TD-14):** tạo hồ sơ mới `Moi` ở phiếu đích (`DangTuyen`), sao chép thông tin cá nhân + tệp + chứng chỉ, `HoSoGocId` = hồ sơ cũ; hồ sơ cũ giữ nguyên trạng thái.

### 8.3 Đề nghị tuyển dụng (FR-TD-08…10)
```mermaid
stateDiagram-v2
    [*] --> Nhap: taoDeNghiTuyenDung
    Nhap --> ChoDuyet: gui - cần GM duyệt (BR-23)
    Nhap --> DaGui: gui - không cần duyệt
    ChoDuyet --> DaGui: duyetDeNghiTuyenDung (GM)
    ChoDuyet --> Nhap: tra lai (GM)
    DaGui --> DongY: ghiNhanPhanHoiDeNghi
    DaGui --> TuChoi: ghiNhanPhanHoiDeNghi
    Nhap --> DaHuy
    ChoDuyet --> DaHuy
    DaGui --> DaHuy: hết hạn phản hồi / HR hủy
    DongY --> [*]
    TuChoi --> [*]
    DaHuy --> [*]
```
- Mỗi hồ sơ tối đa **một** đề nghị chưa kết thúc (`Nhap`, `ChoDuyet`, `DaGui`); đề nghị lại = tạo `LanDeNghi` mới.
- `CanDuyet` tính khi gửi: lương chính thức ngoài [`CapBac.LuongToiThieu`, `LuongToiDa`] (nếu khung ≠ 0–0) **hoặc** > `PhieuNhuCau.LuongDuKienDen` (nếu có).
- `DongY` → hồ sơ `NhanViec`; `TuChoi` → hồ sơ `KhongTuyen` lý do *từ chối đề nghị*. Sau `DongY`, HR bổ sung **thông tin nhận việc** (form riêng trên hồ sơ).

### 8.4 Tiếp nhận ứng viên – một transaction (FR-TD-11/12)
```mermaid
sequenceDiagram
    participant HR
    participant S as TiepNhanService
    participant DB as DB (transaction)
    HR->>S: tiepNhanUngVien(hoSoId, xác nhận công việc, quanLyTrucTiepId, rowVersion phiếu)
    S->>S: BR-24: hồ sơ NhanViec, đề nghị DongY, đủ trường, phiếu chưa đủ
    alt Thiếu trường
        S-->>HR: THIEU_THONG_TIN_TIEP_NHAN + danh sách trường
    end
    S->>S: BR-22 lần cuối (CCCD/MST/BHXH)
    S->>DB: BEGIN
    alt CCCD trùng NV DaNghiViec (tái tuyển)
        S->>DB: UPDATE NV cũ: thông tin mới, NgayVaoLam mới, xóa nghỉ việc, trạng thái
        S->>DB: INSERT LichSuCongTac TaiTuyen (lưu snapshot nghỉ việc cũ vào GhiChu JSON)
    else NV mới
        S->>DB: Sinh mã NV, INSERT NhanVien (sao chép toàn bộ), HoSoTuyenDungId
    end
    S->>DB: INSERT ChungChi từ HoSoTuyenDungChungChi
    S->>DB: INSERT TaiLieu trỏ cùng tệp của HoSoTuyenDungTep (không sao chép vật lý)
    S->>DB: INSERT QuyetDinhNhanSu TiepNhan Nhap (bộ phận, chức danh, cấp bậc, NgayHieuLuc = ngày vào làm)
    Note over S,DB: TODO(M3): INSERT HopDong thử việc/chính thức Nhap theo đề nghị
    S->>DB: HoSo DaTiepNhan, NhanVienId · LichSuXuLyTuyenDung
    S->>DB: Phieu.SoDaTiepNhan += 1 (RowVersion) → đủ thì HoanThanh
    S->>DB: COMMIT
    S-->>HR: NhanVien + QĐ tiếp nhận + gợi ý tạo/mở lại tài khoản
```
**Ánh xạ trường hồ sơ tuyển dụng → NV**

| Hồ sơ tuyển dụng | NhanVien | Ghi chú |
|---|---|---|
| HoTen, GioiTinh, NgaySinh, QuocTichId, DanTocId, TonGiaoId, TrinhDoHocVanId, TinhTrangHonNhan | cùng tên | – |
| NoiSinhTinhThanhId/ChiTiet, QueQuanTinhThanhId/ChiTiet | NoiSinhTinhThanhId/NoiSinhChiTiet, QueQuanTinhThanhId/QueQuan | `QueQuan` hiện có giữ vai trò chi tiết |
| SoCCCD, NgayCapCCCD, NoiCapCCCD, MaSoThue, MaSoBHXH | cùng tên | – |
| SoDienThoai, Email, DiaChiThuongTru, DiaChiTamTru, LienHeKhanCap* | cùng tên | `DiaChiLienHe` dùng khi tạm trú trống |
| NganHangId, ChiNhanhNganHang, SoTaiKhoan, ChuTaiKhoan | cùng tên | – |
| AnhDaiDien | AnhDaiDien | Trỏ cùng tệp |
| Đề nghị `DongY`: BoPhanId, ChucDanhId, CapBacId, LoaiHinhLamViec, NhomLaoDong, NgayVaoLamDuKien | BoPhanId, ChucDanhId, CapBacId, LoaiHinhLamViec, NhomLaoDong, NgayVaoLam | HR xác nhận lại trên form tiếp nhận |
| Đề nghị `SoNgayThuViec` | TrangThai | > 0 → `ThuViec`, = 0 → `ChinhThuc` |
| – | MaNhanVien, TrangThaiBaoHiem = ChuaThamGia, TinhTrangCuTru = CuTru | Mặc định |

### 8.5 Hủy tiếp nhận (FR-TD-13, BR-25)
```mermaid
flowchart TD
    A[huyTiepNhanUngVien hoSoId, lyDo] --> B{QĐ tiếp nhận DaApDung?}
    B -- có --> X[KHONG_THE_HUY_TIEP_NHAN<br/>→ xử lý bằng QĐ thôi việc]
    B -- không --> C{NV có HĐ hiệu lực / lịch / công / lương?<br/>kiểm tra khi M3-M5 có dữ liệu}
    C -- có --> X
    C -- không --> D{Tái tuyển?}
    D -- có --> E[Khôi phục NV cũ từ snapshot:<br/>DaNghiViec, ngày/lý do nghỉ;<br/>xóa mềm LichSuCongTac TaiTuyen]
    D -- không --> F[Xóa mềm NV, ChungChi, TaiLieu vừa tạo]
    E --> G[QĐ tiếp nhận → DaHuy; hồ sơ → NhanViec;<br/>Phieu.SoDaTiepNhan -= 1, HoanThanh → DangTuyen]
    F --> G
```

### 8.6 Ẩn danh hóa (FR-TD-15, BR-26)
- Job `AnDanhHoSoTuyenDungJob` chạy 01:00 hằng ngày: chọn hồ sơ `KhongTuyen`, `DaAnDanh = 0`, `NgayKetThuc < hôm nay − N tháng` (N = `TUYEN_DUNG_THOI_HAN_LUU_THANG`, mặc định 12).
- Mỗi hồ sơ: đặt null CCCD, SĐT, email, địa chỉ, ngân hàng, MST, BHXH, liên hệ khẩn cấp, nơi sinh/quê quán chi tiết, ảnh; `HoTen = "Ứng viên " + MaHoSo`; `NgaySinh` → ngày 01/01 cùng năm; xóa mềm `HoSoTuyenDungTep` + xóa tệp vật lý; xóa nhận xét phỏng vấn (giữ điểm); `DaAnDanh = 1`, `NgayAnDanh`; audit.
- **Theo yêu cầu ứng viên:** `anDanhHoSoTuyenDung(id)` (HR) chạy cùng thủ tục ngay, chỉ với hồ sơ `KhongTuyen` *(sửa 2026-12-21 khi làm B2E.2 – HR loại hồ sơ trước, lý do "Ứng viên rút hồ sơ")*. Tệp vật lý chỉ xóa khi không còn tệp hồ sơ / tài liệu NV nào trỏ tới (sao chép hồ sơ và tiếp nhận dùng chung tệp).

## 9. Dashboard dữ liệu thật (FR-DB-01…03)
- `kpiNhanSu` đọc `vw_KpiNhanSu` (đếm theo bộ phận × trạng thái × nhóm LĐ) rồi lọc phạm vi `DASHBOARD.XEM` bằng danh sách bộ phận của §5; NV mới/nghỉ trong tháng theo `NgayVaoLam`/`NgayNghiViec`; tỷ lệ nghỉ = nghỉ trong tháng / bình quân (đầu kỳ + cuối kỳ)/2.
- `canhBaoHopDong`: thêm nhóm *chứng chỉ sắp hết hạn* (§4); phần HĐ vẫn `TODO(M3)`.
- `hangChoDuyet`: thêm mục QĐ `Nhap` chờ ký (người có `QUYET_DINH.KY`), phiếu `ChoThamDinh` (`TUYEN_DUNG.QUAN_LY`), phiếu `ChoDuyet` + đề nghị `ChoDuyet` (`TUYEN_DUNG.DUYET`); thêm `TUYEN_DUNG.DUYET` vào `DashboardService.XacDinhCheDoHangCho`.
