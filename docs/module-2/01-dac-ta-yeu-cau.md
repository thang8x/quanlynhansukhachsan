# 01 – Đặc tả yêu cầu (SRS) – Module 2

> Nguồn: [PRD §2–§3](../PRD.md) (v0.4) · Phạm vi & quyết định: [README](README.md) · Ưu tiên theo **MoSCoW** (M = bắt buộc, S = nên có, C = có thì tốt)

## 1. Tác nhân

| Tác nhân | Vai trò hệ thống | Phạm vi mặc định | Mục tiêu chính trong M2 |
|---|---|---|---|
| **HR** | `HR` | Toàn KS | Quản lý tổ chức, hồ sơ NV, quyết định, tuyển dụng, tài khoản |
| **Trưởng bộ phận (TBP)** | `TruongBoPhan` (+ `NhanVien`) | Bộ phận (gồm bộ phận con) | Xem NV bộ phận, lập phiếu nhu cầu, phỏng vấn chuyên môn |
| **GM** | `GM` | Toàn KS | Duyệt phiếu nhu cầu & đề nghị lương vượt khung, ký quyết định |
| **Kế toán** | `KeToan` | Toàn KS | Xem hồ sơ (ngân hàng, MST) phục vụ M5 |
| **Admin** | `Admin` | Toàn KS | Vai trò, ma trận quyền, danh mục, tỉnh thành |
| **Nhân viên** | `NhanVien` | Cá nhân | Xem / sửa hạn chế hồ sơ của mình |
| **Người phỏng vấn** | Bất kỳ NV được phân công | Hồ sơ được phân công | Ghi đánh giá phỏng vấn |
| **Hệ thống (job)** | – | – | Áp dụng QĐ đến hạn, ẩn danh hóa hồ sơ ứng viên quá hạn |

## 2. Danh sách use case

| Mã | Use case | Tác nhân | Lát cắt | FR |
|---|---|---|---|---|
| UC-01 | Quản lý danh mục dùng chung | HR, Admin | 2.0 | FR-DM-01…03 |
| UC-02 | Tra cứu & cập nhật danh mục tỉnh thành | Mọi người / Admin | 2.0 | FR-DM-04…05 |
| UC-03 | Quản lý cây bộ phận | HR, Admin | 2.1 | FR-TC-01…04 |
| UC-04 | Quản lý chức danh & cấp bậc | HR, Admin | 2.2 | FR-TC-05…06 |
| UC-05 | Tra cứu danh sách nhân viên | HR, TBP, GM, KT, Admin | 2.3 | FR-NV-01…02 |
| UC-06 | Xem / cập nhật hồ sơ nhân viên | HR (TBP xem) | 2.3 | FR-NV-03, 05…08 |
| UC-07 | Tạo trực tiếp hồ sơ NV (khởi tạo dữ liệu) | HR | 2.3 | FR-NV-04 |
| UC-08 | Quản lý chứng chỉ & tài liệu NV | HR | 2.4 | FR-NV-09…11 |
| UC-09 | Hồ sơ của tôi | Nhân viên | 2.6 | FR-CN-01…02 |
| UC-10 | Quản lý tài khoản người dùng | HR, Admin | 2.9 | FR-TK-01…05, 09 |
| UC-11 | Quản lý vai trò & ma trận quyền | Admin | 2.9 | FR-TK-06…07 |
| UC-12 | Xem nhật ký đăng nhập | HR, Admin | 2.9 | FR-TK-08 |
| UC-13 | Lập – ký – áp dụng quyết định nhân sự | HR, GM, hệ thống | 2.10 | FR-QD-01…05, 08…09 |
| UC-14 | Điều chuyển / cho nghỉ việc | HR | 2.5 | FR-QD-06…07 |
| UC-15 | Lập & duyệt phiếu nhu cầu tuyển dụng | TBP, HR, GM | 2.11 | FR-TD-01…04 |
| UC-16 | Quản lý hồ sơ tuyển dụng & phỏng vấn | HR, người phỏng vấn | 2.11 | FR-TD-05…07, 14, 17 |
| UC-17 | Đề nghị tuyển dụng | HR, GM | 2.11 | FR-TD-08…10 |
| UC-18 | Tiếp nhận ứng viên thành NV (gồm tái tuyển, hủy tiếp nhận) | HR | 2.11 | FR-TD-11…13 |
| UC-19 | Ẩn danh hóa & báo cáo tuyển dụng | Hệ thống, HR | 2.11 | FR-TD-15…16 |
| UC-20 | Dashboard nhân sự dữ liệu thật | Mọi người | 2.8 | FR-DB-01…03 |
| UC-21 | Phân tích, ưu tiên & dự báo nhu cầu tuyển dụng | HR, TBP/HOD | 2.11 | FR-TD-18 |

## 3. Yêu cầu chức năng

Định dạng tiêu chí chấp nhận: **Cho** (bối cảnh) · **Khi** (hành động) · **Thì** (kết quả). Mã lỗi theo [04-thiet-ke-api.md §10](04-thiet-ke-api.md#10-bảng-mã-lỗi).

### 3.1 Danh mục dùng chung & tỉnh thành (2.0)

| Mã | Yêu cầu | Ưu tiên | Tiêu chí chấp nhận | PRD |
|---|---|---|---|---|
| FR-DM-01 | Xem danh sách loại danh mục và mục theo loại (lọc đang hoạt động, tìm không dấu) | M | Cho người có `DANH_MUC.XEM` · Khi mở loại `DAN_TOC` · Thì thấy 55 mục sắp theo `ThuTu` | §3.5 |
| FR-DM-02 | Thêm / sửa mục trong loại có `ChoPhepThem = true`; mã duy nhất trong loại | M | Khi thêm mục trùng mã · Thì lỗi `MA_DANH_MUC_DA_TON_TAI` | §3.5 |
| FR-DM-03 | Ngừng / kích hoạt lại mục; không xóa cứng | M | Cho mục đang được NV tham chiếu · Khi ngừng · Thì mục ẩn khỏi ô chọn, hồ sơ cũ vẫn hiển thị tên | §3.5 |
| FR-DM-04 | Tra cứu tỉnh thành: mặc định 34 đơn vị hiện hành; tùy chọn "gồm tên cũ" hiển thị *"Hà Giang (nay là Tuyên Quang)"* | M | Khi gọi `danhSachTinhThanh(baoGomDaSapNhap: true)` · Thì nhận 63 bản ghi, tên cũ có `sapNhapVao` | §3.5 |
| FR-DM-05 | Admin/HR sửa tên/mã tỉnh thành, đánh dấu sáp nhập (khi có văn bản thay đổi địa giới) | S | Khi đánh dấu một đơn vị hết hiệu lực mà không chọn đơn vị sáp nhập · Thì lỗi `TINH_THANH_THIEU_DON_VI_SAP_NHAP` | §3.5 |

### 3.2 Tổ chức (2.1 – 2.2)

| Mã | Yêu cầu | Ưu tiên | Tiêu chí chấp nhận | PRD |
|---|---|---|---|---|
| FR-TC-01 | Xem cây bộ phận: tên, mã, trưởng BP, số NV đang làm, cờ 24/7, nhóm LĐ mặc định, hưởng SVC | M | Cho seed mặc định · Khi mở *Tổ chức* · Thì thấy 9 khối cấp 1, mở rộng được cấp 2 | §3.1 |
| FR-TC-02 | Tạo / sửa bộ phận (mã duy nhất, chọn bộ phận cha, không tạo vòng lặp) | M | Khi đặt cha của "Tiền sảnh" là "Lễ tân" (con của nó) · Thì lỗi `BO_PHAN_VONG_LAP` | §3.1 |
| FR-TC-03 | Ngừng hoạt động bộ phận | M | Cho bộ phận còn NV đang làm hoặc con đang hoạt động · Khi ngừng · Thì lỗi `BO_PHAN_CON_NHAN_VIEN` / `BO_PHAN_CON_BO_PHAN_CON` | §3.1 |
| FR-TC-04 | Trưởng bộ phận **chỉ đọc** trên form bộ phận; gán qua QĐ bổ nhiệm (FR-QD-04) | M | Form bộ phận hiển thị trưởng BP + liên kết "Lập QĐ bổ nhiệm" | §3.1, §3.6 |
| FR-TC-05 | Quản lý chức danh: mã, tên, bộ phận, trình độ yêu cầu (quyết định hạn thử việc 60/30/6 ngày), ngừng hoạt động | M | Khi tạo NV với chức danh không thuộc bộ phận đã chọn · Thì lỗi `CHUC_DANH_KHONG_THUOC_BO_PHAN` | §3.2, §4.1 |
| FR-TC-06 | Quản lý cấp bậc: bậc (duy nhất), tên, khung lương min–max, hệ số điểm SVC | M | Khi nhập min > max · Thì lỗi `KHUNG_LUONG_KHONG_HOP_LE` | §3.2 |

### 3.3 Hồ sơ nhân viên (2.3 – 2.4)

| Mã | Yêu cầu | Ưu tiên | Tiêu chí chấp nhận | PRD |
|---|---|---|---|---|
| FR-NV-01 | Danh sách NV: lọc bộ phận (gồm con), chức danh, trạng thái, nhóm LĐ, loại hình; tìm không dấu theo mã/họ tên/SĐT/CCCD; sắp xếp; cursor pagination 25/50/100 | M | Cho 500 NV · Khi tìm "nguyen van" · Thì trả kết quả < 1 giây, khớp "Nguyễn Văn …" | §3.3, §10 |
| FR-NV-02 | Xuất danh sách đang lọc ra Excel (cột theo quyền xem, đã che trường nhạy cảm nếu không đủ quyền) | S | Khi TBP xuất · Thì file chỉ có NV bộ phận mình, CCCD bị che | §3.3 |
| FR-NV-03 | Chi tiết NV theo tab: Thông tin chung · Nhân thân & giấy tờ · Liên hệ & ngân hàng · Công việc · Người phụ thuộc · Chứng chỉ · Tài liệu · Lịch sử công tác · Chức vụ · Nguồn tuyển dụng | M | Mỗi tab tải độc lập; tab Hợp đồng hiển thị "Sắp có (M3)" | §3.3 |
| FR-NV-04 | Tạo trực tiếp hồ sơ NV (`taoNhanVien`) – bắt buộc lý do khởi tạo; sinh mã NV; trạng thái do HR chọn (`ThuViec`/`ChinhThuc`) | M | Cho HR có `NHAN_VIEN.TAO` · Khi lưu đủ trường bắt buộc · Thì nhận `NV000xxx`, audit ghi lý do | §3.4 |
| FR-NV-05 | Cập nhật hồ sơ: nhóm định danh, nhân thân, giấy tờ, BH & thuế, liên hệ, ngân hàng. **Trường công việc** (bộ phận, chức danh, cấp bậc, nhóm LĐ, trạng thái) khóa – đổi qua QĐ (BR-09) | M | Khi gửi `capNhatNhanVien` có `boPhanId` khác · Thì lỗi `TRUONG_CONG_VIEC_DOI_QUA_QUYET_DINH` | §3.3, §3.6 |
| FR-NV-06 | Người phụ thuộc: thêm, sửa, kết thúc giảm trừ (không xóa nếu đã đăng ký thuế) | M | Khi `giamTruDenNgay < giamTruTuNgay` · Thì lỗi `KHOANG_NGAY_KHONG_HOP_LE` | §3.3 |
| FR-NV-07 | Ảnh đại diện: tải lên jpg/png ≤ 2 MB, cắt vuông phía FE | S | Khi tải 5 MB · Thì lỗi `TEP_VUOT_DUNG_LUONG` | §3.3 |
| FR-NV-08 | Che trường nhạy cảm theo quyền (D4) | M | Cho TBP xem NV bộ phận · Thì `soCCCD = "••••••••1234"`, `soTaiKhoan` che | §10 |
| FR-NV-09 | Chứng chỉ: thêm / sửa / xóa mềm; loại (ATTP, khám SK, ngoại ngữ, PCCC, nghiệp vụ, khác) | M | Khi `ngayHetHan < ngayCap` · Thì lỗi `KHOANG_NGAY_KHONG_HOP_LE` | §3.3 |
| FR-NV-10 | Tài liệu: tải lên (đuôi & dung lượng theo tham số), tải xuống có kiểm quyền, xóa mềm | M | Khi người không có quyền gọi `/tep/{id}` · Thì HTTP 403 | §3.3, §10 |
| FR-NV-11 | `chungChiSapHetHan(soNgay)` – chứng chỉ hết hạn trong N ngày (mặc định 30) theo phạm vi | M | Cho ATTP hết hạn sau 10 ngày · Thì xuất hiện trong kết quả và cảnh báo Dashboard | §3.4 |

### 3.4 Cá nhân & phạm vi dữ liệu (2.6 – 2.7)

| Mã | Yêu cầu | Ưu tiên | Tiêu chí chấp nhận | PRD |
|---|---|---|---|---|
| FR-CN-01 | `hoSoCuaToi` – NV xem toàn bộ hồ sơ của mình (không che) | M | Cho `nv.demo` đã liên kết hồ sơ · Thì thấy đủ CCCD, STK của chính mình | §2.4 |
| FR-CN-02 | NV tự cập nhật nhóm trường **hạn chế**: SĐT, email, địa chỉ tạm trú, liên hệ khẩn cấp (quyền `NHAN_VIEN.SUA` phạm vi cá nhân) | M | Khi NV gửi thay đổi `soCCCD` · Thì lỗi `TRUONG_KHONG_DUOC_TU_SUA` | §2 ma trận |
| FR-PV-01 | Mọi truy vấn NV / QĐ / tuyển dụng lọc theo phạm vi của quyền tương ứng: toàn KS · bộ phận (gồm con) · cá nhân | M | Cho `tbp.demo` (TBP khối Tiền sảnh) · Khi gọi `danhSachNhanVien` · Thì chỉ có NV thuộc Tiền sảnh, Lễ tân, Concierge, Tổng đài | §2.4 |
| FR-PV-02 | Truy cập chi tiết bản ghi ngoài phạm vi → `KHONG_DU_QUYEN` (không lộ tồn tại) | M | Khi TBP gọi `chiTietNhanVien(id)` của bộ phận khác · Thì lỗi `KHONG_DU_QUYEN` | §2.4 |
| FR-PV-03 | Người dùng có phạm vi bộ phận/cá nhân nhưng **chưa liên kết** hồ sơ NV → danh sách rỗng + gợi ý liên hệ HR | M | Cho tài khoản TBP chưa liên kết · Thì danh sách rỗng, InfoBar hướng dẫn | §2.4 |

### 3.5 Tài khoản & phân quyền (2.9)

| Mã | Yêu cầu | Ưu tiên | Tiêu chí chấp nhận | PRD |
|---|---|---|---|---|
| FR-TK-01 | Danh sách tài khoản: tên đăng nhập, họ tên, NV liên kết, vai trò, trạng thái, lần đăng nhập cuối; lọc & tìm | M | – | §2.4 |
| FR-TK-02 | Tạo tài khoản: tên đăng nhập duy nhất, liên kết tối đa 1 NV (đang làm), vai trò, mật khẩu tạm sinh tự động → `BatBuocDoiMatKhau = true` | M | Khi liên kết NV đã có tài khoản · Thì lỗi `NHAN_VIEN_DA_CO_TAI_KHOAN` | §2.4 |
| FR-TK-03 | Khóa / mở khóa tài khoản; khóa thì thu hồi mọi refresh token; không tự khóa chính mình | M | Khi Admin khóa tài khoản của mình · Thì lỗi `KHONG_THE_TU_KHOA` | §2.4 |
| FR-TK-04 | Đặt lại mật khẩu → mật khẩu tạm hiển thị **một lần**, bật bắt buộc đổi, thu hồi phiên | M | Đăng nhập bằng mật khẩu tạm → chuyển màn hình đổi mật khẩu (Module 0) | §2.2 |
| FR-TK-05 | Gán / gỡ vai trò cho tài khoản | M | Gỡ vai trò Admin của tài khoản Admin cuối cùng · Thì lỗi `KHONG_THE_GO_QUYEN_QUAN_TRI` | §2.4 |
| FR-TK-06 | Danh sách vai trò; tạo / sửa vai trò tùy biến (mã, tên hiển thị, nhóm giao diện); không xóa vai trò hệ thống | M | Xóa vai trò `LaHeThong` · Thì lỗi `VAI_TRO_HE_THONG_KHONG_XOA_DUOC` | §2.4 |
| FR-TK-07 | Ma trận quyền: lưới vai trò × quyền, chọn phạm vi cho quyền `CoPhamVi`; hiệu lực ở lần làm mới token kế tiếp (≤ 15 phút); ghi audit | M | Gỡ `VAI_TRO.QUAN_LY` khỏi Admin · Thì lỗi `KHONG_THE_GO_QUYEN_QUAN_TRI` | §2.4 |
| FR-TK-08 | Xem nhật ký đăng nhập: lọc tài khoản, khoảng thời gian, thành công/thất bại | S | – | §2.4 |
| FR-TK-09 | Seed dev liên kết tài khoản demo ↔ hồ sơ NV (nợ kỹ thuật B6 Module 0) | M | `tbp.demo` thấy chip *Bộ phận: Tiền sảnh*, `nv.demo` thấy nhóm menu *Cá nhân* | Module 0 |

### 3.6 Quyết định nhân sự (2.5 + 2.10)

| Mã | Yêu cầu | Ưu tiên | Tiêu chí chấp nhận | PRD |
|---|---|---|---|---|
| FR-QD-01 | Danh sách QĐ: lọc loại, trạng thái, NV, khoảng ngày hiệu lực; theo phạm vi | M | – | §3.6 |
| FR-QD-02 | Lập / sửa QĐ `Nhap` cho các loại: tiếp nhận, bổ nhiệm, miễn nhiệm, điều chuyển, khen thưởng, kỷ luật, thôi việc (thay đổi lương → M3) | M | Số QĐ trùng · Thì lỗi `SO_QUYET_DINH_DA_TON_TAI` | §3.6 |
| FR-QD-03 | Ký QĐ (`QUYET_DINH.KY`): `Nhap → DaKy`, ghi người ký, chức vụ người ký, ngày ký; đính kèm bản scan | M | – | §3.6 |
| FR-QD-04 | Áp dụng QĐ (`DaKy → DaApDung`): HR bấm hoặc **job hằng ngày** khi đến ngày hiệu lực; một transaction (lịch sử công tác, nhiệm kỳ, trưởng BP, trạng thái NV) | M | Áp dụng QĐ chưa ký · Thì lỗi `QUYET_DINH_CHUA_KY`; ngày hiệu lực tương lai · Thì `QUYET_DINH_CHUA_DEN_HIEU_LUC` | §3.6 |
| FR-QD-05 | Hủy QĐ (chỉ khi chưa áp dụng), bắt buộc lý do | M | – | §3.6 |
| FR-QD-06 | Mutation tiện ích `dieuChuyenNhanVien`, `choNghiViec` → sinh QĐ `Nhap` điền sẵn (D2) | M | Kết quả trả về QĐ vừa tạo, NV chưa đổi cho tới khi áp dụng | §3.6 |
| FR-QD-07 | Áp dụng QĐ **thôi việc**: NV `DaNghiViec`, ngày & lý do nghỉ, vô hiệu tài khoản + thu hồi token, đóng nhiệm kỳ chức vụ đang mở | M | Sau áp dụng `nv.demo` đăng nhập · Thì `DANG_NHAP_THAT_BAI` | §3.3, §2.4 |
| FR-QD-08 | Timeline lịch sử công tác & nhiệm kỳ chức vụ trong hồ sơ NV; `quyetDinhCuaToi` | M | – | §3.3 |
| FR-QD-09 | Quản lý danh mục chức vụ (`taoChucVu`, sửa, ngừng) | S | – | §3.6 |

### 3.7 Tuyển dụng & tiếp nhận (2.11)

| Mã | Yêu cầu | Ưu tiên | Tiêu chí chấp nhận | PRD |
|---|---|---|---|---|
| FR-TD-01 | Lập / sửa phiếu nhu cầu (`Nhap`, trả lại): vị trí, số lượng, lý do, yêu cầu, lương dự kiến, ngày cần có người. TBP chỉ cho bộ phận mình | M | TBP chọn bộ phận khác · Thì lỗi `KHONG_DU_QUYEN` | §3.7.2 |
| FR-TD-02 | Gửi phiếu (`Nhap → ChoThamDinh`); HR thẩm định **đạt** (`→ ChoDuyet`) hoặc **trả lại** (`→ Nhap`, bắt buộc ý kiến). Phiếu do HR lập bỏ qua thẩm định | M | Trả lại không có ý kiến · Thì lỗi `THIEU_Y_KIEN` | §3.7.2 |
| FR-TD-03 | GM duyệt (`→ DangTuyen`) hoặc từ chối (`→ TuChoi`, bắt buộc lý do) | M | Người không có `TUYEN_DUNG.DUYET` duyệt · Thì `AUTH_NOT_AUTHORIZED` | §3.7.2, §11.2 #9 |
| FR-TD-04 | Tạm dừng / mở lại / đóng sớm phiếu; người lập hủy phiếu khi chưa có ứng viên được tiếp nhận | M | Hủy phiếu đã có người tiếp nhận · Thì lỗi `CHUYEN_TRANG_THAI_KHONG_HOP_LE` | §3.7.2 |
| FR-TD-05 | Lập hồ sơ tuyển dụng gắn phiếu `DangTuyen`; bắt buộc đồng ý xử lý dữ liệu; **kiểm tra trùng** CCCD/SĐT/email (cảnh báo hoặc chặn) | M | Phiếu `TamDung` · Thì lỗi `PHIEU_NHU_CAU_KHONG_DANG_TUYEN`; chưa tick đồng ý · Thì `CHUA_DONG_Y_XU_LY_DU_LIEU` | §3.7.3 |
| FR-TD-06 | Chuyển trạng thái hồ sơ theo bảng hợp lệ; loại (`KhongTuyen`) bắt buộc lý do danh mục | M | `Moi → NhanViec` · Thì lỗi `CHUYEN_TRANG_THAI_KHONG_HOP_LE` | §3.7.3 |
| FR-TD-07 | Lên lịch phỏng vấn (vòng, thời gian, hình thức, người phỏng vấn); người được phân công ghi kết quả + điểm từng tiêu chí (1–5) + nhận xét | M | Người không được phân công ghi đánh giá · Thì lỗi `KHONG_PHAI_NGUOI_PHONG_VAN` | §3.7.3 |
| FR-TD-08 | Lập đề nghị tuyển dụng: vị trí, cấp bậc, lương thử việc & chính thức, số ngày thử việc, ngày vào làm dự kiến, hạn phản hồi | M | Số ngày thử việc vượt hạn theo trình độ chức danh · Thì lỗi `THU_VIEC_VUOT_THOI_HAN` | §3.7.3, §4.1 |
| FR-TD-09 | Đề nghị **vượt khung cấp bậc** hoặc vượt lương dự kiến của phiếu → cần GM duyệt trước khi gửi | M | Gửi đề nghị cần duyệt mà chưa duyệt · Thì lỗi `LUONG_DE_NGHI_CAN_DUYET` | §3.7.3 |
| FR-TD-10 | Ghi nhận phản hồi ứng viên (đồng ý → hồ sơ `NhanViec`; từ chối → `KhongTuyen` lý do "từ chối đề nghị"); bổ sung **thông tin nhận việc** | M | – | §3.7.3 |
| FR-TD-11 | **Tiếp nhận**: kiểm tra đủ trường, không trùng → tạo NV + chứng chỉ + tài liệu + QĐ tiếp nhận `Nhap` trong một transaction; cập nhật phiếu | M | Thiếu CCCD · Thì lỗi `THIEU_THONG_TIN_TIEP_NHAN` kèm danh sách trường | §3.7.4 |
| FR-TD-12 | **Tái tuyển**: CCCD trùng NV `DaNghiViec` → cập nhật hồ sơ NV cũ (giữ mã), `LichSuCongTac` loại `TaiTuyen`, gợi ý mở lại tài khoản | M | Sau tiếp nhận, `maNhanVien` giữ nguyên mã cũ | §3.7.4, §11.2 #10 |
| FR-TD-13 | **Hủy tiếp nhận** khi QĐ chưa áp dụng, chưa có HĐ hiệu lực / công / lương | M | QĐ đã áp dụng · Thì lỗi `KHONG_THE_HUY_TIEP_NHAN` | §3.7.4 |
| FR-TD-14 | Sao chép hồ sơ sang phiếu nhu cầu khác đang tuyển (liên kết hồ sơ gốc, không nhập lại) | S | – | §3.7.3 |
| FR-TD-15 | Job hằng ngày **ẩn danh hóa** hồ sơ `KhongTuyen` quá N tháng (tham số, mặc định 12); HR ẩn danh ngay theo yêu cầu ứng viên | M | Hồ sơ kết thúc 13 tháng trước · Thì CCCD, SĐT, email, địa chỉ, tệp bị xóa, `daAnDanh = true` | §3.7.5, §11.2 #11 |
| FR-TD-16 | Báo cáo tuyển dụng: phiếu đang tuyển & số còn thiếu, phễu theo trạng thái, thời gian tuyển trung bình, tỷ lệ theo nguồn | S | – | §3.7.5 |
| FR-TD-17 | Danh mục tiêu chí phỏng vấn `TIEU_CHI_PHONG_VAN` (HR thêm/ngừng) | M | – | §11.2 #13 |
| FR-TD-18 | Phân tích nhu cầu: KPI tuyển dụng, nhãn `Gấp`/`Bình thường` theo hạn cần người và biểu đồ đường dự báo nhu cầu theo tháng/mùa cho HR/TBP | M | Số liệu đúng phạm vi; ngưỡng ưu tiên cấu hình được; dưới 24 tháng lịch sử thì không hiển thị dự báo mùa vụ; biểu đồ tách lịch sử, nhu cầu đã duyệt và dự báo | §3.7.6 |

### 3.8 Dashboard (2.8)

| Mã | Yêu cầu | Ưu tiên | Tiêu chí chấp nhận | PRD |
|---|---|---|---|---|
| FR-DB-01 | `kpiNhanSu` dữ liệu thật theo phạm vi `DASHBOARD.XEM` (tổng đang làm, mới & nghỉ trong tháng, tỷ lệ nghỉ, thử việc, cơ cấu bộ phận & BO/Xoay ca); `daTrienKhai = true` | M | Số liệu khớp truy vấn kiểm chứng trên seed 50 NV | §2.3 |
| FR-DB-02 | Cảnh báo chứng chỉ bắt buộc hết hạn ≤ 30 ngày trong khối Cảnh báo | M | – | §2.3, §3.4 |
| FR-DB-03 | Hàng chờ duyệt thêm: QĐ chờ ký (`QUYET_DINH.KY`), phiếu nhu cầu chờ thẩm định/duyệt, đề nghị chờ duyệt (`TUYEN_DUNG.DUYET`) | M | GM thấy phiếu `ChoDuyet` trong *Cần tôi duyệt* | §2.3 |

## 4. Quy tắc nghiệp vụ

| Mã | Quy tắc | Áp dụng |
|---|---|---|
| BR-01 | Mã tự sinh: NV `NV` + 6 số; hồ sơ tuyển dụng `UV` + 6 số; phiếu `YCTD-<năm>-` + 4 số (đánh lại từ 0001 mỗi năm). Không tái sử dụng mã của bản ghi đã xóa mềm | FR-NV-04, TD-01, TD-05, TD-11 |
| BR-02 | Duy nhất trong NV chưa xóa: CCCD (12 số), MST (10 hoặc 12 số), mã số BHXH (10 số) | FR-NV-04/05, TD-11 |
| BR-03 | Tuổi tại ngày vào làm: < 15 → chặn (`CHUA_DU_TUOI_LAO_DONG`); 15–< 18 → cảnh báo *lao động chưa thành niên* | FR-NV-04, TD-11 |
| BR-04 | Cây bộ phận không vòng lặp; bộ phận cha phải đang hoạt động | FR-TC-02 |
| BR-05 | Không ngừng bộ phận còn NV đang làm (trạng thái ≠ `DaNghiViec`) hoặc còn bộ phận con hoạt động | FR-TC-03 |
| BR-06 | Chức danh của NV / phiếu / đề nghị phải thuộc bộ phận đã chọn **hoặc một bộ phận tổ tiên** của nó (vd. chức danh *Commis* gắn khối Bếp dùng được cho Bếp nóng) | FR-NV-04, TD-01, TD-08 |
| BR-07 | Cấp bậc: `Bac` duy nhất ≥ 1; `LuongToiThieu ≤ LuongToiDa`; khung 0–0 nghĩa là **chưa cấu hình** (bỏ qua kiểm tra vượt khung) | FR-TC-06, TD-09 |
| BR-08 | FK danh mục trỏ đúng loại; mục / tỉnh thành ngừng hoạt động không chọn được cho dữ liệu mới, dữ liệu cũ giữ nguyên | Mọi form |
| BR-09 | Trường công việc của NV chỉ đổi qua QĐ. Ngoại lệ: NV **tạo trực tiếp** và **chưa có lịch sử công tác** → HR sửa được (sửa sai nhập liệu khởi tạo) | FR-NV-05 |
| BR-10 | Chứng chỉ: `NgayHetHan ≥ NgayCap`; cảnh báo khi còn ≤ N ngày (tham số `CHUNG_CHI_CANH_BAO_NGAY`, mặc định 30) | FR-NV-09/11 |
| BR-11 | Tệp: đuôi & dung lượng theo tham số (`TEP_DUOI_CHO_PHEP` = pdf, jpg, png, docx, xlsx; `TEP_DUNG_LUONG_MB` = 10); ảnh đại diện jpg/png ≤ 2 MB | FR-NV-07/10, TD-05 |
| BR-12 | Phạm vi **bộ phận** = bộ phận của NV liên kết với người dùng + toàn bộ bộ phận con; **cá nhân** = chính NV liên kết | FR-PV-01 |
| BR-13 | NV tự sửa được: `SoDienThoai`, `Email`, `DiaChiTamTru`, `LienHeKhanCapTen`, `LienHeKhanCapSdt` | FR-CN-02 |
| BR-14 | QĐ: số duy nhất; ký khi `Nhap`; áp dụng khi `DaKy` và `NgayHieuLuc ≤ hôm nay`; hủy khi chưa `DaApDung`. (M5: chặn kỳ lương đã khóa) | FR-QD-02…05 |
| BR-15 | Mỗi NV tối đa một chức vụ chính đang mở; mỗi bộ phận một trưởng BP đang mở; người được bổ nhiệm TBP phải thuộc bộ phận đó tại ngày hiệu lực | FR-QD-04 |
| BR-16 | Thôi việc: `NgayNghiViec ≥ NgayVaoLam`; áp dụng → vô hiệu tài khoản, thu hồi refresh token, đóng mọi nhiệm kỳ đang mở (tự sinh bản ghi miễn nhiệm gắn cùng QĐ) | FR-QD-07 |
| BR-17 | Tài khoản ↔ NV tối đa 1–1; không liên kết NV `DaNghiViec` | FR-TK-02 |
| BR-18 | Admin luôn giữ `TAI_KHOAN.QUAN_LY`, `VAI_TRO.QUAN_LY`; quyền `CoPhamVi = false` chỉ nhận toàn KS; không xóa vai trò hệ thống; luôn còn ≥ 1 tài khoản Admin hoạt động | FR-TK-05…07 |
| BR-19 | Phiếu nhu cầu: số lượng 1–50; `NgayCanCo ≥ NgayLap`; lương dự kiến từ ≤ đến; lý do `ThayThe` bắt buộc chọn NV được thay; `ThoiVu` bắt buộc khoảng thời gian | FR-TD-01 |
| BR-20 | Chuyển trạng thái phiếu / hồ sơ / đề nghị / QĐ chỉ theo bảng hợp lệ ([02 §8](02-thiet-ke-nghiep-vu.md#8-tuyển-dụng--tiếp-nhận)); trả lại / từ chối / loại bắt buộc ý kiến hoặc lý do | FR-TD-02…06, QD-* |
| BR-21 | Hồ sơ chỉ thêm vào phiếu `DangTuyen`; bắt buộc `DongYXuLyDuLieu = true` | FR-TD-05 |
| BR-22 | Kiểm tra trùng: CCCD trùng NV đang làm → chặn; trùng NV đã nghỉ → cảnh báo tái tuyển; SĐT/email trùng NV hoặc hồ sơ khác → cảnh báo, hiện danh sách | FR-TD-05, TD-11 |
| BR-23 | Đề nghị: số ngày thử việc ≤ 60 / 30 / 6 theo `ChucDanh.TrinhDoYeuCau`; lương thử việc ≥ 85% lương chính thức; cần GM duyệt khi lương chính thức ngoài khung cấp bậc (đã cấu hình) hoặc > `LuongDuKienDen` của phiếu | FR-TD-08/09 |
| BR-24 | Điều kiện tiếp nhận: hồ sơ `NhanViec`, có đề nghị `DongY`, đủ trường bắt buộc nhóm *nhận việc*, không trùng (BR-02), phiếu chưa đủ số lượng | FR-TD-11 |
| BR-25 | Hủy tiếp nhận: QĐ tiếp nhận chưa `DaApDung`; NV chưa có HĐ hiệu lực (M3), lịch/công (M4), lương (M5); với tái tuyển → khôi phục trạng thái `DaNghiViec` và thông tin nghỉ việc cũ | FR-TD-13 |
| BR-26 | Ẩn danh hóa: hồ sơ `KhongTuyen` có `NgayKetThuc + N tháng < hôm nay`, chưa ẩn danh; giữ lại: mã hồ sơ, phiếu, nguồn, trạng thái, lý do, năm sinh, giới tính (phục vụ thống kê) | FR-TD-15 |
| BR-27 | Hồ sơ `DaTiepNhan` khóa sửa; dữ liệu nhân sự sửa trên hồ sơ NV, không đồng bộ ngược | FR-TD-11 |

## 5. Từ điển dữ liệu form

Ký hiệu cột **Bắt buộc**: ● luôn · ◐ theo điều kiện (ghi chú) · ○ không. Độ dài theo ký tự.

### 5.1 Hồ sơ nhân viên (tạo trực tiếp / cập nhật)

| Nhóm | Trường | Kiểu (UI) | Bắt buộc | Kiểm tra |
|---|---|---|---|---|
| Định danh | Họ tên | Text 150 | ● | Chuẩn hóa khoảng trắng, viết hoa chữ đầu |
| | Giới tính | Radio (Nam / Nữ / Khác) | ● | – |
| | Ngày sinh | DatePicker | ● | BR-03 |
| | Ảnh đại diện | Upload | ○ | BR-11 |
| Nhân thân | Quốc tịch | ComboBox `QUOC_TICH` | ● | Mặc định Việt Nam |
| | Dân tộc · Tôn giáo · Trình độ học vấn | ComboBox danh mục | ◐ | Bắt buộc dân tộc khi quốc tịch VN |
| | Tình trạng hôn nhân | Select | ○ | – |
| | Nơi sinh: tỉnh/thành + chi tiết | ComboBox `TinhThanh` (bật "gồm tên cũ") + Text 200 | ◐ | Quốc tịch VN: bắt buộc tỉnh; sinh ở nước ngoài: bỏ trống tỉnh, bắt buộc chi tiết |
| | Quê quán: tỉnh/thành + chi tiết | như trên | ○ | – |
| Giấy tờ | Số CCCD | Text 12 | ◐ | 12 chữ số, BR-02; bắt buộc với quốc tịch VN |
| | Ngày cấp · Nơi cấp | DatePicker · Text 200 | ◐ | Bắt buộc khi có số CCCD; ngày cấp ≤ hôm nay |
| | Mã số thuế | Text 12 | ○ | 10 hoặc 12 chữ số, BR-02 |
| BH & thuế | Mã số BHXH | Text 10 | ○ | 10 chữ số, BR-02 |
| | Nơi KCB (mã, tên) · Ngày tham gia BHXH | Text · DatePicker | ○ | – |
| | Cư trú thuế · Đoàn viên công đoàn | Select · Checkbox | ● · ○ | Mặc định cư trú |
| Liên hệ | SĐT | Text 15 | ● | Số VN `0xxxxxxxxx` hoặc `+84…` |
| | Email | Text 256 | ○ | Định dạng email |
| | Địa chỉ thường trú · tạm trú | Text 500 | ○ | – |
| | Liên hệ khẩn cấp (tên, SĐT) | Text 150 · 15 | ○ | – |
| Ngân hàng | Ngân hàng · Chi nhánh · Số TK · Chủ TK | ComboBox `NGAN_HANG` · Text | ◐ | Có số TK thì bắt buộc ngân hàng; chủ TK mặc định = họ tên không dấu viết hoa |
| Công việc | Bộ phận · Chức danh · Cấp bậc | ComboBox | ● · ● · ○ | BR-06; khóa sau khi tạo (BR-09) |
| | Quản lý trực tiếp | ComboBox NV | ○ | Không chọn chính mình |
| | Ngày vào làm | DatePicker | ● | ≤ hôm nay + 60 ngày |
| | Loại hình · Nhóm lao động | Select | ● | Nhóm LĐ mặc định theo bộ phận |
| | Trạng thái ban đầu | Select (Thử việc / Chính thức) | ● | Chỉ khi tạo trực tiếp |
| Khởi tạo | Lý do tạo trực tiếp | Text 500 | ● | Chỉ với `taoNhanVien` |

### 5.2 Phiếu nhu cầu tuyển dụng

| Trường | Kiểu (UI) | Bắt buộc | Kiểm tra |
|---|---|---|---|
| Bộ phận | ComboBox (TBP: cố định bộ phận mình + con) | ● | FR-TD-01 |
| Chức danh · Cấp bậc dự kiến | ComboBox | ● · ○ | BR-06 |
| Số lượng | Number | ● | 1–50 |
| Loại hình · Nhóm lao động | Select | ● | Nhóm LĐ gợi ý theo bộ phận |
| Lý do | Select (Thay thế / Bổ sung nhân lực / Vị trí mới / Thời vụ) | ● | BR-19 |
| NV được thay thế | ComboBox NV của bộ phận | ◐ | Bắt buộc khi *Thay thế* |
| Thời vụ từ – đến | DateRange | ◐ | Bắt buộc khi *Thời vụ* |
| Mô tả công việc | Textarea 4000 | ● | – |
| Trình độ tối thiểu · Kinh nghiệm · Ngoại ngữ · Chứng chỉ bắt buộc | ComboBox `TRINH_DO_HOC_VAN` · Text 500 ×3 | ○ | – |
| Lương dự kiến từ – đến | Number (₫) | ○ | Từ ≤ đến; hiển thị khung cấp bậc tham khảo |
| Ngày cần có người | DatePicker | ● | ≥ ngày lập |

### 5.3 Hồ sơ tuyển dụng

| Nhóm | Trường | Bắt buộc khi lập | Bắt buộc trước tiếp nhận | Kiểm tra |
|---|---|---|---|---|
| Ứng tuyển | Phiếu nhu cầu | ● | ● | BR-21 |
| | Nguồn ứng tuyển · Người giới thiệu | ● · ◐ | – | Giới thiệu nội bộ → bắt buộc chọn NV |
| | Ngày nộp · Lương mong muốn · Ngày có thể đi làm | ● · ○ · ○ | – | – |
| | Đồng ý xử lý dữ liệu cá nhân | ● | ● | BR-21 |
| | CV & tệp đính kèm | ○ | ○ | BR-11 |
| Cá nhân ban đầu | Họ tên · Ngày sinh · SĐT | ● | ● | BR-03, định dạng SĐT |
| | Giới tính · Quốc tịch · Nơi sinh · Quê quán | ○ | ● (quê quán ○) | Như §5.1 |
| | Email · Địa chỉ liên hệ · Trình độ · Chuyên ngành · Kinh nghiệm · Ngoại ngữ · Chứng chỉ | ○ | ○ | – |
| Nhận việc | CCCD (số, ngày cấp, nơi cấp) | ○ | ● (quốc tịch VN) | BR-02, BR-22 |
| | Dân tộc | ○ | ● (quốc tịch VN) | – |
| | Tôn giáo · Hôn nhân · Địa chỉ thường trú/tạm trú · MST · Mã BHXH · Ngân hàng & STK · Liên hệ khẩn cấp · Ảnh | ○ | ○ (thường trú ●) | BR-02 |
| | Giấy khám sức khỏe | ○ | ○ *(bắt buộc với Bếp/F&B – hoãn, backlog 2026-12-21)* | PRD §3.4 |

## 6. Yêu cầu phi chức năng riêng M2

| Mã | Yêu cầu | Đo lường |
|---|---|---|
| NFR-01 | Danh sách NV 500 bản ghi, lọc + tìm không dấu | p95 < 1 giây (API), trang đầu hiển thị < 1,5 giây |
| NFR-02 | Tiếp nhận ứng viên (7 bước) | < 2 giây, atomic – lỗi bất kỳ bước nào rollback toàn bộ |
| NFR-03 | Audit | Mọi thay đổi NV, QĐ, phiếu, hồ sơ tuyển dụng, tài khoản, ma trận quyền ghi `AuditLog` (cũ/mới) |
| NFR-04 | Dữ liệu cá nhân | Trường nhạy cảm che theo quyền (D4); tệp tải qua endpoint có kiểm quyền (D5); ẩn danh hóa đúng hạn (BR-26) |
| NFR-05 | Đồng thời | `RowVersion` trên NV, phiếu, QĐ: hai người sửa cùng lúc → người sau nhận `DU_LIEU_DA_THAY_DOI` |
| NFR-06 | Truy cập | Form dùng được bằng bàn phím, nhãn liên kết input, thông báo lỗi `aria-live` (kế thừa Module 0) |
| NFR-07 | Responsive | Danh sách & chi tiết NV, duyệt phiếu nhu cầu dùng được trên điện thoại (TBP, GM) |
