# 02 – Thiết kế nghiệp vụ – Module 6: Tính lương

> Căn cứ: [01](01-dac-ta-yeu-cau.md) · [khai quát](analyze/khai-quat-chuc-nang-m6.md) §6, §9 · [M6-AN-03](analyze/tinh-luong-thang-api-analysis.md) · [M6-AN-04](analyze/duyet-khoa-bang-luong-api-analysis.md) · [M6-AN-07](analyze/engine-tinh-luong-hieu-nang.md).
> Trạng thái: **Đã duyệt G2** (2026-12-28) + CR-M6-01.

## 1. Bức tranh tổng thể

```mermaid
flowchart LR
    M5[M5 chốt công<br/>KyLuong = DaChotCong] --> BD[Biến động, quỹ SVC,<br/>hệ số HQ]
    BD --> TL[tinhLuongThang<br/>BangLuong = Nhap]
    TL --> KT{Kế toán rà}
    KT -- sai --> BD
    KT -- đúng --> TR[Trình<br/>ChoGMDuyet]
    TR -- trả lại --> BD
    TR -- duyệt --> DD[DaDuyet]
    DD --> KH[Khóa<br/>BangLuong + KyLuong = DaKhoa]
    KH --> OUT[Phiếu lương · file chi trả · báo cáo · M7]
```

## 2. Máy trạng thái

### 2.1 `BangLuong`
| Từ | Sự kiện | Đến | Điều kiện | Tác dụng phụ |
|---|---|---|---|---|
| — | Tính lần đầu | Nhap | `KyLuong = DaChotCong` | `ThoiDiemTinh`, `CanTinhLai = false` |
| Nhap | Tính lại | Nhap | như trên | Xóa cứng chi tiết cũ (KT-01) |
| Nhap | Trình | ChoGMDuyet | không `CHAN`, `CanTinhLai = false`, ≥ 1 dòng | `NguoiTrinhId`, `ThoiDiemTrinh`, xóa `LyDoTraLai` |
| ChoGMDuyet | Duyệt | DaDuyet | người duyệt ≠ người trình | `NguoiDuyetId`, `ThoiDiemDuyet` |
| ChoGMDuyet | Trả lại | Nhap | lý do | `LyDoTraLai` |
| DaDuyet | Khóa | DaKhoa | kỳ trước (nếu có bảng) đã khóa | `NguoiKhoaId`, `ThoiDiemKhoa`, `KyLuong = DaKhoa` |

Mọi chuyển trạng thái ghi `LichSuBangLuong` và kiểm `rowVersion`.

### 2.2 Cờ `CanTinhLai` – được bật khi (chỉ với bảng `Nhap`)
| Nguồn | Sự kiện |
|---|---|
| M6 | Thêm / sửa / xóa / import biến động; sửa quỹ SVC; sửa hệ số HQ |
| M6 | Đổi cờ thuế / BH khoản; thêm / sửa phiên bản biểu thuế hoặc tham số có hiệu lực ≤ ngày cuối kỳ |
| M5 | `moKhoaBangCong` khi bảng `Nhap` |

### 2.3 Tác động chéo module
| Module | Thao tác | Ràng buộc mới |
|---|---|---|
| M5 | `moKhoaBangCong` | Chặn khi bảng lương ≥ ChoGMDuyet (`BANG_LUONG_DA_TRINH`); bảng Nhap ⇒ `CanTinhLai = true` |
| M4 | Mở lại chốt tồn phép | Đã chặn khi kỳ nhận quy đổi `DaKhoa` (có sẵn) |
| M4 | Chốt tồn phép (chọn kỳ nhận) | Đã yêu cầu kỳ `Mo` (có sẵn) |

## 3. Khóa & transaction
- Khóa ứng dụng `BangLuong:{kyLuongId}` cho mọi thao tác ghi của kỳ (tính, biến động, SVC, hệ số, chuyển trạng thái). `moKhoaBangCong` lấy `KyDonTu:{nam}-{thang}` rồi `BangLuong:{id}` (thứ tự cố định).
- `tinhLuongThang`: một transaction nạp → tính → ghi.

## 4. Engine tính lương

Cấu trúc: `NapDuLieuLuong` → `DuLieuKy` → `EngineLuong` (thuần) → `KetQuaKy` → `GhiBangLuong` ([M6-AN-07 §3](analyze/engine-tinh-luong-hieu-nang.md)).

### 4.1 Tập nhân viên
NV có HĐ (mọi loại, trạng thái hiệu lực / đã chấm dứt) giao `[TuNgay, DenNgay]` của kỳ; cộng NV đã nghỉ có biến động hoặc bút toán thanh toán trong kỳ. Mỗi NV một dòng.

### 4.2 Thứ tự tính cho một NV (ký hiệu: CC = công chuẩn, CHL = công hưởng lương, GC = `OT_GIO_CHUAN_NGAY`)

| # | Bước | Công thức / quy tắc | Khoản (mã) | `SoLuong / DonGia / HeSo` |
|---|---|---|---|---|
| 1 | Công chuẩn | `BangCong.CongChuan` (M5 đã tính theo BR-L-02) | — | snapshot `NgayCongChuan` |
| 2 | Đoạn lương | Cắt kỳ theo `LuongApDungView` (TuNgay, TuNgayKeTiep); mỗi đoạn có LCB, LHQ, LĐBH, hình thức | — | snapshot `doanLuong[]` |
| 3 | Đơn giá | `DonGiaNgay_d = LCB_d / CC`; `DonGiaGio_d = DonGiaNgay_d / GC` (không làm tròn) | — | snapshot (đoạn cuối) |
| 4 | Lương thời gian | 1 đoạn: `DonGiaNgay × CHL`. Nhiều đoạn: CHL của từng đoạn đếm từ `NgayCong` (SoCong + SoCongNghi hưởng lương) theo ngày. **Lương giờ**: `GioLamThucTe × DonGiaGioHĐ` | `LUONG_TG` | 1 đoạn: CHL / DonGiaNgay / null; nhiều đoạn: tổng CHL / null / null + ghi chú |
| 5 | Lương hiệu quả | `LHQ × HeSoThang × CHL / CC` (theo đoạn) | `LUONG_HQ` | CHL / null / HeSoThang×100 |
| 6 | Tiền OT | Đoạn phiếu OT đã duyệt (giờ công nhận nếu đã xác nhận), `HinhThucBu = TraTien`: `SoGio × DGOT × HeSo` với `DGOT = (LCB + LHQ×HeSoThang)/CC/GC` (đoạn lương chứa `NgayLich`). Gom: không đêm theo `LoaiNgay` ⇒ `OT_150` / `OT_200` / `OT_300`; đoạn `LaDem` ⇒ `OT_DEM` | `OT_150/200/300/DEM` | Σ giờ / DGOT / HeSo×100 (OT_DEM: HeSo = null vì nhiều hệ số) |
| 7 | Phần chênh OT nghỉ bù | Đoạn `HinhThucBu = NghiBu`: `SoGio × DGOT × (HeSo − 1)` | `OT_CHENH_NGHI_BU` | Σ giờ / DGOT / null |
| 8 | Phụ cấp đêm | `BangCong.GioDem × DonGiaGio × OT_PHU_TROI_DEM` | `PC_DEM` | giờ / DonGiaGio / 30 |
| 9 | Phụ cấp HĐ | `HopDongPhuCap` hiệu lực theo ngày (BR-L-08); tỷ lệ ⇒ `% × cơ sở` (LCB / lương thỏa thuận / LĐBH) | `PC_<MaLoaiPhuCap>` (1 khoản hệ thống / loại, sinh khi seed loại) | theo cách tính |
| 10 | Ăn ca | Loại `AN_CA` của HĐ × công thực tế; phần ≤ `MucMienThue` miễn thuế | `PC_AN_CA` | công / mức ngày / null |
| 11 | SVC | Pha toàn kỳ (§4.3) | `SVC` | điểm / null / null |
| 12 | Thanh toán nghỉ | `SoDuNghi` trong kỳ: `ThanhToanNghiViec` (phép: ngày × DonGiaNgay; nghỉ bù: giờ × DonGiaGio), `ChuyenTienHetHan` (giờ nghỉ bù × DonGiaGio), `QuyDoiTienPhepTon` với `KyPhepNam.KyLuongQuyDoiId = kỳ` (ngày × DonGiaNgay) | `THANH_TOAN_PHEP`, `THANH_TOAN_NGHI_BU`, `QUY_DOI_PHEP_TON` | ngày-giờ / đơn giá / null |
| 13 | Biến động | Σ `BienDongLuong` theo khoản | mã khoản | null / null / null; `SoTien` = Σ |
| 14 | Tổng thu nhập | Σ khoản `ThuNhap` | — | `TongThuNhap` |
| 15 | BH NLĐ | BR-L-12 (LĐBH đoạn cuối) | `BH_NLD` (1 dòng, ghi chú 3 quỹ) | LĐBH trong trần / null / tỷ lệ tổng |
| 16 | TNCT | Σ khoản `ChiuThue` − miễn: chênh OT = `SoGio × DGOT × (HeSo − 1)` các đoạn trả tiền + bước 7; ăn ca trong mức; phụ cấp có `MucMienThue` | — | `ThuNhapChiuThue` |
| 17 | TNTT | BR-L-14 | — | `ThuNhapTinhThue`, snapshot NPT |
| 18 | Thuế | BR-L-15; lũy tiến tính từng bậc | `THUE_TNCN` | TNTT hoặc TNCT / null / thuế suất (khi 10 % / 20 %) |
| 19 | Đoàn phí | BR-L-16 | `DOAN_PHI` | LĐBH / null / tỷ lệ |
| 20 | Thực lĩnh | BR-L-17 | — | `ThucLinh` |
| 20a | Tách tiền chi SVC | BR-L-23: nếu `CHI_RIENG` ⇒ `TienSVCChiRieng = min(TongSVC, max(0, ThucLinh))`, `ThucLinhLuong = ThucLinh − TienSVCChiRieng`; ngược lại `TienSVCChiRieng = 0` | — | `TienSVCChiRieng`, `ThucLinhLuong` |
| 21 | Snapshot + cảnh báo | KT-03 | — | `ThamSoSnapshot` dòng + `CanhBao` |

Ghi chú:
- Khấu trừ nhập tay (`TAM_UNG`, `TRUY_THU`, `KHAU_TRU_KHAC`, khoản người dùng loại khấu trừ) không giảm TNCT.
- `TRUY_LINH`, `THUONG` chịu thuế theo cờ khoản (mặc định có).
- `TRUY_THU_THUE` / `HOAN_THUE` (M7 sinh) cộng / trừ thực lĩnh, không qua thuế tháng.
- Khoản có `SoTien = 0` không ghi dòng.

### 4.3 Phân bổ SVC (pha toàn kỳ)
1. Tập hưởng: NV `NhomLaoDong = XoayCa`, bộ phận (snapshot) `HuongServiceCharge = true`, công thực tế > 0.
2. `Diem_i = CapBac.HeSoDiemSVC × CongThucTe_i / CC_i`.
3. `Tien_i = LamTron(Quy × Diem_i / ΣDiem)`; dư `Quy − ΣTien` cộng cho NV `Diem` lớn nhất (hòa: Id nhỏ nhất).
4. `Quy > 0` và `ΣDiem = 0` ⇒ cảnh báo `QUY_SVC_CHUA_PHAN_BO` (CHAN, cấp bảng).

### 4.4 Thuế lũy tiến
```
thue = Σ_bac max(0, min(TNTT, Den_bac ?? ∞) − Tu_bac) × ThueSuat_bac / 100
```
Làm tròn kết quả cuối (BR-L-18).

### 4.5 Cảnh báo
| Mã | Mức | Điều kiện |
|---|---|---|
| `THIEU_BANG_CONG` | CHAN | NV trong tập không có `BangCong` |
| `THUC_LINH_AM` | CHAN | ThucLinh < 0 |
| `QUY_SVC_CHUA_PHAN_BO` | CHAN | §4.3 |
| `OT_CHUA_PHIEU` | CANH_BAO | `GioOTPhatSinhChuaPhieu > 0` |
| `GIO_OT_LECH_BANG_CONG` | CANH_BAO | Σ giờ đoạn ≠ Σ `GioOT*` của `BangCong` |
| `LUONG_BH_DUOI_TOI_THIEU_VUNG` | CANH_BAO | LĐBH < lương TTV vùng KS |
| `THIEU_TAI_KHOAN` | CANH_BAO | thiếu số TK / ngân hàng |
| `NHIEU_HOP_DONG_TRONG_KY` | CANH_BAO | > 1 HĐ giao kỳ |
| `SVC_BU_TRU_KHAU_TRU` | CANH_BAO | `CHI_RIENG` và `TienSVCChiRieng < TongSVC` (khấu trừ ăn vào phần SVC) |
| `PHU_CAP_TINH_BH_NGOAI_HD` | CANH_BAO | loại phụ cấp `TinhBaoHiem` nhưng LĐBH HĐ không đổi (thông tin cho M7) |

### 4.6 Lỗi dừng lần tính
`CAU_HINH_LUONG_THIEU` khi thiếu: khoản hệ thống, phiên bản biểu thuế ≤ ngày cuối kỳ, tham số bắt buộc (03 §4 cột "Bắt buộc").

## 5. Biến động & import
- Nhập tay / import ghi `BienDongLuong` (nguồn). Import: đọc → nạp NV, khoản, HĐ, kỳ gốc một lần → kiểm từng dòng → nếu `kiemTraTruoc = false` và không lỗi ⇒ `AddRange` trong transaction.
- Cột mẫu: `MaNhanVien | MaKhoan | SoTien | GhiChu | KyGoc (MM/yyyy)`; tối đa `LUONG_IMPORT_TOI_DA_DONG`.

## 6. Phiếu lương PDF
- `NguonTepPhieuLuong` (loại `phieu-luong`) → `IPhieuLuongService` (cùng DTO web) → `IPhieuLuongPdf` (QuestPDF, Infrastructure) → `byte[]`.
- Bố cục A5 dọc: đầu phiếu (logo, tên đơn vị từ `ThongTinDonVi`, kỳ, NV), công, thu nhập, khấu trừ, thực lĩnh, giảm trừ, ghi chú "Phiếu được tạo tự động". Bảng chưa khóa ⇒ watermark "NHÁP".
- Nhãn đa ngôn ngữ từ resource backend (ngoại lệ có kiểm soát – Q-AN05-03). Font nhúng mã nguồn mở hỗ trợ tiếng Việt.
- Cấu hình `PhieuLuong:BatPdf` (mặc định true) – tắt ⇒ 404 và FE ẩn nút, dùng in trình duyệt.

## 7. File chi trả & báo cáo
- Hình thức chi SVC (CR-M6-01): `GOP_KY_LUONG` ⇒ 1 file, số tiền = `ThucLinh`. `CHI_RIENG` ⇒ file **Lương** (số tiền = `ThucLinhLuong`, nội dung `LUONG T{MM}/{yyyy} {MANV}`) và file **SVC** (số tiền = `TienSVCChiRieng`, nội dung `SVC T{MM}/{yyyy} {MANV}`); mỗi file bỏ dòng 0 đồng; tổng 2 file = Σ `ThucLinh`.
- File chi trả: dòng số tiền > 0; có TK ⇒ sheet "Chuyển khoản", thiếu ⇒ sheet "Tiền mặt / bổ sung"; họ tên không dấu; nội dung `LUONG T{MM}/{yyyy} {MANV}`; `AuditLog` mỗi lần xuất.
- Báo cáo: bảng đã khóa (tùy chọn gồm Nháp cho Kế toán), ≤ 12 kỳ, chỉ tiêu từ cột tổng nhóm (KT-08) – không cần join khoản; chi phí BH DN ước tính từ snapshot.

## 8. Ngoại lệ & xử lý

| Tình huống | Xử lý |
|---|---|
| M5 mở khóa công khi bảng Nhap | Cho mở; bảng `CanTinhLai`; tính lại bị chặn tới khi chốt lại |
| NV đổi bộ phận sau khi tính | Bảng dùng bộ phận snapshot |
| NV có 2 HĐ trong kỳ | `HopDongId` = HĐ ngày làm cuối cùng; cảnh báo |
| Tham số đổi giữa kỳ | Dùng giá trị ngày cuối kỳ |
| Sai sót sau khóa | Truy thu / truy lĩnh kỳ sau (kỳ gốc bắt buộc) |
| Tính lỗi giữa chừng | Rollback; bảng Nháp cũ giữ nguyên |
| Hai người thao tác cùng kỳ | Khóa ứng dụng tuần tự hóa + `rowVersion` |
