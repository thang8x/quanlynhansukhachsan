# PRD – Hệ thống Quản lý Nhân sự Khách sạn (Hotel HR)

> Phiên bản: 0.15 (M6 – **Tính lương** chốt theo Q-M6, bộ thiết kế 01–07 và CR-M6-01 hình thức chi SVC – §7.1–§7.4, §11.1 #30) · 0.14 (M5 – **Ca xoay vòng & Chấm công** chốt theo Q-M5-01..27: lịch HC cho BO, nguồn lịch theo NV × ngày, engine ngày công, giải trình, chốt bảng công hợp nhất chốt kỳ đơn từ – §5, §6.0, §9.2, §11.1 #29) · Ngày: 2026-12-25
> Phiên bản trước: 0.13 (M4 – thêm **Kỳ phép năm**: HR chốt năm / chốt tồn, phép tồn còn lại quy đổi tiền thay vì hủy – §6.2, §6.6, §7.2, §9.2, §11.1 #5, #28) · Ngày: 2026-12-24
> 0.12 (Tách **Module 4 – Nghỉ phép, Nghỉ bù & Tăng ca** thành module riêng, làm trước Ca & Chấm công; viết lại §6 theo phân tích 4C; đánh số lại mốc M4–M7 – §1.4, §6, §7.2, §9.2, §11.1 #27) · Ngày: 2026-12-23
> 0.11: (Hợp đồng đợt 3E/3F – job hết hạn, cảnh báo HĐ quá hạn / sắp hết hạn / thử việc, xuất Excel, biến động BHXH từ HĐ (`Giam` chỉ qua QĐ thôi việc), dữ liệu mẫu, mẫu .docx chuẩn, E2E Playwright trên DB riêng – §4.4, §7.5, §11.1 #26) · Ngày: 2026-12-23
> 0.10: (Hợp đồng đợt 3D – chốt các điểm lệch khi triển khai: lương trên QĐ theo quyền xem lương, phụ lục từ QĐ phải in trước khi ký, ngày chấm dứt trong thời hạn HĐ, phụ lục / lương trên chi tiết HĐ – §3.6, §4.3, §4.4, §4.7, §11.1 #25) · Ngày: 2026-12-23
> 0.8: (Hợp đồng đợt 3C bản cơ bản: xác nhận ký **không cần bản scan** – tạm hoãn, kích hoạt tự động, ký trễ có cảnh báo – §4.2, §4.4, §4.5, §4.7) · Ngày: 2026-12-23
> 0.7: Hợp đồng: lương thỏa thuận = lương cơ bản + lương hiệu quả, đề xuất tăng lương – §4.2, §4.8; chốt quy tắc lập HĐ – §4.1, §4.4 – 2026-12-23
> 0.6: Hợp đồng – trình duyệt, mẫu văn bản & in trình ký, người ký đại diện (§4.5–§4.7) – 2026-12-21 · Thiết kế M2 chi tiết tại [`docs/module-2/`](module-2/README.md), M3 tại [`docs/module-3/`](module-3/README.md)
> 0.4: Tuyển dụng & tiếp nhận nhân viên mới (§3.7); danh mục tỉnh thành cho nơi sinh/quê quán (§3.5) – 2026-12-18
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
| **Tuyển dụng nội bộ**: phiếu nhu cầu tuyển dụng & phê duyệt, hồ sơ tuyển dụng (ứng viên), phỏng vấn, đề nghị tuyển dụng, **tiếp nhận ứng viên thành nhân viên**, phân tích ưu tiên và dự báo nhu cầu nhân lực theo mùa (§3.7.6) | Đăng tin lên kênh tuyển dụng bên ngoài, cổng ứng viên tự nộp hồ sơ online, thi tuyển trực tuyến, gửi thư mời tự động |
| **Tài khoản người dùng & phân quyền động** (vai trò, quyền, phạm vi dữ liệu) | Đăng nhập một lần (SSO), xác thực 2 lớp |
| **Quyết định nhân sự**: tiếp nhận, bổ nhiệm/miễn nhiệm, điều chuyển, thay đổi lương, khen thưởng/kỷ luật, thôi việc | Ký số quyết định |
| Hợp đồng lao động & phụ lục; **lương thỏa thuận** (lương cơ bản + lương hiệu quả) và **đề xuất tăng lương** dựa trên hệ số hiệu quả (§4.8) | Đánh giá KPI/hiệu suất chi tiết (bộ tiêu chí, chấm điểm) – hệ thống chỉ ghi nhận **hệ số hiệu quả tháng** (§4.8) |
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
- (v0.12 – M4, *theo luật – cần pháp chế xác nhận*) BLLĐ 2019 Đ.111 (nghỉ hằng tuần trùng ngày lễ ⇒ nghỉ bù ngày làm việc kế tiếp), Đ.112 (11 ngày lễ Tết), Đ.113 (phép 12 / 14 / 16 ngày, năm đầu tính tỷ lệ, thanh toán phép chưa nghỉ khi thôi việc), Đ.114 (thâm niên), Đ.115 (nghỉ việc riêng có lương 3 / 1 / 3 ngày, không lương 1 ngày); NĐ 145/2020 Đ.55 (đơn giá OT theo tiền lương thực trả; nghỉ bù thì trả phần chênh), Đ.57 (OT ban đêm), Đ.60 (giới hạn OT theo ngày), Đ.65 (thời gian tính hưởng phép), Đ.66 (phép năm đầu: tháng đủ ≥ ½ ngày làm việc, làm tròn ≥ 0,5). Chi tiết §6.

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
- Bổ sung cảnh báo (khi M7 hoàn thành): biến động BHXH chưa đưa vào hồ sơ trong tháng; hạn nộp tờ khai thuế/quyết toán; quyết định đã ký chờ áp dụng.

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
| Thay đổi lương/phụ cấp | Lương cơ bản, lương hiệu quả *(v0.9)*, lương đóng BH, danh sách phụ cấp (tiền hoặc % – v0.9) | Phụ lục HĐ + phụ cấp; biến động BHXH điều chỉnh |
| Khen thưởng · Kỷ luật | Nội dung, số tiền (nếu có) | Lưu hồ sơ; khoản thưởng/phạt đưa vào biến động lương kỳ hiệu lực |
| Thôi việc | Ngày nghỉ, lý do | Trạng thái NV, khóa tài khoản, biến động BHXH báo giảm |

- Vòng đời: `Nhap` (HR lập) → `DaKy` (GM/người có thẩm quyền ký) → `DaApDung` (đến ngày hiệu lực, hệ thống áp dụng hoặc HR bấm áp dụng) · `DaHuy` (chỉ trước khi áp dụng).
- Thông tin: số quyết định (duy nhất), ngày ký, ngày hiệu lực, ngày hết hiệu lực (bổ nhiệm có thời hạn), người ký & chức vụ người ký, nội dung, bản scan.
- **Áp dụng là một transaction**: (1) ghi `LichSuCongTac` gắn quyết định; (2) mở/đóng nhiệm kỳ `BoNhiemChucVu` – bổ nhiệm Trưởng bộ phận thì cập nhật `BoPhan.TruongBoPhanId` và gợi ý gán vai trò TBP; (3) đổi lương/phụ cấp → sinh **phụ lục HĐ** + `HopDongPhuCap`; (4) đổi lương đóng BH/chức danh → sinh **biến động BHXH** (§7.5).
- (v0.9 – chốt đợt 3D) **Phụ lục từ quyết định sinh khi quyết định được ký** (`DaKy`), không đợi tới ngày áp dụng: QĐ thay đổi lương / bổ nhiệm / miễn nhiệm / điều chuyển có lương mới, phụ cấp mới (kể cả cắt về 0) hoặc đổi chức danh ⇒ phụ lục `ChoKy` (bỏ duyệt GM), ngày hiệu lực = ngày hiệu lực QĐ, để in và ký trước ngày đó. Hủy QĐ đã ký ⇒ hủy phụ lục chưa hiệu lực; khi áp dụng QĐ **không** sinh thêm phụ lục, chỉ cập nhật NV / nhiệm kỳ như cũ. QĐ có nội dung lương / phụ cấp yêu cầu NV có HĐ hiệu lực bao phủ ngày hiệu lực QĐ, không áp dụng cho NV đang thử việc. Phụ cấp nhập trên form QĐ (HR chọn, **không** tự gợi ý theo chức vụ). Lương / phụ cấp trên QĐ chỉ hiện với quyền xem lương hợp đồng. (v0.10) Người không có quyền xem lương của NV **không nhập được** lương / phụ cấp trên QĐ (gửi lên bị từ chối); khi họ sửa QĐ, mức lương / phụ cấp đã có được **giữ nguyên**.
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
- Phân tích ưu tiên nhu cầu và dự báo theo mùa cho HR/TBP được bổ sung tại §3.7.6; báo cáo chỉ dùng dữ liệu tổng hợp, không thay thế phê duyệt hoặc kế hoạch định biên.
- Lỗi: `PHIEU_NHU_CAU_KHONG_DANG_TUYEN`, `PHIEU_NHU_CAU_DA_DU_SO_LUONG`, `CHUYEN_TRANG_THAI_KHONG_HOP_LE`, `LUONG_DE_NGHI_CAN_DUYET`, `CHUA_DONG_Y_XU_LY_DU_LIEU`, `UNG_VIEN_DANG_LA_NHAN_VIEN`, `CCCD_DA_TON_TAI`, `THIEU_THONG_TIN_TIEP_NHAN`, `KHONG_THE_HUY_TIEP_NHAN`.

#### 3.7.6 Phân tích & dự báo nhu cầu nhân sự
Hệ thống cung cấp góc nhìn tổng hợp cho HR và Trưởng bộ phận (TBP/HOD) để chủ động chuẩn bị tuyển dụng, nhận biết phiếu cần xử lý gấp và quan sát biến động nhu cầu theo mùa.

- **Chỉ số hiện trạng**: tổng vị trí còn thiếu trên các phiếu đang tuyển; số phiếu/vị trí cần có người trong ngưỡng cảnh báo; số vị trí đã tiếp nhận theo tháng; nhu cầu đã duyệt và đang chờ xử lý; thời gian tuyển trung bình (dùng định nghĩa tại §3.7.5).
- **Ưu tiên xử lý** (nhãn tính toán, không đổi trạng thái phiếu):
  - `Gấp`: phiếu ở trạng thái `ChoThamDinh`, `ChoDuyet` hoặc `DangTuyen`, còn vị trí chưa tuyển (`SoLuong > SoDaTiepNhan`) và `NgayCanCo` đã đến hạn hoặc nằm trong ngưỡng `TUYEN_DUNG_SO_NGAY_CANH_BAO_GAP` (đề xuất mặc định 30 ngày).
  - `Bình thường`: phiếu thuộc các trạng thái trên, còn vị trí chưa tuyển và ngày cần có người nằm ngoài ngưỡng cảnh báo.
  - Phiếu `TamDung`, `HoanThanh`, `TuChoi`, `DaHuy` không được gắn nhãn đang cần tuyển gấp; có thể hiển thị riêng theo trạng thái.
  - HR có thể xem toàn khách sạn; TBP chỉ xem số liệu/phiếu trong phạm vi bộ phận theo `TUYEN_DUNG.XEM`. Nhãn ưu tiên không tự duyệt, từ chối, mở phiếu, tạo vị trí hoặc gửi thông báo ngoài hệ thống.
- **Biểu đồ đường dự báo**: trục thời gian theo tháng; cho phép lọc bộ phận, chức danh, lý do và loại hình làm việc. Phân biệt rõ nhu cầu đã duyệt, vị trí còn thiếu hiện tại, số tiếp nhận thực tế và đường dự báo; đường dự báo hiển thị dải bất định hoặc mức tin cậy, không trình bày như số liệu chắc chắn. Khoảng dự báo khởi đầu đề xuất 12 tháng.
- **Cơ sở dự báo**: dùng lịch sử phiếu nhu cầu đã được duyệt và ngày cần có người; không dùng hồ sơ cá nhân ứng viên. Phương pháp MVP phải giải thích được và được kiểm định bằng kiểm thử cuốn chiếu trên dữ liệu lịch sử. Chỉ hiển thị dự báo mùa vụ khi dữ liệu có ít nhất 24 tháng sử dụng được; nếu ít hơn, hiển thị số liệu lịch sử và trạng thái “Chưa đủ dữ liệu dự báo”, không tự tạo giá trị dự báo.
- **Giới hạn diễn giải**: đây là dự báo xu hướng nhu cầu tuyển dụng theo lịch sử nội bộ, không phải dự báo công suất khách sạn hay định biên theo ca. Khi chưa có kế hoạch định biên được phê duyệt và dữ liệu công suất/đặt phòng, hệ thống không kết luận bộ phận thừa/thiếu nhân sự so với chuẩn, cũng không tự đề xuất tăng định biên.
- **Tiêu chí chấp nhận**: số liệu khớp dữ liệu phiếu theo bộ lọc và phạm vi; phiếu đến hạn được gắn nhãn đúng ngưỡng cấu hình; dữ liệu thiếu không tạo dự báo giả; người dùng không xem được số liệu ngoài phạm vi; biểu đồ tách bạch lịch sử và dự báo. Đặc tả phân tích và kịch bản xác nhận: [`docs/module-2/08-phan-tich-du-bao-nhu-cau-nhan-su.md`](module-2/08-phan-tich-du-bao-nhu-cau-nhan-su.md).

---

## 4. Phân hệ 2 – Hợp đồng lao động

### 4.1 Loại hợp đồng
| Loại | Ghi chú |
|---|---|
| Thử việc | Tối đa 60 ngày (chức danh cần trình độ cao đẳng trở lên), 30 ngày (trung cấp/kỹ thuật), 6 ngày (còn lại) – tính theo **ngày lịch**; lương thỏa thuận thử việc ≥ 85% lương thỏa thuận chính thức; mỗi NV chỉ thử việc **một lần cho một chức danh** |
| Xác định thời hạn | ≤ 36 tháng |
| Không xác định thời hạn | – |
| Thời vụ / Bán thời gian (casual) | Phổ biến cho tiệc, mùa cao điểm; lương theo giờ |

### 4.2 Nội dung hợp đồng
- Số HĐ, loại, ngày ký, ngày hiệu lực, ngày hết hạn, chức danh, bộ phận.
- **Hình thức trả lương**: theo tháng | theo giờ.
- (v0.7) **Lương thỏa thuận = lương cơ bản + lương hiệu quả.** Lương hiệu quả ghi trong HĐ là **mức chuẩn ứng với hệ số hiệu quả 1.0**; tiền thực nhận hằng tháng = mức chuẩn × hệ số đánh giá của tháng (tính ở phân hệ lương). HĐ theo giờ cũng có thể có lương hiệu quả (mức tháng).
- **Lương đóng BH** (≥ lương tối thiểu vùng): dựa trên lương cơ bản (+ phụ cấp tính BH), **không** gồm lương hiệu quả; mặc định = lương cơ bản, HR sửa được.
- Phụ cấp (danh mục cấu hình): ăn ca, xăng xe, điện thoại, trách nhiệm, độc hại, ngôn ngữ… – có cờ **chịu thuế / tính BH**.
- Trạng thái (cập nhật v0.6): `Nhap` → `ChoDuyet` → `ChoKy` → `DaKy` (đã ký, chờ ngày hiệu lực) → `HieuLuc` → `HetHan` / `ChamDut`; GM trả lại ⇒ `Nhap` (bắt buộc lý do); HR thu hồi `ChoKy` ⇒ `Nhap` (bản in cũ vô hiệu); hủy (`DaHuy`) được khi chưa hiệu lực. HĐ chỉ hiệu lực khi **đã được xác nhận đã ký và đến ngày hiệu lực**. *(v0.8: xác nhận ký = chọn **lần in đã ký** + **ngày ký thực tế**; bản scan **tạm hoãn** – xem §4.5.)* Sau khi GM duyệt, nội dung HĐ không sửa được.
- Nhập HĐ đã ký ngoài hệ thống (dữ liệu trước go-live): bỏ qua duyệt & in, bắt buộc bản scan. *(v0.8: **tạm hoãn** cùng chức năng bản scan.)*

### 4.3 Phụ lục hợp đồng
- Thay đổi lương, phụ cấp, chức danh trong thời hạn HĐ; có ngày hiệu lực riêng. Dùng chung vòng đời duyệt – in trình ký – xác nhận ký của HĐ; phụ lục **sinh từ quyết định** đã ký vào thẳng `ChoKy` (không duyệt lại). Mỗi HĐ không có hai phụ lục cùng ngày hiệu lực.
- Phụ lục có thể **sinh tự động từ quyết định nhân sự** (§3.6) – lưu liên kết `QuyetDinhId`; phụ lục làm đổi lương đóng BH sinh biến động BHXH điều chỉnh (§7.5).
- Lương áp dụng cho một ngày bất kỳ = HĐ hiệu lực + phụ lục mới nhất có hiệu lực ≤ ngày đó (cho phép tính lương đúng khi tăng lương giữa tháng – chia theo ngày).
- (v0.9) Phụ lục chỉ lập cho HĐ `HieuLuc` hoặc `DaKy` (khi đó ngày hiệu lực phụ lục sau ngày hiệu lực HĐ, phụ lục kích hoạt sau HĐ); **không** lập cho HĐ thử việc (muốn đổi thì thu hồi HĐ chưa ký hoặc lập HĐ mới). Phụ lục **lập tay không đổi chức danh** – đổi chức danh chỉ qua QĐ điều chuyển / bổ nhiệm (một nguồn lịch sử công tác); phụ lục sinh từ QĐ mang chức danh mới để in, khi hiệu lực không cập nhật NV lần hai. Phụ cấp trong phụ lục nhập theo tiền hoặc % như HĐ; mức 0 = bỏ phụ cấp. Ngày hiệu lực trong quá khứ được phép (ký bù) kèm cảnh báo ký sau ngày hiệu lực. Nhiều phụ lục đang xử lý song song được, miễn khác ngày hiệu lực. Bộ phận không ghi trên phụ lục (lấy theo hồ sơ NV).
- (v0.10) Phụ lục sinh từ QĐ (đã `ChoKy`) vẫn phải **in trình ký** trước khi xác nhận ký, như phụ lục lập tay. Phụ lục có 2 hộp thoại xác nhận riêng: duyệt (Q6019) và thu hồi về nháp (Q6020).
- (v0.9) Lương áp dụng: coalesce **từng trường** (phụ lục chỉ đổi lương hiệu quả giữ lương cơ bản của văn bản trước); phụ cấp trả nguyên tiền hoặc % (bảng lương tự quy đổi); tra theo khoảng trả các đoạn mức lương không đổi, đoạn liền kề giống hệt được gộp. Gợi ý tái ký chép lương **đang áp dụng** (gồm phụ lục).
- (v0.9) Hủy HĐ, chấm dứt HĐ ⇒ phụ lục chưa hiệu lực của HĐ bị hủy theo. Mẫu văn bản loại *phụ lục* có bộ trường riêng (số, ngày, lương cũ → mới, phụ cấp thay đổi) và mẫu khởi đầu.

### 4.4 Quy tắc nghiệp vụ
- Mỗi nhân viên tại một thời điểm chỉ có **một** HĐ hiệu lực.
- Chỉ được ký tối đa 2 lần HĐ xác định thời hạn liên tiếp; lần tiếp theo hệ thống gợi ý HĐ không xác định thời hạn.
- Cảnh báo hết hạn HĐ trước 30 ngày (dashboard HR + thông báo TBP); HĐ thử việc hết hạn → nhắc đánh giá & tạo HĐ chính thức.
- Kết thúc thử việc + ký HĐ chính thức → tự động cập nhật trạng thái nhân viên `ChinhThuc`.
- Kích hoạt HĐ thuộc diện đóng BH → sinh biến động BHXH **tăng mới**; chấm dứt HĐ → **báo giảm** (§7.5).
- (v0.6) Lương đóng BH ≥ lương tối thiểu vùng **tại ngày hiệu lực** (bảng lương tối thiểu theo vùng có ngày hiệu lực; vùng của KS cấu hình trong thông tin đơn vị). Thời hạn HĐ của một NV không chồng nhau, trừ HĐ thay thế / kế tiếp được khai báo. Chấm dứt HĐ do nghỉ việc chỉ đi qua **quyết định thôi việc** (§3.6).
- (v0.6) Lương, phụ cấp trong HĐ chỉ hiển thị với quyền **xem lương hợp đồng** (hoặc chính NV) – TBP xem được HĐ bộ phận nhưng không thấy lương.
- (v0.7) TBP **không** thấy HĐ bộ phận đang `Nhap` / `ChoDuyet` (dự thảo); NV không thấy HĐ của mình ở `Nhap` / `ChoDuyet` / `DaHuy`.
- (v0.7) HĐ **thay thế** (được phép chồng thời gian với HĐ đang hiệu lực) khai báo bằng **HĐ trước** = HĐ bị thay; HĐ cũ chấm dứt khi HĐ mới hiệu lực.
- (v0.7) Số HĐ `HD-{năm}-{00000}`: năm là **năm tạo nháp**, đánh số lại mỗi năm; số không tái sử dụng khi xóa / hủy. Lương đóng BH lớn hơn lương cơ bản + phụ cấp tính BH ⇒ **cảnh báo** (không chặn).
- (v0.8) **Ngày ký thực tế** nằm trong khoảng [ngày GM duyệt, hôm nay]; ký **sau ngày hiệu lực** vẫn được ghi nhận kèm **cảnh báo**. Xác nhận ký khi đã tới ngày hiệu lực ⇒ kích hoạt ngay; chưa tới ⇒ trạng thái `DaKy`, **job hằng ngày** (mặc định 00:30) tự kích hoạt; HR cũng kích hoạt thủ công được khi đã tới ngày.
- (v0.8) Kích hoạt HĐ: HĐ hiệu lực cũ **hết hạn** (nếu đã hết thời hạn trước ngày HĐ mới) hoặc **chấm dứt** từ ngày trước ngày hiệu lực HĐ mới (nếu HĐ mới khai báo HĐ trước = HĐ đó; lý do *chuyển chính thức* / *thay thế*); còn lại ⇒ chặn. Hồ sơ NV cập nhật bộ phận / chức danh / nhóm lao động theo HĐ (ghi lịch sử công tác) và thử việc → chính thức. Kích hoạt lỗi khi xác nhận ký ⇒ HĐ **giữ `DaKy`** kèm cảnh báo, HR xử lý rồi kích hoạt lại.
- (v0.9) **QĐ thôi việc** được áp dụng ⇒ HĐ hiệu lực chấm dứt tại **ngày hiệu lực QĐ** (= ngày nghỉ việc ghi hồ sơ NV – *tạm, chờ HR xác nhận nghĩa "ngày nghỉ việc", §11.2 #21*); HĐ / phụ lục chưa hiệu lực của NV (kể cả đã ký giấy) bị hủy với lý do "Thôi việc theo QĐ"; bản in vô hiệu. **Chấm dứt HĐ trực tiếp** chỉ cho lý do không làm NV nghỉ việc (chuyển chính thức, khác); lý do hết hạn không tái ký, đơn phương, nghỉ hưu, kỷ luật sa thải, thỏa thuận ⇒ phải lập QĐ thôi việc. (v0.10) Ngày chấm dứt trực tiếp phải nằm trong thời hạn HĐ (từ ngày hiệu lực đến ngày hết hạn, nếu có).
- (v0.9) **Tiếp nhận ứng viên** sinh một HĐ **nháp**: có thử việc ⇒ HĐ thử việc (lương CB chính thức = lương chính thức trong đề nghị, lương hiệu quả 0, tỷ lệ thử việc = lương thử việc ÷ lương chính thức, kẹp trong [sàn tham số, 100%]); không thử việc ⇒ HĐ xác định thời hạn 12 tháng; lương đóng BH = max(lương CB chính thức, lương tối thiểu vùng). HĐ nháp sinh tự động chưa kiểm quy tắc chặn – kiểm khi HR trình. (v0.10) Số HĐ nháp được cấp ngay trong giao dịch tiếp nhận; trùng số ⇒ tiếp nhận thất bại, HR thao tác lại (không tự thử lại). Hủy tiếp nhận: HĐ đã ký ⇒ chặn; HĐ chưa ký ⇒ hủy.
- (v0.11) **Job hằng ngày** (00:30): kích hoạt HĐ → kích hoạt phụ lục → HĐ `HieuLuc` có ngày hết hạn **trước hôm nay** chuyển `HetHan` (ngày hết hạn là ngày làm việc cuối). Job **không** đổi trạng thái NV, không tự chuyển HĐ thành không xác định thời hạn, không hủy phụ lục chưa hiệu lực, không sinh biến động BH. NV vẫn làm sau khi HĐ hết hạn ⇒ cảnh báo **HĐ quá hạn** (kèm số ngày quá hạn; nhấn mạnh khi quá 30 ngày – BLLĐ 2019 Đ.20 k.2) đến khi tái ký hoặc có QĐ thôi việc.
- (v0.11) **Cảnh báo HĐ** (Dashboard): *HĐ sắp hết hạn* / *thử việc sắp kết thúc* = HĐ hiệu lực hết hạn trong N ngày (`HD_CANH_BAO_HET_HAN_NGAY`, mặc định 30) và **chưa có HĐ kế tiếp** đang xử lý; *HĐ quá hạn* = HĐ hiệu lực đã qua ngày hết hạn (job chưa chạy) hoặc HĐ `HetHan` mới nhất của NV còn làm việc, không có HĐ hiệu lực khác. Phạm vi theo quyền Dashboard (cá nhân ⇒ NV thấy HĐ của mình, không kèm lương); quá hạn hiện trước, rồi theo ngày hết hạn, tối đa 10 mục + "Xem tất cả". Người có quyền quản lý HĐ có nút **Lập HĐ** (tái ký / chính thức) từ cảnh báo; chức năng *đánh giá thử việc* để phân hệ sau. Chứng chỉ dùng ngưỡng riêng `CHUNG_CHI_CANH_BAO_NGAY`.
- (v0.11) Danh sách HĐ tab **Sắp hết hạn** chọn ngưỡng ngày; **xuất Excel** theo bộ lọc đang chọn, **không có cột lương**.

### 4.5 Mẫu văn bản & in trình ký (bổ sung 2026-12-21)
- **Luồng ký**: HR lập → trình **GM duyệt online** → HR **in bản trình ký** từ mẫu → ký giấy (người ký đại diện + NLĐ) → HR **xác nhận đã ký**: chọn lần in đã ký + nhập **ngày ký thực tế** → hệ thống kích hoạt (ngay, hoặc tự động vào ngày hiệu lực). *(v0.8: bước tải **bản scan** tạm hoãn – sẽ xem xét cùng chức năng "tạo HĐ mẫu"; người ký đại diện của HĐ lấy theo lần in đã ký.)*
- **Mẫu văn bản**: HR tải lên **tệp Word .docx** có trường trộn `{{Nhom.Truong}}` (vd `{{NLD.HoTen}}`, `{{HD.LuongCoBan:chu}}` – số tiền bằng chữ), bảng lặp `{{#PhuCap}}…{{/PhuCap}}`, khối điều kiện `{{?HD.NgayHetHan}}…{{/HD.NgayHetHan}}`. Mẫu cho **từng loại HĐ** và cho **phụ lục**; mỗi (loại văn bản, loại HĐ) có một mẫu mặc định.
- Hệ thống kiểm tra mẫu khi tải (trường không nhận diện → cảnh báo; vòng lặp sai → chặn), cung cấp **danh mục trường trộn** có nút sao chép, **mẫu khởi đầu** .docx và **xem trước** với một HĐ. *(v0.8: chưa làm xem trước; chưa có soạn mẫu trực tiếp trong hệ thống – chỉ tải .docx.)*
- Mẫu **có phiên bản**: tải lại tạo phiên bản mới; bản đã in luôn tải lại đúng phiên bản đã dùng; mẫu đã in không xóa được (chỉ ngừng).
- **Bản in**: xuất .docx (luôn có) và .pdf (khi máy chủ cấu hình bộ chuyển đổi); *(v0.8: PDF qua LibreOffice, mặc định tắt – chưa cấu hình thì chỉ xuất .docx kèm cảnh báo; tệp tải về qua liên kết dùng một lần; HĐ thu hồi / hủy ⇒ mọi bản in hết hiệu lực.)* chân trang có số HĐ, **lần in**, **mã tra cứu**; mọi lần in được ghi lịch sử (mẫu + phiên bản, người ký, người in, thời điểm, mã băm tệp) và lưu tệp. Thiếu dữ liệu bắt buộc (vd số CCCD) ⇒ không cho in, liệt kê trường thiếu.
- Thông tin đơn vị dùng cho mẫu (tên pháp nhân, MST, địa chỉ, tài khoản, vùng lương tối thiểu, địa điểm & thời giờ làm việc mặc định) cấu hình một nơi.

### 4.6 Người ký đại diện (bổ sung 2026-12-21)
- Danh sách người ký phía người sử dụng lao động: họ tên, chức vụ, là người đại diện theo pháp luật hay **được ủy quyền** (số / ngày giấy ủy quyền – bắt buộc khi ủy quyền), thời gian hiệu lực; **một người mặc định (GM)**. Khi in chọn người ký (mặc định sẵn); người ký hết hiệu lực tại ngày ký không được chọn.

### 4.7 Giao diện (bổ sung 2026-12-21)
- Thêm / sửa HĐ, phụ lục, mẫu, người ký, phụ cấp: **trang riêng** (không dùng panel trượt); xóa / hủy / trả lại / duyệt: hộp thoại xác nhận; panel trượt (drawer) **chỉ để xem tóm tắt**. (v0.8) Quản lý **mẫu văn bản** là một tab trong màn *Cấu hình hợp đồng*; **xác nhận đã ký** và **kích hoạt** là hộp thoại trên trang chi tiết HĐ; in trình ký là trang riêng. (v0.10) Trang chi tiết HĐ hiển thị **danh sách phụ lục**, **dòng thời gian lương áp dụng** (12 tháng gần nhất, khi xem được lương) và thông tin chấm dứt – không làm tab "Lương & phụ lục" riêng trong hồ sơ NV. Danh sách mẫu văn bản hiện cả mẫu HĐ và mẫu phụ lục. Chi tiết: [`docs/module-3/05-thiet-ke-giao-dien.md`](module-3/05-thiet-ke-giao-dien.md).

### 4.8 Lương thỏa thuận & đề xuất tăng lương (bổ sung 2026-12-23)
- Cơ cấu lương trong HĐ / phụ lục: lương cơ bản, lương hiệu quả (mức chuẩn hệ số 1.0), lương đóng BH, phụ cấp. Phụ lục có thể đổi riêng lương cơ bản và/hoặc lương hiệu quả.
- **Hệ số hiệu quả tháng** (vd 0.8 / 1.0 / 1.2) là kết quả đánh giá hằng tháng; phân hệ lương dùng để tính lương hiệu quả thực nhận.
- **Đề xuất tăng lương**: dựa trên lịch sử hệ số hiệu quả, lập đề xuất điều chỉnh lương cơ bản / lương hiệu quả; khi được duyệt thực hiện bằng **quyết định thay đổi lương** (§3.6) sinh phụ lục (§4.3). Là chức năng riêng – người nhập hệ số, khoảng giá trị, người đề xuất / duyệt được chốt khi phân tích chi tiết (§11.2 #20), triển khai sau phần phụ lục của M3.
- Đề nghị tuyển dụng (§3.7) giữ một con số lương chính thức = **lương thỏa thuận**; khi sinh HĐ nháp HR tách lương cơ bản / lương hiệu quả.

---

## 5. Phân hệ 3 – Ca làm việc xoay vòng & Chấm công

> v0.14 (2026-12-25): triển khai ở mốc **M5** (ROADMAP). Bộ tài liệu chi tiết: [`docs/module-5/`](module-5/README.md). Các quy tắc bổ sung dưới đây theo đề xuất BA [`module-5/analyze/khai-quat-chuc-nang-m5.md`](module-5/analyze/khai-quat-chuc-nang-m5.md) §19, đã được người dùng chấp nhận. Mục ⚖️ chờ pháp chế xác nhận trước UAT.

### 5.1 Định nghĩa ca
| Thuộc tính | Ví dụ |
|---|---|
| Mã/tên | `S` Sáng, `C` Chiều, `D` Đêm, `G` Gãy, `OFF` Nghỉ |
| Đoạn giờ (1..n) | `06:00–14:00`; ca gãy: `06:00–10:00` + `17:00–21:00` |
| Qua nửa đêm | `22:00–06:00` → ca thuộc **ngày bắt đầu** |
| Giờ nghỉ giữa ca | 30–60 phút, có/không tính công. Mặc định **tính công** (BLLĐ Đ.109); ca HC 60 phút nghỉ trưa không tính công ⚖️ (Q-M5-15) |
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
- **Lịch hành chính cho nhóm BO**: hệ thống tự sinh ca `HC` cho T2–T6, `OFF` cho T7 / CN và ngày lễ / nghỉ bù lễ, **công bố luôn** (job ngày 20 cho tháng sau; HR sinh thủ công được). TBP sửa như lịch thường.
- **Sửa sau công bố**: TBP sửa ngày ≥ hôm nay; ngày đã qua chỉ HR, bắt buộc lý do; ô đánh dấu "đã thay đổi sau công bố", ngày công tính lại.
- **Ràng buộc kiểm tra khi phân/đổi ca** (lỗi chặn ⛔ hoặc cảnh báo ⚠️):
  - ⛔ Trùng ca / chồng giờ.
  - ⛔ Nghỉ < 12h giữa hai ca liên tiếp (vd. ca Đêm kết thúc 06:00 → không thể vào ca Chiều 14:00 cùng ngày).
  - ⛔ Nhân viên đang nghỉ phép cả ngày đã duyệt (nửa ngày ⇒ ⚠️) / ngoài thời gian làm việc / không có HĐ hiệu lực / ca của bộ phận khác / kỳ đã chốt.
  - ⚠️ Chứng chỉ của NV hết hạn (chưa có danh mục chứng chỉ bắt buộc theo chức danh – Q-M5-14).
  - ⚠️ Không có 24h nghỉ liên tục trong tuần, hoặc < 4 ngày nghỉ / tháng.
  - ⚠️ Vượt giờ OT tháng/năm dự kiến.
  - ⚠️ Thiếu định biên.
  - Lịch sinh theo mẫu vẫn lưu nháp khi có ⛔; **công bố bị chặn** khi còn ⛔, có ⚠️ thì phải xác nhận.
- **Đổi ca / nhường ca**: NV A đề nghị đổi với NV B **cùng bộ phận** (hoặc nhường ca cho B khi B không có ca ngày đó; không nhả ca trống) → B đồng ý → TBP duyệt (kiểm lại ràng buộc) → lịch cập nhật, ghi lịch sử.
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

     - Validate từng dòng, **báo cáo dòng lỗi** (sai mã NV, sai định dạng, trùng dòng, ngày thuộc kỳ đã chốt, ngoài thời gian làm việc, ngày tương lai) – các dòng hợp lệ vẫn được nhập, có thể import lại (ghi đè log import theo `MaNhanVien + Ngay`; log nhập tay / giải trình giữ nguyên). Tối đa 10.000 dòng / tệp.
     - Mỗi lần import lưu lịch sử (người import, thời điểm, tên file, số dòng OK/lỗi).
  2. Nhập tay bởi TBP/HR (bắt buộc lý do, lưu audit).
- Thiết kế bảng `LogChamCong` ở dạng chung (mã NV, thời điểm, nguồn) để sau này thêm nguồn máy chấm công mà không đổi engine.
- **Ghép log vào ca**: log đầu tiên trong cửa sổ [giờ vào − 2h, giờ vào + 4h] = check-in; log cuối trong cửa sổ [giờ ra − 4h, giờ ra + 6h] = check-out (cửa sổ là tham số); xử lý đúng ca qua đêm. Ca gãy chỉ xét đầu đoạn 1 và cuối đoạn cuối (Q-M5-19). Đơn nghỉ nửa ngày dời mốc vào / ra nửa thời lượng ca.
- Kết quả mỗi ngày công: giờ vào/ra thực tế, **phút đi muộn, phút về sớm, giờ làm thực tế, giờ đêm, giờ OT phát sinh**, trạng thái:
  `DuCong` · `DiMuon` · `VeSom` · `ThieuCham` (quên chấm) · `VangKhongPhep` · `NghiPhep` · `NghiBu` · `NghiLe`.
  - Thứ tự: ngày lễ (không có ca làm) ⇒ `NghiLe`; đơn nghỉ đã duyệt ⇒ `NghiPhep` / `NghiBu`; không log ⇒ `VangKhongPhep`; một log ⇒ `ThieuCham`; còn lại theo muộn / sớm.
  - **Đi muộn / về sớm không giảm số công** (Q-M5-05, BLLĐ Đ.127); muộn trong dung sai = 0, vượt dung sai tính toàn bộ số phút (tham số).
  - **Làm ca ngày lễ** (xoay ca): 1 công lễ + giờ OT lễ theo phiếu M4, công làm = 0 ⚖️ (Q-M5-26). Hệ thống **không tự sinh phiếu OT**, chỉ cảnh báo và có nút lập phiếu điền sẵn (Q-M5-08).
  - Ngày công tính lại tự động khi log / lịch / đơn / phiếu / ngày lễ thay đổi và bằng job đêm (7 ngày gần nhất); kỳ đã chốt không tính lại. Không sửa trực tiếp kết quả ngày công – chỉ sửa qua nhập tay log hoặc giải trình.
- **Giải trình chấm công** (`ThieuCham`, `DiMuon`, `VeSom`, `VangKhongPhep`, trong 3 ngày – tham số): NV gửi đơn → TBP duyệt → ghi log nguồn giải trình, tính lại ngày công.
- OT **chỉ được tính** khi có đơn/phiếu OT đã duyệt (giờ dư ngoài ca không có đơn chỉ hiển thị, không trả). Khi TBP xác nhận giờ OT, hệ thống gợi ý giờ theo giờ quét; giờ xác nhận lệch giờ quét ⇒ cảnh báo, bắt buộc ghi chú.

### 5.6 Bảng công tháng & chốt công
1. Hệ thống tổng hợp bảng công theo kỳ.
2. TBP **xác nhận** bảng công bộ phận (hạn: ngày 2 tháng sau – cấu hình).
3. HR **chốt công** toàn khách sạn → khóa lịch, khóa chấm công, đơn từ của kỳ. Mở khóa chỉ Admin/HR, bắt buộc lý do.
- Dữ liệu của bộ phận thay đổi sau khi TBP xác nhận ⇒ xác nhận tự hủy, TBP xác nhận lại.
- **Chốt bảng công hợp nhất với chốt kỳ đơn từ M4** (một thao tác, cờ `KyLuong.DaChotCong`). Điều kiện: không còn đơn nghỉ / phiếu OT / đổi ca / giải trình chờ; mọi bộ phận đã xác nhận – **quá hạn** thì HR chốt thay được với lý do bắt buộc; còn cảnh báo (thiếu lịch, thiếu chấm, làm lễ chưa phiếu) thì phải xác nhận.
- Mở khóa: kỳ về trạng thái mở, bảng công về nháp, **xóa xác nhận bộ phận**, lịch mở khóa.
- Bảng công gồm: công chuẩn, công thực tế, công nghỉ phép, nghỉ bù, nghỉ lễ, nghỉ không lương, vắng không phép, tổng phút muộn/sớm, giờ đêm, giờ OT theo từng loại (150/200/300, đêm).

---

## 6. Phân hệ 4 – Nghỉ phép, Nghỉ bù & Tăng ca

> v0.12 (2026-12-23): tách thành **Module 4 riêng** (ROADMAP M4), triển khai **trước** Ca & Chấm công (M5). Bộ tài liệu chi tiết: [`docs/module-4/`](module-4/README.md). Các quy tắc dưới đây lập theo đề xuất BA [`module-4/analyze/khai-quat-chuc-nang-dot-4c.md`](module-4/analyze/khai-quat-chuc-nang-dot-4c.md) và đã được người dùng chấp nhận làm căn cứ thiết kế. Các mục đánh dấu ⚖️ **chờ pháp chế / HR xác nhận** trước UAT.

### 6.0 Nguyên tắc tự đủ (chưa có M5 Ca & Chấm công)
- **Ngày làm việc của NV** lấy qua một nguồn lịch chung:
  - Giai đoạn M4 dùng **lịch quy ước**: BO = T2–T6; Xoay ca = mọi ngày trừ Chủ nhật. Cả hai trừ ngày trong danh mục `NgayLe`.
  - TBP / HR **khai báo ngày nghỉ tuần** thực tế của NV xoay ca (thay cho CN). Ngày khai báo dùng chung cho đơn nghỉ, phiếu OT và nghỉ bù lễ trùng ngày nghỉ tuần.
  - Khi M5 có lịch phân ca đã công bố, nguồn chuyển sang `LichLamViec`, quy tắc nghiệp vụ không đổi. v0.14: chuyển **theo từng NV × ngày** – có lịch đã công bố thì dùng lịch (ca nghỉ ⇒ nghỉ tuần, ngày lễ luôn là lễ), không có thì dùng lịch quy ước; đơn / phiếu đã lưu giữ ảnh chụp, không tính lại (Q-M5-01).
- **Danh mục ngày lễ** (`NgayLe`) do M4 quản lý, HR nhập hằng năm, có loại *theo luật* / *nghỉ bù lễ* (ngày BO nghỉ thay khi lễ trùng T7, CN) / *công ty*. Mọi loại là ngày nghỉ hưởng lương (OT hệ số lễ).
- **Giờ OT được công nhận**:
  - M4: TBP xác nhận giờ thực tế trên phiếu, không vượt khoảng đã duyệt.
  - M5: đối chiếu thêm giờ quét chấm công.
- **Khóa kỳ**: HR **chốt kỳ đơn từ** theo tháng (dùng `KyLuong.TrangThai`). Kỳ đã chốt không gửi / duyệt / hủy đơn, phiếu. Khi M5 có chốt bảng công thì dùng chung cờ này.

### 6.1 Loại nghỉ (danh mục cấu hình `LoaiNghiPhep`, nhóm theo enum `LoaiNghi`)
| Mã | Nhóm | Trả lương | Quỹ trừ | Đơn vị tối thiểu | Giới hạn | Đếm ngày |
|---|---|---|---|---|---|---|
| `PHEP_NAM` | Phép năm | DN | Phép năm (tồn trước) | ½ ngày | Số dư | Ngày làm việc |
| `NGHI_BU` | Nghỉ bù | DN | Quỹ nghỉ bù (giờ, FIFO hạn) | 1 giờ | Số dư | Giờ ca |
| `KET_HON` | Việc riêng có lương | DN | – | 1 ngày | 3 ngày / sự kiện | Ngày làm việc |
| `CON_KET_HON` | Việc riêng có lương | DN | – | 1 ngày | 1 ngày | Ngày làm việc |
| `TU_TUAT` | Việc riêng có lương | DN | – | 1 ngày | 3 ngày / sự kiện | Ngày làm việc |
| `VIEC_RIENG_KHONG_LUONG` | Không lương | Không | – | 1 ngày | 1 ngày / sự kiện | Ngày làm việc |
| `KHONG_LUONG` | Không lương (thỏa thuận) | Không | – | ½ ngày | Thỏa thuận | Ngày làm việc |
| `OM_DAU`, `CON_OM` | BHXH | BHXH | – | ½ ngày ⚖️ | Theo Luật BHXH | Ngày làm việc |
| `THAI_SAN` | BHXH | BHXH | – | 1 ngày | Theo Luật BHXH | Sinh con: ngày lịch; còn lại: ngày làm việc |
| `TNLD_BNN` | BHXH / DN | Theo luật | – | 1 ngày | – | Ngày làm việc |
| Nghỉ lễ Tết | Lễ | DN | – | – | Theo `NgayLe` | **Không qua đơn** |

- Ngày lễ và ngày nghỉ tuần (theo §6.0) không tính vào loại "đếm ngày làm việc".
- Giấy tờ (giấy ốm, ĐKKH…) **không bắt buộc khi gửi**, đính kèm sau qua `TaiLieu`. Thiếu giấy tờ khi chốt kỳ thì cảnh báo.
- Nghỉ không lương / ốm / thai sản cộng dồn ≥ 14 ngày làm việc trong tháng ⇒ biến động BHXH **tạm dừng**; đi làm lại ⇒ **tăng lại** (§7.5).

### 6.2 Quỹ phép năm
- **Định mức** = định mức cơ bản theo chức danh (12 / 14 / 16, ghi đè được theo NV) + 1 ngày mỗi 5 năm thâm niên.
  - Thâm niên tính từ ngày vào làm, gồm thử việc, trừ thời gian không được tính (NĐ 145 Đ.65).
  - Năm tròn 5 năm: phần +1 tính tỷ lệ theo tháng còn lại.
- **Cấp phép**:
  - NV đã đủ 12 tháng: job **01/01** cấp đủ định mức năm (hạn dùng đến 31/03 năm sau).
  - NV năm đầu: job **ngày 01 hằng tháng** cấp phần của tháng trước nếu tháng đó đủ điều kiện (ngày làm việc + nghỉ hưởng lương ≥ ½ ngày làm việc của tháng). Cuối năm làm tròn tổng theo NĐ 145 Đ.66 (≥ 0,5 làm tròn lên).
- **Không ứng phép**: số dư khả dụng không được âm.
- **Phép tồn năm trước dùng đến hết 31/03 năm sau** (xét theo **ngày nghỉ**); trừ phép tồn trước, phép năm hiện tại sau. Một đơn có thể trừ hai năm phép.
- **Kỳ phép năm** (v0.13, §11.1 #5, #28): mỗi năm phép một kỳ (`KyPhepNam`), trạng thái Mở → Đã chốt năm → Đã chốt tồn.
  - Job 01/01 vẫn tự cấp phép năm mới; phép năm trước còn lại tự thành phép tồn.
  - **Chốt năm** (HR, sau khi kỳ đơn từ tháng 12 đã chốt công): xem trước rồi ghi ảnh chụp định mức / đã cấp / đã dùng / tồn chuyển theo NV; khóa điều chỉnh tay năm phép đó.
  - **Chốt tồn** (HR, sau hạn tồn): phép tồn còn lại được **quy đổi tiền** vào kỳ lương HR chọn. Job không tự hủy, chỉ nhắc HR khi quá hạn chưa chốt. Phép tồn quá hạn không được dùng cho đơn trong lúc chờ chốt.
  - Hoàn đơn vào phép tồn đã chốt ⇒ quy đổi bổ sung vào kỳ lương đang mở. Mở lại chốt tồn khi kỳ lương nhận chưa khóa, có lý do.
  - Đơn giá quy đổi, thuế TNCN / BHXH của khoản này ⚖️ chờ pháp chế / kế toán (Q-KP-01, Q-KP-02).
- Thỏa thuận nghỉ gộp (BLLĐ Đ.113.4) chỉ áp dụng như ngoại lệ do HR gia hạn từng NV ⚖️.
- **Nghỉ việc**:
  - Tính lại định mức theo tỷ lệ tháng đến ngày nghỉ; phép chưa nghỉ (gồm tồn còn hạn) được thanh toán vào lương cuối.
  - Đã nghỉ vượt định mức tỷ lệ thì **không trừ lương** ⚖️.
- **Số dư đầu kỳ khi go-live**: import Excel một lần (bút toán điều chỉnh).

### 6.3 Đơn từ & luồng duyệt
Loại đơn ở M4: **Nghỉ phép** · **Phiếu OT**. Đổi ca và giải trình chấm công thuộc M5.

```mermaid
stateDiagram-v2
    [*] --> ChoDuyet: Gửi (tạm giữ số dư)
    ChoDuyet --> TBPDaDuyet: Duyệt cấp 1
    ChoDuyet --> TuChoi: Từ chối (hoàn tạm giữ)
    ChoDuyet --> DaHuy: Người gửi hủy (hoàn tạm giữ)
    TBPDaDuyet --> DaDuyet: Không cần cấp 2
    TBPDaDuyet --> ChoGMDuyet: Cần cấp 2
    ChoGMDuyet --> DaDuyet: GM / HR duyệt
    ChoGMDuyet --> TuChoi
    DaDuyet --> DaHuy: Hủy trước khi chốt kỳ (hoàn lại)
    DaDuyet --> [*]
    TuChoi --> [*]
```

- Số dư: **tạm giữ** khi gửi, **trừ thật** khi duyệt, **hoàn** khi từ chối / hủy.
- **Cấp 2 (GM / HR)**:
  - Đơn phép năm hoặc không lương nghỉ liên tục > **5 ngày** (tham số).
  - Phiếu OT khiến giờ OT đạt ≥ **80% trần**.
  - Nghỉ BHXH chỉ cần cấp 1.
- **Không tự duyệt**. Đơn của TBP do HR duyệt cấp 1. HR được **lập đơn hộ** NV (quyền `DON.TAO` phạm vi toàn KS).
- **Hủy**:
  - Người gửi tự hủy khi đơn chờ duyệt, hoặc đã duyệt nhưng **chưa tới ngày nghỉ**.
  - Đã bắt đầu nghỉ: chỉ TBP / HR hủy hoặc rút ngắn, bắt buộc lý do.
  - Kỳ đã chốt: không hủy.
- Không gửi / duyệt / hủy đơn có ngày thuộc kỳ đã chốt. Đơn **hồi tố** (ngày đã qua, kỳ chưa chốt) phải ghi lý do.
- Chặn đơn nghỉ chồng ngày với đơn nghỉ khác còn hiệu lực của cùng NV.
- (2026-12-24) **Lịch nghỉ phép**: màn tổng quát hai chế độ – Gantt (NV × ngày, thanh = đơn) và danh sách theo tuần. Người gửi / người lập **đổi được thời gian đơn chưa duyệt** bằng kéo thả thẻ hoặc hộp thoại; hệ thống kiểm lại như khi gửi, giữ lại số dư theo ngày mới; đơn đang chờ GM quay về chờ duyệt cấp 1. Đơn đã duyệt chỉ hủy / rút ngắn.

### 6.4 Tăng ca (OT)
- **Lập phiếu**:
  - TBP lập phiếu OT cho NV bộ phận; NV được tự đăng ký. Thông tin gồm ngày, giờ từ–đến (cho phép qua đêm), lý do, hình thức bù.
  - Phiếu nên duyệt trước khi làm; phiếu lập sau sự kiện tối đa **3 ngày** (tham số) và trước khi chốt kỳ.
- **Giờ công nhận** = giờ TBP xác nhận thực tế (≤ khoảng đã duyệt). M5 đối chiếu thêm chấm công. Giờ dư không có phiếu không được trả.
- **Xác định giờ OT**:
  - BO: giờ ngoài 8h ca hành chính T2–T6. T7, CN và ngày lễ: mọi giờ làm.
  - Xoay ca: giờ vượt độ dài ca. Ngày OFF (§6.0) và ngày lễ: mọi giờ làm.
  - NV xoay ca làm **trong ca được phân vào ngày lễ** cũng là giờ làm ngày lễ ⚖️.
- **Phân đoạn**: khoảng giờ OT được **chia tại 00:00** (loại ngày theo ngày lịch thực) và **22:00 / 06:00** (đêm); mỗi đoạn lưu loại ngày, cờ đêm, hệ số snapshot. Ca qua đêm vẫn thuộc **ngày bắt đầu** cho lịch / công, nhưng hệ số tính theo đoạn – VD ca 22:00 31/12 → 06:00 01/01: 6 giờ sau 00:00 là OT ngày lễ.

| Đoạn | Hệ số mặc định (tham số) |
|---|---|
| Ngày thường, ban ngày | 150% |
| Ngày nghỉ hằng tuần, ban ngày | 200% |
| Ngày lễ Tết, ban ngày | 300% (chưa gồm lương ngày lễ) |
| OT ban đêm | Hệ số OT + 30% + 20% × hệ số giờ ban ngày **của chính ngày đó** (100% / 150% nếu ban ngày đã OT / 200% / 300%) ⇒ 200% · 210% · 270% · 390% |
| Làm ca đêm trong giờ chuẩn (không OT) | +30% – phụ cấp đêm, thuộc M5 / M6 |

- **Trần OT**:
  - ≤ **40h/tháng**, ≤ **200h/năm**; vượt trần ⇒ **chặn**. Từ **80%** trần ⇒ cảnh báo và bắt buộc cấp 2.
  - Theo ngày: ngày làm việc OT ≤ 50% giờ chuẩn của ngày (ca 8h ⇒ ≤ 4h) và tổng ≤ 12h; ngày nghỉ tuần / lễ tổng ≤ 12h.
  - Trần tính trên phiếu đã duyệt + chờ duyệt; sau xác nhận thì theo giờ công nhận.
  - Giờ làm ngày lễ trong ca được phân **có tính vào trần** hay không ⚖️ – tham số `OT_LE_TRONG_CA_TINH_TRAN` (mặc định *có*).
- **Đơn giá giờ OT** (M6): căn cứ tiền lương thực trả theo công việc (NĐ 145 Đ.55) ⚖️. M4 chỉ cung cấp **giờ đã phân đoạn**, không tính tiền.

### 6.5 Nghỉ bù
- **Nguồn**:
  - (a) Phiếu OT chọn **Nghỉ bù**: giờ công nhận × hệ số quy đổi (mặc định 1:1). **Phần chênh** so với lương giờ bình thường (50% / 100% / 200% + phần đêm) **vẫn trả tiền** (NĐ 145 Đ.55) ⚖️.
  - (b) Làm ngày lễ (xoay ca, ghi bằng phiếu OT loại lễ chọn *Nghỉ bù*): giờ làm vào quỹ + trả phần chênh 200%.
  - (c) **Ngày nghỉ hằng tuần trùng ngày lễ** (BLLĐ Đ.111): BO nghỉ vào ngày *nghỉ bù lễ* do HR nhập trong danh mục ngày lễ (hệ thống gợi ý ngày làm việc kế tiếp); NV xoay ca có ngày OFF trùng lễ được cộng **8 giờ** nghỉ bù.
- Phiếu được duyệt ⇒ quỹ nghỉ bù hiển thị **dự kiến** (chưa dùng được); chỉ ghi sổ và dùng được khi TBP xác nhận giờ.
- Quỹ tính theo **giờ**, có **hạn dùng 3 tháng** (tham số); đơn nghỉ bù trừ theo FIFO hạn.
- Hết hạn chưa nghỉ ⇒ chuyển tiền OT (phần 100% còn lại) ở kỳ lương kế tiếp; nghỉ việc còn quỹ ⇒ thanh toán vào lương cuối.
- Hủy phiếu OT đã quy đổi chỉ khi giờ nghỉ bù chưa dùng.

### 6.6 Số dư
- Sổ cái `SoDuNghi` dạng **bút toán** (cộng / trừ, nguồn, năm phép, ngày hiệu lực, hạn) – kiểm toán được.
- NV xem: phép năm định mức / đã dùng / chờ duyệt / còn lại, tách **phép tồn** (hạn 31/03); nghỉ bù còn lại theo từng hạn, giờ sắp hết hạn ≤ 30 ngày.
- TBP xem số dư NV bộ phận, HR toàn KS; điều chỉnh số dư thủ công cần quyền `PHEP.QUAN_LY` và lý do.
- **Tổng hợp tháng** (nghỉ theo loại, giờ OT theo loại × đêm, nghỉ bù quy đổi / hết hạn, ngày phép tồn quy đổi tiền): xem và xuất Excel sau khi chốt kỳ. Đây là đầu vào thủ công cho Kế toán đến khi có M6.

## 7. Phân hệ 5 – Tính lương, Bảo hiểm & Thuế

### 7.1 Kỳ lương & quy trình
```mermaid
flowchart LR
    A[Chốt công kỳ] --> B[Nhập biến động:<br/>thưởng, SVC, tạm ứng, truy thu / lĩnh]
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
- (2026-12-28) **Hình thức chi SVC** là tham số theo ngày hiệu lực `SVC_HINH_THUC_CHI_TRA`: `GOP_KY_LUONG` (mặc định) hoặc `CHI_RIENG`. SVC luôn nằm trong bảng lương để tính thuế một lần / tháng và chung quy trình duyệt / khóa; `CHI_RIENG` chỉ tách **tiền chi** thành lệnh chuyển khoản / file chi trả riêng (§7.4). Chi tiết thiết kế: [`module-6/`](module-6/README.md).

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
                (v0.12: GioOT_loai lấy từ phân đoạn OT của M4 – §6.4; đơn giá giờ OT có gồm lương hiệu quả / phụ cấp hay không ⚖️ chờ pháp chế, Q-4C-12)
PhuCap        = Σ phụ cấp HĐ (theo tháng, hoặc theo ngày công thực tế nếu cấu hình)
PhuCapAnUong  = trả bằng tiền, **cộng vào lương** hằng tháng (theo ngày công thực tế × mức/ngày, hoặc khoán tháng – cấu hình)
ServiceCharge = (QuySVC_thang / TongDiem) × DiemCaNhan      — CHỈ nhân viên nhóm Xoay ca thuộc bộ phận có cờ HuongSVC
                DiemCaNhan = HeSoDiemCapBac × (NgayCongThucTe / NgayCongChuan)
                TongDiem   = Σ DiemCaNhan của mọi NV đủ điều kiện
TienPhepThanhToan = DonGiaNgay × phép năm chưa nghỉ khi NGHỈ VIỆC
                  + tiền OT của giờ nghỉ bù hết hạn / còn lại khi NGHỈ VIỆC
                    + DonGiaNgay × ngày phép tồn quy đổi khi HR CHỐT TỒN kỳ phép năm (v0.13, §6.2; đơn giá ⚖️ Q-KP-01)

TongThuNhap   = LuongThoiGian + TienOT + PhuCapDem + PhuCap + PhuCapAnUong + ServiceCharge + Thuong + TruyLinh + TienPhepThanhToan

KhauTruBH     = LuongDongBH × (8% + 1.5% + 1%)      (áp trần đóng BH; không đóng nếu nghỉ ≥ 14 ngày làm việc không lương trong tháng)
ThuNhapChiuThue = TongThuNhap − khoản miễn thuế (phần chênh OT so với lương giờ thường, phần phụ cấp ăn uống trong mức miễn – tham số cấu hình)
ThuNhapTinhThue = ThuNhapChiuThue − KhauTruBH − 15.500.000 − 6.200.000 × SoNguoiPhuThuoc   (giá trị theo bảng tham số hiệu lực)
ThueTNCN      = BieuLuyTien5Bac(ThuNhapTinhThue)   (§1.4; NV không HĐ / HĐ < 3 tháng: khấu trừ 10% nếu thu nhập ≥ ngưỡng và không có cam kết 08;
                NV không cư trú: 20% × ThuNhapChiuThue, không giảm trừ – §7.6)
DoanPhi       = LuongDongBH × tỷ lệ đoàn phí (≤ mức trần)   (chỉ đoàn viên công đoàn, khi bật cấu hình – §7.5)

ThucLinh      = TongThuNhap − KhauTruBH − ThueTNCN − DoanPhi − TamUng − TruyThu − KhoanKhauTruKhac
                (không có khoản phạt tiền – BLLĐ Đ.127; 2026-12-27)
                (± TRUY_THU_THUE / HOAN_THUE từ quyết toán năm – §7.6)
```
- Nhân viên **lương giờ** (thời vụ/part-time): `LuongThoiGian = GioLamThucTe × DonGiaGioHD`.
- Đi muộn/về sớm: ~~trừ theo phút thực tế hoặc khung phạt~~ → (2026-12-27) **không trừ mặc định** (tham số `LUONG_TRU_DI_MUON = false`); không áp khung phạt tiền.
- Làm tròn: tiền đến đơn vị đồng, giờ đến 2 chữ số thập phân; dùng kiểu `decimal(18,2)` toàn hệ thống. (2026-12-27) Làm tròn **một lần** ở số tiền từng khoản, half away from zero; tổng = cộng các khoản.
- (2026-12-27) Đơn giá giờ OT = (lương cơ bản + lương hiệu quả × hệ số tháng) / công chuẩn / giờ chuẩn – giải Q-4C-12 ⚖️; công thức đầy đủ 21 bước: [`module-6/02-thiet-ke-nghiep-vu.md`](module-6/02-thiet-ke-nghiep-vu.md) §4.

### 7.3 Danh mục khoản lương
- Cấu hình **khoản thu nhập/khấu trừ** động: mã, tên, loại (thu nhập/khấu trừ), cờ chịu thuế, cờ tính BH, cách tính (cố định / theo công / nhập tay / công thức).
- Nhập biến động hàng loạt từ Excel (thưởng, tạm ứng, truy thu / truy lĩnh) – kiểm tra trước, ghi theo nguyên tắc tất cả hoặc không.

### 7.4 Đầu ra
- Bảng lương tổng theo bộ phận; phiếu lương từng NV (xem trên web, xuất PDF).
- File chi trả ngân hàng (Excel/CSV theo mẫu ngân hàng); kỳ `CHI_RIENG` xuất 2 file **Lương** và **SVC**, tổng = tổng thực lĩnh.
- Phiếu lương PDF sinh ở backend bằng thư viện .NET (2026-12-27).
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

- (v0.11 – sinh từ hợp đồng, M3) Diện đóng: HĐ XĐTH / KXĐTH; thời vụ ≥ 1 tháng; thử việc theo tham số `HD_THU_VIEC_DONG_BH`. Kích hoạt HĐ khi NV chưa đóng ⇒ **Tăng mới**, hoặc **Tăng lại** nếu NV từng bị **giảm tại đơn vị**. HĐ kế tiếp / phụ lục đổi lương đóng BH ⇒ *điều chỉnh mức đóng*; đổi chức danh ⇒ *điều chỉnh chức danh* (đổi cả hai ⇒ **2 dòng**). HĐ kế tiếp không thuộc diện khi NV đang đóng ⇒ **Giảm** từ tháng hiệu lực HĐ mới. Giảm do nghỉ việc chỉ sinh khi **áp dụng QĐ thôi việc** (kể cả khi HĐ đã hết hạn), từ tháng sau ngày chấm dứt / ngày hiệu lực QĐ; job hết hạn và chấm dứt trực tiếp không sinh giảm. Từ tháng = tháng hiệu lực (HR chỉnh khi kê khai). NV "đang đóng" = biến động gần nhất (khác `DaHuy`) là tăng / điều chỉnh, chưa có biến động ⇒ theo trạng thái BH trên hồ sơ. Biến động sinh cùng giao dịch với thao tác nguồn, không trùng (cùng nguồn + phương án). M3 không cập nhật trạng thái BH hồ sơ NV và chưa có màn xem biến động (UAT đối chiếu bằng truy vấn; giao diện thuộc phân hệ BHXH).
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
    LoaiNghiPhep ||--o{ DonTu : phanloai
    PhieuOT ||--o{ PhieuOTPhanDoan : chiadoan
    DonTu ||--o{ DonNghiPhepNgay : chitiet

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
| Ca & lịch (M5, v0.14 – chi tiết [`module-5/04-thiet-ke-api.md`](module-5/04-thiet-ke-api.md)) | `danhSachCa`, `chiTietCa`, `danhSachMauXoayVong`, `chiTietMauXoayVong`, `danhSachKip`, `danhSachDinhBien`, `lichLamViecBoPhan(boPhanId, tuNgay, denNgay)`, `xemTruocSinhLich`, `kiemTraRangBuocLich`, `kiemTraDinhBien`, `lichCuaToi`, `chiTietDonDoiCa`, `doiCaChoToiDongY` | `taoCa`, `capNhatCa`, `ngungCa`, `taoMauXoayVong`, `capNhatMauXoayVong`, `taoKip`, `capNhatKip`, `ganKipNhanVien`, `luuDinhBien`, `sinhLichTheoMau`, `sinhLichHanhChinh`, `phanCaNhanVien`, `congBoLich`, `deNghiDoiCa`, `dongYDoiCa`, `tuChoiNhanCa`, `duyetDoiCa`, `tuChoiDoiCa`, `huyDoiCa` |
| Chấm công (M5) | `tepMauImportChamCong`, `danhSachLichSuImport`, `chiTietLichSuImport`, `bangChamCongNgay`, `chiTietNgayCong`, `congCuaToi`, `chiTietDonGiaiTrinh`, `goiYGioOT`, `bangCongThang`, `trangThaiBangCong`, `xuatBangCongThang` | `importLogChamCong`, `nhapChamCongThuCong`, `tinhLaiNgayCong`, `guiGiaiTrinhChamCong`, `duyetGiaiTrinh`, `tuChoiGiaiTrinh`, `huyGiaiTrinh`, `tongHopBangCong`, `xacNhanBangCongBoPhan`, `chotBangCong`, `moKhoaBangCong` |
| Nghỉ & OT (M4, v0.12 – chi tiết [`module-4/04-thiet-ke-api.md`](module-4/04-thiet-ke-api.md)) | `danhSachLoaiNghi`, `danhSachNgayLe`, `tinhSoNgayNghi`, `lichNghiPhep`, `soDuNghiCuaToi`, `soDuNghiNhanVien`, `danhSachSoDuNghi`, `soButToanNghi`, `danhSachDonNghi`, `chiTietDonNghi`, `donCuaToi`, `donChoDuyet`, `xemTruocPhieuOT`, `danhSachPhieuOT`, `chiTietPhieuOT`, `tongHopGioOT`, `tongHopNghiVaOTThang`, `trangThaiKyDonTu`, `danhSachKyPhepNam`, `xemTruocChotKyPhep` | `taoLoaiNghi`, `capNhatLoaiNghi`, `ngungLoaiNghi`, `taoNgayLe`, `capNhatNgayLe`, `xoaNgayLe`, `capNhatDinhMucPhep`, `capPhepNam`, `dieuChinhSoDuNghi`, `chotNamPhep`, `chotTonPhep`, `moLaiKyPhep`, `capNhatHanTonKyPhep`, `nhapSoDuDauKy`, `guiDonNghiPhep`, `duyetDon`, `tuChoiDon`, `huyDon`, `doiThoiGianDonNghi`, `taoPhieuOT`, `xacNhanGioOT`, `quyDoiOTSangNghiBu`, `chotKyDonTu`, `moKhoaKyDonTu` |
| Lương | `danhSachKyLuong`, `bangLuong(kyLuongId)`, `phieuLuongCuaToi`, `baoCaoQuyLuong` | `taoKyLuong`, `nhapBienDongLuong`, `tinhLuongThang`, `duyetBangLuong`, `khoaBangLuong`, `xuatFileChiTra` |
| Cấu hình | `thamSoHeThong`, `bieuThueTNCN` | `capNhatThamSo`, `capNhatBieuThue` |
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
| 5 | Phép tồn | Dùng đến hết **31/03 năm sau**; ~~hết hạn tự hủy, không quy đổi tiền~~ ⇒ (v0.13, 2026-12-24) phần còn lại **quy đổi tiền** khi HR chốt tồn kỳ phép năm (#28) | §6.2 |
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
| 20 | Phân tích nhu cầu tuyển dụng (2026-12-21) | Bổ sung chỉ số tổng hợp, nhãn ưu tiên và dự báo đường xu hướng theo mùa cho HR/TBP; kết quả chỉ hỗ trợ quyết định, không tự duyệt hoặc thay thế định biên. Ngưỡng cảnh báo và phương pháp dự báo phải được HR/HOD xác nhận trước khi triển khai | §3.7.6 |
| 22 | Hợp đồng – lương & quy tắc lập (2026-12-23) | **Lương thỏa thuận = lương cơ bản + lương hiệu quả** (mức chuẩn hệ số 1.0, nhân hệ số tháng khi tính lương); BH trên lương cơ bản; 85% thử việc trên lương thỏa thuận; thử việc 6 ngày theo ngày lịch, một lần / chức danh; HĐ thay thế qua HĐ trước; số HĐ theo năm tạo nháp; TBP không thấy HĐ nháp / chờ duyệt; thêm chức năng **đề xuất tăng lương** | §4.1, §4.2, §4.4, §4.8 |
| 21 | Hợp đồng – trình ký & mẫu (2026-12-21) | Luồng **GM duyệt online → in ký giấy → HR tải scan xác nhận → hiệu lực**; mẫu là **tệp Word .docx có trường trộn** (xuất .docx + .pdf), có phiên bản, gồm mẫu phụ lục; **người ký đại diện cấu hình được, mặc định GM**; form thêm/sửa là trang riêng, drawer chỉ xem tóm tắt | §4.2, §4.5–§4.7 |
| 23 | Hợp đồng – đợt 3C bản cơ bản (2026-12-23) | **Tạm hoãn bản scan** (xác nhận ký chỉ cần lần in + ngày ký thực tế; nhập HĐ đã ký cũng hoãn); mẫu: **tải .docx + in DOCX**, PDF khi có cấu hình, kèm mẫu khởi đầu, soạn mẫu trong hệ thống để sau; job kích hoạt ngay ở 3C; kích hoạt lỗi giữ `DaKy` + cảnh báo; cho ký trễ kèm cảnh báo; bản in xem/tải theo quyền xem lương / quản lý HĐ; mẫu văn bản là tab trong Cấu hình hợp đồng, xác nhận ký là hộp thoại | §4.2, §4.4, §4.5, §4.7 |
| 24 | Hợp đồng – đợt 3D (2026-12-23) | Duyệt Q-3D-01…17: phụ lục từ QĐ sinh khi **QĐ ký**; phụ lục tay không đổi chức danh, không cho HĐ thử việc; phụ cấp tiền hoặc % trong phụ lục / QĐ; lương áp dụng coalesce từng trường, view một định nghĩa cho SQL Server và SQLite; ẩn lương trên QĐ; QĐ thôi việc chấm dứt HĐ và hủy văn bản chưa hiệu lực; chấm dứt trực tiếp chỉ lý do không nghỉ việc; tiếp nhận sinh HĐ nháp. Chi tiết [`module-3/analyze/khai-quat-chuc-nang-dot-3d.md`](module-3/analyze/khai-quat-chuc-nang-dot-3d.md) |
| 25 | Hợp đồng – điểm lệch khi triển khai 3D (2026-12-23) | Người dùng đồng ý: tỷ lệ phụ cấp ≥ 0 (0 = bỏ); phụ lục từ QĐ phải in trước khi ký; ngày chấm dứt thủ công trong thời hạn HĐ; số HĐ nháp khi tiếp nhận không tự thử lại; HĐ có hành động / thông tin chấm dứt; danh sách mẫu gồm mọi loại; mã Q6019, Q6020; lương trên QĐ theo quyền xem lương (thiếu quyền: không nhập, sửa giữ nguyên); phụ lục + dòng thời gian lương trên chi tiết HĐ | §3.6, §4.3, §4.4, §4.7 |
| 26 | Hợp đồng – đợt 3E / 3F (2026-12-23) | Duyệt Q-3E-01…17, Q-3F-01…09: job chỉ chuyển HĐ hết hạn (không đổi NV, không sinh BH); cảnh báo quá hạn / sắp hết hạn / thử việc theo §4.4; bỏ view `vw_HopDongSapHetHan` và query `hopDongSapHetHan` – dùng danh sách HĐ có sẵn + query xuất Excel `xuatDanhSachHopDong` (không cột lương); biến động BHXH từ HĐ theo §7.5a (`Giam` do nghỉ việc chỉ qua QĐ thôi việc; HĐ kế tiếp không thuộc diện ⇒ giảm, tăng lại khi từng giảm tại đơn vị, 2 dòng khi đổi cả lương BH lẫn chức danh); dữ liệu mẫu (8+1 NV, tiền tố `DEMO`, ngày tương đối) chỉ bật ở Development / E2E bằng cờ `Seed:DuLieuMau`; 4 mẫu .docx chuẩn do Claude soạn nháp từ mẫu khởi đầu, HR / pháp chế duyệt ở UAT, chỉ nạp khi loại chưa có mẫu hoạt động; E2E Playwright (`/test`, Chromium) trên DB riêng `HotelHR_E2E`, thêm E2E-39 | §4.4, §7.5, M3 |
| 27 | Nghỉ phép, nghỉ bù & tăng ca – Module 4 (2026-12-23) | Tách thành **Module 4** riêng (ROADMAP đánh số lại: M4 Nghỉ & OT, M5 Ca & Chấm công, M6 Lương, M7 BH & Thuế). M4 **tự đủ**: tự quản lý ngày lễ, lịch quy ước theo nhóm lao động, giờ OT do TBP xác nhận, chốt kỳ đơn từ; giao diện nguồn lịch / chấm công để M5 cắm sau. Chấp nhận các phương án đề xuất BA của Q-4C-01…22 làm căn cứ thiết kế; các mục mức High (⚖️) chờ pháp chế xác nhận trước UAT. Chi tiết [`module-4/analyze/khai-quat-chuc-nang-dot-4c.md`](module-4/analyze/khai-quat-chuc-nang-dot-4c.md) | §1.4, §6, §7.2, §9.2 |
| 28 | Kỳ phép năm – Module 4 (2026-12-24) | Thêm bảng master `KyPhepNam` + ảnh chụp theo NV; sổ cái `SoDuNghi` vẫn là nguồn sự thật. Job vẫn cấp phép 01/01; HR chốt năm (ảnh chụp, khóa điều chỉnh) rồi chốt tồn (phép tồn còn lại quy đổi tiền vào kỳ lương – thay #5); job chỉ nhắc khi quá hạn chưa chốt; nghỉ bù giữ hạn 3 tháng cuốn chiếu, kỳ năm chỉ tổng hợp. Chi tiết [`module-4/analyze/ky-phep-nam.md`](module-4/analyze/ky-phep-nam.md) | §6.2, §6.6, §7.2, §9.2 |
| 29 | Ca xoay vòng & Chấm công – Module 5 (2026-12-25) | Chấp nhận đề xuất BA của Q-M5-01..27 và quyết định D-M5-01..13: dùng lại bảng M5 có sẵn (migration add-only), không thêm quyền; nguồn lịch cho M4 theo NV × ngày (đơn đã lưu giữ ảnh chụp); lịch HC tự sinh + công bố cho BO; engine ghép log (cửa sổ tham số, muộn / sớm không giảm công); tính lại ngày công theo sự kiện + job đêm, không sửa trực tiếp kết quả; OT vẫn qua phiếu M4, M5 chỉ gợi ý / cảnh báo theo giờ quét; đổi ca chỉ cùng bộ phận, không nhả ca trống; một thao tác chốt bảng công = chốt kỳ đơn từ (`chotKyDonTu` giữ chữ ký); không có `taoKyLuong` riêng (kỳ tạo khi cần). ⚖️ Q-M5-15 (nghỉ giữa ca), Q-M5-26 (làm ca ngày lễ) chờ pháp chế trước UAT. Chi tiết [`module-5/analyze/khai-quat-chuc-nang-m5.md`](module-5/analyze/khai-quat-chuc-nang-m5.md) | §5, §6.0, §9.2 |
| 30 | Tính lương – Module 6 (2026-12-27 / 28) | Chấp nhận đề xuất BA Q-M6-01..22, Q-AN01..07, KT-01..10; duyệt bộ thiết kế 01–07 (G1–G4). Không phạt tiền, không trừ đi muộn mặc định; một bảng lương / kỳ: Kế toán tính → GM duyệt → Kế toán khóa, không mở khóa bảng lương; M5 mở khóa công bị chặn khi bảng đã trình; mọi con số pháp lý là tham số theo ngày hiệu lực (lấy theo ngày cuối kỳ); engine C# thuần, không SP; phiếu PDF backend (QuestPDF); TBP xem phiếu của mình; **CR-M6-01** hình thức chi SVC (§7.1). Chi tiết [`module-6/`](module-6/README.md) | §7.1–§7.4 |

### 11.2 Còn mở (mục 1–8: trả lời trước M4–M7; mục 9–13: đã tạm áp dụng phương án mặc định để thiết kế M2, chờ HR xác nhận trước nghiệm thu M2.11)
*(2026-12-27) Các mục 1, 2, 3, 4, 7, 15, 18, 20 đã có phương án thiết kế theo Q-M6 ([`module-6/analyze/khai-quat-chuc-nang-m6.md`](module-6/analyze/khai-quat-chuc-nang-m6.md)) và đều cấu hình bằng tham số / danh mục – HR, Kế toán xác nhận giá trị ở UAT M6.*

1. Bếp có thuộc "F&B" trong quy tắc service charge không? (Seed hiện tại: Bếp **không** hưởng SVC.)
2. Khách sạn thuộc **vùng lương tối thiểu** nào (I–IV)?
3. Phụ cấp ăn uống: mức/ngày hay khoán tháng? Áp dụng mức miễn thuế TNCN cho tiền ăn giữa ca hay tính toàn bộ vào thu nhập chịu thuế? Có tính vào lương đóng BH không?
4. Hệ số điểm service charge theo cấp bậc (bảng điểm cụ thể).
5. **Mẫu biểu hiện hành** (trước M7): HR/Kế toán xác nhận phiên bản TK1-TS, D02-LT, 01B-HSB, 05/KK, 05/QTT, 07/ĐK-NPT và mẫu báo cáo lao động đang áp dụng; cung cấp file mẫu Excel của phần mềm kê khai đang dùng.
6. HĐ **thử việc** có đóng BH không (chính sách nội bộ / theo luật hiện hành)? Seed tạm: **không** sinh biến động tăng mới cho HĐ thử việc. *(2026-12-23: giữ tham số `HD_THU_VIEC_DONG_BH = false`, HR xác nhận ở UAT M3.)*
7. Khách sạn kê khai thuế TNCN theo **tháng hay quý**? Đã có tổ chức công đoàn cơ sở chưa (bật KPCĐ/đoàn phí)? Tỷ lệ & trần đoàn phí?
8. Thẩm quyền ký quyết định: chỉ GM, hay ủy quyền thêm (vd. Giám đốc nhân sự ký quyết định cấp nhân viên)?
9. **Cấp duyệt phiếu nhu cầu tuyển dụng**: luôn qua GM, hay phiếu **thay thế người nghỉ việc** (không tăng nhân lực) chỉ cần HR duyệt? Seed tạm: luôn qua GM. → **Tạm áp dụng (2026-12-18) – chờ HR xác nhận**: mọi phiếu đều qua GM duyệt.
10. **Tái tuyển** nhân viên cũ (CCCD trùng NV đã nghỉ việc): dùng lại hồ sơ NV cũ (giữ mã NV, nối tiếp lịch sử công tác) hay tạo hồ sơ mới? Đề xuất: **dùng lại hồ sơ cũ**, cập nhật thông tin mới, ngày vào làm mới, ghi lịch sử. → **Tạm áp dụng (2026-12-18) – chờ HR xác nhận**: dùng lại hồ sơ NV cũ (giữ mã NV), ghi `LichSuCongTac` loại *tái tuyển*, gợi ý mở lại tài khoản nếu có (§3.7.4).
11. **Thời hạn lưu hồ sơ ứng viên** không trúng tuyển trước khi ẩn danh hóa: 12 tháng (mặc định) hay khác? Có cần kho ứng viên dự trữ không gắn phiếu nhu cầu không? → **Tạm áp dụng (2026-12-18) – chờ HR xác nhận**: 12 tháng rồi ẩn danh hóa; **không** có kho ứng viên dự trữ.
12. Nơi sinh / quê quán ghi theo **tên tỉnh trên giấy tờ** (cho chọn cả tên cũ, như đề xuất ở §3.5) hay quy đổi ngay sang tên hiện hành? Có liên kết `TinhThanh` cho **địa chỉ thường trú/tạm trú** và **nơi cấp CCCD** luôn không (phục vụ báo cáo lao động theo địa phương)? → **Tạm áp dụng (2026-12-18) – chờ HR xác nhận**: cho chọn cả tên tỉnh cũ; địa chỉ và nơi cấp CCCD **giữ dạng văn bản** ở M2.
13. Đánh giá phỏng vấn: dùng **bộ tiêu chí chung** hay bộ tiêu chí riêng theo bộ phận/chức danh (vd. Bếp chấm tay nghề, Lễ tân chấm ngoại ngữ)? → **Tạm áp dụng (2026-12-18) – chờ HR xác nhận**: một bộ tiêu chí chung, HR cấu hình được.

*Mục 14–19 (Hợp đồng – M3, thêm 2026-12-21): trả lời trước UAT M3; thiết kế đã dùng phương án tạm ghi kèm.*

14. **Định dạng số HĐ / phụ lục** và cách xử lý số của HĐ bị hủy (cho phép lỗ số hay tái sử dụng)? → Tạm: `HD-{năm}-{00000}`, phụ lục `{SoHD}/PL-{00}`; số sinh khi tạo nháp, không tái sử dụng. *(2026-12-23: chốt năm = năm tạo nháp, đánh số lại mỗi năm – §11.1 #22; HR vẫn có thể đổi mẫu qua tham số.)*
15. HĐ **thời vụ / bán thời gian** dùng mẫu riêng không; lương theo giờ đóng BH thế nào (quy đổi tháng)? → Tạm: dùng chung mẫu XĐTH đến khi có mẫu riêng; HĐ thời vụ < 1 tháng không đóng BH.
16. **Số liệu lương tối thiểu vùng** áp dụng và vùng của KS (liên quan #2) – HR xác nhận mức seed.
17. Phụ lục **chỉ thay đổi phụ cấp nhỏ** có cần GM duyệt không, hay HR tự duyệt dưới một ngưỡng? → Tạm: mọi phụ lục thủ công đều qua GM.
18. **Danh mục phụ cấp chuẩn** của KS và cờ chịu thuế / tính BH từng loại (seed tạm 6 loại – liên quan #3).
19. **Thời gian lưu** bản scan HĐ và các bản in trình ký? → Tạm: lưu vĩnh viễn, không xóa vật lý. *(2026-12-23: bản scan tạm hoãn – câu hỏi còn áp dụng cho bản in.)*
20. **Hệ số hiệu quả tháng & đề xuất tăng lương** (§4.8): ai nhập hệ số (TBP chấm trên hệ thống / nhập file / phân hệ lương), khoảng giá trị và bước, quy tắc đủ điều kiện đề xuất (vd số tháng liên tiếp ≥ 1.1), người đề xuất / duyệt? → Chốt khi phân tích chức năng (trước đợt triển khai riêng).
21. **Ngày chấm dứt HĐ theo QĐ thôi việc** (2026-12-23): "ngày nghỉ việc" trên QĐ là ngày làm việc cuối cùng hay ngày đầu tiên không còn làm? → Tạm: `NgayChamDut` = ngày hiệu lực QĐ (NV còn hưởng lương ngày đó).
22. **Lý do "thỏa thuận"** chấm dứt HĐ: luôn đi kèm nghỉ việc (bắt buộc QĐ thôi việc) hay có trường hợp thỏa thuận chấm dứt để ký HĐ mới? → Tạm: bắt buộc QĐ thôi việc.
