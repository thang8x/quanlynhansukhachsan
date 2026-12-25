# Phân tích bổ sung – Kỳ phép năm (chốt kỳ, chuyển tồn, quy đổi tiền)

## 0. Thông tin tài liệu

| Thuộc tính | Giá trị |
|---|---|
| Module | M4 – Nghỉ phép, Nghỉ bù & Tăng ca |
| Mã | BA-M4-KPN |
| Phiên bản / ngày | 0.1 · 2026-12-24 |
| Trạng thái | **Reviewed** – người dùng đồng ý 2026-12-24, đã đồng bộ PRD v0.13 và 01–07; Q-KP-01, 02 chờ pháp chế / kế toán trước UAT |
| Đợt triển khai dự kiến | 4B (quỹ phép năm) – chưa có migration quỹ phép nên không ảnh hưởng code 4A |
| Nguồn đã khảo sát | [02 §3.1, §3.2, §9](../02-thiet-ke-nghiep-vu.md) · [khai-quat-chuc-nang-dot-4c.md §6, §7, §10](khai-quat-chuc-nang-dot-4c.md) · `backend/src/HotelHR.Domain/Entities/DonTu/SoDuNghi.cs` · `Enums/LoaiButToanNghi.cs` · `Entities/Luong/KyLuong.cs` · `Common/MaThamSo.cs` (`PHEP_TON_HAN`) |

Nhãn: *Đã xác minh* (có trong code / tài liệu đã duyệt) · *Quyết định 2026-12-24* (người dùng chốt) · *Đề xuất* (BA, chờ duyệt) · *Chưa xác định*.

## 1. Câu hỏi và kết luận

**Câu hỏi**: có cần bảng master quản lý kỳ phép theo năm, để khi HR chốt / khóa kỳ thì hệ thống tự tính phép, nghỉ bù và chuyển số dư sang năm sau hoặc quy đổi tiền?

**Kết luận**: **Nên thêm** bảng `KyPhepNam` (+ ảnh chụp theo NV), vai trò là *trạng thái + ảnh chụp*, **không** thay sổ cái.
- Sổ cái `SoDuNghi` vẫn là nguồn sự thật duy nhất của số dư (*Đã xác minh*: bút toán ±, `NamPhep`, `NgayHetHan`, `ButToanGocId`).
- Bảng kỳ cho HR: điểm kiểm soát (xem trước → chốt), thời điểm ghi khoản tiền có người chịu trách nhiệm, số liệu cuối năm cố định để kiểm toán và làm đầu vào lương, mở lại có lý do.

## 2. Hiện trạng thiết kế (đã duyệt G3 / G4)

| Điểm | Hiện tại | Nguồn |
|---|---|---|
| Kỳ phép | Không có bảng; năm phép = `SoDuNghi.NamPhep` | *Đã xác minh* |
| Chuyển năm | Không bút toán chuyển; phép N còn lại tự là "tồn", hạn `PHEP_TON_HAN` (31/03/N+1) | BR-CN-01 |
| Hết hạn tồn | Job 01/04 tự ghi `HuyPhepTon`, **không trả tiền** | PRD #5, BR-CN-02, 02 §9 bước 4 |
| Hoàn đơn vào tồn đã quá hạn | `HoanLai` + `HuyPhepTon` ngay | BR-CN-03 |
| Nghỉ bù | Hạn cuốn chiếu 3 tháng / nguồn; job ghi `ChuyenTienHetHan` | BR-NB-03 |

Điểm yếu: hủy / ghi tiền là việc **job làm âm thầm**; không có số liệu cuối năm được "khóa" để đối chiếu; không có chỗ để HR rà trước khi phát sinh khoản liên quan đến tiền.

## 3. Quyết định của người dùng (2026-12-24)

| # | Quyết định | Tác động |
|---|---|---|
| D1 | Phép tồn dùng đến hạn; phần **còn lại khi chốt tồn được quy đổi tiền** vào kỳ lương | **Thay PRD #5** (đang là hủy) và BR-CN-02, BR-CN-03 |
| D2 | Nghỉ bù giữ hạn 3 tháng cuốn chiếu; kỳ năm **chỉ tổng hợp** | BR-NB-* giữ nguyên |
| D3 | Job vẫn tự cấp phép 01/01; **HR chốt** kỳ (xem trước → chốt); job chỉ nhắc khi quá hạn chưa chốt | 02 §9 bước 4 đổi |

Căn cứ pháp lý (*Theo luật – cần pháp chế xác nhận*): BLLĐ 2019 Đ.113.3 chỉ **bắt buộc** thanh toán ngày phép chưa nghỉ khi thôi việc / mất việc. Trả tiền phép tồn cho NV đang làm là **chính sách công ty có lợi hơn cho NLĐ** – hợp lệ, cần ghi vào quy chế / thỏa ước.

## 4. Quy tắc nghiệp vụ

### 4.1 Quy tắc mới
- **BR-KP-01** – Mỗi năm phép N có đúng một `KyPhepNam`. Job cấp phép năm N (02 §9 bước 1) tạo kỳ N nếu chưa có (`TrangThai = Mo`, `HanTon` = `PHEP_TON_HAN` áp cho N+1).
- **BR-KP-02** – Kỳ N đi theo thứ tự `Mo → DaChotNam → DaChotTon`; không nhảy bước.
- **BR-KP-03 – Chốt năm**: chỉ khi hôm nay > 31/12/N và kỳ đơn từ (`KyLuong`) tháng 12/N đã `DaChotCong`. Ghi ảnh chụp `KyPhepNamNhanVien` cho mọi NV có bút toán `NamPhep = N`. Không ghi bút toán.
- **BR-KP-04** – Sau chốt năm, **điều chỉnh tay** (`dieuChinhSoDuNghi`) vào `NamPhep = N` bị chặn (mã mới); vẫn cho phép bút toán phát sinh từ đơn (dùng / hoàn tồn).
- **BR-KP-05 – Chốt tồn**: chỉ khi hôm nay > `HanTon` và kỳ `DaChotNam`. Mỗi NV có khả dụng `NamPhep = N` > 0 ⇒ bút toán **`QuyDoiTienPhepTon` (−khả dụng)**, khóa `MaNguon = QDT:{N}`; cập nhật `TonDaDung`, `TonQuyDoiTien` trong ảnh chụp; gắn `KyLuongQuyDoiId` = kỳ lương HR chọn (phải đang mở).
- **BR-KP-06** – NV được gia hạn tồn riêng (bút toán có `NgayHetHan` > `HanTon`, Q-4C-05) ⇒ bỏ qua khi chốt tồn, liệt kê riêng trong màn xem trước; quy đổi khi HR chốt bổ sung sau hạn riêng.
- **BR-KP-07 – Mở lại chốt tồn**: chỉ khi `KyLuongQuyDoi` chưa `DaKhoa`; lý do bắt buộc; đảo các bút toán `QDT:{N}` bằng `DieuChinh` có `ButToanGocId`; ghi nhật ký kiểm toán; kỳ về `DaChotNam`. Mở lại chốt năm chỉ khi chưa chốt tồn.
- **BR-KP-08** – Chốt chạy lặp an toàn: khóa `MaNguon` + trạng thái kỳ; mỗi NV một giao dịch con trong một lần chốt *(Đề xuất: toàn bộ một giao dịch nếu ≤ 500 NV)*.
- **BR-KP-09** – Nghỉ bù không ghi bút toán khi chốt; ảnh chụp ghi `GioBuQuyDoi`, `GioBuDaDung`, `GioBuChuyenTien` phát sinh trong năm N (D2).

### 4.2 Quy tắc thay thế

| Quy tắc cũ | Nội dung mới |
|---|---|
| PRD #5 / BR-CN-02 (job hủy tồn 01/04) | Job **không** hủy; từ ngày > `HanTon` mà kỳ chưa `DaChotTon` ⇒ job ghi nhắc **W7010** cho HR (mỗi ngày một lần, Dashboard). Phép tồn quá hạn đã bị loại khỏi phân bổ theo ngày nghỉ (BR-PN-06 – giữ nguyên) nên NV không dùng được trong lúc chờ |
| BR-CN-03 (hoàn vào tồn quá hạn ⇒ hủy ngay) | Kỳ chưa chốt tồn: chỉ `HoanLai` – phần này sẽ được quy đổi khi chốt. Kỳ đã chốt tồn: `HoanLai` + `QuyDoiTienPhepTon` bổ sung, gắn kỳ lương đang mở tại thời điểm hoàn |
| 02 §9 bước 4 | Thay bằng bước "nhắc chốt tồn" |

### 4.3 Giữ nguyên
BR-CN-01 (không bút toán chuyển), BR-PN-05/06 (trừ tồn trước, tồn chỉ cho ngày ≤ hạn), BR-CN-04 (đơn vắt năm), nghỉ việc (`ThanhToanNghiViec` đưa tồn về 0 – NV nghỉ việc trước chốt tồn không có gì để quy đổi), toàn bộ BR-NB.

## 5. Luồng

### 5.1 Trạng thái kỳ
```mermaid
stateDiagram-v2
    [*] --> Mo: Job cấp phép năm N (01/01/N)
    Mo --> DaChotNam: HR chốt năm (sau 31/12/N, tháng 12 đã chốt công)
    DaChotNam --> Mo: HR mở lại (lý do)
    DaChotNam --> DaChotTon: HR chốt tồn (sau HanTon) – ghi QuyDoiTienPhepTon
    DaChotTon --> DaChotNam: HR mở lại (kỳ lương nhận chưa khóa, lý do) – đảo bút toán
    DaChotTon --> [*]
```

### 5.2 Dòng thời gian một năm phép
```mermaid
flowchart LR
  A["01/01/N: job cấp phép N, tạo kỳ N"] --> B["Trong năm N: dùng phép N"]
  B --> C["01/01/N+1: job cấp phép N+1; phép N còn lại = tồn"]
  C --> D["Tháng 01/N+1: HR chốt năm N (ảnh chụp)"]
  D --> E["01/01–31/03/N+1: đơn trừ tồn trước"]
  E --> F["Sau 31/03/N+1: tồn ngừng được phân bổ; job nhắc W7010"]
  F --> G["HR chốt tồn: QuyDoiTienPhepTon → kỳ lương M6"]
```

### 5.3 Chốt tồn
```mermaid
sequenceDiagram
  actor HR
  participant S as KyPhepNamService
  participant L as SoDuNghi
  HR->>S: xemTruocChotKyPhep(N, CHOT_TON)
  S->>L: khả dụng NamPhep = N theo NV (trừ NV gia hạn riêng)
  S-->>HR: bảng NV × tồn chuyển / đã dùng / sẽ quy đổi
  HR->>S: chotTonPhep(N, rowVersion, kyLuongId)
  S->>S: kiểm DaChotNam, hôm nay > HanTon, kỳ lương mở
  S->>L: QuyDoiTienPhepTon (−) khóa QDT:{N}
  S->>S: cập nhật ảnh chụp, TrangThai = DaChotTon
  S-->>HR: N7022
```

## 6. Dữ liệu (Đề xuất – migration ở 4B)

### 6.1 `KyPhepNam`

| Cột | Kiểu | Ghi chú |
|---|---|---|
| `Id` | int PK | |
| `Nam` | int, unique | 2000–2100 |
| `TrangThai` | `TrangThaiKyPhep` (int) | `Mo` 1 · `DaChotNam` 2 · `DaChotTon` 3 |
| `HanTon` | date | Mặc định từ `PHEP_TON_HAN` lúc tạo kỳ; HR sửa được khi còn `Mo` / `DaChotNam` |
| `ThoiDiemChotNam`, `NguoiChotNamId` | datetime2?, int? | |
| `ThoiDiemChotTon`, `NguoiChotTonId` | datetime2?, int? | |
| `KyLuongQuyDoiId` | int? FK `KyLuong` | Kỳ nhận khoản quy đổi |
| `GhiChu` | nvarchar(500)? | Lý do mở lại gần nhất |
| `RowVersion` | rowversion | |

### 6.2 `KyPhepNamNhanVien` (ảnh chụp, unique (`KyPhepNamId`, `NhanVienId`))

| Nhóm | Cột (decimal(5,1), ngày; nghỉ bù decimal(6,2), giờ) |
|---|---|
| Phép (ghi khi chốt năm) | `DinhMuc`, `DaCap`, `DaDung`, `TonChuyen` |
| Phép (ghi khi chốt tồn) | `TonDaDung`, `TonQuyDoiTien` |
| Nghỉ bù trong năm N | `GioBuQuyDoi`, `GioBuDaDung`, `GioBuChuyenTien` |

### 6.3 Thay đổi khác
- `LoaiButToanNghi.QuyDoiTienPhepTon = 11` (thêm cuối enum; giữ `HuyPhepTon = 6` cho dữ liệu cũ / ngoại lệ HR).
- Không cần tham số mới (dùng `PHEP_TON_HAN`).

## 7. API dự kiến (Planned – quyền `PHEP.QUAN_LY`)

| Operation | Loại | Input | Output | Lỗi |
|---|---|---|---|---|
| `danhSachKyPhepNam` | Query | – | `[KyPhepNam!]!` (kèm số NV, tổng tồn, tổng quy đổi) | – |
| `xemTruocChotKyPhep` | Query | `nam: Int!`, `buoc: BuocChotKyPhep!` (`CHOT_NAM` / `CHOT_TON`) + paging | dòng NV × số liệu; cảnh báo NV gia hạn riêng | E7029 |
| `chotNamPhep` | Mutation | `nam`, `rowVersion` | `KyPhepNam` | E7029, E7032 (tháng 12/N chưa chốt công), `DU_LIEU_DA_THAY_DOI` |
| `chotTonPhep` | Mutation | `nam`, `rowVersion`, `kyLuongId` | `KyPhepNam` | E7029, E7005 (kỳ lương không mở) |
| `moLaiKyPhep` | Mutation | `nam`, `rowVersion`, `lyDo` | `KyPhepNam` | E7026 (thiếu lý do), E7030 (kỳ lương đã khóa) |
| `capNhatHanTonKyPhep` | Mutation | `nam`, `rowVersion`, `hanTon` | `KyPhepNam` | E7029 |

Mã thông báo đề xuất (số kế tiếp còn trống sau 4A):
- **E7029** – Kỳ phép năm không ở trạng thái cho phép thao tác này (sai bước / chưa tới ngày).
- **E7030** – Không mở lại được: kỳ lương nhận khoản quy đổi đã khóa.
- **E7031** – Kỳ phép năm đã chốt, không điều chỉnh số dư năm phép này được (BR-KP-04).
- **E7032** – Kỳ đơn từ tháng 12/{nam} chưa chốt công, chưa chốt năm phép được.
- **N7022** – Đã chốt kỳ phép năm {nam}. **N7023** – Đã mở lại kỳ phép năm {nam}.
- **Q7010** – Chốt năm phép {nam}? **Q7011** – Quy đổi {soNgay} ngày phép tồn của {soNv} nhân viên vào kỳ lương {ky}?
- **W7010** – Phép tồn năm {nam} đã quá hạn {hanTon} nhưng chưa chốt.

Hợp đồng M6: `tongHopNghiVaOTThang` thêm cột **ngày phép tồn quy đổi tiền** (Σ `QuyDoiTienPhepTon` gắn kỳ lương) theo NV.

## 8. Màn hình (Đề xuất – theo khuôn 05)
- Tab thứ 4 **"Kỳ phép năm"** trong Cấu hình nghỉ phép: bảng kỳ (năm, trạng thái badge, hạn tồn, số NV, tổng tồn, tổng quy đổi, người / ngày chốt), thao tác theo trạng thái.
- Trang **xem trước chốt** (`don-tu/cau-hinh/ky-phep/:nam/chot`): `WinDataTable` NV × số liệu, khung "Trước khi lưu" tóm tắt tổng, chọn kỳ lương (chốt tồn), nút chốt ⇒ `WinDialog` Q7010 / Q7011; xuất Excel.
- Mở lại: `WinDialog` có ô lý do bắt buộc.
- Dashboard HR: thẻ nhắc W7010.

## 9. Ví dụ số (tự kiểm)
NV A, định mức 12, cấp đủ 2026; dùng 8 ngày trong 2026.
1. 31/12/2026: khả dụng `NamPhep 2026` = 12 − 8 = **4**.
2. 01/01/2027: job cấp 12 ngày 2027 ⇒ A có tồn 2026 = 4 (hạn 31/03/2027) + phép 2027 = 12.
3. 05/01/2027: HR chốt năm 2026 ⇒ ảnh chụp `DinhMuc 12, DaCap 12, DaDung 8, TonChuyen 4`.
4. 10/02/2027: đơn nghỉ 1 ngày ⇒ trừ tồn trước: tồn còn **3**, phép 2027 vẫn 12.
5. 02/04/2027: HR chốt tồn, chọn kỳ lương 04/2027 ⇒ `QuyDoiTienPhepTon −3`; ảnh chụp `TonDaDung 1, TonQuyDoiTien 3`. Kiểm: 1 + 3 = 4 = `TonChuyen` ✔.
6. 20/04/2027: đơn ngày 10/02 bị hủy (HR, kỳ tháng 02 đã mở lại) ⇒ `HoanLai +1` vào tồn 2026 đã chốt ⇒ `QuyDoiTienPhepTon −1` bổ sung vào kỳ lương 04/2027; `TonDaDung 0, TonQuyDoiTien 4` ✔.

## 10. Tác động đến tài liệu đã duyệt (✅ đã đồng bộ 2026-12-24)

| Tài liệu | Chỗ cần sửa |
|---|---|
| PRD | §11.1 #5 (hủy ⇒ quy đổi tiền), §6.2, §6.6, §9.2 (API) |
| 01 | FR-PN-03 (thay); thêm FR-PN-07 chốt năm, FR-PN-08 chốt tồn / mở lại; UC mới; bảng BR thêm BR-KP |
| 02 | §3.1 (bút toán `QuyDoiTienPhepTon`), §9 bước 4, mục mới "Kỳ phép năm", §10 ngoại lệ |
| 03 | 2 bảng mới, enum `TrangThaiKyPhep`, giá trị enum 11 |
| 04 | 6 operation, mã E7029–E7032, N7022–N7023, Q7010–Q7011, W7010; cột M6 |
| 05 | Tab Kỳ phép năm, trang xem trước chốt, thẻ Dashboard |
| 06 | Task B4B.x (entity + migration + service), F4B.x (tab + trang chốt) |
| 07 | TC mới (mục 12) |

## 11. Câu hỏi còn mở

| ID | Câu hỏi | Mức | Đề xuất |
|---|---|---|---|
| Q-KP-01 | Đơn giá quy đổi: lương HĐ tại ngày chốt tồn, hay bình quân 6 tháng liền kề (như NĐ 145 Đ.67 cho trường hợp thôi việc)? | High | Bình quân 6 tháng – nhất quán với thanh toán khi nghỉ việc (M6) |
| Q-KP-02 | Khoản quy đổi có tính thuế TNCN, có đóng BHXH không? | High | Chịu thuế TNCN, không tính BHXH – **pháp chế / kế toán xác nhận** |
| Q-KP-03 | Có trần số ngày được chuyển tồn / được quy đổi không? | Medium | Không trần ở bản đầu; nếu cần thêm tham số `PHEP_TON_TOI_DA` |
| Q-KP-04 | Chốt tồn chỉ HR, hay cần GM duyệt (vì phát sinh tiền)? | Medium | HR chốt; GM thấy qua duyệt bảng lương M6 |
| Q-KP-05 | Dữ liệu go-live (Q-4C-19): tạo kỳ năm trước go-live ở trạng thái nào? | Low | Tạo kỳ N−1 `DaChotNam` từ số dư đầu kỳ |

## 12. Tình huống kiểm thử

| ID | Tình huống | Kỳ vọng |
|---|---|---|
| TC-KP-01 | Job cấp phép năm N chạy 2 lần | Đúng một `KyPhepNam` N |
| TC-KP-02 | Chốt năm khi tháng 12 chưa chốt công | E7032, không ghi ảnh chụp |
| TC-KP-03 | Chốt năm hợp lệ | Ảnh chụp khớp sổ cái; không có bút toán mới |
| TC-KP-04 | Điều chỉnh tay `NamPhep = N` sau chốt năm | E7031 |
| TC-KP-05 | Chốt tồn trước `HanTon` | E7029 |
| TC-KP-06 | Chốt tồn hợp lệ (ví dụ §9) | −3 ngày `QDT:2026`, kỳ lương gắn đúng; chạy lại không ghi thêm |
| TC-KP-07 | NV gia hạn tồn riêng | Bị bỏ qua, có trong danh sách riêng |
| TC-KP-08 | Hoàn đơn vào tồn sau chốt tồn | `HoanLai` + `QuyDoiTienPhepTon` bổ sung vào kỳ lương đang mở |
| TC-KP-09 | Mở lại khi kỳ lương đã khóa | E7030 |
| TC-KP-10 | Mở lại hợp lệ | Bút toán `QDT` bị đảo, kỳ về `DaChotNam`, có nhật ký |
| TC-KP-11 | Quá hạn chưa chốt | Job ghi W7010; NV không dùng được tồn quá hạn |
| TC-KP-12 | NV nghỉ việc trước chốt tồn | Không có dòng quy đổi (đã thanh toán khi nghỉ việc) |
| TC-KP-13 | Không có quyền `PHEP.QUAN_LY` | Bị chặn ở mọi mutation |

## 13. Rủi ro

| Rủi ro | Mức | Giảm thiểu |
|---|---|---|
| HR quên chốt tồn ⇒ NV chậm nhận tiền | Medium | W7010 hằng ngày trên Dashboard |
| Lệch ảnh chụp với sổ cái sau khi mở lại kỳ đơn | Medium | Ảnh chụp tính lại khi chốt lại; báo cáo luôn đọc sổ cái |
| Quy đổi tiền khi chính sách / pháp chế chưa xác nhận | High | Chặn UAT tới khi có Q-KP-01, Q-KP-02 |
