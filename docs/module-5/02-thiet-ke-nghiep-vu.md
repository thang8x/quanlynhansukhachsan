# 02 – Thiết kế nghiệp vụ – Module 5

> Căn cứ: [01](01-dac-ta-yeu-cau.md) · [phân tích](analyze/khai-quat-chuc-nang-m5.md) · Trạng thái: **Đã duyệt G2** (2026-12-25).
> Mọi ngưỡng là tham số (03 §4). Giờ trong tài liệu là giờ địa phương; lưu trữ UTC qua `NgayGio`.

## 1. Bức tranh tổng thể

```mermaid
flowchart LR
  subgraph DanhMuc[5A Danh mục]
    CA[Ca + đoạn giờ] --> MX[Mẫu xoay vòng] --> KIP[Kíp + NV]
    DB[Định biên]
  end
  subgraph Lich[5B Lịch]
    SINH[Sinh theo mẫu / HC] --> LLV[(LichLamViec)]
    TAY[Phân tay / đổi ca] --> LLV
    RB[RangBuocLich] -.kiểm.-> TAY
    LLV --> NGUON[LichPhanCaNguon : ILichLamViecNguon]
  end
  subgraph ChamCong[5C Chấm công]
    IMP[Import Excel] --> LOG[(LogChamCong)]
    NT[Nhập tay] --> LOG
    GT[Giải trình đã duyệt] --> LOG
    LOG --> ENG[TinhNgayCong]
    LLV --> ENG
    DON[Đơn nghỉ M4] --> ENG
    ENG --> NC[(NgayCong)]
  end
  subgraph BangCong[5D Bảng công]
    NC --> TH[Tổng hợp] --> BCG[(BangCong)]
    OT[Phân đoạn OT M4] --> TH
    NGHI[Đơn nghỉ M4] --> TH
    BCG --> XN[TBP xác nhận] --> CHOT[HR chốt = KyLuong.DaChotCong]
  end
  NGUON --> M4[M4: đơn nghỉ, OT, nghỉ bù]
  NC --> GTT[GioThucTeNguon : IGioThucTeNguon] --> M4
  CHOT --> M6[M6 Lương]
```

| Thành phần | Loại | Vai trò |
|---|---|---|
| `GioCa` | Hàm thuần | Khoảng giờ thực của ca theo ngày, giờ chuẩn, giờ đêm |
| `SinhLich` | Hàm thuần | Ca của kíp theo ngày; lịch HC |
| `RangBuocLich` | Hàm thuần | RB-01…RB-11 trên tập dữ liệu đã nạp |
| `TinhNgayCong` | Hàm thuần | Ghép log → kết quả ngày công |
| `CongChuan` | Hàm thuần | Ngày công chuẩn theo PRD §7.2 |
| `CaService`, `MauXoayVongService`, `KipService`, `DinhBienService` | Service | Danh mục |
| `LichLamViecService` | Service | Sinh / phân / công bố / sửa / khóa |
| `DoiCaService`, `GiaiTrinhService` | Service | Đơn loại `DoiCa`, `GiaiTrinhChamCong`, dùng khung duyệt M4 (`QuyenDonNghi`, `LichSuDuyet`) |
| `ImportChamCongService`, `NgayCongService` | Service | Import, nhập tay, tính lại |
| `BangCongService`, `ChotKyService` | Service | Tổng hợp, xác nhận, chốt / mở khóa (mở rộng `KyDonTuService` M4) |
| `LichPhanCaNguon`, `GioThucTeNguon` | Cài đặt interface M4 | Nguồn lịch, giờ thực tế |
| `CaChamCongHangNgayJob` | Job | 01:15 hằng ngày, sau `NghiPhepHangNgayJob` |

## 2. Ca (`GioCa`)

Với ca `c` và ngày `d`:
- Mỗi đoạn `i` → khoảng `[d + bắt đầu_i, d' + kết thúc_i)`, trong đó `d' = d + 1` nếu kết thúc_i ≤ bắt đầu_i hoặc đoạn trước đã qua nửa đêm. Đoạn 2 luôn bắt đầu sau kết thúc đoạn 1.
- `B` = đầu đoạn 1, `E` = cuối đoạn cuối. Kiểm `E − B ≤ 24h` (E8003), các đoạn không chồng (E8002).
- `GioChuan = Σ (kết thúc_i − bắt đầu_i) − (NghiGiuaCaTinhCong ? 0 : PhutNghiGiuaCa/60)`.
- `GioDemChuan` = Σ phần giao các đoạn với mọi khoảng 22:00–06:00 (dùng lại hằng số `OT_DEM_TU / OT_DEM_DEN` của M4).
- Ca nghỉ (`LaCaNghi`): không có đoạn; `GioChuan = 0`.
- Cảnh báo W8001 khi `|SoCongQuyDoi − GioChuan / 8| > 0,1`.

Ví dụ:

| Ca | Đoạn | B → E | Giờ chuẩn | Giờ đêm |
|---|---|---|---|---|
| S | 06:00–14:00 | d 06:00 → d 14:00 | 8 | 0 |
| C | 14:00–22:00 | d 14:00 → d 22:00 | 8 | 0 |
| D | 22:00–06:00 | d 22:00 → d+1 06:00 | 8 | 8 |
| G | 06:00–10:00 + 17:00–21:00 | d 06:00 → d 21:00 | 8 | 0 |
| HC | 08:00–17:00, nghỉ 60' không tính công ⚖️ | d 08:00 → d 17:00 | 8 | 0 |

## 3. Lịch làm việc

### 3.1 Máy trạng thái (`TrangThaiLich` – đã có)

| Từ | Thao tác | Đến | Ai | Điều kiện |
|---|---|---|---|---|
| – | Sinh theo mẫu / phân tay | Nhap | TBP B, HR T (`LICH.QUAN_LY`) | Kỳ mở, RB ⛔ không vi phạm (phân tay) |
| – | Sinh HC (job / HR) | DaCongBo | Hệ thống, HR | NV nhóm BO |
| Nhap | Sửa / xóa | Nhap | TBP, HR | Kỳ mở |
| Nhap | `congBoLich` | DaCongBo | TBP, HR | Không còn ⛔ trong phạm vi |
| DaCongBo | Sửa / xóa (sửa sau công bố) | DaCongBo (+ `DaThayDoiSauCongBo`) | TBP ngày ≥ hôm nay; HR mọi ngày + lý do | Kỳ mở |
| DaCongBo | Duyệt đổi ca | DaCongBo (+ cờ) | TBP | 02 §5 |
| DaCongBo | Chốt kỳ | DaKhoa | HR | 02 §7.3 |
| DaKhoa | Mở khóa kỳ | DaCongBo | HR / Admin | 02 §7.4 |

Xóa dòng lịch = xóa mềm (`BaseEntity`). Dòng có `NgayCong` đã có log ⇒ xóa dòng thì xóa mềm `NgayCong`. Log được giữ; nếu sau đó phân ca lại thì tính lại.

### 3.2 Sinh theo mẫu (`SinhLich`)

```text
input: boPhanId, kipIds?, tuNgay, denNgay (≤ LICH_SINH_TOI_DA_NGAY = 62), ghiDeNhap
for kip in kips(boPhanId, kipIds):
  N = kip.Mau.SoNgayChuKy
  for nv in kip.NhanVien (đang làm, cùng bộ phận):
    for d in [max(tuNgay, nv.NgayVaoLam) .. min(denNgay, nv.NgayNghiViec ?? denNgay)]:
      thu = mod(d − kip.NgayBatDauChuKy, N) + 1        # mod không âm
      ca  = kip.Mau.ChiTiet[thu].Ca
      dong = lich(nv, d)
      if dong is null              -> THÊM (Nhap, Nguon = MauXoayVong, KipId)
      elif dong.TrangThai ≠ Nhap   -> BỎ QUA (đã công bố / khóa)
      elif dong.Nguon = PhanTay && !ghiDeNhap -> BỎ QUA
      else                          -> CẬP NHẬT ca
```

- `xemTruocSinhLich` chạy cùng thuật toán, không ghi. Trả về số dòng thêm / cập nhật / bỏ qua và danh sách ⛔ / ⚠️ sau sinh (chạy `RangBuocLich`).
- Sinh **không** chặn vì ⛔. Dòng vi phạm vẫn được ghi ở trạng thái nháp và hiện đỏ trên lưới; khi công bố thì chặn (§3.6).

### 3.3 Lịch hành chính (BO)

- Với NV nhóm BO, ngày d trong thời gian làm việc: `LichQuyUoc.PhanLoai(BO, …)` = `LamViec` ⇒ ca `LICH_HC_MA_CA`; ngược lại ⇒ `OFF`.
- Trạng thái `DaCongBo`, `Nguon = HanhChinh`.
- Không ghi đè dòng đã có (TBP đã sửa); dòng `Nguon = HanhChinh` chưa có log được cập nhật lại khi ngày lễ thay đổi.
- Job ngày `LICH_HC_NGAY_SINH` (20) sinh cho tháng sau; HR có nút sinh cho khoảng bất kỳ (kỳ mở).
- **Bổ sung 2026-12-26 (Q-M5-36…38):** ca HC có cờ `LaCaHanhChinh`. Ô của NV BO chỉ nhận HC hoặc OFF; NV xoay ca không nhận ca HC; BO ngày lễ chỉ OFF (RB-12, E8044). BO bật HC vào T7 / CN để đổi ngày nghỉ được phép; tuần ISO > 5 ngày HC ⇒ RB-13 W8043 (làm thêm thật sự lập phiếu OT M4). Ca HC không dùng trong mẫu xoay vòng (E8043).

### 3.4 Phân tay & sửa sau công bố

- `phanCaNhanVien(input: [{nhanVienId, ngay, caId | null}], lyDo?)` xử lý theo lô.
- Chạy `RangBuocLich` cho từng ô, xét cả dòng d − 1 / d + 1 hiện có. Kết quả:
  - Ô có ⛔ thì **không lưu**, trả lỗi theo ô.
  - Ô hợp lệ thì lưu (`Nguon = PhanTay`), trả kèm ⚠️.
  - Cả lô không rollback vì vài ô lỗi. FE hiển thị từng ô.
- `caId = null` ⇒ xóa dòng (xóa mềm).
- Sửa dòng `DaCongBo`:
  - Ngày < hôm nay: chỉ phạm vi T của `LICH.QUAN_LY` (TBP ⇒ E8011) và bắt buộc lý do (E7026).
  - Ghi audit, bật `DaThayDoiSauCongBo`.
  - Gọi `NgayCongService.TinhLaiAsync(nv, d)`.

### 3.5 Ràng buộc (`RangBuocLich`)

Nạp một lần cho tập NV × [tuNgay − 1, denNgay + 7]: lịch hiện có (cả nháp), ca + đoạn, đơn nghỉ đã duyệt (`DonNghiPhepNgay` M4), HĐ hiệu lực (M3), chứng chỉ, định biên, phân đoạn OT đã duyệt (M4 `TranOT`), trạng thái kỳ.

| Mã | Mức | Thuật toán | Mã TB |
|---|---|---|---|
| RB-01 | ⛔ | Khoảng [B, E) của ô d giao khoảng của ô d − 1 hoặc d + 1 | E8030 |
| RB-02 | ⛔ | `B(d) − E(d−1) < LICH_NGHI_GIUA_CA_TOI_THIEU_GIO` hoặc `B(d+1) − E(d)` (bỏ qua ca nghỉ) | E8031 |
| RB-03 | ⛔ / ⚠️ | Đơn nghỉ đã duyệt ngày d: phần nghỉ = 1 ⇒ ⛔; 0,5 ⇒ ⚠️ W8032 | E8032 / W8032 |
| RB-04 | ⛔ | d < `NgayVaoLam` hoặc d > `NgayNghiViec` | E8033 |
| RB-05 | ⛔ | Không HĐ hiệu lực phủ d | E8034 |
| RB-06 | ⚠️ | Chứng chỉ của NV có `NgayHetHan < d` (Q-M5-14) | W8035 |
| RB-07 | ⚠️ | Tuần ISO chứa d không có khoảng trống ≥ `LICH_NGHI_TUAN_TOI_THIEU_GIO` giữa các ca; hoặc tháng có < 4 ngày không ca | W8036 |
| RB-08 | ⚠️ | Giờ chuẩn ca + OT đã duyệt vượt trần tháng / năm M4 | W8037 |
| RB-09 | ⚠️ | Số người làm ca c ngày d (bộ phận làm việc) < định biên | W8038 |
| RB-10 | ⛔ | Kỳ chứa d không ở trạng thái `Mo` | E7005 (dùng lại M4) |
| RB-11 | ⛔ | Ca có bộ phận khác bộ phận làm việc của NV | E8039 |
| RB-12 | ⛔ | NV BO + ca không phải HC / OFF; NV xoay ca + ca HC; NV BO + ngày lễ + ca HC (bổ sung 2026-12-26) | E8044 |
| RB-13 | ⚠️ | NV BO có > 5 ngày ca HC trong tuần ISO chứa d (một lần / NV / tuần) | W8043 |

Lưới lịch gọi `kiemTraRangBuocLich(boPhanId, tuNgay, denNgay)` để tô toàn bộ ⛔ / ⚠️ hiện tại (kể cả bản nháp do sinh).

### 3.6 Công bố & khóa

- `congBoLich(boPhanId, tuNgay, denNgay, xacNhanCanhBao)`:
  - Còn ô ⛔ ⇒ E8012 kèm danh sách.
  - Có ⚠️ mà `xacNhanCanhBao = false` ⇒ trả Q8001 để FE hỏi lại.
  - Đủ điều kiện ⇒ chuyển `Nhap → DaCongBo`, ghi `ThoiDiemCongBo`, tính ngày công cho ngày ≤ hôm nay.
- Chốt kỳ (§7.3) ⇒ `DaCongBo → DaKhoa` cho mọi dòng của kỳ; mở khóa thì ngược lại.

## 4. Engine ngày công (`TinhNgayCong`, hàm thuần)

### 4.1 Đầu vào / đầu ra

- **Đầu vào**:
  - Dòng lịch (NV, d, ca + đoạn).
  - Log của NV trong [B − 6h, E + 8h] (UTC → địa phương), đã bỏ log xóa mềm.
  - Phần nghỉ có đơn đã duyệt ngày d (M4 `DonNghiPhepNgay`: số ngày nghỉ, buổi, nhóm `LoaiNghi`).
  - Ngày d có phải ngày lễ áp dụng cho NV không (`LichQuyUoc.PhanLoai`).
  - Phân đoạn OT đã xác nhận của NV giao [B − 6h, E + 8h].
  - Tham số `CC_*`.
- **Đầu ra**: các cột của `NgayCong` (03 §2.4) + danh sách mã cảnh báo.

### 4.2 Ghép log

1. Mốc chuẩn điều chỉnh theo đơn nửa ngày (Q-M5-22):
   - Nghỉ **buổi đầu** ⇒ `B' = B + (E − B)/2`.
   - Nghỉ **buổi sau** ⇒ `E' = B + (E − B)/2`.
   - Không nghỉ ⇒ `B' = B`, `E' = E`.
2. Cửa sổ vào `WV = [B' − CC_VAO_TRUOC_PHUT, B' + CC_VAO_SAU_PHUT]`; cửa sổ ra `WR = [E' − CC_RA_TRUOC_PHUT, E' + CC_RA_SAU_PHUT]`.
3. `vao` = log nhỏ nhất ∈ WV. `ra` = log lớn nhất ∈ WR và > `vao`.
4. Nếu chỉ có đúng một log thuộc cả WV và WR (ca ngắn): gán cho vào khi `|log − B'| ≤ |log − E'|`, ngược lại cho ra.
5. Ca gãy: chỉ xét B (đoạn 1) và E (đoạn cuối); log giữa ca không dùng (Q-M5-19).

### 4.3 Phút & giờ

| Đại lượng | Công thức |
|---|---|
| `PhutDiMuon` | `m = max(0, vao − B')`; `m ≤ DungSaiDiMuonPhut` ⇒ 0; ngược lại `CC_TRU_TOAN_BO_KHI_VUOT_DUNG_SAI ? m : m − dung sai` |
| `PhutVeSom` | Tương tự với `max(0, E' − ra)` và `DungSaiVeSomPhut` |
| `GioLamThucTe` | Σ \|[vao, ra] ∩ đoạn_i ∩ [B', E']\| − nghỉ giữa ca không tính công (chỉ trừ khi khoảng làm phủ trọn quãng nghỉ) |
| `GioDem` | Phần của `GioLamThucTe` giao 22:00–06:00 |
| `GioOTPhatSinh` | `(B − vao)⁺ + (ra − E)⁺`; < `CC_OT_PHAT_SINH_TOI_THIEU_PHUT` (15) ⇒ 0. Chỉ hiển thị |
| `GioOTCongNhan` | Σ giờ phân đoạn OT M4 đã xác nhận giao [B − 6h, E + 8h] của NV |

Làm tròn: phút là số nguyên; giờ `decimal(6,2)` làm tròn 2 chữ số (round half away from zero).

### 4.4 Trạng thái & số công

| # | Điều kiện (xét theo thứ tự) | Trạng thái | `SoCong` (làm) | `SoCongNghi` |
|---|---|---|---|---|
| 1 | Ngày lễ áp dụng cho NV và NV **không có ca làm** (OFF / không lịch; BO luôn OFF) | `NghiLe` | 0 | 1 (lễ) |
| 2 | Ngày lễ và NV **có ca làm** theo lịch (xoay ca) | theo 5–9 | **0** | 1 (lễ) + W8040 "làm ngày lễ – cần phiếu OT lễ" nếu `GioOTCongNhan` không phủ ca ⚖️ (Q-M5-08, Q-M5-26) |
| 3 | Đơn nghỉ đã duyệt cả ngày | `NghiPhep` hoặc `NghiBu` (theo nhóm loại nghỉ; nhóm khác như việc riêng có lương / không lương / ốm → `NghiPhep`, phân biệt ở bảng công) | 0 | `SoCongQuyDoi` |
| 4 | Đơn nửa ngày + phần làm | theo 5–9 cho nửa còn lại | `SoCongQuyDoi × 0,5` nếu đủ vào / ra nửa đó | `SoCongQuyDoi × 0,5` |
| 5 | Không có `vao` và không có `ra` | `VangKhongPhep` | 0 | 0 |
| 6 | Chỉ có một trong hai | `ThieuCham` | 0 (chờ giải trình) | 0 |
| 7 | Đủ vào / ra, `PhutDiMuon > 0` | `DiMuon` | `SoCongQuyDoi` | 0 |
| 8 | Đủ, `PhutVeSom > 0` | `VeSom` | `SoCongQuyDoi` | 0 |
| 9 | Đủ, không muộn / sớm | `DuCong` | `SoCongQuyDoi` | 0 |

- Ngày d > hôm nay ⇒ không tính (chưa xảy ra). Ngày d = hôm nay ⇒ chỉ tính khi đã qua `E + CC_RA_SAU_PHUT`; trước đó trạng thái hiển thị "Đang trong ca" (không lưu).
- `NgayCong` chỉ tạo cho dòng lịch có ca làm, và cho dòng OFF rơi vào ngày lễ (để ghi `NghiLe`). Log rơi vào ngày không có lịch hoặc OFF thường ⇒ không có `NgayCong`; bảng chấm công ngày hiện dòng ảo "Có mặt ngày nghỉ" (W8041) và gợi ý lập phiếu OT.

### 4.5 Ví dụ tính tay (dung sai 5', cửa sổ mặc định)

| # | Ca | Đơn | Log (địa phương) | Kết quả |
|---|---|---|---|---|
| 1 | S 06–14 | – | 05:55, 14:02 | DuCong · muộn 0 · sớm 0 · giờ 8 · công 1 |
| 2 | S | – | 06:04, 14:00 | DuCong (4' ≤ dung sai) |
| 3 | S | – | 06:12, 14:00 | DiMuon 12' · giờ 7,8 · công 1 |
| 4 | S | – | 05:58 | ThieuCham · công 0 |
| 5 | S | – | – | VangKhongPhep · công 0 |
| 6 | D 22–06 | – | d 21:58, d+1 06:03 | DuCong · giờ 8 · đêm 8 · thuộc ngày d |
| 7 | G 06–10 + 17–21 | – | 05:45, 21:05 | DuCong · giờ 8 · OT phát sinh 15' + 5' = 20' ≥ 15' ⇒ 0,33h (chỉ hiển thị) |
| 8 | S | Phép buổi sáng 0,5 | 09:58, 14:01 | B' = 10:00 · DuCong · công 0,5 + nghỉ 0,5 |
| 9 | S, ngày lễ | – | – | NghiLe · công lễ 1 |
| 10 | S, ngày lễ | – | 05:57, 14:05 | DuCong · công làm 0 · công lễ 1 · W8040 nếu chưa có phiếu OT lễ |
| 11 | S | – | 05:50, 08:00, 14:03 | WV = [04:00, 10:00] ⇒ vào 05:50; WR = [10:00, 20:00] ⇒ ra 14:03; log 08:00 bỏ qua · DuCong |
| 12 | C 14–22 | – | 21:55 (chỉ một log) | Thuộc WR (gần E) ⇒ ra 21:55 · ThieuCham |

> Ví dụ 7: ngưỡng `CC_OT_PHAT_SINH_TOI_THIEU_PHUT` so trên **tổng** phút phát sinh trong ngày (trước + sau ca).

### 4.6 Tính lại (`NgayCongService.TinhLaiAsync(nhanVienIds, tuNgay, denNgay)`)

| Sự kiện | Phạm vi tính lại |
|---|---|
| Import / nhập tay / giải trình duyệt | NV × ngày ghi nhận (± 1 ngày cho ca qua đêm) |
| Sửa / công bố lịch, duyệt đổi ca | NV × ngày đổi (± 1) |
| Đơn nghỉ M4 duyệt / hủy / rút ngắn / đổi thời gian | NV × khoảng đơn |
| Xác nhận / hủy giờ OT M4 | NV × ngày OT (± 1) |
| Thêm / sửa / xóa ngày lễ (M4) | Mọi NV × ngày đó |
| Sửa ca (đoạn giờ) | Mọi dòng lịch kỳ mở dùng ca đó |
| Job đêm | Mọi NV × [hôm qua − 7, hôm qua] |
| `tinhLaiNgayCong` (HR / TBP) | Bộ phận × khoảng ≤ 31 ngày |

- Bỏ qua ngày thuộc kỳ không `Mo`.
- Nạp theo lô (một truy vấn / bảng), tính thuần, ghi theo lô.
- Ghi `ThoiDiemTinh`.
- Sau khi tính: nếu bộ phận của NV đã xác nhận bảng công kỳ ⇒ hủy xác nhận (§7.2).
- Hook M4 qua interface `INgayCongThayDoi` (đăng ký rỗng khi chưa có M5), gọi sau commit giao dịch của service M4.

## 5. Đổi ca / nhường ca

| Trạng thái (dữ liệu) | Ý nghĩa | Hộp duyệt TBP |
|---|---|---|
| `ChoDuyet` + `ThoiDiemNguoiNhanDongY = null` | Chờ người nhận | Không hiện |
| `ChoDuyet` + đã đồng ý | Chờ TBP | Hiện |
| `DaDuyet` / `TuChoi` / `DaHuy` | Như M4 | – |

- **Gửi** (`deNghiDoiCa`, `DON.TAO` C):
  - Dòng lịch A thuộc A, `DaCongBo`, ngày ≥ hôm nay, kỳ mở.
  - B cùng bộ phận, đang làm.
  - Đổi ca: dòng của B `DaCongBo`, ngày ≥ hôm nay.
  - Nhường ca: B không có ca làm ngày d (không dòng hoặc OFF).
  - Không có đơn đổi ca khác đang chờ trên cùng dòng (E8015).
  - Chạy trước `RangBuocLich` cho trạng thái sau đổi: ⛔ ⇒ chặn gửi (E8016).
- **Người nhận** (`dongYDoiCa` / `tuChoiNhanCa`): chỉ B. Đồng ý ⇒ ghi `ThoiDiemNguoiNhanDongY`, lịch sử `DongY` (giá trị `HanhDongDuyet` mới, 03 §2.1). Từ chối ⇒ `TuChoi`.
- **TBP duyệt** (`duyetDoiCa`, `DON.DUYET` B / T, không tự duyệt):
  - Trong giao dịch: kiểm `rowVersion` các dòng lịch, chạy lại `RangBuocLich` (⛔ ⇒ E8016).
  - Đổi ca: hoán đổi `CaId` giữa hai dòng. Khác ngày thì hoán đổi `NhanVienId` của hai dòng, giữ UQ: thực hiện bằng cập nhật ca ở dòng của mỗi người trên mỗi ngày.
  - Nhường ca: dòng A ngày d → OFF, dòng B ngày d → ca của A (tạo nếu chưa có).
  - `Nguon = DoiCa`, `DaThayDoiSauCongBo = true`; lịch sử duyệt; tính lại ngày công.
- **Từ chối** (TBP, lý do) / **Hủy** (A, khi chưa `DaDuyet`).
- Không có duyệt cấp 2.

## 6. Nguồn lịch & giờ thực tế cho M4

### 6.1 `LichPhanCaNguon : ILichLamViecNguon`

```text
LayLichAsync(nvIds, tu, den):
  quyUoc = LichQuyUocService.LayLichAsync(nvIds, tu, den)   # kết quả M4 hiện tại
  dong   = LichLamViec where NV ∈ nvIds, Ngay ∈ [tu, den], TrangThai ∈ {DaCongBo, DaKhoa}
  for (nv, d):
    if dong(nv, d) is null: giữ quyUoc(nv, d)
    elif quyUoc(nv, d).Loai == KhongThuocNhanSu: giữ
    elif quyUoc(nv, d).Loai == Le: Le (GioChuan 0)          # ngày lễ luôn là Le
    elif dong.Ca.LaCaNghi: NghiTuan (0)
    else: LamViec (GioChuan = GioCa.GioChuan(dong.Ca))
```

- Đơn / phiếu đã lưu không tính lại (snapshot `DonNghiPhepNgay`, `PhieuOTPhanDoan`).
- M4 BR-OT `LaLamLeTrongCa`, nghỉ bù lễ trùng ngày nghỉ tuần (job M4 bước 5) tự dùng nguồn mới qua interface.
- Đổi DI: `ILichLamViecNguon → LichPhanCaNguon`. `LichQuyUocService` vẫn được đăng ký trực tiếp để bọc.

### 6.2 `GioThucTeNguon : IGioThucTeNguon`

- `LayGioThucTeAsync(nv, ngay)`: lấy `NgayCong` ngày `ngay` (và ngày trước nếu ca qua đêm) ⇒ `(GioVaoThucTe, GioRaThucTe)`. Không có ⇒ lấy log nhỏ nhất / lớn nhất của NV trong [ngày 00:00 − 6h, ngày + 1 12:00]. Không log ⇒ null.
- M4 `xacNhanGioOT` (sửa có kiểm hồi quy):
  - Query `goiYGioOT` (04 §2.3) trả gợi ý `[max(duyệt từ, vào), min(duyệt đến, ra)]` cho form xác nhận.
  - Khi lưu, giờ xác nhận vượt [vào, ra] quá 5' ⇒ W8020 trong `canhBao`, bắt buộc `ghiChu` (E8022).
  - Không log ⇒ W8021.

## 7. Bảng công tháng

### 7.1 Tổng hợp (`BangCongService.TongHopAsync(kyLuongId, boPhanId?)`)

Với mỗi NV có thời gian làm việc giao kỳ (theo bộ phận hiện tại; NV đổi bộ phận giữa kỳ tính cho bộ phận tại cuối kỳ hoặc ngày nghỉ):

| Cột | Công thức |
|---|---|
| `NhomLaoDong` | Snapshot nhóm hiện tại |
| `CongChuan` | `CongChuan(nhom, ky, khoảng làm việc)`: BO = số ngày T2–T6; Xoay ca = số ngày − số CN, chỉ đếm ngày trong [vào làm, nghỉ việc] (Q-M5-17) |
| `CongThucTe` | Σ `NgayCong.SoCong` |
| `CongPhepNam / CongNghiBu / CongViecRiengCoLuong / CongKhongLuong / CongOmDauThaiSan` | Σ phần nghỉ đơn đã duyệt theo nhóm `LoaiNghi` (dùng chung truy vấn với `TongHopThangService` M4), quy theo ngày (nghỉ bù theo giờ ÷ 8) |
| `CongNghiLe` | Số ngày lễ áp dụng cho NV mà NV "lẽ ra làm việc": BO ⇒ ngày lễ rơi T2–T6 (kể cả nghỉ bù lễ); Xoay ca ⇒ ngày lễ có dòng lịch ca làm, hoặc không có lịch và không phải CN ⚖️ (Q-M5-26). Ngày lễ trùng ngày nghỉ tuần ⇒ không tính (đã bù bằng quỹ nghỉ bù M4) |
| `CongVangKhongPhep` | Đếm `VangKhongPhep` |
| `TongPhutDiMuon / VeSom`, `GioLamThucTe`, `GioDem` | Σ `NgayCong` (ngày không lễ) |
| `GioOT150 / 200 / 300 / OTDem` | Σ `PhieuOTPhanDoan` đã xác nhận trong kỳ theo hệ số ngày (150 / 200 / 300) và phần đêm |
| `GioOTPhatSinhChuaPhieu` | Σ `GioOTPhatSinh − GioOTCongNhan` dương |
| `SoNgayThieuCham` | Đếm `ThieuCham` |

Cảnh báo dòng (không lưu, tính khi xem): thiếu lịch ngày làm việc (Xoay ca), còn `ThieuCham`, làm lễ chưa phiếu (W8040), công thực tế + nghỉ > công chuẩn + 2.

### 7.2 Xác nhận bộ phận

- `xacNhanBangCongBoPhan(kyLuongId, boPhanId, ghiChu?, rowVersion)` (`BANG_CONG.XAC_NHAN` B):
  - Kỳ `Mo`.
  - Bảng công đã tổng hợp sau lần tính ngày công cuối của bộ phận (nếu chưa thì tổng hợp lại trước).
  - Ghi `XacNhanBangCongBoPhan`, `BangCong.TrangThai = DaXacNhan`.
- **Tự hủy xác nhận**: bất kỳ tính lại ngày công / đơn / phiếu / lịch của NV thuộc bộ phận trong kỳ ⇒ xóa mềm xác nhận, `BangCong → Nhap`, thông báo TBP (hàng chờ).
- Hạn: `KyLuong.HanXacNhanCong` = ngày `BANG_CONG_HAN_XAC_NHAN_NGAY` của tháng sau. Đặt khi tạo `KyLuong` (M4 tạo kỳ khi cần, 5D bổ sung đặt hạn).

### 7.3 Chốt kỳ hợp nhất (`ChotKyService` – mở rộng `KyDonTuService` M4)

`chotBangCong(nam, thang, lyDo?, xacNhanCanhBao)` (`BANG_CONG.CHOT` T). Đây cũng là đường xử lý của `chotKyDonTu`. Kiểm theo thứ tự:

| # | Điều kiện | Kết quả |
|---|---|---|
| 1 | Kỳ `Mo` | E7006 |
| 2 | Việc dở M4 (đơn nghỉ / phiếu OT chờ duyệt / chờ xác nhận giờ) | E7021 `KY_DON_TU_CON_VIEC_DO` (M4) |
| 3 | Đơn đổi ca / giải trình đang chờ | E8050 |
| 4 | Bộ phận chưa xác nhận: trước hạn ⇒ E8051; sau hạn ⇒ cho chốt khi có `lyDo` (E7026 nếu thiếu) | E8051 |
| 5 | Đối soát ĐS-01..03 lệch (§7.5) | E8054 (`chiTiet` = mã ĐS + số dòng) |
| 6 | Cảnh báo: ĐS-04..08 (thiếu lịch, còn ThieuCham, làm lễ chưa phiếu, OT chưa phiếu…), W7004 (đơn thiếu giấy tờ – giữ hành vi M4), W8055 (còn trong hạn lập phiếu OT bổ sung cho ngày cuối kỳ) | `xacNhanCanhBao = false` ⇒ trả W8052 + danh sách |

Khi chốt (một giao dịch, khóa ứng dụng theo kỳ như `KyDonTuService`):
1. Tổng hợp lại bảng công toàn KS, chạy lại đối soát.
2. `BangCong.TrangThai = DaChot`.
3. `LichLamViec` của kỳ ⇒ `DaKhoa`.
4. `KyLuong.TrangThai = DaChotCong`, `ThoiDiemChotCong`.
5. Ghi audit.

Thông báo N8050.

- `chotKyDonTu` (M4) gọi cùng service với `xacNhanCanhBao = true`, giữ hợp đồng cũ. Màn M4 "Chốt kỳ & tổng hợp" thêm liên kết sang Bảng công (Q-M5-09).

### 7.4 Mở khóa

`moKhoaBangCong(nam, thang, lyDo)` (`BANG_CONG.MO_KHOA`):
- Kỳ `DaChotCong` (E7006 nếu khác).
- `KyLuong → Mo`, `BangCong → Nhap`, xóa mềm mọi `XacNhanBangCongBoPhan` của kỳ, `LichLamViec DaKhoa → DaCongBo`.
- Ghi audit kèm lý do (E7026 nếu thiếu).
- `moKhoaKyDonTu` (M4) gọi cùng service.

### 7.5 Đối soát công (Q-M5-34, Q-M5-35 – [analyze/chot-doi-soat-cong-api-analysis.md](analyze/chot-doi-soat-cong-api-analysis.md) §6)

Chỉ đọc. Chạy khi xem `doiSoatBangCong`, khi TBP xác nhận và trong giao dịch chốt.

| Mã | Kiểm tra | Mức |
|---|---|---|
| ĐS-01 | Mỗi ngày có ca làm đã công bố (≤ hôm qua, trong khoảng làm việc) có `NgayCong` | Tự tính lại; còn lệch ⇒ chặn (E8054) |
| ĐS-02 | Cột nghỉ bảng công = Σ `DonNghiPhepNgay` đã duyệt = `tongHopNghiVaOTThang` (M4) | Chặn (E8054) |
| ĐS-03 | Cột OT = Σ `PhieuOTPhanDoan` đã xác nhận = `tongHopGioOT` (M4) | Chặn (E8054) |
| ĐS-04 | Công phép năm = Σ bút toán `Tru` − `HoanLai` của đơn phép trong kỳ (`SoDuNghi`) | Cảnh báo |
| ĐS-05 | Phiếu OT đã xác nhận lệch giờ quét > 5' (W8020) | Cảnh báo |
| ĐS-06 | Đơn nghỉ cả ngày đã duyệt nhưng log đủ vào / ra (W8042) | Cảnh báo |
| ĐS-07 | Còn ThieuCham, VangKhongPhep, OT chưa phiếu, làm lễ chưa phiếu, thiếu lịch | Cảnh báo |
| ĐS-08 | Công thực tế + nghỉ + lễ > công chuẩn + 2 | Cảnh báo |

Kết quả mỗi dòng: mã ĐS, NV, ngày, giá trị bảng công, giá trị nguồn, liên kết xử lý. `trangThaiBangCong.dieuKienChot` gồm ĐS-01..03 (chặn) và tổng ĐS-04..08 (cảnh báo).

### 7.6 Sai sót sau chốt (Q-M5-31)
- Kỳ `DaChotCong`: mở khóa (§7.4) ⇒ sửa theo §12 ⇒ chốt lại.
- Kỳ `DaKhoa` (lương đã khóa – M6): **không** mở khóa công. Sai sót ghi thành điều chỉnh vào kỳ lương sau (truy lĩnh / truy thu – M6).

**Lịch chốt khuyến nghị**: ngày 1 import log cuối kỳ → đến hết ngày 2 TBP xử lý lỗi công, lập phiếu OT bổ sung, xác nhận → ngày 3 HR đối soát, chốt.

## 8. Giải trình & nhập tay

- **Gửi giải trình** (`guiGiaiTrinhChamCong`, `DON.TAO` C hoặc người lập là TBP cho NV – không cần ở M5):
  - Ngày công của chính NV; trạng thái ∈ {ThieuCham, DiMuon, VeSom, VangKhongPhep} (E8023).
  - Hôm nay ≤ ngày + `CC_GIAI_TRINH_HAN_NGAY` (E8024); kỳ mở.
  - Không có giải trình chờ khác (E8025); ít nhất một giờ đề nghị (E8026); có cả hai thì ra > vào (E8021).
- **Duyệt** (`duyetGiaiTrinh`, `DON.DUYET` B / T, không tự duyệt): ghi log nguồn `GiaiTrinh` (`NgayGhiNhan = ngày công`, `LyDo` = lý do đơn), tính lại ngày công.
- **Từ chối** (lý do) / **Hủy** (NV khi chưa duyệt).
- **Nhập tay** (`nhapChamCongThuCong`, `CHAM_CONG.SUA` B / T):
  - Ghi 1–2 log nguồn `NhapTay`, lý do bắt buộc (E7026).
  - Thay log nhập tay cũ cùng ngày (xóa mềm).
  - `NgayCong.LaNhapTay = true`, tính lại.

## 9. Import Excel

```text
importLogChamCong(tep):
  kiểm .xlsx, ≤ 5 MB, tiêu đề cột đúng mẫu (E8017), ≤ CC_IMPORT_TOI_DA_DONG dòng (E8018)
  đọc tuần tự; mỗi dòng → kiểm:
    MaNhanVien tồn tại (L01) · Ngay dd/MM/yyyy (L02) · GioVao/GioRa HH:mm, ≥ 1 giờ (L03)
    trùng (MaNV, Ngay, GioVao, GioRa) trong file (L04) · kỳ của Ngay đã chốt (L05)
    Ngay ngoài thời gian làm việc NV (L06) · Ngay > hôm nay (L07)
  dòng hợp lệ → log: vào = Ngay + GioVao; ra = (GioRa < GioVao ? Ngay+1 : Ngay) + GioRa; NgayGhiNhan = Ngay
  giao dịch:
    xóa mềm log Nguon = ImportExcel có (NV, NgayGhiNhan) xuất hiện trong file và LichSuImportId ≠ lần này
    thêm log mới, lưu LichSuImportChamCong (ChiTietLoi JSON [{dong, cot, ma}])
  sau commit: TinhLaiAsync(các NV × ngày bị ảnh hưởng)
  trả: { lichSuImportId, soDongHopLe, soDongLoi, loi[≤ 200 dòng đầu] }
```

- Mã lỗi dòng `L01…L07` là mã nội bộ của báo cáo; FE dịch qua khóa `chamCong.loiDong.L01…`.
- File mẫu: tiêu đề + 2 dòng ví dụ + sheet "Hướng dẫn".

## 10. Job `CaChamCongHangNgayJob` (01:15 hằng ngày, sau `NghiPhepHangNgayJob`)

| Bước | Việc | Chạy lặp an toàn |
|---|---|---|
| 1 | Ngày = `LICH_HC_NGAY_SINH`: sinh lịch HC tháng sau cho NV BO | Không ghi đè dòng đã có |
| 2 | Tính lại ngày công [hôm qua − 7, hôm qua] cho kỳ mở | Hàm thuần, ghi đè kết quả |
| 3 | Từ ngày 1 đến hạn xác nhận: đếm bộ phận chưa xác nhận kỳ trước ⇒ hàng chờ Dashboard (không gửi email) | Chỉ đọc |

## 11. Ngoại lệ & xử lý

| Tình huống | Xử lý |
|---|---|
| NV đổi bộ phận giữa tháng | Lịch theo ngày, dòng giữ bộ phận cũ đến ngày điều chuyển; TBP mới xếp từ ngày hiệu lực. Bảng công tính cho bộ phận cuối kỳ (ghi nợ kỹ thuật: tách theo bộ phận ở M6) |
| NV đổi nhóm lao động (BO ↔ Xoay ca) | Lịch HC chỉ sinh cho ngày NV là BO; công chuẩn theo nhóm tại cuối kỳ ⚖️ |
| NV nghỉ việc giữa kỳ (QĐ thôi việc M4 hook) | Xóa mềm dòng lịch sau ngày nghỉ; hủy đơn đổi ca chờ liên quan |
| Sửa ca đang dùng | Chỉ tác động kỳ mở; ngày công tính lại; kỳ đã chốt giữ nguyên (đọc snapshot từ `NgayCong`) |
| Log trùng (cùng NV, cùng phút, cùng nguồn) | Bỏ dòng trùng khi import (L04); engine bỏ log trùng ±1' |
| Ca qua đêm cuối tháng (31 → 01) | Thuộc ngày 31 (kỳ cũ); log ra ngày 01 vẫn được ghép |
| Ngày đổi giờ / múi giờ | Không áp dụng (VN không có DST) |
| Đơn nghỉ được duyệt sau khi lịch có ca | Đơn thắng: ngày công `NghiPhep`; lưới lịch hiện ô ⛔ RB-03 để TBP xử lý (không tự xóa ca) |
| Nhiều phiếu OT cùng ngày | `GioOTCongNhan` cộng dồn |

## 12. Lỗi công & bổ sung (Q-M5-28..33 – chi tiết [analyze/chot-doi-soat-cong-api-analysis.md](analyze/chot-doi-soat-cong-api-analysis.md) §3–§5)

**Nguyên tắc** – sửa theo nguồn, không sửa trực tiếp ngày công:

| Loại sai | Công cụ | Module |
|---|---|---|
| Sai / thiếu giờ quét | Giải trình (NV) / nhập tay (TBP) | M5 |
| Sai lý do vắng (nghỉ có phép / bù / việc riêng) | **Đơn nghỉ hồi tố** (NV hoặc đơn hộ TBP / HR) | M4 |
| Sai lịch / đổi ca ngoài hệ thống | Sửa lịch (ngày qua: HR + lý do) | M5 |
| Làm thêm giờ chưa phiếu | **Phiếu OT bổ sung** | M4 |
| Có đơn nghỉ nhưng vẫn đi làm | Rút ngắn / hủy đơn (M4) ⇒ hoàn số dư | M4 |

Danh mục LC-01..15 (dấu hiệu, người xử lý, ảnh hưởng chốt): xem analyze §3.

**Bổ sung nghỉ phép (đơn hồi tố)** – giữ nguyên quy tắc M4 (`KiemTraDonNghi`: lý do bắt buộc, W7002, kỳ mở):
- Điểm vào: Công của tôi (NV) – ngày `VangKhongPhep` / `ThieuCham` có nút "Bổ sung đơn nghỉ"; bảng chấm công ngày có "Lập đơn nghỉ hộ" (`DON.TAO` B / T).
- Thời hạn: đến khi chốt kỳ (sau chốt ⇒ E7005).
- Đơn cả ngày cho ngày có log đủ ⇒ cảnh báo **W8042** ở xem trước đơn (M4 `tinhSoNgayNghi` thêm cảnh báo – không chặn).
- Đơn được duyệt ⇒ giải trình **chờ** cùng ngày tự hủy (lý do hệ thống) – Q-M5-29.
- Duyệt ⇒ hook `INgayCongThayDoi` ⇒ tính lại ⇒ hủy xác nhận bảng công bộ phận nếu có.

**Bổ sung tăng ca (phiếu OT lập sau)** – phiếu OT bình thường của M4 (duyệt, trần, trùng giờ, xác nhận giờ):
- Điểm vào: ngày công có OT phát sinh / có mặt ngày nghỉ / làm lễ ⇒ "Lập phiếu OT bổ sung" điền sẵn giờ quét ngoài ca.
- Hạn `OT_PHIEU_SAU_SO_NGAY` (3) giữ cho NV / TBP. **HR (`DON.TAO` T) được lập quá hạn** khi kỳ còn mở, bắt buộc lý do, trả cảnh báo **W8056** (Q-M5-32 – sửa `PhieuOTService` M4 ở 5C).
- Vượt trần OT ⇒ **vẫn chặn** (Đ.107, ⚖️ Q-M5-33); giờ vượt hiện ở cột "OT chưa phiếu".
- Ngày OT đã qua ⇒ TBP xác nhận giờ ngay sau duyệt, gợi ý `goiYGioOT`.

**Công tác / đào tạo ngoài** (không log): đợt đầu dùng giải trình (giờ ca chuẩn) hoặc nhập tay; loại "Công tác" ⇒ backlog (Q-M5-30).

