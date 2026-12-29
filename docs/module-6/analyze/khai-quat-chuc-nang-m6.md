# Khái quát chức năng – Module 6: Tính lương

> **Mã tài liệu:** M6-BA-00 · **Ngày:** 2026-12-27 · **Trạng thái:** **Đã duyệt G0/G1** (2026-12-27) – Q-M6-01..22 theo *Đề xuất BA*
> **Người lập:** Claude (vai trò Senior BA, skill `software-development-workflow` + `business-analyze`)
> **Phạm vi khảo sát:** `develop` @ `c5b980f` (sau Module 5) · PRD §1.4, §7.1–§7.4, §7.6 (phần khấu trừ tháng), §10, §11
> **Ký hiệu:** *Đã xác minh* = có trong code/schema · *Theo PRD* = có trong PRD, chưa có code · *Đề xuất* = BA đề xuất, chờ duyệt · ⚖️ = cần pháp chế / Kế toán xác nhận

---

## 1. Mục tiêu

Tính lương tháng **tự động, chính xác, có kiểm soát** cho toàn bộ NV từ dữ liệu đã chốt của các module trước:

- **Đầu vào:** bảng công đã chốt (M5), phiếu OT và bút toán nghỉ (M4), hợp đồng / phụ lục / phụ cấp (M3), hồ sơ NV, người phụ thuộc, cư trú (M2), biến động lương nhập trong kỳ.
- **Đầu ra:** bảng lương đã khóa (bất biến), phiếu lương NV (web + PDF), file chi trả ngân hàng, báo cáo quỹ lương / OT / BH / thuế. Bảng lương đã khóa là **đầu vào của M7** (danh sách đóng BH, tờ khai 05/KK, quyết toán).
- **Deliverable (ROADMAP M6):** bảng lương tháng dữ liệu mẫu khớp tính tay của Kế toán ở **≥ 20 tình huống**.

## 2. Phạm vi

| Trong phạm vi M6 | Ngoài phạm vi (module) |
|---|---|
| Cấu hình khoản lương, biểu thuế, tham số BH / giảm trừ / SVC / đoàn phí theo ngày hiệu lực | Danh sách đóng BH, đối chiếu C12, D02-LT, TK1-TS (M7) |
| Nhập / import biến động lương (thưởng, tạm ứng, khấu trừ, truy lĩnh / truy thu), quỹ SVC kỳ, hệ số hiệu quả tháng | Tờ khai 05/KK, quyết toán năm 05/QTT, chứng từ khấu trừ (M7) |
| Engine tính lương: lương thời gian, lương hiệu quả, OT, phụ cấp đêm, phụ cấp HĐ, ăn ca, SVC, thanh toán phép / nghỉ bù khi nghỉ việc, phép tồn quy đổi | Biến động BHXH (đã sinh ở M3; `TODO(M6)` trong `ApDungTheoLoai.cs:164` thực chất thuộc biến động BH → chuyển M7) |
| Khấu trừ BH phần NLĐ, thuế TNCN khấu trừ tháng (cư trú / không cư trú / 10 %), đoàn phí | Hạch toán kế toán, chi trả qua cổng ngân hàng trực tuyến |
| Luồng Kế toán tính → GM duyệt → Kế toán khóa; điều chỉnh sau khóa qua truy thu / truy lĩnh kỳ sau | Tạm ứng giữa kỳ tự động (PRD §7.1: không có) |
| Phiếu lương web + PDF, file ngân hàng, báo cáo quỹ lương | Biểu đồ Dashboard quỹ lương (thuộc "Hoàn thiện" M7) |
| Hàng chờ "bảng lương chờ duyệt" trên Dashboard | Gửi phiếu lương qua email / Zalo (backlog sau go-live) |

## 3. Căn cứ pháp lý & đối chiếu PRD

Giá trị số lấy từ PRD §1.4 (đã chốt, là **seed mặc định**, lưu bảng có ngày hiệu lực – không hard-code).

| Chủ đề | Căn cứ | Áp dụng M6 |
|---|---|---|
| Trả lương, kỳ trả | BLLĐ 2019 Đ.94–97 | Kỳ 01 → cuối tháng (PRD §11.1 #8); phiếu lương thông báo bảng kê (Đ.95.3) |
| Lương làm thêm, làm đêm | BLLĐ Đ.98; NĐ 145/2020 Đ.55, 57 | OT 150 / 200 / 300 %, đêm +30 %, OT đêm +20 %; nghỉ bù thì trả phần chênh (Đ.55) – đã có tham số `OT_*` ở M4 |
| Khấu trừ lương | BLLĐ Đ.102 | Chỉ khấu trừ bồi thường thiệt hại; ⚖️ mức khấu trừ ≤ 30 % lương thực trả sau BH, thuế |
| **Cấm phạt tiền thay kỷ luật** | BLLĐ Đ.127.2 | ⚠️ Mâu thuẫn với PRD §7.2 (`Phat`, "khung phạt" đi muộn) → **Q-M6-01** |
| Thanh toán khi thôi việc | BLLĐ Đ.48, Đ.113.3 | Trả phép chưa nghỉ + nghỉ bù còn lại trong 14 ngày làm việc (bút toán `ThanhToanNghiViec` M4) |
| BH bắt buộc phần NLĐ | Luật BHXH 2024, Luật Việc làm 2025 | 8 % + 1,5 % + 1 % = 10,5 %; tối thiểu = lương TTV; trần BHXH/BHYT = 20 × lương cơ sở, BHTN = 20 × lương TTV; tháng nghỉ không lương ≥ 14 ngày làm việc không đóng |
| Đoàn phí | Luật Công đoàn 2024, Điều lệ | Chỉ đoàn viên, bật / tắt cấu hình (PRD §11.1 #14) – ⚖️ tỷ lệ & trần (PRD §11.2 #7) |
| Thuế TNCN | Luật Thuế TNCN 2025, NQ 110/2025 | Biểu 5 bậc 5–35 %, giảm trừ 15,5tr / 6,2tr; không cư trú 20 %; HĐ < 3 tháng 10 % từ 2tr/lần trừ khi cam kết 08 |
| Thu nhập miễn / không chịu thuế | ⚖️ Văn bản hướng dẫn hiện hành | Phần chênh OT so với lương giờ thường; ăn giữa ca trong mức quy định (PRD §11.2 #3) |

## 4. Tác nhân & quyền (*Đã xác minh* `Domain/Common/DanhSachQuyen.cs`, `Infrastructure/Data/Seed/VaiTroMacDinh.cs`)

| Quyền | Vai trò mặc định (phạm vi) | Dùng cho |
|---|---|---|
| `BANG_LUONG.XEM` | HR, Kế toán, GM (toàn bộ) | Xem bảng lương, báo cáo |
| `BANG_LUONG.TINH` | Kế toán | Nhập biến động, tính / tính lại, trình duyệt |
| `BANG_LUONG.DUYET` | GM | Duyệt / trả lại |
| `BANG_LUONG.KHOA` | Kế toán | Khóa, xuất file chi trả |
| `PHIEU_LUONG.XEM` | HR, Kế toán, GM (toàn bộ); NV (cá nhân) | Phiếu lương |
| `CAU_HINH.SUA_LUONG` | Admin, Kế toán | Khoản lương, biểu thuế, tham số lương / BH |

- Trưởng bộ phận **không** có quyền xem lương (đúng PRD §2) – chỉ xác nhận bảng công ở M5.
- Không thêm quyền mới (*Đề xuất*, giống D-M5 của M5). Mở khóa bảng lương: xem **Q-M6-12**.

## 5. Hiện trạng code (*Đã xác minh* 2026-12-27)

| Thành phần | Hiện trạng |
|---|---|
| Entity `Domain/Entities/Luong/` | Có sẵn từ migration khởi tạo: `KyLuong`, `BangLuong`, `BangLuongChiTiet`, `KhoanLuong`, `KhoanLuongDong`, `BienDongLuong`, `BieuThueTNCN` (+ `BangCong`, `XacNhanBangCongBoPhan` của M5). Cấu hình `Infrastructure/Data/Configurations/LuongConfiguration.cs` |
| Enum | `TrangThaiKyLuong` Mo / DaChotCong / DaKhoa · `TrangThaiBangLuong` Nhap / ChoGMDuyet / DaDuyet / DaKhoa · `LoaiKhoanLuong` ThuNhap / KhauTru · `CachTinhKhoanLuong` CoDinh / TheoCong / NhapTay / CongThuc · `NguonBienDong` NhapTay / ImportExcel · `HinhThucTraLuong` TheoThang / TheoGio |
| Service / GraphQL / UI lương | **Chưa có** (`backend/schema.graphql` không có field nào về lương) |
| Seed | **Chưa có**: khoản lương, biểu thuế, tham số BH / giảm trừ / SVC / đoàn phí. `MaThamSo.cs` chỉ có `BH_NGUONG_TAM_DUNG_NGAY` liên quan BH; có đủ `OT_*` (M4) |
| Đầu vào M5 | `BangCong` theo NV × kỳ: công chuẩn, công thực tế, phép, nghỉ bù, lễ, việc riêng có lương, không lương, ốm / thai sản, vắng, phút muộn / sớm, giờ làm, giờ đêm, `GioOT150/200/300/OTDem`, giờ OT chưa phiếu. Cờ chốt công trên `KyLuong` |
| Đầu vào M4 | `PhieuOTPhanDoan` (ngày, loại ngày, đêm, số giờ, **hệ số**), `SoDuNghi` với bút toán `ThanhToanNghiViec`, `KyPhepNam` (chốt tồn → quy đổi tiền) |
| Đầu vào M3 | `HopDong.LuongCoBan` / `LuongHieuQua`, `HopDongPhuCap` / `LoaiPhuCap` (seed `AN_CA` 730.000 ₫ theo ngày công), view `LuongApDungView` (lương CB / HQ / đóng BH theo đoạn hiệu lực, hình thức trả lương), `LuongToiThieuVung` |
| Đầu vào M2 | `NhanVien.TinhTrangCuTru`, `LaDoanVienCongDoan`, `NguoiPhuThuoc`; `CapBac.HeSoDiemSVC`; `BoPhan.HuongServiceCharge` |
| Đầu vào M7 (đọc) | `HoSoThueNam` (cam kết 08) – entity có, chưa có nghiệp vụ |

**Nhận xét thiết kế dữ liệu**
- `BangLuongChiTiet` chỉ lưu các tổng (TN, TNCT, TNTT, BH, thuế, thực lĩnh); mọi khoản chi tiết lưu dạng dòng `KhoanLuongDong` → cách tiếp cận đúng, giữ nguyên.
- **Thiếu** nơi lưu **hệ số hiệu quả tháng** (PRD §4.8 / §11.2 #20) → *Đề xuất* bảng mới hoặc dùng `BienDongLuong` (Q-M6-08).
- **Thiếu** liên kết truy thu / truy lĩnh với bảng lương gốc → *Đề xuất* thêm cột nguồn vào `BienDongLuong` (add-only).
- `BaseEntity` xóa mềm: tính lại nhiều lần sẽ để lại nhiều dòng chi tiết đã xóa → Q-M6-16.

## 6. Quy trình kỳ lương

```mermaid
flowchart LR
    A[M5: HR chốt công kỳ<br/>KyLuong = DaChotCong] --> B[Kế toán nhập biến động,<br/>quỹ SVC, hệ số hiệu quả]
    B --> C[tinhLuongThang<br/>BangLuong = Nhap]
    C --> D{Kế toán kiểm tra}
    D -- Sai --> B
    D -- Đúng --> E[Trình GM<br/>ChoGMDuyet]
    E -- Trả lại --> C
    E -- Duyệt --> F[DaDuyet]
    F --> G[Kế toán khóa<br/>BangLuong = DaKhoa · KyLuong = DaKhoa]
    G --> H[Phiếu lương NV · File ngân hàng · Báo cáo]
    G --> I[M7: bảng đóng BH, 05/KK]
```

### 6.1 Máy trạng thái `BangLuong` (*enum đã có*, chuyển trạng thái *Đề xuất*)

| Từ | Thao tác | Đến | Quyền | Điều kiện |
|---|---|---|---|---|
| — | `tinhLuongThang` lần đầu | Nhap | `BANG_LUONG.TINH` | `KyLuong.TrangThai = DaChotCong` |
| Nhap | Tính lại (không giới hạn) | Nhap | `BANG_LUONG.TINH` | Xóa / thay toàn bộ chi tiết |
| Nhap | Trình duyệt | ChoGMDuyet | `BANG_LUONG.TINH` | Không còn cảnh báo chặn |
| ChoGMDuyet | Duyệt | DaDuyet | `BANG_LUONG.DUYET` | — |
| ChoGMDuyet | Trả lại (lý do) | Nhap | `BANG_LUONG.DUYET` | — |
| DaDuyet | Khóa | DaKhoa | `BANG_LUONG.KHOA` | Ghi thời điểm khóa, `KyLuong` → DaKhoa |
| DaKhoa | — | — | — | **Bất biến**; sai sót sửa bằng truy thu / truy lĩnh kỳ sau (PRD §7.1) |

- Một kỳ có **một** bảng lương toàn khách sạn, xem / lọc theo bộ phận (*Đề xuất*, Q-M6-15).
- Mở khóa công M5 khi đã có bảng lương Nháp: bảng lương bị đánh dấu "cần tính lại"; khi bảng đã ChoGMDuyet trở đi thì **chặn mở khóa công** (*Đề xuất*).

## 7. Cấu hình (PRD §7.3, ROADMAP M6 lát "Cấu hình lương")

- **Khoản lương** (`KhoanLuong`): mã, tên, loại thu nhập / khấu trừ, chịu thuế, tính BH, cách tính, thứ tự. **Khoản hệ thống** (`LaHeThong = true`, không xóa, không đổi mã) – *Đề xuất* seed:
  `LUONG_TG`, `LUONG_HQ`, `OT_150`, `OT_200`, `OT_300`, `OT_DEM`, `PC_DEM`, `PC_HD_*` (theo `LoaiPhuCap`), `AN_CA`, `SVC`, `THUONG`, `TRUY_LINH`, `THANH_TOAN_PHEP`, `THANH_TOAN_NGHI_BU`, `QUY_DOI_PHEP_TON`, `BH_NLD`, `THUE_TNCN`, `DOAN_PHI`, `TAM_UNG`, `TRUY_THU`, `KHAU_TRU_KHAC`, `TRUY_THU_THUE`, `HOAN_THUE` (2 khoản cuối do M7 sinh).
- **Biểu thuế** (`BieuThueTNCN`): bộ 5 bậc theo `NgayHieuLuc`; engine lấy bộ hiệu lực tại **ngày cuối kỳ**.
- **Tham số** (`ThamSoHeThong` + `IThamSoService`, *Đề xuất* mã mới): tỷ lệ BH NLĐ (3 quỹ), lương cơ sở, trần BHXH/BHYT (hệ số 20), trần BHTN (hệ số 20 × TTV), vùng lương của KS, giảm trừ bản thân / NPT, thuế suất không cư trú, thuế suất & ngưỡng khấu trừ 10 %, đoàn phí (bật, tỷ lệ, trần), phụ cấp đêm 30 %, mức miễn thuế ăn ca, cách làm tròn.
- **Mã thông báo**: *Đề xuất* dải **9xxx** cho M6 (M4 7xxx, M5 8xxx) – chốt ở tài liệu 04.

## 8. Biến động lương (`BienDongLuong`, ROADMAP lát "Biến động")

- Nhập tay theo NV × khoản × kỳ, hoặc **import Excel** (khuôn import có sẵn: `ImportChamCongService` M5) – kiểm tra NV, khoản, kỳ còn mở, trùng dòng.
- Khoản cho phép nhập: các khoản `CachTinh = NhapTay` (thưởng, tạm ứng, khấu trừ khác, truy lĩnh / truy thu thủ công).
- **Quỹ SVC kỳ**: nhập vào `KyLuong.QuyServiceCharge` (*đã có cột*).
- **Hệ số hiệu quả tháng**: Q-M6-08.
- Kỳ đã khóa: không nhập biến động.

## 9. Engine tính lương (PRD §7.2 – thứ tự tính)

*Theo PRD*, chi tiết thuật toán *Đề xuất*. Với mỗi NV có HĐ hiệu lực ít nhất một ngày trong kỳ:

| # | Bước | Nguồn | Ghi chú / câu hỏi |
|---|---|---|---|
| 1 | **Ngày công chuẩn** theo nhóm LĐ: BO = số ngày T2–T6; Xoay ca = số ngày tháng − số CN | `BangCong.CongChuan` (M5 đã tính) | NV vào / nghỉ giữa tháng vẫn dùng công chuẩn cả tháng (*Đề xuất*, Q-M6-13) |
| 2 | **Đoạn lương**: tách kỳ theo các đoạn `LuongApDungView` (tăng lương giữa kỳ) | M3 | Công thực tế phân bổ vào từng đoạn theo ngày (cần `NgayCong` theo ngày – M5 có) |
| 3 | `DonGiaNgay = LuongCoBan / NgayCongChuan`; `DonGiaGio = DonGiaNgay / 8` | — | Làm tròn chỉ ở kết quả từng khoản, không làm tròn đơn giá (*Đề xuất*) |
| 4 | **Lương thời gian** = `DonGiaNgay × (CongThucTe + CongPhepNam + CongNghiBu + CongNghiLe + CongViecRiengCoLuong)` | `BangCong` | NV lương giờ: `GioLamThucTe × DonGiaGioHD` |
| 5 | **Lương hiệu quả** = `LuongHieuQua × HeSoThang × (công hưởng lương / công chuẩn)` | M3 + Q-M6-08 | ⚖️ PRD §11.1 #22 nói "nhân hệ số tháng"; tỷ lệ theo công là *Đề xuất* |
| 6 | **Tiền OT** = Σ phân đoạn phiếu OT đã duyệt `SoGio × DonGiaGio × HeSo` | `PhieuOTPhanDoan` | Đối chiếu tổng giờ với `BangCong.GioOT*`; ⚖️ đơn giá giờ OT có gồm lương HQ / phụ cấp (Q-4C-12 → Q-M6-05) |
| 7 | **Phần chênh OT nghỉ bù** (NĐ 145 Đ.55) | M4 | Cách M4 đánh dấu giờ OT chọn nghỉ bù – xác minh ở tài liệu 02 |
| 8 | **Phụ cấp đêm** = `GioDem × DonGiaGio × 30 %` | `BangCong.GioDem` | Chỉ giờ đêm trong ca thường; OT đêm đã nằm ở bước 6 |
| 9 | **Phụ cấp HĐ** theo `HopDongPhuCap` (tiền tháng hoặc theo ngày công) | M3 | Q-M6-11 (danh mục phụ cấp chuẩn, PRD §11.2 #18) |
| 10 | **Ăn ca** theo ngày công thực tế × mức / ngày hoặc khoán | `AN_CA` | Q-M6-04 (PRD §11.2 #3) |
| 11 | **SVC** = `QuySVC / TongDiem × DiemCaNhan`; `DiemCaNhan = HeSoDiemSVC × CongThucTe / CongChuan` | `KyLuong`, `CapBac`, `BoPhan` | Chỉ Xoay ca + bộ phận `HuongServiceCharge`; Q-M6-02, Q-M6-03; phần lẻ làm tròn (Q-M6-14) |
| 12 | **Thanh toán khi nghỉ việc / chốt tồn**: phép chưa nghỉ, nghỉ bù còn lại, phép tồn quy đổi | M4 (`ThanhToanNghiViec`, `KyPhepNam`) | ⚖️ đơn giá phép tồn Q-KP-01 |
| 13 | **Biến động kỳ**: thưởng, truy lĩnh, tạm ứng, truy thu, khấu trừ khác | `BienDongLuong` | Q-M6-01 (không có khoản "phạt") |
| 14 | **TongThuNhap** = tổng các khoản thu nhập | — | |
| 15 | **Khấu trừ BH NLĐ** = `min(LuongDongBH, trần) × 10,5 %` (BHTN dùng trần riêng); **0** nếu `CongKhongLuong + CongOmDauThaiSan ≥ BH_NGUONG_TAM_DUNG_NGAY` | `LuongApDungView.LuongDongBaoHiem` | Tăng lương giữa kỳ: dùng mức của đoạn cuối kỳ (*Đề xuất*, Q-M6-17) |
| 16 | **TNCT** = `TongThuNhap − miễn thuế` (chênh OT, ăn ca trong mức) | Tham số | Q-M6-04 |
| 17 | **TNTT** = `TNCT − BH − 15,5tr − 6,2tr × NPT` (≥ 0) | `NguoiPhuThuoc` đã đăng ký hiệu lực trong kỳ | NPT đăng ký trễ tháng → Q-M6-18 |
| 18 | **Thuế TNCN**: cư trú có HĐ ≥ 3 tháng → lũy tiến 5 bậc; HĐ < 3 tháng / thời vụ → 10 % nếu ≥ 2tr trừ khi cam kết 08; không cư trú → 20 % × TNCT | `BieuThueTNCN`, `HoSoThueNam` | Làm tròn thuế (Q-M6-14) |
| 19 | **Đoàn phí** = `LuongDongBH × tỷ lệ` (≤ trần) nếu đoàn viên và bật cấu hình | `NhanVien.LaDoanVienCongDoan` | PRD §11.2 #7 |
| 20 | **Thực lĩnh** = `TongThuNhap − BH − Thuế − ĐoànPhí − TạmỨng − TruyThu − KhấuTrừKhác` (± `TRUY_THU_THUE`/`HOAN_THUE` từ M7) | — | Thực lĩnh âm → cảnh báo chặn trình duyệt (*Đề xuất*, Q-M6-19) |
| 21 | **Snapshot**: HĐ, bộ phận, chức danh, nhóm LĐ, lương, NPT, ngân hàng, tài khoản + `ThamSoSnapshot` (JSON tham số & biểu thuế đã dùng) | `BangLuongChiTiet` | Tái hiện kết quả khi tham số đổi |

**Cảnh báo khi tính** (*Đề xuất*, không chặn trừ khi ghi rõ): NV có bảng công chưa xác nhận; giờ OT chưa phiếu (`GioOTPhatSinhChuaPhieu > 0`); lương đóng BH < lương TTV vùng; thiếu tài khoản ngân hàng; thực lĩnh âm (**chặn**); NV có HĐ nhưng không có bảng công (**chặn**).

**Đi muộn / về sớm:** M5 đã quyết định (Q-M5, D-M5-04) "muộn / sớm không giảm công" và chỉ ghi phút. PRD §7.2 lại nói "trừ theo phút hoặc theo khung phạt" → mâu thuẫn, gộp vào **Q-M6-01**.

### 9.1 Lựa chọn kỹ thuật engine (CLAUDE.md §6)

| Phương án | Đánh giá |
|---|---|
| **Service C# (Application) – khuyến nghị** | Đọc dữ liệu theo lô (≤ 500 NV, ~10 truy vấn), tính trong bộ nhớ bằng các hàm thuần có unit test (PRD §10 yêu cầu unit test engine lương / thuế), ghi trong một transaction. Chạy được trên SQLite trong test. Mục tiêu 500 NV < 30 s dễ đạt |
| Stored procedure | Khó unit test (SQLite không chạy SP), logic thuế lũy tiến / SVC / tách đoạn phức tạp khó bảo trì bằng T-SQL. Không cần cho quy mô một khách sạn |
| View SQL | Chỉ dùng cho báo cáo tổng hợp sau khóa (quỹ lương theo bộ phận) nếu cần – cú pháp chung như các view hiện có |

## 10. Duyệt & khóa (ROADMAP lát "Duyệt & khóa")

- Trình duyệt → GM duyệt / trả lại có lý do (lưu lịch sử; *Đề xuất* dùng `AuditLog` có sẵn hoặc bảng lịch sử riêng – chốt ở 03).
- Khóa: bảng lương + kỳ lương bất biến; phát sinh sự kiện cho M7.
- **Hàng chờ Dashboard**: "Bảng lương chờ duyệt" cho GM; "Bảng lương đã duyệt chờ khóa" cho Kế toán (nối `hangChoDuyet` có sẵn).
- **Điều chỉnh sau khóa**: Kế toán tạo biến động `TRUY_LINH` / `TRUY_THU` ở kỳ sau, ghi tham chiếu kỳ gốc (*Đề xuất*). Có cần **mở khóa** trong trường hợp đặc biệt không → Q-M6-12.

## 11. Đầu ra (PRD §7.4)

| Đầu ra | Mô tả | Ghi chú |
|---|---|---|
| Bảng lương | Lưới NV × khoản, lọc bộ phận, tổng theo bộ phận; drawer chi tiết từng dòng khoản (số lượng, đơn giá, hệ số, số tiền) | Xuất Excel (khuôn `xuatDanhSachHopDong` M3) |
| **Phiếu lương** | NV xem phiếu của mình (`phieuLuongCuaToi`) chỉ khi bảng **đã khóa**; HR / KT / GM xem mọi phiếu | **PDF sinh ở backend** (quyết định 2026-12-27) – tải qua `GET /tep/phieu-luong/{id}` có kiểm quyền (nguồn tệp `INguonTep` mới), không lưu file |
| File chi trả ngân hàng | Excel / CSV: STT, họ tên, số TK, ngân hàng, số tiền, nội dung | Mẫu từng ngân hàng → Q-M6-09 |
| Báo cáo | Quỹ lương theo bộ phận, chi phí OT, BH NLĐ phải nộp, thuế TNCN khấu trừ | Từ bảng đã khóa |

**Thư viện PDF (*Đề xuất*, cần duyệt khi thiết kế 03/04):** QuestPDF (.NET, sinh PDF thuần C#, chạy được trên App Service Linux, không cần LibreOffice). **Điều kiện:** giấy phép QuestPDF Community chỉ miễn phí cho tổ chức có doanh thu dưới ngưỡng quy định trong điều khoản của QuestPDF; khách sạn có thể phải mua giấy phép thương mại → **Q-M6-10**. Phương án dự phòng: phiếu web + CSS in, NV dùng "In / Lưu PDF" của trình duyệt.

## 12. Tác động dữ liệu dự kiến (*Đề xuất* – chưa migration; **chỉ thêm**)

| Thay đổi | Lý do |
|---|---|
| Seed `KhoanLuong` hệ thống (§7), `BieuThueTNCN` 5 bậc hiệu lực 01/01/2026, tham số lương / BH / thuế mới trong `MaThamSo` | Engine cần |
| Bảng hệ số hiệu quả tháng (NV × kỳ × hệ số) – nếu Q-M6-08 chọn bảng riêng | PRD §4.8 |
| `BienDongLuong`: cột tham chiếu kỳ / bảng lương gốc cho truy thu / truy lĩnh | Truy vết |
| `BangLuong`: lý do trả lại, cờ "cần tính lại" (khi công thay đổi) | Luồng duyệt |
| `BangLuongChiTiet`: cờ cảnh báo / danh sách cảnh báo (JSON) | Hiển thị cảnh báo khi trình duyệt |
| Index: `BangLuongChiTiet(BangLuongId, NhanVienId)` duy nhất; `BienDongLuong(KyLuongId, NhanVienId)` | Hiệu năng, chống trùng |

Không đổi tên / xóa cột hiện có. Kiểm tra cấu hình index thực tế trong `LuongConfiguration.cs` ở tài liệu 03.

## 13. Trao đổi với module khác

| Module | Chiều | Nội dung |
|---|---|---|
| M5 | → M6 | `BangCong` đã chốt, `NgayCong` theo ngày (tách đoạn lương); sự kiện mở khóa công → đánh dấu bảng lương cần tính lại |
| M4 | → M6 | Phân đoạn phiếu OT đã duyệt, phần chênh nghỉ bù, thanh toán nghỉ việc, phép tồn quy đổi |
| M3 | → M6 | Lương theo đoạn, phụ cấp HĐ, hình thức trả lương, loại HĐ (< 3 tháng → thuế 10 %) |
| M2 | → M6 | Cư trú, NPT, đoàn viên, cấp bậc (điểm SVC), bộ phận (cờ SVC), tài khoản ngân hàng |
| M6 | → M7 | Bảng lương đã khóa: lương đóng BH, BH NLĐ, TNCT, thuế đã khấu trừ theo NV |
| M7 | → M6 | `TRUY_THU_THUE` / `HOAN_THUE` từ quyết toán năm; cam kết 08 (`HoSoThueNam`) |
| Dashboard | ← M6 | Hàng chờ duyệt / khóa bảng lương |

## 14. Chức năng → API dự kiến → màn hình (*Đề xuất*; tên theo ROADMAP M6 / PRD §9.2)

| Chức năng | Query / Mutation dự kiến | Quyền | Màn hình |
|---|---|---|---|
| Cấu hình khoản lương | `danhSachKhoanLuong`, `taoKhoanLuong`, `capNhatKhoanLuong` | `CAU_HINH.SUA_LUONG` | Cấu hình lương – tab Khoản lương |
| Biểu thuế, tham số | `bieuThueTNCN`, `capNhatBieuThue`, `thamSoHeThong`, `capNhatThamSo` | `CAU_HINH.SUA_LUONG` | Tab Biểu thuế, Tham số |
| Biến động | `bienDongLuong`, `nhapBienDongLuong`, `importBienDongLuong`, `capNhatQuyServiceCharge` | `BANG_LUONG.TINH` | Biến động lương (lưới + import) |
| Tính lương | `tinhLuongThang` | `BANG_LUONG.TINH` | Bảng lương – nút Tính / Tính lại |
| Xem bảng lương | `bangLuong`, `chiTietBangLuong` | `BANG_LUONG.XEM` | Bảng lương nháp + drawer chi tiết |
| Duyệt / khóa | `trinhDuyetBangLuong`, `duyetBangLuong`, `traLaiBangLuong`, `khoaBangLuong` | TINH / DUYET / KHOA | Thanh hành động trạng thái |
| Phiếu lương | `phieuLuongCuaToi`, `phieuLuong` + `GET /tep/phieu-luong/{id}` (PDF) | `PHIEU_LUONG.XEM` | Phiếu lương của tôi; phiếu trong bảng lương |
| File ngân hàng | `xuatFileChiTra` | `BANG_LUONG.KHOA` | Nút trên bảng đã khóa |
| Báo cáo | `baoCaoQuyLuong` | `BANG_LUONG.XEM` | Báo cáo quỹ lương |

## 15. Đề xuất chia đợt (khung – chi tiết ở 06 sau G1)

| Đợt | Nội dung | Phụ thuộc |
|---|---|---|
| **6A** | Seed + cấu hình khoản lương / biểu thuế / tham số; biến động lương (nhập + import); quỹ SVC; hệ số hiệu quả | — |
| **6B** | Engine tính lương (bước 1–21), bảng lương nháp, chi tiết khoản, cảnh báo; bộ ≥ 20 tình huống unit test | 6A |
| **6C** | Trình / duyệt / trả lại / khóa; Dashboard; điều chỉnh sau khóa (truy thu / truy lĩnh) | 6B |
| **6D** | Phiếu lương web + PDF, file ngân hàng, báo cáo quỹ lương, xuất Excel | 6C |
| **6E** | Ca đặc thù: nghỉ việc giữa kỳ, phép tồn quy đổi, NV lương giờ, thuế 10 % / không cư trú, tăng lương giữa kỳ; E2E; dữ liệu mẫu | 6B–6D |

## 16. Tiêu chí nghiệm thu (rút gọn)

1. ≥ 20 tình huống do Kế toán cung cấp khớp tính tay đến từng đồng (gồm: BO / Xoay ca, tăng lương giữa kỳ, OT 3 loại + đêm, nghỉ bù, SVC, NV vào / nghỉ giữa tháng, nghỉ ≥ 14 ngày không đóng BH, vượt trần BH, không cư trú, HĐ < 3 tháng có / không cam kết 08, NPT, đoàn viên, thực lĩnh có tạm ứng, phép tồn quy đổi).
2. Tính 500 NV < 30 s (PRD §10).
3. Bảng đã khóa không sửa được qua mọi API; điều chỉnh chỉ qua kỳ sau.
4. NV chỉ xem được phiếu của mình và chỉ khi bảng đã khóa; TBP không xem được lương.
5. Đổi tham số sau khi khóa không làm đổi kết quả bảng cũ (snapshot).
6. Phiếu PDF hiển thị đúng tiếng Việt, khớp số trên web.

## 17. Rủi ro

| Rủi ro | Mức | Giảm thiểu |
|---|---|---|
| Quy định pháp lý chưa chốt (phạt tiền, miễn thuế OT / ăn ca, đơn giá OT, đoàn phí) | High | Tham số hóa; ⚖️ pháp chế xác nhận trước UAT; tình huống test theo từng phương án |
| Sai số làm tròn giữa hệ thống và bảng tính Excel của Kế toán | High | Chốt quy tắc làm tròn (Q-M6-14) trước 6B; test so khớp từng đồng |
| Dữ liệu đầu vào M3–M5 chưa đầy đủ ở dữ liệu thật (thiếu TK ngân hàng, NPT, phụ cấp) | Medium | Cảnh báo khi tính; checklist dữ liệu trước UAT |
| Tính lại nhiều lần làm phình bảng do xóa mềm | Medium | Q-M6-16 |
| Giấy phép thư viện PDF | Medium | Q-M6-10; phương án dự phòng in trình duyệt |
| Bảo mật dữ liệu lương (lộ qua API / log / phiếu) | High | Kiểm quyền từng bản ghi ở service và endpoint tệp; không log số tiền; test phân quyền |

## 18. Câu hỏi cần xác nhận (Q-M6)

| ID | Câu hỏi | Mức | Ảnh hưởng | Đề xuất BA |
|---|---|---|---|---|
| Q-M6-01 ⚖️ | PRD §7.2 có khoản **Phạt** và "trừ đi muộn theo khung phạt", nhưng BLLĐ Đ.127 cấm phạt tiền; M5 đã chốt muộn / sớm không giảm công. Xử lý thế nào? | Critical | Engine, khoản lương | **Bỏ khoản Phạt.** Đi muộn / về sớm: không trả lương cho thời gian không làm việc (trừ theo phút thực tế sau dung sai) **hoặc** không trừ – Kế toán chọn bằng tham số; mặc định **không trừ** (khớp M5). Khấu trừ bồi thường thiệt hại nhập qua `KHAU_TRU_KHAC` |
| Q-M6-02 | Bếp có thuộc "F&B" để hưởng SVC? (PRD §11.2 #1) | High | SVC | Giữ seed: Bếp **không** hưởng; HR bật `HuongServiceCharge` nếu khác |
| Q-M6-03 | Bảng hệ số điểm SVC theo cấp bậc (PRD §11.2 #4) | High | SVC | Dùng `CapBac.HeSoDiemSVC` hiện có; HR cung cấp bảng điểm trước UAT |
| Q-M6-04 ⚖️ | Ăn ca: mức / ngày hay khoán tháng; miễn thuế trong mức quy định; có tính BH không? (PRD §11.2 #3) | High | Thuế, BH | Theo ngày công thực tế (seed `AN_CA` theo ngày công); miễn thuế đến mức tham số; **không** tính BH |
| Q-M6-05 ⚖️ | Đơn giá giờ OT gồm lương CB hay cả lương hiệu quả / phụ cấp? (Q-4C-12) | High | Tiền OT | Theo NĐ 145 Đ.55 "tiền lương thực trả": **lương CB + lương HQ × hệ số** / công chuẩn / 8; phụ cấp không tính – chờ pháp chế |
| Q-M6-06 | Vùng lương tối thiểu của KS (PRD §11.2 #2, #16) | High | Kiểm tra lương đóng BH, trần BHTN | HR xác nhận; tham số vùng |
| Q-M6-07 ⚖️ | Công đoàn: có tổ chức công đoàn cơ sở? Tỷ lệ & trần đoàn phí? (PRD §11.2 #7) | Medium | Đoàn phí | Mặc định **tắt**; khi bật: 1 % lương đóng BH, trần theo tham số |
| Q-M6-08 | Hệ số hiệu quả tháng: ai nhập (TBP / HR / Kế toán), khoảng giá trị, mặc định khi không nhập? (PRD §11.2 #20) | High | Lương HQ | Kế toán / HR nhập hoặc import theo kỳ, khoảng 0–2, bước 0,1, **mặc định 1,0**; bảng riêng `HeSoHieuQuaThang`. Đề xuất tăng lương (§4.8) để đợt sau |
| Q-M6-09 | Ngân hàng chi trả và mẫu file (Excel / CSV, cột) | Medium | File chi trả | Một mẫu chung cấu hình cột; Kế toán gửi mẫu file ngân hàng đang dùng |
| Q-M6-10 | Chấp nhận dùng QuestPDF (và mua giấy phép thương mại nếu doanh thu KS vượt ngưỡng Community)? | Medium | Phiếu PDF | Đồng ý QuestPDF; nếu không mua giấy phép thì dùng phương án in trình duyệt |
| Q-M6-11 | Danh mục phụ cấp chuẩn và cờ chịu thuế / tính BH từng loại (PRD §11.2 #18) | Medium | Phụ cấp | Giữ 6 loại seed; HR rà trước UAT |
| Q-M6-12 | Có cho **mở khóa** bảng lương trong trường hợp đặc biệt không? Ai được mở? | Medium | Luồng khóa | **Không** mở khóa; mọi sai sót sửa qua kỳ sau (đúng PRD §7.1) |
| Q-M6-13 | NV vào / nghỉ giữa tháng: công chuẩn cả tháng (lương theo công thực tế) hay công chuẩn theo số ngày làm việc trong HĐ? | High | Lương thời gian, SVC | **Công chuẩn cả tháng** (PRD §7.2), lương tự tỷ lệ theo công thực tế |
| Q-M6-14 | Quy tắc làm tròn: từng khoản đến đồng (half-up)? Thuế làm tròn đến đồng hay nghìn? Phần lẻ SVC xử lý thế nào? | High | So khớp Excel | Làm tròn **từng khoản** đến đồng (half away from zero); thuế đến đồng; phần lẻ SVC cộng cho dòng có điểm cao nhất |
| Q-M6-15 | Một bảng lương toàn KS / kỳ hay mỗi bộ phận một bảng duyệt riêng? | Medium | Luồng duyệt | **Một bảng / kỳ**, xem theo bộ phận |
| Q-M6-16 | Khi tính lại bảng Nháp: cho phép **xóa cứng** dòng chi tiết cũ (dữ liệu tính toán, chưa duyệt) thay vì xóa mềm? | Medium | Dữ liệu, hiệu năng | **Có** – ngoại lệ có kiểm soát cho dòng tính của bảng Nháp; ghi `AuditLog` lần tính |
| Q-M6-17 | Tăng lương giữa kỳ: lương đóng BH lấy mức nào? | Medium | BH | Mức hiệu lực **ngày cuối kỳ** (theo thực tế kê khai BH theo tháng) – ⚖️ Kế toán xác nhận |
| Q-M6-18 | NPT đăng ký giữa năm: giảm trừ từ tháng phát sinh nghĩa vụ hay tháng đăng ký? | Medium | Thuế | Tháng đăng ký trên hệ thống; phần chênh xử lý ở quyết toán năm (M7) |
| Q-M6-19 | Thực lĩnh âm (tạm ứng / truy thu lớn): chặn hay chuyển phần âm sang kỳ sau? | Medium | Luồng duyệt | **Chặn** trình duyệt, Kế toán điều chỉnh biến động |
| Q-M6-20 | NV lương giờ (thời vụ / part-time): giờ làm lấy từ `BangCong.GioLamThucTe`? Có đóng BH (PRD §11.2 #15)? | Medium | Engine | Lấy `GioLamThucTe`; HĐ thời vụ ≥ 1 tháng đóng BH trên lương HĐ quy đổi tháng |
| Q-M6-21 | NV xem phiếu lương khi nào: ngay khi khóa hay có thao tác "công bố phiếu"? | Low | UX | Ngay khi khóa |
| Q-M6-22 | Phiếu PDF có cần đặt mật khẩu (VD ngày sinh / CCCD) không? | Low | Bảo mật | **Không** (đã kiểm quyền khi tải); xem lại khi gửi email ở backlog |

## 19. Bước tiếp theo

1. Người dùng duyệt **G0** (phạm vi §2) và **G1** (trả lời / chấp nhận đề xuất Q-M6-01..22).
2. Sau G1: lập bộ `01-dac-ta-yeu-cau` → `07-ke-hoach-kiem-thu` theo khuôn Module 5, cập nhật PRD §7 / §11 theo các câu trả lời.
3. Kế toán chuẩn bị **bộ ≥ 20 tình huống tính tay** (đầu vào + kết quả mong đợi) – cần trước đợt 6B.
