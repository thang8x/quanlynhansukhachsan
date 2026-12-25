# Phân tích bổ sung – Chốt công, đối soát công, lỗi công, bổ sung nghỉ phép & tăng ca (M5 ↔ M4)

| Thuộc tính | Giá trị |
|---|---|
| Module | M5 – Ca xoay vòng & Chấm công (liên kết M4 – Nghỉ phép, Nghỉ bù & Tăng ca) |
| Chức năng | Chốt công · Đối soát công · Xử lý lỗi công · Bổ sung nghỉ phép (đơn hồi tố) · Bổ sung tăng ca (phiếu lập sau) |
| Mã tài liệu | M5-BA-02 |
| Ngày | 2026-12-25 |
| Trạng thái | **Đã duyệt (2026-12-25)** – Q-M5-28..35 theo đề xuất BA; đã áp vào 01, 02, 04, 05, 06, 07, README |
| Người thực hiện | Claude (skill `business-analyze`) |
| Phạm vi khảo sát | Code M4 trên nhánh `develop` (chưa commit 4B–4F), tài liệu `docs/module-5/` đã duyệt G1–G4 |
| Liên quan | [khai-quat-chuc-nang-m5.md](khai-quat-chuc-nang-m5.md), [02](../02-thiet-ke-nghiep-vu.md), [04](../04-thiet-ke-api.md), [module-4/02](../../module-4/02-thiet-ke-nghiep-vu.md) |

Ký hiệu: **Đã xác minh** (code), **Theo tài liệu** (M5 đã duyệt), **Đề xuất** (BA, chờ duyệt). Không sửa code / DB.

## 1. Kết luận rà soát độ phủ

| Chủ đề | Đã cover trong bộ M5 đã duyệt? | Thiếu |
|---|---|---|
| Chốt công | **Có** – 02 §7.3, 04 §6, 05 §3.10, TC-BC-05..09 | (1) **Sai mã**: tài liệu ghi E7024 cho "việc dở M4", code là `KY_DON_TU_CON_VIEC_DO` = **E7021** (E7024 là lỗi tệp nhập số dư). (2) Chưa giữ cảnh báo **W7004** (đơn thiếu giấy tờ) của chốt M4. (3) Chưa nêu xử lý sai sót **sau** chốt khi lương đã khóa. (4) Chưa xử lý chốt khi còn trong hạn lập phiếu OT bổ sung |
| Đối soát công | **Một phần** – chỉ có cảnh báo dòng bảng công (02 §7.1) và khối "điều kiện chốt" | Chưa có **quy trình / báo cáo đối soát** bảng công ↔ nguồn (M4 đơn nghỉ, phiếu OT, sổ phép; M5 lịch, log) |
| Lỗi công | **Rải rác** – trạng thái `ThieuCham` / `VangKhongPhep`, W8040 / W8041, giải trình, nhập tay | Chưa có **danh mục lỗi công thống nhất** (dấu hiệu → nguyên nhân → ai xử lý → công cụ M4/M5 → ảnh hưởng chốt). Thiếu trường hợp "có đơn nghỉ đã duyệt nhưng vẫn quẹt thẻ đủ công" |
| Bổ sung nghỉ phép (đơn hồi tố) | **Gián tiếp** – hook tính lại khi đơn M4 duyệt / hủy (02 §4.6, TC-CC-06/07) | Chưa mô tả luồng "vắng → bổ sung đơn", điểm vào từ ngày công, giới hạn thời gian theo kỳ, quan hệ với giải trình |
| Bổ sung tăng ca (phiếu lập sau) | **Gián tiếp** – OT phát sinh chưa phiếu, W8040, nút lập phiếu điền sẵn (02 §4.3, 05 §3.5) | Chưa xử lý **giới hạn 3 ngày lập phiếu** của M4 khi log import trễ; chưa nêu trần OT với phiếu bổ sung |
| Liên kết M4 | Có cho nguồn lịch, giờ thực tế, chốt hợp nhất | Thiếu bảng tổng hợp **điểm chạm M4** cho các luồng bổ sung / đối soát (§2) |

## 2. Hành vi M4 hiện có liên quan (*Đã xác minh*)

| # | Hành vi | Bằng chứng | Hệ quả cho M5 |
|---|---|---|---|
| M4-1 | Đơn nghỉ **hồi tố** được phép: `TuNgay < hôm nay` ⇒ lý do bắt buộc (`LY_DO_BAT_BUOC`) + cảnh báo **W7002**. Không giới hạn số ngày lùi; chỉ yêu cầu **kỳ còn mở** (`DamBaoKyMoAsync` ⇒ E7005) | `NghiPhep/Don/KiemTraDonNghi.cs` (dòng ~68–83) | Bổ sung nghỉ phép làm được tới khi chốt kỳ |
| M4-2 | Đơn hộ: người có `DON.TAO` B / T lập đơn cho NV (`nguoiLapId`) | `DonNghiPhepService`, seed `VaiTroMacDinh` | TBP / HR lập đơn bổ sung thay NV |
| M4-3 | Hủy đơn đã duyệt có ngày đã qua: chỉ người có `DON.DUYET` với NV và không phải người gửi; rút ngắn: `DON.DUYET`, kỳ mở | `Don/QuyenDonNghi.cs` `Tinh()` | Xử lý LC-09 (có đơn nhưng vẫn đi làm) |
| M4-4 | Phiếu OT lập muộn nhất **`OT_PHIEU_SAU_SO_NGAY` = 3 ngày** sau ngày OT ⇒ E7011 `PHIEU_OT_QUA_HAN_LAP`; kỳ phải mở | `TangCa/PhieuOTService.cs` `KiemTraAsync` (~dòng 110) | Ràng buộc chính cho bổ sung tăng ca |
| M4-5 | Phiếu OT vẫn kiểm trần tháng / năm / ngày (E7013–E7015) và trùng giờ (E7016) khi lập | `PhieuOTService`, `TranOT.cs` | Phiếu bổ sung có thể bị chặn dù NV đã làm thật |
| M4-6 | Xác nhận giờ OT chỉ khi đã tới ngày OT, kỳ mở; ghi phân đoạn + quy đổi nghỉ bù | `TangCa/DuyetPhieuOTService.cs` `XacNhanGioAsync` | Nơi cắm W8020 / gợi ý giờ (D-M5-05) |
| M4-7 | Chốt kỳ: kỳ không `Mo` ⇒ `DON_SAI_TRANG_THAI` (E7006); còn đơn / phiếu chờ duyệt hoặc phiếu chưa xác nhận giờ ⇒ **E7021** (`chiTiet` = [số chờ duyệt, số chưa xác nhận]); thiếu giấy tờ ⇒ **W7004** không chặn; khóa ứng dụng theo kỳ | `ChotKy/KyDonTuService.cs` `ChotAsync` | 02 §7.3 phải dùng E7021, giữ W7004 |
| M4-8 | Mở khóa: chỉ từ `DaChotCong` (E7006), lý do bắt buộc (E7026), ghi audit | `KyDonTuService.MoKhoaAsync` | Đúng như 02 §7.4 |
| M4-9 | Tổng hợp tháng nghỉ / OT (`tongHopNghiVaOTThang`) và báo cáo OT (`tongHopGioOT`) đã có | `ChotKy/TongHopThangService.cs` | Là **nguồn đối chiếu** cho cột nghỉ / OT của bảng công |

## 3. Danh mục lỗi công (LC) và cách xử lý *(Đề xuất)*

"Lỗi công" = ngày công / dòng bảng công lệch thực tế, cần người xử lý trước khi chốt.

| Mã | Dấu hiệu trên hệ thống | Nguyên nhân thường gặp | Ai xử lý | Công cụ | Ảnh hưởng chốt |
|---|---|---|---|---|---|
| LC-01 | `ThieuCham` (1 log) | Quên quẹt vào / ra; máy lỗi | NV gửi, TBP duyệt | **Giải trình** (M5) ; TBP **nhập tay** nếu NV quá hạn | Cảnh báo W8052 (xác nhận được) |
| LC-02 | `VangKhongPhep` nhưng NV thực tế nghỉ có lý do | Quên gửi đơn nghỉ | NV / TBP (đơn hộ), TBP duyệt | **Đơn nghỉ hồi tố** (M4, §4) – không dùng giải trình | Không chặn; bảng công tính vắng nếu không bổ sung |
| LC-03 | `VangKhongPhep` nhưng NV thực tế có làm (ngoài khách sạn, đào tạo, công tác) | Không có log | NV giải trình / TBP nhập tay | Giải trình với giờ vào + ra; **công tác** chưa có loại riêng ⇒ Q-M5-30 | Không chặn |
| LC-04 | `DiMuon` / `VeSom` có lý do chính đáng (được phép) | Việc công, sự cố | NV giải trình, TBP duyệt | Giải trình (ghi log giờ đề nghị ⇒ phút = 0) | Không chặn (không giảm công – Q-M5-05) |
| LC-05 | Có mặt ngày nghỉ / không lịch (W8041) | (a) lịch sai; (b) làm thêm thật; (c) đổi ca ngoài hệ thống | TBP | (a), (c): **sửa lịch** (ngày qua: HR + lý do); (b): **phiếu OT bổ sung** (M4, §5) | Cảnh báo |
| LC-06 | Làm ca ngày lễ chưa phiếu OT lễ (W8040) | TBP chưa lập phiếu | TBP | Phiếu OT `laLamLeTrongCa` (M4) điền sẵn từ lịch | Cảnh báo W8052 |
| LC-07 | `GioOTPhatSinh` > 0 không phiếu | Ở lại sau ca | TBP | Phiếu OT bổ sung nếu được giao việc; nếu không ⇒ bỏ qua (không trả – PRD §5.5) | Không chặn; hiện cột "OT chưa phiếu" |
| LC-08 | Phiếu OT đã duyệt, giờ quét không khớp / không log (W8020 / W8021) | Làm ít hơn đăng ký; không quẹt | TBP | Xác nhận giờ theo thực tế + ghi chú; hoặc **hủy phiếu** (M4) | E7021 nếu chưa xác nhận giờ |
| LC-09 | **Có đơn nghỉ cả ngày đã duyệt nhưng log đủ vào / ra** | NV đi làm lại, không hủy đơn | TBP | **Rút ngắn / hủy đơn** (M4-3) ⇒ hoàn số dư ⇒ ngày công tính theo log | **Chưa cover** ⇒ đề xuất cảnh báo mới (W-mới-1), hiện trong đối soát ĐS-06 |
| LC-10 | NV xoay ca thiếu dòng lịch ngày làm việc | TBP chưa xếp / NV mới | TBP (tương lai), HR (quá khứ) | Phân ca hồi tố (HR + lý do) | Cảnh báo W8052 |
| LC-11 | Log sai NV / sai ngày trong tệp | Lỗi xuất máy chấm công | HR | Import lại tệp sửa (ghi đè theo NV + ngày) | – |
| LC-12 | Ca đêm: log ra rơi ngoài cửa sổ ⇒ `ThieuCham` | Ở lại rất muộn | NV / TBP | Giải trình; nếu làm thêm ⇒ phiếu OT | Như LC-01 |
| LC-13 | Log sau ngày nghỉ việc / trước ngày vào làm | Dữ liệu máy | HR | Import báo L06, bỏ dòng | – |
| LC-14 | Dữ liệu đổi sau khi TBP đã xác nhận | Đơn / phiếu / giải trình mới | TBP | Xác nhận lại (tự hủy – 02 §7.2) | Chặn trước hạn (E8051) |
| LC-15 | Phát hiện sai **sau khi đã chốt công** | – | HR | Lương chưa khóa: **mở khóa** ⇒ sửa ⇒ chốt lại. Lương đã khóa (`DaKhoa`): **điều chỉnh vào kỳ sau** (M6) ⇒ Q-M5-31 | – |

Nguyên tắc chung (*Đề xuất*, nhất quán D-M5-04):
- Không sửa trực tiếp kết quả ngày công.
- Lỗi về **giờ** sửa qua log (giải trình / nhập tay).
- Lỗi về **lý do vắng** sửa qua đơn nghỉ M4.
- Lỗi về **lịch** sửa qua lịch.
- Lỗi về **giờ làm thêm** sửa qua phiếu OT M4.

## 4. Bổ sung nghỉ phép (đơn hồi tố) *(Đề xuất trên nền M4-1..M4-3)*

```mermaid
sequenceDiagram
  participant NV
  participant M5 as M5 Công của tôi
  participant M4 as M4 Đơn nghỉ
  participant TBP
  participant ENG as M5 Engine
  NV->>M5: Thấy ngày 05 "Vắng không phép"
  M5->>M4: Nút "Bổ sung đơn nghỉ" (mở form, điền sẵn ngày 05)
  NV->>M4: Gửi đơn hồi tố (lý do bắt buộc, W7002)
  TBP->>M4: Duyệt (trừ số dư như đơn thường)
  M4-->>ENG: INgayCongThayDoi (sau commit)
  ENG->>ENG: Tính lại ngày 05 ⇒ NghiPhep
  ENG-->>TBP: Hủy xác nhận bảng công bộ phận (nếu đã xác nhận)
```

| # | Quy tắc | Nguồn |
|---|---|---|
| NP-01 | Đơn hồi tố **giữ nguyên quy tắc M4**: lý do bắt buộc, W7002, kiểm số dư / trùng / giới hạn, kỳ mở. M5 không thêm quy tắc chặn | M4-1 |
| NP-02 | Thời hạn bổ sung = **đến khi chốt kỳ**. Sau chốt ⇒ E7005; phải mở khóa (LC-15) | M4-1, 02 §7.3 |
| NP-03 | Điểm vào: ngày `VangKhongPhep` / `ThieuCham` trong **Công của tôi** có nút "Bổ sung đơn nghỉ" (NV); bảng chấm công ngày có "Lập đơn nghỉ hộ" (TBP – `DON.TAO` B) | Đề xuất – 05 §3.7, §3.9 |
| NP-04 | Ngày đã có giải trình **chờ duyệt** mà NV gửi đơn nghỉ cả ngày ⇒ cho gửi, cảnh báo; khi đơn được duyệt, giải trình chờ tự hủy (lý do hệ thống) | Đề xuất ⇒ Q-M5-29 |
| NP-05 | Đơn hồi tố cả ngày cho ngày **đã có log đủ** ⇒ cảnh báo W-mới-1 khi xem trước đơn (không chặn – có thể NV quẹt rồi về) | Đề xuất ⇒ Q-M5-28 |
| NP-06 | Lịch: ngày quá khứ có ca + đơn hồi tố ⇒ **không tự xóa ca**; engine ưu tiên đơn (02 §4.4 #3); RB-03 không áp cho ngày đã qua | Theo tài liệu 02 §11 |
| NP-07 | Bảng công: cột nghỉ lấy từ `DonNghiPhepNgay` đã duyệt – khớp `tongHopNghiVaOTThang` (ĐS-02) | M4-9 |

## 5. Bổ sung tăng ca (phiếu OT lập sau sự kiện) *(Đề xuất trên nền M4-4..M4-6)*

| # | Quy tắc | Nguồn |
|---|---|---|
| OT-01 | Phiếu bổ sung là **phiếu OT bình thường** (duyệt 1–2 cấp, kiểm trần, trùng giờ, xác nhận giờ). M5 không tạo loại phiếu riêng | M4-4..6 |
| OT-02 | Điểm vào: ngày công có `GioOTPhatSinh` chưa phiếu / có mặt ngày nghỉ / làm lễ ⇒ nút "Lập phiếu OT bổ sung" điền sẵn NV, ngày, giờ = phần giờ quét ngoài ca | 05 §3.5, §3.7 |
| OT-03 | **Hạn 3 ngày** (`OT_PHIEU_SAU_SO_NGAY`) vẫn áp dụng. Rủi ro: log import trễ > 3 ngày ⇒ không lập được phiếu dù NV làm thật | M4-4 ⇒ **Q-M5-32** |
| OT-04 | Đề xuất xử lý OT-03: HR (`DON.TAO` T) được lập phiếu **quá hạn** khi kỳ còn mở, bắt buộc lý do, cảnh báo W (giữ chặn với TBP / NV). Phương án thay thế: tăng tham số lên 7 ngày | Đề xuất ⇒ Q-M5-32 |
| OT-05 | Phiếu bổ sung vượt trần tháng / năm ⇒ **vẫn chặn** (BLLĐ Đ.107 – không hợp thức hóa vượt trần); phần giờ đã làm hiện ở cột "OT chưa phiếu" để HR xử lý ngoài hệ thống | Đề xuất ⇒ Q-M5-33 |
| OT-06 | Phiếu bổ sung có ngày OT đã qua ⇒ sau duyệt, TBP xác nhận giờ **ngay** (không phải chờ), gợi ý theo giờ quét (`goiYGioOT`) | M4-6, 04 §2.3 |
| OT-07 | Bảng công: giờ OT lấy từ `PhieuOTPhanDoan` đã xác nhận – khớp `tongHopGioOT` (ĐS-03) | M4-9 |

## 6. Đối soát công *(Đề xuất – bổ sung mới)*

Đối soát = so bảng công với dữ liệu nguồn ngay trước khi TBP xác nhận và trước khi HR chốt. Chạy trên dữ liệu đã tổng hợp, chỉ đọc.

| Mã | Kiểm tra | Nguồn so | Mức |
|---|---|---|---|
| ĐS-01 | Mỗi ngày có ca làm (đã công bố) trong khoảng làm việc của NV phải có `NgayCong` (ngày ≤ hôm qua) | `LichLamViec` ↔ `NgayCong` | Lỗi hệ thống ⇒ tự tính lại; còn lệch ⇒ chặn chốt |
| ĐS-02 | Cột nghỉ (phép / bù / VR có lương / KL / ốm-TS) = Σ `DonNghiPhepNgay` đã duyệt trong kỳ = `tongHopNghiVaOTThang` | M4 | Lệch ⇒ chặn chốt (phải bằng 0) |
| ĐS-03 | Cột OT 150 / 200 / 300 / đêm = Σ `PhieuOTPhanDoan` đã xác nhận = `tongHopGioOT` | M4 | Lệch ⇒ chặn chốt |
| ĐS-04 | Công phép năm của kỳ = Σ bút toán `Tru` − `HoanLai` của đơn phép trong kỳ (sổ `SoDuNghi`) | M4 sổ bút toán | Lệch ⇒ cảnh báo, chi tiết theo đơn |
| ĐS-05 | Phiếu OT đã xác nhận mà giờ xác nhận lệch giờ quét > 5' (W8020) | M4 ↔ M5 | Danh sách – xem lại |
| ĐS-06 | Ngày có đơn nghỉ cả ngày đã duyệt nhưng log đủ (LC-09) | M4 ↔ M5 | Cảnh báo |
| ĐS-07 | Còn `ThieuCham`, `VangKhongPhep`, OT chưa phiếu, làm lễ chưa phiếu, thiếu lịch | M5 | Cảnh báo (W8052) |
| ĐS-08 | Công thực tế + nghỉ + lễ > công chuẩn + 2 | M5 | Cảnh báo |

Kết quả gồm danh sách dòng: mã ĐS, NV, ngày (nếu có), giá trị bảng công, giá trị nguồn, gợi ý xử lý (liên kết tới màn tương ứng), mức chặn / cảnh báo.

**API đề xuất** (chưa có trong 04 – cần bổ sung khi duyệt):

| Tên đề xuất | Loại | Mục đích | Quyền |
|---|---|---|---|
| `doiSoatBangCong(nam, thang, boPhanId)` | Query | Trả danh sách dòng đối soát + tổng theo mã | `BANG_CONG.XEM` B / T |
| `xuatDoiSoatBangCong(nam, thang, boPhanId)` | Query → `TepXuat` | Xuất Excel cho Kế toán | `BANG_CONG.XEM` T |

`trangThaiBangCong.dieuKienChot` (04 §1) thêm các dòng ĐS-01..03 (chặn) và ĐS-04..08 (cảnh báo).

## 7. Chốt công – điều chỉnh so với 02 §7.3 *(Đề xuất)*

| # | Điều kiện | Mã | Thay đổi |
|---|---|---|---|
| 1 | Kỳ `Mo` | E7006 | Giữ |
| 2 | Đơn / phiếu M4 chờ duyệt, phiếu chưa xác nhận giờ | **E7021** (sửa từ E7024) | Sửa mã trong 02 §7.3, 04 §6, 07 TC-BC-05, README D-M5-08 |
| 3 | Đổi ca / giải trình chờ | E8050 | Giữ |
| 4 | Bộ phận chưa xác nhận | E8051 / lý do khi quá hạn | Giữ |
| 5 | **Đối soát ĐS-01..03 lệch** | E-mới | **Thêm** |
| 6 | Cảnh báo (ĐS-04..08, W7004 thiếu giấy tờ, **còn trong hạn lập phiếu OT bổ sung** cho ngày cuối kỳ) | W8052 + W7004 | **Mở rộng** – `xacNhanCanhBao` |

**Lịch chốt khuyến nghị** (*Đề xuất*):
- Ngày 1 tháng sau: import log cuối kỳ.
- Đến hết ngày 2: TBP xử lý lỗi công, lập phiếu OT bổ sung (hạn 3 ngày phủ ngày 29–31) rồi xác nhận.
- Ngày 3: HR chạy đối soát và chốt.
- Tham số `BANG_CONG_HAN_XAC_NHAN_NGAY` = 2 giữ nguyên; cảnh báo nếu HR chốt khi còn ngày trong hạn lập phiếu OT.

**Sau chốt (LC-15)**:
- Kỳ `DaChotCong`: mở khóa, sửa, chốt lại.
- Kỳ `DaKhoa` (lương đã khóa – M6): không mở khóa công. Sai sót ghi thành **điều chỉnh vào kỳ sau** (truy lĩnh / truy thu ở M6) ⇒ Q-M5-31.

## 8. Câu hỏi đã chốt (tiếp nối Q-M5-27) – theo đề xuất BA (2026-12-25)

| Mã | Câu hỏi | Mức | Đề xuất BA | Ảnh hưởng |
|---|---|---|---|---|
| Q-M5-28 | Đơn nghỉ cả ngày (kể cả hồi tố) cho ngày có log đủ vào / ra: chặn hay cảnh báo? | Medium | Cảnh báo (W-mới-1) + đối soát ĐS-06; TBP rút ngắn / hủy đơn nếu NV đi làm thật | M4 xem trước đơn, M5 |
| Q-M5-29 | Ngày có giải trình chờ mà đơn nghỉ được duyệt: giải trình xử lý thế nào? | Low | Tự hủy giải trình chờ (lý do hệ thống) | Giải trình |
| Q-M5-30 | NV đi công tác / đào tạo bên ngoài (không log): dùng giải trình hay thêm loại "Công tác" (có công, không trừ phép)? | Medium | Đợt đầu dùng giải trình (giờ ca chuẩn) hoặc nhập tay; loại "Công tác" → backlog | Engine, M4 loại nghỉ |
| Q-M5-31 | Sai sót phát hiện sau khi lương đã khóa: điều chỉnh vào kỳ sau (M6) thay vì mở khóa? | High | Có – M5 chỉ mở khóa khi kỳ `DaChotCong`; `DaKhoa` ⇒ điều chỉnh kỳ sau ở M6 | M5 / M6 |
| Q-M5-32 | Phiếu OT bổ sung quá hạn 3 ngày (log import trễ): cho HR lập quá hạn có lý do, hay tăng tham số? | **High** | HR (`DON.TAO` T) lập quá hạn khi kỳ mở, lý do bắt buộc, cảnh báo; TBP / NV giữ hạn 3 ngày. **Chạm code M4** (`PhieuOTService`) | M4 phiếu OT |
| Q-M5-33 | Phiếu OT bổ sung vượt trần OT: chặn hay cho ghi nhận? | High ⚖️ | Chặn (Đ.107); giờ vượt hiện ở "OT chưa phiếu" để HR xử lý | M4 trần OT, M6 |
| Q-M5-34 | Đối soát ĐS-01..03 lệch ⇒ chặn chốt? | Medium | Chặn (lệch là lỗi dữ liệu / hệ thống, phải xử lý trước) | Chốt |
| Q-M5-35 | Thêm query `doiSoatBangCong` / `xuatDoiSoatBangCong` và màn tab "Đối soát" trong Bảng công? | Medium | Có (thuộc đợt 5D, +1 ngày công) | 04, 05, 06 |

## 9. Thay đổi đã áp vào tài liệu (2026-12-25)

| Tài liệu | Thay đổi |
|---|---|
| 02 §7.3 | E7024 ⇒ **E7021**; thêm điều kiện 5 (ĐS-01..03) và mở rộng 6 (W7004, hạn phiếu OT); thêm §7.5 "Đối soát" (§6 tài liệu này), §7.6 "Sau chốt" (LC-15) |
| 02 mới §12 | Danh mục lỗi công LC-01..15 (§3); luồng bổ sung nghỉ phép (§4) và tăng ca (§5) |
| 01 | Thêm FR-BC-06 (đối soát), FR-CC-08 (bổ sung đơn nghỉ từ ngày công), FR-OT-03 (phiếu OT bổ sung) |
| 04 | E7024 ⇒ E7021 ở `chotBangCong`; thêm 2 query đối soát; cấp mã: W-mới-1 (log đủ trong ngày có đơn nghỉ), E-mới (đối soát lệch), W (còn hạn lập phiếu OT); `dieuKienChot` thêm dòng ĐS |
| 05 §3.7, §3.9, §3.10 | Nút "Bổ sung đơn nghỉ" / "Lập đơn nghỉ hộ" / "Lập phiếu OT bổ sung"; tab "Đối soát" trong Bảng công |
| 06 | 5D thêm task đối soát (+1 ngày); nếu duyệt Q-M5-32 thì B5C.6 thêm sửa `PhieuOTService` (M4) + test hồi quy |
| 07 | TC-BC-05 sửa mã E7021; thêm TC đối soát ĐS-01..08, TC đơn hồi tố ⇒ ngày công, TC phiếu OT bổ sung (hạn, HR quá hạn, vượt trần), TC LC-09; E2E-57 mở rộng hoặc thêm E2E-61 "Vắng → bổ sung đơn → đối soát → chốt" |
| README | D-M5-08 sửa E7024 ⇒ E7021; thêm D-M5-14 (đối soát chặn chốt), D-M5-15 (nguyên tắc sửa lỗi công theo nguồn) |
