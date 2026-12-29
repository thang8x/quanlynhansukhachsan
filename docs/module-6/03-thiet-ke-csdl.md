# 03 – Thiết kế CSDL – Module 6: Tính lương

> Căn cứ: entity `Domain/Entities/Luong/*`, `LuongConfiguration.cs` (đã xác minh 2026-12-27) · [M6-AN-01..07](analyze/README.md).
> Nguyên tắc: **chỉ thêm** (add-only) – không xóa / đổi tên cột, không phá dữ liệu M5. Trạng thái: **Đã duyệt G3** (2026-12-28) + CR-M6-01.
> ⚖️ = giá trị seed cần Kế toán xác nhận khi UAT (sửa được qua `capNhatThamSo` / `capNhatBieuThue`).

## 1. ER (phần M6)

```mermaid
erDiagram
    KyLuong ||--o| BangLuong : "1 bảng / kỳ"
    KyLuong ||--o{ BienDongLuong : ""
    KyLuong ||--o{ HeSoHieuQuaThang : ""
    BangLuong ||--o{ BangLuongChiTiet : "cascade"
    BangLuong ||--o{ LichSuBangLuong : ""
    BangLuongChiTiet ||--o{ KhoanLuongDong : "cascade"
    KhoanLuong ||--o{ KhoanLuongDong : ""
    KhoanLuong ||--o{ BienDongLuong : ""
    NhanVien ||--o{ BangLuongChiTiet : ""
    NhanVien ||--o{ BienDongLuong : ""
    NhanVien ||--o{ HeSoHieuQuaThang : ""
    KyLuong ||--o{ BienDongLuong : "KyGoc (truy thu / lĩnh)"
```

## 2. Enum

| Enum | Giá trị | Trạng thái |
|---|---|---|
| `TrangThaiBangLuong` | Nhap 1, ChoGMDuyet 2, DaDuyet 3, DaKhoa 4 | Có sẵn |
| `TrangThaiKyLuong` | Mo 1, DaChotCong 2, DaKhoa 3 | Có sẵn |
| `LoaiKhoanLuong` | ThuNhap 1, KhauTru 2 | Có sẵn |
| `CachTinhKhoanLuong` | CoDinh 1, TheoCong 2, NhapTay 3, CongThuc 4 | Có sẵn – M6 dùng `NhapTay` cho khoản người dùng, khoản hệ thống giữ giá trị seed; `CongThuc` **không dùng** (engine C#) |
| `NguonBienDong` | NhapTay 1, ImportExcel 2 | Có sẵn |
| `HanhDongBangLuong` | Tinh 1, Trinh 2, Duyet 3, TraLai 4, Khoa 5, DanhDauTinhLai 6 | **Mới** |
| `HinhThucChiSVC` | GopKyLuong 1, ChiRieng 2 | **Mới** – CR-M6-01 |
| `MucRangBuoc` | Chan, CanhBao | Có sẵn (M5) – dùng lại cho mức cảnh báo lương |

## 3. Bảng

### 3.1 `BangLuong` – thêm cột
| Cột | Kiểu | Null | Ghi chú |
|---|---|---|---|
| `NguoiTrinhId` | int | Có | FK `NguoiDung` (Restrict) |
| `ThoiDiemTrinh` | datetime2 | Có | UTC |
| `NguoiKhoaId` | int | Có | FK `NguoiDung` |
| `LyDoTraLai` | nvarchar(500) | Có | xóa khi trình lại |
| `CanTinhLai` | bit | Không, default 0 | KT, §2.2 của 02 |
| `ThamSoSnapshot` | nvarchar(max) | Có | KT-03 – tham số + biểu thuế dùng chung kỳ |
| `SoNhanVien` | int | Không, default 0 | tổng hợp nhanh |
| `TongThuNhap`, `TongBaoHiemNLD`, `TongThueTNCN` | decimal(18,0) | Không, default 0 | KT-08 cấp bảng |
| `TongSVCChiRieng` | decimal(18,0) | Không, default 0 | CR-M6-01 |
| `HinhThucChiSVC` | int (`HinhThucChiSVC`) | Không, default 1 | CR-M6-01 – snapshot tham số tại lần tính |

Check: `TongThucLinh` giữ nguyên.

### 3.2 `BangLuongChiTiet` – thêm cột
| Cột | Kiểu | Null | Ghi chú |
|---|---|---|---|
| `CongChuan`, `CongHuongLuong`, `CongThucTe` | decimal(6,2) | Không | snapshot công |
| `LuongHieuQua`, `HeSoHieuQua` | decimal(18,0) / decimal(4,2) | Không | |
| `TongLuongThoiGian`, `TongOT`, `TongPhuCap`, `TongSVC`, `TongThuongKhac`, `TongKhauTruKhac`, `DoanPhi` | decimal(18,0) | Không, default 0 | KT-08 – báo cáo không cần join khoản |
| `ThuNhapMienThue` | decimal(18,0) | Không, default 0 | |
| `TienSVCChiRieng` | decimal(18,0) | Không, default 0 | CR-M6-01 – 0 khi `GOP_KY_LUONG` |
| `ThucLinhLuong` | decimal(18,0) | Không, default 0 | CR-M6-01 – `ThucLinh − TienSVCChiRieng` |
| `CanhBao` | nvarchar(max) | Có | JSON `[{ma, muc, thamSo}]` |
| `CoCanhBaoChan` | bit | Không, default 0 | lọc nhanh |

Đã có, giữ nguyên: `ThamSoSnapshot` (snapshot dòng: đoạn lương, NPT, chi tiết OT), `NganHang` 100, `SoTaiKhoan` 30.
Index mới **KT-07**: `IX_BangLuongChiTiet_BangLuongId_BoPhanId` (BangLuongId, BoPhanId) INCLUDE (ThucLinh, TongThuNhap).

### 3.3 `BienDongLuong` – thêm cột
| Cột | Kiểu | Null | Ghi chú |
|---|---|---|---|
| `KyGocId` | int | Có | FK `KyLuong` (Restrict); bắt buộc với khoản `TRUY_THU` / `TRUY_LINH` (kiểm ở service) |

Check mới: `CK_BienDongLuong_SoTien` `SoTien > 0`.

### 3.4 `HeSoHieuQuaThang` – mới
| Cột | Kiểu | Null | Ghi chú |
|---|---|---|---|
| `Id` + `BaseEntity` | | | |
| `KyLuongId` | int | Không | FK |
| `NhanVienId` | int | Không | FK |
| `HeSo` | decimal(4,2) | Không | check 0–2 |
| `GhiChu` | nvarchar(500) | Có | |

Unique có lọc `(KyLuongId, NhanVienId) WHERE IsDeleted = 0`. Không có dòng ⇒ hệ số 1,0.

### 3.5 `LichSuBangLuong` – mới (chỉ thêm, không sửa)
| Cột | Kiểu | Null | Ghi chú |
|---|---|---|---|
| `Id` | int | Không | không kế thừa `BaseEntity` (không soft delete / audit) |
| `BangLuongId` | int | Không | FK cascade |
| `HanhDong` | int (`HanhDongBangLuong`) | Không | |
| `TuTrangThai`, `DenTrangThai` | int | Có / Không | |
| `NguoiThucHienId` | int | Không | |
| `ThoiDiem` | datetime2 | Không | UTC |
| `GhiChu` | nvarchar(500) | Có | lý do trả lại / nguồn đánh dấu tính lại |
| `ThongTinThem` | nvarchar(max) | Có | JSON (số NV, tổng thực lĩnh, thời gian tính ms) |

Index `(BangLuongId, ThoiDiem)`.

### 3.6 `ThongTinDonVi` (phiếu lương)
Dùng nguồn tên đơn vị / logo hiện có (xác minh khi làm 6D); không thêm bảng.

## 4. Tham số (`ThamSo` – seed `NgayHieuLuc = 2026-01-01`)

| Mã | Giá trị seed | Kiểu | Bắt buộc | Ghi chú |
|---|---|---|---|---|
| `LUONG_CO_SO` | 2340000 | tiền | Có | ⚖️ |
| `LUONG_VUNG_KHACH_SAN` | 1 | số nguyên 1–4 | Có | vùng của KS |
| *(lương TTV vùng)* | — | — | — | **Không seed**: đọc bảng M3 `LuongToiThieuVung` theo `LUONG_VUNG_KHACH_SAN` + ngày cuối kỳ (trần BHTN, cảnh báo) |
| `BH_TRAN_HE_SO` | 20 | số | Có | |
| `BH_TY_LE_BHXH_NLD` / `_BHYT_NLD` / `_BHTN_NLD` | 8 / 1.5 / 1 | % | Có | ⚖️ |
| `BH_TY_LE_BHXH_DN` / `_BHYT_DN` / `_BHTN_DN` | 17.5 / 3 / 1 | % | Có | ⚖️ chỉ cho báo cáo chi phí |
| `THUE_GIAM_TRU_BAN_THAN` | 15500000 | tiền | Có | ⚖️ |
| `THUE_GIAM_TRU_NPT` | 6200000 | tiền | Có | ⚖️ |
| `THUE_TY_LE_KHONG_CU_TRU` | 20 | % | Có | |
| `THUE_TY_LE_KHAU_TRU_10` | 10 | % | Có | |
| `THUE_NGUONG_KHAU_TRU_10` | 2000000 | tiền | Có | ⚖️ |
| `DOAN_PHI_BAT` | true | bool | Có | |
| `DOAN_PHI_TY_LE` | 1 | % | Có | |
| `DOAN_PHI_TRAN` | 234000 | tiền | Có | 10 % lương cơ sở ⚖️ |
| `LUONG_TRU_DI_MUON` | false | bool | Có | BR-L-01 |
| `SVC_HINH_THUC_CHI_TRA` | GOP_KY_LUONG | chuỗi enum (`GOP_KY_LUONG` / `CHI_RIENG`) | Có | CR-M6-01; đổi giá trị có hiệu lực ≤ cuối kỳ Nháp ⇒ `CanTinhLai` |
| `LUONG_IMPORT_TOI_DA_DONG` | 5000 | số nguyên | Có | |
| `LUONG_BAO_CAO_TOI_DA_KY` | 12 | số nguyên | Có | |

Dùng lại: `OT_GIO_CHUAN_NGAY`, `OT_PHU_TROI_DEM`, `BH_NGUONG_TAM_DUNG_NGAY`. **Bỏ** `THUE_MIEN_AN_CA_TOI_DA` và `LUONG_LAM_TRON` đã nêu ở M6-AN-01 (ăn ca dùng `LoaiPhuCap.MucMienThue`; làm tròn cố định KT-05).
Danh sách trắng `thamSoLuong` = các mã trên + 3 mã dùng lại (hằng `MaThamSo.NhomLuong`).

## 5. Seed khoản lương hệ thống (`LaHeThong = true`)

| Mã | Tên | Loại | Chịu thuế | Tính BH | Thứ tự |
|---|---|---|---|---|---|
| `LUONG_TG` | Lương thời gian | ThuNhap | ✓ | — | 10 |
| `LUONG_HQ` | Lương hiệu quả | ThuNhap | ✓ | — | 20 |
| `OT_150` / `OT_200` / `OT_300` / `OT_DEM` | Tiền làm thêm … | ThuNhap | ✓ (phần chênh miễn – BR-L-13) | — | 30–33 |
| `OT_CHENH_NGHI_BU` | Chênh lệch OT nghỉ bù | ThuNhap | ✗ | — | 34 |
| `PC_DEM` | Phụ cấp làm đêm | ThuNhap | ✓ | — | 40 |
| `PC_<MaLoai>` | theo từng `LoaiPhuCap` (sinh khi seed / khi tạo loại mới) | ThuNhap | theo `LoaiPhuCap.ChiuThue` | theo `TinhBaoHiem` | 50+ |
| `SVC` | Service charge | ThuNhap | ✓ | — | 70 |
| `THANH_TOAN_PHEP` / `THANH_TOAN_NGHI_BU` / `QUY_DOI_PHEP_TON` | … | ThuNhap | ✓ | — | 80–82 |
| `THUONG` | Thưởng | ThuNhap | ✓ | — | 90 |
| `TRUY_LINH` | Truy lĩnh | ThuNhap | ✓ | — | 91 |
| `HOAN_THUE` | Hoàn thuế TNCN (M7) | ThuNhap | ✗ | — | 92 |
| `BH_NLD` | BHXH, BHYT, BHTN NLĐ | KhauTru | — | — | 100 |
| `THUE_TNCN` | Thuế TNCN | KhauTru | — | — | 110 |
| `DOAN_PHI` | Đoàn phí công đoàn | KhauTru | — | — | 120 |
| `TAM_UNG` / `TRUY_THU` / `TRUY_THU_THUE` / `KHAU_TRU_KHAC` | … | KhauTru | — | — | 130–133 |

`PC_<MaLoai>`: nếu `LoaiPhuCap` thêm sau, service M6 tự tạo khoản tương ứng khi tính (idempotent, trong khóa) – tránh sửa M3.

## 6. Biểu thuế seed (`NgayHieuLuc = 2026-01-01`) ⚖️

| Bậc | Từ | Đến | Thuế suất % |
|---|---|---|---|
| 1 | 0 | 10.000.000 | 5 |
| 2 | 10.000.000 | 30.000.000 | 10 |
| 3 | 30.000.000 | 60.000.000 | 20 |
| 4 | 60.000.000 | 100.000.000 | 30 |
| 5 | 100.000.000 | null | 35 |

## 7. Quyền

| Thay đổi | Chi tiết |
|---|---|
| `PHIEU_LUONG.XEM` cá nhân | Cấp cho vai trò TBP (và mọi vai trò mặc định có gắn NV chưa có) – seed `VaiTroQuyen` add-only |
| Dashboard | Thêm `BANG_LUONG.KHOA` vào danh sách quyền xem hàng chờ |
| Không thêm quyền mới | dùng `BANG_LUONG.XEM/TINH/DUYET/KHOA`, `PHIEU_LUONG.XEM`, `CAU_HINH.SUA_LUONG` |

## 8. Audit (KT-02)
- Interface mới `IKhongGhiAuditDong` (Domain/Common) gắn cho `BangLuongChiTiet`, `KhoanLuongDong`; `AuditableEntityInterceptor` bỏ qua ghi `AuditLog` từng dòng cho entity có marker (vẫn điền CreatedAt/By).
- `TinhLuongService` ghi **một** `AuditLog` tóm tắt (kỳ, số NV, tổng thực lĩnh – không số tiền từng NV) + `LichSuBangLuong`.
- Xóa Nháp cũ bằng `ExecuteDeleteAsync` (KT-01) – bỏ qua interceptor có chủ đích.

## 9. View / SQL
Không dùng Stored Procedure (quyết định M6-AN-07 §6). Không thêm view mới; dùng lại `LuongApDungView`.

## 10. Kế hoạch migration

| # | Tên | Nội dung | Đợt | Phá dữ liệu? |
|---|---|---|---|---|
| 1 | `ThemCauHinhLuong` | Seed tham số §4, khoản §5, biểu thuế §6; quyền §7 | 6A | Không |
| 2 | `ThemBienDongVaHeSoHQ` | `BienDongLuong.KyGocId` + check; bảng `HeSoHieuQuaThang` | 6A | Không (check `SoTien > 0` – bảng rỗng, xác minh trước) |
| 3 | `MoRongBangLuong` | Cột §3.1, §3.2; index KT-07; bảng `LichSuBangLuong` | 6B | Không |

Mỗi migration: kiểm tra file sinh ra, sinh script vào `/database/migrations`, cập nhật `schema.sql`; áp dụng HotelHR_Dev / HotelHR_E2E (add-only).
