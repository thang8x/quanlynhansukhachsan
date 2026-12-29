# Module 6 – Tính lương

> PRD: [§7.1–§7.4](../PRD.md#7-phân-hệ-5--tính-lương-bảo-hiểm--thuế) và phần khấu trừ BH / thuế TNCN hằng tháng của §7.2, §7.6 (Phân hệ 5 trong PRD, mốc **M6** sau khi đánh số lại – PRD §11.1 #27).
> Lộ trình: [ROADMAP M6](../ROADMAP.md#m6--tính-lương) · Đầu vào: [Module 3](../module-3/), [Module 4](../module-4/README.md), [Module 5](../module-5/README.md) · Đầu ra cho M7 (BH & Thuế).
> Trạng thái: **Đã duyệt G0/G1 phân tích** (2026-12-27) · bộ 01–07 **Đã duyệt G1–G4** (2026-12-28, kèm CR-M6-01). Chưa viết code, chưa tạo migration.

Module 6 tính **lương tháng** từ bảng công đã chốt và dữ liệu hợp đồng, nghỉ, OT:
- **Cấu hình**: khoản lương, biểu thuế 5 bậc, tham số BH / giảm trừ / SVC / đoàn phí theo ngày hiệu lực.
- **Biến động**: thưởng, tạm ứng, khấu trừ, truy lĩnh / truy thu (nhập tay, import Excel), quỹ SVC, hệ số hiệu quả tháng.
- **Engine**: lương thời gian, lương hiệu quả, OT, phụ cấp, ăn ca, SVC, thanh toán khi nghỉ việc; khấu trừ BH, thuế TNCN, đoàn phí; snapshot tham số.
- **Kiểm soát**: Kế toán tính → GM duyệt → Kế toán khóa; bảng đã khóa bất biến, sai sót sửa ở kỳ sau.
- **Đầu ra**: phiếu lương (web + PDF), file chi trả ngân hàng, báo cáo quỹ lương; bảng đã khóa là đầu vào của M7.

## 1. Bộ tài liệu

| # | Tài liệu | Nội dung | Cổng | Trạng thái |
|---|---|---|---|---|
| – | [analyze/khai-quat-chuc-nang-m6.md](analyze/khai-quat-chuc-nang-m6.md) | Phân tích BA: pháp lý, quyền, hiện trạng code, quy trình, engine, đầu ra, chia đợt, **Q-M6-01..22** | G0/G1 | Đã duyệt |
| – | [analyze/](analyze/README.md) M6-AN-01..06 | Phân tích API **từng nhóm chức năng** (một tài liệu / nhóm để kiểm tra sau): cấu hình, biến động, tính lương, duyệt & khóa, phiếu lương, chi trả & báo cáo – mọi API Planned | G1/G3 | Đã duyệt |
| – | [analyze/engine-tinh-luong-hieu-nang.md](analyze/engine-tinh-luong-hieu-nang.md) M6-AN-07 | Phân tích kỹ thuật engine & hiệu năng, quyết định **KT-01..10** | G3 | Đã duyệt |
| 01 | [01-dac-ta-yeu-cau.md](01-dac-ta-yeu-cau.md) | Use case, FR, BR, NFR | G1 | Đã duyệt |
| 02 | [02-thiet-ke-nghiep-vu.md](02-thiet-ke-nghiep-vu.md) | Máy trạng thái, thuật toán engine, ngoại lệ | G2 | Đã duyệt |
| 03 | [03-thiet-ke-csdl.md](03-thiet-ke-csdl.md) | Delta add-only, seed, tham số, migration | G3 | Đã duyệt |
| 04 | [04-thiet-ke-api.md](04-thiet-ke-api.md) | SDL, query / mutation, mã 9xxx, ma trận quyền | G3 | Đã duyệt |
| 05 | [05-thiet-ke-giao-dien.md](05-thiet-ke-giao-dien.md) | Route, wireframe, i18n | G3 | Đã duyệt |
| 06 | [06-ke-hoach-trien-khai.md](06-ke-hoach-trien-khai.md) | Đợt 6A–6E, phụ thuộc, rủi ro | G4 | Đã duyệt |
| 07 | [07-ke-hoach-kiem-thu.md](07-ke-hoach-kiem-thu.md) | ≥ 20 tình huống lương, E2E, UAT | G4 | Đã duyệt |

## 2. Phạm vi

**Trong phạm vi**: cấu hình lương; biến động lương; engine tính lương tháng (NV lương tháng và lương giờ); khấu trừ BH NLĐ, thuế TNCN tháng, đoàn phí; duyệt / khóa; truy thu / truy lĩnh kỳ sau; phiếu lương web + PDF; file ngân hàng; báo cáo quỹ lương / OT / BH / thuế; hàng chờ Dashboard.

**Ngoài phạm vi**: kê khai BHXH, bảng đóng BH, C12, 05/KK, quyết toán thuế năm, chứng từ khấu trừ (M7); tạm ứng giữa kỳ tự động; hạch toán kế toán; gửi phiếu lương qua email / Zalo (backlog).

## 3. Quyết định đã có

| Mã | Quyết định | Ngày |
|---|---|---|
| D-M6-01 | Lập tài liệu theo **hai bước như M5**: phân tích khái quát + Q-M6 (G0/G1) trước, bộ 01–07 sau | 2026-12-27 |
| D-M6-02 | Phiếu lương **PDF sinh ở backend bằng thư viện .NET** (Production không có LibreOffice – deployment Phase 2); thư viện cụ thể và giấy phép chờ Q-M6-10 | 2026-12-27 |
| D-M6-03 | API lương được phân tích thành **tài liệu riêng theo nhóm** (M6-AN-01..06) và có tài liệu kỹ thuật engine / hiệu năng riêng (M6-AN-07) trước khi code | 2026-12-27 |
| D-M6-04 | Duyệt bộ 01–07 (G1–G4) | 2026-12-28 |
| D-M6-05 | **CR-M6-01 – hình thức chi SVC**: tham số `SVC_HINH_THUC_CHI_TRA` (`GOP_KY_LUONG` / `CHI_RIENG`) theo ngày hiệu lực. SVC **luôn** tính trong bảng lương (TNCT, thuế lũy tiến một lần / tháng, chung duyệt / khóa); `CHI_RIENG` chỉ tách **tiền chi**: file chi trả và phiếu lương có 2 phần Lương / SVC | 2026-12-28 |
