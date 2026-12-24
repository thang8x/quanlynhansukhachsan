# Module 2 – Hồ sơ nhân viên, Bộ phận & Tuyển dụng

> Tham chiếu: [PRD §3](../PRD.md#3-phân-hệ-1--hồ-sơ-nhân-viên--bộ-phận) (§3.1–§3.7.6) · [ROADMAP M2](../ROADMAP.md#m2--hồ-sơ-nhân-viên--bộ-phận) · [THIET_KE_CSDL.md](../THIET_KE_CSDL.md) · Quy tắc: [CLAUDE.md](../../CLAUDE.md)
> Ngày lập: 2026-12-18 · Trạng thái: **Thiết kế – sẵn sàng triển khai đợt 2A** · Nền tảng: [Module 0](../module-0/README.md) (đăng nhập, phân quyền động, menu, Dashboard) đã xong

Module 2 số hóa **tổ chức** (bộ phận, chức danh, cấp bậc), **hồ sơ nhân viên** và **vòng đời nhân sự trước hợp đồng**: tuyển dụng → tiếp nhận → điều chuyển / bổ nhiệm → thôi việc. Các module M3–M6 (hợp đồng, ca, công, lương, BH) đều đọc dữ liệu từ đây.

## 1. Bộ tài liệu (theo quy trình CLAUDE.md)

| Bước quy trình | File | Nội dung | Người đọc chính |
|---|---|---|---|
| 1. Phân tích yêu cầu | [01-dac-ta-yeu-cau.md](01-dac-ta-yeu-cau.md) | Tác nhân, use case, yêu cầu chức năng FR (tiêu chí chấp nhận), quy tắc nghiệp vụ BR, từ điển dữ liệu form, NFR | BA, HR, cả nhóm |
| 2. Thiết kế chi tiết | [02-thiet-ke-nghiep-vu.md](02-thiet-ke-nghiep-vu.md) | Flowchart / sequence / state cho từng chức năng, luồng ngoại lệ và mã lỗi | BA, BE |
| 2. Thiết kế chi tiết | [03-thiet-ke-csdl.md](03-thiet-ke-csdl.md) | Delta CSDL: bảng mới, cột mới, enum, seed, view, kế hoạch migration | BE, DBA |
| 2. Thiết kế chi tiết | [04-thiet-ke-api.md](04-thiet-ke-api.md) | Hợp đồng GraphQL: type, input, payload, mã lỗi, policy, phạm vi, upload | BE, FE |
| 2. Thiết kế chi tiết | [05-thiet-ke-giao-dien.md](05-thiet-ke-giao-dien.md) | Sitemap, route, menu, wireframe, component Win11 mới, microcopy | FE, thiết kế |
| 3. Kế hoạch phát triển | [06-ke-hoach-trien-khai.md](06-ke-hoach-trien-khai.md) | WBS 6 đợt (2A–2F), task B/F, phụ thuộc, ước lượng, Gantt | Cả nhóm |
| 5. Kiểm thử | [07-ke-hoach-kiem-thu.md](07-ke-hoach-kiem-thu.md) | Chiến lược 3 tầng (unit / GraphQL / Playwright), test case TC ↔ FR, UAT | QA, HR |
| Phân tích bổ sung | [08-phan-tich-du-bao-nhu-cau-nhan-su.md](08-phan-tich-du-bao-nhu-cau-nhan-su.md) | KPI, ưu tiên xử lý, biểu đồ và điều kiện dự báo nhu cầu theo mùa | HR, TBP/HOD, BA, BE/FE |
| Theo dõi | [TIEN_DO.md](TIEN_DO.md) | Báo cáo tiến trình từng task, nợ kỹ thuật | Cả nhóm |

## 2. Phạm vi

**Trong phạm vi** – ROADMAP lát cắt 2.0 → 2.11:

| Lát cắt | Nội dung | Đợt |
|---|---|---|
| 2.0 | Danh mục dùng chung + **danh mục tỉnh thành** (nơi sinh, quê quán) | 2A |
| 2.1 – 2.2 | Bộ phận (cây), chức danh, cấp bậc + seed mặc định | 2A |
| 2.3 – 2.4 | Hồ sơ NV, người phụ thuộc, chứng chỉ, tài liệu | 2B |
| 2.6 – 2.7 | Hồ sơ của tôi; lọc phạm vi dữ liệu (toàn KS / bộ phận / cá nhân) | 2B |
| 2.9 | Tài khoản, vai trò, ma trận quyền, nhật ký đăng nhập (UI) | 2C |
| 2.5 + 2.10 | Quyết định nhân sự: tiếp nhận, bổ nhiệm/miễn nhiệm, điều chuyển, khen thưởng/kỷ luật, thôi việc | 2D |
| 2.11 | Tuyển dụng: phiếu nhu cầu, hồ sơ tuyển dụng, phỏng vấn, đề nghị, **tiếp nhận tự động → NV**, tái tuyển; phân tích ưu tiên & dự báo (§3.7.6; phần mở rộng chưa xếp lịch) | 2E (quy trình lõi) / chưa lập lịch phần mở rộng |
| 2.8 | Dashboard dữ liệu thật (KPI, cảnh báo chứng chỉ, hàng chờ) + seed 50 NV + nghiệm thu | 2F |

**Ngoài phạm vi**
- Hợp đồng, phụ lục, lương/phụ cấp → **M3** (QĐ *thay đổi lương* và bước sinh HĐ thử việc khi tiếp nhận để `TODO(M3)`).
- Kiểm tra phép tồn khi nghỉ việc → **M4**; chặn áp dụng QĐ vào kỳ lương đã khóa → **M5** (khi có `KyLuong`).
- Onboarding checklist, cổng ứng viên online, đăng tin tuyển dụng ra ngoài (PRD §1.2).
- Liên kết tỉnh thành cho địa chỉ / nơi cấp CCCD (PRD §11.2 #12 – giữ văn bản ở M2).
- Bắt buộc giấy khám sức khỏe / chứng chỉ ATTP khi tiếp nhận vào khối Bếp, F&B (01 §5.3) – **hoãn** theo quyết định người dùng 2026-12-21, đưa vào backlog.

## 3. Quyết định thiết kế

| # | Quyết định | Lý do |
|---|---|---|
| D1 | NV mới đi đường chuẩn **`tiepNhanUngVien`** (từ hồ sơ tuyển dụng). `taoNhanVien` chỉ dành cho **khởi tạo dữ liệu NV hiện hữu / import**, bắt buộc nhập lý do | PRD §3.4, §3.7 – mọi NV mới có nguồn gốc nhu cầu được duyệt; HR không nhập lại |
| D2 | **Điều chuyển, bổ nhiệm/miễn nhiệm, thôi việc luôn đi qua quyết định** (`QuyetDinhNhanSu`). `dieuChuyenNhanVien`, `choNghiViec` là mutation tiện ích sinh QĐ `Nhap` – không sửa thẳng trường công việc của NV | PRD §3.6 "quyết định là chứng từ gốc"; một đường ghi `LichSuCongTac` duy nhất |
| D3 | Lọc phạm vi bằng helper dùng chung `LocTheoPhamVi(IQueryable<NhanVien>, maQuyen)` dựa trên `ICurrentUser.PhamVi()` + `NhanVienId` của người dùng; phạm vi **bộ phận gồm cả bộ phận con** | Một chỗ duy nhất áp phạm vi cho NV, QĐ, tuyển dụng, Dashboard; TBP khối cha (vd. Tiền sảnh) thấy cả Lễ tân, Concierge |
| D4 | **Che trường nhạy cảm** (CCCD, MST, mã BHXH, STK) ở tầng GraphQL type: chỉ trả giá trị khi người xem có `NHAN_VIEN.XEM` toàn KS, hoặc là chính chủ; ngược lại trả dạng che (`••••1234`) | PRD §10; TBP vẫn xem được hồ sơ chuyên môn của bộ phận |
| D5 | Lưu tệp qua abstraction **`ILuuTruTep`** (thư mục cấu hình `LuuTruTep:ThuMucGoc`); tải bằng endpoint `GET /tep/{id}` có kiểm quyền, **không** phục vụ static | Tệp CV/CCCD là dữ liệu cá nhân; đổi sang blob storage sau không ảnh hưởng nghiệp vụ |
| D6 | `TinhThanh` là **bảng riêng** có `SapNhapVaoId` (34 hiện hành + 29 tên cũ) | Bảng chung `DanhMuc` không có quan hệ cha–con; báo cáo cần quy tên cũ về đơn vị hiện hành |
| D7 | Mã tự sinh (`NV000123`, `UV000123`, `YCTD-2026-0001`) = **max + 1 trong transaction**; unique index chặn trùng, xung đột thì thử lại 1 lần | THIET_KE_CSDL #11 – SQLite (test) không có `SEQUENCE` |
| D8 | Danh sách lớn dùng **cursor pagination** + `[UseFiltering]`/`[UseSorting]`; tìm kiếm không dấu bằng cột chuẩn hóa `TenKhongDau` | PRD §9.1; tìm "nguyen van" ra "Nguyễn Văn" không phụ thuộc collation |
| D9 | Báo cáo nhiều bảng dùng **view SQL**: `vw_KpiNhanSu`, `vw_TienDoTuyenDung`; viết cú pháp chung chạy cả SQLite | CLAUDE.md quy tắc 5; test được bằng `SqliteTestHost` |
| D10 | **Máy trạng thái** (phiếu nhu cầu, hồ sơ tuyển dụng, đề nghị, quyết định) khai báo ở Domain dạng bảng chuyển trạng thái hợp lệ, có unit test đầy đủ | Một nguồn sự thật cho BE và cho FE (nút hành động hiện theo trạng thái) |
| D11 | Tiêu chí phỏng vấn là **danh mục chung** `TIEU_CHI_PHONG_VAN` (thang 1–5), HR thêm/ngừng được | PRD §11.2 #13 – một bộ tiêu chí chung, cấu hình được |
| D12 | `ICurrentUser` bổ sung `NhanVienId` (claim `nhan_vien` trong access token) | Lọc phạm vi bộ phận/cá nhân không phải tra `NguoiDung` mỗi request |

**Phương án tạm áp dụng** (PRD §11.2 #9–#13, chờ HR xác nhận trước nghiệm thu 2.11): phiếu nhu cầu luôn qua GM · tái tuyển dùng lại hồ sơ NV cũ · lưu hồ sơ không trúng tuyển 12 tháng rồi ẩn danh, không có kho dự trữ · nơi sinh/quê quán chọn được tên tỉnh cũ · một bộ tiêu chí phỏng vấn chung.

## 4. Trình tự triển khai

```mermaid
flowchart LR
    A0[2A Nền tảng<br/>danh mục, tỉnh thành,<br/>tổ chức, component FE] --> B0[2B Hồ sơ NV<br/>chứng chỉ, tài liệu,<br/>phạm vi, hồ sơ của tôi]
    B0 --> C0[2C Tài khoản &<br/>ma trận quyền]
    B0 --> D0[2D Quyết định<br/>nhân sự]
    C0 --> D0
    D0 --> E0[2E Tuyển dụng<br/>& tiếp nhận]
    E0 --> F0[2F Dashboard, seed 50 NV,<br/>E2E, nghiệm thu]
    C0 --> F0
```

| Đợt | Task (chi tiết ở [06](06-ke-hoach-trien-khai.md)) | Tiêu chí xong của đợt |
|---|---|---|
| 2A | B2A.1–B2A.4 · F2A.1–F2A.4 | HR quản lý được danh mục, tỉnh thành, cây bộ phận, chức danh, cấp bậc; 6 component Win11 mới có trang demo |
| 2B | B2B.1–B2B.6 · F2B.1–F2B.5 | Tạo/sửa NV đủ tab; TBP chỉ thấy NV bộ phận mình; NV xem/sửa hạn chế hồ sơ của mình |
| 2C | B2C.1–B2C.4 · F2C.1–F2C.3 | Admin tạo vai trò tùy biến, chỉnh ma trận có hiệu lực ≤ 15 phút; tài khoản demo liên kết hồ sơ NV |
| 2D | B2D.1–B2D.5 · F2D.1–F2D.3 | Bổ nhiệm TBP bằng QĐ cập nhật đúng trưởng BP; thôi việc khóa tài khoản |
| 2E | B2E.1–B2E.7 · F2E.1–F2E.5 | Trọn quy trình tuyển dụng → tiếp nhận tạo NV đầy đủ, không nhập lại |
| 2F | B2F.1–B2F.3 · F2F.1 · T2F.1–T2F.3 | Dashboard dữ liệu thật; ≥ 50 NV mẫu; bộ E2E Playwright xanh; biên bản UAT |

> Theo CLAUDE.md: mỗi đợt làm **theo chiều dọc** DB → GraphQL → Vue UI; trước khi đóng mỗi task chạy `dotnet build`, `dotnet test`, `npm run build`. Thay đổi entity → migration + `/database/schema.sql` (skill `ef-sql-sync`).

> **Phạm vi mới:** báo cáo [08](08-phan-tich-du-bao-nhu-cau-nhan-su.md) phân tích phần mở rộng FR-TD-18. Đây là tài liệu yêu cầu/đề xuất; chưa có triển khai, chưa thay đổi trạng thái task hoặc cam kết lịch 2F.

## 5. Ma trận truy vết (tóm tắt)

| Lát cắt | Yêu cầu ([01](01-dac-ta-yeu-cau.md)) | Thiết kế ([02](02-thiet-ke-nghiep-vu.md)) | Task ([06](06-ke-hoach-trien-khai.md)) | Kiểm thử ([07](07-ke-hoach-kiem-thu.md)) |
|---|---|---|---|---|
| 2.0 Danh mục & tỉnh thành | FR-DM-01…05 | §1 | B2A.1, F2A.2 | TC-DM-* |
| 2.1–2.2 Tổ chức | FR-TC-01…06 | §2 | B2A.2–B2A.3, F2A.3 | TC-TC-* |
| 2.3–2.4 Hồ sơ NV | FR-NV-01…11 | §3–§4 | B2B.2–B2B.4, F2B.1–F2B.3 | TC-NV-* |
| 2.6–2.7 Cá nhân & phạm vi | FR-CN-01…02, FR-PV-01…03 | §5 | B2B.1, B2B.5–B2B.6, F2B.4–F2B.5 | TC-CN-*, TC-PV-* |
| 2.9 Tài khoản & quyền | FR-TK-01…09 | §6 | B2C.*, F2C.* | TC-TK-* |
| 2.5 + 2.10 Quyết định | FR-QD-01…09 | §7 | B2D.*, F2D.* | TC-QD-* |
| 2.11 Tuyển dụng | FR-TD-01…18 | §8, báo cáo [08](08-phan-tich-du-bao-nhu-cau-nhan-su.md) | B2E.*, F2E.*; phần mở rộng cần xếp lịch | TC-TD-* |
| 2.8 Dashboard | FR-DB-01…03 | §9 | B2F.1, F2F.1 | TC-DB-* |

## 6. Definition of Done – Module 2
- [ ] `dotnet build` + `dotnet test` pass; mỗi service mới có unit test, mỗi mutation có ít nhất 1 test GraphQL (quyền + lỗi nghiệp vụ).
- [ ] 3 migration (`ThemTinhThanh`, `ThemToChucMacDinh`, `ThemTuyenDung`) + `/database/schema.sql` cập nhật; [THIET_KE_CSDL.md](../THIET_KE_CSDL.md) lên v2.1.
- [ ] `backend/schema.graphql` xuất lại; `npm run codegen` + `npm run build` pass; kiểu `Date`/`DateTime`/`Decimal`/non-null khớp (PRD §9.1).
- [ ] Mọi resolver M2 có `[Authorize(Policy = <mã quyền>)]` và lọc phạm vi qua `LocTheoPhamVi`.
- [ ] Giao diện tuân thủ skill `win11-fluent-ui`; file ≤ 300 dòng (skill `coding-conventions`).
- [ ] Bộ Playwright E2E M2 xanh; UAT với HR ký biên bản ([07 §6](07-ke-hoach-kiem-thu.md#6-checklist-uat-cho-hr)).
- [ ] Deliverable ROADMAP M2 đạt; registry menu chuyển các mục M2 từ "Sắp có" sang "Sẵn sàng".

## 7. Rủi ro & cách xử lý

| Rủi ro | Ảnh hưởng | Xử lý |
|---|---|---|
| Dữ liệu sáp nhập tỉnh thành seed sai mã/tên | Báo cáo theo địa phương sai | Seed từ danh mục đơn vị hành chính chính thức; HR/Admin rà trước khi chạy migration; mã sai sửa được qua `capNhatTinhThanh` |
| Tiếp nhận ứng viên lỗi giữa chừng | NV "nửa vời", phiếu đếm sai | Toàn bộ 7 bước trong **một transaction**; `RowVersion` trên phiếu nhu cầu chặn tiếp nhận đồng thời vượt số lượng |
| Hai HR tạo NV cùng lúc trùng mã | Lỗi unique | D7: thử lại 1 lần; test song song trong `MaTuSinhTests` |
| HR chưa xác nhận phương án tạm (§11.2 #9–#13) | Phải sửa sau | Các điểm này cấu hình được hoặc cô lập trong service (`IQuyTrinhDuyetTuyenDung`), đổi không cần migration |
| Phạm vi bộ phận theo cây gây truy vấn đệ quy chậm | Danh sách NV chậm | Cache danh sách Id bộ phận con theo request (cây ≤ 50 nút); index (BoPhanId, TrangThai) đã có |
| Tệp tải lên chứa mã độc / quá lớn | An toàn, dung lượng | Giới hạn đuôi & kích thước bằng tham số; tên tệp lưu là GUID; tải xuống với `Content-Disposition: attachment` |
| Form NV quá nhiều trường | UX nặng | Chia tab, lưu theo tab, chỉ bắt buộc nhóm định danh khi tạo trực tiếp ([05](05-thiet-ke-giao-dien.md)) |
