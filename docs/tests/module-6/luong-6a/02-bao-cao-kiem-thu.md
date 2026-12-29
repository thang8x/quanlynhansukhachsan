# Báo cáo kiểm thử – Module 6, đợt 6A (cấu hình lương & biến động)

| Thuộc tính | Giá trị |
|---|---|
| Ngày chạy | 2026-12-28 |
| Nhánh | `develop` (chưa commit) |
| Kịch bản | [01-kich-ban-e2e.md](01-kich-ban-e2e.md) |
| Môi trường | Máy dev Windows 11, SQL Server `.\SQLEXPRESS`; E2E: API 5189 + DB `HotelHR_E2E` (tạo lại), Vite 5174 |

## 1. Kết quả tổng hợp

| Nhóm | Lệnh | Kết quả |
|---|---|---|
| Backend build | `dotnet build` | Đạt – 0 cảnh báo, 0 lỗi |
| Backend test | `dotnet test` | **923/923 đạt** toàn bộ (gồm TC_BD, TC_KY, TC_IMP, TC_CH, QuyTacLuong, LuongGraphQL); sau đó thêm TC_IMP_05 (2.000 dòng < 5 s) – chạy riêng nhóm import 5/5 đạt |
| FE type-check | `npm run type-check` | Đạt |
| FE unit test | `npm test` (Vitest) | **270/270 đạt** (36 tệp; gồm `formLuong.spec.ts` 20 ca, i18n đủ khóa vi/en/fr) |
| FE build | `npm run build` | Đạt (cảnh báo chunk > 500 kB có từ trước, không do 6A) |
| E2E | `npx playwright test e2e/16-luong-6a.e2e.ts` | **4/4 đạt** (lượt 2) |

## 2. Chi tiết E2E

| Mã | Kết quả | Thời gian | Ghi chú |
|---|---|---|---|
| E2E-M6-01 | Đạt | 16,1 s | Thêm `PHU_CAP_TET` → sửa tên → có trong combobox Khoản của biến động |
| E2E-M6-02 | Đạt | 5,2 s | `THUE_GIAM_TRU_NPT` = 6.500.000 từ 01 tháng sau; lịch sử ≥ 2 giá trị |
| E2E-M6-03 | Đạt | 6,3 s | Thưởng 1.000.000 cho DEMO02 → chip tổng → xóa (Q9010) → lưới rỗng |
| E2E-M6-04 | Đạt | 5,6 s | Lỗi E9019 đúng dòng 3, nút Ghi khóa → tệp sửa → Ghi 2 dòng (N9015) |

### Lỗi phát hiện và xử lý
| # | Hiện tượng | Nguyên nhân | Xử lý |
|---|---|---|---|
| 1 | Lượt 1: E2E-M6-03 hết thời gian ở bước xác nhận xóa | `WinDialog` (component dùng chung có sẵn) không gắn `aria-labelledby` ⇒ `dialog` không có tên truy cập; kịch bản tìm theo tên | Sửa kịch bản chọn hộp thoại theo nội dung. Ghi nhận cải tiến a11y cho `WinDialog` (ngoài phạm vi 6A) |

### Quan sát
- Log Vite có cảnh báo Apollo `refetchQueries` cho query chưa mount (VD `BieuThueTNCN` khi đang ở trang kỳ) – vô hại, không ảnh hưởng dữ liệu.

## 3. Chưa kiểm thử
- E2E-M6-05..12 (thuộc 6B–6D).
- Kiểm tra trực quan en/fr cho các màn 6A (khóa dịch đã đủ – test i18n đạt; chưa chạy E2E đổi ngôn ngữ).
- Xung đột đồng thời `rowVersion` trên SQL Server thật (test BE chạy SQLite bỏ qua RowVersion).

> Code review (2026-12-28): chạy lại toàn bộ `dotnet test` ⇒ 923/924, `TC_IMP_05` trượt khi chạy song song (chạy riêng đạt).
> Danh sách đầy đủ các ca chưa chạy / chưa đạt và kế hoạch kiểm lại: [03-ke-hoach-kiem-thu-lai.md](03-ke-hoach-kiem-thu-lai.md).

## 4. Chạy lại sau khi sửa code review (M-01, M-02, M-03, L-02) – 2026-12-29

| Nhóm | Lệnh | Kết quả |
|---|---|---|
| Backend build | `dotnet build` | Đạt – 0 cảnh báo, 0 lỗi |
| Backend test | `dotnet test` | **924/925** – `TC_IMP_05` (đã tách collection `HieuNang`) đạt; trượt `PhanCaTuDongTests.TC_TD_08` (M5, test đo thời gian có từ trước – cùng nguyên nhân M-01, ngoài phạm vi 6A). Chạy riêng `TC_TD_08` + `Category=Perf`: 2/2 đạt |
| Schema GraphQL | `schema export` + `npm run codegen` | Thêm `danhSachKyLuong(trangThai)`, `chiTietKyLuong(id)` |
| FE type-check | `npm run type-check` | Đạt |
| FE unit test | `npx vitest run` | **272/272 đạt** (thêm 2 ca `docQuySvc`) |
| FE build | `npm run build` | Đạt (cảnh báo chunk có từ trước) |
| E2E | `npx playwright test e2e/16-luong-6a.e2e.ts` | **4/4 đạt** (lần đầu API E2E quá 240 s khi build lại `.artifacts-e2e`; chạy lại đạt) |

Test mới / sửa: `TC_KY_04` (hình thức SVC theo từng kỳ, lọc `DA_KHOA`, chi tiết kỳ), `TC_KY_02` (E9028: âm, > 100 tỷ, quỹ = 0 hợp lệ), `LuongGraphQLTests` (`chiTietKyLuong` thiếu quyền / không tồn tại, lọc `trangThai`).
