# PRD – Hệ thống Quản lý Nhân sự Khách sạn (Hotel HR)

> Phiên bản: 0.4 (Tuyển dụng & tiếp nhận nhân viên mới – §3.7; danh mục tỉnh thành cho nơi sinh/quê quán – §3.5) · Ngày: 2026-12-18 · Thiết kế M2 chi tiết tại [`docs/module-2/`](module-2/README.md)
> 0.3: Module 0 – đăng nhập, điều hướng & menu theo quyền, Dashboard (chi tiết tại [`docs/module-0/`](module-0/README.md))
> 0.2: bổ sung tài khoản & phân quyền động, danh mục dùng chung, quyết định nhân sự, BHXH, thuế TNCN, hồ sơ kê khai
> Stack: Vue 3 + TypeScript · ASP.NET Core + HotChocolate GraphQL · EF Core (Code-First) · SQL Server

---

## 1. Tổng quan

### 1.1 Mục tiêu
- Số hóa toàn bộ vòng đời nhân sự của một khách sạn: tuyển vào → ký hợp đồng → xếp ca → chấm công → nghỉ phép/tăng ca → tính lương → nghỉ việc.
- Giải quyết đặc thù ngành khách sạn: vận hành 24/7, ca xoay vòng, ca qua đêm, ca gãy, làm ngày lễ Tết, phí phục vụ (service charge).
- Giảm thao tác thủ công trên Excel của HR/Kế toán; tính lương tự động, có kiểm soát, có khóa sổ.

### 1.2 Phạm vi
| Trong phạm vi (MVP) | Ngoài phạm vi (giai đoạn sau) |
|---|---|
| Hồ sơ nhân viên, bộ phận, chức danh, **danh mục dùng chung** (gồm **danh mục tỉnh thành**) | Onboarding checklist, đánh giá hội nhập |
| **Tuyển dụng nội bộ**: phiếu nhu cầu tuyển dụng & phê duyệt, hồ sơ tuyển dụng (ứng viên), phỏng vấn, đề nghị tuyển dụng, **tiếp nhận ứng viên thành nhân viên** | Đăng tin lên kênh tuyển dụng bên ngoài, cổng ứng viên tự nộp hồ sơ online, thi tuyển trực tuyến, gửi thư mời tự động |
| **Tài khoản người dùng & phân quyền động** (vai trò, quyền, phạm vi dữ liệu) | Đăng nhập một lần (SSO), xác thực 2 lớp |
| **Quyết định nhân sự**: tiếp nhận, bổ nhiệm/miễn nhiệm, điều chuyển, thay đổi lương, khen thưởng/kỷ luật, thôi việc | Ký số quyết định |
| Hợp đồng lao động & phụ lục | Đánh giá KPI/hiệu suất |
| Ca làm việc, mẫu xoay vòng, phân ca | Đào tạo nội bộ (LMS) |
| Chấm công (nhập tay / **import file Excel**) | Tích hợp trực tiếp SDK máy chấm công, nhận diện khuôn mặt |
| Nghỉ phép, nghỉ bù, tăng ca, đơn từ & duyệt | App di động native |
| Tính lương, BH, thuế TNCN, phiếu lương | – |
| **BHXH**: biến động tăng/giảm/điều chỉnh, danh sách đóng hằng tháng & đối chiếu, hồ sơ hưởng chế độ ốm đau/thai sản | **Gửi điện tử trực tiếp** hồ sơ BHXH/thuế tới cơ quan nhà nước (I-VAN, eTax API) |
| **Thuế TNCN**: tờ khai khấu trừ tháng/quý, quyết toán năm, đăng ký NPT, chứng từ khấu trừ | Xuất XML đúng chuẩn HTKK/I-VAN (giai đoạn sau – nay xuất **Excel theo mẫu**) |
| **Báo cáo tình hình sử dụng lao động** 6 tháng/năm & lưu hồ sơ đã nộp | Báo cáo thống kê khác ngoài HR |
| **Một khách sạn duy nhất** (không có khái niệm chi nhánh trong dữ liệu) | Đa khách sạn / đa chi nhánh / đa pháp nhân |

### 1.3 Thuật ngữ
| Thuật ngữ | Ý nghĩa |
|---|---|
| Ca | Khung giờ làm việc định nghĩa sẵn (vd. Ca Sáng 06:00–14:00) |
| Ca gãy (split shift) | Ca chia 2 đoạn trong ngày (vd. 06:00–10:00 và 17:00–21:00), phổ biến ở F&B |
| Mẫu xoay vòng | Chuỗi ca lặp theo chu kỳ N ngày, áp cho một kíp/nhóm |
| Kíp | Nhóm nhân viên cùng chạy một mẫu xoay vòng (lệch pha nhau) |
| Nhóm lao động | **BO** (Back Office – văn phòng, 40 giờ/tuần, T2–T6) hoặc **Xoay ca** (Operation – 48 giờ/tuần, 6 ngày/tuần, ngày OFF xoay vòng) |
| Ngày công chuẩn | Số ngày làm việc thực tế theo lịch của tháng, **tính theo nhóm lao động** (xem §7.2) – dùng để tính đơn giá ngày |
| OT | Làm thêm giờ (tăng ca) |
| Nghỉ bù | Ngày nghỉ được hưởng lương, quy đổi từ giờ OT thay vì trả tiền |
| Service charge (SVC) | Phí phục vụ thu từ khách, phân bổ lại cho nhân viên theo điểm/ngày công |
| Bảng công | Tổng hợp công, giờ, OT, nghỉ của nhân viên trong kỳ |
| Kỳ lương | Từ ngày 01 đến ngày cuối cùng của tháng dương lịch |
| Phiếu nhu cầu tuyển dụng | Đề xuất tuyển người của bộ phận (vị trí, số lượng, lý do, thời hạn) – phải được duyệt mới được tuyển |
| Hồ sơ tuyển dụng | Hồ sơ của **một ứng viên** ứng tuyển vào một phiếu nhu cầu; bảng riêng, tách khỏi hồ sơ nhân viên |
| Tiếp nhận | Bước chuyển ứng viên đã nhận việc thành nhân viên: hệ thống tự tạo hồ sơ `NhanVien` từ hồ sơ tuyển dụng |
| Đơn vị hành chính cấp tỉnh | 34 tỉnh/thành hiện hành (từ 01/07/2025) – danh mục `TinhThanh` có lưu cả 29 tên cũ đã sáp nhập |

### 1.4 Căn cứ pháp lý – **áp dụng theo luật hiện hành** (đã chốt)
**Thời giờ làm việc & tăng ca** (Bộ luật Lao động 2019, NĐ 145/2020):
- Thời giờ làm việc bình thường: nhóm **BO 40 giờ/tuần** (8h × T2–T6), nhóm **Xoay ca 48 giờ/tuần** (8h × 6 ngày).
- OT ngày thường ≥ 150%, ngày nghỉ hằng tuần ≥ 200%, ngày lễ Tết/nghỉ có hưởng lương ≥ 300% (chưa kể lương ngày lễ); làm việc ban đêm (22:00–06:00) +30%; làm thêm vào ban đêm cộng thêm 20% lương giờ ngày.
- Giới hạn OT: **40 giờ/tháng, 200 giờ/năm**. Ngành khách sạn không thuộc danh mục được làm đến 300 giờ/năm → mặc định 200h; tham số vẫn cấu hình được nếu sau này đủ điều kiện.
- Người làm ca được nghỉ ít nhất 12 giờ trước khi chuyển sang ca khác; nghỉ hằng tuần tối thiểu 24 giờ liên tục.
- Phép năm 12 ngày/năm (điều kiện bình thường), +1 ngày cho mỗi 5 năm làm việc.

**Bảo hiểm bắt buộc** (Luật BHXH 2024, Luật Việc làm 2025):
- Phần NLĐ: BHXH 8% + BHYT 1.5% + BHTN 1% = **10.5%**; phần doanh nghiệp: BHXH 17.5% (hưu trí-tử tuất 14% + ốm đau-thai sản 3% + TNLĐ-BNN 0.5%) + BHYT 3% + BHTN 1% = 21.5% (không trừ lương; dùng cho danh sách đóng BH và hạch toán – §7.5).
- Công đoàn (Luật Công đoàn 2024, **cấu hình bật/tắt**): kinh phí công đoàn **2%** quỹ lương đóng BH (phần DN); đoàn phí của đoàn viên (phần NLĐ, tỷ lệ & mức trần theo điều lệ – tham số).
- Lương đóng BH tối thiểu = lương tối thiểu vùng (NĐ 293/2025, từ 01/01/2026: Vùng I 5.310.000 · II 4.730.000 · III 4.140.000 · IV 3.700.000 ₫).
- Trần BHXH/BHYT = 20 × lương cơ sở (2.530.000 ₫ từ 01/07/2026 → **50.600.000 ₫**); trần BHTN = 20 × lương tối thiểu vùng.

**Thuế TNCN** (Luật Thuế TNCN 2025, NQ 110/2025/UBTVQH15 – áp dụng từ kỳ tính thuế 2026):
- Giảm trừ gia cảnh: bản thân **15.500.000 ₫/tháng**, mỗi người phụ thuộc **6.200.000 ₫/tháng**.
- Biểu lũy tiến từng phần **5 bậc** (thu nhập tính thuế/tháng):

| Bậc | Thu nhập tính thuế/tháng | Thuế suất |
|---|---|---|
| 1 | Đến 10 triệu | 5% |
| 2 | Trên 10 – 30 triệu | 10% |
| 3 | Trên 30 – 60 triệu | 20% |
| 4 | Trên 60 – 100 triệu | 30% |
| 5 | Trên 100 triệu | 35% |

- NV **không cư trú**: thuế suất toàn phần **20%** trên thu nhập chịu thuế (không giảm trừ). HĐ < 3 tháng / không HĐ: khấu trừ **10%** khi thu nhập từ **2.000.000 ₫/lần** trở lên, trừ khi NV có cam kết 08/CK-TNCN (tham số).

**Hồ sơ, mẫu biểu kê khai** (định hướng thiết kế – §7.5–§7.7):

| Nghiệp vụ | Mẫu tham chiếu | Căn cứ |
|---|---|---|
| Tờ khai tham gia BHXH, BHYT của NLĐ | TK1-TS | QĐ 595/QĐ-BHXH & sửa đổi |
| Danh sách lao động tham gia BHXH, BHYT, BHTN (biến động tăng/giảm/điều chỉnh) | D02-LT | QĐ 595/QĐ-BHXH & sửa đổi |
| Thông báo kết quả đóng BHXH hằng tháng (cơ quan BHXH gửi – dùng để đối chiếu) | C12-TS | QĐ 595/QĐ-BHXH |
| Danh sách đề nghị hưởng chế độ ốm đau, thai sản, dưỡng sức | 01B-HSB | QĐ 166/QĐ-BHXH & sửa đổi |
| Tờ khai khấu trừ thuế TNCN (tháng/quý) | 05/KK-TNCN | TT 80/2021/TT-BTC |
| Quyết toán thuế TNCN năm + bảng kê | 05/QTT-TNCN, 05-1/BK, 05-2/BK, 05-3/BK-QTT-TNCN | TT 80/2021/TT-BTC |
| Đăng ký người phụ thuộc | 07/ĐK-NPT-TNCN | TT 80/2021/TT-BTC |
| Ủy quyền quyết toán / Cam kết thu nhập dưới ngưỡng | 08/UQ-QTT-TNCN · 08/CK-TNCN | TT 80/2021/TT-BTC |
| Báo cáo tình hình thay đổi lao động 6 tháng & năm | Mẫu 01/PLI | NĐ 145/2020/NĐ-CP |

> ⚖️ Luật BHXH 2024, Luật Việc làm 2025, Luật Thuế TNCN 2025 và các văn bản hướng dẫn có thể **đổi số hiệu/bố cục mẫu** từ 2025–2026. **HR/Kế toán phải đối chiếu phiên bản hiện hành trước go-live.** Vì vậy mẫu xuất file (cột, thứ tự, mã phương án) **cấu hình được**, không viết cứng trong code.

> ⚠️ Mọi tỷ lệ, mức trần, lương tối thiểu vùng, lương cơ sở, giảm trừ gia cảnh và biểu thuế đều lưu trong bảng cấu hình có **ngày hiệu lực**, không hard-code. Giá trị trên được dùng làm **seed mặc định**; Kế toán cần đối chiếu văn bản gốc trước khi go-live và cập nhật qua màn hình cấu hình khi luật thay đổi.

---

## 2. Vai trò, phân quyền, đăng nhập & màn hình chính

| Vai trò | Mô tả |
|---|---|
| **Admin** | Quản trị hệ thống, người dùng, cấu hình tham số |
| **HR** | Quản lý hồ sơ, hợp đồng, phép, chốt công toàn khách sạn |
| **Trưởng bộ phận (TBP)** | Xếp ca, duyệt đơn, xác nhận công **trong bộ phận mình** |
| **Kế toán lương** | Chạy, kiểm tra, duyệt bảng lương; xuất chi trả |
| **Tổng quản lý (GM)** | Xem báo cáo, phê duyệt cấp cao (bảng lương, OT vượt hạn mức) |
| **Nhân viên** | Self-service: xem ca, công, số dư phép, phiếu lương; gửi đơn |

### Ma trận quyền **mặc định** (C=tạo, R=xem, U=sửa, D=xóa, A=duyệt; *own* = của bản thân, *dept* = trong bộ phận)
Đây là cấu hình seed của **phân quyền động** (§2.4): Admin chỉnh được trên giao diện, mỗi dòng ứng với một hoặc nhiều mã quyền (`NHAN_VIEN.XEM`, `BAO_HIEM.QUAN_LY`…).

| Chức năng | Admin | HR | TBP | Kế toán | GM | Nhân viên |
|---|---|---|---|---|---|---|
| Dashboard tổng quan | R | R | R (dept) | R | R | R (own) |
| Bộ phận/Chức danh | CRUD | CRUD | R | R | R | – |
| Hồ sơ nhân viên | R | CRUD | R (dept) | R | R | R/U hạn chế (own) |
| Tuyển dụng (§3.7) | – | CRU + thẩm định phiếu, tiếp nhận | C/R (dept): lập phiếu nhu cầu, đánh giá phỏng vấn | – | R + **A** (duyệt phiếu, đề nghị lương vượt khung) | – |
| Hợp đồng | R | CRUD | R (dept) | R | R | R (own) |
| Ca & mẫu xoay vòng | CRUD | CRUD | CRUD (dept) | R | R | – |
| Lịch phân ca | R | CRUD | CRUD (dept) | R | R | R (own) |
| Chấm công | R | CRUD | RU (dept) | R | R | R (own) |
| Đơn nghỉ/OT/đổi ca | R | RA | RA (dept) | R | A (vượt hạn mức) | C/R (own) |
| Chốt bảng công | – | A | xác nhận (dept) | R | R | – |
| Bảng lương | – | R | – | CRU | A | – |
| Phiếu lương | – | R | – | R | R | R (own) |
| Cấu hình tham số | CRUD | R | – | RU (lương/thuế/BH) | R | – |
| Danh mục dùng chung (§3.5) | CRUD | CRUD | R | R | R | R |
| Tài khoản người dùng (§2.4) | CRUD | CRUD | – | – | – | – |
| Vai trò & ma trận quyền (§2.4) | CRUD | – | – | – | – | – |
| Quyết định nhân sự (§3.6) | R | CRU | R (dept) | – | R + **ký** | R (own) |
| Bảo hiểm xã hội (§7.5) | – | CRU | – | R | R | R (own) |
| Thuế TNCN (§7.6) | – | R | – | CRU | R | R (own) |

> Admin **không** xem bảng lương/BH/thuế (tách bạch quản trị hệ thống với dữ liệu thu nhập). Admin luôn giữ `TAI_KHOAN.QUAN_LY` và `VAI_TRO.QUAN_LY` – hai quyền này không gỡ được khỏi vai trò Admin để tránh tự khóa quyền quản trị.

Phân quyền thực thi ở tầng GraphQL bằng **policy theo mã quyền** (`[Authorize(Policy = "NHAN_VIEN.XEM")]`) + **lọc phạm vi dữ liệu** (toàn khách sạn / bộ phận / cá nhân) lấy từ `VaiTroQuyen.PhamVi` – xem §2.4.

### 2.1 Nhóm giao diện (3 nhóm)
Mỗi vai trò thuộc một **nhóm giao diện** (cột `VaiTro.NhomGiaoDien`; vai trò tùy biến tự chọn nhóm khi tạo). Nhóm giao diện **chỉ quyết định bố cục Dashboard / trang chủ** (§2.3). **Menu và quyền vào route** dựa trên **mã quyền + phạm vi** (§2.4, §2.5); mọi thao tác vẫn kiểm tra theo policy mã quyền ở backend.

| Nhóm (`NhomGiaoDien`) | Vai trò | Phạm vi dữ liệu mặc định trên Dashboard |
|---|---|---|
| `QUAN_TRI` – Quản trị | Admin, HR | Toàn khách sạn |
| `QUAN_LY` – Quản lý | Trưởng bộ phận, GM, Kế toán | TBP: bộ phận mình · GM, Kế toán: toàn khách sạn |
| `NHAN_VIEN` – Nhân viên | Nhân viên | Cá nhân |

- Người có nhiều vai trò lấy nhóm **cao nhất** (Quản trị > Quản lý > Nhân viên).
- Backend đọc nhóm từ bảng `VaiTro` (không ánh xạ cứng theo tên vai trò), tính `nhomGiaoDien` và trả trong thông tin người dùng (`toi`, kết quả `dangNhap`) – frontend không tự suy luận. Bảng trên là cấu hình seed của 6 vai trò hệ thống.

### 2.2 Đăng nhập & phiên làm việc
- Đăng nhập bằng **tên đăng nhập + mật khẩu** (ASP.NET Identity). Mật khẩu tối thiểu 8 ký tự, có chữ hoa, chữ thường, chữ số.
- Sai mật khẩu **5 lần** → khóa tài khoản **15 phút**; tài khoản bị vô hiệu hóa (`DangHoatDong = false`) không đăng nhập được (báo chung `DANG_NHAP_THAT_BAI`, không lộ trạng thái tài khoản).
- **Nhật ký đăng nhập**: mọi lần đăng nhập bằng mật khẩu (thành công/thất bại) ghi `NhatKyDangNhap` với lý do (`DANG_NHAP_THAT_BAI`, `TAI_KHOAN_BI_KHOA`, `TAI_KHOAN_VO_HIEU_HOA`), IP, User-Agent; thành công cập nhật `LanDangNhapCuoi`. Làm mới token không ghi nhật ký.
- **Access token** JWT hiệu lực 15 phút (claim: `sub`, `name`, `ho_ten`, `role`, **`quyen`** = `MA_QUYEN:PHAM_VI` cho từng quyền, **`nhom`** = nhóm giao diện); quyền đọc lại từ DB mỗi lần phát hành token. **Refresh token** 7 ngày, lưu dạng băm SHA-256, **xoay vòng** mỗi lần làm mới; dùng lại refresh token đã thu hồi ⇒ thu hồi toàn bộ phiên của người dùng.
- **Bắt buộc đổi mật khẩu**: tài khoản có `BatBuocDoiMatKhau = true` (mới tạo / vừa đặt lại) đăng nhập được nhưng nhận token **không mang quyền nào** (chỉ gọi được `toi`, `doiMatKhau`, `dangXuat`) và bị chuyển tới màn hình đổi mật khẩu. `doiMatKhau` kiểm tra mật khẩu cũ, chính sách mật khẩu, khác mật khẩu cũ; thành công thì tắt cờ, **thu hồi mọi refresh token** (đăng xuất thiết bị khác) và phát hành cặp token mới đủ quyền. Người dùng cũng tự đổi mật khẩu được từ menu tài khoản.
- Frontend: access token chỉ giữ trong bộ nhớ; refresh token lưu `localStorage` khi chọn *Ghi nhớ đăng nhập*, ngược lại `sessionStorage`; F5 khôi phục phiên bằng `lamMoiToken`; tự làm mới trước khi hết hạn và khi nhận `AUTH_NOT_AUTHENTICATED` (gom request đồng thời, thử lại một lần); **làm mới tuần tự giữa các tab** (Web Locks) để không kích hoạt cơ chế phát hiện dùng lại; đăng xuất thu hồi refresh token và **đồng bộ mọi tab** (BroadcastChannel).
- Thông báo lỗi theo mã: `DANG_NHAP_THAT_BAI`, `TAI_KHOAN_BI_KHOA`, `REFRESH_TOKEN_KHONG_HOP_LE`, `MAT_KHAU_CU_KHONG_DUNG`, `MAT_KHAU_KHONG_DAT_YEU_CAU`, `MAT_KHAU_MOI_TRUNG_CU`.
- Sau đăng nhập chuyển về Dashboard hoặc trang định vào trước đó (`quayLai` – **chỉ chấp nhận đường dẫn nội bộ**); truy cập route không đủ quyền → trang 403 (không đăng xuất).
- Quên mật khẩu: **không tự phục vụ** ở MVP – màn hình đăng nhập hướng dẫn liên hệ phòng Nhân sự để đặt lại (§2.4).

### 2.3 Màn hình chính – Dashboard
Trang chủ sau đăng nhập. Đầu trang: **lời chào** theo buổi + ngày hiện tại + **chip phạm vi** (*Toàn khách sạn* / *Bộ phận: …* / *Cá nhân*). Phạm vi dữ liệu lấy từ phạm vi của quyền `DASHBOARD.XEM` (§2.4); **bố cục** theo nhóm giao diện (§2.1). Gồm 3 khối nghiệp vụ độc lập:

| Khối | Nội dung | Nhóm Nhân viên thấy |
|---|---|---|
| **KPI nhân sự** | Tổng NV đang làm; NV mới & nghỉ việc trong tháng (tỷ lệ nghỉ việc); số NV thử việc; cơ cấu theo bộ phận và nhóm lao động BO/Xoay ca | Thẻ cá nhân: bộ phận, chức danh, ngày vào làm, số dư phép/nghỉ bù |
| **Cảnh báo hợp đồng** | HĐ hết hạn trong ≤ 30 ngày (§4.4); thử việc sắp kết thúc; HĐ đã hết hạn chưa xử lý; chứng chỉ bắt buộc hết hạn ≤ 30 ngày (§3.4) | HĐ & chứng chỉ của chính mình |
| **Hàng chờ duyệt** | Đơn nghỉ, phiếu OT, đổi ca, giải trình chấm công (§6.3); bảng công chờ xác nhận (§5.6); bảng lương chờ duyệt (§7.1); **phiếu nhu cầu tuyển dụng / đề nghị tuyển dụng chờ duyệt** (§3.7) – chỉ hiện mục người dùng **có quyền duyệt**, sắp theo hạn, duyệt/từ chối nhanh | "Đơn của tôi" kèm trạng thái |

- Hàng chờ ở chế độ **"Cần tôi duyệt"** khi người dùng có một trong các quyền duyệt (`DON.DUYET`, `DON.DUYET_CAP2`, `BANG_CONG.XAC_NHAN`, `BANG_CONG.CHOT`, `BANG_LUONG.DUYET`, `QUYET_DINH.KY`, `TUYEN_DUNG.DUYET` – bổ sung ở M2.11); chỉ có `DON.TAO` → **"Đơn của tôi"**; không có quyền nào → ẩn khối.
- Khối bổ sung: **Cơ cấu nhân sự** (theo bộ phận, BO/Xoay ca – thanh ngang) và **Lối tắt** (thao tác hay dùng, lọc theo quyền từ cùng cấu hình menu §2.5).
- Mỗi khối **truy vấn độc lập**, có trạng thái đang tải (skeleton), chưa triển khai (*"Dữ liệu sẽ có khi triển khai phân hệ …"*), rỗng, lỗi + *Thử lại*; lỗi một khối không ảnh hưởng các khối khác.
- Giao diện theo chuẩn Windows 11 Fluent (skill `win11-fluent-ui`); responsive để TBP duyệt đơn trên điện thoại (mobile: TBP thấy Hàng chờ trước). Wireframe chi tiết: [module-0/01-phan-tich-ux.md](module-0/01-phan-tich-ux.md).
- Bổ sung cảnh báo (khi M6 hoàn thành): biến động BHXH chưa đưa vào hồ sơ trong tháng; hạn nộp tờ khai thuế/quyết toán; quyết định đã ký chờ áp dụng.

### 2.4 Tài khoản & phân quyền động
**Tài khoản (`NguoiDung`)**
- Tên đăng nhập duy nhất, họ tên, email, liên kết **tối đa 1-1** với hồ sơ `NhanVien` (tài khoản quản trị có thể không liên kết).
- HR/Admin tạo tài khoản, gán vai trò, khóa/mở khóa, **đặt lại mật khẩu** → bật cờ `BatBuocDoiMatKhau` (đăng nhập lần sau phải đổi). Lưu `LanDangNhapCuoi`, ghi chú.
- Nhân viên nghỉ việc → tài khoản tự vô hiệu hóa và thu hồi mọi refresh token.
- **Nhật ký đăng nhập** (`NhatKyDangNhap`): mọi lần đăng nhập thành công/thất bại – tên đăng nhập, thời điểm, lý do thất bại, IP, User-Agent; giữ tối thiểu 12 tháng.

**Vai trò (`VaiTro`)**
- 6 vai trò hệ thống (`LaHeThong = true`, Id cố định 1–6: Admin, HR, TBP, Kế toán, GM, Nhân viên) – không xóa/đổi mã được, chỉnh được tên hiển thị và quyền.
- Admin tạo thêm **vai trò tùy biến** (vd. "Giám sát buồng phòng"), chọn nhóm giao diện (§2.1) và tập quyền.

**Quyền (`Quyen`) & ma trận (`VaiTroQuyen`)**
- Danh mục quyền **cố định trong code** (mã dạng `PHAN_HE.HANH_DONG`, seed theo Id; hiện 44 quyền, M2.11 thêm 4 quyền tuyển dụng Id 45–48 – §3.7), nhóm theo phân hệ; quyền có cờ `CoPhamVi` mới được chọn phạm vi.
- Mỗi cặp (vai trò, quyền) có **phạm vi dữ liệu**: `ToanKhachSan` · `BoPhan` (bộ phận của người dùng) · `CaNhan` (dữ liệu của chính mình).
- Người nhiều vai trò: hợp các quyền, lấy **phạm vi rộng nhất**.
- **Khuyến nghị vận hành**: tài khoản của người là nhân viên khách sạn luôn có vai trò `NhanVien` **cộng thêm** vai trò quản lý (vd. TBP = `TruongBoPhan` + `NhanVien`) để giữ quyền self-service (phiếu lương, đơn của tôi…) – vai trò `TruongBoPhan` đơn lẻ không có `PHIEU_LUONG.XEM`.
- Quyền và phạm vi được đưa vào access token (§2.2) và trả cho frontend qua `toi { quyen { ma phamVi } }` để dựng menu (§2.5). Thay đổi ma trận có hiệu lực ở **lần làm mới token kế tiếp** (≤ 15 phút); mọi thay đổi ghi audit log.
- Backend kiểm tra bằng **policy trùng tên mã quyền** (`[Authorize(Policy = "NHAN_VIEN.XEM")]`); lọc phạm vi dữ liệu do service thực hiện theo phạm vi của quyền tương ứng.
- Lỗi: `KHONG_DU_QUYEN`, `KHONG_THE_GO_QUYEN_QUAN_TRI`, `VAI_TRO_HE_THONG_KHONG_XOA_DUOC`; đổi mật khẩu: `MAT_KHAU_CU_KHONG_DUNG`, `MAT_KHAU_KHONG_DAT_YEU_CAU`, `MAT_KHAU_MOI_TRUNG_CU`.

### 2.5 Cấu trúc điều hướng & menu
Khung ứng dụng theo bố cục Windows 11 Settings: **title bar** (logo, tên khách sạn, giao diện Sáng/Tối, menu tài khoản) + **sidebar** 260px có ô tìm nhanh + vùng nội dung cuộn độc lập. Chi tiết: [module-0/02-cau-truc-menu.md](module-0/02-cau-truc-menu.md).

| Nhóm menu | Mục (quyền cần có) |
|---|---|
| *(đầu)* | Tổng quan (`DASHBOARD.XEM`) |
| Cá nhân – chỉ khi tài khoản liên kết hồ sơ NV | Hồ sơ của tôi · Lịch của tôi · Công của tôi · Đơn của tôi (`DON.TAO`) · Phiếu lương (`PHIEU_LUONG.XEM`) |
| Nhân sự | Nhân viên (`NHAN_VIEN.XEM` ≥ bộ phận) · **Tuyển dụng** (`TUYEN_DUNG.XEM` ≥ bộ phận) · Tổ chức (`TO_CHUC.XEM`) · Quyết định nhân sự (`QUYET_DINH.XEM` ≥ bộ phận) · Hợp đồng (`HOP_DONG.XEM` ≥ bộ phận) |
| Ca & chấm công | Ca & mẫu xoay vòng (`CA.XEM`) · Lịch phân ca (`LICH.XEM` ≥ bộ phận) · Chấm công (`CHAM_CONG.XEM` ≥ bộ phận) · Bảng công (`BANG_CONG.XEM`) |
| Đơn từ | Duyệt đơn (`DON.DUYET` hoặc `DON.DUYET_CAP2`), badge số đơn chờ |
| Lương & phúc lợi | Bảng lương (`BANG_LUONG.XEM`) · BHXH (`BAO_HIEM.XEM` toàn KS) · Thuế TNCN (`THUE.XEM` toàn KS) · Hồ sơ kê khai (`BAO_HIEM.QUAN_LY` hoặc `THUE.QUAN_LY`) |
| Hệ thống *(cụm cuối sidebar)* | Tài khoản (`TAI_KHOAN.XEM`) · Vai trò & phân quyền (`VAI_TRO.QUAN_LY`) · Danh mục (`DANH_MUC.QUAN_LY`) · Cấu hình (`CAU_HINH.XEM`) · Thông tin hệ thống (nhóm Quản trị) |

- **Một cấu hình menu duy nhất** ở frontend dùng chung cho sidebar, tìm kiếm, khối Lối tắt và route guard – menu và quyền truy cập không thể lệch nhau.
- Mục không đủ quyền **không hiển thị**; nhóm không còn mục thì ẩn tiêu đề nhóm.
- Mục của phân hệ chưa triển khai hiển thị **"Sắp có"** (mờ, tooltip giai đoạn), mở trang giới thiệu; có thể ẩn hoàn toàn bằng cấu hình khi demo.
- Tìm nhanh không dấu (`Ctrl+K`); mục đang mở có vạch chỉ báo accent; responsive: ≥ 1280px sidebar đầy đủ · 768–1279px thanh icon · < 768px drawer.

---

## 3. Phân hệ 1 – Hồ sơ nhân viên & Bộ phận

### 3.1 Bộ phận (Department)
- Cấu trúc cây (`BoPhanChaId`), mặc định seed:
  - **Tiền sảnh (Front Office)**: Lễ tân, Concierge/Hành lý, Tổng đài
  - **Buồng phòng (Housekeeping)**: Buồng, Giặt là, Khu vực công cộng
  - **F&B Service**: Nhà hàng, Bar, Room Service, Tiệc/Banquet
  - **Bếp (Kitchen)**: Bếp nóng, Bếp lạnh, Bếp bánh, Steward
  - **Kỹ thuật (Engineering)**, **An ninh (Security)**, **Kinh doanh – Tiếp thị (S&M)**, **Hành chính – Nhân sự**, **Kế toán**
- Thuộc tính: mã, tên, bộ phận cha, trưởng bộ phận, **có vận hành 24/7** (cờ để áp ràng buộc định biên ca đêm), **nhóm lao động mặc định** (BO / Xoay ca – gợi ý khi tạo nhân viên), **hưởng service charge** (cờ), trạng thái hoạt động.
- Mặc định seed:

| Bộ phận | Nhóm lao động mặc định | Hưởng SVC |
|---|---|---|
| Tiền sảnh (FO), F&B Service, An ninh, Buồng phòng (HK) | Xoay ca | ✅ |
| Bếp, Kỹ thuật | Xoay ca | ❌ (cần xác nhận Bếp – xem §11) |
| Kinh doanh – Tiếp thị, Hành chính – Nhân sự, Kế toán | BO | ❌ |

### 3.2 Chức danh & cấp bậc
- Chức danh gắn bộ phận (vd. Lễ tân, Trưởng ca lễ tân, Nhân viên buồng, Commis/Demi Chef/Chef de Partie/Sous Chef).
- Cấp bậc (Level 1..N) → khung lương tham chiếu (min/max), hệ số **điểm service charge**.

### 3.3 Hồ sơ nhân viên
| Nhóm | Trường |
|---|---|
| Định danh | Mã NV (tự sinh `NV000123`), họ tên, giới tính, ngày sinh, ảnh |
| Nhân thân | **Dân tộc, tôn giáo, quốc tịch** (mặc định Việt Nam), **trình độ học vấn** – chọn từ danh mục §3.5; **tình trạng hôn nhân** (độc thân / đã kết hôn / ly hôn / góa); **nơi sinh** và **quê quán** = tỉnh/thành chọn từ danh mục `TinhThanh` (§3.5) + chi tiết xã/phường (văn bản, tùy chọn) |
| Nguồn tuyển dụng | Liên kết hồ sơ tuyển dụng gốc (§3.7), nguồn ứng tuyển, phiếu nhu cầu – **chỉ đọc**; trống với NV nhập trực tiếp |
| Giấy tờ | CCCD (số, ngày cấp, nơi cấp), mã số thuế cá nhân |
| Bảo hiểm & thuế | **Mã số BHXH** (10 số, duy nhất), **nơi đăng ký KCB ban đầu** (mã, tên), ngày tham gia BHXH, **trạng thái tham gia BH** (chưa tham gia / đang đóng / tạm dừng / đã báo giảm – hệ thống tự cập nhật theo §7.5), **tình trạng cư trú thuế** (cư trú / không cư trú), **đoàn viên công đoàn** |
| Liên hệ | SĐT, email, địa chỉ thường trú/tạm trú, liên hệ khẩn cấp |
| Ngân hàng | Ngân hàng (danh mục, mã dùng cho file chi trả), chi nhánh, số tài khoản, chủ tài khoản |
| Công việc | Bộ phận, chức danh, cấp bậc, quản lý trực tiếp, ngày vào làm, loại hình (toàn thời gian / bán thời gian / thời vụ), **nhóm lao động (BO / Xoay ca)**; chức vụ quản lý đang giữ (từ §3.6, chỉ đọc) |
| Người phụ thuộc | Họ tên, quan hệ (danh mục), MST/CCCD, thời gian giảm trừ từ–đến, **trạng thái đăng ký với cơ quan thuế** (chưa đăng ký / đã gửi / đã có MST / ngừng giảm trừ), ngày đăng ký |
| Chứng chỉ | Loại (ATTP, ngoại ngữ, PCCC, nghiệp vụ…), số, ngày cấp, **ngày hết hạn** |
| Tài liệu | File đính kèm (CV, bằng cấp, giấy khám sức khỏe…) |

- **Trạng thái**: `ThuViec` → `ChinhThuc` → `TamNghi` (thai sản, nghỉ không lương dài) → `DaNghiViec`.
- **Lịch sử công tác**: mọi thay đổi bộ phận/chức danh/cấp bậc ghi vào `LichSuCongTac` (ngày hiệu lực, **liên kết quyết định nhân sự** §3.6).
- **Nghỉ việc**: ngày nghỉ, lý do (danh mục), ghi chú, kiểm tra còn phép tồn/nghỉ bù để chốt lương cuối; sinh quyết định thôi việc và biến động **báo giảm BHXH** (§7.5).

### 3.4 Quy tắc nghiệp vụ
- Mã NV, CCCD, MST, mã số BHXH là duy nhất.
- **Hai đường tạo hồ sơ NV**: (1) **tiếp nhận ứng viên** từ quy trình tuyển dụng (§3.7) – đường chuẩn cho nhân viên mới; (2) **tạo trực tiếp** (`taoNhanVien`) – dành cho khởi tạo dữ liệu nhân viên hiện hữu, import, hoặc trường hợp đặc biệt (cần quyền `NHAN_VIEN.TAO`, ghi audit lý do).
- Nơi sinh/quê quán: NV quốc tịch Việt Nam bắt buộc chọn tỉnh/thành khi tiếp nhận; sinh ở nước ngoài thì để trống tỉnh/thành và ghi chi tiết (tên quốc gia/thành phố).
- **Nhóm lao động** quyết định: giờ chuẩn/tuần (40h hay 48h), cách tính ngày công chuẩn, ngày nghỉ hằng tuần (T7–CN cố định với BO; ngày OFF theo lịch với Xoay ca), quyền hưởng service charge. Đổi nhóm lao động phải ghi `LichSuCongTac` với ngày hiệu lực (tính lương tách theo đoạn ngày nếu đổi giữa tháng).
- Nhân viên BO không cần phân ca xoay vòng: hệ thống tự sinh lịch hành chính (ca HC 08:00–17:00, T2–T6).
- Bếp/F&B: cảnh báo nếu chứng chỉ ATTP/giấy khám sức khỏe hết hạn trong ≤ 30 ngày; **không cho phân ca** nếu đã hết hạn (cấu hình bật/tắt).
- Không xóa cứng nhân viên đã có dữ liệu công/lương (soft delete).

### 3.5 Danh mục dùng chung
- Hai bảng chung: **loại danh mục** (`LoaiDanhMuc` – mã, tên, cho phép thêm mục) và **mục danh mục** (`DanhMuc` – mã, tên, tên viết tắt, thứ tự, đang hoạt động, mô tả). Mã duy nhất trong từng loại.
- Seed mặc định (138 mục):

| Mã loại | Nội dung | Số mục seed |
|---|---|---|
| `DAN_TOC` | 54 dân tộc Việt Nam (mã theo danh mục thống kê) + người nước ngoài | 55 |
| `TON_GIAO` | Không, Phật giáo, Công giáo, Tin lành, Cao Đài, Hòa Hảo… | 18 |
| `QUOC_TICH` | Việt Nam (mã ISO `VN`) và các quốc tịch thường gặp | 16 |
| `TRINH_DO_HOC_VAN` | Chưa qua đào tạo → Sau đại học | 8 |
| `QUAN_HE_GIA_DINH` | Cha, mẹ, vợ, chồng, con… (dùng cho người phụ thuộc) | 11 |
| `NGAN_HANG` | Ngân hàng phổ biến (mã theo chuẩn VietQR) | 18 |
| `LY_DO_NGHI_VIEC` | Hết HĐ, đơn phương, kỷ luật, nghỉ hưu… | 12 |
| `NGUON_TUYEN_DUNG` *(M2.11)* | Website khách sạn, trang tuyển dụng trực tuyến, mạng xã hội, giới thiệu nội bộ, trường đào tạo/thực tập, trung tâm dịch vụ việc làm, công ty cung ứng nhân sự, ứng viên tự đến, khác | 9 |
| `LY_DO_KHONG_TUYEN` *(M2.11)* | Không đạt chuyên môn, không đạt ngoại ngữ, không phù hợp thái độ/văn hóa, lương không phù hợp, không đến phỏng vấn, từ chối đề nghị, ứng viên rút hồ sơ, không đạt sức khỏe, đã đủ chỉ tiêu, khác | 10 |
| `TIEU_CHI_PHONG_VAN` *(M2.11, §11.2 #13)* | Chuyên môn / tay nghề, giao tiếp & thái độ phục vụ, ngoại ngữ, kinh nghiệm, tác phong & ngoại hình, phù hợp văn hóa khách sạn (chấm 1–5) | 6 |

- **Danh mục tỉnh thành (`TinhThanh`) – bảng riêng** (không dùng bảng chung vì cần quan hệ sáp nhập):
  - Thuộc tính: mã đơn vị hành chính (theo danh mục thống kê), tên, loại (tỉnh / thành phố trực thuộc TW), **còn hiệu lực**, ngày hết hiệu lực, **sáp nhập vào** (`SapNhapVaoId` – tự tham chiếu tới đơn vị hiện hành), thứ tự.
  - Seed **63 bản ghi**: **34 đơn vị hiện hành** (sau sắp xếp từ 01/07/2025) + **29 tên cũ đã sáp nhập** (`ConHieuLuc = false`, trỏ `SapNhapVaoId` tới đơn vị mới).
  - Ô chọn mặc định chỉ hiện 34 đơn vị hiện hành; **nơi sinh / quê quán** cho phép bật "gồm tên cũ" để ghi đúng như trên giấy tờ (hiển thị *"Hà Giang (nay là Tuyên Quang)"*). Báo cáo thống kê luôn quy về đơn vị hiện hành qua `SapNhapVaoId`.
  - Admin/HR chỉ được thêm/sửa tên khi có văn bản thay đổi địa giới; không xóa đơn vị đang được tham chiếu.
  - Dùng cho: nơi sinh, quê quán (NV và hồ sơ tuyển dụng); về sau có thể dùng cho nơi cấp CCCD và địa chỉ (§11.2).

- Mục đang được tham chiếu **không xóa được** – chỉ ngừng hoạt động (ẩn khỏi danh sách chọn, dữ liệu cũ giữ nguyên). Service kiểm tra FK trỏ **đúng loại** danh mục (vd. `DanTocId` phải thuộc `DAN_TOC`).
- Danh mục có cấu trúc nghiệp vụ riêng (bộ phận, chức danh, cấp bậc, **chức vụ**, loại phụ cấp, ca, ngày lễ, khoản lương) vẫn là bảng riêng.

### 3.6 Quyết định nhân sự & bổ nhiệm / miễn nhiệm
**Quyết định nhân sự** là chứng từ gốc của mọi thay đổi về công tác, chức vụ, lương:

| Loại (`LoaiQuyetDinh`) | Giá trị mới mang theo | Hiệu ứng khi áp dụng |
|---|---|---|
| Tiếp nhận | Bộ phận, chức danh, cấp bậc | Lịch sử công tác. **Sinh tự động ở trạng thái `Nhap`** khi tiếp nhận ứng viên (§3.7) |
| **Bổ nhiệm** | Chức vụ, bộ phận, kiêm nhiệm?, lương/phụ cấp mới, hết hiệu lực (nếu có thời hạn) | Mở nhiệm kỳ; phụ lục HĐ + phụ cấp chức vụ; biến động BHXH điều chỉnh (nếu đổi lương đóng BH) |
| **Miễn nhiệm** | Chức vụ | Đóng nhiệm kỳ; phụ cấp chức vụ về 0; biến động BHXH điều chỉnh |
| Điều chuyển | Bộ phận, chức danh, cấp bậc | Lịch sử công tác; phụ lục (nếu đổi chức danh/lương) |
| Thay đổi lương/phụ cấp | Lương cơ bản, lương đóng BH, danh sách phụ cấp | Phụ lục HĐ + phụ cấp; biến động BHXH điều chỉnh |
| Khen thưởng · Kỷ luật | Nội dung, số tiền (nếu có) | Lưu hồ sơ; khoản thưởng/phạt đưa vào biến động lương kỳ hiệu lực |
| Thôi việc | Ngày nghỉ, lý do | Trạng thái NV, khóa tài khoản, biến động BHXH báo giảm |

- Vòng đời: `Nhap` (HR lập) → `DaKy` (GM/người có thẩm quyền ký) → `DaApDung` (đến ngày hiệu lực, hệ thống áp dụng hoặc HR bấm áp dụng) · `DaHuy` (chỉ trước khi áp dụng).
- Thông tin: số quyết định (duy nhất), ngày ký, ngày hiệu lực, ngày hết hiệu lực (bổ nhiệm có thời hạn), người ký & chức vụ người ký, nội dung, bản scan.
- **Áp dụng là một transaction**: (1) ghi `LichSuCongTac` gắn quyết định; (2) mở/đóng nhiệm kỳ `BoNhiemChucVu` – bổ nhiệm Trưởng bộ phận thì cập nhật `BoPhan.TruongBoPhanId` và gợi ý gán vai trò TBP; (3) đổi lương/phụ cấp → sinh **phụ lục HĐ** + `HopDongPhuCap`; (4) đổi lương đóng BH/chức danh → sinh **biến động BHXH** (§7.5).
- **Chức vụ quản lý** (`ChucVu`) tách khỏi chức danh nghề: Tổng quản lý, Trưởng bộ phận, Phó bộ phận, Trưởng ca, Giám sát (seed); mỗi chức vụ có cấp quản lý, **loại & mức phụ cấp chức vụ mặc định**, vai trò hệ thống gợi ý.
- **Nhiệm kỳ** (`BoNhiemChucVu`): từ ngày – đến ngày (null = đang giữ), bộ phận, **kiêm nhiệm**, quyết định bổ nhiệm & quyết định miễn nhiệm.
- Quy tắc:
  - Mỗi NV tối đa **một chức vụ chính** đang hiệu lực; kiêm nhiệm không giới hạn.
  - Không có hai nhiệm kỳ chính cùng chức vụ, cùng bộ phận chồng thời gian (Trưởng bộ phận là duy nhất).
  - Không áp dụng quyết định có ngày hiệu lực thuộc **kỳ lương đã khóa** (`KY_LUONG_DA_KHOA`) – lập quyết định điều chỉnh ở kỳ sau.
  - Lỗi: `SO_QUYET_DINH_DA_TON_TAI`, `QUYET_DINH_CHUA_KY`, `TRUNG_NHIEM_KY_CHUC_VU`.

### 3.7 Tuyển dụng & tiếp nhận nhân viên mới
**Mục tiêu**: mọi nhân viên mới xuất phát từ một **nhu cầu đã được duyệt**; thông tin ứng viên nhập **một lần** từ lúc lập hồ sơ và **tự chuyển thành hồ sơ nhân viên** khi nhận việc – HR không phải nhập lại.

**Tác nhân**: TBP (đề xuất nhu cầu, phỏng vấn chuyên môn) · HR (thẩm định, quản lý hồ sơ, phỏng vấn, đề nghị, tiếp nhận) · GM (phê duyệt) · người phỏng vấn được phân công (ghi đánh giá).

#### 3.7.1 Quy trình tổng thể
```mermaid
flowchart LR
    A[TBP/HR lập phiếu nhu cầu] --> B{HR thẩm định}
    B -- Trả lại --> A
    B -- Đạt --> C{GM phê duyệt}
    C -- Từ chối --> X[Phiếu bị từ chối]
    C -- Duyệt --> D[Phiếu đang tuyển]
    D --> E[Lập hồ sơ tuyển dụng<br/>cho từng ứng viên]
    E --> F[Sàng lọc → Phỏng vấn 1..n vòng]
    F --> G[Đề nghị tuyển dụng<br/>lương, ngày vào làm]
    G -- Ứng viên đồng ý --> H[Bổ sung thông tin nhận việc]
    H --> I[[Tiếp nhận: tự tạo NhanVien<br/>+ quyết định tiếp nhận nháp]]
    I --> J{Đủ số lượng?}
    J -- Có --> K[Phiếu hoàn thành]
    J -- Chưa --> E
```

#### 3.7.2 Phiếu nhu cầu tuyển dụng (`PhieuNhuCauTuyenDung`)
| Nhóm | Trường |
|---|---|
| Định danh | Số phiếu tự sinh (`YCTD-2026-0001`), ngày lập, người đề xuất |
| Vị trí | Bộ phận, chức danh, cấp bậc dự kiến, **số lượng cần tuyển**, loại hình (toàn thời gian / bán thời gian / thời vụ), nhóm lao động (gợi ý từ bộ phận) |
| Lý do (`LyDoTuyenDung`) | `ThayThe` (kèm NV nghỉ việc được thay) · `BoSungNhanLuc` · `ViTriMoi` · `ThoiVu` (mùa cao điểm/tiệc – kèm thời gian cần) |
| Yêu cầu | Mô tả công việc, trình độ, kinh nghiệm, ngoại ngữ, chứng chỉ bắt buộc (vd. ATTP cho Bếp/F&B); **không** có điều kiện loại trừ theo giới tính/độ tuổi (chống phân biệt đối xử) |
| Ngân sách & thời hạn | Mức lương dự kiến từ–đến (đối chiếu khung lương cấp bậc §3.2), **ngày cần có người** |
| Theo dõi | Số đã tiếp nhận / số cần tuyển, danh sách hồ sơ tuyển dụng, lịch sử xử lý |

- Vòng đời: `Nhap` → `ChoThamDinh` (gửi) → `ChoDuyet` (HR đạt) → `DangTuyen` (GM duyệt) → `HoanThanh` (tự động khi đủ số lượng, hoặc HR đóng sớm). Nhánh phụ: **trả lại** (về `Nhap`, bắt buộc ý kiến) · `TuChoi` (HR/GM, bắt buộc lý do) · `TamDung` ⇄ `DangTuyen` · `DaHuy` (người lập, khi chưa có ứng viên được tiếp nhận).
- Khi thẩm định, hệ thống hiển thị cho HR: số NV đang làm của bộ phận theo chức danh, số đang tuyển ở phiếu khác, NV sắp nghỉ việc/hết HĐ.
- TBP chỉ lập phiếu cho **bộ phận mình**; HR lập được cho mọi bộ phận (khi đó bỏ qua bước thẩm định).
- Mọi chuyển trạng thái của phiếu và hồ sơ ghi `LichSuXuLyTuyenDung` (người, thời điểm, hành động, ý kiến).

#### 3.7.3 Hồ sơ tuyển dụng (`HoSoTuyenDung`) – bảng riêng
Hồ sơ của **một ứng viên** cho **một phiếu nhu cầu**, tách khỏi `NhanVien` để không lẫn vào danh sách nhân viên, KPI, phạm vi dữ liệu; lưu được cả ứng viên không trúng tuyển; áp chính sách lưu giữ dữ liệu riêng.

| Nhóm | Trường | Bắt buộc khi |
|---|---|---|
| Ứng tuyển | Mã hồ sơ tự sinh (`UV000123`), phiếu nhu cầu, ngày nộp, **nguồn ứng tuyển** (danh mục `NGUON_TUYEN_DUNG`), người giới thiệu (NV – nếu giới thiệu nội bộ), lương mong muốn, ngày có thể đi làm, CV & tệp đính kèm, **đồng ý xử lý dữ liệu cá nhân** (cờ + ngày) | Lập hồ sơ |
| Thông tin cá nhân ban đầu | Họ tên, giới tính, ngày sinh, **nơi sinh** và **quê quán** (`TinhThanh` + chi tiết), quốc tịch, SĐT, email, địa chỉ liên hệ, trình độ học vấn, chuyên ngành, kinh nghiệm, ngoại ngữ, chứng chỉ (loại, số, ngày cấp, ngày hết hạn) | Họ tên, ngày sinh, SĐT khi lập; còn lại trước phỏng vấn |
| Thông tin nhận việc | CCCD (số, ngày cấp, nơi cấp), dân tộc, tôn giáo, tình trạng hôn nhân, địa chỉ thường trú/tạm trú, MST cá nhân, mã số BHXH (nếu đã có), ngân hàng & số tài khoản, liên hệ khẩn cấp, ảnh, giấy khám sức khỏe | Trước khi **tiếp nhận** |
| Kết quả | Các vòng phỏng vấn, đề nghị tuyển dụng, lý do không tuyển, `NhanVienId` sau khi tiếp nhận | – |

- **Phỏng vấn** (`PhongVanUngVien`): vòng (1, 2…), thời gian, hình thức (trực tiếp / trực tuyến / **thực hành tay nghề** – vd. bếp nấu thử, lễ tân đóng vai), người phỏng vấn (NV), kết quả (`Dat` / `KhongDat` / `CanNhac`), điểm theo tiêu chí, nhận xét. Người được phân công phỏng vấn ghi được đánh giá của mình dù không có `TUYEN_DUNG.QUAN_LY`.
- **Đề nghị tuyển dụng** (offer): chức danh, cấp bậc, lương thử việc & chính thức, thời gian thử việc (theo §4.1), ngày vào làm dự kiến, hạn phản hồi. Lương đề nghị **vượt khung cấp bậc** (§3.2) hoặc vượt mức dự kiến của phiếu → phải được GM duyệt (`TUYEN_DUNG.DUYET`) trước khi gửi ứng viên.
- Trạng thái hồ sơ (`TrangThaiHoSoTuyenDung`):

```mermaid
stateDiagram-v2
    [*] --> Moi
    Moi --> SangLoc
    SangLoc --> PhongVan
    PhongVan --> PhongVan: vòng tiếp theo
    PhongVan --> DeNghi
    DeNghi --> NhanViec: ứng viên đồng ý
    NhanViec --> DaTiepNhan: tiếp nhận
    DaTiepNhan --> NhanViec: hủy tiếp nhận
    Moi --> KhongTuyen
    SangLoc --> KhongTuyen
    PhongVan --> KhongTuyen
    DeNghi --> KhongTuyen: từ chối đề nghị
    NhanViec --> KhongTuyen: không đến nhận việc
    DaTiepNhan --> [*]
    KhongTuyen --> [*]
```

- `KhongTuyen` bắt buộc lý do (danh mục `LY_DO_KHONG_TUYEN`). Ứng viên phù hợp vị trí khác → **sao chép sang phiếu nhu cầu khác** đang tuyển (hồ sơ mới liên kết hồ sơ cũ, không nhập lại).
- Chỉ thêm hồ sơ vào phiếu ở trạng thái `DangTuyen`. Mọi hồ sơ đều gắn một phiếu nhu cầu – **không có kho ứng viên dự trữ** (§11.2 #11).
- **Kiểm tra trùng** theo CCCD, SĐT, email khi lập và khi nhận việc: trùng NV **đang làm** → chặn (`UNG_VIEN_DANG_LA_NHAN_VIEN`); trùng NV **đã nghỉ việc** → cảnh báo *tái tuyển*, khi tiếp nhận sẽ **dùng lại hồ sơ NV cũ** (§3.7.4); trùng hồ sơ tuyển dụng khác → hiện lịch sử ứng tuyển trước đó.

#### 3.7.4 Tiếp nhận ứng viên → hồ sơ nhân viên (tự động)
HR bấm **Tiếp nhận** trên hồ sơ ở trạng thái `NhanViec`, xác nhận lại form công việc (điền sẵn từ đề nghị tuyển dụng), hệ thống chạy **một transaction**:
1. Kiểm tra đủ các trường bắt buộc nhóm *Thông tin nhận việc* và không trùng CCCD / MST / mã BHXH với NV khác – thiếu thì trả **danh sách trường còn thiếu** (`THIEU_THONG_TIN_TIEP_NHAN`).
2. Tạo `NhanVien`: sinh mã NV; **sao chép toàn bộ** thông tin cá nhân + nhận việc; thông tin công việc: bộ phận, chức danh, cấp bậc, quản lý trực tiếp, ngày vào làm, loại hình, nhóm lao động (mặc định theo bộ phận); trạng thái `ThuViec` (hoặc `ChinhThuc` nếu đề nghị không có thử việc); lưu liên kết `HoSoTuyenDungId`.
3. Chuyển chứng chỉ → `ChungChi`; tệp đính kèm (CV, bằng cấp, giấy khám sức khỏe) → `TaiLieu` của NV.
4. Sinh **quyết định tiếp nhận** ở trạng thái `Nhap` (§3.6) – ký và áp dụng xong mới ghi `LichSuCongTac`.
5. Từ M3: sinh **HĐ thử việc** (hoặc HĐ chính thức) **nháp** theo lương đề nghị (§4.1); kích hoạt HĐ mới sinh biến động BHXH (§4.4).
6. Hồ sơ tuyển dụng → `DaTiepNhan`, gắn `NhanVienId`; tăng số đã tiếp nhận của phiếu, đủ số lượng → phiếu `HoanThanh`.
7. Gợi ý tạo **tài khoản** cho NV (§2.4) – không tự tạo.

- **Tái tuyển** (CCCD trùng NV `DaNghiViec`): thay bước 2 bằng **cập nhật hồ sơ NV cũ** – giữ mã NV và lịch sử, ghi đè thông tin cá nhân mới, ngày vào làm mới, xóa ngày/lý do nghỉ việc, trạng thái `ThuViec`/`ChinhThuc`; ghi `LichSuCongTac` loại `TaiTuyen`; tài khoản cũ (nếu có) được **gợi ý mở lại** kèm bắt buộc đổi mật khẩu.

- **Hủy tiếp nhận** (ứng viên không đến nhận việc): chỉ khi quyết định tiếp nhận chưa áp dụng, HĐ chưa hiệu lực, NV chưa có dữ liệu công/lương → xóa mềm NV vừa tạo, hủy quyết định/HĐ nháp, hồ sơ về `NhanViec`. Ngược lại báo `KHONG_THE_HUY_TIEP_NHAN` → xử lý bằng quy trình nghỉ việc (§3.3).
- Sau tiếp nhận, hồ sơ tuyển dụng **khóa sửa**; dữ liệu nhân sự từ đó sửa trên hồ sơ NV (không đồng bộ ngược).

#### 3.7.5 Quyền, lưu giữ dữ liệu, báo cáo & lỗi
| Mã quyền (Id) | Ý nghĩa | Có phạm vi | Seed mặc định |
|---|---|---|---|
| `TUYEN_DUNG.XEM` (45) | Xem phiếu nhu cầu, hồ sơ tuyển dụng | ✅ | HR, GM: toàn KS · TBP: bộ phận |
| `TUYEN_DUNG.DE_XUAT` (46) | Lập, sửa, gửi phiếu nhu cầu | ✅ | HR: toàn KS · TBP: bộ phận |
| `TUYEN_DUNG.QUAN_LY` (47) | Thẩm định phiếu; lập/xử lý hồ sơ, phỏng vấn, đề nghị; tiếp nhận / hủy tiếp nhận | ❌ | HR |
| `TUYEN_DUNG.DUYET` (48) | Duyệt/từ chối phiếu nhu cầu; duyệt đề nghị lương vượt khung | ❌ | GM |

- TBP xem hồ sơ ứng viên bộ phận mình nhưng **ẩn** CCCD, MST, tài khoản ngân hàng (§10).
- **Lưu giữ dữ liệu ứng viên**: chỉ lưu khi có cờ đồng ý xử lý dữ liệu cá nhân (theo quy định bảo vệ dữ liệu cá nhân hiện hành). Hồ sơ **không trúng tuyển** giữ tối đa N tháng (tham số `ThamSoHeThong`, mặc định 12) rồi **ẩn danh hóa** (xóa CCCD, SĐT, email, địa chỉ, tệp đính kèm; giữ số liệu thống kê nguồn/kết quả); ứng viên yêu cầu xóa → ẩn danh ngay.
- Báo cáo cho HR: số phiếu đang tuyển & số vị trí còn thiếu, phễu tuyển dụng theo trạng thái, thời gian tuyển trung bình (duyệt phiếu → tiếp nhận), tỷ lệ trúng tuyển theo nguồn ứng tuyển.
- Lỗi: `PHIEU_NHU_CAU_KHONG_DANG_TUYEN`, `PHIEU_NHU_CAU_DA_DU_SO_LUONG`, `CHUYEN_TRANG_THAI_KHONG_HOP_LE`, `LUONG_DE_NGHI_CAN_DUYET`, `CHUA_DONG_Y_XU_LY_DU_LIEU`, `UNG_VIEN_DANG_LA_NHAN_VIEN`, `CCCD_DA_TON_TAI`, `THIEU_THONG_TIN_TIEP_NHAN`, `KHONG_THE_HUY_TIEP_NHAN`.

---

## 4. Phân hệ 2 – Hợp đồng lao động

### 4.1 Loại hợp đồng
| Loại | Ghi chú |
|---|---|
| Thử việc | Tối đa 60 ngày (chức danh cần trình độ cao đẳng trở lên), 30 ngày (trung cấp/kỹ thuật), 6 ngày (còn lại); lương ≥ 85% lương chính thức |
| Xác định thời hạn | ≤ 36 tháng |
| Không xác định thời hạn | – |
| Thời vụ / Bán thời gian (casual) | Phổ biến cho tiệc, mùa cao điểm; lương theo giờ |

### 4.2 Nội dung hợp đồng
- Số HĐ, loại, ngày ký, ngày hiệu lực, ngày hết hạn, chức danh, bộ phận.
- **Hình thức trả lương**: theo tháng | theo giờ.
- Lương cơ bản, **lương đóng BH** (có thể khác lương cơ bản, ≥ lương tối thiểu vùng).
- Phụ cấp (danh mục cấu hình): ăn ca, xăng xe, điện thoại, trách nhiệm, độc hại, ngôn ngữ… – có cờ **chịu thuế / tính BH**.
- Trạng thái: `Nhap` → `HieuLuc` → `HetHan` / `ChamDut`.

### 4.3 Phụ lục hợp đồng
- Thay đổi lương, phụ cấp, chức danh trong thời hạn HĐ; có ngày hiệu lực riêng.
- Phụ lục có thể **sinh tự động từ quyết định nhân sự** (§3.6) – lưu liên kết `QuyetDinhId`; phụ lục làm đổi lương đóng BH sinh biến động BHXH điều chỉnh (§7.5).
- Lương áp dụng cho một ngày bất kỳ = HĐ hiệu lực + phụ lục mới nhất có hiệu lực ≤ ngày đó (cho phép tính lương đúng khi tăng lương giữa tháng – chia theo ngày).

### 4.4 Quy tắc nghiệp vụ
- Mỗi nhân viên tại một thời điểm chỉ có **một** HĐ hiệu lực.
- Chỉ được ký tối đa 2 lần HĐ xác định thời hạn liên tiếp; lần tiếp theo hệ thống gợi ý HĐ không xác định thời hạn.
- Cảnh báo hết hạn HĐ trước 30 ngày (dashboard HR + thông báo TBP); HĐ thử việc hết hạn → nhắc đánh giá & tạo HĐ chính thức.
- Kết thúc thử việc + ký HĐ chính thức → tự động cập nhật trạng thái nhân viên `ChinhThuc`.
- Kích hoạt HĐ thuộc diện đóng BH → sinh biến động BHXH **tăng mới**; chấm dứt HĐ → **báo giảm** (§7.5).

---

## 5. Phân hệ 3 – Ca làm việc xoay vòng & Chấm công

### 5.1 Định nghĩa ca
| Thuộc tính | Ví dụ |
|---|---|
| Mã/tên | `S` Sáng, `C` Chiều, `D` Đêm, `G` Gãy, `OFF` Nghỉ |
| Đoạn giờ (1..n) | `06:00–14:00`; ca gãy: `06:00–10:00` + `17:00–21:00` |
| Qua nửa đêm | `22:00–06:00` → ca thuộc **ngày bắt đầu** |
| Giờ nghỉ giữa ca | 30–60 phút, có/không tính công |
| Số công quy đổi | 1.0 (ca 8h), 0.5 (ca 4h) |
| Dung sai | Cho phép đi muộn/về sớm X phút không trừ |
| Giờ đêm | Tự tính số giờ rơi vào 22:00–06:00 |
| Áp dụng bộ phận | Ca riêng cho Bếp, F&B… hoặc dùng chung |

### 5.2 Mẫu xoay vòng (Rotation Pattern)
- Chuỗi ca lặp chu kỳ N ngày. Ví dụ Lễ tân **3 ca – 4 kíp**, chu kỳ 8 ngày: `S S C C D D OFF OFF`; kíp A/B/C/D lệch pha 2 ngày → luôn có người trực 24/7.
- Housekeeping: mẫu tuần `S S S S S S OFF` (ngày OFF xoay giữa các nhân viên).
- Gán: Nhân viên → Kíp → Mẫu + **ngày bắt đầu chu kỳ (offset)**.

### 5.3 Định biên (Staffing requirement)
- Số người tối thiểu theo **bộ phận × ca × loại ngày** (thường/cuối tuần/lễ). VD: Lễ tân ca đêm ≥ 2, Bếp ca trưa ≥ 4.
- Lịch thiếu định biên hiển thị cảnh báo đỏ trên calendar.

### 5.4 Phân ca (Lịch làm việc)
- **Sinh lịch tự động** theo mẫu xoay vòng cho khoảng ngày (thường 1 tháng) → TBP chỉnh tay → **Công bố** (nhân viên mới thấy).
- Lịch có 3 trạng thái: `Nhap` → `DaCongBo` → `DaKhoa` (sau khi chốt công).
- **Ràng buộc kiểm tra khi phân/đổi ca** (lỗi chặn ⛔ hoặc cảnh báo ⚠️):
  - ⛔ Trùng ca / chồng giờ.
  - ⛔ Nghỉ < 12h giữa hai ca liên tiếp (vd. ca Đêm kết thúc 06:00 → không thể vào ca Chiều 14:00 cùng ngày).
  - ⛔ Nhân viên đang nghỉ phép đã duyệt / HĐ chưa hiệu lực / chứng chỉ bắt buộc hết hạn.
  - ⚠️ Không có 24h nghỉ liên tục trong tuần.
  - ⚠️ Vượt giờ OT tháng/năm dự kiến.
  - ⚠️ Thiếu định biên.
- **Đổi ca / nhận ca**: NV A đề nghị đổi với NV B (hoặc nhả ca cho người nhận) → B đồng ý → TBP duyệt → lịch cập nhật, ghi lịch sử.
- **Điều động tạm thời**: NV bộ phận khác làm hộ (vd. Buồng phòng hỗ trợ Banquet) – công vẫn tính cho NV, chi phí có thể phân bổ bộ phận nhận.

### 5.5 Chấm công
- Nguồn dữ liệu (phase hiện tại – chưa tích hợp máy chấm công):
  1. **Import file Excel (.xlsx)** theo mẫu chuẩn do hệ thống cung cấp (nút "Tải file mẫu"):

     | Cột | Kiểu | Bắt buộc | Ví dụ |
     |---|---|---|---|
     | MaNhanVien | text | ✅ | `NV000123` |
     | Ngay | date `dd/MM/yyyy` | ✅ | `17/12/2026` |
     | GioVao | time `HH:mm` | | `05:58` |
     | GioRa | time `HH:mm` (nhỏ hơn GioVao ⇒ hiểu là ngày hôm sau) | | `14:05` |
     | GhiChu | text | | |

     - Validate từng dòng, **báo cáo dòng lỗi** (sai mã NV, sai định dạng, trùng dòng, ngày thuộc kỳ đã chốt) – các dòng hợp lệ vẫn được nhập, có thể import lại (ghi đè theo `MaNhanVien + Ngay`).
     - Mỗi lần import lưu lịch sử (người import, thời điểm, tên file, số dòng OK/lỗi).
  2. Nhập tay bởi TBP/HR (bắt buộc lý do, lưu audit).
- Thiết kế bảng `LogChamCong` ở dạng chung (mã NV, thời điểm, nguồn) để sau này thêm nguồn máy chấm công mà không đổi engine.
- **Ghép log vào ca**: log đầu tiên trong cửa sổ [giờ vào − 2h, giờ vào + 4h] = check-in; log cuối trong cửa sổ quanh giờ ra = check-out; xử lý đúng ca qua đêm.
- Kết quả mỗi ngày công: giờ vào/ra thực tế, **phút đi muộn, phút về sớm, giờ làm thực tế, giờ đêm, giờ OT phát sinh**, trạng thái:
  `DuCong` · `DiMuon` · `VeSom` · `ThieuCham` (quên chấm) · `VangKhongPhep` · `NghiPhep` · `NghiBu` · `NghiLe`.
- **Giải trình quên chấm công**: NV gửi đơn → TBP duyệt → cập nhật giờ.
- OT **chỉ được tính** khi có đơn/phiếu OT đã duyệt (giờ dư ngoài ca không có đơn chỉ hiển thị, không trả).

### 5.6 Bảng công tháng & chốt công
1. Hệ thống tổng hợp bảng công theo kỳ.
2. TBP **xác nhận** bảng công bộ phận (hạn: ngày 2 tháng sau – cấu hình).
3. HR **chốt công** toàn khách sạn → khóa lịch, khóa chấm công, đơn từ của kỳ. Mở khóa chỉ Admin/HR, bắt buộc lý do.
- Bảng công gồm: công chuẩn, công thực tế, công nghỉ phép, nghỉ bù, nghỉ lễ, nghỉ không lương, vắng không phép, tổng phút muộn/sớm, giờ đêm, giờ OT theo từng loại (150/200/300, đêm).

---

## 6. Phân hệ 4 – Nghỉ phép, Nghỉ bù & Tăng ca

### 6.1 Loại nghỉ
| Loại | Hưởng lương | Nguồn |
|---|---|---|
| Phép năm | Có | Quỹ phép năm |
| Nghỉ bù | Có | Quỹ nghỉ bù (từ OT) |
| Nghỉ lễ Tết | Có | Lịch ngày lễ |
| Việc riêng có lương (kết hôn 3 ngày, con kết hôn 1 ngày, tang 3 ngày…) | Có | Theo luật |
| Ốm đau, thai sản | Không (BHXH chi trả) | Ghi nhận để không tính vắng; sinh **hồ sơ hưởng chế độ** và biến động **tạm dừng/tăng lại BHXH** khi đủ điều kiện (§7.5) |
| Không lương | Không | ≥ 14 ngày làm việc/tháng → biến động tạm dừng BHXH (§7.5) |

### 6.2 Quỹ phép năm
- 12 ngày/năm (cấu hình theo chức danh nếu cần), **+1 ngày mỗi 5 năm** thâm niên.
- Năm đầu/làm chưa đủ 12 tháng: phép tính tỷ lệ theo số tháng làm việc.
- **Phép tồn năm trước được dùng đến hết 31/03 năm sau**; khi nghỉ phép, hệ thống **trừ phép tồn trước**, phép năm hiện tại sau.
- Ngày 01/04: job tự động ghi bút toán **hủy toàn bộ phép tồn còn lại – không quy đổi thành tiền**.
- Ngoại lệ theo luật: nhân viên **nghỉ việc** còn phép năm (hiện tại hoặc phép tồn chưa hết hạn) chưa nghỉ → thanh toán vào lương cuối.

### 6.3 Đơn từ & luồng duyệt
Loại đơn: Nghỉ phép · Đăng ký OT · Đổi ca · Giải trình chấm công.

```mermaid
stateDiagram-v2
    [*] --> ChoDuyet: Nhân viên gửi đơn
    ChoDuyet --> TBPDaDuyet: TBP duyệt
    ChoDuyet --> TuChoi: TBP từ chối
    TBPDaDuyet --> DaDuyet: Không cần cấp 2
    TBPDaDuyet --> ChoGMDuyet: Vượt hạn mức (OT > 40h/tháng, nghỉ > 5 ngày...)
    ChoGMDuyet --> DaDuyet: GM/HR duyệt
    ChoGMDuyet --> TuChoi
    ChoDuyet --> DaHuy: NV hủy
    DaDuyet --> DaHuy: Hủy (trước kỳ chốt công)
    DaDuyet --> [*]
    TuChoi --> [*]
```
- Khi đơn nghỉ được duyệt: trừ số dư tạm (pending) ngay khi gửi, trừ thật khi duyệt, hoàn lại khi từ chối/hủy.
- Không cho gửi đơn vào kỳ đã chốt công.

### 6.4 Tăng ca (OT)
- TBP tạo **phiếu OT** cho NV (hoặc NV đăng ký) – ngày, giờ từ–đến, lý do (sự kiện, thiếu người…).
- Phân loại tự động theo ngày & giờ:

| Loại OT | Hệ số mặc định |
|---|---|
| Ngày thường | 150% |
| Ngày nghỉ hằng tuần (BO: T7, CN · Xoay ca: ngày OFF theo lịch) | 200% |
| Ngày lễ Tết | 300% (chưa gồm lương ngày lễ) |
| OT ban đêm | Hệ số OT tương ứng + 30% + 20% × đơn giá giờ ngày |
| Làm ca đêm trong giờ chuẩn | +30% đơn giá giờ |

- Kiểm tra trần theo luật hiện hành: **40h/tháng, 200h/năm** → vượt trần thì **chặn** tạo phiếu OT; từ 80% trần cảnh báo và cần GM duyệt.
- Nhóm **Xoay ca**: ngày nghỉ hằng tuần là **ngày OFF theo lịch xoay vòng**, không cố định Chủ nhật. Nhóm **BO**: T7, CN.
- Giờ OT là giờ làm **vượt giờ chuẩn của ca/ngày** theo nhóm lao động (BO 8h/ngày T2–T6; Xoay ca theo độ dài ca được phân).

### 6.5 Quy đổi OT → nghỉ bù
- Mỗi phiếu OT chọn **Trả tiền** hoặc **Quy đổi nghỉ bù** (NV chọn, TBP duyệt).
- Quy đổi: giờ OT × hệ số quy đổi (mặc định 1:1 theo giờ, cấu hình được) → cộng vào **quỹ nghỉ bù (giờ)**.
- Làm ngày lễ: mặc định trả tiền 300%, có thể cấu hình cho phép nghỉ bù 1 ngày + trả phần chênh.
- Nghỉ việc còn quỹ nghỉ bù chưa dùng → thanh toán tiền OT tương ứng vào lương cuối.
- Quỹ nghỉ bù có **hạn sử dụng** (vd. 3 tháng); hết hạn chưa nghỉ → tự động chuyển thành tiền OT ở kỳ lương kế tiếp (đảm bảo quyền lợi NLĐ).

### 6.6 Số dư
- Sổ cái `SoDuNghi` dạng **bút toán** (cộng/trừ, nguồn, ngày hiệu lực) thay vì một con số → kiểm toán được.
- NV xem: phép năm được hưởng / đã dùng / chờ duyệt / còn lại; nghỉ bù còn lại & ngày hết hạn.

---

## 7. Phân hệ 5 – Tính lương, Bảo hiểm & Thuế

### 7.1 Kỳ lương & quy trình
```mermaid
flowchart LR
    A[Chốt công kỳ] --> B[Nhập biến động:<br/>thưởng, phạt, SVC, tạm ứng]
    B --> C[Chạy tính lương<br/>trạng thái Nháp]
    C --> D{Kế toán kiểm tra}
    D -- Sai --> B
    D -- Đúng --> E[GM duyệt]
    E --> F[Khóa bảng lương]
    F --> G[Phiếu lương cho NV<br/>+ File chi trả ngân hàng]
```
- **Kỳ lương: từ ngày 01 đến ngày cuối cùng của tháng dương lịch** (trùng kỳ chốt công). Một kỳ lương/tháng, không tạm ứng giữa kỳ tự động.
- Bảng lương `Nhap` cho phép **tính lại** bao nhiêu lần tùy ý; `DaKhoa` thì bất biến – điều chỉnh sai sót qua khoản **truy thu/truy lĩnh** ở kỳ sau.
- Lưu **snapshot** tham số (hệ số, tỷ lệ BH, biểu thuế, lương HĐ) vào từng dòng lương để tái hiện kết quả.

### 7.2 Công thức (nhân viên lương tháng)

**Ngày công chuẩn** = số ngày làm việc thực tế theo lịch của tháng, phụ thuộc nhóm lao động:

| Nhóm | Giờ chuẩn | Ngày công chuẩn của tháng | Ví dụ 12/2026 (31 ngày, 4 CN) |
|---|---|---|---|
| BO | 40h/tuần, 8h/ngày | Số ngày **T2–T6** trong tháng (ngày lễ rơi vào T2–T6 vẫn tính là ngày công hưởng lương) | 23 |
| Xoay ca | 48h/tuần, 8h/ngày | **Số ngày trong tháng − số Chủ nhật** (quy ước 6 ngày/tuần; ngày OFF thực tế xoay vòng không ảnh hưởng công chuẩn) | 27 |

```
DonGiaNgay   = LuongCoBan / NgayCongChuan(nhóm lao động, tháng)
DonGiaGio    = DonGiaNgay / 8

LuongThoiGian = DonGiaNgay × (CongThucTe + CongPhepNam + CongNghiBu + CongNghiLe + CongViecRiengCoLuong)
                (nếu tăng lương giữa kỳ: tách theo từng đoạn ngày hiệu lực)
TienOT        = Σ GioOT_loai × DonGiaGio × HeSo_loai
PhuCapDem     = GioDem × DonGiaGio × 30%
PhuCap        = Σ phụ cấp HĐ (theo tháng, hoặc theo ngày công thực tế nếu cấu hình)
PhuCapAnUong  = trả bằng tiền, **cộng vào lương** hằng tháng (theo ngày công thực tế × mức/ngày, hoặc khoán tháng – cấu hình)
ServiceCharge = (QuySVC_thang / TongDiem) × DiemCaNhan      — CHỈ nhân viên nhóm Xoay ca thuộc bộ phận có cờ HuongSVC
                DiemCaNhan = HeSoDiemCapBac × (NgayCongThucTe / NgayCongChuan)
                TongDiem   = Σ DiemCaNhan của mọi NV đủ điều kiện
TienPhepThanhToan = DonGiaNgay × phép năm chưa nghỉ khi NGHỈ VIỆC
                  + tiền OT của giờ nghỉ bù hết hạn / còn lại khi NGHỈ VIỆC
                    (phép tồn hết hạn 31/03 bị hủy, KHÔNG thanh toán)

TongThuNhap   = LuongThoiGian + TienOT + PhuCapDem + PhuCap + PhuCapAnUong + ServiceCharge + Thuong + TruyLinh + TienPhepThanhToan

KhauTruBH     = LuongDongBH × (8% + 1.5% + 1%)      (áp trần đóng BH; không đóng nếu nghỉ ≥ 14 ngày làm việc không lương trong tháng)
ThuNhapChiuThue = TongThuNhap − khoản miễn thuế (phần chênh OT so với lương giờ thường, phần phụ cấp ăn uống trong mức miễn – tham số cấu hình)
ThuNhapTinhThue = ThuNhapChiuThue − KhauTruBH − 15.500.000 − 6.200.000 × SoNguoiPhuThuoc   (giá trị theo bảng tham số hiệu lực)
ThueTNCN      = BieuLuyTien5Bac(ThuNhapTinhThue)   (§1.4; NV không HĐ / HĐ < 3 tháng: khấu trừ 10% nếu thu nhập ≥ ngưỡng và không có cam kết 08;
                NV không cư trú: 20% × ThuNhapChiuThue, không giảm trừ – §7.6)
DoanPhi       = LuongDongBH × tỷ lệ đoàn phí (≤ mức trần)   (chỉ đoàn viên công đoàn, khi bật cấu hình – §7.5)

ThucLinh      = TongThuNhap − KhauTruBH − ThueTNCN − DoanPhi − TamUng − Phat − TruyThu − KhoanKhauTruKhac
                (± TRUY_THU_THUE / HOAN_THUE từ quyết toán năm – §7.6)
```
- Nhân viên **lương giờ** (thời vụ/part-time): `LuongThoiGian = GioLamThucTe × DonGiaGioHD`.
- Đi muộn/về sớm: trừ theo phút thực tế (sau dung sai) hoặc theo khung phạt cấu hình.
- Làm tròn: tiền đến đơn vị đồng, giờ đến 2 chữ số thập phân; dùng kiểu `decimal(18,2)` toàn hệ thống.

### 7.3 Danh mục khoản lương
- Cấu hình **khoản thu nhập/khấu trừ** động: mã, tên, loại (thu nhập/khấu trừ), cờ chịu thuế, cờ tính BH, cách tính (cố định / theo công / nhập tay / công thức).
- Nhập biến động hàng loạt từ Excel (thưởng, phạt, tạm ứng).

### 7.4 Đầu ra
- Bảng lương tổng theo bộ phận; phiếu lương từng NV (xem trên web, xuất PDF).
- File chi trả ngân hàng (Excel/CSV theo mẫu ngân hàng).
- Báo cáo: quỹ lương theo bộ phận, chi phí OT, BH phải nộp (phần NLĐ + DN), thuế TNCN khấu trừ.
- Khóa bảng lương là **đầu vào** của danh sách đóng BH (§7.5) và tờ khai khấu trừ thuế (§7.6).

### 7.5 Bảo hiểm xã hội
**a) Biến động BHXH** (`BienDongBaoHiem`) – sổ sự kiện, mỗi dòng là một dòng của danh sách D02-LT. Hệ thống **tự sinh** từ sự kiện nghiệp vụ, HR rà soát rồi đưa vào hồ sơ kê khai:

| Sự kiện nguồn | Phương án (`PhuongAnBaoHiem`) |
|---|---|
| Kích hoạt HĐ có đóng BH (thử việc: theo tham số – xem §11.2) | Tăng mới |
| Quyết định / phụ lục làm đổi lương đóng BH hoặc chức danh | Điều chỉnh mức đóng · Điều chỉnh chức danh |
| Đơn nghỉ thai sản được duyệt | Tạm dừng – thai sản |
| Nghỉ không lương ≥ 14 ngày làm việc trong tháng | Tạm dừng – không lương |
| Nghỉ ốm ≥ 14 ngày làm việc trong tháng | Tạm dừng – ốm đau |
| Đi làm lại sau tạm dừng | Tăng lại |
| Nghỉ việc / chấm dứt HĐ | Giảm (báo giảm, chốt sổ) |
| Kê khai sai/chậm phát hiện sau | Truy thu · Thoái thu |

- Thông tin: NV, phương án, từ tháng – đến tháng, lương đóng cũ/mới, chức danh mới, **nguồn** (quyết định / HĐ / phụ lục / đơn nghỉ), hồ sơ kê khai, trạng thái `ChoKeKhai → DaKeKhai → DaXacNhan` (· `DaHuy`).
- Mã phương án xuất file theo mẫu hiện hành – **cấu hình được** (bảng ánh xạ enum → mã).
- Biến động phát sinh trong tháng phải kê khai **trong tháng**; Dashboard HR cảnh báo biến động còn `ChoKeKhai`. Trạng thái tham gia BH trên hồ sơ NV (§3.3) cập nhật khi biến động được xác nhận.

**b) Danh sách đóng BH hằng tháng** (`BangDongBaoHiem` + chi tiết) – lập sau khi **khóa bảng lương**, mỗi kỳ một bảng:
- Mỗi NV: lương đóng BH (đã áp trần) và phân rã theo quỹ – NLĐ: BHXH 8% · BHYT 1,5% · BHTN 1% · **đoàn phí** (đoàn viên, nếu bật); DN: hưu trí-tử tuất 14% · ốm đau-thai sản 3% · TNLĐ-BNN 0,5% · BHYT 3% · BHTN 1% · **KPCĐ 2%** (nếu bật); điều chỉnh truy thu (+)/thoái thu (−); snapshot tỷ lệ.
- Tổng NLĐ, tổng DN, tổng phải nộp → nhập **số đã nộp, ngày nộp** và **số theo thông báo C12-TS** của cơ quan BHXH → hệ thống tính **chênh lệch** và đánh dấu cần giải trình.
- Bảng đã nộp là bất biến; sai sót xử lý bằng biến động truy thu/thoái thu ở kỳ sau.

**c) Hồ sơ hưởng chế độ** (`HoSoHuongCheDo`) – ốm đau, thai sản, dưỡng sức phục hồi sức khỏe:
- Liên kết **đơn nghỉ đã duyệt**, từ – đến, số ngày, **số seri giấy chứng nhận nghỉ hưởng BHXH**.
- Gom vào danh sách đề nghị (mẫu 01B-HSB) theo đợt; theo dõi số tiền đề nghị, **số được duyệt**, ngày cơ quan BHXH chi trả, **đã chi lại cho NLĐ** chưa (chi qua bảng lương hoặc chi riêng).

**d) Đầu ra**: Excel theo mẫu cấu hình được – TK1-TS (xuất từ hồ sơ NV), D02-LT, 01B-HSB, danh sách đóng BH tháng; NV xem quá trình đóng BH của mình. Gửi điện tử trực tiếp: **ngoài phạm vi** (§1.2).

### 7.6 Thuế TNCN
- **Hồ sơ thuế của NV**: tình trạng cư trú (§3.3 – không cư trú: 20% toàn phần, không giảm trừ); người phụ thuộc có trạng thái đăng ký (§3.3) – đăng ký NPT theo lô mẫu 07/ĐK-NPT-TNCN (một hồ sơ kê khai, nhiều NPT).
- **Hồ sơ thuế năm** (`HoSoThueNam`, mỗi NV/năm): **ủy quyền quyết toán** (08/UQ-QTT-TNCN) + ngày; **cam kết 08/CK-TNCN** (không khấu trừ 10% với HĐ < 3 tháng khi tổng thu nhập năm dưới ngưỡng) + ngày; tài liệu đính kèm.
- **Tờ khai khấu trừ 05/KK-TNCN**: kỳ **tháng hoặc quý** (tham số, theo quy mô doanh thu của khách sạn); chỉ tiêu tự tổng hợp từ **bảng lương đã khóa** trong kỳ – tổng số lao động, số cá nhân cư trú/không cư trú, tổng thu nhập chịu thuế, thu nhập thuộc diện khấu trừ, số thuế đã khấu trừ; có **tờ khai bổ sung** (lần 1, 2…).
- **Quyết toán năm 05/QTT-TNCN** (`QuyetToanThueChiTiet` mỗi NV một dòng): bảng kê 05-1 (biểu lũy tiến) / 05-2 (toàn phần), 05-3 (NPT); tổng TNCT năm, miễn thuế, số tháng giảm trừ bản thân, số NPT & tổng giảm trừ gia cảnh, BH, thu nhập tính thuế, **thuế phải nộp cả năm**, thuế đã khấu trừ, **chênh lệch** (+ nộp thêm / − hoàn).
  - Chỉ quyết toán thay cho NV **đã ủy quyền** và đủ điều kiện; NV còn lại chỉ kê khai trong bảng kê thu nhập.
  - Chênh lệch đưa vào **kỳ lương xử lý** qua khoản `TRUY_THU_THUE` / `HOAN_THUE`.
  - Hạn nộp mặc định **31/03 năm sau** (tham số); Dashboard nhắc trước 30 ngày.
- **Chứng từ khấu trừ thuế TNCN** (điện tử): cấp theo yêu cầu NV hoặc khi nghỉ việc – mẫu số, ký hiệu, số (cấp khi phát hành, duy nhất theo ký hiệu), năm, từ tháng – đến tháng, TNCT, số thuế đã khấu trừ; trạng thái `Nhap → DaPhatHanh` · `DaHuy`.
- **Đầu ra**: Excel theo mẫu (XML chuẩn HTKK – giai đoạn sau) để nhập HTKK/eTax; NV xem chứng từ & kết quả quyết toán của mình.

### 7.7 Báo cáo lao động & hồ sơ kê khai
- **Hồ sơ kê khai** (`HoSoKeKhai`) – khung chung cho mọi hồ sơ nộp cơ quan nhà nước: BHXH biến động (D02-LT), hưởng chế độ (01B-HSB), thuế khấu trừ (05/KK), quyết toán (05/QTT), đăng ký NPT (07/ĐK-NPT), báo cáo lao động 6 tháng / năm.
  - Kỳ: năm + tháng **hoặc** quý (hoặc cả năm), từ ngày – đến ngày, **lần bổ sung** (0 = chính thức). Duy nhất theo (loại, năm, tháng, quý, lần bổ sung).
  - Vòng đời: `Nhap → DaChot → DaXuatFile → DaNop → DaCoKetQua` · `BiTraLai`; lưu ngày nộp, mã tiếp nhận, kết quả, file đã nộp, file kết quả, **snapshot số liệu tổng hợp (JSON)**.
  - Hồ sơ đã nộp là **bất biến** – sửa bằng hồ sơ bổ sung.
- **Báo cáo tình hình thay đổi lao động** 6 tháng (trước 05/6) và năm (trước 05/12) – nơi nhận theo phân cấp hiện hành (Sở Nội vụ): tổng hợp từ `NhanVien`, `HopDong`, `LichSuCongTac` – lao động đầu kỳ, tăng, giảm (theo lý do), cuối kỳ; cơ cấu theo giới tính, trình độ, loại HĐ, nhóm công việc. Lưu bản đã nộp vào hồ sơ kê khai để giữ đúng số liệu tại thời điểm nộp.

---

## 8. Mô hình dữ liệu (ERD mức logic)

```mermaid
erDiagram
    NguoiDung ||--o{ RefreshToken : phathanh
    NguoiDung }o--o{ VaiTro : co
    NguoiDung |o--o| NhanVien : lienket
    NguoiDung |o--o{ NhatKyDangNhap : ghi
    VaiTro ||--o{ VaiTroQuyen : gom
    Quyen ||--o{ VaiTroQuyen : cap
    LoaiDanhMuc ||--o{ DanhMuc : gom
    DanhMuc ||--o{ NhanVien : "dan toc, ton giao, quoc tich, hoc van, ngan hang, ly do nghi"
    DanhMuc ||--o{ NguoiPhuThuoc : "quan he"
    TinhThanh |o--o{ TinhThanh : "sap nhap vao"
    TinhThanh |o--o{ NhanVien : "noi sinh, que quan"
    TinhThanh |o--o{ HoSoTuyenDung : "noi sinh, que quan"

    BoPhan ||--o{ PhieuNhuCauTuyenDung : "de xuat"
    ChucDanh ||--o{ PhieuNhuCauTuyenDung : "vi tri"
    PhieuNhuCauTuyenDung ||--o{ HoSoTuyenDung : "ung tuyen"
    DanhMuc ||--o{ HoSoTuyenDung : "nguon, ly do khong tuyen"
    HoSoTuyenDung ||--o{ PhongVanUngVien : "phong van"
    HoSoTuyenDung ||--o{ LichSuXuLyTuyenDung : "lich su"
    PhieuNhuCauTuyenDung ||--o{ LichSuXuLyTuyenDung : "lich su"
    HoSoTuyenDung |o--o| NhanVien : "tiep nhan thanh"
    HoSoTuyenDung |o--o| QuyetDinhNhanSu : "QD tiep nhan"
    BoPhan ||--o{ BoPhan : "cha-con"
    BoPhan ||--o{ ChucDanh : co
    BoPhan ||--o{ NhanVien : gom
    ChucDanh ||--o{ NhanVien : giu
    CapBac ||--o{ NhanVien : xep
    NhanVien ||--o{ NguoiPhuThuoc : co
    NhanVien ||--o{ ChungChi : co
    NhanVien ||--o{ TaiLieu : dinhkem
    NhanVien ||--o{ LichSuCongTac : co
    NhanVien ||--o{ HopDong : ky
    HopDong ||--o{ PhuLucHopDong : co
    HopDong ||--o{ HopDongPhuCap : co
    LoaiPhuCap ||--o{ HopDongPhuCap : loai

    Ca ||--o{ CaDoanGio : gom
    MauXoayVong ||--o{ MauXoayVongChiTiet : gom
    Ca ||--o{ MauXoayVongChiTiet : dung
    Kip }o--|| MauXoayVong : ap
    NhanVien }o--o| Kip : thuoc
    NhanVien ||--o{ LichLamViec : duocphan
    Ca ||--o{ LichLamViec : la
    BoPhan ||--o{ DinhBien : yeucau
    NhanVien ||--o{ LogChamCong : quet
    LichLamViec ||--o| NgayCong : ketqua

    NhanVien ||--o{ DonTu : gui
    DonTu ||--o{ LichSuDuyet : qua
    NhanVien ||--o{ PhieuOT : co
    NhanVien ||--o{ SoDuNghi : butoan
    NgayLe }o--o{ LichLamViec : anhhuong

    KyLuong ||--o{ BangCong : tonghop
    NhanVien ||--o{ BangCong : co
    KyLuong ||--o{ BangLuong : co
    BangLuong ||--o{ BangLuongChiTiet : gom
    NhanVien ||--o{ BangLuongChiTiet : nhan
    BangLuongChiTiet ||--o{ KhoanLuongDong : gom
    KhoanLuong ||--o{ KhoanLuongDong : loai
    ThamSoHeThong }o--|| ThamSoHeThong : "theo NgayHieuLuc"
    BieuThueTNCN }o--|| BieuThueTNCN : "theo NgayHieuLuc"

    NhanVien ||--o{ QuyetDinhNhanSu : nhan
    QuyetDinhNhanSu ||--o{ QuyetDinhPhuCap : gom
    LoaiPhuCap ||--o{ QuyetDinhPhuCap : loai
    ChucVu ||--o{ QuyetDinhNhanSu : "bo nhiem"
    ChucVu ||--o{ BoNhiemChucVu : giu
    NhanVien ||--o{ BoNhiemChucVu : "nhiem ky"
    QuyetDinhNhanSu ||--o{ BoNhiemChucVu : "bo nhiem / mien nhiem"
    QuyetDinhNhanSu |o--o{ LichSuCongTac : "can cu"
    QuyetDinhNhanSu |o--o{ PhuLucHopDong : sinh

    NhanVien ||--o{ BienDongBaoHiem : phatsinh
    QuyetDinhNhanSu |o--o{ BienDongBaoHiem : nguon
    HopDong |o--o{ BienDongBaoHiem : nguon
    DonTu |o--o{ BienDongBaoHiem : nguon
    HoSoKeKhai |o--o{ BienDongBaoHiem : kekhai
    KyLuong ||--o| BangDongBaoHiem : co
    BangDongBaoHiem ||--o{ BangDongBaoHiemChiTiet : gom
    NhanVien ||--o{ HoSoHuongCheDo : huong
    HoSoKeKhai |o--o{ HoSoHuongCheDo : "01B-HSB"

    NhanVien ||--o{ HoSoThueNam : "uy quyen, cam ket"
    HoSoKeKhai ||--o{ QuyetToanThueChiTiet : "05/QTT"
    NhanVien ||--o{ QuyetToanThueChiTiet : co
    NhanVien ||--o{ ChungTuKhauTruThue : nhan
    HoSoKeKhai |o--o{ NguoiPhuThuoc : "07/DK-NPT"
```

**Quy ước chung cho mọi entity**: khóa `Id` (int identity; `Guid` cho bảng log lớn nếu cần), audit `NgayTao`, `NguoiTao`, `NgayCapNhat`, `NguoiCapNhat`, `DaXoa` (soft delete), `RowVersion` (optimistic concurrency cho lịch ca & bảng lương). Tên bảng/cột tiếng Việt không dấu, PascalCase. Tiền: `decimal(18,2)`; ngày: `date`; thời điểm: `datetime2`; giờ trong ca: `time`.

---

## 9. Thiết kế GraphQL (HotChocolate)

### 9.1 Quy ước
- Tên Query/Mutation **tiếng Việt không dấu, camelCase, theo nghiệp vụ**.
- Mutation nhận **một input** `XxxInput`, trả về **payload** `XxxPayload { ketQua, loi: [LoiNghiepVu!]! }` (lỗi nghiệp vụ trả trong payload, không throw).
- Danh sách lớn dùng **cursor pagination** + `[UseFiltering]`, `[UseSorting]`.
- **Kiểu ngày giờ** (tránh mismatch FE/BE):
  | C# | GraphQL | Frontend TS |
  |---|---|---|
  | `DateOnly` | `Date` (`"2026-12-17"`; HotChocolate 16 đặt tên scalar là **`LocalDate`** – FE khai báo theo tên này) | `string` (không `new Date()` để tránh lệch múi giờ) |
  | `DateTime` / `DateTimeOffset` | `DateTime` (ISO 8601 có offset) | `string` → parse khi hiển thị |
  | `TimeOnly` | `LocalTime` (`"06:00:00"`) | `string` |
  | `decimal` | `Decimal` | `number` (hiển thị qua formatter) |
- Field non-nullable (`!`) chỉ khi cột DB `NOT NULL`; dùng `graphql-codegen` sinh type TS từ schema để FE luôn khớp BE.

### 9.2 Danh sách chính
| Phân hệ | Query | Mutation |
|---|---|---|
| Hệ thống & xác thực | `phienBanHeThong`, `toi` (gồm `vaiTro`, `vaiTroHienThi`, `nhomGiaoDien`, `quyen { ma phamVi }`, `batBuocDoiMatKhau`, `nhanVienId`, `tenBoPhan`) | `dangNhap`, `lamMoiToken`, `dangXuat`, `doiMatKhau` |
| Dashboard | `tongQuanDashboard { kpiNhanSu, canhBaoHopDong, hangChoDuyet }` | – |
| Bộ phận | `danhSachBoPhan`, `cayBoPhan`, `danhSachChucDanh` | `taoBoPhan`, `capNhatBoPhan`, `taoChucDanh` |
| Nhân viên | `danhSachNhanVien`, `chiTietNhanVien`, `hoSoCuaToi`, `chungChiSapHetHan` | `taoNhanVien`, `capNhatNhanVien`, `dieuChuyenNhanVien`, `choNghiViec`, `themNguoiPhuThuoc` |
| Tuyển dụng | `danhSachPhieuNhuCauTuyenDung`, `chiTietPhieuNhuCauTuyenDung`, `danhSachHoSoTuyenDung` (lọc theo phiếu/trạng thái), `chiTietHoSoTuyenDung`, `kiemTraTrungUngVien(soCCCD, soDienThoai, email)`, `baoCaoTuyenDung` | `taoPhieuNhuCauTuyenDung`, `capNhatPhieuNhuCauTuyenDung`, `guiPhieuNhuCauTuyenDung`, `thamDinhPhieuNhuCauTuyenDung`, `duyetPhieuNhuCauTuyenDung`, `tuChoiPhieuNhuCauTuyenDung`, `dongPhieuNhuCauTuyenDung`, `taoHoSoTuyenDung`, `capNhatHoSoTuyenDung`, `chuyenTrangThaiHoSoTuyenDung`, `datLichPhongVan`, `ghiKetQuaPhongVan`, `taoDeNghiTuyenDung`, `duyetDeNghiTuyenDung`, `ghiNhanPhanHoiDeNghi`, `tiepNhanUngVien`, `huyTiepNhanUngVien` |
| Hợp đồng | `danhSachHopDong`, `hopDongSapHetHan`, `luongApDungTheoNgay` | `taoHopDongLaoDong`, `kichHoatHopDong`, `taoPhuLucHopDong`, `chamDutHopDong` |
| Ca & lịch | `danhSachCa`, `danhSachMauXoayVong`, `lichLamViecBoPhan(boPhanId, tuNgay, denNgay)`, `lichCuaToi`, `kiemTraDinhBien` | `taoCa`, `taoMauXoayVong`, `ganKipNhanVien`, `sinhLichTheoMau`, `phanCaNhanVien`, `congBoLich`, `deNghiDoiCa`, `duyetDoiCa` |
| Chấm công | `bangChamCongNgay`, `bangCongThang`, `congCuaToi` | `importLogChamCong`, `nhapChamCongThuCong`, `xacNhanBangCongBoPhan`, `chotBangCong`, `moKhoaBangCong` |
| Nghỉ & OT | `soDuNghiCuaToi`, `soDuNghiNhanVien`, `donChoDuyet`, `danhSachPhieuOT` | `guiDonNghiPhep`, `duyetDon`, `tuChoiDon`, `huyDon`, `taoPhieuOT`, `quyDoiOTSangNghiBu`, `capPhepNam` |
| Lương | `danhSachKyLuong`, `bangLuong(kyLuongId)`, `phieuLuongCuaToi`, `baoCaoQuyLuong` | `taoKyLuong`, `nhapBienDongLuong`, `tinhLuongThang`, `duyetBangLuong`, `khoaBangLuong`, `xuatFileChiTra` |
| Cấu hình | `thamSoHeThong`, `bieuThueTNCN`, `danhSachNgayLe` | `capNhatThamSo`, `capNhatBieuThue`, `taoNgayLe` |
| Tài khoản & phân quyền | `danhSachTaiKhoan`, `danhSachVaiTro`, `danhSachQuyen`, `maTranQuyen(vaiTroId)`, `nhatKyDangNhap` | `taoTaiKhoan`, `capNhatTaiKhoan`, `khoaTaiKhoan`, `moKhoaTaiKhoan`, `datLaiMatKhau`, `doiMatKhau`, `ganVaiTro`, `taoVaiTro`, `capNhatVaiTro`, `capNhatQuyenVaiTro` |
| Danh mục | `danhSachLoaiDanhMuc`, `danhMucTheoLoai(maLoai)`, `danhSachTinhThanh(baoGomDaSapNhap)` | `taoDanhMuc`, `capNhatDanhMuc`, `ngungDanhMuc`, `capNhatTinhThanh` |
| Quyết định & chức vụ | `danhSachQuyetDinh`, `chiTietQuyetDinh`, `danhSachChucVu`, `nhiemKyChucVu(boPhanId)`, `quyetDinhCuaToi` | `taoQuyetDinh`, `capNhatQuyetDinh`, `kyQuyetDinh`, `apDungQuyetDinh`, `huyQuyetDinh`, `taoChucVu` |
| Bảo hiểm xã hội | `bienDongBaoHiemChoKeKhai`, `bangDongBaoHiem(kyLuongId)`, `hoSoHuongCheDo`, `quaTrinhDongBaoHiemCuaToi` | `taoBienDongBaoHiem`, `lapBangDongBaoHiem`, `doiChieuC12`, `taoHoSoHuongCheDo`, `ghiNhanChiTraCheDo` |
| Thuế TNCN | `toKhaiKhauTruThue(nam, thang, quy)`, `quyetToanThueNam(nam)`, `chungTuKhauTruCuaToi`, `hoSoThueNam` | `capNhatHoSoThueNam`, `lapQuyetToanThue`, `phatHanhChungTuKhauTru`, `huyChungTuKhauTru`, `dangKyNguoiPhuThuoc` |
| Hồ sơ kê khai | `danhSachHoSoKeKhai`, `chiTietHoSoKeKhai`, `baoCaoTinhHinhLaoDong(nam, ky)` | `lapHoSoKeKhai`, `chotHoSoKeKhai`, `xuatFileKeKhai`, `ghiNhanNopHoSo`, `ghiNhanKetQuaHoSo`, `lapHoSoBoSung` |

---

## 10. Yêu cầu phi chức năng
- **Bảo mật**: đăng nhập JWT (access + refresh token), mật khẩu băm (ASP.NET Identity), phân quyền vai trò + phạm vi bộ phận; ẩn/mã hóa dữ liệu nhạy cảm (CCCD, STK, lương) với người không có quyền; GraphQL giới hạn độ sâu & độ phức tạp truy vấn, tắt introspection ở production.
- **Dữ liệu cá nhân ứng viên**: chỉ lưu khi ứng viên đồng ý; hồ sơ không trúng tuyển tự ẩn danh hóa sau thời hạn cấu hình (§3.7.5); tệp CV/giấy tờ ứng viên lưu tách thư mục, chỉ người có `TUYEN_DUNG.XEM` tải được.
- **Audit log**: ghi mọi thay đổi trên hồ sơ, **hồ sơ tuyển dụng & tiếp nhận**, hợp đồng, chấm công thủ công, bảng lương (ai, khi nào, giá trị cũ/mới).
- **Toàn vẹn**: optimistic concurrency (`RowVersion`); transaction khi chốt công/tính lương; kỳ đã khóa là bất biến.
- **Hiệu năng**: tính lương 500 NV < 30 giây; lịch ca tháng một bộ phận tải < 2 giây; DataLoader chống N+1.
- **Múi giờ**: lưu thời điểm theo UTC (`datetimeoffset`/`datetime2` UTC), hiển thị theo `Asia/Ho_Chi_Minh`; ngày công/ca dùng `date` địa phương.
- **Sao lưu**: backup SQL Server hằng ngày, giữ 30 ngày; script schema & seed trong `/database`.
- **Khả dụng**: giao diện responsive (TBP/NV dùng điện thoại xem lịch, duyệt đơn); tiếng Việt, định dạng số `1.234.567 ₫`, ngày `dd/MM/yyyy`.
- **Kiểm thử**: unit test bắt buộc cho engine tính ca, tính OT, tính thuế, tính lương (bộ test case mẫu do Kế toán xác nhận).

---

## 11. Quyết định nghiệp vụ đã chốt & câu hỏi còn mở

### 11.1 Đã chốt (2026-12-17)
| # | Chủ đề | Quyết định | Mục áp dụng |
|---|---|---|---|
| 1 | Ngày công chuẩn | Theo số ngày làm việc thực tế của tháng; 2 nhóm: **BO 40h/tuần** (T2–T6), **Xoay ca 48h/tuần** (tháng − số CN) | §1.3, §3.4, §7.2 |
| 2 | Thuế TNCN & giảm trừ | Theo luật hiện hành: biểu 5 bậc, giảm trừ 15,5tr / 6,2tr | §1.4, §7.2 |
| 3 | Trần OT | Theo luật hiện hành: 40h/tháng, 200h/năm | §1.4, §6.4 |
| 4 | Service charge | Chỉ nhân viên **Xoay ca** thuộc **FO, F&B, An ninh, HK** | §3.1, §7.2 |
| 5 | Phép tồn | Dùng đến hết **31/03 năm sau**, hết hạn **tự hủy, không quy đổi tiền** | §6.2 |
| 6 | Nguồn chấm công | Phase này: **import file Excel** theo mẫu chuẩn | §5.5 |
| 7 | Phụ cấp ăn uống | Trả bằng tiền, **tính vào lương** | §7.2 |
| 8 | Kỳ lương | **01 → ngày cuối tháng dương lịch** | §1.3, §7.1 |
| 9 | Quy mô | **Một khách sạn duy nhất**, chưa cần đa chi nhánh | §1.2, §8 |
| 10 | Danh mục | **Bảng chung** `LoaiDanhMuc` + `DanhMuc` cho danh mục đơn giản; NV có dân tộc, tôn giáo, quốc tịch, trình độ học vấn, tình trạng hôn nhân, nơi sinh, quê quán (nơi sinh/quê quán theo #19) | §3.3, §3.5 |
| 11 | Phân quyền | **Phân quyền động** (vai trò ↔ quyền + phạm vi dữ liệu), 6 vai trò hệ thống cố định; bảng Identity đổi tên tiếng Việt | §2, §2.4 |
| 12 | Quyết định nhân sự | Mọi thay đổi chức vụ/lương/công tác đi qua **quyết định** → tự sinh phụ lục, phụ cấp, biến động BHXH; chức vụ tách khỏi chức danh | §3.6 |
| 13 | Kê khai BHXH/thuế | Lập & lưu hồ sơ, xuất **Excel theo mẫu cấu hình được**; XML và gửi điện tử để sau | §1.2, §7.5–§7.7 |
| 14 | Công đoàn | Có KPCĐ 2% (DN) và đoàn phí (NLĐ) – **cấu hình bật/tắt** | §1.4, §7.5 |
| 15 | Chế độ BHXH | Quản lý hồ sơ hưởng ốm đau, thai sản, dưỡng sức (01B-HSB) và theo dõi chi trả | §7.5 |
| 16 | Menu & điều hướng | Menu và route guard theo **mã quyền + phạm vi** (quyền nằm trong token, trả qua `toi`); nhóm giao diện chỉ quyết định bố cục Dashboard | §2.1, §2.5 |
| 17 | Bảo mật đăng nhập (Module 0) | Ghi nhật ký đăng nhập, bắt buộc đổi mật khẩu + `doiMatKhau`, nhóm giao diện đọc từ bảng `VaiTro` – làm ngay trong Module 0 (trước M2) | §2.2, §2.4 |
| 18 | Tuyển dụng (2026-12-18) | Đưa vào MVP (M2): phiếu nhu cầu tuyển dụng có duyệt (TBP → HR thẩm định → GM duyệt); **hồ sơ tuyển dụng là bảng riêng** chứa thông tin nhân sự ban đầu; ứng viên nhận việc → HR bấm *Tiếp nhận* → hệ thống **tự tạo `NhanVien`** đầy đủ thông tin + quyết định tiếp nhận nháp (+ HĐ thử việc nháp từ M3) | §1.2, §3.4, §3.7 |
| 19 | Nơi sinh / quê quán (2026-12-18) | Liên kết **danh mục `TinhThanh`** (bảng riêng, 34 đơn vị hiện hành + 29 tên cũ trỏ đơn vị sáp nhập) + chi tiết dạng văn bản; áp dụng cho cả `NhanVien` và `HoSoTuyenDung` | §3.3, §3.5 |

### 11.2 Còn mở (mục 1–8: trả lời trước M4–M6; mục 9–13: đã tạm áp dụng phương án mặc định để thiết kế M2, chờ HR xác nhận trước nghiệm thu M2.11)
1. Bếp có thuộc "F&B" trong quy tắc service charge không? (Seed hiện tại: Bếp **không** hưởng SVC.)
2. Khách sạn thuộc **vùng lương tối thiểu** nào (I–IV)?
3. Phụ cấp ăn uống: mức/ngày hay khoán tháng? Áp dụng mức miễn thuế TNCN cho tiền ăn giữa ca hay tính toàn bộ vào thu nhập chịu thuế? Có tính vào lương đóng BH không?
4. Hệ số điểm service charge theo cấp bậc (bảng điểm cụ thể).
5. **Mẫu biểu hiện hành** (trước M6): HR/Kế toán xác nhận phiên bản TK1-TS, D02-LT, 01B-HSB, 05/KK, 05/QTT, 07/ĐK-NPT và mẫu báo cáo lao động đang áp dụng; cung cấp file mẫu Excel của phần mềm kê khai đang dùng.
6. HĐ **thử việc** có đóng BH không (chính sách nội bộ / theo luật hiện hành)? Seed tạm: **không** sinh biến động tăng mới cho HĐ thử việc.
7. Khách sạn kê khai thuế TNCN theo **tháng hay quý**? Đã có tổ chức công đoàn cơ sở chưa (bật KPCĐ/đoàn phí)? Tỷ lệ & trần đoàn phí?
8. Thẩm quyền ký quyết định: chỉ GM, hay ủy quyền thêm (vd. Giám đốc nhân sự ký quyết định cấp nhân viên)?
9. **Cấp duyệt phiếu nhu cầu tuyển dụng**: luôn qua GM, hay phiếu **thay thế người nghỉ việc** (không tăng nhân lực) chỉ cần HR duyệt? Seed tạm: luôn qua GM. → **Tạm áp dụng (2026-12-18) – chờ HR xác nhận**: mọi phiếu đều qua GM duyệt.
10. **Tái tuyển** nhân viên cũ (CCCD trùng NV đã nghỉ việc): dùng lại hồ sơ NV cũ (giữ mã NV, nối tiếp lịch sử công tác) hay tạo hồ sơ mới? Đề xuất: **dùng lại hồ sơ cũ**, cập nhật thông tin mới, ngày vào làm mới, ghi lịch sử. → **Tạm áp dụng (2026-12-18) – chờ HR xác nhận**: dùng lại hồ sơ NV cũ (giữ mã NV), ghi `LichSuCongTac` loại *tái tuyển*, gợi ý mở lại tài khoản nếu có (§3.7.4).
11. **Thời hạn lưu hồ sơ ứng viên** không trúng tuyển trước khi ẩn danh hóa: 12 tháng (mặc định) hay khác? Có cần kho ứng viên dự trữ không gắn phiếu nhu cầu không? → **Tạm áp dụng (2026-12-18) – chờ HR xác nhận**: 12 tháng rồi ẩn danh hóa; **không** có kho ứng viên dự trữ.
12. Nơi sinh / quê quán ghi theo **tên tỉnh trên giấy tờ** (cho chọn cả tên cũ, như đề xuất ở §3.5) hay quy đổi ngay sang tên hiện hành? Có liên kết `TinhThanh` cho **địa chỉ thường trú/tạm trú** và **nơi cấp CCCD** luôn không (phục vụ báo cáo lao động theo địa phương)? → **Tạm áp dụng (2026-12-18) – chờ HR xác nhận**: cho chọn cả tên tỉnh cũ; địa chỉ và nơi cấp CCCD **giữ dạng văn bản** ở M2.
13. Đánh giá phỏng vấn: dùng **bộ tiêu chí chung** hay bộ tiêu chí riêng theo bộ phận/chức danh (vd. Bếp chấm tay nghề, Lễ tân chấm ngoại ngữ)? → **Tạm áp dụng (2026-12-18) – chờ HR xác nhận**: một bộ tiêu chí chung, HR cấu hình được.
