# Bộ dữ liệu mẫu kiểm thử Hotel HRMS (`database/seed`)

> **CHỈ dùng cho môi trường `HotelHR_Dev`.** Mọi script đều có guard `IF DB_NAME() <> N'HotelHR_Dev' RAISERROR(...)` để chặn chạy nhầm lên Production.
> Toàn bộ dữ liệu là giả lập (`TD001`–`TD045`, tiền tố `TD`, `NguoiTao = 'seed-td'`, email `@testdata.invalid`, đường dẫn `/demo-fake/...`). **Giữ nguyên** `NV000001`, `HD-2026-00001` và toàn bộ dữ liệu gốc từ EF Core `HasData`.

## 1. Danh sách file & thứ tự thực thi

Bắt buộc thêm cờ **`-I`** (`QUOTED_IDENTIFIER ON`) do Schema có nhiều filtered unique index.

| Thứ tự | File | Nội dung |
|---:|---|---|
| 1 | `01_master.sql` | Khung lương/SVC `CapBac`, `NguoiKyDaiDien`, `MauVanBan*` (metadata giả), 6 `Ca` xoay vòng/đêm/gãy, `NgayLe` 2026–2027, `MauXoayVong`, `Kip`, `DinhBien`, `KhoanLuong`, `BieuThueTNCN` (5 bậc 2026), **45 `NhanVien`** (9 TBP + 36 NV), liên kết tài khoản demo, `NguoiPhuThuoc`, `ChungChi`, `TaiLieu` (metadata giả), 3 `KyLuong` (`11/2026`, `12/2026`, `01/2027`) |
| 2 | `02_operation.sql` | Tuyển dụng (8 phiếu, 20 hồ sơ, phỏng vấn, đề nghị), Quyết định & Bổ nhiệm (21 QĐ, 10 bổ nhiệm), `HopDong` & `PhuLucHopDong` (phá vòng FK 2 chiều), `LichLamViec` (3 mốc `11/2026–01/2027`), `LogChamCong` & `NgayCong`, `KyPhepNam`, `DonTu` TPH (nghỉ phép, OT xuyên năm, đổi ca, giải trình), `SoDuNghi`, `XacNhanBangCongBoPhan` & `BangCong` `11/2026` |
| 3 | `03_finance.sql` | `HoSoThueNam`, `BienDongLuong`, `BangLuong`/`BangLuongChiTiet`/`KhoanLuongDong` kỳ `11/2026` (tính trực tiếp theo quy định 2026), `HoSoKeKhai`, `BienDongBaoHiem`, `HoSoHuongCheDo`, `BangDongBaoHiem*`, `QuyetToanThueChiTiet`, `ChungTuKhauTruThue` |
| 4 | `04_verify.sql` | Kiểm tra số lượng bản ghi, phân bổ 9 khối, toàn vẹn liên module (= 0 vi phạm), 3 views, tổng quỹ lương/BHXH/SVC, liên kết tài khoản demo |
| 5 | `test_invalid_constraints.sql` | 9 kiểm thử phủ định (`INV-01`..`INV-09`), luôn `ROLLBACK` |
| 6 | `99_rollback.sql` | Gỡ sạch chỉ dữ liệu `seed-td`, giữ nguyên `NV000001` & dữ liệu gốc |

## 2. Hướng dẫn chạy nhanh

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -C -I -b -f 65001 -d HotelHR_Dev -i database\seed\01_master.sql
sqlcmd -S ".\SQLEXPRESS" -E -C -I -b -f 65001 -d HotelHR_Dev -i database\seed\02_operation.sql
sqlcmd -S ".\SQLEXPRESS" -E -C -I -b -f 65001 -d HotelHR_Dev -i database\seed\03_finance.sql
sqlcmd -S ".\SQLEXPRESS" -E -C -I -b -f 65001 -d HotelHR_Dev -i database\seed\04_verify.sql
sqlcmd -S ".\SQLEXPRESS" -E -C -I -b -f 65001 -d HotelHR_Dev -i database\seed\test_invalid_constraints.sql
```

Chạy hoàn tác an toàn:

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -C -I -b -f 65001 -d HotelHR_Dev -i database\seed\99_rollback.sql
```

## 3. Quy định Việt Nam năm 2026 áp dụng trong `03_finance.sql`

- **Lương tối thiểu vùng I (NĐ 293/2025/NĐ-CP):** `5.310.000` đ/tháng (trần BHTN `106.200.000` đ).
- **Lương cơ sở / tham chiếu (NĐ 161/2026/NĐ-CP):** `2.530.000` đ/tháng (trần BHXH/BHYT `50.600.000` đ; trần đoàn phí `253.000` đ).
- **Tỷ lệ đóng:** NLĐ `10,5%` (BHXH `8%`, BHYT `1,5%`, BHTN `1%`) + Đoàn phí `0,5%` (QĐ 61/QĐ-TLĐ); DN `21,5%` (HT `14%`, ÔĐ-TS `3%`, TNLĐ `0,5%`, BHYT `3%`, BHTN `1%`) + KPCĐ `2%`.
- **Thuế TNCN 2026 (NQ 110/2025/UBTVQH15):** giảm trừ bản thân `15.500.000` đ/tháng, NPT `6.200.000` đ/tháng, biểu lũy tiến **5 bậc** (`5% / 10% / 20% / 30% / 35%`). Không cư trú: `20%`. Thời vụ không cam kết 08: `10%`.

## 4. Phân bố 45 nhân sự (`TD001`–`TD045`)

| Khối cấp 1 | Tổng | TBP | Ghi chú kịch bản tiêu biểu |
|---|---:|---|---|
| `FO` (Tiền sảnh) | 7 | `TD001` | `TD003` (`nv.demo`, XĐTH sắp hết hạn), `TD004` (`moi.demo`, thử việc từ tuyển dụng), `TD005` (XĐTH lần 2 sắp hết), `TD006` (KSK sắp hết), `TD007` (thời vụ có CK08) |
| `HK` (Buồng phòng) | 8 | `TD008` | `TD009` (kiêm nhiệm), `TD011` (thai sản), `TD012` (nghỉ KL đúng 14 ngày), `TD013` (nghỉ việc `25/11`), `TD014` (phụ cấp độc hại), `TD015` (sàn vùng I `5.310.000`) |
| `FB` (F&B Service) | 8 | `TD016` (`tbp.demo`) | `TD017` (OT xuyên năm `31/12→01/01`), `TD018` (`nvfb.demo`), `TD020` (OT 32h = 80% trần), `TD021` (2 phụ lục), `TD022` (thời vụ 10%), `TD023` (từ tuyển dụng, HĐ chờ duyệt) |
| `BEP` (Bếp, SVC=0) | 7 | `TD024` | `TD025`/`TD028` (ca gãy), `TD026` (ATTP hết hạn), `TD027` (XĐTH lần 2 còn 20 ngày), `TD029` (thiếu log + giải trình), `TD030` (lương giờ `35k/h`) |
| `KT` (Kỹ thuật, SVC=0) | 3 | `TD031` | `TD032` (OT nghỉ tuần chờ duyệt), `TD033` (PCCC sắp hết) |
| `AN` (An ninh, SVC=1) | 3 | `TD034` | `TD035` (ca đêm), `TD036` (nghỉ việc `30/11`, truy thu BHXH) |
| `SM` (Kinh doanh, BO) | 3 | `TD037` | `TD038` (2 phụ lục tăng lương), `TD039` (không cư trú, thuế 20%) |
| `HCNS` (BO) | 3 | `TD040` (`gm.demo`) | `TD040` (lương 55tr chạm trần BHXH 50.6tr), `TD041` (`hr.demo`), `TD042` (vào làm `01/07/2026`) |
| `KTOAN` (BO) | 3 | `TD043` (`kt.demo`) | `TD044` (1 NPT), `TD045` (HĐ `Nhap`) |
