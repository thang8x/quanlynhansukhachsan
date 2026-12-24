# 01 – Đặc tả yêu cầu (SRS) – Module 3

> Nguồn: [PRD §4](../PRD.md#4-phân-hệ-2--hợp-đồng-lao-động) (v0.11), §1.4 (căn cứ pháp lý), §3.6 (quyết định), §7.5 (BHXH) · Phạm vi & quyết định: [README](README.md) · Ưu tiên **MoSCoW** (M = bắt buộc, S = nên có, C = có thì tốt)

## 1. Tác nhân

| Tác nhân | Vai trò hệ thống | Phạm vi | Mục tiêu trong M3 |
|---|---|---|---|
| **HR** | `HR` | Toàn KS | Lập HĐ / phụ lục, trình duyệt, in trình ký, xác nhận đã ký, chấm dứt; quản lý mẫu văn bản, người ký, phụ cấp |
| **GM** | `GM` | Toàn KS | Duyệt / trả lại HĐ & phụ lục; là người ký đại diện mặc định |
| **Người ký đại diện** | Không phải tài khoản (dữ liệu cấu hình) | – | Ký bản giấy; tên + chức vụ + giấy ủy quyền in lên HĐ |
| **Trưởng bộ phận (TBP)** | `TruongBoPhan` | Bộ phận | Xem HĐ NV bộ phận (không xem lương nếu không có quyền), nhận cảnh báo hết hạn / thử việc |
| **Kế toán** | `KeToan` | Toàn KS | Xem HĐ, lương & phụ cấp áp dụng (phục vụ M5) |
| **Admin** | `Admin` | Toàn KS | Mẫu văn bản, thông tin đơn vị, tham số, ma trận quyền |
| **Nhân viên** | `NhanVien` | Cá nhân | Xem HĐ & phụ lục của mình, tải bản đã ký |
| **Hệ thống (job)** | – | – | Kích hoạt HĐ đã ký đến ngày, chuyển hết hạn, sinh cảnh báo |

## 2. Danh sách use case

| Mã | Use case | Tác nhân | Lát cắt | FR |
|---|---|---|---|---|
| UC-31 | Quản lý danh mục phụ cấp | HR, Admin | 3.1 | FR-PC-01…03 |
| UC-32 | Cấu hình thông tin đơn vị & người ký đại diện | Admin, HR | 3.1 | FR-DV-01, FR-KY-01…02 |
| UC-33 | Lập / sửa hợp đồng nháp | HR | 3.2 | FR-HD-01…05 |
| UC-34 | Trình duyệt – duyệt – trả lại – hủy HĐ | HR, GM | 3.2 | FR-HD-06…09 |
| UC-35 | Nhập HĐ đã ký (dữ liệu trước go-live) | HR | 3.2 | FR-HD-10 |
| UC-36 | Quản lý mẫu văn bản (.docx) | HR, Admin | 3.3 | FR-MAU-01…07 |
| UC-37 | In trình ký HĐ / phụ lục | HR | 3.3 | FR-IN-01…04 |
| UC-38 | Xác nhận đã ký & kích hoạt | HR, hệ thống | 3.3 | FR-IN-05…06, FR-HD-11…12 |
| UC-39 | Lập – duyệt – ký phụ lục | HR, GM | 3.4 | FR-PL-01…08 |
| UC-40 | Tra lương & phụ cấp áp dụng theo ngày | HR, KT, M5 | 3.4 | FR-LG-01…02 |
| UC-41 | Gia hạn / tái ký / chuyển chính thức | HR | 3.2, 3.4 | FR-HD-13…14 |
| UC-42 | Chấm dứt HĐ | HR, hệ thống (QĐ thôi việc) | 3.4 | FR-HD-15, FR-TH-03 |
| UC-43 | Cảnh báo hết hạn & thử việc | Hệ thống, HR, TBP | 3.5 | FR-CB-01…04 |
| UC-44 | Hợp đồng của tôi | Nhân viên | 3.2 | FR-CN-01 |
| UC-45 | Tích hợp quyết định, tuyển dụng, BHXH | Hệ thống | 3.4–3.5 | FR-TH-01…04, FR-BH-01…03 |
| UC-46 | Đề xuất tăng lương theo hệ số hiệu quả *(2026-12-23 – cần phân tích riêng)* | TBP, HR, GM | 3.6 | FR-TL-01…03 |

## 3. Yêu cầu chức năng

Định dạng tiêu chí chấp nhận: **Cho** · **Khi** · **Thì**. Mã lỗi: [04 §9](04-thiet-ke-api.md#9-bảng-mã-lỗi).

### 3.1 Nền tảng (3.1)

| Mã | Yêu cầu | Ưu tiên | Tiêu chí chấp nhận | PRD |
|---|---|---|---|---|
| FR-PC-01 | Danh mục loại phụ cấp: mã, tên, cờ **chịu thuế**, **tính BH**, cách tính (theo tháng / theo ngày công), mức miễn thuế; mã duy nhất | M | Khi thêm mã `AN_CA` trùng · Thì lỗi `MA_PHU_CAP_DA_TON_TAI` | §4.2 |
| FR-PC-02 | Ngừng / kích hoạt loại phụ cấp; không xóa cứng loại đã dùng trong HĐ | M | Cho phụ cấp đang dùng · Khi ngừng · Thì không còn trong ô chọn của HĐ mới, HĐ cũ vẫn hiển thị | §4.2 |
| FR-PC-03 | Seed phụ cấp mẫu: ăn ca, xăng xe, điện thoại, trách nhiệm, độc hại, ngoại ngữ (HR sửa được) | S | Sau migration có 6 loại `DangHoatDong` | §4.2 |
| FR-DV-01 | Cấu hình **thông tin đơn vị** dùng cho mẫu in: tên pháp nhân, tên giao dịch, MST, địa chỉ, điện thoại, số tài khoản, **vùng lương tối thiểu** | M | Khi in HĐ · Thì các trường `{{DonVi.*}}` lấy từ cấu hình hiện hành | §4.5 (mới) |
| FR-KY-01 | Danh sách **người ký đại diện**: họ tên, chức vụ, số / ngày giấy ủy quyền (nếu không phải người đại diện theo pháp luật), hiệu lực từ–đến, có thể liên kết NV; **đúng một người mặc định** (mặc định GM) | M | Khi đặt người B làm mặc định · Thì người A mất cờ mặc định (một giao dịch) | §4.6 (mới) |
| FR-KY-02 | Không cho chọn người ký hết hiệu lực vào ngày ký dự kiến; ngừng người ký không ảnh hưởng HĐ đã in | M | Cho người ký hết hiệu lực 30/11 · Khi in HĐ ngày ký 01/12 · Thì lỗi `NGUOI_KY_HET_HIEU_LUC` | §4.6 |

### 3.2 Hợp đồng (3.2)

| Mã | Yêu cầu | Ưu tiên | Tiêu chí chấp nhận | PRD |
|---|---|---|---|---|
| FR-HD-01 | Lập HĐ nháp cho NV đang làm (không `DaNghiViec`): loại, ngày ký dự kiến, ngày hiệu lực, ngày hết hạn, chức danh, bộ phận (mặc định từ hồ sơ NV), hình thức trả lương, **lương cơ bản, lương hiệu quả** (mức chuẩn hệ số 1.0, ≥ 0, mặc định 0 – áp dụng cả `TheoGio`, mức tháng), lương đóng BH, phụ cấp, ghi chú. Màn hình hiển thị **lương thỏa thuận = lương cơ bản + lương hiệu quả** (chỉ đọc). **Trên trang riêng**, không drawer | M | Khi lưu · Thì HĐ `Nhap`, số HĐ tự sinh theo tham số định dạng (năm = **năm tạo nháp**, đánh số lại mỗi năm, không tái sử dụng số) | §4.1–4.2 |
| FR-HD-02 | Ràng buộc thời hạn theo loại: thử việc ≤ số ngày theo trình độ chức danh (60/30/6 – `ThoiHanThuViec`, **ngày lịch**, tính cả ngày hiệu lực và ngày hết hạn); NV đã có HĐ thử việc (không `DaHuy`) cùng chức danh ⇒ chặn `DA_THU_VIEC_CHUC_DANH`; XĐTH > 0 và ≤ `HD_XDTH_THOI_HAN_TOI_DA_THANG` (36); KXĐTH không có ngày hết hạn; thời vụ bắt buộc ngày hết hạn | M | Cho chức danh trình độ trung cấp · Khi HĐ thử việc 45 ngày · Thì lỗi `THU_VIEC_VUOT_THOI_HAN` | §4.1, §1.4 |
| FR-HD-03 | Lương: thử việc – **lương thỏa thuận** (cơ bản + hiệu quả) ≥ `HD_TY_LE_LUONG_THU_VIEC` (85%) × lương thỏa thuận chính thức dự kiến; lương đóng BH ≥ lương tối thiểu vùng tại ngày hiệu lực (theo `TheoThang`; `TheoGio` so theo mức giờ) – **chặn**; lương đóng BH > lương cơ bản + phụ cấp tính BH – **cảnh báo** `LUONG_DONG_BH_VUOT_LUONG_CO_BAN` (W6002, trả trong `canhBao`, vẫn lưu). Lương đóng BH **không** gồm lương hiệu quả | M | Cho vùng I tối thiểu 4.960.000 · Khi lương đóng BH 4.500.000 · Thì lỗi `LUONG_DONG_BH_DUOI_TOI_THIEU_VUNG` | §4.2 |
| FR-HD-04 | Không chồng thời gian: khoảng [hiệu lực, hết hạn] của HĐ mới không giao HĐ `HieuLuc`/`DaKy` khác của NV, **trừ** HĐ kế tiếp có hiệu lực từ ngày sau ngày hết hạn HĐ hiện hành hoặc HĐ thay thế (`HopDongTruocId` = **chính HĐ bị chồng** – không cần cờ riêng; HĐ cũ sẽ chấm dứt khi HĐ mới hiệu lực). Có `HopDongTruocId` ⇒ `NguonTao = TaiKy` | M | Khi lập HĐ hiệu lực 01/06 trong khi HĐ cũ hết 30/06 không chọn "thay thế" · Thì lỗi `HOP_DONG_CHONG_THOI_GIAN` | §4.4 |
| FR-HD-05 | Sửa / xóa HĐ chỉ khi `Nhap` hoặc bị trả lại (`Nhap` có lý do trả lại); xóa = xóa mềm, hỏi xác nhận bằng dialog (thành công N6021). Xóa (nháp) và hủy (FR-HD-09, có lý do) là hai thao tác riêng | M | Cho HĐ `ChoKy` · Khi sửa · Thì lỗi `HOP_DONG_KHONG_THE_SUA` | – |
| FR-HD-06 | **Trình duyệt**: HR gửi HĐ `Nhap` → `ChoDuyet`; kiểm tra lại toàn bộ BR; ghi lịch sử xử lý | M | Khi trình · Thì GM thấy HĐ ở khối "Chờ duyệt" Dashboard | §4.5 |
| FR-HD-07 | **GM duyệt** → `ChoKy` (ghi người, thời điểm duyệt; không kiểm lại BR, không chặn người lập tự duyệt); **trả lại** bắt buộc lý do → `Nhap` | M | Khi trả lại không nhập lý do · Thì lỗi `THIEU_LY_DO` | §4.5 |
| FR-HD-08 | Sửa nội dung sau khi duyệt là **không được**; muốn sửa phải "Thu hồi về nháp" (HR, chỉ khi `ChoKy`, chưa xác nhận ký) – xóa người / ngày duyệt trên HĐ (lịch sử xử lý giữ nguyên); các bản in trước đó bị đánh dấu vô hiệu. *Đợt 3B chỉ đổi trạng thái; phần vô hiệu bản in triển khai ở 3C khi có `LichSuInVanBan`* | M | Khi thu hồi (từ 3C) · Thì `LichSuInVanBan` của HĐ có `ConHieuLuc = false` | §4.5 |
| FR-HD-09 | **Hủy HĐ** (`Nhap`/`ChoDuyet`/`ChoKy`/`DaKy` → `DaHuy`) có lý do; HĐ đã hiệu lực không hủy – phải chấm dứt | M | Cho HĐ `HieuLuc` · Khi hủy · Thì lỗi `CHUYEN_TRANG_THAI_KHONG_HOP_LE` | – |
| FR-HD-10 | **Nhập HĐ đã ký** (dữ liệu trước go-live / HĐ ký tay ngoài hệ thống): bỏ qua duyệt & in, **bắt buộc bản scan**, `NguonTao = NhapLieu`; vẫn áp mọi BR (trừ BR in) *(2026-12-23: **tạm hoãn** cùng bản scan)* | M → hoãn | Khi nhập không có scan · Thì lỗi `THIEU_BAN_SCAN` | – |
| FR-HD-11 | **Kích hoạt** (khi đã xác nhận ký và `NgayHieuLuc ≤ hôm nay`, hoặc job sáng): một giao dịch – HĐ → `HieuLuc`; HĐ thay thế (nếu có) → `ChamDut` ngày trước ngày hiệu lực; cập nhật NV (chức danh, bộ phận nếu khác – ghi lịch sử công tác; `ThuViec → ChinhThuc` khi HĐ không phải thử việc); sinh biến động BHXH | M | Cho HĐ XĐTH ký cho NV thử việc · Khi kích hoạt · Thì NV `ChinhThuc`, HĐ thử việc `ChamDut` (lý do: chuyển chính thức) | §4.4 |
| FR-HD-12 | Đảm bảo **một HĐ hiệu lực / NV** (unique index đã có) – vi phạm trả `HOP_DONG_HIEU_LUC_DA_TON_TAI` | M | Khi hai lệnh kích hoạt đồng thời · Thì chỉ một thành công | §4.4 |
| FR-HD-13 | **Tái ký / gia hạn**: tạo HĐ mới từ HĐ hiện hành (sao chép lương, phụ cấp hiện áp dụng gồm phụ lục), `HopDongTruocId` = HĐ cũ, hiệu lực = ngày sau ngày hết hạn | M | Khi bấm "Tái ký" trên HĐ hết 31/12 · Thì form mở sẵn hiệu lực 01/01 | §4.4 |
| FR-HD-14 | **Đếm XĐTH liên tiếp** theo chuỗi `HopDongTruocId`; đạt `HD_XDTH_SO_LAN_TOI_DA` (2) ⇒ loại XĐTH bị **chặn**, gợi ý KXĐTH | M | Cho NV đã có 2 HĐ XĐTH liên tiếp · Khi tạo HĐ XĐTH thứ 3 · Thì lỗi `VUOT_SO_LAN_HD_XAC_DINH_THOI_HAN`, UI đã chọn sẵn KXĐTH | §4.4, BLLĐ Đ.20 |
| FR-HD-15 | **Chấm dứt HĐ** `HieuLuc` (trang riêng, có dialog xác nhận cuối): ngày chấm dứt, lý do (danh mục: hết hạn không tái ký, NLĐ đơn phương, NSDLĐ đơn phương, thỏa thuận, nghỉ hưu, khác); nếu chấm dứt vì nghỉ việc phải đi qua **QĐ thôi việc** (M2) – màn hình HĐ chỉ chấm dứt khi đã có QĐ hoặc lý do không làm NV nghỉ việc (chuyển HĐ) *(2026-12-23, chốt 3D: Chấm dứt trực tiếp chỉ cho lý do `ChuyenChinhThuc`, `Khac`; `HetHanKhongTaiKy`, `NldDonPhuong`, `NsdldDonPhuong`, `NghiHuu`, `KyLuatSaThai`, `ThoaThuan` ⇒ `CAN_QUYET_DINH_THOI_VIEC`; `ThayThe` chỉ hệ thống dùng. Phụ lục chưa hiệu lực của HĐ bị hủy theo)* | M | Khi chấm dứt HĐ có lý do "NLĐ nghỉ việc" chưa có QĐ · Thì lỗi `CAN_QUYET_DINH_THOI_VIEC` | §4.4, §3.6 |
| FR-HD-16 | Danh sách HĐ: lọc trạng thái (tab), loại, bộ phận, sắp hết hạn; tìm theo số HĐ / tên / mã NV không dấu; phân trang cursor; phạm vi theo `HOP_DONG.XEM` (bộ phận **hiện tại** của NV; TBP không thấy HĐ `Nhap` / `ChoDuyet`); cột lương ẩn với người không có `HOP_DONG.XEM_LUONG` | M | Cho TBP F&B · Khi xem · Thì chỉ thấy HĐ NV F&B, không có cột lương | §8 |
| FR-HD-17 | **Drawer tóm tắt** HĐ (bấm dòng): số HĐ, NV, loại, thời hạn, trạng thái, lương hiện áp dụng, phụ lục gần nhất, nút "Mở chi tiết" – **không chứa form**. Dùng chung query `chiTietHopDong` (fragment nhỏ), không có query tóm tắt riêng; phụ lục gần nhất hiển thị từ 3D | M | Khi bấm dòng · Thì drawer mở, không có ô nhập | §8 (UI) |
| FR-HD-18 | Chi tiết HĐ: thông tin, **dòng thời gian lương & phụ cấp** (HĐ + phụ lục), phụ lục, lịch sử in, lịch sử xử lý, bản scan *(bản scan tạm hoãn 2026-12-23)*; hành động theo `hanhDongDuocPhep` | M | Khi HĐ `ChoKy` · Thì có "In trình ký", "Xác nhận đã ký", "Thu hồi về nháp", "Hủy" | – |

### 3.3 Mẫu văn bản & in trình ký (3.3)

| Mã | Yêu cầu | Ưu tiên | Tiêu chí chấp nhận | PRD |
|---|---|---|---|---|
| FR-MAU-01 | **Tải lên mẫu .docx**: tên, loại văn bản (`HopDong` theo `LoaiHopDong` cụ thể hoặc mọi loại; `PhuLuc`; về sau `QuyetDinh`), ghi chú; ≤ `TEP_DUNG_LUONG_MB`; chỉ `.docx` | M | Khi tải `.doc` · Thì lỗi `MAU_KHONG_PHAI_DOCX` | §4.5 |
| FR-MAU-02 | **Kiểm tra mẫu khi tải**: đọc được OpenXML; liệt kê trường trộn tìm thấy, **trường không nhận diện** (cảnh báo, không chặn), vòng lặp không đóng (chặn) | M | Cho mẫu có `{{#PhuCap}}` thiếu `{{/PhuCap}}` · Khi tải · Thì lỗi `MAU_VONG_LAP_KHONG_HOP_LE`; cho `{{TenNV}}` sai tên · Thì cảnh báo W6003 liệt kê `TenNV` | §4.5 |
| FR-MAU-03 | **Phiên bản**: tải lại tệp cho mẫu đã có ⇒ phiên bản +1, bản cũ giữ nguyên (chỉ đọc); HĐ đã in tham chiếu đúng phiên bản | M | Khi tải v2 · Thì in lại HĐ đã in bằng v1 vẫn ra v1; in mới dùng v2 | §4.5 |
| FR-MAU-04 | **Mặc định**: mỗi (loại văn bản, loại HĐ) có tối đa một mẫu mặc định đang hoạt động; khi in tự chọn mẫu mặc định, HR đổi được | M | Khi đặt mẫu B mặc định cho XĐTH · Thì A mất mặc định | §4.5 |
| FR-MAU-05 | **Danh mục trường trộn** hiển thị theo nhóm, có mô tả, ví dụ, nút sao chép `{{…}}`; tải "mẫu khởi đầu" .docx có đủ trường *(2026-12-23, chốt 3D: Thêm nhóm trường `PL.*` cho mẫu loại phụ lục (số, ngày ký, ngày hiệu lực, lương CB / HQ / thỏa thuận / BH cũ → mới, chức danh mới, nội dung, vòng lặp `PL.PhuCap` mức cũ → mới) + mẫu khởi đầu phụ lục)* | M | Khi bấm sao chép · Thì clipboard có `{{NLD.HoTen}}` | §4.5 |
| FR-MAU-06 | **Xem trước mẫu** với một HĐ / NV mẫu đã chọn: tải .docx (và .pdf nếu có bộ chuyển) không ghi lịch sử in, có dấu "BẢN XEM TRƯỚC" *(chưa làm ở bản cơ bản 3C)* | S | Khi xem trước · Thì `LichSuInVanBan` không thêm dòng | §4.5 |
| FR-MAU-07 | Ngừng mẫu (không xóa nếu đã được in); quyền `MAU_VAN_BAN.QUAN_LY` | M | Cho mẫu đã in · Khi xóa · Thì lỗi `MAU_DA_DUOC_SU_DUNG` | – |
| FR-IN-01 | **In trình ký** HĐ / phụ lục ở trạng thái `ChoKy` (hoặc `DaKy`/`HieuLuc` = in lại bản lưu): chọn mẫu (mặc định theo loại), người ký (mặc định), định dạng .docx / .pdf; trộn dữ liệu tại thời điểm in | M | Cho HĐ `Nhap` · Khi in · Thì lỗi `HOP_DONG_CHUA_DUYET` | §4.5 |
| FR-IN-02 | Văn bản trộn có **chân trang** do hệ thống thêm: số HĐ, "Lần in n", mã tra cứu 8 ký tự | M | Khi in lần 2 · Thì chân trang "Lần in 2", mã tra cứu khác lần 1 | §4.5 |
| FR-IN-03 | **Ghi lịch sử in**: đối tượng, mẫu + phiên bản, người ký, người in, thời điểm, định dạng, mã tra cứu, SHA-256 tệp; lưu tệp đã sinh để tải lại đúng bản | M | Khi tra mã tra cứu · Thì thấy đúng HĐ & lần in | §4.5 |
| FR-IN-04 | Trường bắt buộc của mẫu thiếu dữ liệu (vd NV chưa có CCCD) ⇒ **chặn in** và liệt kê trường thiếu; trường tùy chọn để trống | M | Khi NV thiếu số CCCD · Thì lỗi `THIEU_DU_LIEU_IN` kèm `NLD.SoCCCD` | §4.5 |
| FR-IN-05 | **Xác nhận đã ký**: **ngày ký thực tế** (≤ hôm nay, ≥ ngày duyệt), chọn lần in đã ký (mặc định lần in mới nhất còn hiệu lực) ⇒ `DaKy`, nếu `NgayHieuLuc ≤ hôm nay` kích hoạt ngay. *(2026-12-23 bản cơ bản: **không tải bản scan**; ký sau ngày hiệu lực vẫn cho, kèm cảnh báo `KY_SAU_NGAY_HIEU_LUC`; không có bản in còn hiệu lực ⇒ `BAN_IN_KHONG_HOP_LE`; kích hoạt lỗi ⇒ giữ `DaKy` + mã lỗi trong `canhBao`)* | M | Khi xác nhận mà HĐ chưa in lần nào · Thì lỗi `BAN_IN_KHONG_HOP_LE` | §4.5 |
| FR-IN-06 | Thay bản scan sau khi xác nhận (ghi lịch sử, giữ bản cũ) *(tạm hoãn 2026-12-23)* | S → hoãn | Khi thay · Thì lịch sử có 2 bản | – |

### 3.4 Phụ lục, lương áp dụng, tích hợp (3.4)

| Mã | Yêu cầu | Ưu tiên | Tiêu chí chấp nhận | PRD |
|---|---|---|---|---|
| FR-PL-01 | Lập phụ lục cho HĐ `HieuLuc` (hoặc `DaKy`): ngày hiệu lực **trong thời hạn HĐ**, thay đổi lương cơ bản / lương hiệu quả / lương đóng BH / chức danh / phụ cấp (thêm, đổi mức, bỏ = mức 0), nội dung khác; ít nhất một thay đổi. **Trang riêng** *(2026-12-23, chốt 3D: Không lập cho HĐ thử việc (`PHU_LUC_KHONG_AP_DUNG_THU_VIEC`); HĐ `DaKy` ⇒ ngày hiệu lực phụ lục sau ngày hiệu lực HĐ; phụ lục **lập tay không đổi chức danh**; phụ cấp tiền hoặc % như HĐ; ngày hiệu lực quá khứ được phép (ký bù, cảnh báo W6010 khi ký); nhiều phụ lục song song được nếu khác ngày hiệu lực)* | M | Khi ngày hiệu lực sau ngày hết hạn HĐ · Thì lỗi `PHU_LUC_NGOAI_THOI_HAN_HD` | §4.3 |
| FR-PL-02 | Số phụ lục tự sinh theo HĐ (`<SoHĐ>/PL-nn`) | M | Phụ lục thứ 2 của HĐ-2026-00012 · Thì `HD-2026-00012/PL-02` | – |
| FR-PL-03 | Phụ lục dùng chung vòng đời HĐ: `Nhap → ChoDuyet → ChoKy → DaKy → HieuLuc`, trả lại, hủy; in trình ký bằng mẫu loại `PhuLuc`; xác nhận đã ký (bản scan tạm hoãn 2026-12-23) *(2026-12-23, chốt 3D: Phụ lục sinh từ QĐ không sửa / thu hồi được (muốn đổi thì hủy QĐ đã ký và lập lại); hủy / chấm dứt HĐ cha ⇒ phụ lục `Nhap…DaKy` → `DaHuy`; kích hoạt cần HĐ cha `HieuLuc`)* | M | Như FR-HD-06…09, FR-IN-* | §4.3 |
| FR-PL-04 | Phụ lục **sinh từ QĐ** (`ThayDoiLuong`, `BoNhiem`, `MienNhiem`, `DieuChuyen` có đổi chức danh/lương) khi QĐ được áp dụng: tạo ở `ChoKy` (bỏ duyệt), liên kết `QuyetDinhId`, ngày hiệu lực = ngày hiệu lực QĐ *(2026-12-23, chốt 3D: Sinh khi **QĐ được ký** (`DaKy`), không phải khi áp dụng; điều kiện: có lương mới, phụ cấp mới (kể cả về 0) hoặc chức danh mới; QĐ đã ký bị hủy ⇒ phụ lục chưa hiệu lực `DaHuy`)* | M | Khi QĐ thay đổi lương được áp dụng · Thì có phụ lục `ChoKy`, `NguonTao = QuyetDinh` | §4.3, §3.6 |
| FR-PL-05 | Phụ lục chỉ ảnh hưởng lương áp dụng khi **đã hiệu lực**; phụ lục `DaKy` có ngày hiệu lực tương lai do job kích hoạt | M | Cho phụ lục ký 10/12 hiệu lực 01/01 · Thì lương áp dụng 31/12 vẫn là mức cũ | §4.3 |
| FR-PL-06 | Không cho hai phụ lục hiệu lực cùng ngày trên cùng HĐ | M | Khi tạo trùng ngày · Thì lỗi `PHU_LUC_TRUNG_NGAY_HIEU_LUC` | – |
| FR-PL-07 | Phụ lục làm đổi **lương đóng BH** hoặc **chức danh** ⇒ khi hiệu lực sinh biến động BHXH `DieuChinhMucDong` / `DieuChinhChucDanh` | M | Xem FR-BH-02 | §4.3, §7.5 |
| FR-PL-08 | Phụ lục đổi chức danh khi hiệu lực cập nhật chức danh NV + lịch sử công tác (nếu chưa do QĐ cập nhật) *(2026-12-23, chốt 3D: Chỉ phụ lục sinh từ QĐ mang chức danh mới; khi hiệu lực không cập nhật NV / lịch sử công tác (QĐ đã làm lúc áp dụng))* | M | Phụ lục sinh từ QĐ bổ nhiệm · Thì không ghi lịch sử công tác lần 2 | §3.6 |
| FR-LG-01 | **Lương áp dụng theo ngày** `luongApDungTheoNgay(nhanVienId, ngay)`: HĐ hiệu lực tại ngày + phụ lục hiệu lực mới nhất ≤ ngày; trả lương cơ bản, lương hiệu quả, lương thỏa thuận, lương đóng BH, hình thức trả, chức danh, danh sách phụ cấp (mức, cờ thuế/BH, cách tính) và nguồn (HĐ / phụ lục nào) *(2026-12-23, chốt 3D: Phụ cấp trả `soTien` **hoặc** `tyLe` (không quy đổi); chỉ chính NV hoặc người có `HOP_DONG.XEM_LUONG` trong phạm vi; tái ký (FR-HD-13) chép lương đang áp dụng)* | M | Cho HĐ 10tr, PL1 hiệu lực 01/03 12tr, PL2 01/07 13tr · Khi hỏi 15/06 · Thì 12tr, nguồn PL1 | §4.3 |
| FR-LG-02 | **Lương áp dụng theo khoảng** (cho M5): danh sách đoạn [từ, đến] với mức không đổi trong khoảng ngày *(2026-12-23, chốt 3D: Đoạn liền kề có mức giống hệt (kể cả phụ cấp) được gộp; GraphQL giới hạn khoảng ≤ 366 ngày)* | M | Cho tháng 07 với PL hiệu lực 16/07 · Thì 2 đoạn 01–15 và 16–31 | §4.3 |
| FR-TH-01 | Mở QĐ `ThayDoiLuong` (M2 đang chặn `LOAI_QUYET_DINH_CHUA_HO_TRO`): nội dung lương mới / phụ cấp; NV phải có HĐ hiệu lực tại ngày hiệu lực QĐ *(2026-12-23, chốt 3D: Input QĐ thêm lương CB / **lương hiệu quả** / lương BH mới và phụ cấp (tiền hoặc %) cho `ThayDoiLuong`, `BoNhiem`, `MienNhiem`, `DieuChuyen` – HR nhập, không tự gợi ý theo chức vụ; không áp dụng cho NV đang thử việc; lương / phụ cấp trên QĐ chỉ hiện với `HOP_DONG.XEM_LUONG` (`anLuong`))* | M | Cho NV không có HĐ · Khi lập QĐ thay đổi lương · Thì lỗi `NHAN_VIEN_CHUA_CO_HOP_DONG` | §3.6 |
| FR-TH-02 | **Tiếp nhận ứng viên** (M2 – NK-05): sinh HĐ **nháp** theo đề nghị tuyển dụng (thử việc nếu `SoNgayThuViec > 0`, ngược lại XĐTH), lương = lương thử việc / chính thức, `NguonTao = TuyenDung`; hủy tiếp nhận bị chặn nếu HĐ đã qua `ChoKy` *(2026-12-23, chốt 3D: Ánh xạ: thử việc ⇒ CB chính thức = lương chính thức, HQ = 0, tỷ lệ = lương thử việc ÷ lương chính thức kẹp [sàn, 100]; không thử việc ⇒ XĐTH 12 tháng; lương BH = max(CB chính thức, lương tối thiểu vùng); không chạy kiểm tra chặn khi sinh (kiểm khi trình))* | M | Khi tiếp nhận · Thì NV mới có 1 HĐ `Nhap`; khi HĐ đã `DaKy` · Hủy tiếp nhận lỗi `DA_CO_HOP_DONG_KY` | §3.7 |
| FR-TH-03 | **QĐ thôi việc** được áp dụng ⇒ HĐ hiệu lực chấm dứt tại ngày nghỉ việc (đóng `TODO(M3)` trong `ApDungTheoLoai`), HĐ `Nhap…DaKy` của NV bị hủy *(2026-12-23, chốt 3D: `NgayChamDut` = ngày hiệu lực QĐ (tạm – PRD §11.2 #21); HĐ / phụ lục `DaKy` (đã ký giấy) cũng hủy, lý do "Thôi việc theo QĐ {số}"; ghi `QuyetDinhChamDutId`)* | M | Khi QĐ thôi việc ngày 15/08 áp dụng · Thì HĐ `ChamDut`, `NgayChamDut = 15/08` | §3.6 |
| FR-TH-04 | Hồ sơ NV có **tab Hợp đồng** (danh sách + hành động mở trang), cột "HĐ hiện hành" trong danh sách NV | M | Khi mở hồ sơ · Thì tab HĐ hiện đúng HĐ hiệu lực ở đầu | §3 |

> **Điều chỉnh sau triển khai 3D (2026-12-23, người dùng đã duyệt – PRD v0.10 §11.1 #25):**
>
> | Yêu cầu | Điều chỉnh |
> |---|---|
> | FR-PL-01 | Phụ cấp trong phụ lục nhận mức **≥ 0** (0 = bỏ phụ cấp); ràng buộc tỷ lệ phụ cấp nới tương ứng. |
> | FR-PL-03, FR-PL-04 | Phụ lục sinh từ QĐ (`ChoKy`) vẫn phải **in trình ký** trước khi xác nhận ký. Xác nhận duyệt phụ lục dùng **Q6019**, thu hồi dùng **Q6020**. |
> | FR-HD-15 | Ngày chấm dứt phải nằm trong thời hạn HĐ; HĐ `HieuLuc` có hành động `CHAM_DUT`; chi tiết HĐ trả `ngayChamDut`, `lyDoChamDutLoai`, `lyDoChamDut`, `quyetDinhChamDutId`. |
> | FR-TH-01 | Người thiếu `HOP_DONG.XEM_LUONG` (trong phạm vi NV) gửi lương / phụ cấp trên QĐ ⇒ `KHONG_DU_QUYEN`; sửa QĐ không gửi lương ⇒ giữ nguyên mức đã có. |
> | FR-TH-02 | Số HĐ nháp cấp trong giao dịch tiếp nhận, trùng số ⇒ tiếp nhận thất bại (không tự thử lại). Kết quả tiếp nhận có liên kết tới HĐ nháp. |
> | FR-MAU-05 | Khối lặp phụ cấp trong mẫu phụ lục tên `PhuCapPL`; danh sách mẫu văn bản hiện cả mẫu HĐ và mẫu phụ lục. |
> | FR-LG-02, FR-TH-04 | Danh sách phụ lục và dòng thời gian lương (12 tháng gần nhất) hiện trên **chi tiết HĐ**; không tạo tab "Lương & phụ lục" riêng. |

### 3.5 Cảnh báo, BHXH, cá nhân (3.5)

| Mã | Yêu cầu | Ưu tiên | Tiêu chí chấp nhận | PRD |
|---|---|---|---|---|
| FR-CB-01 | Job hằng ngày: HĐ `HieuLuc` có `NgayHetHan < hôm nay` ⇒ `HetHan` (trừ khi đã có HĐ kế tiếp `DaKy` – khi đó HĐ kế tiếp kích hoạt và HĐ cũ `HetHan`); HĐ/phụ lục `DaKy` đến ngày ⇒ kích hoạt | M | Chạy job 2 lần · Thì kết quả không đổi (idempotent) | §4.4 |
| FR-CB-02 | Dashboard `canhBaoHopDong` bổ sung loại `HopDongSapHetHan`, `HopDongQuaHan`, `ThuViecSapKetThuc` (đã khai báo enum) theo `HD_CANH_BAO_HET_HAN_NGAY` (30) | M | Cho HĐ hết hạn sau 20 ngày · Thì xuất hiện mức "Sắp hết hạn" | §4.4 |
| FR-CB-03 | TBP thấy cảnh báo của NV bộ phận; thử việc sắp kết thúc kèm hành động "Đánh giá & tạo HĐ chính thức" (HR) | M | TBP F&B · Thì không thấy cảnh báo NV Bếp | §4.4 |
| FR-CB-04 | Danh sách "HĐ sắp hết hạn" lọc theo ngưỡng ngày, xuất Excel | S | Khi lọc 60 ngày · Thì danh sách đúng | §4.4 |
| FR-BH-01 | Kích hoạt HĐ đầu tiên thuộc diện đóng BH (không phải thời vụ < 1 tháng; HĐ thử việc theo cấu hình `HD_THU_VIEC_DONG_BH`) ⇒ biến động `TangMoi` (hoặc `TangLai` nếu NV đã từng có sổ) | M | Kích hoạt HĐ XĐTH lương BH 8tr · Thì 1 biến động `ChoKeKhai`, `LuongDongMoi = 8tr`, `TuThang` = tháng hiệu lực | §4.4, §7.5 |
| FR-BH-02 | Phụ lục / HĐ kế tiếp đổi lương đóng BH ⇒ `DieuChinhMucDong` (cũ → mới); đổi chức danh ⇒ `DieuChinhChucDanh` | M | Phụ lục 8tr → 9tr · Thì biến động có `LuongDongCu = 8tr` | §7.5 |
| FR-BH-03 | Chấm dứt HĐ không có HĐ kế tiếp ⇒ `Giam` từ tháng sau ngày chấm dứt; hủy kích hoạt (không có) – biến động chỉ hủy bằng tay ở M BHXH | M | Chấm dứt 15/08 · Thì `Giam` từ 09 | §7.5 |
| FR-CN-01 | **HĐ của tôi**: NV xem HĐ & phụ lục của mình (trừ `Nhap`, `ChoDuyet`, `DaHuy`), lương áp dụng hiện tại, tải bản scan đã ký *(tạm hoãn cùng bản scan)* | M | NV A · Thì không truy cập được HĐ của B (`KHONG_DU_QUYEN`) | §8 |

> **Điều chỉnh sau phân tích 3E/3F (2026-12-23, người dùng đã duyệt Q-3E-01…17, Q-3F-01…09 – PRD v0.11 §11.1 #26; chi tiết [analyze/khai-quat-chuc-nang-dot-3e.md](analyze/khai-quat-chuc-nang-dot-3e.md)):**
>
> | Yêu cầu | Điều chỉnh |
> |---|---|
> | FR-CB-01 | Hết hạn = `NgayHetHan < hôm nay` (ngày hết hạn là ngày làm việc cuối). Job **không** đổi trạng thái NV, không sinh biến động BH, không hủy phụ lục chưa hiệu lực; thứ tự: kích hoạt HĐ → phụ lục → hết hạn |
> | FR-CB-02 | Ngưỡng HĐ đọc tham số `HD_CANH_BAO_HET_HAN_NGAY`, chứng chỉ `CHUNG_CHI_CANH_BAO_NGAY` (bỏ `Dashboard:SoNgayCanhBaoHetHan` cho HĐ – NK-M3-02). Sắp hết hạn / thử việc: HĐ hiệu lực hết hạn trong N ngày **chưa có HĐ kế tiếp** (`NHAP…DA_KY`). **Quá hạn**: HĐ hiệu lực đã qua ngày hết hạn, hoặc HĐ `HET_HAN` mới nhất của NV chưa nghỉ việc và không có HĐ hiệu lực khác. Mục cảnh báo có thêm `hopDongId`; quá hạn trước, rồi theo ngày hết hạn, tối đa 10 mục |
> | FR-CB-03 | Hành động là **"Lập HĐ"** (tái ký / chính thức) cho người có `HOP_DONG.QUAN_LY`; "đánh giá thử việc" để phân hệ sau. NV (phạm vi cá nhân) thấy cảnh báo HĐ của mình, không kèm lương |
> | FR-CB-04 | Dùng `danhSachHopDong(sapHetHanTrongNgay)` có sẵn (bỏ `hopDongSapHetHan` và `vw_HopDongSapHetHan`); thêm query `xuatDanhSachHopDong` cùng bộ lọc, **không cột lương**, tiêu đề cột theo khuôn xuất NV |
> | FR-BH-01 | `TangLai` khi NV từng có biến động `Giam` tại đơn vị, còn lại `TangMoi`. Thời vụ đóng khi `NgayHetHan ≥ NgayHieuLuc + 1 tháng − 1 ngày`. "NV đang đóng" = biến động gần nhất (khác `DaHuy`) là tăng / điều chỉnh; chưa có ⇒ `TrangThaiBaoHiem = DangDong` |
> | FR-BH-02 | Đổi cả lương BH và chức danh ⇒ **2 dòng**. HĐ kế tiếp không thuộc diện khi NV đang đóng ⇒ `Giam` từ tháng hiệu lực HĐ mới |
> | FR-BH-03 | `Giam` do nghỉ việc **chỉ** sinh khi áp dụng QĐ thôi việc (kể cả khi HĐ đã `HET_HAN` – từ tháng sau ngày hiệu lực QĐ); chấm dứt trực tiếp và job hết hạn không sinh. Ngoại lệ duy nhất: FR-BH-02 (HĐ kế tiếp không thuộc diện) |
> | FR-BH chung | Sinh trong cùng giao dịch thao tác nguồn; không trùng cùng nguồn + phương án; `TuThang` = tháng hiệu lực; không cập nhật `NhanVien.TrangThaiBaoHiem`; chưa có màn xem biến động (UAT đối chiếu bằng truy vấn) |
> | 3F | Dữ liệu mẫu bật bằng cờ `Seed:DuLieuMau` (Development / E2E); 4 mẫu .docx chuẩn nạp khi loại chưa có mẫu hoạt động; E2E Playwright trên DB riêng `HotelHR_E2E` |

### 3.6 Đề xuất tăng lương (bổ sung 2026-12-23 – chờ phân tích chi tiết)

> Đã chốt hướng (PRD §4.8); chi tiết (người nhập hệ số, khoảng giá trị, điều kiện đủ, người đề xuất / duyệt) được phân tích riêng trước đợt triển khai sau 3D – PRD §11.2 #20.

| Mã | Yêu cầu | Ưu tiên | Tiêu chí chấp nhận | PRD |
|---|---|---|---|---|
| FR-TL-01 | Ghi nhận **hệ số hiệu quả tháng** của NV (vd 0.8 / 1.0 / 1.2) – nguồn nhập TBD | S | TBD khi phân tích | §4.8 |
| FR-TL-02 | Lập **đề xuất tăng lương** (lương cơ bản / lương hiệu quả mới, ngày dự kiến, căn cứ lịch sử hệ số), duyệt theo quy trình | S | TBD khi phân tích | §4.8 |
| FR-TL-03 | Đề xuất được duyệt ⇒ sinh QĐ `ThayDoiLuong` (FR-TH-01) ⇒ phụ lục (FR-PL-04) | S | TBD khi phân tích | §4.8, §3.6 |

## 4. Quy tắc nghiệp vụ

| Mã | Quy tắc | Nguồn | Nơi kiểm |
|---|---|---|---|
| BR-31 | Thời hạn thử việc tối đa: 60 ngày (CĐ trở lên), 30 ngày (TC / kỹ thuật), 6 ngày (khác) – **ngày lịch**; chỉ thử việc **một lần** cho một công việc = không có HĐ thử việc khác (trừ `DaHuy`) **cùng chức danh** | BLLĐ 2019 Đ.25, Đ.27 | Service HĐ (dùng `ThoiHanThuViec`) |
| BR-32 | Lương thỏa thuận thử việc (cơ bản + hiệu quả) ≥ 85% lương thỏa thuận chính thức dự kiến của công việc đó | BLLĐ Đ.26 | Service HĐ; tham số `HD_TY_LE_LUONG_THU_VIEC` |
| BR-33 | HĐ XĐTH ≤ 36 tháng; chỉ ký **thêm một lần** XĐTH (tổng 2 liên tiếp); lần sau phải KXĐTH (trừ ngoại lệ luật – ghi chú, ngoài phạm vi) | BLLĐ Đ.20 | Service HĐ |
| BR-34 | Mỗi NV tối đa **một** HĐ `HieuLuc` | PRD §4.4 | Unique index + service |
| BR-35 | Thời hạn các HĐ của một NV không giao nhau (ngoại trừ HĐ thay thế đã khai báo) | PRD §4.4 | Service HĐ |
| BR-36 | Lương đóng BH ≥ lương tối thiểu vùng tại ngày hiệu lực (theo vùng của đơn vị); lương đóng BH dựa trên lương cơ bản (+ phụ cấp tính BH), không gồm lương hiệu quả | NĐ lương tối thiểu hiện hành | Service + bảng `LuongToiThieuVung` |
| BR-37 | Phụ lục chỉ trong thời hạn HĐ; không đổi loại HĐ / thời hạn bằng phụ lục (đổi loại ⇒ HĐ mới) | BLLĐ Đ.22 | Service phụ lục |
| BR-38 | Sau khi GM duyệt, nội dung HĐ bất biến; mọi thay đổi phải thu hồi về nháp và duyệt lại | Kiểm soát nội bộ | Service HĐ |
| BR-39 | HĐ chỉ `HieuLuc` khi đã **được xác nhận đã ký** (lần in + ngày ký thực tế) **và** đến ngày hiệu lực *(2026-12-23: bỏ điều kiện bản scan – tạm hoãn)* | D2, D3 | Service + job |
| BR-40 | Mẫu đã được dùng in không sửa / xóa được – chỉ tạo phiên bản mới hoặc ngừng | D6 | Service mẫu |
| BR-41 | Người ký đại diện phải còn hiệu lực tại ngày ký dự kiến; đúng một người mặc định | D8 | Service người ký |
| BR-42 | HĐ trạng thái `HieuLuc` / `HetHan` / `ChamDut` không xóa, không hủy | Lưu trữ hồ sơ | Máy trạng thái |
| BR-43 | Nghỉ việc chỉ qua QĐ thôi việc; chấm dứt HĐ do nghỉ việc đi theo QĐ | PRD §3.6 | Service HĐ / QĐ |
| BR-45 | **Lương thỏa thuận = lương cơ bản + lương hiệu quả**; lương hiệu quả trong HĐ / phụ lục là mức chuẩn ứng với hệ số 1.0, tiền thực nhận = mức chuẩn × hệ số hiệu quả tháng (M5) | PRD §4.2, §4.8 | Service HĐ; M5 |
| BR-44 | Lương cơ bản, lương hiệu quả, phụ cấp, lương đóng BH chỉ hiển thị với quyền mới `HOP_DONG.XEM_LUONG` (hoặc chính NV xem HĐ của mình) | PRD §8 | Resolver GraphQL (trả `null` + cờ `anLuong`) |

## 5. Từ điển dữ liệu form

### 5.1 Form hợp đồng (trang `/hop-dong/tao`, `/hop-dong/:id/sua`)

| Trường | Kiểu | Bắt buộc | Mặc định / ràng buộc |
|---|---|---|---|
| Nhân viên | chọn (tìm) | ✔ | Cố định nếu mở từ hồ sơ NV; NV không `DaNghiViec` |
| Loại HĐ | chọn | ✔ | Gợi ý theo lịch sử (BR-33); khóa XĐTH khi vượt số lần |
| HĐ thay thế / kế tiếp | chọn HĐ của NV | ✖ | Tự điền khi "Tái ký" |
| Ngày ký dự kiến | ngày | ✔ | ≤ ngày hiệu lực |
| Ngày hiệu lực | ngày | ✔ | – |
| Ngày hết hạn | ngày | Theo loại | Gợi ý theo loại (thử việc: + số ngày tối đa – 1; XĐTH: +12 tháng – 1) |
| Bộ phận, chức danh | chọn | ✔ | Từ hồ sơ NV |
| Hình thức trả lương | chọn | ✔ | Theo tháng |
| Lương cơ bản | tiền | ✔ | > 0 |
| Lương hiệu quả | tiền | ✔ | ≥ 0, mặc định 0; mức chuẩn hệ số 1.0 |
| Lương thỏa thuận | tiền (chỉ đọc) | – | = lương cơ bản + lương hiệu quả |
| Lương chính thức dự kiến | tiền | Thử việc | **Lương thỏa thuận** chính thức dự kiến; dùng kiểm 85% và in mẫu thử việc |
| Lương đóng BH | tiền | ✔ | ≥ tối thiểu vùng; mặc định = lương cơ bản; > lương CB + phụ cấp tính BH ⇒ cảnh báo W6002 |
| Phụ cấp | danh sách (loại, mức) | ✖ | Không trùng loại |
| Địa điểm làm việc, thời giờ làm việc | văn bản ngắn | ✖ | Mặc định từ thông tin đơn vị / tham số – dùng cho mẫu |
| Ghi chú | văn bản | ✖ | ≤ 1000 ký tự |

### 5.2 Form phụ lục (trang `/hop-dong/:id/phu-luc/tao`)
HĐ (cố định), ngày ký dự kiến, ngày hiệu lực (trong thời hạn HĐ), lương cơ bản mới, lương hiệu quả mới, lương đóng BH mới, chức danh mới, phụ cấp thay đổi (loại, mức mới; 0 = bỏ), nội dung khác (văn bản, in vào mẫu `{{PL.NoiDung}}`). Mỗi trường "mới" hiển thị **giá trị đang áp dụng** bên cạnh để so sánh.

### 5.3 Mẫu văn bản
Tên (≤ 200), loại văn bản (`HopDong`/`PhuLuc`), loại HĐ áp dụng (tùy chọn – trống = mọi loại), tệp .docx, mặc định (bool), ghi chú.

### 5.4 Người ký đại diện
Họ tên, chức vụ, NV liên kết (tùy chọn), là người đại diện theo pháp luật (bool), số giấy ủy quyền + ngày (bắt buộc nếu không phải đại diện pháp luật), hiệu lực từ / đến, mặc định.

### 5.5 Thông tin đơn vị
Tên pháp nhân, tên viết tắt, MST, địa chỉ, điện thoại, email, số tài khoản + ngân hàng, vùng lương tối thiểu (I–IV), địa điểm làm việc mặc định, thời giờ làm việc mặc định.

## 6. Yêu cầu phi chức năng

| Mã | Yêu cầu |
|---|---|
| NFR-31 | In một HĐ (.docx) < 3 s; có PDF < 8 s (p95, máy chủ chuẩn) |
| NFR-32 | Tệp mẫu, tệp đã in, bản scan lưu ngoài CSDL *(bản scan: tạm hoãn)* (cùng cơ chế lưu trữ tệp M2), tải **chỉ qua endpoint kiểm quyền**; không lộ đường dẫn |
| NFR-33 | Mọi chuyển trạng thái HĐ / phụ lục ghi `LichSuXuLyHopDong` (người, thời điểm, từ → đến, ý kiến) và audit log |
| NFR-34 | Trộn mẫu chạy trong tiến trình với giới hạn kích thước (≤ `TEP_DUNG_LUONG_MB`) và thời gian (timeout 20 s); chặn macro (`.docm` không nhận), không thực thi nội dung nhúng |
| NFR-35 | Số tiền bằng chữ tiếng Việt chuẩn ("Mười hai triệu năm trăm nghìn đồng"); ngày dạng "ngày 05 tháng 01 năm 2027" |
| NFR-36 | Đồng thời: chuyển trạng thái dùng `RowVersion` (`DU_LIEU_DA_THAY_DOI`) |
| NFR-37 | UI: form thêm/sửa là trang riêng có cảnh báo rời trang khi có thay đổi chưa lưu; drawer chỉ hiển thị tóm tắt (D11) |
| NFR-38 | i18n vi/en/fr cho toàn bộ nhãn & mã thông báo 6xxx; nội dung văn bản in do mẫu quyết định (tiếng Việt) |
