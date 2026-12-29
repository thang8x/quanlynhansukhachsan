# 06 – Kế hoạch triển khai – Module 6: Tính lương

> Căn cứ: [01](01-dac-ta-yeu-cau.md)–[05](05-thiet-ke-giao-dien.md), [M6-AN-07](analyze/engine-tinh-luong-hieu-nang.md).
> Mã task: **D** = DB/migration, **B** = backend, **F** = frontend, **T** = test. Vertical theo đợt; xong đợt (build + test xanh) mới sang đợt sau.
> Trạng thái: **Đã duyệt G4** (2026-12-28) + CR-M6-01.

## 1. Các đợt

| Đợt | Nội dung | Ước lượng | Cổng |
|---|---|---|---|
| 6A | Cấu hình lương + biến động + quỹ SVC + hệ số HQ | 4 ngày | G5/G6 đợt |
| 6B | Engine + `tinhLuongThang` + xem bảng / chi tiết / xuất Excel | 7 ngày | G5/G6 đợt + đo hiệu năng |
| 6C | Trình / duyệt / trả lại / khóa, lịch sử, Dashboard, sửa M5 `moKhoaBangCong` | 3 ngày | G5/G6 đợt |
| 6D | Phiếu lương web + PDF, file chi trả (Lương / SVC), báo cáo quỹ lương | 4,5 ngày | G5/G6 đợt |
| 6E | Ca đặc thù: nghỉ việc, phép tồn quy đổi, lương giờ, thuế 10 %/20 %, golden UAT | 3 ngày | G7 |

## 2. WBS

### 6A – Cấu hình & biến động
| Task | Nội dung | Kết quả |
|---|---|---|
| D6A-1 | Migration `ThemCauHinhLuong` (tham số, khoản, biểu thuế, quyền TBP) | Script trong `/database`, áp Dev/E2E |
| D6A-2 | Migration `ThemBienDongVaHeSoHQ` | `KyGocId`, `HeSoHieuQuaThang` |
| B6A-1 | `MaThamSo` nhóm lương + `NhomLuong`; `CauHinhLuongService` + Query/Mutation CH-01..07 | Unit + integration test |
| B6A-2 | `BienDongLuongService` (BD-01..03, 06..09) + khóa `BangLuong:{id}` + bật `CanTinhLai` | test BR-BD |
| B6A-3 | `ImportBienDongLuongService` + tệp mẫu (BD-04, 05) | test all-or-nothing, 2.000 dòng < 5 s |
| F6A-1 | `graphql/luong.ts`, codegen, i18n `luong` + mã 9xxx | type-check xanh |
| F6A-2 | Trang Cấu hình (3 tab) | |
| F6A-3 | Trang kỳ: khung + tab Biến động, Import, Quỹ SVC & hệ số | |
| T6A | E2E-M6-01..04 | |

### 6B – Engine & bảng lương
| Task | Nội dung | Kết quả |
|---|---|---|
| D6B-1 | Migration `MoRongBangLuong` (cột, index KT-07, `LichSuBangLuong`) | |
| B6B-1 | `IKhongGhiAuditDong` + chỉnh `AuditableEntityInterceptor` | test hồi quy audit M2–M5 |
| B6B-2 | `NapDuLieuLuong` (Q1–Q12, AsNoTracking, projection) | ≤ 12 truy vấn / lần tính (test đếm lệnh) |
| B6B-3 | `EngineLuong` bước 1–21 (+ 20a tách tiền chi SVC – CR-M6-01), `PhanBoSVC`, `TinhThueTNCN`, `LamTron` | **≥ 20 golden test** khớp từng đồng |
| B6B-4 | `GhiBangLuong` (ExecuteDelete + AddRange lô) + `TinhLuongService` (khóa, transaction, timing log KT-10) | |
| B6B-5 | Query `bangLuong`, `chiTietBangLuong`, `danhSachKyLuong` mở rộng, `xuatBangLuong` | |
| F6B-1 | Danh sách kỳ, tab Bảng lương, thẻ tổng, drawer chi tiết, tab Tổng bộ phận | |
| T6B | Đo P1–P6 (07 §5); E2E-M6-05..07 | P95 < 10 s / 500 NV |

### 6C – Duyệt & khóa
| Task | Nội dung |
|---|---|
| B6C-1 | `DuyetBangLuongService` DK-01..04, 07 + `LichSuBangLuong` |
| B6C-2 | `HangChoBangLuong` + thêm `BANG_LUONG.KHOA` vào quyền Dashboard; sửa `trangThai` sang mã i18n cho nguồn mới |
| B6C-3 | Sửa M5 `ChotKyService.MoKhoaAsync` (02 §2.3) – khóa KyDonTu → BangLuong; test hồi quy M5 |
| F6C-1 | Thanh hành động, dialog trả lại / khóa, lịch sử, hàng chờ Dashboard |
| T6C | E2E-M6-08..10 |

### 6D – Đầu ra
| Task | Nội dung |
|---|---|
| B6D-1 | Package **QuestPDF** (Community – Q-M6 giấy phép đã duyệt) + font tiếng Việt nhúng; `IPhieuLuongPdf`, resource vi/en/fr |
| B6D-2 | `PhieuLuongService` PL-01..02, `NguonTepPhieuLuong` (404 ngoài phạm vi), cấu hình `PhieuLuong:BatPdf` |
| B6D-3 | `XuatChiTraService` (XB-01, `loaiChiTra` LUONG / SVC – CR-M6-01) + audit; `BaoCaoLuongService` (XB-02, 03) |
| F6D-1 | Phiếu của tôi, trang phiếu, báo cáo (biểu đồ theo `dataviz`) |
| T6D | E2E-M6-11..13; PDF < 300 ms |

### 6E – Ca đặc thù & nghiệm thu
| Task | Nội dung |
|---|---|
| B6E-1 | Golden test bổ sung: nghỉ việc giữa kỳ, phép tồn quy đổi, lương giờ, thuế 10 %/20 %, NPT, trần BH, tạm dừng BH, đổi lương giữa kỳ |
| T6E-1 | Đối chiếu file Excel thật của Kế toán (Q-AN07-01) |
| T6E-2 | UAT checklist (07 §7), báo cáo `docs/tests/module-6/` |

## 3. Phụ thuộc
- M5 chốt công (`BangCong`, `KyLuong.DaChotCong`) – có sẵn.
- M4 phiếu OT phân đoạn, `SoDuNghi`, `KyPhepNam.KyLuongQuyDoiId` – có sẵn.
- M3 `LuongApDungView`, `HopDongPhuCap`, `LoaiPhuCap.MucMienThue`, `LuongToiThieuVung` – có sẵn.
- M2 `NguoiPhuThuoc`, `HoSoThueNam`, `CapBac.HeSoDiemSVC`, `BoPhan.HuongServiceCharge` – có sẵn (xác minh tên cột khi B6B-2).
- Sửa ngoài M6: interceptor audit (B6B-1), M5 `moKhoaBangCong` (B6C-3), Dashboard (B6C-2) – đã duyệt.

## 4. Thư viện
| Gói | Dùng cho | Ghi chú |
|---|---|---|
| QuestPDF | Phiếu lương PDF | Giấy phép Community (doanh thu đơn vị cần < ngưỡng – Kế toán xác nhận); dự phòng: tắt `PhieuLuong:BatPdf`, in trình duyệt |
| DocumentFormat.OpenXml 3.5.1 (có sẵn, Infrastructure) | Import / xuất Excel | dùng lại helper đọc/ghi của M3–M5 |

## 5. Cổng chất lượng mỗi đợt
- `dotnet build` + `dotnet test` xanh; `npm run type-check`, `npm test`, `npm run build` xanh.
- Migration đã kiểm tra, script sinh vào `/database`, `schema.sql` cập nhật.
- `schema.graphql` xuất lại + codegen.
- E2E đợt chạy trên 5189/5174, DB `HotelHR_E2E`.
- Code review (skill `code-review`) trước khi đóng đợt.

## 6. Rủi ro
| Rủi ro | Giảm thiểu |
|---|---|
| Sai số tiền so với Kế toán | Golden test + đối chiếu file thật; làm tròn một chỗ |
| Hiệu năng trên S0 / timeout proxy SWA ~45 s | Đo P1–P6 ở 6B; KT-09 job nền nếu > 25 s |
| Sửa interceptor ảnh hưởng audit module khác | Marker chỉ áp 2 entity; test hồi quy |
| Giá trị pháp lý ⚖️ thay đổi | Mọi con số là tham số có ngày hiệu lực |
| Giấy phép QuestPDF | Cờ cấu hình tắt PDF |
| Rò rỉ dữ liệu lương | Phạm vi trong service, 404 ngoài phạm vi, không log số tiền, test quyền |

## 7. Ghi nhận triển khai đợt 6A (2026-12-28 – G5/G6/G7 đã duyệt, code review xong)
> Mục nối thêm sau khi triển khai; không thay đổi nội dung đã duyệt ở trên. Các điểm dưới đây cần người dùng xác nhận.

| # | Thiết kế | Thực tế | Lý do / ảnh hưởng |
|---|---|---|---|
| 1 | 2 migration D6A-1 `ThemCauHinhLuong` + D6A-2 `ThemBienDongVaHeSoHQ` | 1 migration `20261228025305_ThemCauHinhVaBienDongLuong` (chỉ thêm) | Cùng một đợt, gộp cho gọn; đã áp Dev + E2E, script ở `/database` |
| 2 | `BangLuong.CanTinhLai` thuộc 6B | Thêm ngay ở 6A | Biến động / hệ số / quỹ SVC cần bật cờ khi bảng đã có (B6A-2) |
| 3 | Tham số `LUONG_VUNG_KHACH_SAN` | Không tạo – dùng `ThongTinDonVi.Vung` | Tránh trùng nguồn dữ liệu vùng |
| 4 | Lương cơ sở 1 giá trị | 2 dòng hiệu lực (có dòng từ 2026-07-01) | Theo mức pháp lý theo thời điểm |
| 5 | DTO lồng | DTO phẳng (VD `BienDongLuong` có sẵn `hoTen`, `tenKhoan`) | FE không cần DataLoader cho lưới |
| 6 | Tổng theo khoản trong payload danh sách | Query riêng `tongBienDongTheoKhoan` | Không phụ thuộc trang cursor |
| 7 | Type `KyLuongTomTat` | `KyLuongLuongTomTat` | Trùng tên type M4 |
| 8 | Import có lỗi ném `IMPORT_CO_LOI` | Trả `daGhi = false` + danh sách lỗi; E9017 chỉ hiển thị ở FE | FE cần bảng lỗi theo dòng trong cùng phản hồi |
| 9 | Mã thông báo theo 04 §6 | Thêm E9009, E9018, E9019, W9037, Q9010, N9010–N9017 | Mã cho lỗi theo dòng, xác nhận xóa, thông báo thành công |
| 10 | Quy ước `CachTinh` chưa nêu | `NhapTay` = cho nhập biến động; `TheoCong` = engine tính; `CoDinh` = hệ thống / M7 | Khoản người dùng tạo mặc định `NhapTay` |
| 11 | Ngày hiệu lực cấu hình | Phải sau `DenNgay` kỳ khóa gần nhất, ngược lại E9006 | Bảo toàn kỳ đã khóa |
| 12 | Quyền phiếu lương cho TBP | `VaiTroQuyen` Id 141 = `PHIEU_LUONG.XEM` cho 3C (phạm vi CaNhan) | Theo 03; test `MoHinhNghiPhepTests` chỉnh khoảng Id 138–140 |
| 13 | Badge "Đã khóa" tím `#E8E3F4` | Dùng biến thể `info` + icon khóa | Bộ `WinBadge` chưa có biến thể tím |
| 14 | Dữ liệu seed-td | Đã dọn phần lương seed-td trên Dev (`database/seed/m6a_don_luong_seed_td.sql`) | `database/seed/01_master.sql`, `03_finance.sql` vẫn dùng mã khoản cũ – cần cập nhật trước khi chạy lại |
| 15 | (review M-02) Ghi biểu thuế / tham số | Kiểm tra "sau kỳ khóa gần nhất" + ghi chạy trong một transaction, giữ khóa ứng dụng `CauHinhLuong` (`TrangThaiKyLuongLuong.TaiNguyenKhoaCauHinh`) | **6C: thao tác khóa kỳ phải lấy cùng khóa `CauHinhLuong`** để giá trị mới không lọt vào kỳ vừa khóa. Không đổi hợp đồng API (không thêm `rowVersion`): hai người lưu cùng phiên bản được tuần tự hóa, người sau ghi đè |
| 16 | (review M-03) `danhSachKyLuong(nam)` | Thêm đối số tùy chọn `trangThai: TrangThaiKyLuong`; thêm query `chiTietKyLuong(id): KyLuongLuongTomTat` (null nếu không có). Tham số SVC nạp một lần cho cả danh sách (3 truy vấn cố định) | Trang kỳ dùng `chiTietKyLuong`; ô kỳ gốc dùng `trangThai: DA_KHOA`. Thay đổi chỉ thêm, tương thích ngược |
| 17 | (review L-02) Lỗi quỹ SVC dùng `SO_TIEN_KHONG_HOP_LE` (E9014: "> 0, ≤ 1 tỷ") | Mã mới `QUY_SVC_KHONG_HOP_LE` → **E9028** "số nguyên đồng, 0 – 100 tỷ" (vi/en/fr) | E9028 là số còn trống giữa E9027 và E9030 trong 04 §6 |
| 18 | (review M-01) `TC_IMP_05` (P5) | Tách sang `ImportBienDongLuongHieuNangTests`, collection `HieuNang` không chạy song song, `Trait Category=Perf` | Đo chuẩn trên SQL Server: RT-6A-02 |

Kết quả kiểm thử: [docs/tests/module-6/luong-6a/02-bao-cao-kiem-thu.md](../tests/module-6/luong-6a/02-bao-cao-kiem-thu.md).
Ca chưa chạy / chưa đạt: [03-ke-hoach-kiem-thu-lai.md](../tests/module-6/luong-6a/03-ke-hoach-kiem-thu-lai.md).
Code review 2026-12-28: 0 Critical / 0 High / 3 Medium / 3 Low – đã sửa M-01, M-02, M-03, L-02 (dòng 15–18); còn L-01 (tìm / phân trang biến động trong bộ nhớ) và L-03 (`WinDialog` thiếu tên truy cập – component dùng chung).

## 8. Ghi nhận triển khai đợt 6B (2026-12-29 – chờ duyệt G5/G6/G7)
> Mục nối thêm sau khi triển khai; không thay đổi nội dung đã duyệt ở trên. Các điểm dưới đây cần người dùng xác nhận.

| # | Thiết kế | Thực tế | Lý do / ảnh hưởng |
|---|---|---|---|
| 1 | D6B-1 mở rộng `BangLuong` / `BangLuongChiTiet` + `LichSuBangLuong` | 1 migration `20261229031014_MoRongBangLuong` (chỉ thêm); đã áp Dev + E2E; script `database/migrations/MoRongBangLuong.sql`, `schema.sql` cập nhật | Tiền giữ `decimal(18,2)` theo quy ước dự án |
| 2 | `NapDuLieuLuong` / `GhiBangLuong` đặt ở Infrastructure | Đặt ở Application (`Services/Luong/TinhLuong/`), chỉ dùng `IAppDbContext` | Test được trên SQLite, không cần interface trung gian |
| 3 | `LichSuBangLuong` có navigation tới `BangLuong` | Chỉ có khóa `BangLuongId`, không navigation; không ghi `AuditLog` động (`IKhongGhiAuditDong`) | Tránh audit trùng với lịch sử thao tác bảng lương |
| 4 | Nạp dữ liệu ≤ 12 truy vấn (P3) | Khoảng 18 truy vấn cố định (không tăng theo số NV) | Tách nhỏ để SQLite dịch được; đo lại khi chạy P1–P4 |
| 5 | Phụ cấp HĐ chia đoạn theo hiệu lực | Dùng phiên bản phụ cấp mới nhất trong kỳ, không prorate theo đoạn | **Cần xác nhận**; ảnh hưởng NV đổi phụ cấp giữa tháng |
| 6 | HĐ < 3 tháng khấu trừ 10 % | Áp dụng khi tổng thời hạn HĐ < 3 tháng và không có cam kết 08 | Cách hiểu "HĐ < 3 tháng" theo tổng thời hạn HĐ – **cần xác nhận** |
| 7 | NV lương giờ | Lương thời gian = giờ làm thực tế × đơn giá giờ (`LuongCoBan` hiểu là đơn giá giờ) | **Cần xác nhận** cách hiểu `LuongCoBan` với HĐ lương giờ |
| 8 | Miễn thuế phần chênh OT | `OT_CHENH_NGHI_BU` không tính miễn thuế lần hai | Tránh miễn trùng |
| 9 | Cảnh báo `THIEU_BANG_CONG` / BH | Chỉ sinh khi NV có HĐ hiệu lực trong kỳ | Tránh cảnh báo giả cho NV đã nghỉ |
| 10 | Vùng lương | Lấy từ `ThongTinDonVi.Vung` (như 6A #3) | — |
| 11 | Khoản `LUONG_TRU_DI_MUON` | Chưa dùng (Đ.127 – không phạt tiền; muộn/sớm đã trừ qua công) | Giữ mã khoản, engine không sinh dòng |
| 12 | Khóa tránh tính đồng thời | `ThuKhoaUngDungAsync` (sp_getapplock, timeout 0) → `DANG_TINH_LUONG` (W9001) | Đã chạy thật trên SQL Server qua E2E-M6-05/07 |
| 13 | DTO lồng `NhanVienTomTat` / `BoPhanTomTat` | DTO phẳng (mã, họ tên, bộ phận snapshot); thêm field `nhanVien` qua type extension + DataLoader | Nhất quán 6A #5 |
| 14 | Xuất Excel 1 sheet | `XlsxDonGian` thêm `TaoNhieuSheet` (bổ sung, không đổi `Tao`): sheet bảng lương + sheet tổng bộ phận | Helper dùng chung – chỉ thêm |
| 15 | Dữ liệu mẫu | `LuongMauSeeder`: tạo kỳ **2 tháng trước** ở trạng thái Đã chốt công + bảng công 26/26 cho NV DEMO có HĐ | **Dev DB sẽ có thêm kỳ này ở lần khởi động API tiếp theo** (nếu bật seed demo) |
| 16 | Nút Trình duyệt ở thanh hành động | Để lại 6C; `hanhDongDuocPhep` đã trả `TRINH` | Đúng phạm vi đợt |
| 17 | Màn kỳ lương | Tab mặc định "Bảng lương"; Biến động / SVC & hệ số chuyển thành tab; E2E 16 cập nhật bước mở tab | — |
| 18 | Mã thông báo | Thêm E9010, E9020, W9001, E9030–E9032, W9030–W9036, N9001, Q9001 | Theo 04 §6 |

Kết quả kiểm thử: [docs/tests/module-6/luong-6b/02-bao-cao-kiem-thu.md](../tests/module-6/luong-6b/02-bao-cao-kiem-thu.md).