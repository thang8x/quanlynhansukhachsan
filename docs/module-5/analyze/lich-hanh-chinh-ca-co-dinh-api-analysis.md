# Phân tích – Lịch hành chính (BO) & ca HC cố định

| Thuộc tính | Giá trị |
|---|---|
| Module | M5 – Ca xoay vòng & Chấm công |
| Chức năng | Ràng buộc lịch NV khối BO (chỉ HC ⇄ OFF) và ca HC là ca cố định |
| Mã tài liệu | M5-AN-04 |
| Phiên bản / ngày | v0.1 · 2026-12-26 |
| Trạng thái | **Đã duyệt** (2026-12-26) – Q-M5-36 = chặn (điều chỉnh của người dùng), Q-M5-37 / 38 theo đề xuất BA |
| Thực hiện | Claude Code (skill `business-analyze`) |
| Phạm vi khảo sát | Nhánh `develop`, sau đợt 5C (chưa commit) |
| Liên quan | [02 §3.3–3.5](../02-thiet-ke-nghiep-vu.md), [04 §2.1–2.2](../04-thiet-ke-api.md), [05 §3.3–3.5](../05-thiet-ke-giao-dien.md), PRD §1.3 (nhóm lao động) |
| Lộ trình | Sửa **trước đợt 5D** (quyết định người dùng 2026-12-26) |

## 1. Vấn đề người dùng nêu

1. NV khối BO làm theo lịch hành chính: ô lịch chỉ nên là **HC** hoặc **OFF**, nhưng lưới lịch vẫn cho chọn mọi ca.
2. Ca HC là **ca cố định**, không tham gia xoay ca, nhưng FE vẫn cho đưa HC vào mẫu xoay vòng và gán như ca xoay.

## 2. Hiện trạng đã xác minh

| # | Kết luận | Nguồn | Trạng thái |
|---|---|---|---|
| H1 | `Ca` chỉ có cờ `LaCaNghi`; không có thuộc tính phân biệt ca hành chính / cố định | `backend/src/HotelHR.Domain/Entities/CaLich/Ca.cs` | Đã xác minh |
| H2 | Ca HC được nhận diện gián tiếp qua tham số `LICH_HC_MA_CA` (sinh lịch HC, chặn ngừng ca HC – §5a #6) | `LichHanhChinhService`, `CaService` | Đã xác minh |
| H3 | `NhanVien.NhomLaoDong` (BO = 1, XoayCa = 2). Chỉ 2 nơi trong M5 dùng: `LichHanhChinhService` (lọc BO) và `KipService` (chỉ nhận XoayCa vào kíp) | `Enums/NhomLaoDong.cs`, `LichHanhChinhService.cs:51`, `KipService.cs:80` | Đã xác minh |
| H4 | `LichLamViecService.PhanCaAsync` (`phanCaNhanVien`) không kiểm nhóm lao động ⇒ gán được ca xoay cho NV BO | `LichLamViecService.cs` | Đã xác minh |
| H5 | `RangBuocLich` RB-01..11 không có ràng buộc theo nhóm lao động hay loại ca | `RangBuocLich.cs` | Đã xác minh |
| H6 | `DoiCaService` không kiểm nhóm ⇒ NV BO gửi / nhận đổi ca được | `DoiCaService.cs` | Đã xác minh |
| H7 | `MauXoayVongService` chỉ kiểm mỗi ngày đúng một ca và ca thuộc bộ phận ⇒ đưa được ca HC vào mẫu | `MauXoayVongService.cs:89–100` | Đã xác minh |
| H8 | `HangLichDto(NhanVienId, MaNhanVien, HoTen, KipId, MaKip, LaDieuDong, O)` không có `nhomLaoDong` ⇒ FE không phân biệt được hàng BO | `LichLamViecModels.cs:13` | Đã xác minh |
| H9 | `BangGanCa.vue` và trình soạn `FormMauXoayVongView.vue` liệt kê mọi ca của bộ phận + ca dùng chung (gồm HC) | FE | Đã xác minh |
| H10 | Sinh theo mẫu chỉ áp cho NV trong kíp ⇒ NV BO không bị sinh ca xoay (vì kíp chỉ nhận XoayCa) | `LichLamViecService.cs:65–76`, H3 | Đã xác minh |

Kết luận: lỗ hổng nằm ở **phân tay**, **đổi ca** và **mẫu xoay vòng**. Lịch HC tự sinh (job / HR) đúng nghiệp vụ.

## 3. Quy tắc nghiệp vụ đề xuất

| Mã | Quy tắc | Ghi chú |
|---|---|---|
| BR-HC-01 | Ca có cờ `LaCaHanhChinh = true` là ca cố định của khối BO. Seed ca `HC` = true | Thay cho việc dò mã qua tham số khi kiểm; tham số `LICH_HC_MA_CA` vẫn dùng để chọn ca khi sinh lịch |
| BR-HC-02 | Ca hành chính **không** được dùng trong mẫu xoay vòng | Chặn khi tạo / sửa mẫu |
| BR-HC-03 | Ô lịch của NV nhóm BO tại ngày d chỉ nhận **ca hành chính** hoặc **ca nghỉ (OFF)** | Áp cho phân tay, đổi ca; sinh theo mẫu đã an toàn (H10) |
| BR-HC-04 | NV nhóm **xoay ca không được gán ca hành chính** (Q-M5-36 – người dùng chốt 2026-12-26) | ⛔ E8044 |
| BR-HC-05 | NV BO không tham gia đổi / nhường ca (Q-M5-37) | ⛔ E8045 (gửi hoặc nhận) |
| BR-HC-06 | BO: ngày lễ chỉ OFF (⛔ E8044 – làm lễ qua phiếu OT M4). T7 / CN được bật HC khi đổi ngày nghỉ; tuần ISO có > 5 ngày HC ⇒ ⚠️ **W8043** (gợi ý lập phiếu OT) (Q-M5-38) | Kiểm trên lịch đã chồng cả lô như RB khác |

Nhóm lao động xét **tại ngày d** (02 §10: "NV đổi nhóm lao động"). Hiện `NhanVien.NhomLaoDong` chỉ có giá trị hiện tại, không lịch sử ⇒ ràng buộc dùng nhóm hiện tại (giới hạn đã biết, giống công chuẩn 5D).

## 4. Thay đổi đề xuất

### 4.1 Database (migration add-only)
| Bảng | Thay đổi |
|---|---|
| `Ca` | Thêm `LaCaHanhChinh bit NOT NULL DEFAULT 0`; `UPDATE` seed ca HC = 1 (qua `HasData`) |
| CHECK | `CK_Ca_HanhChinhKhongNghi`: không đồng thời `LaCaNghi = 1` và `LaCaHanhChinh = 1` |

Không xóa / sửa dữ liệu lịch hiện có. Dữ liệu vi phạm cũ (BO đang có ca xoay; mẫu đang chứa ca HC) phát hiện bằng truy vấn đọc ở §6 và báo HR xử lý tay.

### 4.2 Backend
| Thành phần | Thay đổi |
|---|---|
| `CaService` | Tạo / sửa ca nhận `laCaHanhChinh` (chỉ HR – phạm vi toàn KS); ca HC không đặt `LaCaNghi` |
| `MauXoayVongService` | Chi tiết mẫu có ca `LaCaHanhChinh` ⇒ lỗi **E8043** (đề xuất) |
| `RangBuocLich` | Thêm **RB-12** ⛔ E8044: (a) NV BO + ca không phải HC / OFF; (b) NV xoay ca + ca HC; (c) NV BO + ngày lễ + ca HC. **RB-13** ⚠️ W8043: NV BO > 5 ngày HC trong tuần ISO |
| `NapRangBuocLich` | Nạp thêm `NhomLaoDong` của NV và cờ `LaCaHanhChinh` của ca |
| `LichLamViecService.PhanCaAsync`, `CongBoLich` | Dùng RB-12 (qua bộ kiểm chung) – ô vi phạm trả kết quả từng ô như RB khác |
| `DoiCaService`, `ungVienDoiCa` | Người gửi hoặc người nhận là BO ⇒ **E8045**; ứng viên loại NV BO |
| `LichLamViecModels` | `HangLichDto` thêm `NhomLaoDong NhomLaoDong` |
| `CaDto` | Thêm `LaCaHanhChinh` |

### 4.3 GraphQL (đề xuất)
| Type / field | Thay đổi | Kiểu |
|---|---|---|
| `Ca.laCaHanhChinh` | Mới | `Boolean!` |
| `TaoCaInput.laCaHanhChinh`, `CapNhatCaInput.laCaHanhChinh` | Mới, mặc định `false` | `Boolean` |
| `HangLich.nhomLaoDong` | Mới | `NhomLaoDong!` (enum đã có: `BO`, `XOAY_CA`) |

Không đổi tên operation hiện có; tương thích ngược (field thêm mới).

### 4.4 Frontend
| Màn hình | Thay đổi |
|---|---|
| Form ca | Ô chọn "Ca hành chính (cố định)" – chỉ HR |
| Trình soạn mẫu xoay vòng | Bảng chọn ca lọc bỏ ca `laCaHanhChinh` |
| Lưới lịch – `BangGanCa` | Lựa chọn ca theo hàng đang chọn: hàng BO chỉ hiện HC + OFF; nếu chọn nhiều ô lẫn BO và xoay ca thì chỉ hiện ca hợp lệ cho mọi ô |
| Lưới lịch – hàng BO | Nhãn nhóm "BO" cạnh tên; phím tắt bật / tắt HC ⇄ OFF; gõ mã ca khác bị bỏ qua kèm thông báo E8044 |
| Đổi ca | Ẩn nút đổi ca trong "Lịch của tôi" với NV BO; `ungVienDoiCa` loại NV BO |

i18n: E8043, E8044, E8045, W8043 (+ nhãn mới) đủ vi / en / fr.

## 5. Luồng sau khi sửa

```mermaid
flowchart TD
  A[TBP chọn ô lịch NV] --> B{NV nhóm BO?}
  B -- Có --> C[Bảng gán chỉ HC / OFF]
  B -- Không --> D[Bảng gán ca xoay + OFF<br/>không có HC]
  C --> E[phanCaNhanVien]
  D --> E
  E --> F[RangBuocLich RB-01..12]
  F -- RB-12 vi phạm --> G[Ô lỗi E8044]
  F -- Hợp lệ --> H[Lưu nháp / công bố]
```

## 6. Dữ liệu hiện có cần rà (chỉ đọc)

```sql
-- NV BO đang có ca không phải HC / OFF (chưa xóa mềm)
SELECT l.NhanVienId, l.Ngay, c.Ma
FROM LichLamViec l JOIN NhanVien n ON n.Id = l.NhanVienId JOIN Ca c ON c.Id = l.CaId
WHERE n.NhomLaoDong = 1 AND c.LaCaNghi = 0 AND c.Ma <> (SELECT TOP 1 GiaTri FROM ThamSoHeThong WHERE Ma = 'LICH_HC_MA_CA' ORDER BY NgayHieuLuc DESC);
-- Mẫu xoay vòng đang chứa ca HC
SELECT m.Ma, ct.NgayThu FROM MauXoayVongChiTiet ct JOIN MauXoayVong m ON m.Id = ct.MauXoayVongId
JOIN Ca c ON c.Id = ct.CaId WHERE c.Ma = (SELECT TOP 1 GiaTri FROM ThamSoHeThong WHERE Ma = 'LICH_HC_MA_CA' ORDER BY NgayHieuLuc DESC);
```
Tên bảng / cột đối chiếu với `ThamSoHeThong` (Ma, GiaTri, NgayHieuLuc) và `MauXoayVongChiTiet` (MauXoayVongId, NgayThu, CaId); NV đã nghỉ việc nên lọc thêm khi chạy thật.

## 7. Kiểm thử đề xuất

| ID | Kịch bản | Kỳ vọng |
|---|---|---|
| TC-HC-01 | Tạo mẫu có ca HC | E8043 |
| TC-HC-02 | `phanCaNhanVien` NV BO ca S | Ô lỗi E8044, ô khác trong lô vẫn lưu |
| TC-HC-03 | NV BO HC → OFF ngày thường | Lưu được |
| TC-HC-04 | NV BO OFF → HC ngày T7 (tuần 6 ngày HC) / ngày lễ | Lưu được + W8043 / ⛔ E8044 |
| TC-HC-04b | NV xoay ca được gán ca HC | ⛔ E8044 |
| TC-HC-05 | Đổi ca có NV BO (gửi / nhận) | E8045 |
| TC-HC-06 | Sinh lịch HC job / thủ công | Không hồi quy |
| TC-HC-07 | `congBoLich` có ô BO vi phạm cũ | Chặn công bố (⛔ như RB khác) |
| TC-HC-08 | FE: hàng BO chỉ thấy HC / OFF; mẫu không thấy HC | Playwright / vitest |
| Hồi quy | Toàn bộ test RB-01..11, đổi ca, lịch HC, M4 | Xanh |

## 8. Câu hỏi cần xác nhận

| ID | Câu hỏi | Mức | Đề xuất BA |
|---|---|---|---|
| Q-M5-36 | NV xoay ca có được gán ca hành chính không? | Medium | ✅ **Không** – người dùng chốt 2026-12-26 (khác đề xuất BA ban đầu) |
| Q-M5-37 | NV BO có được đổi / nhường ca không? | Medium | ✅ Không – lịch BO chỉ thay đổi bằng HC ⇄ OFF do TBP / HR (duyệt 2026-12-26) |
| Q-M5-38 | NV BO OFF → HC vào T7 / CN / lễ tính thế nào? | High | ✅ Ngày lễ: không cho (làm lễ ⇒ phiếu OT M4). T7 / CN: cho khi đồng thời chuyển một ngày HC trong cùng tuần ISO sang OFF (đổi ngày nghỉ, giữ 40h); thiếu cặp ⇒ ⚠️ W8036 hiện có + gợi ý lập phiếu OT (duyệt 2026-12-26; cảnh báo dùng mã mới W8043 vì W8036 không bắt được tuần 6 ngày của BO) |

## 9. Tác động tài liệu (áp sau khi duyệt)

| Tài liệu | Thay đổi |
|---|---|
| 01 | BR-HC-01..06; FR-CA-xx (cờ ca HC), FR-LICH ràng buộc BO |
| 02 | §3.3 bổ sung BR-HC; §3.5 thêm RB-12; §5 đổi ca loại trừ BO (nếu duyệt) |
| 03 | §3.1 `Ca.LaCaHanhChinh` + CHECK |
| 04 | `Ca.laCaHanhChinh`, `HangLich.nhomLaoDong`, mã E8043 / E8044 / E8045 / W8043 |
| 05 | §3.3 form ca, §3.4 trình soạn mẫu, §3.5 bảng gán theo nhóm |
| 06 | Việc sửa B5B-fix (≈ 1 ngày) chèn trước 5D |
| 07 | TC-HC-01..08 |
