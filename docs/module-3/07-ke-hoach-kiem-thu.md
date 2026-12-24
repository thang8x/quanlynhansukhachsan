# 07 – Kế hoạch kiểm thử – Module 3

> Cấp độ: **U** unit (xUnit / Vitest) · **I** tích hợp (xUnit + SQLite test host + GraphQL `TestServer`, như M2) · **E** E2E Playwright · **UAT** HR
> Dữ liệu chung: builder `HopDongMau` (tương tự `TuyenDungMau`), `TaoCsdlTest` tạo cả `vw_LuongApDung`, `vw_HopDongSapHetHan`; đồng hồ giả `ITimeProvider` để kiểm job / ngày hiệu lực.

## 1. Phạm vi & chiến lược
- Trọng tâm rủi ro: (1) lương áp dụng theo ngày, (2) quy tắc pháp lý thời hạn / XĐTH / tối thiểu vùng, (3) kích hoạt giao dịch nhiều bảng, (4) trộn mẫu .docx, (5) phân quyền xem lương.
- Trộn mẫu kiểm bằng tệp .docx mẫu trong `tests/HotelHR.Tests/TaiNguyen/MauVanBan/` (sinh bằng OpenXML trong test, không commit tệp nhị phân lớn).
- Không kiểm PDF trong CI (phụ thuộc LibreOffice) – test `IBoChuyenPdf` bằng giả lập; kiểm thật ở UAT.

## 2. Test case ↔ FR

### 2.1 Nền tảng
| TC | FR | Cấp | Kịch bản | Kỳ vọng |
|---|---|---|---|---|
| TC-PC-01 | FR-PC-01 | I | Thêm phụ cấp trùng mã | `MA_PHU_CAP_DA_TON_TAI` |
| TC-PC-02 | FR-PC-02 | I | Ngừng phụ cấp đang dùng | Không trong `danhSachLoaiPhuCap(dangHoatDong:true)`; HĐ cũ vẫn trả tên |
| TC-KY-01 | FR-KY-01 | I | Đặt người B mặc định | A `laMacDinh=false`, đúng 1 mặc định |
| TC-KY-02 | FR-KY-02 | I | In với người ký hết hiệu lực | `NGUOI_KY_HET_HIEU_LUC` |
| TC-KY-03 | FR-KY-01 | U | Người ký không đại diện pháp luật, thiếu số UQ | `THIEU_GIAY_UY_QUYEN` |
| TC-DV-01 | FR-DV-01 | I | Sửa thông tin đơn vị rồi in | Văn bản chứa tên pháp nhân mới |

### 2.2 Hợp đồng
| TC | FR | Cấp | Kịch bản | Kỳ vọng |
|---|---|---|---|---|
| TC-HD-01 | FR-HD-01 | I | Tạo HĐ hợp lệ (lương CB 10tr, HQ 2,5tr) | `NHAP`, số `HD-{năm tạo}-00001`, `luongThoaThuan = 12,5tr`, lịch sử `CAP_NHAT` từ null |
| TC-HD-02 | FR-HD-02 | U | Thử việc 61/31/7 ngày **lịch** (tính cả 2 đầu) với trình độ CĐ/TC/khác | `THU_VIEC_VUOT_THOI_HAN`; 60/30/6 hợp lệ |
| TC-HD-03 | FR-HD-02 | U | XĐTH 37 tháng; KXĐTH có ngày hết hạn | Lỗi tương ứng |
| TC-HD-04 | FR-HD-03 | U | (CB + HQ) thử việc = 84% / 85% lương thỏa thuận chính thức dự kiến (vd chính thức 10tr: CB 7tr + HQ 1,4tr / 1,5tr) | `LUONG_THU_VIEC_DUOI_TY_LE` / hợp lệ (biên) |
| TC-HD-05 | FR-HD-03 | I | Lương BH dưới tối thiểu vùng; tối thiểu vùng đổi theo ngày hiệu lực | Lỗi; dùng mức có `NgayHieuLuc ≤` ngày HĐ |
| TC-HD-06 | FR-HD-04 | I | HĐ giao thời gian HĐ hiệu lực, không khai báo thay thế | `HOP_DONG_CHONG_THOI_GIAN` |
| TC-HD-07 | FR-HD-04 | I | HĐ kế tiếp từ ngày sau hết hạn | Hợp lệ |
| TC-HD-08 | FR-HD-05 | I | Sửa HĐ `CHO_KY` | `HOP_DONG_KHONG_THE_SUA` |
| TC-HD-09 | FR-HD-06…07 | I | Trình → GM duyệt; trình → trả lại không lý do / có lý do | `CHO_KY`; `THIEU_LY_DO`; `NHAP` + lý do |
| TC-HD-10 | FR-HD-07 | I | HR (không có `HOP_DONG.DUYET`) gọi `duyetHopDong`; người có quyền nhưng HĐ ngoài phạm vi | `AUTH_NOT_AUTHORIZED` (policy); `KHONG_DU_QUYEN` (phạm vi) |
| TC-HD-11 | FR-HD-08 | I | (3B) Thu hồi HĐ `CHO_KY`; (3C) thu hồi sau khi in 2 lần | 3B: `NHAP`, `nguoiDuyet`/`ngayDuyet` = null, lịch sử còn dòng `DUYET`; 3C: 2 `LichSuInVanBan.conHieuLuc=false` |
| TC-HD-12 | FR-HD-09 | U | Hủy từ từng trạng thái (bảng) | Đúng theo máy trạng thái |
| TC-HD-13 | FR-HD-10 | I | Nhập HĐ đã ký không scan / có scan | `THIEU_BAN_SCAN` / `HIEU_LUC` · *hoãn (2026-12-23)* |
| TC-HD-14 | FR-HD-11 | I | Kích hoạt XĐTH cho NV thử việc có HĐ thử việc hiệu lực | HĐ thử việc `CHAM_DUT` (`CHUYEN_CHINH_THUC`), NV `ChinhThuc`, 1 HĐ hiệu lực |
| TC-HD-15 | FR-HD-11 | I | Kích hoạt HĐ có chức danh khác hồ sơ | NV đổi chức danh + 1 dòng lịch sử công tác |
| TC-HD-16 | FR-HD-12 | I | Hai lệnh kích hoạt đồng thời (2 HĐ cùng NV) | Một thành công, một `HOP_DONG_HIEU_LUC_DA_TON_TAI`/`DU_LIEU_DA_THAY_DOI` |
| TC-HD-17 | FR-HD-13 | I | `goiYHopDong` với `hopDongTruocId` | Ngày hiệu lực = hết hạn + 1, phụ cấp hiện áp dụng (gồm phụ lục) |
| TC-HD-18 | FR-HD-14 | U | Chuỗi: thử việc → XĐTH → XĐTH → ? ; XĐTH → thời vụ → XĐTH | Lần 3 khóa XĐTH; thời vụ không tính, khoảng nghỉ cắt chuỗi |
| TC-HD-19 | FR-HD-15 | I | Chấm dứt lý do NLĐ đơn phương không có QĐ | `CAN_QUYET_DINH_THOI_VIEC` |
| TC-HD-20 | FR-HD-15 | I | *(v0.9)* Chấm dứt `CHUYEN_CHINH_THUC` khi HĐ có phụ lục `CHO_KY`; lý do `THOA_THUAN` | HĐ `CHAM_DUT`, phụ lục `DA_HUY`, NV không đổi trạng thái; `THOA_THUAN` ⇒ `CAN_QUYET_DINH_THOI_VIEC` |
| TC-HD-30 | FR-HD-15 *(v0.10)* | I | Chấm dứt với ngày trước ngày hiệu lực / sau ngày hết hạn HĐ; HĐ `HIEU_LUC` xem `hanhDongDuocPhep` | `KHOANG_NGAY_KHONG_HOP_LE`; có `CHAM_DUT` – `KyPhuLucLuongApDungTests.Cham_dut_hop_dong_thu_cong` |
| TC-HD-20 | FR-HD-16 | I | TBP F&B lấy danh sách (NV đã điều chuyển từ F&B sang Bếp) | Chỉ HĐ NV **hiện** thuộc F&B, `anLuong=true`, `luongCoBan`/`luongHieuQua`/`luongThoaThuan` = null |
| TC-HD-21 | FR-HD-18 | I | `hanhDongDuocPhep` của GM với HĐ `CHO_DUYET` | `[DUYET, TRA_LAI]` |
| TC-HD-22 | BR-31 | I | NV đã có HĐ thử việc (`HIEU_LUC`/`CHAM_DUT`) chức danh A, lập thử việc chức danh A; chức danh B; HĐ cũ `DA_HUY` | `DA_THU_VIEC_CHUC_DANH`; hợp lệ; hợp lệ |
| TC-HD-23 | FR-HD-03 | U | Lương đóng BH > lương CB + phụ cấp tính BH (HQ không cộng) | Lưu được, `canhBao` chứa `LUONG_DONG_BH_VUOT_LUONG_CO_BAN` |
| TC-HD-24 | FR-HD-01 | U | `luongHieuQua` âm; bỏ trống | `DU_LIEU_KHONG_HOP_LE`; mặc định 0 |
| TC-HD-25 | FR-HD-04 | I | HĐ mới chồng HĐ hiệu lực với `hopDongTruocId` = HĐ đó / = HĐ khác | Hợp lệ, `nguonTao = TAI_KY` / `HOP_DONG_CHONG_THOI_GIAN` |
| TC-HD-26 | FR-HD-01 | I | Tạo nháp cuối năm 2026 và đầu 2027; xóa HĐ nháp rồi tạo mới | Số theo năm tạo, 2027 bắt đầu lại 00001; số đã xóa không tái sử dụng; xóa trả N6021 |
| TC-HD-27 | FR-HD-16 | I | TBP F&B lọc tab Nháp / Chờ duyệt; NV xem `hopDongCuaToi` khi có HĐ `NHAP` | Rỗng; không trả HĐ `NHAP` |
| TC-HD-28 | FR-HD-07 | I | `traLaiHopDong` / `huyHopDong` với `lyDo` null / chuỗi trắng | `THIEU_LY_DO` (không phải lỗi schema) |
| TC-HD-29 | FR-TH-04 | I | Người không có `HOP_DONG.XEM` truy vấn `NhanVien.hopDongHienHanh` | `null`, không lỗi |

### 2.3 Mẫu văn bản & in
| TC | FR | Cấp | Kịch bản | Kỳ vọng |
|---|---|---|---|---|
| TC-MAU-01 | FR-MAU-01 | I | Tải `.doc` / `.docm` / > dung lượng | `MAU_KHONG_PHAI_DOCX` / `TEP_QUA_LON` |
| TC-MAU-02 | FR-MAU-02 | U | Mẫu có `{{NLD.HoTen}}` bị Word tách 3 run | Nhận diện đúng 1 trường; in ra tên đúng, giữ định dạng đậm |
| TC-MAU-03 | FR-MAU-02 | U | Vòng lặp không đóng; trường lạ `{{TenNV}}` | Lỗi; cảnh báo trường lạ |
| TC-MAU-04 | FR-MAU-03 | I | Tải v2 sau khi in bằng v1; tải lại bản in cũ | Bản cũ băm SHA không đổi; in mới dùng v2 |
| TC-MAU-05 | FR-MAU-04 | I | Đặt mặc định mẫu B cùng loại | A mất mặc định |
| TC-MAU-06 | FR-MAU-06 | I | Xem trước | Không thêm `LichSuInVanBan`; có watermark · *chưa làm* |
| TC-MAU-07 | FR-MAU-07 | I | Xóa mẫu đã in | `MAU_DA_DUOC_SU_DUNG` |
| TC-IN-01 | FR-IN-01 | I | In HĐ `NHAP` | `HOP_DONG_CHUA_DUYET` |
| TC-IN-02 | FR-IN-01 | U | Lặp `{{#PhuCap}}` trong dòng bảng với 3 phụ cấp / 0 phụ cấp | 3 dòng / dòng bị xóa |
| TC-IN-03 | FR-IN-01 | U | Điều kiện `{{?HD.NgayHetHan}}` với KXĐTH | Khối bị ẩn |
| TC-IN-04 | NFR-35 | U | `SoTienBangChu`: 0, 1.000.005, 12.500.000, 1.000.000.000, 105.000 | "Không đồng", "Một triệu không trăm linh năm đồng", … |
| TC-IN-05 | FR-IN-02…03 | I | In 2 lần | `LanIn` 1, 2; mã tra cứu khác nhau, duy nhất; `traCuuBanIn` đúng |
| TC-IN-06 | FR-IN-04 | I | NV thiếu CCCD | `THIEU_DU_LIEU_IN`, `truong` chứa `NLD.SoCCCD` |
| TC-IN-07 | FR-IN-05 | I | Xác nhận ký (không scan), hiệu lực tương lai / hôm nay; ký trễ hơn ngày hiệu lực | `DA_KY` (job kích hoạt khi tới ngày) / `HIEU_LUC` + HĐ thử việc cũ chấm dứt, NV chính thức; `canhBao` có `KY_SAU_NGAY_HIEU_LUC` – ✅ `InVanBanKyHopDongServiceTests` |
| TC-IN-08 | FR-IN-05 | I | Ngày ký thực tế > hôm nay; < ngày duyệt | `NGAY_KY_KHONG_HOP_LE` |
| TC-IN-09 | NFR-32 | I | Tải tệp bằng mã hết hạn / mã của người khác | `MA_TAI_TEP_HET_HAN` / 403 · *thực tế dùng `/tep/xuat/{id}` (một lần, chỉ người in) – chưa có test riêng* |
| TC-IN-10 | D5 | I | Yêu cầu PDF khi không cấu hình bộ chuyển | Trả .docx + `KHONG_CHUYEN_DUOC_PDF` (cảnh báo) |

### 2.4 Phụ lục & lương áp dụng
| TC | FR | Cấp | Kịch bản | Kỳ vọng |
|---|---|---|---|---|
| TC-PL-01 | FR-PL-01 | I | Phụ lục hiệu lực ngoài thời hạn HĐ; không có thay đổi | `PHU_LUC_NGOAI_THOI_HAN_HD`; `PHU_LUC_KHONG_CO_THAY_DOI` |
| TC-PL-02 | FR-PL-02 | I | Phụ lục thứ 2 | `…/PL-02` |
| TC-PL-03 | FR-PL-04 | I | *(v0.9)* **Ký** QĐ thay đổi lương hiệu lực tương lai; sau đó áp dụng QĐ | Khi ký: phụ lục `CHO_KY`, `quyetDinh` liên kết, không qua duyệt, ngày hiệu lực = ngày QĐ; khi áp dụng: không sinh phụ lục thứ hai |
| TC-PL-04 | FR-PL-05 | I | Phụ lục `DA_KY` hiệu lực tương lai | Lương áp dụng trước ngày đó không đổi |
| TC-PL-05 | FR-PL-06 | I | Hai phụ lục cùng ngày | `PHU_LUC_TRUNG_NGAY_HIEU_LUC` |
| TC-PL-06 | FR-PL-08 | I | Phụ lục từ QĐ bổ nhiệm hiệu lực | Không thêm lịch sử công tác lần 2 |
| TC-PL-07 | §7 nghiệp vụ | I | Hủy QĐ (`DA_KY`) khi phụ lục `CHO_KY` đã in | Phụ lục `DA_HUY`, bản in vô hiệu |
| TC-PL-08 | FR-PL-01 *(v0.9)* | I | Lập phụ lục cho HĐ thử việc; QĐ thay đổi lương cho NV đang thử việc | `PHU_LUC_KHONG_AP_DUNG_THU_VIEC` (E6040) |
| TC-PL-09 | FR-PL-01 *(v0.9)* | I | Phụ lục tay gửi chức danh mới (qua API) | Bị bỏ qua / chặn – NV và phụ lục không có chức danh mới |
| TC-PL-10 | FR-PL-01 *(v0.9)* | I | Phụ cấp theo %: thêm 10% ở PL1, bỏ (0%) ở PL2 | `HopDongPhuCap` giữ `TyLe`; lương áp dụng có ở PL1, mất ở PL2 |
| TC-PL-11 | FR-PL-03 *(v0.9)* | I | Hủy HĐ cha `DA_KY` có phụ lục `NHAP`; sửa / thu hồi phụ lục sinh từ QĐ | Phụ lục `DA_HUY`; `CHUYEN_TRANG_THAI_KHONG_HOP_LE` |
| TC-PL-12 | FR-PL-05 *(v0.9)* | I | Job ngày X: HĐ `DA_KY` hiệu lực X + phụ lục `DA_KY` hiệu lực X; kích hoạt phụ lục khi HĐ cha `CHAM_DUT` | Cả hai `HIEU_LUC` trong một lượt (HĐ trước); `HOP_DONG_CHUA_HIEU_LUC` (E6041) |
| TC-PL-13 | FR-MAU-05 *(v0.9)* | I | In phụ lục bằng mẫu khởi đầu phụ lục | Trường `PL.*` thay đúng (cũ → mới), dòng không đổi bị ẩn; `LichSuInVanBan.PhuLucHopDongId` |
| TC-PL-14 | FR-PL-03, FR-PL-04 *(v0.10)* | I | Phụ lục sinh từ QĐ (`CHO_KY`) xác nhận ký khi chưa in | `BAN_IN_KHONG_HOP_LE` (E6039); không có `THU_HOI` – `QuyetDinhHopDongTests.Qd_thay_doi_luong_ky_sinh_phu_luc_cho_ky_huy_qd_huy_phu_luc` |
| TC-LG-01 | FR-LG-01 | I | HĐ 10tr; PL1 01/03 12tr; PL2 01/07 chỉ đổi chức danh | 15/06 → 12tr (PL1); 15/08 → 12tr, chức danh mới (PL2) – coalesce từng trường |
| TC-LG-02 | FR-LG-01 | I | Ngày trước HĐ / sau chấm dứt | `null` |
| TC-LG-03 | FR-LG-01 | I | Phụ cấp: thêm ở PL1, bỏ (0) ở PL2 | Có ở 15/06, không có ở 15/08 |
| TC-LG-04 | FR-LG-02 | I | Khoảng tháng 07 với PL hiệu lực 16/07 | 2 đoạn 01–15, 16–31 |
| TC-LG-07 | FR-LG-01, BR-45 | I | HĐ CB 10tr + HQ 2tr; PL1 chỉ đổi HQ 3tr | Sau PL1: CB 10tr (từ HĐ), HQ 3tr, thỏa thuận 13tr, BH không đổi |
| TC-LG-05 | FR-LG-01 | I | Ngày thuộc HĐ đã `HET_HAN` | Vẫn trả mức của HĐ đó |
| TC-LG-06 | BR-44 | I | NV A gọi `luongApDungTheoNgay` cho B | `KHONG_DU_QUYEN` |
| TC-LG-08 | FR-LG-02 *(v0.9)* | I | Khoảng có hai đoạn liền kề mức giống hệt; khoảng 400 ngày | Gộp thành một đoạn; `KHOANG_NGAY_KHONG_HOP_LE` |
| TC-LG-09 | Q-3D-15 *(v0.9)* | I | `vw_LuongApDung` trên SQLite (test) và SQL Server (script tay sau migration) cùng bộ dữ liệu | Cùng kết quả |
| TC-LG-10 | FR-HD-13 *(v0.9)* | I | `goiYHopDong` tái ký khi HĐ có phụ lục hiệu lực | Lương / phụ cấp gợi ý = lương đang áp dụng (gồm phụ lục) |

### 2.5 Tích hợp, job, cảnh báo, BHXH
| TC | FR | Cấp | Kịch bản | Kỳ vọng |
|---|---|---|---|---|
| TC-TH-01 | FR-TH-01 | I | QĐ thay đổi lương cho NV chưa có HĐ | `NHAN_VIEN_CHUA_CO_HOP_DONG` |
| TC-TH-02 | FR-TH-02 | I | Tiếp nhận có thử việc 60 ngày (lương TV 8,5tr / CT 10tr) / không thử việc; tỷ lệ dưới sàn | HĐ `NHAP` thử việc (CB chính thức 10tr, HQ 0, tỷ lệ 85%) / XĐTH 12 tháng; tỷ lệ kẹp lên sàn; lương BH ≥ tối thiểu vùng; `NguonTao=TUYEN_DUNG` |
| TC-TH-03 | FR-TH-02 | I | Hủy tiếp nhận khi HĐ `DA_KY` / `NHAP` | `DA_CO_HOP_DONG_KY` / HĐ `DA_HUY` |
| TC-TH-04 | FR-TH-03 | I | Áp dụng QĐ thôi việc (NV có HĐ hiệu lực + HĐ kế tiếp `DA_KY` + phụ lục `CHO_KY`); NV không có HĐ | HĐ `CHAM_DUT`, `NgayChamDut` = ngày hiệu lực QĐ, `QuyetDinhChamDutId`; HĐ `DA_KY` và phụ lục `DA_HUY`; NV không HĐ vẫn áp dụng; biến động `Giam` ở 3E |
| TC-TH-05 | FR-TH-01 *(v0.9)* | I | QĐ bổ nhiệm chỉ có phụ cấp; QĐ điều chuyển không đổi chức danh / lương | Ký ⇒ phụ lục chỉ phụ cấp; không sinh phụ lục |
| TC-TH-06 | FR-TH-01 *(v0.9)* | I | Người có quyền QĐ nhưng không `HOP_DONG.XEM_LUONG` xem QĐ thay đổi lương | `anLuong = true`, trường lương / phụ cấp null |
| TC-TH-07 | FR-TH-01 *(v0.10)* | I | Người có quyền QĐ nhưng thiếu `HOP_DONG.XEM_LUONG`: (a) sửa QĐ gửi lương; (b) sửa QĐ không gửi lương | (a) `KHONG_DU_QUYEN`; (b) lương CB + phụ cấp giữ nguyên – `QuyetDinhHopDongTests.Qd_luong_can_quyen_xem_luong_va_giu_nguyen_khi_sua` |
| TC-CB-01 | FR-CB-01 | I | Job: HĐ quá hạn, HĐ `DA_KY` đến ngày, phụ lục đến ngày; chạy 2 lần | Trạng thái đúng; lần 2 không thay đổi |
| TC-CB-02 | FR-CB-01 | I | HĐ hết hạn có HĐ kế tiếp `DA_KY` hiệu lực hôm nay | HĐ mới `HIEU_LUC`, HĐ cũ `HET_HAN`, không `Giam` |
| TC-CB-03 | FR-CB-02…03 | I | Dashboard TBP F&B với HĐ F&B & Bếp sắp hết hạn | Chỉ F&B; loại `HOP_DONG_SAP_HET_HAN`, `THU_VIEC_SAP_KET_THUC` |
| TC-BH-01 | FR-BH-01 | I | Kích hoạt HĐ đầu tiên (NV chưa có sổ / đã có sổ) | `TangMoi` / `TangLai`, `TuThang` = tháng hiệu lực |
| TC-BH-02 | FR-BH-01 | I | Kích hoạt HĐ thử việc với `HD_THU_VIEC_DONG_BH=false`; thời vụ 20 ngày | Không sinh biến động |
| TC-BH-03 | FR-BH-02 | I | Phụ lục 8tr → 9tr | `DieuChinhMucDong`, cũ 8tr mới 9tr |
| TC-BH-04 | FR-BH-03 | I | Chấm dứt 15/08 không HĐ kế tiếp | `Giam` từ 01/09 |
| TC-CN-01 | FR-CN-01 | I | `hopDongCuaToi` có HĐ `NHAP` + `HIEU_LUC` | Chỉ trả HĐ hiệu lực |
| TC-CB-04 | FR-CB-01 | I | *(v0.11)* `NgayHetHan = hôm nay`; HĐ KXĐTH; HĐ kế tiếp `DA_KY` hiệu lực ngày mai | Không hết hạn; không bị chọn; cũ `HET_HAN` hôm nay, mai mới kích hoạt không lỗi |
| TC-CB-05 | FR-CB-02 | I | *(v0.11)* Ngưỡng 30: HĐ hết hạn sau 20 / 31 ngày; HĐ đã có HĐ kế tiếp `CHO_DUYET`; HĐ `HET_HAN` NV còn làm; NV phạm vi cá nhân; đổi tham số 60 | Có / không; không cảnh báo; `HOP_DONG_QUA_HAN` `DA_HET_HAN` có `hopDongId`; chỉ HĐ của mình; `soNgayCanhBao = 60` |
| TC-CB-06 | FR-CB-04 | I | *(v0.11)* `xuatDanhSachHopDong` lọc 60 ngày; TBP xuất | Số dòng = `totalCount` của `danhSachHopDong`; không cột lương; TBP chỉ NV bộ phận; ngưỡng âm ⇒ `DU_LIEU_KHONG_HOP_LE` |
| TC-BH-05 | FR-BH-01 | I | *(v0.11)* NV từng có `Giam` ký lại; thử việc → chính thức | `TangLai`; 1 dòng `TangMoi` từ HĐ chính thức |
| TC-BH-06 | FR-BH-02 | I | *(v0.11)* Phụ lục từ QĐ đổi chức danh + lương BH; HĐ kế tiếp thời vụ 20 ngày khi NV đang đóng | 2 dòng; `Giam` từ tháng hiệu lực HĐ mới |
| TC-BH-07 | FR-BH-03 | I | *(v0.11)* QĐ thôi việc khi HĐ đã `HET_HAN`; chấm dứt trực tiếp (chuyển chính thức); job hết hạn | `Giam` từ tháng sau ngày hiệu lực QĐ (`QuyetDinhId`); không sinh; không sinh |
| TC-BH-08 | FR-BH chung | I | *(v0.11)* Job / transaction chạy lại 2 lần | Không trùng dòng (cùng nguồn + phương án) |

### 2.6 Frontend (Vitest)
| TC | Đối tượng | Kỳ vọng |
|---|---|---|
| TC-FE-01 | `formHopDong.ts` – kiểm BR phía FE (thời hạn, 85%, tối thiểu vùng, gợi ý ngày hết hạn) | Khớp BE ở các biên của TC-HD-02…05 |
| TC-FE-02 | `utils/hopDong.ts` – ánh xạ `hanhDong → trang/dialog` | Mọi `HanhDongHopDong` có ánh xạ; hành động sửa/thêm luôn là route (D11) |
| TC-FE-03 | `useFormHopDong` – dirty & leave guard | Rời trang khi có thay đổi ⇒ Q6010 |
| TC-FE-04 *(v0.10)* | `formPhuLuc.ts` – kiểm tra form phụ lục (E0010, E5102, E6033, E6036, E6021), dựng input, ngày trước, khoảng lương áp dụng | `utils/__tests__/formPhuLuc.spec.ts` (9 test) |
| TC-FE-05 *(v0.10)* | `formQuyetDinh.ts` – khối lương QĐ: loại có lương, E6021 cho thay đổi lương, E6033 / E5102 / E6036, **không gửi lương khi không xem được lương** | `utils/__tests__/formQuyetDinhLuong.spec.ts` (5 test) |
| TC-FE-06 *(v0.11)* | `KhoiCanhBaoHopDong` + i18n `dashboard.canhBao.*`; nút Lập HĐ theo `HOP_DONG.QUAN_LY` | Đủ khóa vi / en / fr (`i18n.spec.ts`), không chuỗi tiếng Việt cố định; TBP không thấy nút |

## 3. Ma trận phủ
Mọi FR mức **M** ở [01](01-dac-ta-yeu-cau.md) có ≥ 1 TC ở trên; FR mức **S** (FR-PC-03, FR-MAU-06, FR-IN-06, FR-CB-04) kiểm ở UAT nếu thiếu thời gian. Rà phủ ở cuối mỗi đợt, ghi vào TIEN_DO.

## 4. Kịch bản E2E Playwright

| E2E | Luồng | Vai trò |
|---|---|---|
| E2E-31 | HR lập HĐ XĐTH từ hồ sơ NV (trang riêng, khung "Trước khi lưu" báo lỗi lương BH thấp rồi sửa) → trình duyệt | HR |
| E2E-32 | GM mở Dashboard → hàng chờ duyệt → trả lại có lý do; HR sửa, trình lại; GM duyệt | GM, HR |
| E2E-33 | HR in trình ký (chọn mẫu, người ký) → tải .docx (kiểm tên tệp & có tải xuống) → xác nhận đã ký (dialog, không scan – 2026-12-23) → HĐ hiệu lực, NV chuyển chính thức | HR |
| E2E-34 | HR tải mẫu mới có trường lạ → thấy cảnh báo W6003 → sao chép trường → tải phiên bản 2 | HR |
| E2E-35 | HR lập phụ lục tăng lương → GM duyệt → in → xác nhận ký → tab "Lương & phụ lục" có đoạn mới | HR, GM |
| E2E-36 | Bấm dòng danh sách ⇒ drawer **chỉ đọc** (không có input), "Mở chi tiết" điều hướng; kiểm "Sửa" luôn điều hướng route | HR |
| E2E-37 | TBP xem danh sách: không có cột lương, không có nút lập; NV xem "HĐ của tôi" *(tải bản scan – hoãn)* | TBP, NV |
| E2E-38 | Đổi ngôn ngữ en/fr trên trang in & danh sách – không còn chuỗi tiếng Việt cố định | HR |
| E2E-39 | *(v0.11)* HR mở Dashboard → cảnh báo "Thử việc sắp kết thúc" → drawer tóm tắt → "Lập HĐ" → form lập HĐ có sẵn NV + HĐ trước; danh sách tab Sắp hết hạn chọn 60 ngày → Xuất Excel (có tải xuống) | HR |

> *v0.11:* E2E chạy bằng `@playwright/test` (Chromium) trong `/frontend/e2e`, trên DB riêng `HotelHR_E2E` (tạo bằng migration + dữ liệu mẫu `Seed:DuLieuMau`; script dừng nếu tên DB không chứa `E2E`), `workers: 1`, đăng nhập sẵn 5 vai trò bằng `storageState`. **Cleanup**: xóa / tạo lại DB E2E trước mỗi lượt chạy.

## 5. Dữ liệu kiểm thử
- 6 NV: thử việc mới, XĐTH lần 1, XĐTH lần 2 (đến hạn), KXĐTH có 2 phụ lục, thời vụ, đã nghỉ việc.
- Lương tối thiểu vùng có 2 mốc hiệu lực để kiểm TC-HD-05.
- 4 mẫu chuẩn + 1 mẫu lỗi (vòng lặp mở) + 1 mẫu có run bị tách.
- *v0.11 (B3F.1):* dữ liệu mẫu cụ thể ở [analyze/khai-quat-chuc-nang-dot-3f.md §3.1](analyze/khai-quat-chuc-nang-dot-3f.md) – 8 NV (lễ tân thử việc sắp kết thúc gắn `nv.demo`; nhà hàng XĐTH lần 1 và bếp XĐTH lần 2 sắp hết hạn; buồng KXĐTH 2 phụ lục; bar thời vụ 20 ngày; an ninh đã nghỉ; room service gắn `tbp.demo`; HĐ nháp + chờ duyệt) + 1 NV Kế toán (BO); ngày tính tương đối theo ngày seed. Mẫu lỗi chỉ nằm trong thư mục test, không nạp DB.

## 6. Checklist UAT cho HR
- [ ] Pháp chế / HR rà nội dung 4 mẫu chuẩn; trường in ra đúng chỗ, định dạng tiền & ngày đúng.
- [ ] In thử 3 HĐ thật (thử việc, XĐTH, KXĐTH) và 1 phụ lục; so với mẫu giấy hiện dùng.
- [ ] Mở .docx trên máy HR bằng Word bản KS đang dùng – không lỗi định dạng; nếu có PDF, so sánh bố cục.
- [ ] Kiểm tra luồng duyệt GM trên điện thoại (Dashboard → duyệt).
- [ ] Kiểm tra cảnh báo hết hạn đúng với danh sách HR đang theo dõi thủ công.
- [ ] Đối chiếu biến động BHXH sinh ra với nghiệp vụ kê khai thực tế 1 tháng. *(v0.11: đối chiếu bằng truy vấn `BienDongBaoHiem` – chưa có màn xem ở M3.)*
- [ ] Trả lời câu hỏi PRD §11.2 #6, #15, #16, #19–#22 (#14 đã chốt).
- [ ] Ký biên bản nghiệm thu M3.
