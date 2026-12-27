# Phân tích – Định biên theo mùa & định biên tự động

| Thuộc tính | Giá trị |
|---|---|
| Module | M5 – Ca xoay vòng & Chấm công |
| Chức năng | Định biên theo mùa kinh doanh; đề xuất định biên tự động từ kế hoạch bán phòng; hiệu chỉnh định mức bằng dữ liệu thực tế |
| Mã tài liệu | M5-AN-05 |
| Phiên bản / ngày | v0.1 · 2026-12-26 |
| Trạng thái | **Đã duyệt** (2026-12-26) – Q-M5-39..43 theo đề xuất BA; triển khai ở đợt 5F |
| Thực hiện | Claude Code (skill `business-analyze`) |
| Liên quan | [02 §3.5 RB-09](../02-thiet-ke-nghiep-vu.md), [04 §2.1](../04-thiet-ke-api.md) (`danhSachDinhBien`, `luuDinhBien`, `kiemTraDinhBien`), PRD §5.3, M2 (phiếu nhu cầu tuyển dụng) |
| Lộ trình | Đợt **5F** – sau 5D, trước 5E |

## 1. Bối cảnh & mục tiêu

Khách sạn có mùa cao / thấp rõ rệt. Định biên cố định theo loại ngày (thường / cuối tuần / lễ) gây thừa người mùa thấp, thiếu người mùa cao. Người dùng yêu cầu:
- Định biên **khác nhau theo mùa**, căn cứ **kế hoạch bán phòng** và **khả năng nhân sự** phục vụ được.
- Hệ thống **tự xác định thông số** bằng phân tích dữ liệu thay vì nhập tay toàn bộ.

Quyết định đã có (2026-12-26): kế hoạch bán phòng **nhập tay / import Excel** (PMS để sau); phương pháp **định mức năng suất + hiệu chỉnh thống kê**, người có thẩm quyền chốt trước khi áp dụng.

## 2. Hiện trạng đã xác minh

| # | Kết luận | Nguồn | Trạng thái |
|---|---|---|---|
| H1 | `DinhBien(BoPhanId, CaId, LoaiNgay, SoNguoiToiThieu)` – không có mùa, không có hiệu lực thời gian | `Entities/CaLich/DinhBien.cs` | Đã xác minh |
| H2 | `LoaiNgay` = `NgayThuong`, `CuoiTuan`, `NgayLe` | `Enums/LoaiNgay.cs` | Đã xác minh |
| H3 | RB-09 (W8038) và hàng định biên của lưới đọc `DinhBien` theo loại ngày | `RangBuocLich.cs:136–152`, `LichLamViecTruyVanService` | Đã xác minh |
| H4 | Hệ thống chưa có dữ liệu công suất / bán phòng / dự báo; không tích hợp PMS | Tìm toàn repo (BE / FE) | Đã xác minh |
| H5 | Có dữ liệu thực tế để hiệu chỉnh sau này: `NgayCong` (công, giờ làm, OT phát sinh / công nhận), `LichLamViec`, vi phạm W8038 | M5 5B–5C | Đã xác minh |
| H6 | Có phiếu nhu cầu tuyển dụng M2 để xử lý thiếu người dài hạn | `Services/TuyenDung/PhieuNhuCau*` | Đã xác minh |

## 3. Khái niệm

| Khái niệm | Định nghĩa |
|---|---|
| **Mùa kinh doanh** | Khoảng ngày có mức hoạt động tương tự (Cao điểm, Bình thường, Thấp điểm, Lễ hội…). Q-M5-39: theo năm hay lặp hằng năm |
| **Kế hoạch công suất** | Số phòng dự kiến bán theo ngày (tùy chọn: số khách, số suất ăn) |
| **Chỉ số dẫn** (driver) | Đại lượng quyết định khối lượng công việc của bộ phận: phòng bán, phòng trả (check-out), khách, suất ăn |
| **Định mức năng suất** | Số đơn vị chỉ số một người xử lý được trong một ca (vd. buồng phòng 14 phòng / người / ca) |
| **Tỉ lệ phân bổ ca** | % khối lượng ngày rơi vào từng ca của bộ phận (vd. HK: S 70 %, C 30 %, D 0 %) |
| **Sàn tối thiểu** | Số người tối thiểu mỗi ca kể cả khi công suất thấp (an ninh, trực lễ tân) |
| **Khả năng nhân sự** | Số NV khả dụng của bộ phận trong ngày = NV đang làm − nghỉ cả ngày đã duyệt, quy đổi theo trần giờ (48h / 40h tuần) |

## 4. Quy tắc nghiệp vụ đề xuất

| Mã | Quy tắc |
|---|---|
| BR-MUA-01 | HR khai báo mùa: mã, tên, khoảng ngày, mức ưu tiên. Hai mùa chồng ngày ⇒ mùa ưu tiên cao hơn thắng; cùng ưu tiên ⇒ chặn lưu |
| BR-MUA-02 | Định biên có thêm chiều **mùa** (null = mặc định). Định biên áp cho ngày d: bản ghi (bộ phận, ca, loại ngày, **mùa chứa d**); không có thì lấy bản mặc định. RB-09 và lưới lịch dùng quy tắc này |
| BR-MUA-03 | Kế hoạch công suất nhập theo ngày (hoặc theo tháng rồi chia đều theo ngày, có hệ số cuối tuần tùy chọn); import Excel lỗi dòng giống import chấm công |
| BR-MUA-04 | Định mức năng suất khai báo theo bộ phận: chỉ số dẫn, năng suất / người / ca, tỉ lệ phân bổ từng ca (tổng 100 %), sàn tối thiểu từng ca |
| BR-DX-01 | **Đề xuất định biên ngày** cho ca c: `max(sàn_c, ⌈chỉ số_ngày × tỉ lệ_c ÷ năng suất_c⌉)` |
| BR-DX-02 | **Đề xuất định biên mùa** cho (ca, loại ngày): phân vị **P80** của đề xuất ngày trong các ngày thuộc mùa & loại ngày đó (tránh đặt theo ngày đỉnh hiếm) – tham số `DINH_BIEN_PHAN_VI` (đề xuất) |
| BR-DX-03 | Đề xuất **không tự ghi** vào `DinhBien`. Người có quyền xem bảng so sánh (hiện hành / đề xuất / chênh), sửa từng ô rồi **áp dụng**; lưu nhật ký người áp dụng + thời điểm |
| BR-DX-04 | **Khả năng nhân sự**: tổng định biên đề xuất (người-ca / tuần) so với số người-ca khả dụng (NV × ngày làm chuẩn). Thiếu > ngưỡng ⇒ cảnh báo, gợi ý tăng ca có kiểm soát / thuê thời vụ / lập phiếu nhu cầu tuyển dụng M2 |
| BR-DM-01 | **Hiệu chỉnh định mức**: khi có công suất **thực tế** (nhập / import cùng màn hình), hệ thống tính năng suất thực = chỉ số thực ÷ số người-ca thực (`NgayCong` có công, theo ca); đề xuất năng suất mới = trung vị năng suất thực trong N tuần gần nhất (loại ngày có OT bất thường / thiếu định biên); với ≥ 60 ngày dữ liệu có thể dùng hồi quy tuyến tính `người = a + b × chỉ số`. Chỉ đề xuất, người duyệt chốt |

## 5. Luồng nghiệp vụ

```mermaid
flowchart LR
  A[HR: khai báo mùa] --> C
  B[HR / Sales: nhập hoặc import<br/>kế hoạch bán phòng] --> C[Tính đề xuất định biên<br/>BR-DX-01 / 02]
  D[HR / TBP: định mức năng suất] --> C
  C --> E[Bảng so sánh hiện hành ↔ đề xuất<br/>+ khả năng nhân sự]
  E -->|Áp dụng| F[(DinhBien theo mùa)]
  F --> G[Lưới lịch / RB-09 / phân ca tự động]
  H[(NgayCong + công suất thực tế)] --> I[Báo cáo hiệu chỉnh<br/>BR-DM-01]
  I -->|Duyệt| D
```

## 6. Mô hình dữ liệu đề xuất (03 – migration add-only)

| Bảng | Cột chính | Ràng buộc |
|---|---|---|
| `MuaKinhDoanh` | Id, Ma, Ten, TuNgay `date`, DenNgay `date`, UuTien `int`, LapHangNam `bit` (theo Q-M5-39), DangHoatDong, MauHienThi | UQ Ma; CHECK TuNgay ≤ DenNgay |
| `KeHoachCongSuat` | Id, Ngay `date`, SoPhongBan `int`, SoPhongTra `int?`, SoKhach `int?`, SoSuatAn `int?`, LaThucTe `bit`, Nguon (NhapTay / Import) | UQ (Ngay, LaThucTe); CHECK số ≥ 0 |
| `DinhMucNangSuat` | Id, BoPhanId, ChiSoDan (enum), NangSuatMoiNguoiCa `decimal(9,2)`, HieuLucTu `date`, GhiChu | FK BoPhan; CHECK năng suất > 0 |
| `DinhMucNangSuatCa` | Id, DinhMucNangSuatId, CaId, TyLePhanBo `decimal(5,2)`, SanToiThieu `int` | FK; tổng tỉ lệ = 100 kiểm ở BE |
| `DinhBien` (sửa) | + `MuaKinhDoanhId int NULL` | UQ cũ (BoPhan, Ca, LoaiNgay) đổi thành (BoPhan, Ca, LoaiNgay, MuaKinhDoanhId) – cần drop / tạo lại index (**không mất dữ liệu**, dữ liệu cũ thành mặc định) |
| `LichSuApDungDinhBien` | Id, BoPhanId, MuaKinhDoanhId, NguoiApDungId, ThoiDiem, NoiDungJson | Nhật ký BR-DX-03 |

Tham số mới (đề xuất): `DINH_BIEN_PHAN_VI` (80), `DINH_BIEN_NGUONG_THIEU_NS` (%), `HIEU_CHINH_SO_TUAN` (8).

## 7. API đề xuất (Planned – chưa tồn tại)

| Mã | Tên đề xuất | Loại | Mục đích | Quyền đề xuất |
|---|---|---|---|---|
| API-DB-01 | `danhSachMuaKinhDoanh(nam)` | Query | Danh sách mùa (kèm khoảng ngày hiệu lực trong năm) | `CA.XEM` |
| API-DB-02 | `taoMuaKinhDoanh` / `capNhatMuaKinhDoanh` / `ngungMuaKinhDoanh` | Mutation | Quản lý mùa | `CA.QUAN_LY` toàn KS |
| API-DB-03 | `keHoachCongSuat(tuNgay, denNgay)` | Query | Kế hoạch + thực tế theo ngày | `CA.XEM` |
| API-DB-04 | `luuKeHoachCongSuat(dong: [...])`, `importKeHoachCongSuat(tep: Upload!)`, `tepMauKeHoachCongSuat` | Mutation / Query | Nhập tay theo lô, import Excel, tải mẫu | `CA.QUAN_LY` toàn KS (Q-M5-42) |
| API-DB-05 | `dinhMucNangSuat(boPhanId)`, `luuDinhMucNangSuat` | Query / Mutation | Định mức bộ phận | `CA.QUAN_LY` phạm vi bộ phận |
| API-DB-06 | `danhSachDinhBien(boPhanId, muaKinhDoanhId)` | Query (sửa) | Thêm tham số mùa; null = mặc định | Như hiện tại |
| API-DB-07 | `luuDinhBien(..., muaKinhDoanhId)` | Mutation (sửa) | Lưu định biên theo mùa | Như hiện tại |
| API-DB-08 | `deXuatDinhBien(boPhanId, muaKinhDoanhId)` | Query | Ma trận ca × loại ngày: hiện hành, đề xuất, chênh; chuỗi đề xuất theo ngày; khả năng nhân sự | `CA.QUAN_LY` |
| API-DB-09 | `apDungDeXuatDinhBien(boPhanId, muaKinhDoanhId, dong: [...])` | Mutation | Ghi định biên đã chỉnh + nhật ký | `CA.QUAN_LY` (người duyệt theo Q-M5-43) |
| API-DB-10 | `baoCaoHieuChinhDinhMuc(boPhanId, tuNgay, denNgay)` | Query | Năng suất thực, trung vị, hồi quy (a, b, R²), đề xuất định mức mới | `CA.QUAN_LY` |

Kiểu ngày: `LocalDate` cho mọi ngày nghiệp vụ; `DateTime` (UTC) cho thời điểm áp dụng. Danh sách theo khoảng ngày giới hạn ≤ 366 ngày.

Mã thông báo (duyệt cùng tài liệu, dùng khi triển khai 5F): E8060 mùa chồng ngày cùng ưu tiên; E8061 tổng tỉ lệ phân bổ ≠ 100 %; E8062 thiếu kế hoạch công suất cho khoảng tính; W8060 định biên đề xuất vượt khả năng nhân sự; N8060 đã áp dụng định biên; N8061 import kế hoạch ({hopLe}, {loi}).

## 8. Giao diện đề xuất (05)

| Màn hình | Nội dung |
|---|---|
| Tab **Mùa** (trong Ca & mẫu xoay vòng) | Bảng mùa + dải năm 12 tháng tô màu theo mùa |
| Trang **Kế hoạch công suất** | Lưới tháng: kế hoạch / thực tế theo ngày (nhập tại chỗ), import Excel, biểu đồ đường kế hoạch vs thực tế |
| Tab **Định biên** (mở rộng) | Chọn mùa; ma trận ca × loại ngày hiển thị hiện hành và đề xuất cạnh nhau, ô chênh tô màu; nút "Áp dụng đề xuất"; thẻ khả năng nhân sự (cần / có / thiếu) |
| Tab **Định mức** | Form năng suất + tỉ lệ ca + sàn; khối "Hiệu chỉnh" hiện năng suất thực, đề xuất và biểu đồ phân tán chỉ số ↔ số người |

## 9. Kiểm thử đề xuất

| ID | Kịch bản | Kỳ vọng |
|---|---|---|
| TC-DB-01 | Ngày thuộc mùa Cao có định biên mùa | RB-09 dùng giá trị mùa |
| TC-DB-02 | Ngày thuộc mùa nhưng chưa có định biên mùa | Dùng mặc định |
| TC-DB-03 | Hai mùa chồng, ưu tiên khác nhau / bằng nhau | Mùa ưu tiên cao / E8060 |
| TC-DB-04 | 100 phòng, HK 14 phòng / người, tỉ lệ S 70 % | Đề xuất S = ⌈5⌉ = 5 |
| TC-DB-05 | Công suất thấp, sàn 2 | Đề xuất = 2 |
| TC-DB-06 | P80 của chuỗi ngày trong mùa | Đúng phân vị (hàm thuần) |
| TC-DB-07 | Áp dụng đề xuất | `DinhBien` cập nhật + nhật ký + N8060 |
| TC-DB-08 | Hiệu chỉnh: 60 ngày dữ liệu tuyến tính giả lập | a, b khớp sai số < 1 % |
| TC-DB-09 | Import kế hoạch lỗi dòng | Báo cáo lỗi như import chấm công |
| Hồi quy | Lưới lịch, RB-09, `kiemTraDinhBien`, `danhSachDinhBien` không truyền mùa | Hành vi cũ |

## 10. Câu hỏi cần xác nhận

| ID | Câu hỏi | Mức | Đề xuất BA |
|---|---|---|---|
| Q-M5-39 | Mùa khai báo theo khoảng ngày của từng năm hay mẫu lặp hằng năm? | Medium | ✅ Cả hai: cờ `LapHangNam` (mặc định bật), mùa riêng năm (sự kiện) ưu tiên cao hơn (duyệt 2026-12-26) |
| Q-M5-40 | Chỉ số dẫn phiên bản đầu? | High | ✅ Phòng bán / ngày cho mọi bộ phận; thêm phòng trả (HK), khách (FO), suất ăn (F&B) là tùy chọn (duyệt 2026-12-26) |
| Q-M5-41 | Định biên theo mùa thay thế hay chồng lên loại ngày (thường / cuối tuần / lễ)? | High | ✅ Chồng: mùa × loại ngày (giữ chiều loại ngày) (duyệt 2026-12-26) |
| Q-M5-42 | Ai nhập kế hoạch bán phòng? | Medium | ✅ HR (toàn KS); sau này nhận từ PMS / Sales (duyệt 2026-12-26) |
| Q-M5-43 | Ai duyệt áp dụng định biên đề xuất? | Medium | ✅ TBP đề xuất cho bộ phận mình, HR áp dụng (một bước); hoặc HR trực tiếp (duyệt 2026-12-26) |

## 11. Tác động tài liệu & lộ trình (áp sau khi duyệt)

| Tài liệu | Thay đổi |
|---|---|
| PRD §5.3 | Định biên theo mùa, kế hoạch công suất |
| 01 | UC-DB-02 (mùa), UC-DB-03 (kế hoạch công suất), UC-DB-04 (đề xuất & áp dụng), UC-DB-05 (hiệu chỉnh); BR-MUA, BR-DX, BR-DM-01 |
| 02 | §3.5 RB-09 đọc định biên theo mùa; § mới "Định biên tự động" |
| 03 | 5 bảng mới, sửa `DinhBien` + UQ |
| 04 | API-DB-01..10, mã đề xuất |
| 05 | Tab Mùa, Định mức, trang Kế hoạch công suất, mở rộng tab Định biên |
| 06 | Đợt **5F** (≈ 5 ngày cho phần này) |
| 07 | TC-DB-01..09 |
