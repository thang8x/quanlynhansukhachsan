# Module 5 – Ca xoay vòng & Chấm công

> PRD: [§5](../PRD.md#5-phân-hệ-3--ca-làm-việc-xoay-vòng--chấm-công) (Phân hệ 3 trong PRD, mốc **M5** sau khi đánh số lại – PRD v0.12 §11.1 #27).
> Phân tích: [analyze/](analyze/README.md) · Lộ trình: [ROADMAP M5](../ROADMAP.md#m5--ca-xoay-vòng--chấm-công) · Kế thừa: [Module 4](../module-4/README.md).
> Trạng thái: **Đã duyệt G1 → G4** (2026-12-25). Chưa viết code, chưa tạo migration. Tiến độ: [TIEN_DO.md](TIEN_DO.md).

Module 5 vận hành **lịch ca 24/7** và tạo ra **bảng công tháng đã chốt** làm đầu vào cho lương (M6):
- **Ca và lịch**: HR / TBP định nghĩa ca (qua đêm, ca gãy), mẫu xoay vòng, kíp, định biên. Lịch được sinh theo mẫu, sửa trên lưới NV × ngày có kiểm ràng buộc, rồi công bố. NV khối văn phòng (BO) có lịch hành chính tự sinh.
- **Đổi ca**: NV đổi / nhường ca với đồng nghiệp, TBP duyệt.
- **Chấm công**: HR import log chấm công từ Excel. Engine ghép log với ca thành ngày công (muộn, sớm, giờ làm, giờ đêm, trạng thái). NV giải trình, TBP nhập tay khi thiếu.
- **Bảng công**: cuối tháng tổng hợp bảng công (gộp nghỉ / OT của M4). TBP xác nhận, HR chốt một lần cho cả đơn từ và công.
- **Nối với M4**: lịch phân ca thay lịch quy ước làm nguồn lịch cho M4; giờ quét dùng để đối chiếu giờ OT.

## 1. Bộ tài liệu (theo quy trình CLAUDE.md)

| # | Tài liệu | Nội dung | Cổng |
|---|---|---|---|
| – | [analyze/khai-quat-chuc-nang-m5.md](analyze/khai-quat-chuc-nang-m5.md) | Phân tích BA: nghiệp vụ, căn cứ pháp lý, hiện trạng code, **Q-M5-01..27** | G1 |
| – | [analyze/chot-doi-soat-cong-api-analysis.md](analyze/chot-doi-soat-cong-api-analysis.md) | Bổ sung: chốt / đối soát công, lỗi công LC-01..15, bổ sung nghỉ phép & tăng ca, liên kết M4, **Q-M5-28..35** | G1 |
| 01 | [01-dac-ta-yeu-cau.md](01-dac-ta-yeu-cau.md) | Use case, FR, BR, từ điển dữ liệu form, NFR | G1 |
| 02 | [02-thiet-ke-nghiep-vu.md](02-thiet-ke-nghiep-vu.md) | Máy trạng thái, thuật toán sinh lịch / ràng buộc / engine ngày công / bảng công, job, ngoại lệ | G2 |
| 03 | [03-thiet-ke-csdl.md](03-thiet-ke-csdl.md) | Delta add-only trên bảng có sẵn, enum, tham số, seed, migration | G3 |
| 04 | [04-thiet-ke-api.md](04-thiet-ke-api.md) | SDL, query / mutation, interface nội bộ, mã 8xxx, ma trận quyền | G3 |
| 05 | [05-thiet-ke-giao-dien.md](05-thiet-ke-giao-dien.md) | Route, wireframe (lưới lịch, chấm công, bảng công), i18n | G3 |
| 06 | [06-ke-hoach-trien-khai.md](06-ke-hoach-trien-khai.md) | 5 đợt 5A–5E ≈ 25 ngày công, phụ thuộc, cổng, rủi ro | G4 |
| 07 | [07-ke-hoach-kiem-thu.md](07-ke-hoach-kiem-thu.md) | TC ↔ FR, engine, E2E-51..61, UAT | G4 |
| – | [TIEN_DO.md](TIEN_DO.md) | Trạng thái cổng, task, nhật ký | – |

## 2. Phạm vi

**Trong phạm vi**:
- Ca, mẫu xoay vòng, kíp, định biên.
- Lịch làm việc: sinh, phân tay, ràng buộc, công bố, khóa; lịch HC cho BO.
- Đổi / nhường ca.
- Import log Excel, engine ngày công, nhập tay, giải trình.
- Đối chiếu giờ OT M4.
- Bảng công tháng, xác nhận bộ phận, chốt / mở khóa hợp nhất.
- Hàng chờ Dashboard.

**Ngoài phạm vi**:
- Kết nối máy chấm công thật (giữ `NguonChamCong.MayChamCong` cho sau go-live).
- Tính tiền lương / phạt (M6, Đ.127 BLLĐ cấm phạt tiền).
- Phân bổ chi phí liên bộ phận khi điều động.
- Chứng chỉ bắt buộc theo chức danh (Q-M5-14).
- Quét giữa ca gãy (Q-M5-19).
- Cờ "miễn chấm công" (Q-M5-18 – backlog).

## 3. Quyết định thiết kế (đã duyệt 2026-12-25)

| Mã | Quyết định | Căn cứ / câu hỏi |
|---|---|---|
| D-M5-01 | **Dùng lại** các bảng M5 đã có trong migration khởi tạo. Một migration add-only `MoRongCaChamCong` ở 5A | 03 §8 |
| D-M5-02 | Nguồn lịch cho M4 tính theo **NV × ngày**: có lịch đã công bố thì dùng lịch, không có thì dùng lịch quy ước M4. Đơn / phiếu đã lưu giữ snapshot | Q-M5-01, 02 §6.1 |
| D-M5-03 | NV BO có lịch HC **tự sinh và công bố luôn** (ngày lễ / nghỉ bù lễ = OFF) | Q-M5-23, 02 §3.3 |
| D-M5-04 | Ngày công tính lại **theo sự kiện** + job đêm (7 ngày). Kỳ không mở thì không tính lại. Không sửa trực tiếp kết quả, chỉ sửa qua log | Q-M5-25, 02 §4.6 |
| D-M5-05 | OT vẫn đi qua phiếu M4. M5 chỉ gợi ý giờ + cảnh báo lệch giờ quét (W8020) và cảnh báo làm lễ chưa phiếu (W8040). Không tự sinh phiếu | Q-M5-07, Q-M5-08 |
| D-M5-06 | **Một thao tác chốt** dùng cờ `KyLuong.DaChotCong`. `chotKyDonTu` M4 giữ chữ ký, gọi chung `ChotKyService`, áp thêm điều kiện M5 | Q-M5-09, 02 §7.3 |
| D-M5-07 | Đổi ca / giải trình là loại `DonTu` có sẵn, dùng lại `LichSuDuyet`, hộp duyệt, Đơn của tôi | 02 §5, §8 |
| D-M5-08 | Mã thông báo dải **8xxx** (M4 dùng 7xxx). Dùng lại mã chung E7005 / E7006 / E7007 / E7021 / E7026 | 04 §8 |
| D-M5-09 | UI: trang riêng cho form, drawer để xem, hộp thoại cho thao tác (D11 M3). **Ngoại lệ**: sửa ô tại chỗ trên lưới lịch có bản nháp | 05 §1 |
| D-M5-10 | **Không thêm quyền mới**: dùng `CA.*`, `LICH.*`, `CHAM_CONG.*`, `BANG_CONG.*` đã seed | 03 §6 |
| D-M5-11 | Không có `taoKyLuong` / `danhSachKyLuong` như ROADMAP liệt kê. `KyLuong` tiếp tục được tạo khi cần (như `KyDonTuService` M4), 5D bổ sung đặt `HanXacNhanCong`; `trangThaiBangCong` thay cho danh sách kỳ | ROADMAP 5C, 04 §2.4 |
| D-M5-12 | Đi muộn / về sớm **không giảm số công**; phút muộn / sớm tổng hợp riêng cho M6 | Q-M5-05 |
| D-M5-13 | Làm ca ngày lễ: 1 công lễ + giờ OT lễ theo phiếu, công làm = 0 | Q-M5-26 ⚖️ |
| D-M5-14 | **Đối soát công** ĐS-01..08 trước xác nhận / chốt; ĐS-01..03 (lịch ↔ ngày công, nghỉ ↔ đơn M4, OT ↔ phiếu M4) lệch thì chặn chốt (E8054) | Q-M5-34, Q-M5-35, 02 §7.5 |
| D-M5-15 | Sửa **lỗi công theo nguồn**: giờ ⇒ giải trình / nhập tay; lý do vắng ⇒ đơn nghỉ hồi tố M4; lịch ⇒ sửa lịch; làm thêm ⇒ phiếu OT bổ sung M4 (HR lập quá hạn có lý do). Sau khi lương khóa ⇒ điều chỉnh kỳ sau (M6) | Q-M5-28..33, 02 §7.6, §12 |
| D-M5-16 | **Ca hành chính cố định** (2026-12-26): BO chỉ HC ⇄ OFF, xoay ca không nhận HC, HC không vào mẫu, BO không đổi ca – RB-12 / 13, E8043–E8045, W8043. Sửa trước 5D | Q-M5-36…38, [analyze](analyze/lich-hanh-chinh-ca-co-dinh-api-analysis.md) |
| D-M5-17 | **Định biên theo mùa và tự động** (đợt 5F): mùa × loại ngày; kế hoạch bán phòng nhập / import; đề xuất theo định mức năng suất, người duyệt áp dụng; hiệu chỉnh thống kê | Q-M5-39…43, [analyze](analyze/dinh-bien-theo-mua-tu-dong-api-analysis.md) |
| D-M5-18 | **Phân ca tự động** (đợt 5F): bản nháp `NguonLich.TuDong`, song song với sinh theo mẫu | Q-M5-44…46, [analyze](analyze/phan-ca-tu-dong-api-analysis.md) |

**Đánh số đợt**: ROADMAP chia M5 thành 3 đợt (5A ca & phân ca, 5B chấm công, 5C bảng công). Tài liệu này chia thành **5A–5E** cho vừa lát dọc như M4. Bảng đối chiếu ở phần đầu [06](06-ke-hoach-trien-khai.md). ROADMAP chỉ cập nhật sau khi duyệt G4.

## 4. Hiện trạng code liên quan (*đã xác minh* 2026-12-25)

| Thành phần | Trạng thái |
|---|---|
| Entity + cấu hình EF + bảng | Có trong migration khởi tạo, **chưa có dữ liệu nghiệp vụ**. Gồm `Ca`, `CaDoanGio`, `MauXoayVong(+ChiTiet)`, `Kip`, `DinhBien`, `LichLamViec`, `LogChamCong`, `LichSuImportChamCong`, `NgayCong`, `DonDoiCa`, `DonGiaiTrinhChamCong`, `KyLuong`, `BangCong`, `XacNhanBangCongBoPhan`, `NhanVien.KipId` |
| `IAppDbContext` | Thiếu DbSet M5 (trừ `KyLuong`) |
| Quyền | Đã seed trong `Infrastructure/Data/Seed/VaiTroMacDinh.cs` |
| Điểm cắm M4 | `ILichLamViecNguon` (cài đặt `LichQuyUocService`, 7 service dùng); `IGioThucTeNguon` (chưa cài đặt); `KyDonTuService` (chốt kỳ); Dashboard loại `DoiCa` / `GiaiTrinhChamCong` / `BangCong` `DaTrienKhai = false` |
| FE | `config/menu.ts` có 6 mục `sapCo` mốc M5. Có sẵn `WinTimePicker`, `WinCalendar`, `WinFileUpload` |
| Excel | `DocumentFormat.OpenXml` 3.5.1 (đã dùng ở M4 nhập số dư) |
| Service / GraphQL / UI M5 | **Chưa có** |


## 5. Câu hỏi đã chốt – còn chờ pháp chế

- Ngày 2026-12-25 người dùng chấp nhận toàn bộ đề xuất BA cho Q-M5-01..35 ([analyze §19](analyze/khai-quat-chuc-nang-m5.md)). Các quyết định chính:
  - Q-M5-01: nguồn lịch tính theo NV × ngày.
  - Q-M5-05: muộn / sớm không giảm công.
  - Q-M5-08: không tự sinh phiếu OT lễ.
- **Pháp chế xác nhận trước UAT**: Q-M5-15 (nghỉ giữa ca có tính công không), Q-M5-26 (công lễ + OT lễ khi làm ca ngày lễ). Đã áp dụng theo đề xuất; nếu đổi chỉ cần chỉnh tham số / quy tắc.
