# Phân tích Module 6 – Tính lương

Cập nhật: 2026-12-27 · **Đã duyệt toàn bộ** (2026-12-27): G0/G1, Q-M6-01..22, Q-AN01..07, KT-01..10 theo đề xuất BA. Bộ 01–07 lập trên cơ sở này. Toàn bộ API là **Planned (Đề xuất)**: tại thời điểm khảo sát, backend chưa có Query / Mutation / REST nào về lương.

| Mã | Tài liệu | Nội dung | API (đề xuất) | Đợt | Trạng thái |
|---|---|---|---|---|---|
| M6-BA-00 | [khai-quat-chuc-nang-m6.md](khai-quat-chuc-nang-m6.md) | Khái quát nghiệp vụ: phạm vi M6 ↔ M7, căn cứ pháp lý, quy trình kỳ lương, engine 21 bước, Q-M6-01..22 | — | — | Đã duyệt |
| M6-AN-01 | [cau-hinh-luong-api-analysis.md](cau-hinh-luong-api-analysis.md) | Khoản lương, biểu thuế TNCN theo ngày hiệu lực, tham số lương / BH / thuế (danh sách trắng) | `danhSachKhoanLuong`, `taoKhoanLuong`, `capNhatKhoanLuong`, `bieuThueTNCN`, `capNhatBieuThue`, `thamSoLuong`, `capNhatThamSo` | 6A | Đã duyệt |
| M6-AN-02 | [bien-dong-luong-api-analysis.md](bien-dong-luong-api-analysis.md) | Biến động (nhập / import tất cả-hoặc-không), quỹ SVC, hệ số hiệu quả, chọn kỳ | `danhSachKyLuong`, `bienDongLuong`, `nhapBienDongLuong`, `xoaBienDongLuong`, `importBienDongLuong`, `tepMauBienDongLuong`, `capNhatQuyServiceCharge`, `heSoHieuQuaThang`, `capNhatHeSoHieuQua` | 6A | Đã duyệt |
| M6-AN-03 | [tinh-luong-thang-api-analysis.md](tinh-luong-thang-api-analysis.md) | Chạy engine, bảng lương nháp theo bộ phận, chi tiết dòng, cảnh báo, xuất Excel | `tinhLuongThang`, `bangLuong`, `chiTietBangLuong`, `xuatBangLuong` | 6B | Đã duyệt |
| M6-AN-04 | [duyet-khoa-bang-luong-api-analysis.md](duyet-khoa-bang-luong-api-analysis.md) | Trình / duyệt / trả lại / khóa, lịch sử, hàng chờ Dashboard (API có sẵn), chặn `moKhoaBangCong` (API M5 có sẵn), điều chỉnh sau khóa | `trinhDuyetBangLuong`, `duyetBangLuong`, `traLaiBangLuong`, `khoaBangLuong`, `lichSuBangLuong` + sửa `hangChoDuyet`, `moKhoaBangCong` | 6C | Đã duyệt |
| M6-AN-05 | [phieu-luong-api-analysis.md](phieu-luong-api-analysis.md) | Phiếu lương web + PDF backend qua nguồn tệp `phieu-luong` của route có sẵn | `phieuLuongCuaToi`, `phieuLuong`, `GET /tep/phieu-luong/{id}` | 6D | Đã duyệt |
| M6-AN-06 | [xuat-chi-tra-bao-cao-luong-api-analysis.md](xuat-chi-tra-bao-cao-luong-api-analysis.md) | File chuyển khoản ngân hàng, báo cáo quỹ lương | `xuatFileChiTra`, `baoCaoQuyLuong`, `xuatBaoCaoQuyLuong` | 6D | Đã duyệt |
| M6-AN-07 | [engine-tinh-luong-hieu-nang.md](engine-tinh-luong-hieu-nang.md) | **Phân tích kỹ thuật**: kiến trúc engine thuần, nạp lô ~12 truy vấn, số học decimal / làm tròn, ghi lô, audit, đồng thời, mục tiêu < 10 s / 500 NV, kế hoạch đo; quyết định KT-01..10 | — | 6B | Đã duyệt |

## Phát hiện chính khi khảo sát mã nguồn (2026-12-27)

| # | Phát hiện | Mức | Tài liệu |
|---|---|---|---|
| 1 | `AuditableEntityInterceptor` ghi `AuditLog` JSON cho **mọi** bản ghi thêm mới và gọi `SaveChanges` lần 2 ⇒ ~9.000 dòng audit mỗi lần tính lương 500 NV | High | M6-AN-07 §6 (KT-02) |
| 2 | `Remove` bị đổi thành xóa mềm, không cascade ⇒ tính lại làm phình bảng; cần xóa cứng có kiểm soát cho bảng Nháp | High | M6-AN-07 (KT-01), Q-M6-16 |
| 3 | `moKhoaBangCong` (M5) không kiểm tra bảng lương ⇒ có thể mở công khi bảng lương đã trình / duyệt | High | M6-AN-04 DK-06 |
| 4 | `IThamSoService` truy vấn DB mỗi lần gọi ⇒ engine phải nạp tham số một lần | High | M6-AN-01 R-AN01-01, M6-AN-07 §4 |
| 5 | Unique `(BangLuongChiTietId, KhoanLuongId)` ⇒ không tách 2 dòng `LUONG_TG` khi tăng lương giữa kỳ | Medium | M6-AN-03 Q-AN03-02 |
| 6 | Dashboard đã có `LoaiYeuCauDuyet.BANG_LUONG` nhưng chưa có nguồn dữ liệu | Medium | M6-AN-04 DK-05 |
| 7 | Vai trò TBP không có `PHIEU_LUONG.XEM` ⇒ TBP có thể không xem được phiếu của chính mình | High | M6-AN-05 Q-AN05-06 |
| 8 | Chưa có API đọc / sửa `ThamSoHeThong`; đề xuất API riêng nhóm lương (danh sách trắng) thay cho API chung | Medium | M6-AN-01 Q-AN01-01 |

Liên quan: PRD [§7](../../PRD.md) · ROADMAP M6 · [Module 5](../../module-5/README.md) (bảng công, chốt kỳ) · [Module 4](../../module-4/README.md) (phiếu OT, thanh toán nghỉ, phép tồn) · [Module 3](../../module-3/README.md) (HĐ, lương theo đoạn, phụ cấp).
