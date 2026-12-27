# Phân tích – Phân ca tự động

| Thuộc tính | Giá trị |
|---|---|
| Module | M5 – Ca xoay vòng & Chấm công |
| Chức năng | Hệ thống tự lập bản nháp lịch ca cho bộ phận đáp ứng định biên và ràng buộc lịch |
| Mã tài liệu | M5-AN-06 |
| Phiên bản / ngày | v0.1 · 2026-12-26 |
| Trạng thái | **Đã duyệt** (2026-12-26) – Q-M5-44..46 theo đề xuất BA; triển khai ở đợt 5F |
| Thực hiện | Claude Code (skill `business-analyze`) |
| Liên quan | [02 §3 – lịch, RB-01..11](../02-thiet-ke-nghiep-vu.md), [04 §2.2](../04-thiet-ke-api.md) (`xemTruocSinhLich`, `sinhLichTheoMau`, `phanCaNhanVien`, `congBoLich`), [M5-AN-04](lich-hanh-chinh-ca-co-dinh-api-analysis.md) (RB-12), [M5-AN-05](dinh-bien-theo-mua-tu-dong-api-analysis.md) (định biên theo mùa) |
| Lộ trình | Đợt **5F**, sau định biên theo mùa |

## 1. Bối cảnh

Hiện có hai cách tạo lịch: **sinh theo mẫu xoay vòng của kíp** (cố định, không nhìn định biên hay nghỉ phép) và **phân tay** trên lưới. Khi định biên thay đổi theo mùa, mẫu cố định không còn khớp; TBP phải sửa tay nhiều ô. Phân ca tự động lập bản nháp **tối ưu theo định biên ngày**, tôn trọng ràng buộc, rồi TBP rà và công bố như bình thường.

## 2. Hiện trạng đã xác minh

| # | Kết luận | Nguồn | Trạng thái |
|---|---|---|---|
| H1 | `SinhLich.QuyetDinh` quyết định ghi / bỏ qua theo dòng hiện có: không ghi đè dòng phân tay (trừ `ghiDeNhap`), không đụng dòng đã công bố | `SinhLich.cs:9–42` | Đã xác minh |
| H2 | `NguonLich` = MauXoayVong, HanhChinh, PhanTay, DoiCa | `Enums/NguonLich.cs` | Đã xác minh |
| H3 | Bộ kiểm `RangBuocLich` là hàm thuần trên `DuLieuRangBuoc` nạp sẵn (`NapRangBuocLich`) – dùng lại được cho bộ giải | `RangBuocLich.cs`, `NapRangBuocLich.cs` | Đã xác minh |
| H4 | Định biên hiện theo loại ngày (sẽ theo mùa – M5-AN-05) | `DinhBien.cs` | Đã xác minh |
| H5 | Nghỉ đã duyệt (M4), HĐ hiệu lực, chứng chỉ, trần OT đã có trong dữ liệu nạp của RB | 02 §3.4 | Theo tài liệu + code |

## 3. Phạm vi

**Trong phạm vi:** một bộ phận, khoảng ≤ 31 ngày, NV nhóm **xoay ca** đang làm (NV BO giữ lịch HC), ca của bộ phận + ca dùng chung không phải ca HC, kết quả là **bản nháp**.

**Ngoài phạm vi (phiên bản đầu):** nguyện vọng / đăng ký ca của NV, kỹ năng chi tiết theo vị trí (ngoài chứng chỉ đã có), điều động liên bộ phận, tự công bố.

## 4. Quy tắc nghiệp vụ đề xuất

| Mã | Quy tắc |
|---|---|
| BR-TD-01 | Chỉ lấp các ô **trống** hoặc ô **nháp do hệ thống sinh** (`MauXoayVong`, `TuDong`); không ghi đè phân tay, đổi ca, đã công bố, kỳ đã chốt |
| BR-TD-02 | **Ràng buộc cứng** = mọi ⛔ RB-01..05, RB-10, RB-11, RB-12 (BO) – không bao giờ vi phạm |
| BR-TD-03 | **Mục tiêu** theo thứ tự ưu tiên: (1) đủ định biên từng ca × ngày; (2) mỗi NV ≥ 1 ngày nghỉ / tuần (RB-07) và không vượt giờ chuẩn tuần / trần OT (RB-08); (3) cân bằng giữa NV: số ca đêm, số ngày cuối tuần / lễ phải làm, tổng giờ; (4) ổn định: hạn chế đổi ca liên tiếp (S → D → S), ưu tiên giữ khung kíp nếu có |
| BR-TD-04 | Không đủ người để lấp định biên ⇒ để trống, báo **ô thiếu** (không phá ràng buộc cứng); tổng thiếu hiển thị cùng gợi ý (OT có kiểm soát, điều động, thời vụ) |
| BR-TD-05 | Kết quả ghi `TrangThai = Nhap`, `Nguon = TuDong` (giá trị enum mới đề xuất). TBP sửa tay rồi công bố bằng `congBoLich` hiện có (vẫn qua RB và Q8001) |
| BR-TD-06 | **Tất định**: cùng đầu vào ⇒ cùng kết quả (sắp xếp ổn định theo mã NV); có thể chạy lại để làm mới sau khi định biên / nghỉ phép thay đổi |

## 5. Thuật toán đề xuất

Tham lam có thứ tự + cải thiện cục bộ – đủ nhanh, giải thích được, không cần thư viện tối ưu ngoài.

```text
1. Nạp: NV xoay ca, lịch hiện có (giữ nguyên ô khóa theo BR-TD-01), định biên ngày (theo mùa),
   nghỉ đã duyệt, dữ liệu RB (NapRangBuocLich).
2. Lập danh sách "chỗ cần lấp" (ngày, ca, số người còn thiếu), sắp theo độ khó:
   ca đêm > cuối tuần / lễ > ca có ít NV đủ điều kiện > còn lại.
3. Với từng chỗ: ứng viên = NV chưa có ca ngày đó, qua mọi ràng buộc cứng (RB thuần).
   Chọn ứng viên có điểm phạt thấp nhất:
     + giờ tuần đã xếp vượt chuẩn, + số ca đêm / cuối tuần đã nhận (cân bằng),
     + chuyển ca bất lợi so với ngày trước, − khớp ca của kíp / mẫu nền (nếu có).
4. Ô còn trống của NV ⇒ OFF, sau đó đảm bảo ≥ 1 OFF / tuần ISO (đổi ô thừa định biên sang OFF).
5. Cải thiện cục bộ (giới hạn vòng lặp / thời gian): thử hoán đổi ca giữa hai NV cùng ngày
   nếu giảm tổng điểm phạt và không phá ràng buộc cứng.
6. Chạy lại RangBuocLich trên kết quả ⇒ danh sách ⚠️ còn lại + ô thiếu định biên.
```

Hiệu năng mục tiêu: bộ phận 100 NV × 31 ngày < 5 giây (hàm thuần, chạy trong bộ nhớ). Tham số đề xuất: `PHAN_CA_TU_DONG_GIOI_HAN_GIAY` (5), trọng số điểm phạt cấu hình được (Q-M5-46).

## 6. Luồng

```mermaid
sequenceDiagram
  actor TBP
  participant FE as Lưới lịch
  participant BE as PhanCaTuDongService
  participant RB as RangBuocLich
  TBP->>FE: Chọn tháng, bấm "Phân ca tự động"
  FE->>BE: xemTruocPhanCaTuDong(boPhanId, tuNgay, denNgay, dungKip)
  BE->>RB: kiểm từng ứng viên / kết quả
  BE-->>FE: Ô đề xuất, % lấp định biên, ô thiếu, cảnh báo, chỉ số công bằng
  TBP->>FE: Xem lớp phủ trên lưới, bấm "Ghi nháp"
  FE->>BE: phanCaTuDong(cùng tham số, xacNhan = true)
  BE-->>FE: Số ô ghi / bỏ qua (N8062 đề xuất)
  TBP->>FE: Chỉnh tay → congBoLich (luồng hiện có)
```

## 7. API đề xuất (Planned – chưa tồn tại)

| Mã | Tên đề xuất | Loại | Mục đích | Quyền đề xuất |
|---|---|---|---|---|
| API-TD-01 | `xemTruocPhanCaTuDong(boPhanId: Int!, tuNgay: LocalDate!, denNgay: LocalDate!, dungKipLamNen: Boolean = true)` | Query | Chạy bộ giải không ghi; trả `KetQuaPhanCaTuDong` | `LICH.QUAN_LY` phạm vi bộ phận |
| API-TD-02 | `phanCaTuDong(input: { boPhanId, tuNgay, denNgay, dungKipLamNen, ghiDeNhapTuDong })` | Mutation | Chạy lại và ghi bản nháp trong một giao dịch | `LICH.QUAN_LY` |

`KetQuaPhanCaTuDong` (đề xuất):
| Field | Kiểu | Ý nghĩa |
|---|---|---|
| `o` | `[OLichDeXuat!]!` | nhanVienId, ngay, caId, laThayDoi |
| `tyLeLapDinhBien` | `Decimal!` | % chỗ định biên đã lấp |
| `oThieu` | `[ThieuDinhBien!]!` | ngày, caId, cần, có |
| `canhBao` | `[ViPhamRangBuoc!]!` | ⚠️ còn lại (type đã có) |
| `congBang` | `[ChiSoCongBangNV!]!` | nhanVienId, soCaDem, soNgayCuoiTuan, tongGio |
| `soOGhi`, `soOBoQua` | `Int!` | Chỉ có ở mutation |

Khoảng ngày > 31 ⇒ E8010 (mã hiện có). Mã (duyệt, dùng ở 5F): E8063 bộ phận không có NV xoay ca hoặc không có định biên; W8061 còn ô thiếu định biên ({n}); N8062 đã ghi bản nháp ({n} ô).

## 8. Giao diện đề xuất

- Lưới lịch: nút **Phân ca tự động** (cạnh "Sinh theo mẫu"), hộp thoại chọn khoảng ngày + "Dùng kíp làm nền".
- Xem trước dạng **lớp phủ** trên lưới: ô đề xuất viền nét đứt, ô thiếu định biên đỏ ở hàng định biên; bảng bên cạnh chỉ số công bằng theo NV.
- Nút "Ghi nháp" / "Hủy"; sau khi ghi, các ô nguồn `TuDong` có biểu tượng nhỏ để TBP phân biệt.

## 9. Kiểm thử đề xuất

| ID | Kịch bản | Kỳ vọng |
|---|---|---|
| TC-TD-01 | Đủ người, định biên S2 C2 D1 / ngày | 100 % lấp, mọi NV ≥ 1 OFF / tuần |
| TC-TD-02 | Thiếu người | Không vi phạm ⛔, báo ô thiếu + W8061 |
| TC-TD-03 | NV có nghỉ phép đã duyệt | Không xếp ca ngày nghỉ |
| TC-TD-04 | Ca D hôm trước, sáng hôm sau | Không xếp S (RB-02 nghỉ giữa hai ca) |
| TC-TD-05 | Ô phân tay / đã công bố / kỳ chốt | Giữ nguyên |
| TC-TD-06 | Chạy 2 lần cùng đầu vào | Kết quả giống hệt |
| TC-TD-07 | Công bằng: 10 NV, 31 ngày | Chênh số ca đêm giữa NV ≤ 1 |
| TC-TD-08 | 100 NV × 31 ngày | < 5 giây |
| TC-TD-09 | NV BO trong bộ phận | Không bị đụng |
| Hồi quy | Sinh theo mẫu, phân tay, công bố, đổi ca | Không đổi |

## 10. Câu hỏi cần xác nhận

| ID | Câu hỏi | Mức | Đề xuất BA |
|---|---|---|---|
| Q-M5-44 | Phân ca tự động thay thế hay song song với sinh theo mẫu kíp? | Medium | ✅ Song song; tùy chọn "dùng kíp làm nền" để giữ nhịp xoay quen thuộc (duyệt 2026-12-26) |
| Q-M5-45 | Thứ tự ưu tiên công bằng (ca đêm, cuối tuần, tổng giờ) và cửa sổ tính (tháng hay lũy kế quý)? | Medium | ✅ Theo tháng đang xếp; ưu tiên ca đêm > cuối tuần / lễ > tổng giờ (duyệt 2026-12-26) |
| Q-M5-46 | HR có cần chỉnh trọng số điểm phạt không, hay cố định? | Low | ✅ Cố định ở phiên bản đầu; mở tham số sau khi có phản hồi (duyệt 2026-12-26) |

## 11. Tác động tài liệu & lộ trình (áp sau khi duyệt)

| Tài liệu | Thay đổi |
|---|---|
| 01 | UC-LICH-0x "Phân ca tự động", BR-TD-01..06 |
| 02 | § mới: thuật toán, mục tiêu, ràng buộc cứng / mềm |
| 03 | `NguonLich.TuDong = 5` (enum, không đổi bảng); tham số mới |
| 04 | API-TD-01..02, type kết quả, mã đề xuất |
| 05 | Nút + lớp phủ xem trước trên lưới lịch |
| 06 | Đợt **5F** (≈ 4 ngày cho phần này) |
| 07 | TC-TD-01..09; E2E: TBP phân ca tự động → chỉnh → công bố |
