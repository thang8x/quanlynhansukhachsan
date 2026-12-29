# Kịch bản E2E – Module 6 (Tính lương) – đợt 6A: cấu hình lương & biến động

| Thuộc tính | Giá trị |
|---|---|
| Nguồn | `docs/module-6/07-ke-hoach-kiem-thu.md` (E2E-M6-01..04, đã duyệt G4); màn hình theo `docs/module-6/05-thiet-ke-giao-dien.md` §3.1–§3.6 |
| Môi trường | API E2E cổng 5189 (`ASPNETCORE_ENVIRONMENT=E2E`, DB `HotelHR_E2E` xóa và tạo lại mỗi lượt bằng `e2e/chuan-bi-db.mjs`), Vite cổng 5174. Không dùng API dev 5188 / DB `HotelHR_Dev` |
| Lệnh | `npm run e2e` (toàn bộ) · `npx playwright test e2e/16-luong-6a.e2e.ts` (riêng 6A, cần tự chạy `node e2e/chuan-bi-db.mjs` trước) |
| Vai trò | `kt.demo` (Kế toán – `CAU_HINH.SUA_LUONG`, `BANG_LUONG.XEM/TINH`) |
| Dữ liệu | Seed `LuongMacDinh` (28 khoản, biểu thuế 5 bậc), tham số lương Id 56–77; `DuLieuMau`: kỳ lương tháng trước + tháng này trạng thái Mở (`NghiPhepMauSeeder.KyLuongAsync`), NV `DEMO02` Nguyễn Văn Nhà Hàng, `DEMO03` Trần Văn Bếp Nóng (HĐ hiệu lực) |
| Tệp import | Sinh trong test (`e2e/xlsx-toi-thieu.ts`, zip stored, ô `inlineStr`) – không commit tệp nhị phân |
| Dọn dẹp | Theo 07: ngừng khoản / xóa dòng. Thực tế DB E2E tạo lại mỗi lượt; kịch bản 03 vẫn tự xóa dòng để kiểm tra luồng xóa |

## 1. Kịch bản tự động hóa (`frontend/e2e/16-luong-6a.e2e.ts`)

| Mã | Mục tiêu | Điều kiện trước | Bước | Kết quả mong đợi |
|---|---|---|---|---|
| E2E-M6-01 | Thêm và sửa khoản lương; khoản mới dùng được khi nhập biến động | Chưa có khoản `PHU_CAP_TET` | Cấu hình lương → tab Khoản lương → **Thêm khoản** → mã `phu_cap_tet` (tự viết hoa), tên "Phụ cấp Tết", loại Thu nhập → Lưu → **Sửa** dòng → tên "Phụ cấp Tết âm lịch" → Lưu → mở kỳ tháng này → **Thêm biến động** → mở ô Khoản | Toast N9010; dòng `PHU_CAP_TET` hiển thị tên mới; combobox Khoản có "Phụ cấp Tết âm lịch" |
| E2E-M6-02 | Thêm giá trị tham số theo ngày hiệu lực | Chưa có kỳ khóa | Tab Tham số → bấm dòng "Giảm trừ người phụ thuộc" → Giá trị mới 6.500.000, ngày hiệu lực 01 tháng sau → Lưu → mở lại dòng | Toast N9012; lịch sử có giá trị 6.500.000 tại 01 tháng sau, cùng giá trị seed trước đó (≥ 2 dòng) |
| E2E-M6-03 | Nhập tay biến động, tổng theo khoản, xóa | Kỳ tháng này Mở, chưa có biến động | Bảng lương → dòng kỳ tháng này → tab Biến động → **Thêm biến động** → NV `DEMO02`, khoản Thưởng, 1.000.000 → Lưu → **Xóa** dòng → xác nhận Q9010 | Toast N9013; lưới có dòng của Nguyễn Văn Nhà Hàng; chip tổng "Thưởng 1.000.000 ₫"; sau xóa: toast N9014, lưới rỗng |
| E2E-M6-04 | Import 2 bước: lỗi đúng dòng ⇒ sửa tệp ⇒ ghi đủ | Như trên | **Import Excel** → tệp 2 dòng (dòng 3 mã khoản `KHONG_CO`) → **Kiểm tra** → chọn tệp đã sửa (`TAM_UNG`) → **Kiểm tra** → **Ghi 2 dòng** | Lần 1: "1/2 dòng hợp lệ", bảng lỗi dòng 3 nội dung E9019, InfoBar E9017, nút Ghi bị khóa. Lần 2: "Tất cả dòng hợp lệ"; Ghi ⇒ toast N9015 "Đã ghi 2 dòng"; lưới có 2 dòng nguồn "Import Excel" |

## 2. Ngoài phạm vi đợt 6A

E2E-M6-05..12 (tính lương, chi tiết dòng, cần tính lại, duyệt / khóa, phiếu lương) thuộc đợt 6B–6D.
