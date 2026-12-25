# Khái quát chức năng – Module 5: Ca xoay vòng & Chấm công

| Thuộc tính | Giá trị |
|---|---|
| Module | M5 – Ca xoay vòng & Chấm công (ROADMAP M5, PRD §5) |
| Mã tài liệu | M5-BA-01 |
| Ngày phân tích | 2026-12-25 |
| Trạng thái | **Đã duyệt G1 (2026-12-25)** – Q-M5-01..27 theo đề xuất BA |
| Thực hiện | Claude Code (BA, skill `business-analyze`) |
| Phạm vi khảo sát | Nhánh `develop` sau đợt 4F (chưa commit 4B–4F), `backend/src`, `frontend/src`, `docs/PRD.md` v0.13, `docs/ROADMAP.md`, `docs/module-4/` |
| Tài liệu liên quan | PRD §1.3, §2, §5, §7.2, §8, §9.2 · ROADMAP M5 · [module-4/02 §2](../../module-4/02-thiet-ke-nghiep-vu.md) (nguồn lịch) · [module-4/04 §7](../../module-4/04-thiet-ke-api.md) (interface cắm) |

Ký hiệu độ tin cậy: *Đã xác minh* (có trong code / schema), *Theo PRD* (tài liệu đã duyệt), *Đề xuất* (BA đề xuất, chờ duyệt), *TBD* (chưa xác định).

---

## 1. Mục tiêu

1. TBP xếp ca cho bộ phận chạy 24/7 bằng **mẫu xoay vòng** và **kíp**. Hệ thống tự sinh lịch, TBP chỉnh tay rồi công bố.
2. Mỗi lần phân / đổi ca được kiểm **ràng buộc luật lao động** (nghỉ giữa hai ca ≥ 12h, nghỉ tuần) và định biên.
3. Dữ liệu vào / ra (import Excel, nhập tay, giải trình) được **ghép vào ca** để ra kết quả từng ngày công: muộn, sớm, giờ làm, giờ đêm, trạng thái.
4. Cuối tháng có **bảng công đã chốt** cho từng NV, gộp nghỉ / OT của M4, làm đầu vào M6 (lương).
5. Thay **lịch quy ước** của M4 bằng lịch phân ca thật, và đối chiếu giờ OT với giờ quét, mà **không làm đổi số dư phép đã trừ**.

## 2. Phạm vi

| Trong phạm vi M5 | Ngoài phạm vi |
|---|---|
| Danh mục ca (đoạn giờ, qua đêm, ca gãy, nghỉ giữa ca, dung sai, số công) | Tính tiền lương, OT, phụ cấp đêm (M6) |
| Mẫu xoay vòng, kíp, gán NV vào kíp | Tích hợp máy chấm công thật (thiết kế bảng log chung để cắm sau) |
| Định biên bộ phận × ca × loại ngày | Phân bổ chi phí cho bộ phận nhận khi điều động (chỉ ghi dữ liệu `BoPhanLamViecId`) |
| Lịch làm việc: sinh theo mẫu, lịch hành chính cho BO, phân tay, công bố, khóa | Ứng dụng di động, thông báo đẩy |
| Đổi ca / nhận ca (đơn `DoiCa`) | Quy chế thưởng / phạt chuyên cần (M6 / backlog) |
| Import log Excel, nhập tay, lịch sử import | |
| Engine ghép log → `NgayCong`; giải trình quên chấm (đơn `GiaiTrinhChamCong`) | |
| Bảng công tháng, TBP xác nhận, HR chốt / mở khóa (hợp nhất chốt kỳ M4) | |
| Nguồn lịch M5 cho `ILichLamViecNguon`, cài đặt `IGioThucTeNguon` | |
| Self-service: Lịch của tôi, Công của tôi; hàng chờ Dashboard | |

## 3. Căn cứ pháp lý & đối chiếu PRD

| Nội dung | Căn cứ | PRD | Ghi chú |
|---|---|---|---|
| Giờ làm bình thường ≤ 8h/ngày, ≤ 48h/tuần | BLLĐ 2019 Đ.105 | §1.3 (BO 40h, Xoay ca 48h) | Khớp |
| Làm việc ban đêm 22:00–06:00 | BLLĐ Đ.106 | §5.1 (giờ đêm) | Khớp với `OT_DEM_TU/DEN` của M4 |
| Nghỉ giữa giờ ≥ 30 phút (ca đêm ≥ 45 phút), tính vào giờ làm | BLLĐ Đ.109 khoản 1 | §5.1 (30–60 phút, có / không tính công) | ⚖️ Luật quy định nghỉ giữa giờ **tính vào thời giờ làm việc** khi làm liên tục ≥ 6h; PRD cho chọn "không tính công" → Q-M5-15 |
| Nghỉ chuyển ca ≥ 12h trước khi chuyển sang ca khác | BLLĐ Đ.109 khoản 3 | §5.4 ⛔ 12h | Khớp |
| Nghỉ hằng tuần ≥ 24h liên tục; nếu không bố trí được thì bình quân ≥ 4 ngày / tháng | BLLĐ Đ.111 | §5.4 ⚠️ | Đề xuất kiểm thêm "4 ngày / tháng" (Q-M5-16) |
| Không được phạt tiền, cắt lương thay xử lý kỷ luật | BLLĐ Đ.127 | – | Phút muộn chỉ là dữ liệu; M6 trả lương theo thời gian thực làm, không "phạt" (Q-M5-05) |
| OT chỉ tính khi có phiếu đã duyệt | Quy chế nội bộ | §5.5 | Khớp M4 |

## 4. Tác nhân & quyền (*Đã xác minh* `Domain/Common/DanhSachQuyen.cs`, `Infrastructure/Data/Seed/VaiTroMacDinh.cs`)

Ký hiệu phạm vi seed: T = toàn khách sạn, B = bộ phận, C = cá nhân. Vai trò: 1 Admin, 2 HR, 3 TBP, 4 Kế toán, 5 GM, 6 NV.

| Mã quyền | Seed | Dùng cho (M5) |
|---|---|---|
| `CA.XEM` | 1T 2T 3B 4T 5T | Xem ca, mẫu, kíp, định biên |
| `CA.QUAN_LY` | 1T 2T 3B | Tạo / sửa ca, mẫu, kíp, gán kíp, định biên (TBP: ca riêng của bộ phận + ca dùng chung chỉ xem) |
| `LICH.XEM` | 1T 2T 3B 4T 5T 6C | Xem lịch (NV: lịch của mình) |
| `LICH.QUAN_LY` | 2T 3B | Sinh lịch, phân ca, công bố |
| `CHAM_CONG.XEM` | 1T 2T 3B 4T 5T 6C | Bảng chấm công ngày, công của tôi |
| `CHAM_CONG.SUA` | 2T 3B | Nhập tay, tính lại ngày công |
| `CHAM_CONG.IMPORT` | 2T | Import Excel |
| `DON.TAO` / `DON.DUYET` / `DON.XEM` | (M4) | Đơn đổi ca, giải trình: gửi / duyệt / xem |
| `BANG_CONG.XEM` | 2T 3B 4T 5T | Bảng công tháng |
| `BANG_CONG.XAC_NHAN` | 3B | TBP xác nhận bảng công bộ phận |
| `BANG_CONG.CHOT` | 2T | HR chốt (dùng chung với chốt kỳ đơn từ M4 – D-M4-07) |
| `BANG_CONG.MO_KHOA` | 1T 2T | Mở khóa |

**Kết luận:** M5 **không cần quyền mới**. Ma trận PRD §2 khớp seed.
- Một lệch nhỏ: PRD ghi Admin "CRUD" ca, seed cũng cho Admin `CA.QUAN_LY` T. Không đổi.

## 5. Hiện trạng code (*Đã xác minh* 2026-12-25)

| Thành phần | Có sẵn | Thiếu (cho M5) |
|---|---|---|
| Entity + cấu hình EF + bảng trong migration khởi tạo | `Ca`, `CaDoanGio`, `MauXoayVong`, `MauXoayVongChiTiet`, `Kip`, `DinhBien`, `LichLamViec` (UQ `NhanVienId + Ngay`), `LogChamCong` (IX `NhanVienId + ThoiDiem`), `LichSuImportChamCong`, `NgayCong` (UQ `LichLamViecId`, UQ `NhanVienId + Ngay`), `DonDoiCa`, `DonGiaiTrinhChamCong`, `KyLuong`, `BangCong`, `XacNhanBangCongBoPhan`; `NhanVien.KipId` | Một số cột (§14). `IAppDbContext` **chưa khai báo** DbSet của các bảng M5 (chỉ `AppDbContext` có), trừ `KyLuong` |
| Enum | `TrangThaiLich` (Nhap / DaCongBo / DaKhoa), `TrangThaiNgayCong` (8 trạng thái), `NguonChamCong` (ImportExcel / NhapTay / MayChamCong), `TrangThaiBangCong` (Nhap / DaXacNhan / DaChot), `LoaiNgay` (NgayThuong / CuoiTuan / NgayLe), `LoaiDon` (DoiCa = 3, GiaiTrinhChamCong = 4) | `NguonChamCong.GiaiTrinh`, `NguonLich` (§14) |
| Service / GraphQL | Không có service M5 nào | Toàn bộ |
| Điểm cắm của M4 | `ILichLamViecNguon` + `LichQuyUocService`, dùng bởi 7 service M4 (CapPhep, DuyetDon, KiemTraDonNghi, LichNghiPhep, TinHieuBaoHiemDonNghi, NgayNghiTuan, TinhPhieuOT). `IGioThucTeNguon` khai báo trong 04 §7, chưa có cài đặt. `KyDonTuService` (chốt kỳ bằng `KyLuong.DaChotCong`) | Cài đặt nguồn lịch M5; hợp nhất chốt |
| Dashboard | `LoaiHangCho.DoiCa / GiaiTrinhChamCong / BangCong` với `DaTrienKhai = false` | Đếm thật |
| FE | Mục menu `sap-co` mốc M5: `ca-lich.ca`, `ca-lich.lich`, `cham-cong.ngay`, `cham-cong.bang-cong`, `ca-nhan.lich`, `ca-nhan.cham-cong` | Toàn bộ màn hình |
| Excel | `DocumentFormat.OpenXml` 3.5.1; xuất file qua query trả `TepXuatDto` (`KyDonTuQueries`) | Đọc file import |

## 6. Ca (PRD §5.1)

- **BR-CA-01** *(Theo PRD)*: Mã ca duy nhất (UQ đã có). Ca thường có 1 đoạn giờ, ca gãy có 2 đoạn. Ca `LaCaNghi` (OFF) không có đoạn giờ.
- **BR-CA-02** *(Đề xuất)*: Các đoạn không chồng nhau. Ca kéo dài tổng ≤ 24h tính từ đầu đoạn 1. Đoạn có giờ kết thúc < giờ bắt đầu thì qua nửa đêm. Ca luôn thuộc **ngày bắt đầu**.
- **BR-CA-03** *(Đề xuất)*: Giờ chuẩn của ca = tổng thời lượng các đoạn, trừ `PhutNghiGiuaCa` nếu nghỉ giữa ca **không** tính công. Giờ đêm chuẩn = phần giao với 22:00–06:00.
  - Hệ thống hiện số giờ chuẩn và giờ đêm khi nhập.
  - Cảnh báo khi `SoCongQuyDoi` lệch giờ chuẩn / 8.
- **BR-CA-04** *(Đề xuất)*: Ca đã dùng trong lịch thì không xóa, chỉ **ngừng dùng**. Sửa đoạn giờ không làm đổi lịch / ngày công đã chốt; kỳ đang mở được tính lại (§10).
- **BR-CA-05** *(Theo PRD)*: Ca có `BoPhanId` chỉ phân được cho NV thuộc bộ phận đó hoặc NV được điều động sang. `BoPhanId = null` là ca dùng chung.
- **Seed** *(Đề xuất)*:
  - `HC` (hành chính 08:00–17:00, nghỉ 60 phút không tính công, 1 công).
  - `OFF` (ca nghỉ).
  - Dữ liệu mẫu: `S` 06–14, `C` 14–22, `D` 22–06, `G` 06–10 + 17–21.

## 7. Mẫu xoay vòng & kíp (PRD §5.2)

- **BR-MX-01**: Mẫu có `SoNgayChuKy` = N. Mỗi ngày thứ 1..N có đúng 1 ca (UQ đã có), ca OFF được phép.
  - Đổi N thì xóa / thêm chi tiết tương ứng.
  - Mẫu đang được kíp dùng thì sửa chỉ ảnh hưởng **lịch sinh sau đó**.
- **BR-MX-02**: Kíp = bộ phận + mẫu + `NgayBatDauChuKy` (ngày ứng với ngày thứ 1).
  - Ca của kíp vào ngày d = chi tiết `((d − NgayBatDauChuKy) mod N) + 1`. Phép mod luôn không âm, nên d trước ngày bắt đầu vẫn tính được.
- **BR-MX-03**: NV thuộc tối đa 1 kíp (`NhanVien.KipId` đã có). Gán kíp chỉ cho NV đang làm, cùng bộ phận với kíp. Nhóm BO không gán kíp.
  - Đổi kíp giữa tháng chỉ ảnh hưởng lịch sinh sau đó.
- Ví dụ Lễ tân 3 ca 4 kíp, chu kỳ 8 `S S C C D D OFF OFF`: kíp A bắt đầu 01/01, B 03/01, C 05/01, D 07/01 ⇒ mỗi ngày có đủ S / C / D và một kíp nghỉ.

## 8. Định biên (PRD §5.3)

- **BR-DB-01**: Số người tối thiểu theo bộ phận × ca × loại ngày (UQ đã có).
  - Loại ngày của ngày d: `NgayLe` nếu d có trong danh mục `NgayLe` (M4); `CuoiTuan` nếu T7 / CN; còn lại `NgayThuong`.
- **BR-DB-02**: Đếm người theo lịch của bộ phận **làm việc** của ngày đó (`BoPhanLamViecId ?? BoPhanId`), trừ NV có đơn nghỉ đã duyệt cả ngày. Thiếu thì hiện ⚠️ đỏ, không chặn.
- **BR-DB-03** *(Đề xuất)*: Sau khi có định biên, lịch nghỉ phép M4 dùng định biên thay cho tham số `LICH_NGHI_CANH_BAO_TY_LE` (module-4/05 §… ghi hẹn M5). Thay đổi này để **đợt riêng / backlog** vì chạm màn hình M4 đã duyệt (Q-M5-24).

## 9. Lịch làm việc (PRD §5.4)

### 9.1 Trạng thái *(Theo PRD, enum đã có)*

```mermaid
stateDiagram-v2
  [*] --> Nhap: sinh theo mẫu / phân tay
  Nhap --> DaCongBo: congBoLich (TBP / HR)
  DaCongBo --> DaCongBo: sửa sau công bố (ghi vết, báo NV)
  DaCongBo --> DaKhoa: chốt bảng công kỳ chứa ngày
  DaKhoa --> DaCongBo: mở khóa kỳ
```

- NV chỉ thấy dòng `DaCongBo` / `DaKhoa`.
- Nguồn lịch (§11) chỉ đọc dòng đã công bố.

### 9.2 Sinh lịch

- **BR-LICH-01 – Sinh theo mẫu**: input là bộ phận (hoặc danh sách kíp) + khoảng ngày (≤ 62 ngày). Với mỗi NV trong kíp, mỗi ngày trong khoảng, sinh một dòng `Nhap`. Quy tắc với dòng đã có:
  - Không ghi đè dòng đã công bố.
  - Không ghi đè dòng phân tay, trừ khi chọn "ghi đè bản nháp".
  - Bỏ qua ngày ngoài thời gian làm việc của NV (trước ngày vào / sau ngày nghỉ).
  - Có **xem trước** số dòng thêm / bỏ qua / xung đột.
- **BR-LICH-02 – Lịch hành chính (BO)** *(D-M5-03, đã duyệt)*: NV nhóm BO được sinh tự động `HC` cho T2–T6 và `OFF` cho T7 / CN.
  - Ngày lễ: theo `LichQuyUoc.PhanLoai` của M4, dùng lại hàm, nên ngày nghỉ bù lễ cũng là nghỉ. Ngày lễ sinh `OFF`, đánh dấu lễ qua danh mục `NgayLe`.
  - Sinh ở trạng thái **đã công bố**.
  - Job ngày 20 hằng tháng sinh tháng sau. HR bấm "Sinh lịch hành chính" khi cần.
- **BR-LICH-03 – Phân tay**: TBP chọn ô (NV × ngày) và ca, hoặc xóa ca.
  - Mỗi NV mỗi ngày có tối đa 1 dòng.
  - Ngày không phân ca ⇒ không có dòng.
  - NV xoay ca có ngày không có dòng sẽ dùng nguồn quy ước (§11) và bị cảnh báo khi chốt (§13).

### 9.3 Ràng buộc khi phân / đổi ca (*Theo PRD*, chi tiết *Đề xuất*)

| Mã | Mức | Ràng buộc | Cách kiểm |
|---|---|---|---|
| RB-01 | ⛔ | Trùng ca / chồng giờ | Khoảng giờ thực của ca ngày d chồng với khoảng của ca ngày d − 1 (qua đêm) hoặc d + 1 |
| RB-02 | ⛔ | Nghỉ < 12h giữa hai ca liên tiếp | Kết thúc ca trước → bắt đầu ca sau < `LICH_NGHI_GIUA_CA_TOI_THIEU_GIO` (12). Bỏ qua ca OFF |
| RB-03 | ⛔ | NV có đơn nghỉ **đã duyệt cả ngày** | `DonNghiPhepNgay` (M4) ngày d, phần nghỉ = 1. Đơn nửa ngày ⇒ ⚠️ |
| RB-04 | ⛔ | Ngày ngoài thời gian làm việc của NV | Trước `NgayVaoLam` / sau `NgayNghiViec` |
| RB-05 | ⛔ | HĐ chưa hiệu lực | Không có HĐ hiệu lực phủ ngày d (M3 `luongApDungTheoNgay` / HĐ hiệu lực) |
| RB-06 | ⚠️ (*Đề xuất* hạ từ ⛔) | Chứng chỉ bắt buộc hết hạn | Chưa có dữ liệu "chứng chỉ bắt buộc theo chức danh" ⇒ chỉ cảnh báo chứng chỉ của NV hết hạn trước ngày d (Q-M5-14) |
| RB-07 | ⚠️ | Không có 24h nghỉ liên tục trong tuần (T2–CN), và bình quân < 4 ngày nghỉ / tháng | Khoảng trống giữa các ca |
| RB-08 | ⚠️ | Vượt giờ OT tháng / năm dự kiến | Lấy từ `TranOT` của M4 |
| RB-09 | ⚠️ | Thiếu định biên | BR-DB-02 |
| RB-10 | ⛔ | Ngày thuộc kỳ đã chốt | `KyLuong.TrangThai ≠ Mo` |
| RB-11 | ⛔ | Ca riêng của bộ phận khác | BR-CA-05 |

- Lỗi ⛔ chặn lưu với từng ô. Cảnh báo ⚠️ được lưu và hiện trên lưới.
- Khi công bố: còn ⛔ thì không công bố được; ⚠️ thì hỏi xác nhận.

### 9.4 Công bố & sửa sau công bố

- **BR-LICH-04**: Công bố theo bộ phận × khoảng ngày, chuyển mọi dòng `Nhap` sang `DaCongBo`. Ghi thời điểm công bố.
- **BR-LICH-05** *(Đề xuất, Q-M5-13)*: Sau công bố, TBP vẫn sửa được ngày **từ hôm nay trở đi**.
  - Ngày đã qua: chỉ HR (`LICH.QUAN_LY` T) sửa, kèm lý do.
  - Mọi lần sửa: ghi audit, đánh dấu `DaThayDoiSauCongBo`, NV thấy nhãn "Đã đổi" trên Lịch của tôi.
  - Sửa lịch ⇒ tính lại ngày công ngày đó (§10).
- **BR-LICH-06**: Chốt bảng công ⇒ mọi dòng của kỳ sang `DaKhoa`. Mở khóa ⇒ trở lại `DaCongBo`.

### 9.5 Đổi ca / nhận ca (đơn `DonDoiCa`, PRD §5.4)

```mermaid
stateDiagram-v2
  [*] --> ChoNguoiNhan: A gửi (DON.TAO C)
  ChoNguoiNhan --> ChoDuyet: B đồng ý
  ChoNguoiNhan --> TuChoi: B từ chối
  ChoNguoiNhan --> DaHuy: A hủy
  ChoDuyet --> DaDuyet: TBP duyệt ⇒ cập nhật lịch
  ChoDuyet --> TuChoi: TBP từ chối
  ChoDuyet --> DaHuy: A hủy
```

- `TrangThaiDon` hiện không có "chờ người nhận".
  - *Đề xuất*: dùng `ChoDuyet` + `ThoiDiemNguoiNhanDongY = null` để biểu thị "chờ B". TBP chỉ thấy đơn trong hộp duyệt khi B đã đồng ý.
  - Cách này không thêm giá trị enum dùng chung với M4.
- **BR-DC-01**: Hai loại.
  - **Đổi ca**: A ↔ B cùng ngày, hoặc hai ngày khác nhau.
  - **Nhường ca**: A trao ca ngày d cho B, B đang OFF hoặc không có ca ngày d; A thành OFF.
  - Không có "nhả ca trống" (Q-M5-12).
- **BR-DC-02**: A, B cùng bộ phận. Các dòng lịch phải `DaCongBo`, ngày ≥ hôm nay, kỳ mở.
- **BR-DC-03**: Khi duyệt, kiểm lại RB-01…RB-11 cho **cả A và B** sau hoán đổi. Có ⛔ thì không duyệt được.
  - Duyệt thì cập nhật `LichLamViec` (đổi `CaId` / `NhanVienId` theo loại), ghi lịch sử duyệt, tính lại ngày công.
- **BR-DC-04**: Dòng lịch đã đổi giữ `DaThayDoiSauCongBo` và tham chiếu đơn (qua lịch sử duyệt / audit).

## 10. Chấm công (PRD §5.5)

### 10.1 Nguồn log

- **Import Excel** (`CHAM_CONG.IMPORT`): cột `MaNhanVien`, `Ngay` (dd/MM/yyyy), `GioVao`, `GioRa` (HH:mm; `GioRa < GioVao` ⇒ hôm sau), `GhiChu`.
  - **BR-CC-01**: Kiểm từng dòng: mã NV tồn tại, định dạng, ít nhất 1 giờ, trùng dòng trong file, ngày thuộc kỳ đã chốt, ngày ngoài thời gian làm việc. Dòng hợp lệ vẫn nhập; dòng lỗi vào báo cáo.
  - **BR-CC-02** *(Đề xuất)*: Ghi đè theo NV + `Ngay`: xóa mềm log nguồn `ImportExcel` của các lần import **trước** có cùng NV + ngày ghi nhận, rồi ghi log mới.
    - Cần cột `LogChamCong.NgayGhiNhan` (§14).
    - Cùng một file được phép nhiều dòng cùng NV + ngày (ca gãy quét 4 lần) (Q-M5-19).
  - **BR-CC-03**: Lưu `LichSuImportChamCong` (tên file, số dòng hợp lệ / lỗi, JSON lỗi). Tối đa `CC_IMPORT_TOI_DA_DONG` (10.000) dòng / file. File mẫu tải qua query trả `TepXuatDto`.
- **Nhập tay** (`CHAM_CONG.SUA`, TBP bộ phận / HR):
  - **BR-CC-04**: Nhập giờ vào / ra cho một ngày công, lý do bắt buộc, ghi log nguồn `NhapTay` + audit. Ngày thuộc kỳ đã chốt thì chặn.
- **Giải trình** (đơn `DonGiaiTrinhChamCong`): §10.4.

### 10.2 Engine ghép log → `NgayCong` *(Theo PRD, chi tiết Đề xuất)*

Với mỗi dòng lịch đã công bố (NV, ngày d, ca), ta có:
- `B` = đầu đoạn 1, `E` = cuối đoạn cuối, theo giờ địa phương (`NgayGio`), có tính qua đêm.
- `B'`, `E'` = mốc chuẩn sau khi điều chỉnh theo đơn nửa ngày (§10.3).

| Bước | Quy tắc |
|---|---|
| 1. Check-in | Log **đầu tiên** trong [B − `CC_VAO_TRUOC_PHUT` (120), B + `CC_VAO_SAU_PHUT` (240)] |
| 2. Check-out | Log **cuối cùng** trong [E − `CC_RA_TRUOC_PHUT` (240), E + `CC_RA_SAU_PHUT` (360)], sau check-in |
| 3. Một log nằm trong cả hai cửa sổ | Gán cho check-in, nếu log đó gần B hơn E; ngược lại gán cho check-out |
| 4. Ca gãy | Chỉ xét check-in đầu đoạn 1 và check-out cuối đoạn cuối. Log giữa ca (nếu có) bỏ qua ở M5 (Q-M5-19) |
| 5. Muộn / sớm | `PhutDiMuon` = max(0, vào − B'); `PhutVeSom` = max(0, E' − ra). Nếu ≤ dung sai của ca thì = 0, vượt thì giữ **toàn bộ** số phút (tham số `CC_TRU_TOAN_BO_KHI_VUOT_DUNG_SAI`, Q-M5-03) |
| 6. Giờ làm thực tế | Phần giao [vào, ra] với các đoạn của ca, trừ nghỉ giữa ca không tính công |
| 7. Giờ đêm | Phần giờ làm thực tế giao 22:00–06:00 (phụ cấp đêm 30% – M6) |
| 8. Giờ OT phát sinh | Giờ có mặt ngoài [B, E]: (B − vào)⁺ + (ra − E)⁺. **Chỉ hiển thị** (PRD §5.5) |
| 9. Trạng thái | Bảng ưu tiên §10.3 |
| 10. Số công | §10.3 |

Ca OFF:
- Không sinh `NgayCong`.
- Log rơi vào ngày OFF được báo "có mặt ngày nghỉ", gợi ý lập phiếu OT (Q-M5-08).

### 10.3 Trạng thái & số công *(Đề xuất)*

Thứ tự ưu tiên:
1. **NghiLe**: ngày d là lễ theo `NgayLe` và NV **không** có ca làm (ca OFF hoặc HC nhóm BO). Số công lễ = 1.
2. **NghiPhep / NghiBu**: có đơn nghỉ đã duyệt (M4 `DonNghiPhepNgay`).
   - Cả ngày: trạng thái theo nhóm loại nghỉ; công nghỉ = 1 × `SoCongQuyDoi`.
   - Nửa ngày: phần nghỉ 0,5 + phần làm xét theo nửa ca còn lại (`B'` / `E'` dời 1/2 thời lượng).
3. Chấm công:
   - Không log ⇒ **VangKhongPhep**.
   - Chỉ có vào hoặc chỉ có ra ⇒ **ThieuCham**.
   - Đủ vào / ra: muộn > 0 ⇒ **DiMuon**; sớm > 0 ⇒ **VeSom** (cả hai ⇒ DiMuon, phút sớm vẫn lưu); còn lại **DuCong**.

**Số công làm** (Q-M5-05):
- Đủ vào / ra ⇒ `SoCongQuyDoi` của ca (trừ phần nghỉ nửa ngày). Phút muộn / sớm tổng hợp riêng; M6 trả lương theo thời gian thực làm.
- `ThieuCham` ⇒ 0 công, chờ giải trình. `VangKhongPhep` ⇒ 0.

**Làm ca vào ngày lễ** (NV xoay ca có ca làm trong ngày lễ): trạng thái theo chấm công, kèm cảnh báo `W` "làm ngày lễ – cần phiếu OT lễ" cho tới khi có phiếu OT M4 phủ ca (Q-M5-08).

### 10.4 Giải trình quên chấm / đi muộn (đơn `DonGiaiTrinhChamCong`)

- **BR-GT-01**: NV gửi cho ngày công của mình có trạng thái `ThieuCham`, `DiMuon`, `VeSom` hoặc `VangKhongPhep`.
  - Hạn trong `CC_GIAI_TRINH_HAN_NGAY` (3) ngày sau ngày công **và** trước khi kỳ chốt.
  - Ghi giờ vào / ra đề nghị (ít nhất một) + lý do.
- **BR-GT-02**: TBP bộ phận duyệt 1 cấp (`DON.DUYET` B / T).
  - Duyệt ⇒ ghi log nguồn `GiaiTrinh` (enum mới) cho giờ đề nghị, tính lại ngày công.
  - Từ chối / hủy như đơn M4.
- **BR-GT-03**: Mỗi ngày công chỉ có 1 đơn giải trình đang chờ.

### 10.5 Tính lại ngày công *(D-M5-04, đã duyệt)*

- Hàm thuần `TinhNgayCong` + service `NgayCongService.TinhLaiAsync(nhanVienIds, tuNgay, denNgay)`. Gọi sau:
  - import / nhập tay / duyệt giải trình;
  - sửa / công bố lịch, duyệt đổi ca;
  - duyệt / hủy / đổi thời gian đơn nghỉ M4 (hook vào `DuyetDonService`);
  - thêm / xóa ngày lễ.
- Job hằng đêm tính lại ngày hôm qua và 7 ngày trước (bắt log đến muộn).
- Kỳ đã chốt (`KyLuong ≠ Mo`) không bao giờ tính lại.
- Không sửa trực tiếp kết quả ngày công; chỉ sửa qua log nhập tay / giải trình. `NgayCong.LaNhapTay` chỉ đánh dấu ngày có log nhập tay (Q-M5-25, 02 §8).

## 11. Nguồn lịch M5 & chuyển từ lịch quy ước *(D-M5-02, đã duyệt, Q-M5-01)*

Cài đặt mới `LichPhanCaNguon : ILichLamViecNguon` (bọc `LichQuyUocService`). Với từng NV × ngày:

| Có dòng `LichLamViec` đã công bố / đã khóa? | Kết quả `NgayLich` |
|---|---|
| Có, ca làm (không OFF) | Ngày lễ (theo `LichQuyUoc.PhanLoai` / `NgayLe`) ⇒ `Le`; còn lại `LamViec`, `GioChuan` = giờ chuẩn của ca |
| Có, ca OFF | `Le` nếu là ngày lễ, ngược lại `NghiTuan` |
| Không | Kết quả của lịch quy ước M4 (giữ hành vi cũ) |

- **Không đổi số dư đã trừ**: đơn nghỉ đã gửi / duyệt lưu snapshot `DonNghiPhepNgay` (*Đã xác minh* M4). Đơn mới mới dùng nguồn mới.
  - Phiếu OT đã duyệt giữ phân đoạn snapshot.
  - Hệ quả: một đơn chờ duyệt có thể khác số ngày với nguồn mới. M4 đã kiểm lại khi duyệt (`KiemTraDonNghi`), có thể báo lệch. Chấp nhận.
- Khai báo ngày nghỉ tuần (`NgayNghiTuanKhaiBao`) vẫn có hiệu lực cho ngày chưa có lịch. Màn khai báo M4 giữ nguyên, ghi chú "ngày đã có lịch phân ca thì theo lịch".
- Lịch nghỉ phép M4 (Gantt) dùng nguồn mới tự động qua interface.

## 12. Đối chiếu OT với giờ quét (`IGioThucTeNguon`, *D-M5-05, đã duyệt*)

- Cài đặt từ `NgayCong` / log: trả [vào, ra] thực tế của NV quanh ngày OT.
- **Xác nhận giờ OT (M4)**:
  - Form xác nhận gợi ý giờ = giao của khoảng đã duyệt với [vào, ra].
  - TBP nhập vượt giờ quét ⇒ cảnh báo **W** (không chặn), bắt buộc ghi chú.
  - Không có log ⇒ cảnh báo "không có dữ liệu chấm công".
- **Không tự sinh phiếu**: giờ dư không phiếu chỉ hiện ở `GioOTPhatSinh` và bảng công ("giờ dư chưa có phiếu").
- **Làm ngày lễ theo lịch** (D-M4-06 hẹn M5): bảng công / lưới lịch có nút "Lập phiếu OT lễ từ lịch". Nút mở form lập phiếu M4 đã điền sẵn NV + giờ ca. Dùng lại `taoPhieuOT`, không thêm mutation.

## 13. Bảng công tháng & chốt (PRD §5.6)

- **BR-BC-01 – Tổng hợp** *(Đề xuất)*: `BangCong` = 1 dòng / NV / kỳ, tính lại được khi kỳ mở. Các cột:

| Cột | Nguồn |
|---|---|
| `CongChuan` | PRD §7.2: BO = số ngày T2–T6; Xoay ca = số ngày − số CN. Tính theo thời gian làm việc của NV trong tháng |
| `CongThucTe` | Σ `NgayCong.SoCong` (phần làm) |
| `CongPhepNam`, `CongNghiBu`, `CongViecRiengCoLuong`, `CongKhongLuong`, `CongOmDauThaiSan` | Từ đơn nghỉ đã duyệt M4 theo nhóm `LoaiNghi` (dùng lại tổng hợp `tongHopNghiVaOTThang`) |
| `CongNghiLe` | Ngày lễ áp dụng cho NV trong thời gian làm việc, kể cả ngày lễ có làm (giờ làm trả qua phiếu OT lễ) – xem 02 §7.1, Q-M5-26 |
| `CongVangKhongPhep` | Đếm `VangKhongPhep` |
| `TongPhutDiMuon / VeSom`, `GioLamThucTe`, `GioDem` | Σ `NgayCong` |
| `GioOT150 / 200 / 300 / OTDem` | Σ phân đoạn OT đã xác nhận (M4 `PhieuOTPhanDoan`) theo nhóm hệ số |

- **BR-BC-02 – Xác nhận**: TBP xác nhận bảng công bộ phận (`BANG_CONG.XAC_NHAN`) ⇒ ghi `XacNhanBangCongBoPhan`, các `BangCong` của bộ phận sang `DaXacNhan`.
  - Hạn = ngày `BANG_CONG_HAN_XAC_NHAN_NGAY` (2) tháng sau → `KyLuong.HanXacNhanCong`.
  - Sau xác nhận, sửa dữ liệu bộ phận đó ⇒ tự hủy xác nhận (về `Nhap`) và báo TBP.
- **BR-BC-03 – Chốt** *(D-M5-06, đã duyệt, Q-M5-09)*: **một thao tác** chốt kỳ dùng chung cờ `KyLuong.DaChotCong` với M4. Điều kiện:
  - (a) Điều kiện "việc dở" của M4 (đơn / phiếu chờ).
  - (b) Không còn đơn đổi ca / giải trình chờ.
  - (c) Mọi bộ phận đã xác nhận. Quá hạn: HR chốt thay được kèm lý do (Q-M5-11).
  - (d) Không còn NV xoay ca có ngày làm việc **không có lịch** (⚠️, HR xác nhận được).
  - Chốt ⇒ `BangCong.DaChot`, lịch kỳ `DaKhoa`, ghi `ThoiDiemChotCong`.
  - Mutation M4 `chotKyDonTu` gọi cùng service. FE M4 chuyển sang dùng màn bảng công (Q-M5-09).
- **BR-BC-04 – Mở khóa** (`BANG_CONG.MO_KHOA`, lý do bắt buộc): chỉ từ `DaChotCong` (chưa tính lương).
  - `BangCong` về `Nhap`; **xóa các xác nhận bộ phận** của kỳ; lịch về `DaCongBo`; ghi audit (Q-M5-10).

## 14. Thay đổi dữ liệu dự kiến (*Đề xuất* – chưa migration; chỉ **thêm**, không xóa / đổi tên)

| Bảng / enum | Thay đổi | Lý do |
|---|---|---|
| `IAppDbContext` | Khai báo DbSet các bảng M5 | Service tầng Application cần (*Đã xác minh* đang thiếu) |
| `NguonChamCong` | + `GiaiTrinh = 4` | Phân biệt log từ giải trình |
| enum mới `NguonLich` | `MauXoayVong = 1, HanhChinh = 2, PhanTay = 3, DoiCa = 4` | Biết dòng lịch sinh từ đâu (ghi đè khi sinh lại) |
| `LichLamViec` | + `Nguon` (NguonLich), `ThoiDiemCongBo` (UTC, null), `DaThayDoiSauCongBo` (bit) | BR-LICH-01 / 04 / 05 |
| `LogChamCong` | + `NgayGhiNhan` (date, null) + IX `(NhanVienId, NgayGhiNhan, Nguon)` | Ghi đè import theo NV + ngày (BR-CC-02) |
| `NgayCong` | + `SoCongNghi` (decimal 4,2), `GioOTCongNhan` (decimal 6,2), `MaCanhBao` (nvarchar 100, danh sách mã W), `ThoiDiemTinh` (UTC) | Phần nghỉ trong ngày, OT đã có phiếu, cảnh báo, truy vết tính lại |
| `BangCong` | + `GioOTPhatSinhChuaPhieu`, `SoNgayThieuCham` (int), `ThoiDiemTongHop` (UTC) | Kiểm soát trước chốt |
| `XacNhanBangCongBoPhan` | + `GhiChu`; UQ `(KyLuongId, BoPhanId)` lọc chưa xóa | Một xác nhận hiệu lực / bộ phận |
| `KyLuong` | Không đổi (dùng `HanXacNhanCong`, `ThoiDiemChotCong` sẵn có) | – |
| Tham số | `CC_VAO_TRUOC_PHUT` 120, `CC_VAO_SAU_PHUT` 240, `CC_RA_TRUOC_PHUT` 240, `CC_RA_SAU_PHUT` 360, `CC_TRU_TOAN_BO_KHI_VUOT_DUNG_SAI` true, `CC_GIAI_TRINH_HAN_NGAY` 3, `CC_IMPORT_TOI_DA_DONG` 10000, `LICH_NGHI_GIUA_CA_TOI_THIEU_GIO` 12, `LICH_NGHI_TUAN_TOI_THIEU_GIO` 24, `LICH_HC_MA_CA` 'HC', `LICH_HC_NGAY_SINH` 20, `BANG_CONG_HAN_XAC_NHAN_NGAY` 2 | Có ngày hiệu lực như tham số M4 |
| Seed | Ca `HC`, `OFF` | Lịch hành chính, mẫu xoay vòng |

## 15. Trao đổi với module khác

| Module | M5 nhận | M5 cung cấp |
|---|---|---|
| M2 Nhân sự | NV, bộ phận, nhóm lao động, ngày vào / nghỉ, chứng chỉ | – |
| M3 Hợp đồng | HĐ hiệu lực theo ngày (RB-05) | – |
| M4 Nghỉ & OT | `NgayLe`, `LichQuyUoc`, `DonNghiPhepNgay`, `PhieuOTPhanDoan`, `TranOT`, chốt kỳ, hộp duyệt đơn | `ILichLamViecNguon` (lịch phân ca), `IGioThucTeNguon`, hook tính lại khi đơn đổi trạng thái |
| M6 Lương | – | `BangCong` đã chốt; giờ đêm thường (phụ cấp đêm); phút muộn / sớm |

## 16. Chức năng → yêu cầu → API dự kiến → màn hình (*Đề xuất*; tên theo PRD §9.2 khi đã có)

| Chức năng | FR | Query | Mutation | Màn hình |
|---|---|---|---|---|
| Danh mục ca | FR-CA-01…03 | `danhSachCa`, `chiTietCa` | `taoCa`, `capNhatCa`, `ngungCa` | Ca & mẫu xoay vòng › tab Ca |
| Mẫu xoay vòng | FR-MX-01…02 | `danhSachMauXoayVong`, `chiTietMauXoayVong` | `taoMauXoayVong`, `capNhatMauXoayVong` | tab Mẫu xoay vòng (trình soạn) |
| Kíp | FR-MX-03…04 | `danhSachKip` | `taoKip`, `capNhatKip`, `ganKipNhanVien` | tab Kíp |
| Định biên | FR-DB-01…02 | `danhSachDinhBien`, `kiemTraDinhBien` | `luuDinhBien` | tab Định biên; hàng định biên trên lưới |
| Lịch | FR-LICH-01…07 | `lichLamViecBoPhan`, `xemTruocSinhLich`, `kiemTraRangBuocLich`, `lichCuaToi` | `sinhLichTheoMau`, `sinhLichHanhChinh`, `phanCaNhanVien`, `congBoLich` | Lịch phân ca (lưới NV × ngày); Lịch của tôi |
| Đổi ca | FR-DC-01…04 | `donCuaToi` / `donChoDuyet` (M4, thêm loại), `chiTietDonDoiCa`, `doiCaChoToiDongY` | `deNghiDoiCa`, `dongYDoiCa`, `tuChoiNhanCa`, `duyetDoiCa`, `tuChoiDoiCa`, `huyDoiCa` | Lịch của tôi › Đổi ca; hộp Duyệt đơn tab Đổi ca |
| Import | FR-CC-01…03 | `tepMauImportChamCong`, `danhSachLichSuImport`, `chiTietLichSuImport` | `importLogChamCong` | Chấm công › Import |
| Ngày công | FR-CC-04…07 | `bangChamCongNgay`, `chiTietNgayCong`, `congCuaToi` | `nhapChamCongThuCong`, `tinhLaiNgayCong` | Chấm công (bảng ngày); Công của tôi |
| Giải trình | FR-GT-01…03 | `chiTietDonGiaiTrinh` + hộp duyệt | `guiGiaiTrinhChamCong`, `duyetGiaiTrinh`, `tuChoiGiaiTrinh`, `huyGiaiTrinh` | Công của tôi › Giải trình; hộp Duyệt đơn |
| Bảng công | FR-BC-01…05 | `bangCongThang`, `trangThaiBangCong`, `xuatBangCongThang` | `tongHopBangCong`, `xacNhanBangCongBoPhan`, `chotBangCong`, `moKhoaBangCong` | Bảng công |
| Dashboard | FR-DASH-01 | `tongQuanDashboard.hangChoDuyet` (+ DoiCa, GiaiTrinh, BangCong) | – | Khối Hàng chờ |

## 17. Tiêu chí nghiệm thu (rút gọn)

1. Lễ tân 3 ca 4 kíp, chu kỳ 8: sinh 1 tháng ⇒ ngày nào cũng đủ S / C / D, không lỗi 12h.
2. Bếp ca gãy 06–10 + 17–21: log 05:55 / 21:10 ⇒ đủ công, giờ làm 8h, 0 phút muộn.
3. Ca đêm 22:00–06:00: log 21:58 ngày d và 06:03 ngày d + 1 ⇒ ngày công thuộc ngày d, giờ đêm 8h.
4. Import 1 file có 3 dòng lỗi ⇒ các dòng còn lại nhập. Import lại ⇒ ghi đè, không nhân đôi log.
5. Quên chấm ra ⇒ `ThieuCham`. Giải trình được duyệt ⇒ `DuCong`.
6. Đơn phép đã duyệt trước khi có lịch: số ngày đã trừ **không đổi** sau khi công bố lịch.
7. Bảng công tháng khớp tính tay cho dữ liệu mẫu Lễ tân và Bếp. Chốt ⇒ không sửa được lịch / công / đơn của kỳ. Mở khóa có lý do.
8. OT: xác nhận giờ vượt giờ quét ⇒ có cảnh báo.

## 18. Rủi ro

| Rủi ro | Mức | Giảm thiểu |
|---|---|---|
| Đổi nguồn lịch làm M4 tính khác cho đơn chờ duyệt | Medium | Snapshot `DonNghiPhepNgay`; kiểm lại khi duyệt (M4) |
| Engine ghép log sai với ca qua đêm / ca gãy | High | Hàm thuần + bộ test biên (≥ 30 ca) |
| Hiệu năng tính lại cả bộ phận × tháng | Medium | Tính theo lô NV × khoảng ngày, 1 truy vấn / bảng; 300 NV × 31 ngày ≈ 9.300 dòng |
| Hợp nhất chốt kỳ với M4 làm vỡ màn hình M4 đã duyệt | Medium | Giữ mutation M4, cùng service; E2E-46 chạy lại |
| Import file lớn / sai định dạng | Medium | Giới hạn dòng, đọc tuần tự OpenXml, báo lỗi theo dòng |
| Dữ liệu thiếu lịch cho NV xoay ca ⇒ bảng công thiếu | Medium | Cảnh báo khi chốt (BR-BC-03 d) |

## 19. Câu hỏi đã chốt (Q-M5)

> **Quyết định (2026-12-25)**: người dùng chấp nhận **toàn bộ cột "Đề xuất BA"** của Q-M5-01..27 làm quyết định. Các mục ⚖️ (Q-M5-15, Q-M5-26) và Q-M5-08 được áp dụng ngay, pháp chế xác nhận trước UAT; nếu pháp chế đổi ý chỉ cần đổi tham số / quy tắc tương ứng.

| Mã | Câu hỏi | Mức | Đề xuất BA | Ảnh hưởng |
|---|---|---|---|---|
| Q-M5-01 | Chuyển nguồn lịch: theo **từng NV × ngày** (có lịch thì dùng lịch, không có thì quy ước), hay theo **bộ phận từ một ngày cắt** do HR đặt? | High | Theo NV × ngày (§11) – không cần ngày cắt, triển khai dần | M4 tính ngày nghỉ, OT |
| Q-M5-02 | Cửa sổ ghép log | Medium | Vào [−2h, +4h], ra [−4h, +6h] quanh mốc ca; tham số | Engine |
| Q-M5-03 | Đi muộn vượt dung sai: tính toàn bộ số phút hay chỉ phần vượt? | Medium | Toàn bộ (tham số bật / tắt) | Phút muộn → M6 |
| Q-M5-04 | Không log nào trên ngày có ca ⇒ `VangKhongPhep`; chỉ 1 log ⇒ `ThieuCham` | Medium | Đồng ý như vậy | Trạng thái, giải trình |
| Q-M5-05 | Đi muộn / về sớm có làm giảm **số công** không? | High | Không giảm công; phút muộn / sớm tổng hợp riêng, M6 trả lương theo thời gian thực làm (Đ.127 cấm phạt tiền) | Lương |
| Q-M5-06 | Giờ có mặt ngoài ca không có phiếu OT: chỉ hiển thị, không trả | Low | Đồng ý (PRD §5.5) | – |
| Q-M5-07 | Xác nhận giờ OT vượt giờ quét: chặn hay cảnh báo? | Medium | Cảnh báo W + ghi chú bắt buộc | M4 xác nhận giờ |
| Q-M5-08 | NV xoay ca có ca làm ngày lễ theo lịch: tự sinh phiếu OT lễ (300%) hay TBP lập? | **High** | Không tự sinh; cảnh báo trên ngày công / bảng công, nút "Lập phiếu OT lễ từ lịch"; HR không chốt được khi còn ngày lễ làm việc chưa có phiếu (⚠️ xác nhận được) | Tiền lễ |
| Q-M5-09 | Gộp "chốt kỳ đơn từ" (M4) và "chốt bảng công" thành một thao tác? | Medium | Gộp: một service, một cờ; `chotKyDonTu` giữ làm bí danh; màn "Chốt kỳ & tổng hợp" M4 trỏ sang Bảng công | M4 FE / API |
| Q-M5-10 | Mở khóa kỳ: có xóa xác nhận của TBP không? | Medium | Có – TBP phải xác nhận lại | Quy trình |
| Q-M5-11 | Quá hạn xác nhận (ngày 2), HR chốt thay được không? | Medium | Được, lý do bắt buộc, ghi bộ phận chưa xác nhận | Chốt |
| Q-M5-12 | Có cho "nhả ca trống" (không người nhận) không? Đổi ca khác bộ phận? | Medium | Không nhả trống; chỉ cùng bộ phận | Đổi ca |
| Q-M5-13 | Sửa lịch đã công bố: TBP sửa ngày tương lai, ngày đã qua chỉ HR + lý do? | Medium | Đồng ý | Lịch |
| Q-M5-14 | "Chứng chỉ bắt buộc hết hạn" (PRD ⛔): chưa có dữ liệu chứng chỉ bắt buộc theo chức danh | Medium | M5 hạ thành ⚠️ cho chứng chỉ hết hạn của NV; quy định chứng chỉ bắt buộc → backlog | Ràng buộc RB-06 |
| Q-M5-15 | Nghỉ giữa ca "không tính công" có trái Đ.109 (nghỉ giữa giờ tính vào giờ làm khi làm liên tục ≥ 6h)? | High ⚖️ | Mặc định seed: **tính công**; giữ tùy chọn cho ca có nghỉ ăn trưa dài (HC 60 phút) – pháp chế xác nhận | Giờ làm, công |
| Q-M5-16 | Nghỉ tuần: kiểm 24h liên tục / tuần và bình quân 4 ngày / tháng | Low | Cả hai, mức ⚠️ | Ràng buộc |
| Q-M5-17 | Công chuẩn Xoay ca = số ngày − số CN (PRD §7.2) cả khi NV vào / nghỉ giữa tháng? | Low | Tính trên khoảng làm việc của NV | Bảng công |
| Q-M5-18 | NV BO có chấm công không? Có cờ "miễn chấm công" (GĐ bộ phận…) không? | Medium | Có chấm; thêm cờ miễn chấm → backlog nếu HR cần | Engine |
| Q-M5-19 | Ca gãy: có cần quét giữa ca (4 lần) để xác định vắng giữa ca? | Medium | M5 chỉ xét đầu / cuối; log giữa ca lưu, chưa dùng | Engine, import |
| Q-M5-20 | Hạn giải trình 3 ngày? | Low | 3 ngày, tham số | Giải trình |
| Q-M5-21 | Điều động tạm thời: ai xác nhận công ngày làm ở bộ phận khác? | Low | TBP bộ phận gốc; bộ phận nhận chỉ xem lịch | Quyền |
| Q-M5-22 | Đơn nghỉ nửa ngày với ca 8h của xoay ca: buổi sáng = nửa đầu ca? | Medium | Nửa đầu / nửa sau thời lượng ca | Engine |
| Q-M5-23 | Lịch hành chính BO tự sinh và **công bố luôn**? | Low | Có; TBP sửa như lịch thường | Lịch |
| Q-M5-24 | Lịch nghỉ phép M4 chuyển sang dùng định biên thay tỷ lệ 30%? | Low | Để backlog sau M5 (chạm màn đã duyệt) | M4 UI |
| Q-M5-25 | Sửa trực tiếp kết quả ngày công (không qua log) có cho phép? | Medium | Không; chỉ sửa qua nhập tay log / giải trình để giữ truy vết. `LaNhapTay` chỉ đánh dấu có log nhập tay | Toàn vẹn dữ liệu |
| Q-M5-26 | Làm ca ngày lễ (xoay ca): ngày đó tính **1 công lễ (100%) + giờ OT lễ 300% theo phiếu**, công làm = 0 (02 §4.4 #2, §7.1 `CongNghiLe`)? | **High** ⚖️ | Đồng ý (Đ.112 + Đ.98: làm ngày lễ hưởng ≥ 300% chưa kể tiền lương ngày lễ) – tránh trả trùng; khác §13 cũ "ngày lễ NV không làm" | Bảng công, M6 |
| Q-M5-27 | Admin có cần `LICH.QUAN_LY` không (seed hiện tại: không)? | Low | Giữ seed; Admin cấp quyền qua vai trò tùy biến nếu cần | Quyền |

### Cập nhật PRD (đã áp vào PRD v0.14, 2026-12-25)
- §5.4: thêm lịch hành chính tự sinh cho BO; quy tắc sửa sau công bố; đổi ca chỉ cùng bộ phận, không nhả trống.
- §5.5: cửa sổ ghép log, quy tắc trạng thái / số công, ghi đè import theo NV + ngày, hạn giải trình.
- §5.6: chốt bảng công hợp nhất chốt kỳ đơn từ; điều kiện chốt; mở khóa xóa xác nhận.
- §6.0: ghi "nguồn lịch theo NV × ngày" (Q-M5-01).
- §9.2: bổ sung tên API mới (§16).
