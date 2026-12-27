# 06 – Kế hoạch triển khai – Module 5

> Căn cứ: [phân tích](analyze/khai-quat-chuc-nang-m5.md), [01](01-dac-ta-yeu-cau.md)–[05](05-thiet-ke-giao-dien.md), [07](07-ke-hoach-kiem-thu.md).
> Quy trình: CLAUDE.md Chế độ C (DB → migration → BE → test BE → FE → E2E → review). Làm trọn từng đợt theo chiều dọc, dừng ở G5 / G6 mỗi đợt.
> Trạng thái: **Đã duyệt G4** (2026-12-25).
> Mã task: B = backend, F = frontend, D = dữ liệu / seed, T = kiểm thử. Ước lượng tính theo ngày làm việc của một người.

ROADMAP chia M5 thành 3 đợt (5A Ca & phân ca, 5B Chấm công, 5C Bảng công). Kế hoạch này chia nhỏ thành **5 đợt** để mỗi đợt là một lát dọc vừa một lần duyệt, giống cách làm ở M4:

| Đợt | ROADMAP | Nội dung | Ước lượng |
|---|---|---|---|
| 5A | 5A | Ca, mẫu xoay vòng, kíp, định biên | ≈ 4 ngày |
| 5B | 5A | Lịch làm việc, ràng buộc, công bố, lịch HC, nguồn lịch M5, đổi ca | ≈ 7 ngày |
| 5C | 5B | Import log, engine ngày công, nhập tay, giải trình, `IGioThucTeNguon`, bổ sung đơn nghỉ / phiếu OT (sửa M4) | ≈ 8 ngày |
| 5D | 5C | Bảng công, đối soát, xác nhận, chốt hợp nhất, dashboard | ≈ 5 ngày |
| 5F | – | Định biên theo mùa / tự động, phân ca tự động (D-M5-17, 18) – sau 5D | ≈ 9 ngày |
| 5E | – | Dữ liệu mẫu (Lễ tân 3 ca 4 kíp, Bếp ca gãy), E2E, UAT | ≈ 3 ngày |

**Tổng ≈ 27 ngày** (v2026-12-25: +2 ngày theo phân tích bổ sung Q-M5-28..35).

## 1. WBS

### Đợt 5A – Ca, mẫu xoay vòng, kíp, định biên (≈ 4 ngày)
| Task | Nội dung | Kết quả |
|---|---|---|
| B5A.1 | Khai báo DbSet M5 trong `IAppDbContext`; enum `NguonLich`, `NguonChamCong.GiaiTrinh`; toàn bộ cột / index của 03 §2; tham số `CC_*`, `LICH_*`, `BANG_CONG_*` (03 §4); seed ca `HC`, `OFF`. Migration **`MoRongCaChamCong`** (chỉ thêm) + script `/database`, `schema.sql` | Migration đã đọc lại, áp HotelHR_Dev |
| B5A.2 | `GioCa` (hàm thuần): khoảng giờ thực của ca theo ngày, giờ chuẩn, giờ đêm, qua đêm, ca gãy; kiểm đoạn chồng, tổng ≤ 24h | ≥ 15 test |
| B5A.3 | `CaService` (tạo / sửa / ngừng, phạm vi bộ phận); `MauXoayVongService` (chi tiết theo N); `KipService` (tạo / sửa, `ganKipNhanVien`); `DinhBienService` (`luuDinhBien`, `kiemTraDinhBien`). GraphQL 04 §2.1 | Test service + GraphQL + quyền |
| F5A.1 | Trang **Ca & mẫu xoay vòng** (tab Ca có timeline 24h, Mẫu xoay vòng có trình soạn, Kíp, Định biên); form trang riêng; i18n `ca`; mã 8001–8012 | Vitest util ca / mẫu |

### Đợt 5B – Lịch làm việc & đổi ca (≈ 7 ngày)
| Task | Nội dung | Kết quả |
|---|---|---|
| B5B.1 | `SinhLich` (thuần): ca của kíp theo ngày (mod chu kỳ), lịch HC theo `LichQuyUoc.PhanLoai` | ≥ 10 test |
| B5B.2 | `RangBuocLich` (thuần) RB-01…RB-11 + bộ nạp dữ liệu (đơn nghỉ M4, HĐ M3, chứng chỉ, định biên, trần OT M4) | ≥ 20 test |
| B5B.3 | `LichLamViecService`: xem trước / sinh theo mẫu, sinh HC, `phanCaNhanVien` (lô ô), `congBoLich`, sửa sau công bố (02 §3.4), khóa / mở khi chốt; `lichLamViecBoPhan`, `lichCuaToi`. Job **`CaChamCongHangNgayJob`** bước 1 (sinh lịch HC tháng sau, ngày 20) | Test + GraphQL |
| B5B.4 | `LichPhanCaNguon : ILichLamViecNguon` (bọc `LichQuyUocService`, 02 §6); đổi DI. Chạy lại **toàn bộ test M4** | Test hồi quy M4 xanh |
| B5B.5 | Đơn đổi ca: `DoiCaService` (gửi, B đồng ý / từ chối, duyệt / từ chối / hủy qua khung `QuyenDonNghi`); `donCuaToi` / `donChoDuyet` nhận loại `DOI_CA`; hàng chờ `DoiCa` | Test luồng + ràng buộc khi duyệt |
| F5B.1 | **Lưới lịch NV × ngày** (tuần / tháng, chọn ô hàng loạt, bảng chọn ca, ô ⛔ / ⚠️, hàng định biên), hộp thoại sinh lịch có xem trước, công bố | Vitest toán lưới / chọn ô |
| F5B.2 | Lịch của tôi (tháng, nhãn "Đã đổi"), luồng đổi / nhường ca, tab Đổi ca trong hộp Duyệt đơn; Dashboard `DOI_CA` | Vitest |

### Đợt 5C – Chấm công (≈ 7 ngày)
| Task | Nội dung | Kết quả |
|---|---|---|
| B5C.1 | `DocFileChamCong` (OpenXml, theo dòng, ≤ 10.000) + `KiemTraDongChamCong` (thuần); `importLogChamCong` (ghi đè theo NV + ngày, lịch sử); `tepMauImportChamCong` | Test file mẫu: hợp lệ / lỗi / ghi đè |
| B5C.2 | `TinhNgayCong` (hàm thuần, 02 §4): cửa sổ, qua đêm, ca gãy, dung sai, nửa ngày phép, trạng thái, số công, cảnh báo | **≥ 30 test** bảng tình huống |
| B5C.3 | `NgayCongService.TinhLaiAsync` theo lô NV × khoảng ngày; hook: import, nhập tay, giải trình, lịch, đổi ca, đơn nghỉ M4 (`DuyetDonService`), ngày lễ M4; job bước 2 (tính lại hôm qua + 7 ngày) | Test tích hợp + chạy lặp |
| B5C.4 | `nhapChamCongThuCong`, `tinhLaiNgayCong`; `bangChamCongNgay`, `chiTietNgayCong`, `congCuaToi` | GraphQL + phạm vi |
| B5C.5 | Đơn giải trình: `GiaiTrinhService` (gửi / duyệt / từ chối / hủy, hạn, log nguồn `GiaiTrinh`); hàng chờ `GiaiTrinhChamCong` | Test |
| B5C.6 | `GioThucTeNguon : IGioThucTeNguon`; M4 `xacNhanGioOT` gợi ý giờ + cảnh báo W8020 (sửa M4 có kiểm hồi quy) | Test hồi quy 4D |
| B5C.7 | Bổ sung (02 §12): M4 `KiemTraDonNghi` thêm W8042 (ngày có log đủ), duyệt đơn tự hủy giải trình chờ; M4 `PhieuOTService` cho HR lập phiếu quá hạn (lý do, W8056). Chạy lại toàn bộ test M4 | Test hồi quy 4C / 4D |
| F5C.1 | Chấm công: bảng ngày tô màu, drawer chi tiết ngày công (log, ca, cảnh báo), nhập tay; trang Import (tải mẫu, kéo thả file, báo cáo dòng lỗi, lịch sử) | Vitest |
| F5C.2 | Công của tôi (lịch tháng tô màu + bảng), form giải trình; tab Giải trình trong hộp Duyệt đơn; gợi ý giờ trong hộp xác nhận giờ OT (M4) | Vitest |

### Sửa trước 5D – Ca hành chính cố định (≈ 1 ngày, D-M5-16)
| Task | Nội dung | Kết quả |
|---|---|---|
| B5X.1 | `Ca.LaCaHanhChinh` (migration add-only + seed HC), RB-12 / 13, chặn mẫu (E8043), đổi ca BO (E8045), `HangLich.nhomLaoDong`, `Ca.laCaHanhChinh` | Test RB + hồi quy 5B |
| F5X.1 | Bảng gán ca lọc theo nhóm hàng, trình soạn mẫu bỏ ca HC, form ca có cờ HC, ẩn đổi ca cho BO | Vitest |

### Đợt 5D – Bảng công & chốt (≈ 4 ngày)
| Task | Nội dung | Kết quả |
|---|---|---|
| B5D.1 | `CongChuan` (thuần, PRD §7.2); `BangCongService.TongHopAsync` (gộp ngày công + nghỉ / OT M4); `bangCongThang`, `trangThaiBangCong`, `xuatBangCongThang` | Test khớp tính tay |
| B5D.2 | `xacNhanBangCongBoPhan`, hủy xác nhận tự động khi dữ liệu đổi; **chốt hợp nhất**: mở rộng `KyDonTuService` thành `ChotKyService` (điều kiện 02 §7.3), `chotBangCong` / `moKhoaBangCong`; `chotKyDonTu` / `moKhoaKyDonTu` gọi cùng service (giữ tương thích) | Test + **E2E-46 (M4) chạy lại** |
| B5D.4 | Đối soát `DoiSoatBangCongService` ĐS-01..08 (02 §7.5): `doiSoatBangCong`, `xuatDoiSoatBangCong`; tích hợp vào `dieuKienChot` và giao dịch chốt (E8054, W8055); tab Đối soát (F5D.1) | Test từng mã ĐS, khớp `tongHopNghiVaOTThang` / `tongHopGioOT` |
| B5D.3 | Hàng chờ `BangCong` (TBP: bộ phận chưa xác nhận; HR: kỳ chờ chốt); job bước 3 (nhắc hạn xác nhận) | – |
| F5D.1 | Bảng công tháng (bộ phận / toàn KS, cột nhóm, ô cảnh báo), thanh trạng thái kỳ, xác nhận / chốt / mở khóa; màn "Chốt kỳ & tổng hợp" M4 thêm liên kết sang Bảng công (Q-M5-09) | Vitest |

### Đợt 5F – Định biên theo mùa / tự động, phân ca tự động (≈ 9 ngày, D-M5-17, D-M5-18)
| Task | Nội dung | Kết quả |
|---|---|---|
| B5F.1 | Mùa kinh doanh (E8060), kế hoạch công suất (nhập / import Excel K01–K04), định mức năng suất (E8061), `DinhBien.MuaKinhDoanhId` + `BangDinhBien` theo mùa (RB-09 đọc theo ngày); đề xuất định biên P80 + khả năng nhân sự (E8062, W8060), áp dụng (N8060, lịch sử), báo cáo hiệu chỉnh | Test thuần + service + GraphQL |
| F5F.1 | Tab Mùa / Định mức, chọn mùa + khối đề xuất ở tab Định biên, trang Kế hoạch công suất (biểu đồ KH / TT, bảng tháng, import N8061) | Vitest |
| B5F.2 | Bộ giải `PhanCaTuDong` (tham lam theo độ khó + hoán đổi cân bằng, lưới an toàn RB), `xemTruocPhanCaTuDong` / `phanCaTuDong` (ghi nháp `TuDong`, E8063) | Test TC-TD-01..08 (100 NV × 31 ngày < 5 s) |
| F5F.2 | Hộp thoại Phân ca tự động trên Lịch phân ca (xem trước: tỷ lệ lấp, ô thiếu W8061, cân bằng NV; ghi N8062), dấu ✦ ô tự động | Vitest + E2E |

### Đợt 5E – Dữ liệu mẫu, E2E, UAT (≈ 3 ngày)
| Task | Nội dung | Kết quả |
|---|---|---|
| D5E.1 | Seed (`Seed:DuLieuMau`, chỉ Dev / E2E): ca S / C / D / G; mẫu Lễ tân `S S C C D D OFF OFF` + 4 kíp; mẫu Bếp ca gãy; lịch tháng trước + tháng này đã công bố; log tháng trước (đủ, muộn, quên chấm, qua đêm); lịch HC cho BO | Dữ liệu chạy E2E |
| T5E.1 | E2E-51…61 (07 §4) trên `HotelHR_E2E` | Pass 2 lần liên tiếp; E2E M4 không hồi quy |
| T5E.2 | Báo cáo `docs/tests/module-5/…`, checklist UAT (chạy thử 1 tháng Lễ tân + Bếp, so tính tay) | – |

## 2. Phụ thuộc

```mermaid
flowchart LR
  A1[B5A.1 schema] --> A2[B5A.2 GioCa] --> A3[B5A.3 ca / mẫu / kíp] --> FA[F5A.1]
  A3 --> B1[B5B.1 sinh lịch] --> B3[B5B.3 lịch]
  A2 --> B2[B5B.2 ràng buộc] --> B3
  B3 --> B4[B5B.4 nguồn lịch M5] 
  B3 --> B5[B5B.5 đổi ca] --> FB[F5B.*]
  B3 --> FB
  A2 --> C2[B5C.2 TinhNgayCong]
  C1[B5C.1 import] --> C3[B5C.3 tính lại]
  C2 --> C3 --> C4[B5C.4] --> FC[F5C.*]
  C3 --> C5[B5C.5 giải trình] --> FC
  C3 --> C6[B5C.6 giờ thực tế → OT M4]
  C3 --> D1[B5D.1 bảng công] --> D2[B5D.2 chốt] --> FD[F5D.1]
  FD --> E[5E]
```

| Phụ thuộc ngoài | Trạng thái | Ghi chú |
|---|---|---|
| Bảng M5 trong migration khởi tạo | ✅ có | Chỉ thêm cột |
| M4 – `NgayLe`, `LichQuyUoc`, `DonNghiPhepNgay`, `PhieuOTPhanDoan`, `TranOT`, `KyDonTuService`, `DuyetDonService`, `QuyenDonNghi` | ✅ có (đã duyệt G5 / G6) | 5B / 5C / 5D sửa có kiểm hồi quy |
| M3 – HĐ hiệu lực theo ngày | ✅ có | RB-05 |
| M2 – NV, bộ phận, chứng chỉ | ✅ có | – |
| Trả lời Q-M5 mức High (01, 05, 08, 15) | ⏳ | Chặn G1; các mục còn lại đã tham số hóa |

## 3. Thư viện & hạ tầng
- Không thêm thư viện: đọc / ghi Excel bằng `DocumentFormat.OpenXml` (đã có); upload qua `IFile` như M3 / M4; xuất file qua query trả `TepXuatDto`.
- Múi giờ: dùng `NgayGio` (giờ địa phương ↔ UTC) đã có. Log lưu UTC, ngày công theo ngày địa phương.
- Job mới chạy cùng cơ chế với `NghiPhepHangNgayJob` (M4).
- FE: không thêm thư viện; lưới lịch tự dựng trên `WinDataTable` / CSS grid, dùng lại cách kéo / bàn phím của `useKeoThaDon` (M4) khi phù hợp.

## 4. Cổng chất lượng mỗi đợt
1. `dotnet build` + `dotnet test` pass, không giảm số test cũ (hiện 661).
2. `vue-tsc`, `vitest`, `vite build` pass; codegen không lỗi.
3. Migration đã đọc lại, chỉ thêm; script idempotent trong `/database`; `schema.sql` cập nhật.
4. SDL thực tế đối chiếu với 04 (tên, nullable, `LocalDate` / `DateTime` / `LocalTime`). Lệch thì ghi TIEN_DO và xin duyệt.
5. i18n đủ vi / en / fr; mã thông báo 8xxx đăng ký ở `maThongBao.ts`.
6. Đợt chạm M4 (5B.4, 5C.3, 5C.6, 5D.2): chạy lại test M4 và E2E 09–14.
7. Cập nhật TIEN_DO, ROADMAP; báo cáo CLAUDE.md §13; dừng ở G5 / G6.

## 5. Rủi ro lịch

| Rủi ro | Ảnh hưởng | Giảm thiểu |
|---|---|---|
| Engine ghép log sai ở ca qua đêm / ca gãy / nửa ngày | Sai công → sai lương M6 | Hàm thuần, ≥ 30 test bảng, ví dụ tính tay trong 07 |
| Đổi nguồn lịch làm thay đổi hành vi M4 | Hồi quy M4 đã duyệt | Interface sẵn có; fallback quy ước; chạy lại test + E2E M4 |
| Hợp nhất chốt kỳ phá màn M4 | Hồi quy | Giữ mutation M4 (bí danh), E2E-46 |
| Lưới lịch nặng (60 NV × 31 ngày) | UI chậm | Phân trang theo bộ phận / tuần; ô thuần CSS |
| Pháp chế trả lời khác (nghỉ giữa ca, làm lễ) | Sửa engine | Tham số / cờ; engine tách hàm thuần |
| Dữ liệu log thực tế bẩn (trùng, thiếu) | Nhiều `ThieuCham` | Báo cáo dòng lỗi, giải trình, nhập tay |
