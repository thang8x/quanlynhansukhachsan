# 07 – Kế hoạch kiểm thử – Module 2

> Yêu cầu: [01-dac-ta-yeu-cau.md](01-dac-ta-yeu-cau.md) · Kế hoạch: [06](06-ke-hoach-trien-khai.md) · Mẫu Module 0: [05-kiem-thu-nghiem-thu.md](../module-0/05-kiem-thu-nghiem-thu.md)
> Tài khoản demo & mật khẩu: `backend/src/HotelHR.Api/appsettings.Development.json` → `Seed` (không ghi mật khẩu vào tài liệu).

## 1. Chiến lược 3 tầng

| Tầng | Công cụ | Phạm vi | Môi trường | Khi chạy |
|---|---|---|---|---|
| **U – Unit** | xUnit (`backend/tests/HotelHR.Tests/Application`, `Domain`) | Service, máy trạng thái (D10), quy tắc BR, sinh mã, bỏ dấu, che trường | SQLite in-memory (`SqliteTestHost`, tạo view qua `DinhNghiaView`) | Mỗi task, `dotnet test` |
| **I – Tích hợp GraphQL** | xUnit + `HotelHRApiFactory` (`tests/.../Api`) | Policy mã quyền, phạm vi theo tài khoản demo, payload lỗi, upload, endpoint `/tep` | SQLite + host ASP.NET thật | Mỗi task có resolver mới |
| **E – End-to-end** | **Playwright** (`frontend/e2e/m2`) – dựng ở T2F.1 | Luồng nghiệp vụ trên UI thật, 6 tài khoản demo, responsive | API + Vite + SQL Server dev (seed B2F.2) | Cuối đợt 2F và trên CI |

- Mục tiêu bao phủ: **mọi FR có ≥ 1 TC** (§2), mọi cặp trạng thái × hành động của máy trạng thái có test U, mọi mutation có ≥ 1 test I kiểm tra quyền.
- Kiểm thử đã có của Module 0 phải tiếp tục xanh (hồi quy).
- Dữ liệu E2E: reset DB dev về seed (`dotnet ef database drop/update` + `DbInitializer`) trước mỗi lượt chạy CI.

## 2. Test case theo yêu cầu (TC ↔ FR)

Cột *Tầng*: U / I / E. Mỗi TC ghi kết quả mong đợi ngắn; chi tiết bước E2E ở §3.

### 2.1 Danh mục & tỉnh thành
| TC | FR | Tầng | Kịch bản → kết quả mong đợi |
|---|---|---|---|
| TC-DM-01 | FR-DM-01 | I | `danhMucTheoLoai("DAN_TOC")` → 55 mục theo thứ tự; `nv.demo` gọi được (DANH_MUC.XEM) |
| TC-DM-02 | FR-DM-02 | U, I | Thêm mục trùng mã → `MA_DANH_MUC_DA_TON_TAI`; loại không cho thêm → `LOAI_DANH_MUC_KHONG_CHO_THEM`; `tbp.demo` thêm → `AUTH_NOT_AUTHORIZED` |
| TC-DM-03 | FR-DM-03 | U, E | Ngừng mục đang dùng → biến mất khỏi ô chọn, hồ sơ cũ vẫn hiện tên |
| TC-DM-04 | FR-DM-04 | U, I, E | `baoGomDaSapNhap=false` → 34; `true` → 63, "Hà Giang" có `sapNhapVao.ten = "Tuyên Quang"`; UI hiện "(nay là …)" |
| TC-DM-05 | FR-DM-05 | U | Hết hiệu lực không chọn đơn vị sáp nhập → `TINH_THANH_THIEU_DON_VI_SAP_NHAP`; trỏ tới đơn vị đã hết hiệu lực → lỗi |

### 2.2 Tổ chức
| TC | FR | Tầng | Kịch bản → kết quả mong đợi |
|---|---|---|---|
| TC-TC-01 | FR-TC-01 | I, E | Cây seed: 9 nút cấp 1, `soNhanVienDangLam` gồm con |
| TC-TC-02 | FR-TC-02 | U | Đặt cha là con của chính nó → `BO_PHAN_VONG_LAP`; trùng mã → `MA_BO_PHAN_DA_TON_TAI`; cha đã ngừng → `BO_PHAN_CHA_NGUNG` |
| TC-TC-03 | FR-TC-03 | U | Ngừng bộ phận còn NV → `BO_PHAN_CON_NHAN_VIEN`; còn con hoạt động → `BO_PHAN_CON_BO_PHAN_CON` |
| TC-TC-04 | FR-TC-04 | I | Schema không có trường `truongBoPhanId` trong input bộ phận; sau QĐ bổ nhiệm TBP áp dụng → `truongBoPhan` đúng (xem TC-QD-04) |
| TC-TC-05 | FR-TC-05 | U | Chức danh *Commis* (Bếp) hợp lệ cho Bếp nóng; *NV lễ tân* cho Bếp nóng → `CHUC_DANH_KHONG_THUOC_BO_PHAN`; `soNgayThuViecToiDa` = 60/30/6 |
| TC-TC-06 | FR-TC-06 | U, I | min > max → `KHUNG_LUONG_KHONG_HOP_LE`; bậc trùng → `BAC_DA_TON_TAI`; `tbp.demo` đọc cấp bậc → lương = 0, `daCauHinhKhung=false` |

### 2.3 Hồ sơ nhân viên
| TC | FR | Tầng | Kịch bản → kết quả mong đợi |
|---|---|---|---|
| TC-NV-01 | FR-NV-01 | I, E | Tìm "nguyen van" → khớp "Nguyễn Văn"; lọc bộ phận cha gồm con; phân trang cursor ổn định; đo p95 < 1s trên 500 NV (SQL Server) |
| TC-NV-02 | FR-NV-02 | I | `tbp.demo` xuất Excel → chỉ NV bộ phận mình, CCCD đã che |
| TC-NV-03 | FR-NV-03 | E | Chi tiết NV: 10 tab tải độc lập, tab Hợp đồng "Sắp có (M3)" |
| TC-NV-04 | FR-NV-04 | U, I | Tạo hợp lệ → mã `NV` tăng dần, audit có lý do; thiếu lý do → lỗi; CCCD trùng → `CCCD_DA_TON_TAI`; 14 tuổi → `CHUA_DU_TUOI_LAO_DONG`; 2 request song song → 2 mã khác nhau |
| TC-NV-05 | FR-NV-05 | U | NV có lịch sử công tác, đổi `boPhanId` → `TRUONG_CONG_VIEC_DOI_QUA_QUYET_DINH`; NV tạo trực tiếp chưa có lịch sử → sửa được; `rowVersion` cũ → `DU_LIEU_DA_THAY_DOI` |
| TC-NV-06 | FR-NV-06 | U | Đến < từ → `KHOANG_NGAY_KHONG_HOP_LE`; xóa NPT đã đăng ký → `NGUOI_PHU_THUOC_DA_DANG_KY` |
| TC-NV-07 | FR-NV-07 | I | Ảnh 5 MB → `TEP_VUOT_DUNG_LUONG`; ảnh `.gif` → `TEP_SAI_DINH_DANG` |
| TC-NV-08 | FR-NV-08 | U, I | `tbp.demo` xem NV bộ phận → `soCCCD` dạng `••••••••1234`, `daCheThongTinNhayCam=true`; `hr.demo` thấy đầy đủ |
| TC-NV-09 | FR-NV-09 | U | Hết hạn < ngày cấp → lỗi; xóa chứng chỉ = xóa mềm |
| TC-NV-10 | FR-NV-10 | I | Upload pdf → tải lại qua `/tep/nhan-vien/{id}` đúng nội dung; `nv.demo` tải tệp của NV khác → 403; `.exe` → `TEP_SAI_DINH_DANG` |
| TC-NV-11 | FR-NV-11 | U | ATTP hết hạn sau 10 ngày → có trong `chungChiSapHetHan(30)`; NV đã nghỉ → không có |

### 2.4 Cá nhân & phạm vi
| TC | FR | Tầng | Kịch bản → kết quả mong đợi |
|---|---|---|---|
| TC-CN-01 | FR-CN-01 | I, E | `nv.demo` → `hoSoCuaToi` đầy đủ, không che; tài khoản không liên kết → `null` |
| TC-CN-02 | FR-CN-02 | I, E | `nv.demo` sửa SĐT thành công; schema `CapNhatHoSoCuaToiInput` không có `soCCCD`; gọi `capNhatNhanVien` với phạm vi cá nhân → `TRUONG_KHONG_DUOC_TU_SUA` |
| TC-PV-01 | FR-PV-01 | U, I | 3 phạm vi: `hr.demo` toàn bộ · `tbp.demo` (TBP khối Tiền sảnh trong seed) thấy Lễ tân + Concierge + Tổng đài · `nv.demo` chỉ mình |
| TC-PV-02 | FR-PV-02 | I | `tbp.demo` gọi `chiTietNhanVien` của NV Bếp → `KHONG_DU_QUYEN` (giống hệt id không tồn tại) |
| TC-PV-03 | FR-PV-03 | I, E | Tài khoản TBP chưa liên kết → danh sách rỗng, UI hiện InfoBar hướng dẫn |

### 2.5 Tài khoản & phân quyền
| TC | FR | Tầng | Kịch bản → kết quả mong đợi |
|---|---|---|---|
| TC-TK-01 | FR-TK-01 | I | Danh sách lọc theo vai trò / trạng thái; `tbp.demo` → `AUTH_NOT_AUTHORIZED` |
| TC-TK-02 | FR-TK-02 | U, I, E | Tạo tài khoản liên kết NV → nhận mật khẩu tạm; đăng nhập bằng nó → màn hình đổi mật khẩu; NV đã có tài khoản → `NHAN_VIEN_DA_CO_TAI_KHOAN` |
| TC-TK-03 | FR-TK-03 | I | Khóa → refresh token cũ bị từ chối; tự khóa mình → `KHONG_THE_TU_KHOA` |
| TC-TK-04 | FR-TK-04 | I | Đặt lại → cờ bắt buộc đổi bật, phiên cũ bị thu hồi |
| TC-TK-05 | FR-TK-05 | U | Gỡ vai trò Admin của Admin cuối cùng → `KHONG_THE_GO_QUYEN_QUAN_TRI` |
| TC-TK-06 | FR-TK-06 | U, E | Tạo vai trò "Giám sát buồng phòng" nhóm QUAN_LY → đăng nhập tài khoản gán vai trò thấy Dashboard bố cục Quản lý; xóa vai trò hệ thống → lỗi |
| TC-TK-07 | FR-TK-07 | U, I | Lưu ma trận: diff đúng, audit 1 bản ghi; quyền `CoPhamVi=false` phạm vi bộ phận → `PHAM_VI_KHONG_HOP_LE`; sau làm mới token → quyền mới có hiệu lực |
| TC-TK-08 | FR-TK-08 | I | Lọc nhật ký theo khoảng ngày & thất bại |
| TC-TK-09 | FR-TK-09 | I, E | Sau seed 2F: `tbp.demo` có chip *Bộ phận: …*, `nv.demo` thấy nhóm menu *Cá nhân* |

### 2.6 Quyết định nhân sự
| TC | FR | Tầng | Kịch bản → kết quả mong đợi |
|---|---|---|---|
| TC-QD-01 | FR-QD-01 | I | `tbp.demo` thấy QĐ của NV bộ phận; `nv.demo` chỉ `quyetDinhCuaToi` |
| TC-QD-02 | FR-QD-02 | U | Số QĐ trùng → `SO_QUYET_DINH_DA_TON_TAI`; `BoNhiem` thiếu chức vụ → `THIEU_THONG_TIN_QUYET_DINH`; `ThayDoiLuong` → `LOAI_QUYET_DINH_CHUA_HO_TRO` |
| TC-QD-03 | FR-QD-03 | I | `hr.demo` ký → `AUTH_NOT_AUTHORIZED`; `gm.demo` ký → `DaKy` |
| TC-QD-04 | FR-QD-04 | U, I, E | Áp dụng chưa ký → `QUYET_DINH_CHUA_KY`; tương lai → `QUYET_DINH_CHUA_DEN_HIEU_LUC`; bổ nhiệm TBP → `BoPhan.TruongBoPhanId` cập nhật + nhiệm kỳ mở; bổ nhiệm TBP thứ hai cùng bộ phận → `TRUNG_NHIEM_KY_CHUC_VU`; lỗi giữa chừng → rollback toàn bộ |
| TC-QD-05 | FR-QD-05 | U | Hủy QĐ đã áp dụng → `CHUYEN_TRANG_THAI_KHONG_HOP_LE` |
| TC-QD-06 | FR-QD-06 | U, E | `dieuChuyenNhanVien` → QĐ `Nhap`, NV chưa đổi; QĐ thôi việc thứ hai → `DA_CO_QUYET_DINH_CHO_XU_LY` |
| TC-QD-07 | FR-QD-07 | I, E | Áp dụng thôi việc `nv.demo` → `DaNghiViec`, đăng nhập → `DANG_NHAP_THAT_BAI`, refresh token cũ bị từ chối, nhiệm kỳ đóng |
| TC-QD-08 | FR-QD-08 | I | Timeline lịch sử công tác đủ bản ghi có số QĐ liên kết |
| TC-QD-09 | FR-QD-09 | I | Tạo chức vụ mới; `tbp.demo` tạo → `AUTH_NOT_AUTHORIZED` |
| TC-QD-10 | FR-QD-04 | U | Job áp dụng tự động: 3 QĐ đến hạn, 1 QĐ lỗi → 2 áp dụng, 1 giữ `DaKy` + log |

### 2.7 Tuyển dụng
| TC | FR | Tầng | Kịch bản → kết quả mong đợi |
|---|---|---|---|
| TC-TD-01 | FR-TD-01 | U, I | TBP lập phiếu bộ phận khác → `KHONG_DU_QUYEN`; số lượng 0 → lỗi; *Thay thế* thiếu NV → lỗi; số phiếu `YCTD-2026-0001` đánh lại theo năm |
| TC-TD-02 | FR-TD-02 | U | Trả lại không ý kiến → `THIEU_Y_KIEN`; phiếu HR lập gửi → thẳng `ChoDuyet` |
| TC-TD-03 | FR-TD-03 | I | `hr.demo` duyệt → `AUTH_NOT_AUTHORIZED`; `gm.demo` duyệt → `DangTuyen`; phiếu xuất hiện trong hàng chờ GM trước khi duyệt |
| TC-TD-04 | FR-TD-04 | U | Hủy phiếu có người đã tiếp nhận → `CHUYEN_TRANG_THAI_KHONG_HOP_LE`; tạm dừng → mở lại được |
| TC-TD-05 | FR-TD-05 | U, I | Phiếu `TamDung` → `PHIEU_NHU_CAU_KHONG_DANG_TUYEN`; chưa đồng ý dữ liệu → `CHUA_DONG_Y_XU_LY_DU_LIEU`; CCCD của NV đang làm → `UNG_VIEN_DANG_LA_NHAN_VIEN`; SĐT trùng hồ sơ cũ → cảnh báo kèm danh sách |
| TC-TD-06 | FR-TD-06 | U | Toàn bộ cặp (trạng thái × đích) theo máy trạng thái; `KhongTuyen` thiếu lý do → lỗi |
| TC-TD-07 | FR-TD-07 | U, I | Người không được phân công ghi kết quả → `KHONG_PHAI_NGUOI_PHONG_VAN`; điểm 6 → lỗi; điểm trung bình đúng |
| TC-TD-08 | FR-TD-08 | U | Chức danh trình độ *phổ thông*, thử việc 30 ngày → `THU_VIEC_VUOT_THOI_HAN`; lương thử việc 80% → `LUONG_THU_VIEC_DUOI_85`; đề nghị thứ hai khi đề nghị đầu còn mở → `DA_CO_DE_NGHI_DANG_MO` |
| TC-TD-09 | FR-TD-09 | U, I | Lương ngoài khung (khung đã cấu hình) → `canDuyet=true`, gửi trước khi GM duyệt → `LUONG_DE_NGHI_CAN_DUYET`; khung 0–0 → bỏ qua kiểm tra khung |
| TC-TD-10 | FR-TD-10 | U | Đồng ý → hồ sơ `NhanViec`; từ chối → `KhongTuyen` lý do `TU_CHOI_DE_NGHI` |
| TC-TD-11 | FR-TD-11 | U, I, E | Thiếu CCCD → `THIEU_THONG_TIN_TIEP_NHAN` liệt kê trường; đủ → NV mới, chứng chỉ & tài liệu chuyển sang, QĐ tiếp nhận `Nhap`, phiếu 1/2; đủ số lượng → `HoanThanh`; 2 HR tiếp nhận đồng thời slot cuối → 1 thành công, 1 `DU_LIEU_DA_THAY_DOI`/`PHIEU_NHU_CAU_DA_DU_SO_LUONG`; lỗi bước cuối → rollback, không có NV |
| TC-TD-12 | FR-TD-12 | U, E | CCCD trùng NV đã nghỉ → giữ mã cũ, trạng thái `ThuViec`, `LichSuCongTac` loại `TaiTuyen`, `taiKhoanCanMoLai` có giá trị |
| TC-TD-13 | FR-TD-13 | U | Hủy tiếp nhận khi QĐ chưa áp dụng → NV xóa mềm, phiếu giảm, hồ sơ `NhanViec`; tái tuyển → khôi phục `DaNghiViec` + ngày nghỉ cũ; QĐ đã áp dụng → `KHONG_THE_HUY_TIEP_NHAN` |
| TC-TD-14 | FR-TD-14 | U | Sao chép sang phiếu đang tuyển → hồ sơ mới `Moi`, `hoSoGocId` đúng, tệp trỏ cùng tệp |
| TC-TD-15 | FR-TD-15 | U | Hồ sơ `KhongTuyen` kết thúc 13 tháng trước → ẩn danh (CCCD/SĐT/email null, tệp xóa, `HoTen = "Ứng viên UV…"`); 11 tháng → giữ nguyên; `DaTiepNhan` không bao giờ bị ẩn danh |
| TC-TD-16 | FR-TD-16 | U | `vw_TienDoTuyenDung` đếm phễu đúng trên dữ liệu mẫu; TBP chỉ thấy phiếu bộ phận mình |
| TC-TD-17 | FR-TD-17 | I | Ngừng một tiêu chí → không xuất hiện trong form chấm điểm mới, điểm cũ vẫn hiển thị |
| TC-TD-18 | FR-TD-18 | U, I, E | Phiếu còn vị trí và đến hạn trong ngưỡng cấu hình → `Gấp`; ngoài ngưỡng → `Bình thường`; phiếu tạm dừng/đã đóng không bị tính đang cần tuyển; thiếu 24 tháng dữ liệu → không có đường dự báo; TBP chỉ xem số liệu bộ phận mình; biểu đồ phân biệt lịch sử, nhu cầu đã duyệt và dự báo |

### 2.8 Dashboard
| TC | FR | Tầng | Kịch bản → kết quả mong đợi |
|---|---|---|---|
| TC-DB-01 | FR-DB-01 | U, E | KPI khớp truy vấn kiểm chứng trên seed 50 NV; `tbp.demo` thấy số của bộ phận mình; `daTrienKhai=true` |
| TC-DB-02 | FR-DB-02 | I | 3 chứng chỉ ATTP sắp hết hạn của seed xuất hiện trong khối Cảnh báo |
| TC-DB-03 | FR-DB-03 | I | `gm.demo` hàng chờ có QĐ chờ ký + phiếu chờ duyệt; `hr.demo` có phiếu chờ thẩm định |

## 3. Kịch bản E2E (Playwright)

Thư mục `frontend/e2e/m2/`; fixture `dangNhapVoi(taiKhoan)` (đọc mật khẩu từ biến môi trường CI, không hardcode); mỗi spec độc lập dữ liệu (tạo dữ liệu riêng có hậu tố thời gian).

| Spec | Tài khoản | Các bước chính | Kiểm chứng | TC |
|---|---|---|---|---|
| `tuyen-dung-tron-quy-trinh.spec.ts` | tbp → hr → gm → hr | TBP lập phiếu *NV lễ tân* SL 2 → gửi; HR thẩm định đạt; GM duyệt (từ hàng chờ Dashboard); HR thêm 2 hồ sơ, lịch phỏng vấn, chấm điểm; đề nghị → đồng ý; bổ sung thông tin nhận việc; **Tiếp nhận** 1 hồ sơ | Hồ sơ NV mới có đủ thông tin đã nhập ở hồ sơ tuyển dụng (nơi sinh, CCCD, ngân hàng…); QĐ tiếp nhận nháp tồn tại; phiếu 1/2 | TC-TD-01…03, 05, 07, 10, 11 |
| `tuyen-dung-tai-tuyen.spec.ts` | hr | Hồ sơ có CCCD của NV đã nghỉ (seed) → cảnh báo tái tuyển → tiếp nhận → hủy tiếp nhận | Giữ mã NV cũ; hủy → NV trở lại *Đã nghỉ* | TC-TD-12, 13 |
| `pham-vi-tbp.spec.ts` | tbp, nv | TBP mở *Nhân viên*, tìm NV bộ phận khác qua URL chi tiết; NV mở *Hồ sơ của tôi*, sửa SĐT | TBP chỉ thấy bộ phận mình, URL ngoài phạm vi → thông báo không có quyền; CCCD bị che; NV sửa được SĐT, không thấy nút sửa CCCD | TC-PV-01…03, TC-NV-08, TC-CN-01/02 |
| `quyet-dinh-bo-nhiem.spec.ts` | hr → gm → hr | Từ Tổ chức → *Lập QĐ bổ nhiệm* TBP → GM ký → HR áp dụng | Cây bộ phận hiện trưởng BP mới; InfoBar gợi ý gán vai trò | TC-QD-03, 04, TC-TC-04 |
| `quyet-dinh-thoi-viec.spec.ts` | hr → gm → hr → nv | Cho nghỉ việc NV có tài khoản → ký → áp dụng → NV đăng nhập | Đăng nhập thất bại; NV trạng thái *Đã nghỉ* | TC-QD-06, 07 |
| `nhan-vien-tao-sua.spec.ts` | hr | Wizard tạo trực tiếp (nơi sinh chọn tên cũ), upload tài liệu, thêm chứng chỉ, sửa tab liên hệ; thử đổi bộ phận | Mã NV sinh; "(nay là …)" hiển thị; ô bộ phận khóa kèm InfoBar | TC-NV-03, 04, 05, 10, TC-DM-04 |
| `ma-tran-quyen.spec.ts` | admin → tài khoản mới | Tạo vai trò tùy biến, cấp `NHAN_VIEN.XEM` phạm vi bộ phận, tạo tài khoản gán vai trò → đăng nhập (đổi mật khẩu tạm) | Menu *Nhân viên* xuất hiện, Dashboard bố cục đúng nhóm | TC-TK-02, 06, 07 |
| `danh-muc-to-chuc.spec.ts` | hr | Thêm nguồn tuyển dụng, ngừng một dân tộc; tạo bộ phận con, thử tạo vòng lặp | Mục ngừng biến mất khỏi form NV; lỗi vòng lặp hiển thị đúng microcopy | TC-DM-02, 03, TC-TC-01, 02 |
| `dashboard-m2.spec.ts` | hr, tbp, gm | Mở Dashboard từng tài khoản | KPI có số, cảnh báo chứng chỉ, hàng chờ đúng vai trò | TC-DB-01…03 |
| `responsive-m2.spec.ts` | tbp | Viewport 390×844: danh sách NV dạng thẻ, duyệt hồ sơ, kanban dạng tab | Không tràn ngang, thao tác chính dùng được | NFR-07 |

## 4. Ma trận tài khoản demo × chức năng × phạm vi

| Chức năng (quyền) | admin | hr.demo | tbp.demo | kt.demo | gm.demo | nv.demo |
|---|---|---|---|---|---|---|
| Danh mục – sửa (`DANH_MUC.QUAN_LY`) | ✅ | ✅ | ❌ | ❌ | ❌ | ❌ |
| Tổ chức – xem / sửa | ✅ / ✅ | ✅ / ✅ | ✅ / ❌ | ✅ / ❌ | ✅ / ❌ | ❌ |
| Nhân viên – xem | Toàn KS | Toàn KS | Bộ phận (che CCCD) | Toàn KS | Toàn KS | Cá nhân |
| Nhân viên – tạo / sửa | ❌ / ❌ | ✅ / ✅ | ❌ / ❌ | ❌ / ❌ | ❌ / ❌ | ❌ / 5 trường |
| Quyết định – xem / lập / ký | Toàn KS / ❌ / ❌ | Toàn KS / ✅ / ❌ | Bộ phận / ❌ / ❌ | ❌ | Toàn KS / ❌ / ✅ | Cá nhân / ❌ / ❌ |
| Tuyển dụng – xem / đề xuất / quản lý / duyệt | ❌ | Toàn KS / ✅ / ✅ / ❌ | Bộ phận / ✅ / ❌ / ❌ | ❌ | Toàn KS / ❌ / ❌ / ✅ | ❌ (trừ lịch PV nếu được phân công) |
| Tài khoản – xem / quản lý | ✅ / ✅ | ✅ / ✅ | ❌ | ❌ | ❌ | ❌ |
| Vai trò & ma trận | ✅ | ❌ | ❌ | ❌ | ❌ | ❌ |

Nguồn: ma trận seed `VaiTroMacDinh` + 4 quyền tuyển dụng ([03 §4.3](03-thiet-ke-csdl.md#43-quyền--ma-trận-themtuyendung--nối-cuối-danhsachquyentatca-và-vaitromacdinhmatran)). Test I `PhamViTheoTaiKhoanTests` chạy toàn bộ ô của bảng.

## 5. Kiểm thử phi chức năng
| NFR | Cách đo | Ngưỡng |
|---|---|---|
| NFR-01 | Script gọi `danhSachNhanVien` 50 lần (lọc + tìm) trên SQL Server dev 500 NV | p95 < 1s |
| NFR-02 | Đo `tiepNhanUngVien` 20 lần | < 2s; test rollback xanh |
| NFR-03 | Test U kiểm tra `AuditLog` sau mỗi mutation ghi | Có bản ghi cũ/mới |
| NFR-04 | Test I che trường, `/tep` 403, ẩn danh | Xanh |
| NFR-05 | Test U 2 lần lưu cùng `rowVersion` | Lần 2 `DU_LIEU_DA_THAY_DOI` |
| NFR-06 | Playwright + `@axe-core/playwright` trên 6 màn hình chính | 0 lỗi mức serious/critical |
| NFR-07 | `responsive-m2.spec.ts` | Xanh |

## 6. Checklist UAT cho HR

Thực hiện trên môi trường dev với seed 2F; HR ghi ✅ / ❌ + ghi chú.

**A. Danh mục & tổ chức**
- [ ] Danh sách 63 tỉnh thành và quan hệ sáp nhập đúng (đối chiếu văn bản chính thức).
- [ ] Cây bộ phận, chức danh, cấp bậc phản ánh đúng khách sạn (sửa nếu khác seed).
- [ ] Nguồn tuyển dụng, lý do không tuyển, tiêu chí phỏng vấn phù hợp thực tế.

**B. Hồ sơ nhân viên**
- [ ] Tạo hồ sơ NV hiện hữu đủ thông tin; nơi sinh chọn được tên tỉnh cũ.
- [ ] Đổi bộ phận bị chặn và được hướng dẫn lập QĐ điều chuyển.
- [ ] TBP chỉ thấy NV bộ phận mình; thông tin CCCD/STK bị ẩn với TBP.

**C. Quyết định**
- [ ] Lập – ký – áp dụng QĐ điều chuyển, bổ nhiệm TBP, thôi việc đúng hiệu ứng.

**D. Tuyển dụng**
- [ ] Luồng phiếu nhu cầu TBP → HR → GM hợp lý.
- [ ] Hồ sơ ứng viên, phỏng vấn, đề nghị, tiếp nhận: hồ sơ NV tạo ra **không phải nhập lại** thông tin.
- [ ] Tái tuyển giữ mã NV cũ; hủy tiếp nhận hoạt động đúng.

**E. Xác nhận phương án tạm (PRD §11.2)**
- [ ] #9 Phiếu nhu cầu luôn qua GM duyệt.
- [ ] #10 Tái tuyển dùng lại hồ sơ NV cũ.
- [ ] #11 Lưu hồ sơ không trúng tuyển 12 tháng rồi ẩn danh; không có kho dự trữ.
- [ ] #12 Nơi sinh/quê quán chọn được tên tỉnh cũ; địa chỉ và nơi cấp CCCD giữ dạng văn bản.
- [ ] #13 Một bộ tiêu chí phỏng vấn chung.

**Biên bản**: ngày, người tham gia, kết quả từng mục, lỗi phát sinh & hạn sửa – lưu vào [TIEN_DO.md](TIEN_DO.md).
