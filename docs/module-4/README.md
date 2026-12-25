# Module 4 – Nghỉ phép, Nghỉ bù & Tăng ca

> PRD: [§6](../PRD.md#6-phân-hệ-4--nghỉ-phép-nghỉ-bù--tăng-ca) (v0.12 – 2026-12-23) · Phân tích: [analyze/](analyze/README.md) · Lộ trình: [ROADMAP M4](../ROADMAP.md#m4--nghỉ-phép-nghỉ-bù--tăng-ca) · Kế thừa: [Module 3](../module-3/README.md)
> Trạng thái: **thiết kế xong – chờ duyệt G3 / G4** (2026-12-23) · Chưa viết code, chưa tạo migration. Tiến độ: [TIEN_DO.md](TIEN_DO.md)

Module 4 quản lý **đơn nghỉ, quỹ phép năm, tăng ca và nghỉ bù**:
- NV gửi đơn nghỉ đúng loại; TBP lập phiếu OT; duyệt 1–2 cấp.
- Số dư phép / nghỉ bù ghi bằng sổ bút toán, cấp – chuyển năm – hết hạn tự động.
- Giờ OT phân đoạn theo loại ngày và giờ đêm (kể cả ca qua đêm), có hệ số snapshot – đầu vào chuẩn cho tính lương (M6).
- Cuối tháng HR chốt kỳ đơn từ và xuất tổng hợp nghỉ / OT cho Kế toán.

> Đánh số lại (PRD v0.12 §11.1 #27): trước đây phần này là "đợt 4C" của mốc *Ca, Chấm công, Nghỉ & OT*. Nay **M4 = Nghỉ phép, Nghỉ bù & Tăng ca**; Ca & Chấm công thành **M5**, Lương **M6**, BH & Thuế **M7**.

## 1. Bộ tài liệu (theo quy trình CLAUDE.md)

| # | Tài liệu | Giai đoạn | Nội dung |
|---|---|---|---|
| 1 | [01-dac-ta-yeu-cau.md](01-dac-ta-yeu-cau.md) | Phân tích yêu cầu | Tác nhân, use case, FR, BR, từ điển dữ liệu form, NFR |
| 2 | [02-thiet-ke-nghiep-vu.md](02-thiet-ke-nghiep-vu.md) | Thiết kế nghiệp vụ | Máy trạng thái, luồng gửi / duyệt / hủy, sổ bút toán, engine phân đoạn OT, job, ngoại lệ |
| 3 | [03-thiet-ke-csdl.md](03-thiet-ke-csdl.md) | Thiết kế BE – dữ liệu | Delta CSDL, enum, seed, tham số, quyền, kế hoạch migration |
| 4 | [04-thiet-ke-api.md](04-thiet-ke-api.md) | Thiết kế BE – API | SDL GraphQL, query / mutation, mã lỗi |
| 5 | [05-thiet-ke-giao-dien.md](05-thiet-ke-giao-dien.md) | Thiết kế FE | Sitemap / route, wireframe, badge, i18n & mã thông báo |
| 6 | [06-ke-hoach-trien-khai.md](06-ke-hoach-trien-khai.md) | Kế hoạch | WBS theo đợt 4A–4F, phụ thuộc, cổng chất lượng, rủi ro |
| 7 | [07-ke-hoach-kiem-thu.md](07-ke-hoach-kiem-thu.md) | Kiểm thử | Test case ↔ FR, E2E Playwright, dữ liệu kiểm thử, UAT |
| – | [TIEN_DO.md](TIEN_DO.md) | Theo dõi | Trạng thái task, nhật ký, nợ kỹ thuật |

## 2. Phạm vi

| Lát cắt | Nội dung | Đợt |
|---|---|---|
| 4.1 | Danh mục loại nghỉ, ngày lễ, định mức phép, tham số, quyền, lịch quy ước + ngày nghỉ tuần khai báo | 4A |
| 4.2 | Sổ bút toán, job cấp phép / tích lũy, **kỳ phép năm** (chốt năm, chốt tồn ⇒ quy đổi tiền – v0.13), điều chỉnh, nhập số dư đầu kỳ, số dư | 4B |
| 4.3 | Đơn nghỉ: tính ngày, gửi (kể cả đơn hộ), duyệt 1–2 cấp, hủy, tín hiệu tạm dừng BHXH | 4C |
| 4.4 | Phiếu OT: phân đoạn, hệ số, trần, duyệt, xác nhận giờ, báo cáo | 4D |
| 4.5 | Nghỉ bù: quy đổi, lễ trùng ngày nghỉ tuần, FIFO, hết hạn; nghỉ việc; chốt kỳ đơn từ; tổng hợp tháng | 4E |
| 4.6 | Dữ liệu mẫu, E2E, UAT | 4F |

**Ngoài phạm vi M4**
- Ca, mẫu xoay vòng, lịch phân ca, đổi ca, chấm công, bảng công (M5). M4 dùng **lịch quy ước** và **giờ TBP xác nhận**; M5 thay nguồn qua giao diện `ILichLamViecNguon` / `IGioThucTeNguon`.
- Tính tiền OT, phụ cấp đêm, tiền phép / nghỉ bù khi nghỉ việc (M6). M4 chỉ xuất giờ / ngày.
- Kê khai BHXH, hồ sơ hưởng chế độ 01B-HSB (M7). M4 chỉ sinh biến động `ChoKeKhai`.
- Thông báo đẩy email / Zalo (backlog).

## 3. Quyết định thiết kế

| Mã | Quyết định | Lý do |
|---|---|---|
| D-M4-01 | **Tự đủ, cắm sau**: M4 tự quản lý `NgayLe`, dùng lịch quy ước (BO = T2–T6; Xoay ca = mọi ngày trừ CN, TBP / HR khai báo ngày nghỉ tuần khác), giờ OT do TBP xác nhận | Người dùng chọn 2026-12-23; giao được giá trị trước khi có M5 |
| D-M4-02 | Loại nghỉ là **bảng cấu hình** `LoaiNghiPhep`; enum `LoaiNghi` giữ làm *nhóm* cho engine | Q-4C-01; luật và chính sách nội bộ thay đổi |
| D-M4-03 | Số dư là **sổ bút toán** `SoDuNghi` (đã có), thêm khóa chống trùng `MaNguon` để job chạy lặp an toàn | BR-CN-02; kiểm toán được |
| D-M4-04 | OT **phân đoạn** tại 00:00 và 22:00 / 06:00, lưu `PhieuOTPhanDoan` kèm hệ số snapshot | Q-4C-11a; ca qua đêm sang ngày lễ |
| D-M4-05 | Ngày lễ có **loại**: theo luật / nghỉ bù lễ / công ty. BO nghỉ vào ngày nghỉ bù lễ do HR nhập; Xoay ca có ngày nghỉ tuần trùng lễ theo luật được cộng 8h nghỉ bù | BLLĐ Đ.111; Q-4C-16, Q-4C-21 |
| D-M4-06 | Làm ngày lễ của NV xoay ca được ghi bằng **phiếu OT loại lễ** (TBP lập được cho nhiều NV một lần). Tự công nhận từ lịch để M5 | M4 chưa có lịch; Q-4C-11b |
| D-M4-07 | Chốt kỳ đơn từ dùng `KyLuong.TrangThai = DaChotCong`, quyền `BANG_CONG.CHOT` / `BANG_CONG.MO_KHOA` | M5 chốt bảng công dùng chung cờ, không thêm quyền |
| D-M4-08 | Quỹ nghỉ bù chỉ ghi sổ khi **TBP xác nhận giờ**; trước đó hiển thị "dự kiến" | Q-4C-13; tránh dùng giờ chưa làm |
| D-M4-09 | Quyền mới duy nhất `PHEP.QUAN_LY` (52, HR toàn KS); HR thêm `DON.TAO` toàn KS (đơn hộ) | Q-4C-08, Q-4C-20 |
| D-M4-10 | Mã thông báo dải **7xxx** (E / W / N / Q) | Dải còn trống; M2–M3 dùng 0–6 |
| D-M4-11 | Quy tắc UI kế thừa M3: thêm / sửa = trang riêng; drawer chỉ xem; duyệt / từ chối / hủy / chốt = hộp thoại | Thống nhất toàn hệ thống |

## 4. Hiện trạng code liên quan (*đã xác minh* 2026-12-23)
- Entity đã có từ migration `ThemMoHinhDuLieuCotLoi`, **chưa có service / API / UI**:
  - `DonTu` (TPH: `DonNghiPhep`, `PhieuOT`, `DonDoiCa`, `DonGiaiTrinhChamCong`), `LichSuDuyet`, `SoDuNghi`.
  - `NgayLe(Ngay, Ten)`, `KyLuong`.
- Enum: `LoaiNghi`, `LoaiOT`, `LoaiQuyNghi`, `LoaiButToanNghi` (10 giá trị), `TrangThaiDon`, `HanhDongDuyet`, `HinhThucBuOT`, `LoaiDon`.
- Quyền đã seed: `DON.XEM/TAO/DUYET/DUYET_CAP2` (17–20), `BANG_CONG.*` (21–24). Quyền cuối cùng: 51.
- Dashboard: `LoaiYeuCauDuyet.NghiPhep = 1`, `TangCa = 2` đã có; khối hàng chờ chưa nối dữ liệu đơn.
- FE: menu `ca-nhan.don`, `don-tu.duyet` đang ở trạng thái "sắp có" với `moc: 'M4'`.

## 5. Câu hỏi còn chờ pháp chế / HR (không chặn thiết kế, phải xong trước UAT)

| ID | Nội dung | Phương án đang áp dụng |
|---|---|---|
| Q-4C-02 | Cách cấp phép | 01/01 cho NV đủ năm; năm đầu tích lũy theo tháng |
| Q-4C-03 | Đơn vị và cách đếm ngày | ½ ngày / giờ; việc riêng đếm ngày làm việc |
| Q-4C-04 | Định mức 14 / 16; mốc thâm niên | Theo chức danh; từ ngày vào làm gồm thử việc; năm tròn 5 năm tính tỷ lệ |
| Q-4C-11 | Phân đoạn qua 00:00; giờ lễ trong ca có tính trần | Phân đoạn; tham số `OT_LE_TRONG_CA_TINH_TRAN` = có |
| Q-4C-12 | Đơn giá giờ OT | Quyết ở M6; M4 chỉ xuất giờ |
| Q-4C-14 | Trả phần chênh khi nghỉ bù | Có – M4 xuất giờ phần chênh cho M6 |
