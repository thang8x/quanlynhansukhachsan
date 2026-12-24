# Khái quát – Đợt 3F: Dữ liệu mẫu, mẫu .docx chuẩn, E2E Playwright, UAT

| Thuộc tính | Giá trị |
|---|---|
| Module | M3 – Hợp đồng lao động |
| Đợt | 3F (06 §3F: B3F.1 · T3F.1 · T3F.2, ≈ 3 ngày) |
| Mã tài liệu | M3-AN-3F-00 |
| Phiên bản / ngày | v0.1 – 2026-12-23 |
| Trạng thái | **Approved** 2026-12-23 – người dùng đồng ý toàn bộ đề xuất Q-3E-01…17, Q-3F-01…09; đã đồng bộ PRD v0.11 và 01–07 |
| Người lập | Claude Code (Opus 5.5) theo skill `business-analyze` |
| Liên quan | 06 §3F · 07 §4 (E2E-31…38), §5 (dữ liệu), §6 (UAT) · PRD §11.2 #14–#22 · [khai-quat-chuc-nang-dot-3c.md](khai-quat-chuc-nang-dot-3c.md) (D3C.1, NK-M3-03) · `frontend/.claude/rules/forms-state.md` (Playwright đặt trong `/frontend`) |

> 3F **không có GraphQL API mới**. Tài liệu này dùng khung phân tích của skill cho các phần còn áp dụng: phạm vi, hiện trạng, dữ liệu, kiểm thử, câu hỏi. Mục "API" ghi các API **được kịch bản E2E sử dụng** (Existing) để QA truy vết.

---

## 1. Mục tiêu

1. **Dữ liệu mẫu (B3F.1)**: một bộ dữ liệu demo lặp lại được, phủ đủ các tình huống HĐ để demo, kiểm thử tay và làm nền cho E2E.
2. **4 mẫu .docx chuẩn (D3C.1)**: HĐ thử việc, HĐ XĐTH, HĐ KXĐTH, phụ lục. Mẫu do pháp chế / HR rà, nạp sẵn làm mẫu mặc định.
3. **E2E Playwright (T3F.1)**: tự động hóa 8 luồng ở 07 §4, cộng thêm luồng cảnh báo của 3E (đề xuất).
4. **UAT (T3F.2)**: HR nghiệm thu theo checklist 07 §6, chốt các câu hỏi mở ở PRD §11.2, ký biên bản M3.

## 2. Hiện trạng (đã xác minh 2026-12-23)

| Hạng mục | Hiện trạng | Bằng chứng | Hệ quả |
|---|---|---|---|
| Seed khi khởi động | `DbInitializer.SeedAsync` chỉ: kiểm vai trò, tạo admin + tài khoản mẫu (`hr.demo`, `tbp.demo`, `nv.demo`, `kt.demo`, `gm.demo`, `moi.demo`), bù `TenKhongDau` | `Infrastructure/Data/DbInitializer.cs:44-67`; `Api/appsettings.Development.json:8-16` | **Không có seed nhân viên mẫu** ⇒ B3F.1 "HĐ cho 100% NV mẫu" thiếu nền (Q-3F-01) |
| Seed bằng migration (`HasData`) | Tổ chức (bộ phận FO, HK, FB, BEP, KT, AN, SM, HCNS, KTOAN… + chức danh), tham số, loại phụ cấp, lương tối thiểu vùng, quyền | `Seed/ToChucMacDinh.cs`, `ThamSoMacDinh.cs`, `CauHinhHopDongMacDinh.cs` | Có đủ danh mục để dựng NV mẫu |
| Liên kết tài khoản – NV | `NguoiDung.NhanVienId` (nullable) | `Infrastructure/Identity/NguoiDung.cs:14` | Seed mẫu phải gắn `nv.demo` / `tbp.demo` với NV để test "HĐ của tôi" và phạm vi bộ phận |
| DB dev | 1 NV, 1 HĐ hiệu lực, 0 phụ lục, 1 mẫu văn bản, 1 người ký, 0 biến động BH | Truy vấn chỉ đọc | Dữ liệu tay của người dùng – seed mẫu **không được ghi đè** |
| Thư mục `database/seed/` | Rỗng | `ls database/seed` | Vị trí dự kiến cho script / tệp mẫu |
| Mẫu .docx | Chưa có 4 mẫu chuẩn (D3C.1 ⬜). Có "mẫu khởi đầu" HĐ và phụ lục sinh trong bộ nhớ (`GET /tep/mau-khoi-dau/{loai}`), ghi rõ "cần pháp chế duyệt" | `Application/Services/HopDongLaoDong/InVanBan/NguonTepInVanBan.cs:44-75`, `MauKhoiDauPhuLuc.cs` | Có thể dựng 4 mẫu từ bản khởi đầu + nội dung pháp chế |
| Playwright | Chưa cài (`package.json` không có), chưa có thư mục `e2e` | `frontend/package.json`; rule `forms-state.md` | Thêm devDependency mới ⇒ cần duyệt (Q-3F-04) |
| Cổng chạy | API `http://localhost:5188`; Vite 5173 proxy `/graphql`, `/tep`, `/health` | `launchSettings.json:8`; `frontend/vite.config.ts:19-23` | `webServer` của Playwright dùng được |

## 3. B3F.1 – Dữ liệu mẫu

### 3.1 Kịch bản dữ liệu (gộp 06 B3F.1 và 07 §5)

| # | NV mẫu (bộ phận) | Tình huống HĐ | Phục vụ |
|---|---|---|---|
| 1 | Lễ tân (FO-LT) – gắn `nv.demo` | Thử việc **sắp kết thúc** (≤ 30 ngày) | Cảnh báo `THU_VIEC_SAP_KET_THUC`, HĐ của tôi, E2E-33 |
| 2 | Nhà hàng (FB-NH) | XĐTH lần 1, **sắp hết hạn** (~20 ngày) | `HOP_DONG_SAP_HET_HAN`, tái ký (E2E-31), TC-CB-03 |
| 3 | Bếp nóng (BEP-NONG) | XĐTH lần 2 **sắp hết hạn** | Gợi ý KXĐTH (lần 3), TBP F&B không thấy |
| 4 | Buồng (HK-BP) | KXĐTH có **2 phụ lục** (tăng lương, phụ cấp) | Dòng thời gian lương, E2E-35 |
| 5 | Bar (FB-BAR) | Thời vụ 20 ngày | TC-BH-02 (không đóng BH) |
| 6 | An ninh (AN) | Đã nghỉ việc, HĐ `CHAM_DUT` | Lọc / không cảnh báo |
| 7 | Room Service (FB-RS) – gắn `tbp.demo` (trưởng bộ phận F&B) | KXĐTH | Phạm vi TBP (E2E-37) |
| 8 | Lễ tân | HĐ `NHAP` (do tiếp nhận) + HĐ `CHO_DUYET` | Hàng chờ GM (E2E-32), "HĐ của tôi" không thấy nháp |

Thêm: 2 người ký đại diện (GM mặc định + Phó GM), lương tối thiểu vùng 2 mốc (đã seed ở 3A – cần xác minh khi làm), 4 mẫu D3C.1 (mục 4).

### 3.2 Quy tắc dữ liệu mẫu (đề xuất)

- **Ngày tương đối**: tính ngày theo "hôm nay" lúc seed (`TimeProvider`) để cảnh báo luôn đúng. Seed cứng ngày thì sau vài tuần dữ liệu cảnh báo hết giá trị.
- **Idempotent**: nhận diện theo mã NV mẫu (vd. tiền tố `DEMO`) và số HĐ; chạy lại không nhân bản dữ liệu, không sửa bản ghi không có tiền tố.
- **Chỉ môi trường Development / E2E**: bật bằng cờ cấu hình mới (vd. `Seed:DuLieuMau`), mặc định `false`; **không bao giờ chạy ở Production** (CLAUDE.md §10).
- **Ghi trực tiếp entity hay qua service**: đề xuất ghi entity với trạng thái cuối, kèm lịch sử tối thiểu. Đi qua service sẽ kéo theo quy trình duyệt / in / ký và phải giả lập nhiều quyền. Đổi lại, dữ liệu mẫu **không** sinh biến động BH tự động; nếu cần cho UAT, seed riêng.
- **Lương** dùng số tròn, đặt trên mức tối thiểu vùng I, để cảnh báo W6002 / quy tắc 3B không chặn.

### 3.3 Tác động CSDL

Không đổi schema. Chỉ có **dữ liệu** khi bật cờ. Không tạo migration (dữ liệu demo không đi qua `HasData` để tránh lẫn vào môi trường thật).

## 4. D3C.1 – 4 mẫu .docx chuẩn

| Mẫu | Loại văn bản / loại HĐ | Nguồn nội dung đề xuất |
|---|---|---|
| HĐ thử việc | `HOP_DONG` / `THU_VIEC` | Mẫu khởi đầu HĐ + điều khoản thử việc (BLLĐ 2019 Đ.24–27) |
| HĐ XĐTH | `HOP_DONG` / `XAC_DINH_THOI_HAN` (dùng chung cho `THOI_VU` – PRD §11.2 #15) | Mẫu khởi đầu HĐ (NĐ 145/2020 / TT 10/2020 – nội dung chủ yếu) |
| HĐ KXĐTH | `HOP_DONG` / `KHONG_XAC_DINH_THOI_HAN` | Như trên, bỏ thời hạn |
| Phụ lục | `PHU_LUC` | `MauKhoiDauPhuLuc` (3D) |

- **Không thể tự chốt nội dung pháp lý**: Claude soạn bản nháp đầy đủ trường trộn; HR / pháp chế duyệt câu chữ và so với mẫu giấy KS đang dùng (UAT dòng 1–2). Q-3F-03.
- Lưu tệp nguồn tại `database/seed/mau-van-ban/*.docx` (đề xuất). Nạp bằng seed mẫu (mục 3) **chỉ khi** loại tương ứng chưa có mẫu hoạt động, để không đè mẫu HR đã tải lên (DB dev đang có 1 mẫu).
- Kiểm tra bắt buộc trước khi nạp: tải thử qua `taiLenMauVanBan` (bước phân tích trường khi tải lên) không có lỗi, không có trường lạ (W6003); in thử 3 HĐ + 1 phụ lục.
- Mẫu lỗi cho kiểm thử (07 §5: vòng lặp mở, run bị tách) đặt trong thư mục test (`backend/tests/.../TepMau/`), **không** nạp vào DB.

## 5. T3F.1 – E2E Playwright

### 5.1 Kiến trúc đề xuất (chờ duyệt)

| Mục | Đề xuất |
|---|---|
| Gói | `@playwright/test` (devDependency của `/frontend`) + trình duyệt Chromium (`npx playwright install chromium`) |
| Cấu hình | `frontend/playwright.config.ts`; test trong `frontend/e2e/`; `webServer` chạy `npm run dev` (5173); API chạy riêng |
| CSDL | **DB riêng `HotelHR_E2E`** (chuỗi kết nối qua biến môi trường), tạo bằng `dotnet ef database update` + seed mẫu; chạy lại = xóa và tạo lại DB. **Không chạy trên `HotelHR_Dev`** (có dữ liệu tay) và không bao giờ trên Production |
| Đăng nhập | `globalSetup` đăng nhập 5 vai trò (`hr.demo`, `gm.demo`, `tbp.demo`, `nv.demo`, `admin`) ⇒ lưu `storageState` |
| Bộ chọn | Ưu tiên role / label theo i18n `vi`; thêm `data-testid` khi Win* không có role rõ – sửa component phải theo quy trình FE |
| Tải tệp | `page.waitForEvent('download')` kiểm tên `.docx` (E2E-33) |
| Song song | `workers: 1` (các luồng dùng chung NV mẫu và thay đổi trạng thái) |
| Lệnh | `npm run e2e` (đề xuất script mới) |

### 5.2 Kịch bản và API được dùng (Existing)

| E2E (07 §4) | API chính | Dữ liệu mẫu | Phụ thuộc |
|---|---|---|---|
| E2E-31 lập XĐTH từ hồ sơ NV, lỗi lương BH rồi sửa, trình | `goiYHopDong`, `taoHopDongLaoDong`, `trinhDuyetHopDong` | NV #2 | 3B |
| E2E-32 GM trả lại → HR sửa, trình lại → GM duyệt | `tongQuanDashboard.hangChoDuyet`, `traLaiHopDong`, `capNhatHopDong`, `duyetHopDong` | NV #8 | 3B |
| E2E-33 in trình ký → tải .docx → xác nhận ký → hiệu lực, NV chính thức | `thongTinIn`, `inTrinhKyHopDong`, `GET /tep/van-ban-in/{id}`, `xacNhanDaKyHopDong`, `kichHoatHopDong` | NV #1 + mẫu D3C.1 | 3C, mẫu chuẩn |
| E2E-34 tải mẫu có trường lạ → W6003 → phiên bản 2 | `taiLenMauVanBan`, `taiLenPhienBanMauVanBan`, `truongTronMauVanBan` | tệp mẫu lỗi trong `e2e/fixtures` | 3C |
| E2E-35 phụ lục tăng lương → duyệt → in → ký → tab lương | API phụ lục 3D (`inTrinhKyPhuLuc`, `xacNhanDaKyPhuLuc`, `kichHoatPhuLuc`), `luongApDungTheoKhoang` | NV #4 | 3D |
| E2E-36 drawer chỉ đọc, "Sửa" điều hướng | `danhSachHopDong`, `chiTietHopDong` | bất kỳ | 3B |
| E2E-37 TBP không thấy lương / nút lập; NV xem HĐ của tôi | `danhSachHopDong`, `hopDongCuaToi` | NV #1, #7 | 3B |
| E2E-38 en/fr trên trang in và danh sách | – | – | i18n |
| *E2E-39 (đề xuất mới)* Dashboard cảnh báo → drawer → "Lập HĐ chính thức" | `canhBaoHopDong`, `goiYHopDong` | NV #1, #2 | **3E** |

Luồng E2E thay đổi trạng thái HĐ mẫu ⇒ thứ tự chạy cố định, hoặc reset DB trước mỗi file. **Cleanup**: xóa DB E2E sau cùng hoặc giữ lại để xem lỗi (`--keep-db`).

## 6. T3F.2 – UAT

| Hạng mục (07 §6) | Chuẩn bị của dev | Người quyết định |
|---|---|---|
| Rà 4 mẫu chuẩn, in thử 3 HĐ + 1 phụ lục, mở bằng Word của KS | Mẫu D3C.1 + dữ liệu mẫu | HR / pháp chế |
| Duyệt GM trên điện thoại | Kiểm responsive Dashboard / chi tiết | GM |
| Cảnh báo hết hạn khớp danh sách HR theo dõi tay | Tab "Sắp hết hạn" + xuất Excel (3E) | HR |
| Đối chiếu biến động BHXH 1 tháng | Phụ thuộc Q-3E-17 | HR / kế toán BH |
| Trả lời PRD §11.2 | Danh sách câu còn mở: #15 (thời vụ / mẫu riêng), #16 (lương tối thiểu vùng), #19 (lưu bản in), #20 (đề xuất tăng lương), #21 (ngày chấm dứt theo QĐ), #22 (thỏa thuận); #14 đã chốt | HR |
| Ký biên bản nghiệm thu M3 | Báo cáo kết quả E2E + danh sách lỗi | Người dùng |

Nơi ghi kết quả UAT: `docs/module-3/uat-ket-qua.md` (đề xuất) hoặc `TIEN_DO.md` mục nhật ký.

## 7. Tiêu chí hoàn thành 3F

- Seed mẫu chạy 2 lần không nhân bản; tắt cờ thì không ghi gì.
- 4 mẫu nạp được, phân tích không lỗi, in ra mở được bằng Word.
- `npx playwright test` pass E2E-31…38 (+39 nếu duyệt) trên DB E2E; báo cáo HTML lưu ngoài repo, hoặc vào thư mục bị `.gitignore`.
- Checklist UAT được HR xác nhận; câu hỏi PRD §11.2 được trả lời hoặc chuyển backlog.

## 8. Rủi ro

| Rủi ro | Mức | Giảm thiểu |
|---|---|---|
| E2E chạy nhầm trên DB dev / Production làm hỏng dữ liệu | Critical | DB riêng; script kiểm tên DB phải chứa `E2E` trước khi chạy |
| Bộ chọn E2E giòn vì Win* thiếu role / label | Medium | `data-testid` có chủ đích; ưu tiên `getByRole` |
| Nội dung pháp lý mẫu chưa được pháp chế duyệt | High | Mẫu ghi "BẢN NHÁP" đến khi HR xác nhận |
| Dữ liệu mẫu lệch quy tắc nghiệp vụ (bỏ qua service) | Medium | Test đối chiếu: HĐ mẫu qua `KiemTraHopDong` không có lỗi chặn |
| UAT kéo dài vì câu hỏi PRD còn mở | Medium | Gửi danh sách câu hỏi trước buổi UAT |

## 9. Câu hỏi cần người dùng chốt

| ID | Câu hỏi | Mức | Đề xuất |
|---|---|---|---|
| Q-3F-01 | Repo chưa có seed NV mẫu. Làm seed demo mới (NV + HĐ + phụ lục), bật bằng cờ `Seed:DuLieuMau` chỉ ở Development / E2E? | High | Có – seed bằng code trong `Infrastructure/Data/Seed`, idempotent theo tiền tố `DEMO` |
| Q-3F-02 | Danh sách 8 NV mẫu ở 3.1 đã đủ? Có cần NV ở bộ phận BO (Kế toán) để test `NhomLaoDong` BO? | Medium | Thêm 1 NV Kế toán (BO) |
| Q-3F-03 | Nội dung 4 mẫu: người dùng / HR cung cấp mẫu giấy hiện dùng, hay Claude soạn bản nháp theo BLLĐ 2019 để pháp chế sửa? | High | Claude soạn nháp từ mẫu khởi đầu; HR duyệt ở UAT |
| Q-3F-04 | Cho phép thêm devDependency `@playwright/test` và tải Chromium? | High | Có (chỉ dev, không vào bundle) |
| Q-3F-05 | DB E2E riêng (`HotelHR_E2E` trên `.\SQLEXPRESS`, tạo / xóa tự động) | High | Có |
| Q-3F-06 | Thêm E2E-39 cho cảnh báo 3E vào 07 §4 | Low | Có |
| Q-3F-07 | Gắn `nv.demo` và `tbp.demo` vào NV mẫu (sửa `NguoiDung.NhanVienId` khi seed) có ảnh hưởng tài khoản người dùng đang dùng thử không? | Medium | Chỉ gắn khi tài khoản đang chưa gắn NV |
| Q-3F-08 | Biến động BH cho dữ liệu mẫu: không sinh (ghi entity trực tiếp), hay seed kèm để UAT đối chiếu? | Low | Không sinh; UAT dùng luồng thật (kích hoạt một HĐ mới) |
| Q-3F-09 | Ai tham gia UAT, thời điểm; nơi lưu biên bản | Medium | Người dùng chỉ định |
