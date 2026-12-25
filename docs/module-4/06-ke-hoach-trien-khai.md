# 06 – Kế hoạch triển khai – Module 4

> Căn cứ: [01](01-dac-ta-yeu-cau.md)–[05](05-thiet-ke-giao-dien.md) · Quy trình: CLAUDE.md Chế độ C (DB → migration → BE → test BE → FE → E2E → review), làm trọn từng đợt theo chiều dọc · Trạng thái: **chờ duyệt G4** · v0.13 (2026-12-24): 4B thêm kỳ phép năm (B4B.5, F4B.3)
> Mã task: B = backend, F = frontend, D = dữ liệu / seed, T = kiểm thử. Ước lượng tính theo ngày làm việc của một người.

## 1. WBS

### Đợt 4A – Nền tảng (≈ 3 ngày)
| Task | Nội dung | Kết quả |
|---|---|---|
| B4A.1 | Entity / enum / cấu hình: `LoaiNghiPhep`, `NgayLe.Loai`, `NgayNghiTuanKhaiBao`, cột định mức; quyền 52 + `DON.TAO` HR; tham số §4 (03); migration `ThemNenTangNghiPhep` + script `/database` | Migration đã kiểm, áp DB dev khi được đồng ý |
| B4A.2 | `LichQuyUocService : ILichLamViecNguon` + test đơn vị (BO, Xoay ca, khai báo, ngày lễ 3 loại, NV vào / nghỉ giữa khoảng) | ≥ 15 test |
| B4A.3 | GraphQL cấu hình: loại nghỉ, ngày lễ, định mức, khai báo ngày nghỉ tuần, `lichNghiTuanNhanVien`; cảnh báo W7008 | Test GraphQL + phân quyền |
| F4A.1 | Trang Cấu hình nghỉ phép (3 tab) + form loại nghỉ / ngày lễ; i18n | Vitest form |
| F4A.2 | Lưới lịch nghỉ tuần; `WinTimePicker` (dùng ở 4D); đồng bộ `menu.ts` (nhóm `don-tu`, mốc M5–M7) | Build pass |

### Đợt 4B – Quỹ phép, số dư & kỳ phép năm (≈ 6 ngày – v0.13 thêm 2 ngày)
| Task | Nội dung | Kết quả |
|---|---|---|
| B4B.1 | `SoDuNghi.MaNguon` + index; *(v0.13)* `KyPhepNam`, `KyPhepNamNhanVien`, enum `TrangThaiKyPhep`, `LoaiButToanNghi.QuyDoiTienPhepTon`; migration `ThemKhoaNguonSoDuNghi` | Kiểm migration chỉ thêm |
| B4B.2 | `SoDuNghiService`: ghi bút toán, khả dụng, phân bổ phép (tồn trước, tách năm) và nghỉ bù (FIFO), hoàn; khóa đồng thời theo NV | Test đơn vị phân bổ |
| B4B.3 | `CapPhepService`: định mức + thâm niên, cấp 01/01, tích lũy tháng năm đầu, làm tròn, tạo `KyPhepNam`; `NghiPhepHangNgayJob` bước 1–4 (*v0.13*: bước 4 chỉ nhắc W7010, không hủy tồn); `capPhepNam` | Test ngày giả lập (clock) qua 2 năm, chạy lặp |
| B4B.4 | Query số dư / sổ bút toán; `dieuChinhSoDuNghi`; `nhapSoDuDauKy` (+ mẫu Excel); thẻ cá nhân Dashboard | Test GraphQL + phạm vi |
| B4B.5 *(v0.13)* | `KyPhepNamService`: xem trước, chốt năm, chốt tồn (`QuyDoiTienPhepTon`), mở lại, sửa hạn tồn; chặn điều chỉnh năm đã chốt (E7031); hoàn đơn vào tồn đã chốt (02 §8a); query / mutation 04 §2, §4; xuất Excel xem trước | Test ví dụ ky-phep-nam §9, TC-KP-01…13, GraphQL + quyền |
| F4B.1 | Đơn của tôi (khung + tab Số dư), `TheSoDu`, `BangButToan` | – |
| F4B.2 | Số dư NV (bảng, drawer, chi tiết), trang điều chỉnh, nhập đầu kỳ; thẻ Dashboard | Vitest |
| F4B.3 *(v0.13)* | Tab *Kỳ phép năm* trong Cấu hình nghỉ phép, trang xem trước & chốt (05 §3.12), hộp thoại mở lại / sửa hạn tồn, thẻ nhắc W7010 trên Dashboard HR | Vitest |

### Đợt 4C – Đơn nghỉ & duyệt (≈ 7 ngày)
| Task | Nội dung | Kết quả |
|---|---|---|
| B4C.1 | Cột `DonTu` / `DonNghiPhep`, `DonNghiPhepNgay`; migration `MoRongDonNghiPhep` | – |
| B4C.2 | `DonNghiPhepService`: tính ngày, `tinhSoNgayNghi`, `guiDonNghiPhep` (đơn hộ, giấy tờ), kiểm 02 §4.2 theo thứ tự | Test từng mã lỗi |
| B4C.3 | `DuyetDonService` (dùng chung với phiếu OT): duyệt cấp 1 / 2, không tự duyệt, duyệt nhiều, từ chối, hủy, rút ngắn; `KyDonTuService.KiemKy` (đọc `KyLuong`) | Test luồng trạng thái + `RowVersion` |
| B4C.4 | Tín hiệu BHXH (02 §4.5) dùng cơ chế biến động của M3; hàng chờ Dashboard `NghiPhep`; `donCuaToi`, `danhSachDonNghi`, `chiTietDonNghi`, `donChoDuyet` | Test tích hợp |
| F4C.1 | Form gửi đơn + xem trước (NV, đơn hộ) | Vitest |
| F4C.2 | Danh sách đơn + drawer + chi tiết; hộp duyệt + các hộp thoại | Vitest |
| B4C.5 | `lichNghiPhep` (hàng NV, ngày không làm việc, tổng người nghỉ / ngày), `doiThoiGianDonNghi`, `tinhSoNgayNghi(donTuId)` | Test đổi thời gian (số dư, trùng, kỳ, về cấp 1) |
| F4C.3 | Lịch nghỉ phép: Gantt + danh sách, kéo thả đổi thời gian (chuột + bàn phím), hộp thoại đổi thời gian, tab *Lịch* trong Đơn của tôi | Vitest toán kéo thả + E2E-49 |

### Đợt 4D – Tăng ca (≈ 5 ngày)
| Task | Nội dung | Kết quả |
|---|---|---|
| B4D.1 | Cột xác nhận giờ, `PhieuOTPhanDoan`; migration `ThemPhanDoanOT` | – |
| B4D.2 | `PhanDoanOTService` (hàm thuần) + 8 tình huống phân tích §9.5 + biên (đúng 22:00 / 06:00 / 00:00, phiếu 12h, NV BO T7) | ≥ 20 test |
| B4D.3 | `PhieuOTService`: lập nhiều NV, kiểm trần ngày / tháng / năm, W7001 + cấp 2, trùng giờ, `xemTruocPhieuOT`; duyệt (qua `DuyetDonService`); `xacNhanGioOT`; hủy | Test trần + quyền |
| B4D.4 | `danhSachPhieuOT`, `chiTietPhieuOT`, `tongHopGioOT`; hàng chờ `TangCa` | – |
| F4D.1 | Form phiếu OT (nhiều NV, xem trước, thanh trần), tự đăng ký của NV | Vitest |
| F4D.2 | Danh sách / chi tiết phiếu, hộp thoại xác nhận giờ, báo cáo OT | Vitest |

### Đợt 4E – Nghỉ bù, nghỉ việc & chốt kỳ (≈ 4 ngày)
| Task | Nội dung | Kết quả |
|---|---|---|
| B4E.1 | Nghỉ bù: ghi `QuyDoiOT` khi xác nhận giờ, `quyDoiOTSangNghiBu`, dự kiến, đơn `NGHI_BU` FIFO, hủy phiếu đã quy đổi; job bước 5–6 (lễ trùng ngày nghỉ tuần, hết hạn) | Test |
| B4E.2 | `IChotNghiViec` + gọi từ `ApDungQuyetDinhService` (QĐ thôi việc) – sửa M3 có kiểm hồi quy | Test hồi quy QĐ |
| B4E.3 | `chotKyDonTu`, `moKhoaKyDonTu`, `trangThaiKyDonTu`, `tongHopNghiVaOTThang`, `xuatTongHopNghiVaOTThang` | Test |
| F4E.1 | Màn chốt kỳ & tổng hợp tháng; nghỉ bù trong Đơn của tôi (nguồn, hạn, dự kiến) | Vitest |

### Đợt 4F – Dữ liệu mẫu, E2E, UAT (≈ 3 ngày)
| Task | Nội dung | Kết quả |
|---|---|---|
| D4F.1 | Seed (cờ `Seed:DuLieuMau`, chỉ Development / E2E): ngày lễ 2026–2027, số dư đầu kỳ, vài đơn / phiếu cho NV `DEMO`, NV xoay ca có khai báo ngày nghỉ tuần | Dữ liệu chạy được E2E |
| T4F.1 | E2E Playwright (07 §4) trên `HotelHR_E2E` | Toàn bộ pass 2 lần liên tiếp |
| T4F.2 | Báo cáo kiểm thử `docs/tests/module-4/…`; checklist UAT cho HR / Kế toán | – |

**Tổng ước lượng ≈ 26 ngày** (+2 ngày cho Lịch nghỉ phép, bổ sung 2026-12-24).

## 2. Phụ thuộc

```mermaid
flowchart LR
  A1[B4A.1 schema nền] --> A2[B4A.2 lịch quy ước] --> C2[B4C.2 đơn nghỉ]
  A1 --> A3[B4A.3 API cấu hình] --> FA[F4A.*]
  B1[B4B.1] --> B2[B4B.2 sổ bút toán] --> B3[B4B.3 cấp phép / job] --> B4[B4B.4] --> FB[F4B.*]
  B3 --> B5[B4B.5 kỳ phép năm] --> FB
  B2 --> C2
  C1[B4C.1] --> C2 --> C3[B4C.3 duyệt chung] --> C4[B4C.4] --> FC[F4C.*]
  A2 --> D2[B4D.2 phân đoạn]
  D1[B4D.1] --> D2 --> D3[B4D.3] --> D4[B4D.4] --> FD[F4D.*]
  C3 --> D3
  D3 --> E1[B4E.1 nghỉ bù]
  B2 --> E1
  C3 --> E3[B4E.3 chốt kỳ]
  E1 --> FE[F4E.1]
  E3 --> FE
  FE --> F[4F]
```

| Phụ thuộc ngoài | Trạng thái | Ghi chú |
|---|---|---|
| M3 – biến động BHXH (`BienDongBaoHiem`, chống trùng nguồn + phương án) | ✅ có | 4C tái dùng |
| M2 / M3 – `ApDungQuyetDinhService` (QĐ thôi việc) | ✅ có | 4E thêm hook |
| M2 – lưu tệp `TaiLieu`, endpoint tải bảo mật | ✅ có | 4C giấy tờ |
| Dashboard M1 – khối hàng chờ, thẻ cá nhân | ✅ có khung | 4B / 4C / 4D nối dữ liệu |
| Ý kiến pháp chế các mục ⚖️ | ⏳ | Không chặn code (đều là tham số / cờ), chặn UAT |

## 3. Thư viện & hạ tầng
- Không thêm thư viện BE mới: Excel dùng thư viện đã dùng cho `xuatDanhSachHopDong` (M3). Thời gian dùng `TimeProvider` (hoặc lớp đồng hồ hiện có) để test job theo ngày giả lập.
- Múi giờ khách sạn đọc từ cấu hình hiện có; nếu chưa có ⇒ thêm khóa `ThoiGian:MuiGio = Asia/Ho_Chi_Minh` (B4A.1).
- FE: không thêm thư viện; `WinTimePicker` tự viết.

## 4. Cổng chất lượng mỗi đợt
1. `dotnet build` + `dotnet test` pass (không giảm số test cũ).
2. `npm run type-check`, `npm test`, `npm run build` pass; codegen GraphQL không lỗi.
3. Migration đã đọc lại; script idempotent trong `/database`; `schema.sql` cập nhật; chỉ áp DB dev khi người dùng đồng ý.
4. Đối chiếu SDL thực tế với 04 (tên, nullable, `LocalDate` / `DateTime`); lệch ⇒ ghi điểm lệch, xin duyệt.
5. i18n đủ vi / en / fr cho khóa mới; không hardcode chuỗi.
6. Cập nhật TIEN_DO, ROADMAP; báo cáo theo CLAUDE.md §13 và dừng ở cổng G5 / G6 của đợt.

## 5. Rủi ro lịch

| Rủi ro | Ảnh hưởng | Giảm thiểu |
|---|---|---|
| Pháp chế trả lời khác đề xuất (cách cấp phép, trần lễ, phần chênh) | Sửa engine | Tất cả đã tham số hóa / cờ; engine tách hàm thuần, test theo bảng |
| Engine phân đoạn sai biên giờ / múi giờ | Sai hệ số → sai lương M6 | Test bảng 20+ tình huống, lưu snapshot |
| Job lỗi / trùng | Sai sổ | `MaNguon` duy nhất, giao dịch theo NV, test chạy lặp |
| Sửa `ApDungQuyetDinhService` (M3) gây hồi quy | Hỏng QĐ thôi việc | Chạy lại toàn bộ test QĐ / HĐ; hook qua interface |
| M5 thay lịch quy ước làm số ngày đơn cũ khác | Sai lệch lịch sử | Đơn lưu `DonNghiPhepNgay` (snapshot), không tính lại đơn đã duyệt |
