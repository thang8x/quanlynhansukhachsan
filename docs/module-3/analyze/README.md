# Phân tích chi tiết – Module 3 (Hợp đồng lao động)

> Lập theo skill `business-analyze` (`.claude/skills/business-analyze/SKILL.md`). Tài liệu **chỉ phân tích** – không thay đổi source / DB.
> Cập nhật: 2026-12-23 · Người lập: Claude Code (Opus 5.5) · 3B: **Đã duyệt** – đã đưa vào PRD v0.7 và 01–07 · 3C: **duyệt bản cơ bản** (scan tạm hoãn) – đã đồng bộ vào PRD v0.8, 01–07 và ROADMAP (2026-12-23) · 3D: **Approved** (Q-3D-01…17) – đã đồng bộ PRD v0.9 và 01–07 · 3E, 3F: **Approved** (Q-3E-01…17, Q-3F-01…09) – đã đồng bộ PRD v0.11 và 01–07

| Tài liệu | Nội dung | Đợt | Trạng thái |
|---|---|---|---|
| [khai-quat-chuc-nang-dot-3b.md](khai-quat-chuc-nang-dot-3b.md) | **Phần 1** – khái quát chức năng đợt 3B: phạm vi, tác nhân, luồng, chức năng → FR/BR → API → màn hình, thay đổi DB, nghiệm thu, rủi ro | 3B | **Approved** 2026-12-23 |
| [lap-hop-dong-nhap-api-analysis.md](lap-hop-dong-nhap-api-analysis.md) | Gợi ý / lập / sửa / xóa HĐ nháp (`goiYHopDong`, `taoHopDongLaoDong`, `capNhatHopDong`, `xoaHopDong`) | 3B | **Approved** 2026-12-23 |
| [quy-trinh-duyet-hop-dong-api-analysis.md](quy-trinh-duyet-hop-dong-api-analysis.md) | Trình – duyệt – trả lại – thu hồi – hủy; lịch sử xử lý; hàng chờ duyệt Dashboard | 3B | **Approved** 2026-12-23 |
| [tra-cuu-hop-dong-api-analysis.md](tra-cuu-hop-dong-api-analysis.md) | Danh sách, đếm tab, chi tiết, tóm tắt, HĐ của NV, HĐ của tôi, `NhanVien.hopDongHienHanh`, ẩn lương | 3B | **Approved** 2026-12-23 |
| [dieu-chinh-lap-hop-dong-api-analysis.md](dieu-chinh-lap-hop-dong-api-analysis.md) | Điều chỉnh lập HĐ: nhóm lao động BO / Xoay ca trên HĐ, lương thử việc theo tỷ lệ % (sàn 85%), đơn vị tính phụ cấp (tiền / %, tháng / ngày công / giờ / quý) | 3B+ | **Approved** 2026-12-23 – đã triển khai BE + FE |
| [khai-quat-chuc-nang-dot-3c.md](khai-quat-chuc-nang-dot-3c.md) | **Khái quát đợt 3C**: phạm vi, tác nhân, luồng in → ký giấy → scan → hiệu lực, hiện trạng code, thay đổi DB, nghiệm thu, rủi ro, 11 câu hỏi Q-3C | 3C | **Approved (bản cơ bản)** 2026-12-23 – Q-3C-01…11 duyệt, trừ phần bản scan (Q-3C-04, Q-3C-09) **tạm hoãn** |
| [mau-van-ban-api-analysis.md](mau-van-ban-api-analysis.md) | Mẫu .docx: danh sách / chi tiết / trường trộn, tải mẫu & phiên bản, mặc định, ngừng / xóa, xem trước, tải tệp mẫu, mẫu khởi đầu | 3C | **Approved (cơ bản)** 2026-12-23 – đã triển khai BE + FE; chưa làm `xemTruocMauVanBan` |
| [in-trinh-ky-api-analysis.md](in-trinh-ky-api-analysis.md) | `thongTinIn`, `inTrinhKyHopDong`, `traCuuBanIn`, lịch sử in, tải lại bản in, vô hiệu bản in khi thu hồi / hủy | 3C | **Approved (cơ bản)** 2026-12-23 – đã triển khai BE + FE; chưa làm `traCuuBanIn` |
| [xac-nhan-ky-kich-hoat-api-analysis.md](xac-nhan-ky-kich-hoat-api-analysis.md) | Xác nhận đã ký + scan, thay scan, kích hoạt (thủ công + job), `nhapHopDongDaKy`, tải bản scan, chặn đường vòng qua tài liệu NV | 3C | **Approved (cơ bản)** 2026-12-23 – xác nhận ký **không scan** + kích hoạt (thủ công, job) đã triển khai; scan, thay scan, `nhapHopDongDaKy` **pending** |
| [khai-quat-chuc-nang-dot-3d.md](khai-quat-chuc-nang-dot-3d.md) | **Khái quát đợt 3D**: phụ lục, lương áp dụng, tích hợp QĐ / tuyển dụng – hiện trạng code, thay đổi DB, nghiệm thu, rủi ro, 17 câu hỏi Q-3D | 3D | **Approved** 2026-12-23 |
| [phu-luc-hop-dong-api-analysis.md](phu-luc-hop-dong-api-analysis.md) | Phụ lục: lập / sửa / xóa, quy trình duyệt, in mẫu phụ lục, xác nhận ký, kích hoạt, hủy theo HĐ cha | 3D | **Approved** 2026-12-23 |
| [luong-ap-dung-api-analysis.md](luong-ap-dung-api-analysis.md) | `vw_LuongApDung`, `luongApDungTheoNgay`, `luongApDungTheoKhoang`, dòng thời gian lương | 3D | **Approved** 2026-12-23 |
| [tich-hop-quyet-dinh-tuyen-dung-api-analysis.md](tich-hop-quyet-dinh-tuyen-dung-api-analysis.md) | QĐ thay đổi lương / bổ nhiệm / miễn nhiệm / điều chuyển → phụ lục; QĐ thôi việc & chấm dứt HĐ trực tiếp; tiếp nhận → HĐ nháp; hủy tiếp nhận | 3D | **Approved** 2026-12-23 |
| [khai-quat-chuc-nang-dot-3e.md](khai-quat-chuc-nang-dot-3e.md) | **Khái quát đợt 3E**: job hết hạn, cảnh báo HĐ, biến động BHXH – hiện trạng code, thay đổi DB / API, nghiệm thu, rủi ro, 17 câu hỏi Q-3E | 3E | **Approved** 2026-12-23 |
| [job-hop-dong-hang-ngay-api-analysis.md](job-hop-dong-hang-ngay-api-analysis.md) | `HopDongHangNgayJob`: kích hoạt (có sẵn) + bước chuyển hết hạn (mới) | 3E | **Approved** 2026-12-23 |
| [canh-bao-hop-dong-api-analysis.md](canh-bao-hop-dong-api-analysis.md) | `canhBaoHopDong` 3 loại HĐ + `hopDongId`, tab sắp hết hạn, đề xuất bỏ `vw_HopDongSapHetHan` / `hopDongSapHetHan`, xuất Excel | 3E | **Approved** 2026-12-23 |
| [bien-dong-bhxh-tu-hop-dong-api-analysis.md](bien-dong-bhxh-tu-hop-dong-api-analysis.md) | Sinh `BienDongBaoHiem` từ kích hoạt HĐ / phụ lục, QĐ thôi việc; diện đóng, chống trùng | 3E | **Approved** 2026-12-23 |
| [khai-quat-chuc-nang-dot-3f.md](khai-quat-chuc-nang-dot-3f.md) | **Khái quát đợt 3F**: seed dữ liệu mẫu, 4 mẫu .docx chuẩn, kiến trúc E2E Playwright, UAT, 9 câu hỏi Q-3F | 3F | **Approved** 2026-12-23 |

**Tài liệu gốc (đã duyệt 2026-12-21):** [01 SRS](../01-dac-ta-yeu-cau.md) · [02 Nghiệp vụ](../02-thiet-ke-nghiep-vu.md) · [03 CSDL](../03-thiet-ke-csdl.md) · [04 API](../04-thiet-ke-api.md) · [05 Giao diện](../05-thiet-ke-giao-dien.md) · [06 Kế hoạch](../06-ke-hoach-trien-khai.md) · [07 Kiểm thử](../07-ke-hoach-kiem-thu.md) · [TIEN_DO](../TIEN_DO.md)

**Quy ước mức xác minh:** *Đã xác minh* (có trong source/schema/migration) · *Theo tài liệu* (có trong 01–07, chưa có code) · *Suy luận* (cần xác nhận) · *Chưa xác định* (TBD).

**Lưu ý chung:** tại thời điểm phân tích, Backend **chưa có API hợp đồng nào** (chỉ có `canhBaoHopDong` của Dashboard). Mọi API trong các tài liệu 3B có trạng thái **Planned**; hợp đồng API lấy từ 04 và được hiệu chỉnh theo quy ước đang chạy trong code (payload `ketQua` + `loi`).
