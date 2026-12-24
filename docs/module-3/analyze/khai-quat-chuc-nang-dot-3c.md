# Khái quát chức năng – Đợt 3C: Mẫu văn bản, in trình ký, xác nhận đã ký, kích hoạt

| Thuộc tính | Giá trị |
|---|---|
| Module | 3 – Hợp đồng lao động |
| Đợt | 3C (B3C.0–B3C.3, F3C.1–F3C.3, D3C.1) + B3B.4 `nhapHopDongDaKy` (dời từ 3B) |
| Mã tài liệu | M3-3C-KQ |
| Phiên bản / ngày | v0.1 – 2026-12-23 |
| Trạng thái | **Draft** – chờ người dùng review (cổng G1–G4 cho 3C) |
| Người lập | Claude Code |
| Phạm vi khảo sát | Nhánh `develop`, working tree 2026-12-23 (sau 3B + điều chỉnh AN-M3-3B-04, migration `BoSungNhomLaoDongVaDonViPhuCap` đã áp DB dev) |
| Liên quan | 01 §3.3, FR-HD-10…12, BR-39…41, NFR-31…35 · 02 §2, §4–§6, §9, §13 · 03 §3.1, §3.5, §7–§8 · 04 §1, §2, §3, §5–§7, §9 · 05 §3.4–§3.7, §6 · 06 §1 (3C) · 07 §2.3, E2E-33/34 |

Tài liệu chi tiết: [mau-van-ban-api-analysis.md](mau-van-ban-api-analysis.md) · [in-trinh-ky-api-analysis.md](in-trinh-ky-api-analysis.md) · [xac-nhan-ky-kich-hoat-api-analysis.md](xac-nhan-ky-kich-hoat-api-analysis.md).

## 1. Mục tiêu

Đưa HĐ từ `CHO_KY` (GM đã duyệt) tới `HIEU_LUC`, theo luồng đã chốt D3: **in bản trình ký từ mẫu Word → hai bên ký giấy → HR tải bản scan và xác nhận → HĐ hiệu lực** (ngay, hoặc job sáng ngày hiệu lực). Sau 3C, lần đầu tiên hệ thống có HĐ `HIEU_LUC` tạo qua giao diện; "HĐ của tôi", `hopDongHienHanh`, tab "Hiệu lực" có dữ liệu thật.

> Trả lời câu hỏi "GM không thấy nút ký": **không có thao tác ký trên hệ thống**. GM ký tay trên bản in; người ký đại diện (cấu hình 3A) chỉ là dữ liệu in lên văn bản (D3, D8; 01 §1 "Người ký đại diện – không phải tài khoản"). Mọi thao tác 3C do HR thực hiện. Muốn ký điện tử là thay đổi nghiệp vụ – xem Q-3C-01.

## 2. Phạm vi

| Trong 3C | Ngoài 3C (đợt) |
|---|---|
| Quản lý mẫu .docx: tải lên, kiểm tra trường trộn, phiên bản, mặc định, ngừng / xóa, mẫu khởi đầu, danh mục trường | In / ký phụ lục (`inTrinhKyPhuLuc`, `xacNhanDaKyPhuLuc`…) – 3D (bảng `LichSuInVanBan` vẫn có cột `PhuLucHopDongId` từ 3C) |
| Trộn văn bản (OpenXML): trường, định dạng `:chu`/`:ngay-dai`/`:hoa`/`:so`, lặp, điều kiện, chân trang, watermark xem trước | Biến động BHXH khi kích hoạt (FR-BH-*) – 3E theo 06 ("kích hoạt cơ bản, chưa BHXH") |
| In trình ký HĐ (`thongTinIn`, `inTrinhKyHopDong`), lịch sử in, mã tra cứu, tải lại bản đã in, `traCuuBanIn` | Chấm dứt HĐ thủ công `chamDutHopDong`, QĐ thôi việc chấm dứt HĐ – 3D |
| Xuất PDF qua LibreOffice headless khi có cấu hình (D5) – không có ⇒ chỉ .docx + W6006 | Bước "hết hạn" của job hằng ngày, cảnh báo sắp hết hạn – 3E |
| Xác nhận đã ký (scan + ngày ký thực tế + lần in), thay bản scan, kích hoạt thủ công | Mẫu quyết định (`LoaiVanBan.QuyetDinh`) – sau M3 |
| Kích hoạt (FR-HD-11 phần HĐ/NV): HĐ cũ chấm dứt / thay thế, cập nhật chức danh, bộ phận, nhóm lao động + lịch sử công tác, `ThuViec → ChinhThuc` | Ký điện tử / chữ ký số (không có trong PRD) |
| Job kích hoạt HĐ `DA_KY` đến ngày (bước 2 của `HopDongHangNgayJob`) – **đề xuất** đưa vào 3C (Q-3C-06) | |
| Vô hiệu bản in khi thu hồi / hủy (hoàn tất Q7 của 3B) | |
| `nhapHopDongDaKy` (FR-HD-10, B3B.4) | |
| Tab "Bản in" trên chi tiết HĐ; nút tải bản đã ký ở "HĐ của tôi" | |

## 3. Tác nhân & quyền (*Đã xác minh* `DanhSachQuyen.cs`, `VaiTroMacDinh.cs`)

| Tác nhân | Quyền | Việc trong 3C |
|---|---|---|
| HR | `HOP_DONG.QUAN_LY` (T), `MAU_VAN_BAN.QUAN_LY` (T), `HOP_DONG.XEM_LUONG` (T) | Quản lý mẫu, in trình ký, xác nhận ký, thay scan, kích hoạt, nhập HĐ đã ký |
| Admin | `MAU_VAN_BAN.QUAN_LY` (T) | Quản lý mẫu, người ký (không in HĐ – không có `HOP_DONG.QUAN_LY`) |
| GM | `HOP_DONG.DUYET`, `HOP_DONG.XEM` (T) | **Không thao tác** – ký giấy; xem tab "Bản in" |
| Nhân viên | `HOP_DONG.XEM` (C), `HOP_DONG.XEM_LUONG` (C) | Tải bản scan HĐ của mình (từ `DA_KY`) |
| TBP | `HOP_DONG.XEM` (B) – **không** có `XEM_LUONG` | Không tải được bản scan / bản in (chứa lương) – Q-3C-04 |
| Hệ thống (job) | – | Kích hoạt HĐ `DA_KY` đến ngày |

## 4. Luồng nghiệp vụ

```mermaid
flowchart TD
    A([HĐ CHO_KY<br/>GM đã duyệt]) --> B[HR mở trang In trình ký<br/>thongTinIn: mẫu mặc định, người ký mặc định,<br/>trường thiếu dữ liệu]
    B --> C{Đủ dữ liệu<br/>bắt buộc?}
    C -- không --> C1[Bổ sung hồ sơ NV / thông tin đơn vị] --> B
    C -- có --> D[inTrinhKyHopDong<br/>trộn mẫu, chân trang, mã tra cứu,<br/>LichSuInVanBan lần n]
    D --> E[Tải .docx / .pdf → in giấy]
    E --> F[[Người ký đại diện + NLĐ ký tay]]
    F --> G[HR: xacNhanDaKyHopDong<br/>scan + ngày ký thực tế + lần in]
    G --> H{NgayHieuLuc ≤ hôm nay?}
    H -- có --> I[KichHoat trong cùng giao dịch → HIEU_LUC]
    H -- không --> J[DA_KY] --> K[Job sáng ngày hiệu lực<br/>hoặc HR kichHoatHopDong] --> I
    I --> L[HĐ cũ CHAM_DUT · NV: chức danh / bộ phận / nhóm,<br/>ThuViec → ChinhThuc · lịch sử công tác]
    A -. thu hồi / hủy .-> M[Mọi bản in ConHieuLuc = false]
    N([Dữ liệu trước go-live]) --> O[nhapHopDongDaKy<br/>bắt buộc scan → HIEU_LUC / DA_KY]
```

## 5. Chức năng → yêu cầu → API → màn hình

| Chức năng | FR / BR | API (Planned) | Màn hình (05) |
|---|---|---|---|
| Danh sách / chi tiết mẫu, danh mục trường | FR-MAU-04, 05 | `danhSachMauVanBan`, `chiTietMauVanBan`, `truongTronMauVanBan` | 3.7 |
| Tải mẫu mới / phiên bản mới | FR-MAU-01…03, BR-40 | `taiLenMauVanBan`, `taiLenPhienBanMauVanBan` | 3.7 (trang) |
| Sửa / mặc định / ngừng / xóa mẫu | FR-MAU-04, 07 | `capNhatMauVanBan`, `datMauVanBanMacDinh`, `doiTrangThaiMauVanBan`, `xoaMauVanBan` | 3.7 |
| Xem trước, tải mẫu / mẫu khởi đầu | FR-MAU-05, 06 | `xemTruocMauVanBan`, `GET /tep/mau-van-ban/{id}`, mẫu khởi đầu | 3.7 |
| Chuẩn bị in | FR-IN-01, 04 | `thongTinIn` | 3.5 |
| In trình ký, chân trang, lịch sử in | FR-IN-01…04 | `inTrinhKyHopDong`, `HopDong.lichSuIn`, `GET /tep/van-ban-in/{id}` | 3.5, 3.4 tab "Bản in" |
| Tra mã ở chân trang | FR-IN-03 | `traCuuBanIn` | (ô tìm kiếm danh sách HĐ – đề xuất) |
| Xác nhận đã ký, thay scan | FR-IN-05, 06, BR-39 | `xacNhanDaKyHopDong`, `thayBanScanHopDong`, `HopDong.banScan` | 3.6 |
| Kích hoạt | FR-HD-11, 12, D2 | `kichHoatHopDong`, job | 3.4 (dialog) |
| Nhập HĐ đã ký | FR-HD-10 | `nhapHopDongDaKy` | trang lập HĐ – chế độ "nhập HĐ đã ký" |
| Vô hiệu bản in | 02 §2 `ThuHoi`, `Huy` | sửa `thuHoiHopDong`, `huyHopDong` (đã có) | – |

## 6. Phụ thuộc & hiện trạng (*Đã xác minh*)

| Thành phần | Hiện trạng |
|---|---|
| Enum `LoaiVanBan`, `DinhDangIn`, `LoaiTaiLieu.HopDongDaKy 7 / PhuLucDaKy 8` | Có (3A) |
| Máy trạng thái `InTrinhKy`, `XacNhanDaKy`, `KichHoat` | Có (`Domain/Common/MayTrangThaiHopDong.cs`); `HanhDongDuocPhep` hiện **lọc bỏ** vì chưa có API |
| `NguoiKyDaiDien` + `KiemTraConHieuLucAsync` | Có (3A); DB dev có 1 người ký mặc định (thêm 2026-12-23) |
| Lưu tệp `ILuuTruTep`, endpoint `/tep/{loai}/{id}` + `INguonTep`, kho tải một lần `KhoTepXuat`, `IKiemTraTepService` | Có (M1/M2) – dùng lại |
| Job nền mẫu `ApDungQuyetDinhJob` (giờ + múi giờ cấu hình) | Có – khuôn cho job HĐ |
| Thư viện OpenXML (`DocumentFormat.OpenXml`) | **Chưa có** trong csproj – cần thêm package (Q-3C-02) |
| LibreOffice trên máy dev | **Không có** (`soffice` không tìm thấy) ⇒ PDF tắt mặc định |
| Hàm số tiền bằng chữ | **Chưa có** – viết mới `SoTienBangChu` (Domain/Common) |
| `MauVanBan`, `MauVanBanPhienBan`, `LichSuInVanBan`, cột in/scan trên `HopDong` | **Chưa có** – migration `ThemMauVanBanVaInTrinhKy` |
| `ThongTinDonVi` DB dev | Dòng seed **rỗng** (`TenPhapNhan` = '') ⇒ in sẽ bị chặn `THIEU_DU_LIEU_IN` cho tới khi nhập |
| HĐ mẫu DB dev | `HD-2026-00001` (Id 1) ở `CHO_KY` – dùng thử in ngay sau khi triển khai |

## 7. Thay đổi CSDL dự kiến (migration `ThemMauVanBanVaInTrinhKy`)

| Đối tượng | Thay đổi | Nguồn |
|---|---|---|
| `MauVanBan` (mới) | Ten, LoaiVanBan, LoaiHopDong?, LaMacDinh, DangHoatDong, PhienBanHienTai, GhiChu; unique lọc mặc định | 03 §3.5 |
| `MauVanBanPhienBan` (mới) | MauVanBanId, PhienBan, TenFile, DuongDan, KichThuoc, BamSha256, DanhSachTruong (JSON), GhiChuThayDoi; unique (Mau, PhienBan) | 03 §3.5 |
| `LichSuInVanBan` (mới) | HopDongId?/PhuLucHopDongId? (CK đúng một), MauVanBanPhienBanId, NguoiKyDaiDienId, LanIn, MaTraCuu char(8) unique, DinhDang, TenFile, DuongDan, BamSha256, DuLieuTron (JSON), ConHieuLuc | 03 §3.5 |
| `HopDong` (cột mới) | `NguoiKyDaiDienId`, `LichSuInDaKyId`, `BanScanTaiLieuId`, `NgayXacNhanKy` (+ FK) | 03 §3.1 |
| `CK_HopDong_Scan` | `TrangThai NOT IN (2,3,4,7) OR BanScanTaiLieuId IS NOT NULL` | 03 §3.1 – **rủi ro dữ liệu**: HĐ `HIEU_LUC` cũ không scan (DB dev: 0 HĐ hiệu lực ⇒ an toàn; Q-3C-09) |
| Tham số mới (đề xuất) | `IN_DINH_DANG_SCAN` = `pdf,jpg,jpeg,png` (FR-IN-05) hoặc hằng code | Q-3C-05 |
| Cấu hình `appsettings` | `InVanBan:BoChuyenPdf` (đường dẫn soffice, rỗng = tắt), `InVanBan:ThoiGianChoGiay` (20), `HopDong:GioKichHoatTuDong` (00:30), `HopDong:MuiGio` | NFR-34, 02 §9 |

Không dùng view/SP mới: kích hoạt nhiều bảng nhưng trong một transaction service (03 §5 đã chốt).

## 8. Tiêu chí nghiệm thu (tóm tắt – chi tiết trong từng tài liệu)

1. Tải mẫu `.docx` có trường bị Word tách run vẫn nhận diện đúng; vòng lặp không đóng bị chặn; trường lạ cảnh báo W6003 (TC-MAU-01…03).
2. In HĐ `CHO_KY` ra .docx đúng dữ liệu, chân trang "số HĐ · Lần in n · mã"; in lần 2 tăng `LanIn`, mã khác; HĐ `NHAP` bị chặn E6012 (TC-IN-01, 05).
3. NV thiếu CCCD ⇒ chặn in, liệt kê `NLD.SoCCCD` (TC-IN-06).
4. Xác nhận ký: hiệu lực tương lai ⇒ `DA_KY`; hôm nay / quá khứ ⇒ `HIEU_LUC`, NV thử việc chuyển chính thức khi HĐ chính thức, HĐ thử việc cũ `CHAM_DUT` (TC-IN-07, E2E-33).
5. Thu hồi HĐ đã in ⇒ mọi bản in `conHieuLuc = false`; tải lại vẫn được (đánh dấu vô hiệu).
6. TBP không tải được bản in / bản scan; NV tải được scan HĐ của mình.
7. Không cấu hình PDF ⇒ chọn PDF vẫn nhận .docx + W6006 (TC-IN-10).
8. `dotnet test`, `npm test`, `npm run build` đạt; migration chạy 2 lần idempotent.

## 9. Rủi ro

| Rủi ro | Mức | Giảm thiểu |
|---|---|---|
| Trộn OpenXML phức tạp (run tách, bảng lặp, header/footer, textbox) | Cao | Spike B3C.0; giới hạn: body + bảng + header/footer; textbox "không hỗ trợ" (06 §5) |
| PDF phụ thuộc LibreOffice máy chủ | Trung bình | D5: luôn có .docx; PDF tắt khi không cấu hình |
| Lộ lương qua bản scan lưu trong `TaiLieu` hồ sơ NV (TBP có `NHAN_VIEN.XEM` bộ phận) | **Cao** | Nguồn tệp riêng kiểm `HOP_DONG.XEM_LUONG`; chặn thêm / xóa loại 7–8 qua API tài liệu (Q-3C-04) |
| Kích hoạt chạm nhiều bảng (HĐ cũ, NV, lịch sử công tác) | Trung bình | Một transaction; unique `UX_HopDong_MotHopDongHieuLuc` chặn đồng thời (FR-HD-12) |
| `CK_HopDong_Scan` chặn migration nếu có HĐ hiệu lực không scan | Thấp (dev) / Cao (prod) | Kiểm trước khi áp; tạo CK `WITH NOCHECK` hoặc nhập scan bù (Q-3C-09) |
| Mẫu chuẩn D3C.1 cần pháp chế rà | Trung bình | Claude soạn bản nháp 4 mẫu, HR/pháp chế duyệt khi UAT |

## 10. Câu hỏi cần chốt (tổng hợp)

| ID | Câu hỏi | Đề xuất |
|---|---|---|
| Q-3C-01 | Giữ luồng ký giấy + scan (D3), hay chuyển sang GM "ký" trên hệ thống? | **Giữ D3** (đã chốt 2026-12-21; bản giấy là bản pháp lý) |
| Q-3C-02 | Thêm package `DocumentFormat.OpenXml` (MIT, Microsoft) vào Infrastructure? | Đồng ý – D4 đã chọn OpenXML SDK |
| Q-3C-03 | Tải tệp vừa in: dùng mô hình `KhoTepXuat` (link `/tep/van-ban-in-tai/{id}` một lần, chỉ người in, 5 phút) thay cho `?ma=` trong 04 §6 (endpoint hiện không đọc query)? | Đồng ý – dùng lại cơ chế có sẵn |
| Q-3C-04 | Bản scan: lưu `TaiLieu` (hiện trong tab Tài liệu NV) nhưng tải qua nguồn riêng `hop-dong-scan` kiểm `HOP_DONG.XEM_LUONG`/chính NV; ẩn loại 7–8 khỏi API tài liệu chung, cấm thêm/xóa loại 7–8 qua `taiLenTaiLieu`/`xoaTaiLieu` | Đồng ý |
| Q-3C-05 | Định dạng scan chỉ pdf/jpg/jpeg/png (FR-IN-05) – tham số `TEP_DUOI_CHO_PHEP` hiện gồm cả docx/xlsx | Kiểm thêm danh sách cố định trong service (quy tắc định dạng, không phải tham số vận hành) |
| Q-3C-06 | Job kích hoạt `DA_KY` đến ngày: làm ở 3C (06 xếp job vào 3E) | Làm bước kích hoạt ở 3C (không có job thì HĐ ký trước ngày hiệu lực không tự hiệu lực – trái D2); bước hết hạn để 3E |
| Q-3C-07 | Xác nhận ký khi đã đến ngày hiệu lực nhưng kích hoạt lỗi (NV có HĐ hiệu lực khác không liên quan): rollback toàn bộ hay vẫn lưu `DA_KY`? | **Vẫn lưu `DA_KY`**, trả cảnh báo + HR xử lý rồi `kichHoatHopDong` (không mất thao tác xác nhận) |
| Q-3C-08 | Kích hoạt khi nhóm lao động trên HĐ khác hồ sơ NV (điều chỉnh 3B+): cập nhật NV + lịch sử công tác `ThayDoiNhomLaoDong`? | Đồng ý – cùng cách xử lý chức danh / bộ phận |
| Q-3C-09 | `CK_HopDong_Scan` với HĐ cũ không có scan ở môi trường khác dev | Dev: tạo CK bình thường; prod: rà trước khi phát hành |
| Q-3C-10 | Trường trộn trong 04 §7 lệch hồ sơ NV (`NLD.DiaChiHienTai`, `NLD.SoSoBHXH`, `NLD.TrinhDo`, `NguoiKy.QuocTich`) và thiếu trường mới 3B+ (`HD.NhomLaoDong`, lương CB/HQ chính thức, phụ cấp dạng %) | Chỉnh danh mục theo [mau-van-ban §5.10](mau-van-ban-api-analysis.md#510-điểm-cần-xác-nhận-và-đề-xuất) |
| Q-3C-11 | Soạn 4 mẫu .docx chuẩn (D3C.1) | Claude soạn bản nháp theo BLLĐ 2019 + NĐ 145/2020; HR/pháp chế duyệt |
