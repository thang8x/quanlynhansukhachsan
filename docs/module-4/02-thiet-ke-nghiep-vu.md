# 02 – Thiết kế nghiệp vụ – Module 4

> Căn cứ: [01](01-dac-ta-yeu-cau.md) · PRD v0.13 §6 (kỳ phép năm: §8a, 2026-12-24) · Trạng thái: **chờ duyệt** (2026-12-23)

## 1. Bức tranh tổng thể

```mermaid
flowchart LR
  subgraph CauHinh[4A – Cấu hình]
    LN[Loại nghỉ] --- NL[Ngày lễ] --- DM[Định mức phép] --- NT[Ngày nghỉ tuần khai báo]
  end
  LICH[ILichLamViecNguon<br/>M4: lịch quy ước · M5: lịch phân ca]
  NL --> LICH
  NT --> LICH
  subgraph So[4B – Sổ bút toán SoDuNghi]
    PN[Quỹ phép năm – ngày]
    NB[Quỹ nghỉ bù – giờ]
  end
  JOB[NghiPhepHangNgayJob] --> PN
  JOB --> NB
  DON[4C – Đơn nghỉ] -->|tạm giữ / trừ / hoàn| So
  DON --> LICH
  OT[4D – Phiếu OT] --> LICH
  OT -->|xác nhận giờ, chọn nghỉ bù| NB
  OT --> PD[PhieuOTPhanDoan]
  KY[4E – Chốt kỳ đơn từ] -.chặn.-> DON
  KY -.chặn.-> OT
  PD --> TH[Tổng hợp tháng → M6]
  DON --> TH
  DON -->|≥ 14 ngày| BH[BienDongBaoHiem → M7]
  QD[QĐ thôi việc – M2/M3] --> So
```

Ranh giới dịch vụ (Application):

| Dịch vụ | Trách nhiệm |
|---|---|
| `LichQuyUocService : ILichLamViecNguon` | Ngày làm việc / nghỉ tuần / lễ của NV theo ngày; giờ chuẩn ngày |
| `SoDuNghiService` | Ghi bút toán, tính khả dụng, phân bổ trừ (tồn trước, FIFO), hoàn |
| `DonNghiPhepService` | Tính ngày, gửi, duyệt, từ chối, hủy, rút ngắn, tín hiệu BHXH |
| `PhanDoanOTService` | Chia đoạn, gán loại ngày, hệ số (thuần, không truy cập DB ngoài dữ liệu truyền vào) |
| `PhieuOTService` | Lập, kiểm trần, duyệt, xác nhận giờ, đổi nghỉ bù |
| `CapPhepService` | Định mức, cấp năm, tích lũy, làm tròn, tạo kỳ phép năm, chốt nghỉ việc |
| `KyPhepNamService` (v0.13) | Xem trước, chốt năm, chốt tồn (quy đổi tiền), mở lại, sửa hạn tồn, nhắc quá hạn |
| `KyDonTuService` | Kiểm kỳ, chốt / mở, tổng hợp tháng |
| `DuyetDonService` | Luồng duyệt chung cho `DonTu` (đơn nghỉ, phiếu OT; M5 thêm đổi ca, giải trình) |

## 2. Lịch quy ước (`ILichLamViecNguon`)

```text
LoaiNgay(nv, d):
  nếu d ∈ NgayLe:
     nếu NgayLe.Loai = NghiBuLe và nv.NhomLaoDong = XoayCa ⇒ xét tiếp như ngày thường
     ngược lại ⇒ Le
  nếu nv.NhomLaoDong = BO:      d ∈ {T7, CN} ⇒ NghiTuan, ngược lại LamViec
  nếu nv.NhomLaoDong = XoayCa:  có NgayNghiTuanKhaiBao(nv, d) ⇒ theo khai báo
                                ngược lại d = CN ⇒ NghiTuan, ngược lại LamViec
GioChuan(nv, d) = LoaiNgay = LamViec ? OT_GIO_CHUAN_NGAY : 0
```
- NV chưa vào làm (`d < NgayVaoLam`) hoặc đã nghỉ việc ⇒ `KhongThuocNhanSu` (không tính ngày nào).
- Giao diện trả theo khoảng (`LayLich(nvId, tuNgay, denNgay)`) để một truy vấn đủ cho cả đơn dài.
- M5 cung cấp cài đặt khác đọc `LichLamViec` đã công bố; khai báo `NgayNghiTuanKhaiBao` khi đó chỉ còn là dữ liệu lịch sử.

## 3. Sổ bút toán

### 3.1 Bút toán theo nghiệp vụ

| Nghiệp vụ | Bút toán (dấu) | Quỹ | `MaNguon` (khóa chống trùng) |
|---|---|---|---|
| Cấp phép năm N | `CapPhep` (+) | Phép | `CAP:{N}` |
| Tích lũy tháng (năm đầu) | `CapPhep` (+) | Phép | `TL:{N}-{MM}` |
| Làm tròn cuối năm đầu | `DieuChinh` (±) | Phép | `TRON:{N}` |
| Gửi đơn | `TamGiu` (−) theo từng phần phân bổ | Phép / Bù | – (gắn `DonTuId`) |
| Từ chối / hủy khi chờ | `HoanTamGiu` (+) đảo từng `TamGiu` | như trên | – |
| Duyệt | `HoanTamGiu` (+) + `Tru` (−) phân bổ lại | như trên | – |
| Hủy / rút ngắn sau duyệt | `HoanLai` (+) đảo phần `Tru` của ngày bị bỏ | như trên | – |
| Hoàn vào phép tồn đã quá hạn *(v0.13)* | `HoanLai` (+); nếu kỳ đã chốt tồn thêm `QuyDoiTienPhepTon` (−) | Phép | – |
| Chốt tồn kỳ phép năm N *(v0.13, thay `HuyPhepTon` 01/04)* | `QuyDoiTienPhepTon` (−) | Phép | `QDT:{N}` |
| Mở lại chốt tồn *(v0.13)* | `DieuChinh` (+), `ButToanGocId` = bút toán `QDT` | Phép | – |
| Xác nhận giờ phiếu chọn nghỉ bù | `QuyDoiOT` (+), hạn | Bù | `OT:{PhieuOTId}` |
| Lễ trùng ngày nghỉ tuần | `QuyDoiOT` (+), hạn | Bù | `LE:{yyyy-MM-dd}` |
| Hết hạn nghỉ bù | `ChuyenTienHetHan` (−), `ButToanGocId` = bút toán cộng | Bù | `HH:{ButToanGocId}` |
| Nghỉ việc | `DieuChinh` (tính lại tỷ lệ) + `ThanhToanNghiViec` (−) | Phép, Bù | `NV:{QuyetDinhId}:{Quy}` |
| HR điều chỉnh | `DieuChinh` (±) | Phép / Bù | – |
| Nhập đầu kỳ | `DieuChinh` (±) | Phép / Bù | `DAUKY:{Quy}:{NamPhep}` |

Mọi bút toán trừ của quỹ nghỉ bù (`TamGiu`, `Tru`, `ChuyenTienHetHan`, `ThanhToanNghiViec`) mang `ButToanGocId` trỏ tới bút toán cộng mà nó tiêu, để tính còn lại theo từng nguồn.

### 3.2 Phân bổ khi trừ
```text
PhanBoPhep(nv, các ngày nghỉ d với số lượng q):
  cho từng d (tăng dần):
     tồn = khả dụng của NamPhep = năm(d) − 1, nếu d ≤ KyPhepNam(năm(d) − 1).HanTon  (v0.13; mặc định PHEP_TON_HAN)
     lấy min(q, tồn) từ NamPhep năm(d)−1, phần còn lại từ NamPhep năm(d)
  thiếu ⇒ E7002 (nếu quỹ năm(d) chưa cấp ⇒ E7023)

PhanBoBu(nv, ngày nghỉ đầu tiên d0, giờ h):
  lấy các bút toán cộng còn lại > 0 và hạn ≥ ngày nghỉ cuối, sắp theo hạn tăng dần
  tiêu dần đến đủ h; thiếu ⇒ E7018
```
- Khả dụng (BR-SD-01) đã gồm `TamGiu` của đơn đang chờ ⇒ hai đơn chờ cùng lúc không thể vượt số dư.
- Tính và ghi trong cùng giao dịch, khóa theo NV (`UPDLOCK` trên bút toán của NV, hoặc kiểm `RowVersion` của NV) để tránh hai đơn gửi đồng thời cùng vượt.

## 4. Đơn nghỉ

### 4.1 Máy trạng thái (`TrangThaiDon` – đã có)
```mermaid
stateDiagram-v2
    [*] --> ChoDuyet: Gửi (TamGiu)
    ChoDuyet --> DaDuyet: Duyệt cấp 1, không cần cấp 2 (HoanTamGiu + Tru)
    ChoDuyet --> ChoGMDuyet: Duyệt cấp 1, cần cấp 2
    ChoDuyet --> TuChoi: Từ chối (HoanTamGiu)
    ChoDuyet --> DaHuy: Người gửi / người lập hủy (HoanTamGiu)
    ChoGMDuyet --> DaDuyet: Duyệt cấp 2 (HoanTamGiu + Tru)
    ChoGMDuyet --> TuChoi: Từ chối (HoanTamGiu)
    ChoGMDuyet --> DaHuy: Người gửi hủy (HoanTamGiu)
    ChoDuyet --> ChoDuyet: Đổi thời gian (HoanTamGiu cũ + TamGiu mới)
    ChoGMDuyet --> ChoDuyet: Đổi thời gian (về cấp 1)
    DaDuyet --> DaHuy: Hủy (HoanLai)
    DaDuyet --> DaDuyet: Rút ngắn (HoanLai phần bỏ)
```
- `TBPDaDuyet` của enum **không dùng** ở M4: duyệt cấp 1 chuyển thẳng `DaDuyet` hoặc `ChoGMDuyet`; lịch sử ghi bước cấp 1 (`TrangThaiSau` = trạng thái mới). Giữ giá trị enum để tương thích.

### 4.2 Gửi đơn
```mermaid
sequenceDiagram
  actor U as NV / HR
  participant FE
  participant S as DonNghiPhepService
  participant L as ILichLamViecNguon
  participant B as SoDuNghiService
  U->>FE: chọn loại, ngày, buổi
  FE->>S: tinhSoNgayNghi (xem trước)
  S->>L: LayLich(nv, từ, đến)
  S->>B: KhaDung + PhanBo (không ghi)
  S-->>FE: từng ngày, tổng, số dư sau, cần cấp 2, cảnh báo
  U->>FE: Gửi
  FE->>S: guiDonNghiPhep
  S->>S: kiểm quyền, NV đang làm, loại đang dùng, kỳ mở, trùng đơn, giới hạn, đơn vị
  S->>B: PhanBo + ghi TamGiu (cùng giao dịch)
  S-->>FE: ketQua (Don) / loi
```

Kiểm tra theo thứ tự (lỗi đầu tiên trả về):
1. Quyền: `DON.TAO` phạm vi C (chính mình) hoặc T (đơn hộ). NV đang làm việc (E2008).
2. Loại nghỉ tồn tại, đang dùng (E7010), không phải nhóm `NghiLe`.
3. Ngày hợp lệ, khoảng ≤ `DON_NGHI_TOI_DA_NGAY`; buổi / giờ đúng đơn vị của loại (E7009).
4. Lịch: số ngày > 0 (E7008). Loại "đếm ngày lịch" (thai sản sinh con) tính mọi ngày.
5. Kỳ: không ngày nào thuộc kỳ đã chốt (E7005).
6. Trùng: không chồng ngày (kể cả nửa ngày cùng buổi) với đơn `ChoDuyet` / `ChoGMDuyet` / `DaDuyet` của NV (E7004).
7. Giới hạn / sự kiện (E7003); số dư (E7002 / E7018 / E7023).
8. Hồi tố (ngày bắt đầu < hôm nay): lý do bắt buộc (E7026), trả cảnh báo W7002.
9. Cấp 2: loại có ngưỡng và số ngày > ngưỡng ⇒ `CanDuyetCap2 = true`.
10. Ghi `DonNghiPhep` + `DonNghiPhepNgay` (mỗi ngày một dòng: ngày, phần ngày 0,5 / 1, giờ) + `TamGiu` + `LichSuDuyet(Gui)`.

### 4.3 Duyệt / từ chối
| Trạng thái | Người duyệt hợp lệ | Ghi chú |
|---|---|---|
| `ChoDuyet` | `DON.DUYET` có phạm vi chứa NV, **khác** NV và khác người lập | Đơn của người giữ chức TBP bộ phận NV ⇒ chỉ HR (`DON.DUYET` T) |
| `ChoGMDuyet` | `DON.DUYET_CAP2` (GM, HR), khác NV, khác người lập, khác người duyệt cấp 1 | – |

- Duyệt: kiểm lại kỳ (E7005) và số dư (phân bổ lại lúc duyệt); thất bại ⇒ đơn giữ nguyên trạng thái.
- Từ chối: lý do bắt buộc (E7026).
- Duyệt hàng loạt: từng đơn một giao dịch; trả danh sách kết quả từng đơn (thành công / mã lỗi).
- `RowVersion` của đơn bắt buộc gửi kèm; lệch ⇒ lỗi xung đột chung.

### 4.4 Hủy & rút ngắn
| Tình huống | Ai | Điều kiện |
|---|---|---|
| Đơn chờ duyệt | NV, người lập | Kỳ mở |
| Đơn đã duyệt, hôm nay < ngày bắt đầu | NV, người lập, TBP / HR | Kỳ mở; NV hủy ⇒ TBP được thông báo trên hàng chờ (chỉ đọc) |
| Đơn đã duyệt, đã bắt đầu | TBP (B), HR (T) | Lý do bắt buộc; NV tự hủy ⇒ E7022 |
| Rút ngắn | TBP, HR | Ngày kết thúc mới ≥ ngày bắt đầu, < ngày kết thúc cũ; các ngày bị bỏ thuộc kỳ mở |

### 4.4a Đổi thời gian đơn chưa duyệt *(bổ sung 2026-12-24)*
`doiThoiGianDonNghi` (gọi từ kéo thả trên Lịch nghỉ phép hoặc hộp thoại):
1. Quyền: người gửi (`NhanVienId` = người dùng) hoặc người lập (`NguoiLapId`); trạng thái `ChoDuyet` / `ChoGMDuyet` (E7006); `RowVersion`.
2. Kiểm như gửi đơn (§4.2 bước 3–8) với ngày mới; kiểm trùng bỏ qua chính đơn; số dư tính như đã hoàn tạm giữ của đơn. Kỳ chốt kiểm cả ngày **cũ** và **mới** (E7005).
3. Cùng giao dịch: `HoanTamGiu` toàn bộ tạm giữ cũ → phân bổ lại → `TamGiu` mới; thay `DonNghiPhepNgay`; cập nhật `TuNgay`, `DenNgay`, buổi, `SoNgay`, `SoGio`; tính lại `CanDuyetCap2`.
4. `ChoGMDuyet` ⇒ `ChoDuyet` (duyệt cấp 1 mất hiệu lực, trả W7009). Ghi `LichSuDuyet(DoiThoiGian)`, ghi chú "dd/MM–dd/MM → dd/MM–dd/MM".
5. Loại / lý do / người của đơn **không** đổi được qua thao tác này (muốn đổi loại ⇒ hủy và gửi đơn mới).

`tinhSoNgayNghi` nhận thêm `donTuId` để xem trước thay đổi (bỏ qua chính đơn khi kiểm trùng, cộng lại tạm giữ của nó vào khả dụng).

### 4.5 Tín hiệu BHXH (sau duyệt / hủy / rút ngắn)
```text
cho mỗi tháng m mà đơn chạm tới:
  n = Σ ngày làm việc (lịch quy ước) của đơn DaDuyet nhóm BHXH / không lương của NV trong m
  n ≥ BH_NGUONG_TAM_DUNG_NGAY và chưa có biến động tạm dừng cho (NV, m)
      ⇒ tạo BienDongBaoHiem(TamDung{OmDau|ThaiSan|KhongLuong}, TuThang = m, DonTuId, ChoKeKhai) + W7007
  tháng sau tháng tạm dừng cuối có n < ngưỡng ⇒ tạo TangLai (TuThang = tháng đó) nếu chưa có
hủy / rút ngắn làm n < ngưỡng ⇒ hủy biến động ChoKeKhai của đơn; đã kê khai ⇒ W7007 cho HR
```
Phương án chọn theo nhóm có nhiều ngày nhất trong tháng (thai sản > ốm đau > không lương khi bằng nhau). Dùng lại cách sinh biến động không trùng của M3 (cùng nguồn + phương án).

## 5. Tăng ca

### 5.1 Máy trạng thái phiếu
Như đơn nghỉ (4.1) cộng cờ `DaXacNhanGio`:

```mermaid
stateDiagram-v2
    [*] --> ChoDuyet
    ChoDuyet --> DaDuyet
    ChoDuyet --> ChoGMDuyet
    ChoGMDuyet --> DaDuyet
    ChoDuyet --> TuChoi
    ChoGMDuyet --> TuChoi
    ChoDuyet --> DaHuy
    DaDuyet --> DaDuyet: Xác nhận giờ (DaXacNhanGio = true)
    DaDuyet --> DaHuy: Hủy (chưa xác nhận, hoặc nghỉ bù chưa dùng)
```

### 5.2 Engine phân đoạn (`PhanDoanOTService`, hàm thuần)
```text
Input: nv, [bắt đầu, kết thúc) giờ địa phương, lịch quy ước các ngày chạm tới, ngày có OT ban ngày, tham số hệ số
1. Mốc cắt = {00:00 mỗi ngày, 06:00, 22:00} nằm trong khoảng ⇒ danh sách đoạn
2. Mỗi đoạn: NgayLich, LoaiNgay (BR-OT-08), LaDem = giờ ∈ [22:00, 06:00)
3. Hệ số:
     ngày:  NgayThuong 150 · NghiTuan 200 · Le 300
     đêm:   H_OT + 30 + 20 × H_ngay,  H_ngay = NgayThuong: (có OT ban ngày ? 150 : 100) · NghiTuan 200 · Le 300
4. Gộp đoạn liền kề cùng (NgayLich, LoaiNgay, LaDem)
Output: đoạn {TuLuc, DenLuc, NgayLich, LoaiNgay, LaDem, SoGio, HeSo}
```
- "Có OT ban ngày" (BR-OT-09) tính trên các đoạn ban ngày ngày thường của mọi phiếu `ChoDuyet` / `ChoGMDuyet` / `DaDuyet` của NV trong ngày đó, gồm cả phiếu đang lập. Khi một phiếu ban ngày bị hủy, phiếu đêm cùng ngày chưa xác nhận được tính lại; đã xác nhận thì giữ snapshot.
- `PhieuOT.LoaiOT` = loại của đoạn có nhiều giờ nhất (để lọc nhanh); `SoGio`, `SoGioDem` = tổng.
- Tham số hệ số đọc theo ngày hiệu lực = `NgayOT`.

Ví dụ kiểm thử bắt buộc: 8 tình huống ở phân tích §9.5 (phương án A).

### 5.3 Kiểm trần (`PhieuOTService`)
```text
GioTinhTran(nv, khoảng) = Σ giờ đoạn của phiếu ChoDuyet/ChoGMDuyet/DaDuyet (đã xác nhận: giờ công nhận)
                          trừ đoạn LoaiNgay = Le thuộc phiếu "làm lễ trong ca" khi OT_LE_TRONG_CA_TINH_TRAN = false
Ngày lịch d:  LamViec  ⇒ OT(d) ≤ GioChuan × OT_TRAN_NGAY_TY_LE và GioChuan + OT(d) ≤ OT_TRAN_NGAY_GIO   (E7015)
              NghiTuan / Le ⇒ OT(d) ≤ OT_TRAN_NGAY_GIO                                                (E7015)
Tháng:        Σ ≤ OT_TRAN_THANG (E7013) · Năm: Σ ≤ OT_TRAN_NAM (E7014)
≥ OT_CANH_BAO_TY_LE × trần tháng hoặc năm ⇒ W7001 + CanDuyetCap2
```
- Phiếu đánh dấu **làm lễ trong ca** (`LaLamLeTrongCa`, chỉ cho NV Xoay ca, mọi đoạn là ngày lễ): không áp trần ngày "50%"; vẫn ≤ 12h / ngày.
- Đoạn qua 00:00 tính vào trần của ngày lịch chứa đoạn; tháng / năm theo ngày lịch.

### 5.4 Lập, duyệt, xác nhận
1. **Lập** (một hoặc nhiều NV): kiểm quyền, NV đang làm, ngày ≥ hôm nay − `OT_PHIEU_SAU_SO_NGAY` (E7011), kỳ mở, khoảng hợp lệ (E7012), trùng giờ (E7016), trần. Hợp lệ hết mới ghi (BR-OT-11).
2. **Duyệt**: dùng `DuyetDonService` (4.3). Lúc duyệt phân đoạn lại, chốt hệ số snapshot.
3. **Xác nhận giờ** (TBP / HR, phiếu `DaDuyet`, ngày OT ≤ hôm nay, kỳ mở): giờ thực tế ⊆ khoảng duyệt (E7017) ⇒ phân đoạn lại theo giờ công nhận, `GioCongNhan`, `DaXacNhanGio`. Phiếu chọn nghỉ bù ⇒ ghi `QuyDoiOT` (BR-NB-06).
4. **Đổi sang nghỉ bù** (NV của phiếu hoặc TBP; phiếu chưa xác nhận giờ, kỳ mở).
5. **Hủy**: chưa xác nhận ⇒ được; đã xác nhận + trả tiền ⇒ chỉ HR, kỳ mở; đã xác nhận + nghỉ bù ⇒ chỉ khi giờ chưa dùng (E7020), đảo `QuyDoiOT` bằng `DieuChinh` có `ButToanGocId`.

## 6. Nghỉ bù
- Còn lại của một bút toán cộng = số lượng + Σ bút toán trừ trỏ tới nó (`ButToanGocId`).
- Đơn `NGHI_BU` theo giờ: phân bổ FIFO (3.2), hạn mỗi nguồn phải ≥ ngày nghỉ cuối của đơn.
- **Dự kiến** (hiển thị, không ghi sổ) = Σ giờ phiếu `DaDuyet` chọn nghỉ bù chưa xác nhận × hệ số quy đổi.
- Hết hạn: job ghi `ChuyenTienHetHan` = −còn lại của từng nguồn có hạn < hôm nay. M6 trả phần 100% theo `LoaiOT` của phiếu nguồn.

## 7. Nghỉ việc (hook `ApDungQuyetDinh` – QĐ thôi việc)
Trong cùng giao dịch áp dụng QĐ (M2 / M3), gọi `CapPhepService.ChotNghiViec(nv, ngayNghi, qdId)`:
1. Đơn `ChoDuyet` / `ChoGMDuyet` có ngày > `ngayNghi` ⇒ `DaHuy` (lý do "Thôi việc theo QĐ"), hoàn tạm giữ; đơn `DaDuyet` ⇒ rút ngắn về `ngayNghi`.
2. Định mức tỷ lệ năm nay = (định mức + thâm niên) / 12 × số tháng đủ điều kiện đến `ngayNghi`, làm tròn NĐ 145 Đ.66. `DieuChinh` = tỷ lệ − đã cấp năm nay, nhưng không làm khả dụng < 0 (đã nghỉ vượt ⇒ không trừ ⚖️).
3. `ThanhToanNghiViec` = −khả dụng phép (gồm tồn còn hạn) và −còn lại từng nguồn nghỉ bù.
4. Khóa `NV:{QuyetDinhId}:{Quy}` để áp dụng lại không trùng. Hủy QĐ đã áp dụng **không** tự đảo (HR điều chỉnh tay – đồng bộ cách M3 xử lý QĐ thôi việc).

## 8. Chốt kỳ đơn từ
```mermaid
sequenceDiagram
  actor HR
  participant S as KyDonTuService
  HR->>S: chotKyDonTu(nam, thang)
  S->>S: tạo KyLuong nếu chưa có
  S->>S: còn đơn / phiếu chờ duyệt có ngày trong kỳ? ⇒ E7021 (kèm số lượng)
  S->>S: còn phiếu DaDuyet chưa xác nhận giờ? ⇒ E7021
  S->>S: đơn thiếu giấy tờ (loại cần giấy) ⇒ W7004 (không chặn)
  S->>S: TrangThai = DaChotCong, ThoiDiemChotCong
  S-->>HR: N7012 + cảnh báo
```
- Mở khóa: `DaChotCong` → `Mo`, lý do bắt buộc (E7026), ghi nhật ký kiểm toán. `DaKhoa` (M6 khóa lương) không mở được ở M4.
- Tổng hợp tháng (`tongHopNghiVaOTThang`): mỗi NV một dòng – số ngày theo từng loại nghỉ (từ `DonNghiPhepNgay` trong tháng), giờ OT theo (loại ngày × đêm), giờ quy đổi nghỉ bù, giờ phần chênh, giờ hết hạn chuyển tiền, ngày phép / giờ bù thanh toán nghỉ việc. Xem được khi kỳ mở (đánh dấu "tạm tính"), xuất Excel.

## 8a. Kỳ phép năm (v0.13 – [analyze/ky-phep-nam.md](analyze/ky-phep-nam.md))

Bảng `KyPhepNam` + ảnh chụp `KyPhepNamNhanVien` (03 §2) chỉ giữ **trạng thái và số liệu cố định**; số dư luôn tính từ sổ cái `SoDuNghi`.

```mermaid
stateDiagram-v2
    [*] --> Mo: Job cấp phép năm N (bước 1)
    Mo --> DaChotNam: chotNamPhep (sau 31/12/N, KyLuong 12/N đã DaChotCong)
    DaChotNam --> Mo: moLaiKyPhep (lý do)
    DaChotNam --> DaChotTon: chotTonPhep (sau HanTon) – QuyDoiTienPhepTon
    DaChotTon --> DaChotNam: moLaiKyPhep (KyLuongQuyDoi chưa DaKhoa, lý do) – đảo bút toán
```

| Thao tác | Điều kiện | Việc (một giao dịch) | Lỗi |
|---|---|---|---|
| Xem trước | Kỳ tồn tại | Tính từ sổ cái theo NV: định mức, đã cấp (Σ `CapPhep` + `DieuChinh` năm N), đã dùng (Σ `Tru` − `HoanLai` năm N), tồn (khả dụng `NamPhep = N` tại 31/12/N hoặc hiện tại); NV có bút toán năm N với `NgayHetHan` > `HanTon` ⇒ danh sách gia hạn riêng | E7029 |
| Chốt năm | `Mo`, hôm nay > 31/12/N, `KyLuong` 12/N `DaChotCong` | Ghi / ghi đè `KyPhepNamNhanVien` (phần phép + nghỉ bù năm N); `TrangThai = DaChotNam`, người / thời điểm | E7029, E7032 |
| Chốt tồn | `DaChotNam`, hôm nay > `HanTon`, `kyLuongId` đang `Mo` | Mỗi NV (trừ gia hạn riêng) có khả dụng năm N > 0 ⇒ `QuyDoiTienPhepTon` (−khả dụng), `MaNguon = QDT:{N}`, `NgayHieuLuc` = ngày chốt; cập nhật `TonDaDung`, `TonQuyDoiTien`; `KyLuongQuyDoiId`; `TrangThai = DaChotTon` | E7029, E7005 |
| Mở lại | `DaChotTon` ⇒ `KyLuongQuyDoi` chưa `DaKhoa`; `DaChotNam` ⇒ luôn được; lý do bắt buộc | Đảo `QDT:{N}` bằng `DieuChinh` (+) có `ButToanGocId`; lùi một trạng thái; nhật ký kiểm toán | E7026, E7030 |
| Sửa hạn tồn | `Mo` / `DaChotNam`, hạn mới > 31/12/N | Cập nhật `HanTon` và `NgayHetHan` của các bút toán cộng năm N đang theo hạn chung | E7029 |

- Sau chốt năm, `dieuChinhSoDuNghi` / `nhapSoDuDauKy` với `NamPhep = N` ⇒ **E7031**; bút toán phát sinh từ đơn (trừ / hoàn tồn) vẫn được ghi.
- Hoàn vào tồn quá hạn (BR-CN-03 thay đổi): kỳ chưa `DaChotTon` ⇒ chỉ `HoanLai`; kỳ `DaChotTon` ⇒ thêm `QuyDoiTienPhepTon` cùng số lượng, gắn `KyLuong` đang mở của ngày hoàn (không có kỳ mở ⇒ kỳ tháng hiện tại, tạo nếu chưa có).
- Chốt chạy lặp không ghi trùng nhờ khóa `QDT:{N}` + trạng thái kỳ.

## 9. Job `NghiPhepHangNgayJob` (00:45 hằng ngày, sau `HopDongHangNgayJob`)

| Bước | Khi chạy | Việc | Khóa |
|---|---|---|---|
| 1 | Hôm nay ≥ 01/01/N và chưa cấp N | `CapPhep` định mức năm N cho NV đang làm có ≥ 12 tháng tại 01/01/N; tạo `KyPhepNam` N nếu chưa có (v0.13) | `CAP:{N}` |
| 2 | Mỗi tháng đã qua của năm đầu NV | `CapPhep` (định mức / 12) nếu tháng đủ điều kiện (ngày làm việc lịch quy ước trừ ngày nghỉ không hưởng lương ≥ ½) | `TL:{N}-{MM}` |
| 3 | Sau tháng cuối năm đầu (hoặc 01/01 kế tiếp) | Làm tròn tổng năm đầu | `TRON:{N}` |
| 4 *(v0.13)* | Hôm nay > `HanTon` của kỳ N−1 và kỳ chưa `DaChotTon` | **Không hủy**; ghi nhắc W7010 cho HR (Dashboard) | ngày |
| 5 | Ngày lễ theo luật ≤ hôm nay | NV Xoay ca có ngày đó là nghỉ tuần ⇒ `QuyDoiOT` 8h | `LE:{ngày}` |
| 6 | Hằng ngày | Hết hạn nghỉ bù | `HH:{id}` |

- Mỗi bước, mỗi NV một giao dịch; lỗi một NV ghi log và tiếp tục NV khác. Bước bỏ lỡ (server tắt) tự chạy bù vì điều kiện là "≤ hôm nay" + khóa nguồn.
- `capPhepNam` (HR chạy tay) gọi bước 1–3 cho một NV hoặc toàn KS, cùng khóa ⇒ không trùng.
- NV vào làm giữa năm N: bước 2 chạy cho các tháng từ tháng vào làm; năm N+1 nếu chưa đủ 12 tháng tại 01/01 thì tiếp tục tích lũy đến tháng tròn 12, sau đó tháng còn lại của năm cấp một lần phần còn lại (định mức × tháng còn lại / 12) với khóa `CAP:{N+1}`.

## 10. Ngoại lệ & xử lý

| Tình huống | Xử lý |
|---|---|
| HR thêm / xóa ngày lễ sau khi đã có đơn phủ ngày đó | Không tự tính lại đơn đã duyệt; danh sách cảnh báo "đơn cần rà" trên màn ngày lễ, HR rút ngắn / điều chỉnh. Đơn chờ duyệt tính lại khi duyệt |
| TBP đổi khai báo ngày nghỉ tuần sau khi NV có đơn | Như trên |
| Đổi tham số hệ số | Chỉ ảnh hưởng phiếu chưa duyệt / chưa xác nhận (BR-OT-10) |
| NV đổi nhóm lao động giữa tháng | Lịch quy ước dùng nhóm hiện tại ⚖️ (M5 có lịch thật thì hết vấn đề) – ghi nợ kỹ thuật |
| Hai người duyệt cùng lúc | `RowVersion` ⇒ người sau nhận lỗi xung đột, tải lại |
| Job lỗi giữa chừng | Giao dịch theo NV; chạy lại chỉ bổ sung phần thiếu |
| Hủy đơn có ngày trừ vào tồn sau khi kỳ đã chốt tồn *(v0.13)* | `HoanLai` + `QuyDoiTienPhepTon` bổ sung vào kỳ lương đang mở (§8a) |
| Đơn vắt qua năm khi quỹ năm sau chưa cấp | E7023, NV tách đơn (Q-4C-07) |
| Phiếu OT qua 00:00 sang tháng / kỳ khác | Kiểm kỳ của **cả hai** ngày lịch |
