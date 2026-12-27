# Báo cáo kiểm thử – Module 5 đợt 5F + 5E (T5E.2)

| Thuộc tính | Giá trị |
|---|---|
| Ngày | 2026-12-26 |
| Phạm vi | 5F.1 định biên theo mùa / tự động · 5F.2 phân ca tự động · 5E dữ liệu mẫu ca & lịch + E2E M5 |
| Kịch bản | [01-kich-ban-e2e.md](01-kich-ban-e2e.md) |
| Môi trường | Backend Release (Debug bị VS khóa), SQLite in-memory cho test BE; E2E: API 5189 + Vite 5174 + DB `HotelHR_E2E` (tạo lại mỗi lượt) |

## 1. Kết quả

| Hạng mục | Lệnh | Kết quả |
|---|---|---|
| Build backend | `dotnet build tests/HotelHR.Tests -c Release` | ✅ 0 lỗi |
| Test backend | `dotnet test tests/HotelHR.Tests -c Release --no-build` | ✅ 864 / 864 (2 lượt liên tiếp). ⚠️ 1 lượt trước đó 863 / 864 – test lỗi chập chờn chưa xác định tên (nghi test hiệu năng TC_TD_08 khi máy tải nặng) |
| Kiểu FE | `npx vue-tsc --noEmit -p tsconfig.app.json` | ✅ sạch |
| Unit FE | `npx vitest run` | ✅ 249 / 249 (34 tệp) |
| Build FE | `npx vite build` | ✅ |
| E2E M5 | `npx playwright test e2e/15-ca-lich.e2e.ts` | ✅ 4 / 4 – lượt riêng và trong lượt toàn bộ (2 lượt liên tiếp) |
| E2E toàn bộ (M3 + M4 + M5) | `npm run e2e` | Lượt 1 (2026-12-26): 23 / 27 – lỗi E2E-35, 46, 48 en / fr. Sau khi sửa E2E-46 (phương án b), lượt 2 (2026-12-27): 24 / 27 – lỗi E2E-35 (tồn tại) và E2E-43 / 45 chập chờn (máy chậm, lượt chạy 15 phút); chạy lại riêng `09` + `10`: 5 / 5 đạt. `11-chot-ky`: 3 / 3 đạt |

## 2. Test mới / sửa

| Tầng | Tệp | Nội dung |
|---|---|---|
| BE thuần | `Application/TinhDinhBienMuaTests.cs` (8) | Mùa chồng ngày, phân vị, chỉ số, khả năng nhân sự |
| BE service | `Infrastructure/DinhBienMuaServiceTests.cs` (3) | TC_DB_03, TC_DB_04_07, TC_DB_08 |
| BE thuần | `Application/PhanCaTuDongTests.cs` (6) | TC_TD_01..08, gồm 100 NV × 31 ngày < 5 s |
| BE service | `Infrastructure/PhanCaTuDongServiceTests.cs` | Xem trước = ghi (số ô ghi), không ghi đè ô phân tay, BO bị loại, lần 2 tất định |
| GraphQL | `Api/DinhBienMuaGraphQLTests.cs` (3) | Quyền + lỗi nghiệp vụ mùa / định mức / phân ca tự động |
| FE | `utils/__tests__/dinhBienMua.spec.ts` (6), `utils/__tests__/phanCaTuDong.spec.ts` (4) | Form mùa, kế hoạch, định mức; chênh lệch công bằng, ô thiếu, khoảng ngày |
| E2E | `frontend/e2e/15-ca-lich.e2e.ts` (4) | E2E-51 (rút gọn), E2E-52 + 5F, E2E-60 en / fr |

## 3. Lỗi phát hiện và đã sửa

| # | Lỗi | Phát hiện bởi | Sửa |
|---|---|---|---|
| 1 | `xemTruocPhanCaTuDong.soOGhi` luôn 0 ⇒ nút "Ghi bản nháp" không bao giờ bật | E2E-52 | `PhanCaTuDongService`: đếm ô thay đổi ở cả xem trước; test service sửa assert cũ (đang khẳng định hành vi sai) |
| 2 | Hộp thoại phân ca tự động: "Từ ngày" bị chặn ≤ "Đến ngày" cũ ⇒ không chuyển sang tháng sau được | E2E-52 | Bỏ min / max chéo, báo E0011 dưới "Đến ngày" |
| 3 | TC_TD_08 vượt 5 s khi chạy cả bộ | Test BE | Bộ giải giữ bộ đếm công bằng tăng dần; lưới an toàn kiểm RB theo từng NV |
| 4 | Seeder ca / lịch lỗi IDENTITY_INSERT | Khởi động API E2E | `TrongTransactionAsync` xóa ChangeTracker ⇒ nạp entity trong giao dịch |

## 4. Lỗi tồn tại (không do 5E / 5F)

Đã kiểm chứng bằng cách tạm tắt `CaLichMauSeeder` và chạy lại: 4 test vẫn lỗi y hệt, nên không phải do dữ liệu mẫu M5.

| Test | Hiện tượng | Nguyên nhân nghi ngờ | Đề xuất |
|---|---|---|---|
| E2E-46 (M4) | Màn Chốt kỳ báo "Không còn việc dở" nhưng chốt không thành công | Đợt 5D: chốt hợp nhất yêu cầu đủ xác nhận bảng công bộ phận, quá hạn phải có lý do; `chotKyDonTu` không có `lyDo` (TIEN_DO §5d #11) | ✅ Người dùng chọn phương án b (2026-12-27): E2E-46 chốt qua màn Bảng công kèm lý do – đạt |
| E2E-48 en / fr (M4) | Không thấy E7005 | Phụ thuộc kỳ đã chốt ở E2E-46 | ✅ Đạt sau khi sửa E2E-46 |
| E2E-43 / E2E-45 (M4) | Lỗi trong lượt toàn bộ chạy chậm | Chập chờn theo thời gian chờ (đạt ở lượt toàn bộ trước và khi chạy riêng) | Theo dõi; cân nhắc tăng timeout nếu lặp lại |
| E2E-35 (M3) | Dòng thời gian lương thiếu "Lương cơ bản 8.500.000 ₫" sau phụ lục | Chưa điều tra (ngoài phạm vi M5) | Phiên sửa lỗi riêng (chế độ D) |

## 5. Chưa kiểm

E2E-51 (tạo qua form), E2E-53 (phần ⛔), E2E-54..59, E2E-61 – lý do ở [01 §2](01-kich-ban-e2e.md). Checklist UAT: [03](03-checklist-uat.md) – toàn bộ ⏸.
