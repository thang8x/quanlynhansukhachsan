# Phân tích điều chỉnh lập hợp đồng: nhóm lao động, lương thử việc theo tỷ lệ, đơn vị tính phụ cấp

## 1. Thông tin tài liệu

| Mục | Nội dung |
|---|---|
| Module | Module 3 – Hợp đồng lao động |
| Chức năng | Điều chỉnh lập / sửa HĐ (bổ sung sau 3B) |
| Mã tài liệu | AN-M3-3B-04 |
| Ngày | 2026-12-23 |
| Trạng thái | **Approved** 2026-12-23 (người dùng chốt Q4–Q11; Q1, Q2, Q3, Q7 theo đề xuất) – **đã triển khai** BE + FE, xem §10.1 |
| Thực hiện | Claude Code (skill `business-analyze`) |
| Phạm vi khảo sát | Nhánh `develop` + thay đổi chưa commit (3A, 3B đã cài trên HotelHR_Dev) |
| Liên quan | [lap-hop-dong-nhap](lap-hop-dong-nhap-api-analysis.md), [tra-cuu](tra-cuu-hop-dong-api-analysis.md), PRD §2, §4, §7; module-3 [03](../03-thiet-ke-csdl.md), [04](../04-thiet-ke-api.md), [05](../05-thiet-ke-giao-dien.md) |

Yêu cầu người dùng (2026-12-23):
1. Khi ký HĐ cần **phân biệt nhân viên ca hành chính (BO) và xoay ca**.
2. HĐ **thử việc**: lương thử việc = **tỷ lệ %** × lương thỏa thuận chính thức (ví dụ 80%); **lương chính thức dự kiến tự tính**; bổ sung **trường lương thử việc**.
3. Phụ cấp thiếu **đơn vị tính** (số tiền / tỷ lệ %): tỷ lệ % tính trên lương cơ bản, lương chính…; số tiền tính theo **tháng / ngày công / giờ / quý**. Ví dụ: phụ cấp ca đêm 30%.

## 2. Hiện trạng (đã xác minh)

| # | Hiện trạng | Nguồn | Trạng thái |
|---|---|---|---|
| H1 | `HopDong` **không có** nhóm lao động; nhóm lao động nằm ở `NhanVien.NhomLaoDong` (BO = 1, XoayCa = 2), gợi ý từ `BoPhan.NhomLaoDongMacDinh`, đổi qua QĐ điều chuyển (`QuyetDinhNhanSu.NhomLaoDongMoi`, `LichSuCongTac`) | `Domain/Entities/HopDong/HopDong.cs`, `NhanSu/NhanVien.cs:91`, `Enums/NhomLaoDong.cs` | Đã xác minh |
| H2 | Nhóm lao động quyết định giờ chuẩn (BO 40h/tuần T2–T6, Xoay ca 48h/tuần), ngày công chuẩn, ngày nghỉ hằng tuần, quyền hưởng SVC | PRD §2 (dòng 43–57), §3 (266), §7.2 (653–670) | Theo tài liệu |
| H3 | `HopDong.ThoiGioLamViec` là chuỗi tự do, mặc định từ `ThongTinDonVi.ThoiGioLamViecMacDinh` (một giá trị cho cả đơn vị) | `ThongTinDonVi.cs:22` | Đã xác minh |
| H4 | HĐ thử việc: `LuongCoBan` + `LuongHieuQua` = **lương thử việc thực trả** (nguồn cho lương M5); `LuongChinhThucDuKien` = lương thỏa thuận chính thức **nhập tay**; BR-32 kiểm `(CB + HQ) × 100 ≥ ChinhThuc × HD_TY_LE_LUONG_THU_VIEC` | `HopDong.cs`, `KiemTraHopDong.cs:124` | Đã xác minh |
| H5 | Tham số `HD_TY_LE_LUONG_THU_VIEC` = **85** (%), M2 kiểm cứng 85% (`KiemTraDeNghiTuyenDung.TyLeLuongThuViecToiThieu`) theo **BLLĐ 2019 Điều 26** | `ThamSoMacDinh.cs:22`, `KiemTraDeNghiTuyenDung.cs:12` | Đã xác minh |
| H6 | Đề nghị tuyển dụng đã lưu riêng `LuongThuViec`, `LuongChinhThuc`, `NhomLaoDong` (nguồn cho HĐ tạo từ tuyển dụng – 3D) | `DeNghiTuyenDung.cs:20–23` | Đã xác minh |
| H7 | `LoaiPhuCap`: `Ma, Ten, ChiuThue, TinhBaoHiem, CachTinh (TheoThang=1, TheoNgayCong=2), MucMienThue`. **Không có đơn vị tính** (tiền / %) | `LoaiPhuCap.cs`, `CachTinhPhuCap.cs` | Đã xác minh |
| H8 | `HopDongPhuCap` chỉ có `SoTien` + `NgayHieuLuc` (+ `PhuLucHopDongId`) – chỉ biểu diễn được số tiền | `HopDongPhuCap.cs` | Đã xác minh |
| H9 | Làm ca đêm (22:00–06:00) trong giờ chuẩn **+30% đơn giá giờ**, OT ban đêm cộng thêm 30% + 20% – tính ở **bảng lương M5 từ chấm công** | PRD §1 (58), §7 (614–615) | Theo tài liệu |
| H10 | FE 3B: form HĐ nhập `luongChinhThucDuKien` khi thử việc; phụ cấp chỉ nhập số tiền; khung "Trước khi lưu" cộng phụ cấp vào tổng thu nhập | `frontend/src/utils/formHopDong.ts`, `components/hop-dong/form/*` | Đã xác minh |

## 3. Phân tích nghiệp vụ và đề xuất

### 3.1 Nhóm lao động trên hợp đồng (yêu cầu 1)

**Vấn đề.** HĐ là văn bản pháp lý ghi **thời giờ làm việc, nghỉ ngơi** (BLLĐ Điều 21). Với BO và Xoay ca, nội dung này khác nhau (40h/48h, ngày nghỉ cố định / xoay vòng), nhưng HĐ hiện không lưu nhóm, còn thời giờ làm việc mặc định chỉ có một chuỗi cho cả đơn vị.

**Đề xuất (P1).**
- Thêm `HopDong.NhomLaoDong` (bắt buộc, **chụp tại thời điểm ký**), mặc định = `NhanVien.NhomLaoDong`; gợi ý trả trong `goiYHopDong.nhomLaoDongGoiY`.
- Thời giờ làm việc mặc định **theo nhóm**: tách `ThongTinDonVi.ThoiGioLamViecMacDinh` thành `ThoiGioLamViecBo` / `ThoiGioLamViecXoayCa`. Khi đổi nhóm trên form, FE điền lại chuỗi mặc định (nếu người dùng chưa sửa tay).
- Áp dụng cho **mọi loại HĐ** (kể cả thử việc). Nếu "phân biệt với HĐ chính thức" còn có ý khác, xem Q1.
- Danh sách / chi tiết / "Trước khi lưu" hiển thị nhóm (badge "Hành chính" / "Xoay ca"); bộ lọc danh sách theo nhóm.
- HĐ chênh nhóm với hồ sơ NV: cảnh báo, không chặn (Q2). Việc đồng bộ ngược về `NhanVien` khi HĐ có hiệu lực thuộc 3C (`KICH_HOAT`) – Q2.

### 3.2 Lương thử việc theo tỷ lệ (yêu cầu 2)

**Ràng buộc pháp lý (Critical).** BLLĐ 2019 Điều 26: tiền lương thử việc **ít nhất 85%** mức lương của công việc đó. Ví dụ **80% không hợp lệ**; hệ thống giữ mức sàn = tham số `HD_TY_LE_LUONG_THU_VIEC` (85). Người dùng nhập tỷ lệ **từ 85% đến 100%**.

**Đề xuất (P2) – giữ nghĩa các cột lương thực trả.** `LuongCoBan` / `LuongHieuQua` tiếp tục là **lương thử việc thực trả** (bảng lương M5, phụ lục, in HĐ đều đọc hai cột này), chỉ đổi cách nhập:

| Trường | Kiểu | Ý nghĩa | Nhập / tính |
|---|---|---|---|
| `LuongCoBanChinhThuc` (mới) | decimal(18,2)? | Lương cơ bản chính thức dự kiến | Nhập (chỉ HĐ thử việc) |
| `LuongHieuQuaChinhThuc` (mới) | decimal(18,2)? | Lương hiệu quả chính thức dự kiến | Nhập (chỉ HĐ thử việc) |
| `TyLeLuongThuViec` (mới) | decimal(5,2)? | % lương thử việc | Nhập, mặc định = tham số (85), phạm vi [tham số, 100] |
| `LuongChinhThucDuKien` (có) | decimal(18,2)? | = CB chính thức + HQ chính thức | **Tự tính** khi lưu (giữ cột để tương thích, in mẫu) |
| `LuongCoBan` (có) | decimal(18,2) | Lương cơ bản **thử việc** | **Tự tính** = làm tròn(CB chính thức × tỷ lệ) |
| `LuongHieuQua` (có) | decimal(18,2) | Lương hiệu quả **thử việc** | **Tự tính** = làm tròn(HQ chính thức × tỷ lệ) |

- Lương thỏa thuận thử việc = `LuongCoBan + LuongHieuQua` (đúng công thức L1 hiện có).
- BR-32 đổi thành: `TyLeLuongThuViec ≥ HD_TY_LE_LUONG_THU_VIEC` và `≤ 100` (dùng lại mã `LUONG_THU_VIEC_DUOI_TY_LE` E6004 cho trường hợp dưới sàn).
- Cách làm tròn (Q4): đề xuất làm tròn **lên đến 1.000 đ** để không rơi xuống dưới sàn.
- Lương đóng BH của HĐ thử việc vẫn nhập riêng (mặc định = CB thử việc) – không đổi.
- HĐ **không phải** thử việc: ba trường mới = null (CHECK như `CK_HopDong_ThuViec` hiện có).
- Tạo từ tuyển dụng (3D): tỷ lệ = `LuongThuViec / LuongChinhThuc` của đề nghị, CB chính thức = `LuongChinhThuc` (Q5).
- Phụ cấp trong thời gian thử việc: trả đủ hay nhân tỷ lệ (Q6) – đề xuất **trả đủ**, tỷ lệ chỉ áp lương.

**Phương án loại trừ (P2-b).** Đổi nghĩa `LuongCoBan` thành lương chính thức với HĐ thử việc ⇒ mọi nơi đọc lương phải biết loại HĐ (M5, phụ lục, mẫu in, dashboard); rủi ro sai lương cao ⇒ **không đề xuất**.

### 3.3 Đơn vị tính phụ cấp (yêu cầu 3)

**Đề xuất (P3) – tách "đơn vị giá trị" và "kỳ tính".**

`LoaiPhuCap` thêm:

| Trường | Giá trị | Ý nghĩa |
|---|---|---|
| `DonViTinh` (mới) | `SO_TIEN` (mặc định) · `TY_LE` | Giá trị trên HĐ là số tiền hay % |
| `CoSoTinh` (mới, chỉ khi `TY_LE`) | `LUONG_CO_BAN` · `LUONG_THOA_THUAN` · `LUONG_DONG_BAO_HIEM` | % tính trên khoản lương nào – "lương chính" cần chốt (Q7) |
| `CachTinh` (mở rộng) | `THEO_THANG` · `THEO_NGAY_CONG` · **`THEO_GIO`** · **`THEO_QUY`** | Kỳ / căn cứ chi trả của **số tiền** |

`HopDongPhuCap` thêm `TyLe decimal(5,2)?`; `SoTien` thành nullable; CHECK: đúng một trong hai có giá trị theo `DonViTinh` của loại (kiểm ở service vì loại có thể đổi – Q9). Dữ liệu cũ: mọi dòng giữ `SoTien`, loại phụ cấp cũ = `SO_TIEN`.

Quy đổi để hiển thị và kiểm tra (chỉ **ước tính** trên HĐ – số thực trả do M5 tính từ chấm công):

| Đơn vị / kỳ | Ước tính tháng trên HĐ | Ghi chú |
|---|---|---|
| Số tiền · tháng | = số tiền | Cộng vào "Tổng thu nhập" như hiện nay |
| Số tiền · ngày công | số tiền × ngày công chuẩn nhóm (BO ~22, Xoay ca ~26–27) | Hiển thị "× ngày công", **không** cộng cố định – phụ thuộc nhóm lao động (3.1) |
| Số tiền · giờ | số tiền × giờ thực tế | Không ước tính được trên HĐ ⇒ chỉ hiển thị đơn giá |
| Số tiền · quý | số tiền / 3 | Chi vào tháng nào trong quý – Q8 |
| Tỷ lệ % | % × cơ sở tính (lương của chính HĐ) | Cộng vào tổng nếu kỳ = tháng |

Kiểm tra W6002 (lương đóng BH > CB + phụ cấp tính BH): chỉ cộng phụ cấp tính BH **cố định theo tháng** (số tiền tháng, % tháng).

**Phụ cấp ca đêm 30% – rủi ro trả trùng (Critical).** PRD §7 đã quy định làm ca đêm trong giờ chuẩn **+30% đơn giá giờ**, tính ở M5 theo giờ chấm công thực tế (H9). Nếu thêm loại phụ cấp "ca đêm 30%" vào HĐ thì nhân viên ca đêm sẽ được cộng **hai lần**. Hai hướng (Q3):
- (a) **Không** đưa vào phụ cấp HĐ – giữ ở M5 (đúng luật, tự động theo chấm công). Đề xuất mặc định.
- (b) Khách sạn trả **thêm** một khoản ca đêm ngoài mức luật ⇒ loại phụ cấp `TY_LE` + `THEO_GIO` riêng, ghi rõ là khoản bổ sung, M5 cộng cả hai.

## 4. Thay đổi dữ liệu dự kiến (sau khi duyệt)

Migration dự kiến `BoSungNhomLaoDongVaDonViPhuCap` – **chỉ thêm cột / giá trị enum, không xóa dữ liệu**:

| Bảng | Thay đổi | Dữ liệu cũ |
|---|---|---|
| `HopDong` | + `NhomLaoDong int NOT NULL`; + `TyLeLuongThuViec decimal(5,2) NULL`, `LuongCoBanChinhThuc`, `LuongHieuQuaChinhThuc decimal(18,2) NULL`; CHECK thử việc mở rộng | `NhomLaoDong` lấy từ `NhanVien`; HĐ thử việc cũ: CB chính thức = `LuongChinhThucDuKien`, HQ chính thức = 0, tỷ lệ = (CB + HQ) / chính thức × 100 (Q10) |
| `ThongTinDonVi` | `ThoiGioLamViecMacDinh` → `ThoiGioLamViecBo` (đổi tên) + `ThoiGioLamViecXoayCa` | Giá trị cũ chép sang cả hai |
| `LoaiPhuCap` | + `DonViTinh int NOT NULL DEFAULT 1`, + `CoSoTinh int NULL`, CHECK (`CoSoTinh` có khi và chỉ khi `TY_LE`) | Tất cả = `SO_TIEN` |
| `HopDongPhuCap` | + `TyLe decimal(5,2) NULL`; `SoTien` → NULL được | Giữ nguyên `SoTien` |
| Enum | `CachTinhPhuCap` + `TheoGio = 3`, `TheoQuy = 4`; mới `DonViTinhPhuCap`, `CoSoTinhPhuCap` | – |

Áp dụng HotelHR_Dev ngay sau khi tạo (người dùng đã cho phép), sao lưu COPY_ONLY trước. Đổi tên cột `ThoiGioLamViecMacDinh` dùng `RenameColumn` (không mất dữ liệu).

## 5. Danh sách API bị ảnh hưởng

Không tìm thấy REST endpoint trong phạm vi khảo sát. Mọi thay đổi là **mở rộng** (thêm field / giá trị enum); trường hợp đổi nghĩa ghi rõ.

| Mã | API | Loại | Thay đổi | Trạng thái | Source |
|---|---|---|---|---|---|
| API-HD-001 | `goiYHopDong` | Query | + `nhomLaoDongGoiY`, `thoiGioLamViecGoiY`, `tyLeLuongThuViecToiThieu`; `luongCoBanGoiY`… với NV thử việc từ tuyển dụng (3D) | Existing → mở rộng | `HopDongQueries.cs` |
| API-HD-002 | `taoHopDongLaoDong` | Mutation | input + `nhomLaoDong!`, `tyLeLuongThuViec`, `luongCoBanChinhThuc`, `luongHieuQuaChinhThuc`; `luongCoBan/luongHieuQua` **bị bỏ qua và tự tính** khi `loai = THU_VIEC`; `luongChinhThucDuKien` **deprecated** (bỏ qua) | Existing → đổi | `HopDongMutations.cs` |
| API-HD-003 | `capNhatHopDong` | Mutation | như API-HD-002 | Existing → đổi | `HopDongMutations.cs` |
| API-HD-010…015 | `danhSachHopDong`, `chiTietHopDong`, `hopDongCuaNhanVien`, `hopDongCuaToi`, `demHopDongTheoTrangThai` | Query | type `HopDong` + `nhomLaoDong`, `tyLeLuongThuViec`, `luongCoBanChinhThuc`, `luongHieuQuaChinhThuc` (che như lương – BR-44); `danhSachHopDong` + filter `nhomLaoDong`; `phuCap` + `donViTinh`, `coSoTinh`, `cachTinh`, `tyLe`, `soTienUocTinhThang` | Existing → mở rộng | `HopDongTypes.cs`, `HopDongTruyVanService.cs` |
| API-CH-0xx | `danhSachLoaiPhuCap`, `taoLoaiPhuCap`, `capNhatLoaiPhuCap` | Query / Mutation | + `donViTinh`, `coSoTinh`; `cachTinh` thêm 2 giá trị. Không cho đổi `DonViTinh` khi loại đã dùng trong HĐ (Q9) | Existing → mở rộng | `CauHinhHopDong*.cs` |
| API-CH-0xx | `thongTinDonVi`, `capNhatThongTinDonVi` | Query / Mutation | `thoiGioLamViecMacDinh` → `thoiGioLamViecBo` + `thoiGioLamViecXoayCa` (**breaking**, chỉ FE nội bộ dùng – cập nhật cùng lúc) | Existing → đổi | như trên |

### 5.1 Quy tắc / lỗi mới (đề xuất – cần duyệt mã)

| Quy tắc | Nơi kiểm | Mã BE (đề xuất) | Mã FE (đề xuất) |
|---|---|---|---|
| Tỷ lệ thử việc < tham số | Service `KiemTraHopDong` | `LUONG_THU_VIEC_DUOI_TY_LE` (có sẵn) | E6004 (đổi câu: "Tỷ lệ lương thử việc phải từ {tyLe}% trở lên") |
| Tỷ lệ thử việc > 100 hoặc tỷ lệ phụ cấp ≤ 0 / > 100 | Service | `DU_LIEU_KHONG_HOP_LE` (có sẵn) | message BE |
| Thiếu CB chính thức khi HĐ thử việc | Service | `DU_LIEU_KHONG_HOP_LE` | E0010 phía client |
| Dòng phụ cấp không đúng đơn vị của loại (có tiền với loại %, hoặc ngược lại) | Service | **`PHU_CAP_SAI_DON_VI_TINH`** (mới) | **E6037** (mới) |
| Đổi đơn vị tính của loại phụ cấp đã dùng | Service cấu hình | **`LOAI_PHU_CAP_DA_SU_DUNG`** (mới) | **E6038** (mới) |
| HĐ khác nhóm lao động với hồ sơ NV | Service – cảnh báo trong `canhBao` | **`NHOM_LAO_DONG_KHAC_HO_SO`** (mới) | **W6009** (mới) |

Lưu ý: FE 3B đang dùng **E6036** cho kiểm tra phụ cấp phía client – mở rộng nội dung để gồm đơn vị tính.

## 6. Quyền và phạm vi

Không đổi: lập / sửa HĐ `HOP_DONG.QUAN_LY`; xem `HOP_DONG.XEM` theo phạm vi; các trường lương mới che theo `HOP_DONG.XEM_LUONG` như lương hiện có (BR-44); cấu hình loại phụ cấp `HOP_DONG.QUAN_LY`, thông tin đơn vị `CAU_HINH.SUA_HE_THONG`.

## 7. Hợp đồng Frontend (sau khi duyệt)

| Màn | Thay đổi |
|---|---|
| Form HĐ – mục "Nhân viên & loại" | ComboBox **Nhóm lao động** (mặc định theo hồ sơ, cảnh báo W6009 khi khác); đổi nhóm ⇒ điền lại "Thời giờ làm việc" mặc định nếu chưa sửa tay |
| Form HĐ – mục "Lương" (loại thử việc) | Nhập **CB chính thức**, **HQ chính thức**, **Tỷ lệ thử việc (%)** (`WinNumberBox decimals=2 suffix=%`, mặc định = sàn); hiển thị chỉ đọc **Lương thử việc** = CB/HQ × tỷ lệ và **Lương chính thức dự kiến** = CB + HQ chính thức |
| Form HĐ – mục "Phụ cấp" | Mỗi dòng theo loại: số tiền + nhãn kỳ ("/tháng", "/ngày công", "/giờ", "/quý") hoặc tỷ lệ % + "của {cơ sở}" và số tiền quy đổi chỉ đọc |
| Khung "Trước khi lưu" | Phương trình lương thử việc (CB TV + HQ TV = thỏa thuận TV) kèm "= {tỷ lệ}% × {chính thức}"; tổng thu nhập cố định/tháng + dòng "Phụ cấp theo ngày công / giờ (tính khi chấm công)" |
| Danh sách / chi tiết / drawer / HĐ của tôi | Badge nhóm lao động; bộ lọc nhóm; phụ cấp hiển thị đúng đơn vị |
| Cấu hình → Loại phụ cấp | Trường Đơn vị tính, Cơ sở tính (khi %), Cách tính 4 giá trị |
| Cấu hình → Thông tin đơn vị | 2 ô thời giờ làm việc mặc định (BO / Xoay ca) |

Tham số mới trong `utils/formHopDong.ts` được thay bằng giá trị từ `goiYHopDong.tyLeLuongThuViecToiThieu` (bỏ hằng số 85 cứng ở FE).

## 8. Tác động liên module

| Module | Tác động |
|---|---|
| M5 Lương | Đọc phụ cấp theo `DonViTinh` / `CachTinh` (tỷ lệ × cơ sở; theo giờ / ngày công / quý); quy tắc ca đêm phải chốt theo Q3 để không trả trùng |
| 3C In HĐ | Mẫu in: `#PhuCap` thêm `DonVi`, `TyLe`; trường `NhomLaoDong`, `ThoiGioLamViec` theo nhóm; HĐ thử việc in thêm `TyLeLuongThuViec`, lương chính thức. Có thể cần mẫu riêng BO / Xoay ca (Q1) |
| 3D Phụ lục, tuyển dụng | `PhuLucPhuCapDeXuat` cùng cấu trúc tiền / %; HĐ từ đề nghị tuyển dụng lấy tỷ lệ và nhóm từ đề nghị |
| 3C Kích hoạt | Có đồng bộ `NhanVien.NhomLaoDong` từ HĐ hay không (Q2) |

## 9. Kiểm thử đề xuất

- BE `KiemTraHopDong`: tỷ lệ 85 / 84,99 / 100 / 100,01; làm tròn lên 1.000; HĐ không thử việc gửi tỷ lệ ⇒ bỏ qua / lỗi; thiếu CB chính thức.
- BE phụ cấp: loại % gửi số tiền ⇒ `PHU_CAP_SAI_DON_VI_TINH`; % ngoài (0; 100]; W6002 chỉ cộng phụ cấp tháng; đổi đơn vị loại đã dùng ⇒ `LOAI_PHU_CAP_DA_SU_DUNG`.
- BE nhóm lao động: mặc định theo NV; khác hồ sơ ⇒ cảnh báo W6009 nhưng vẫn lưu; migration dữ liệu cũ (HĐ thử việc, phụ cấp, thời giờ).
- GraphQL: che lương trường mới khi không có `XEM_LUONG`; filter `nhomLaoDong`.
- FE unit: tính lương thử việc + làm tròn; quy đổi phụ cấp; tổng thu nhập cố định; đổi nhóm ⇒ điền lại thời giờ.
- Hồi quy: TC-HD-01/02/04, TC-LG-06/07 (07-ke-hoach-kiem-thu) cập nhật theo trường mới.

## 10. Câu hỏi cần chốt trước khi code

| ID | Câu hỏi | Mức độ | Đề xuất mặc định |
|---|---|---|---|
| Q1 | "Phân biệt BO / xoay ca **với HĐ chính thức**": chỉ cần ghi nhóm + thời giờ làm việc trên mọi HĐ, hay HĐ chính thức BO / Xoay ca còn khác nhau về **mẫu in / điều khoản / quy tắc** khác (vd. chỉ Xoay ca hưởng SVC)? | High | Ghi nhóm + thời giờ trên mọi loại HĐ; mẫu in chọn theo nhóm ở 3C |
| Q2 | HĐ khác nhóm với hồ sơ NV: chặn, cảnh báo, hay tự cập nhật hồ sơ khi HĐ hiệu lực (kèm `LichSuCongTac`)? | High | Cảnh báo W6009; đổi nhóm vẫn qua QĐ điều chuyển (M2) |
| Q3 | Phụ cấp ca đêm 30%: (a) giữ ở M5 theo luật, không là phụ cấp HĐ; hay (b) là khoản **bổ sung ngoài** mức luật? | **Critical** | (a) |
| Q4 | Làm tròn lương thử việc: lên 1.000 đ, theo đồng, hay khác? | Medium | Lên 1.000 đ |
| Q5 | HĐ thử việc tạo từ đề nghị tuyển dụng: tỷ lệ suy từ `LuongThuViec / LuongChinhThuc`, hay đề nghị cũng chuyển sang nhập tỷ lệ? | Medium | Suy ra; M2 giữ nguyên |
| Q6 | Phụ cấp trong thời gian thử việc: trả đủ hay nhân tỷ lệ thử việc? | Medium | Trả đủ |
| Q7 | "Lương chính" làm cơ sở %: lương cơ bản, lương thỏa thuận (CB + HQ), hay lương đóng BH? Cho phép chọn cả ba theo từng loại phụ cấp? | High | Cho chọn theo loại; mặc định lương cơ bản |
| Q8 | Phụ cấp theo quý: chi vào tháng cuối quý? Có tính vào lương đóng BH / thuế tháng chi không? | Medium | Chi tháng cuối quý; theo cờ của loại |
| Q9 | Cho đổi `DonViTinh` / `CoSoTinh` của loại phụ cấp đã dùng trong HĐ không? | Medium | Không (E6038); tạo loại mới |
| Q10 | Dữ liệu HĐ thử việc đã có trên HotelHR_Dev: chuyển đổi tự động theo §4 hay xóa dữ liệu thử nghiệm? | Low | Chuyển đổi tự động |
| Q11 | Tỷ lệ % của phụ cấp có giới hạn trên (100%) không; có cần mức tối thiểu / tối đa theo loại? | Low | (0; 100], không giới hạn theo loại |

### 10.1 Kết luận (2026-12-23) và triển khai

| ID | Chốt | Cách đã cài |
|---|---|---|
| Q1 | Theo đề xuất | `HopDong.NhomLaoDong` trên mọi loại HĐ; thời giờ làm việc mặc định theo nhóm (`ThongTinDonVi.ThoiGioLamViecBo` / `ThoiGioLamViecXoayCa`). Mẫu in theo nhóm để 3C |
| Q2 | Theo đề xuất | Khác hồ sơ ⇒ cảnh báo `NHOM_LAO_DONG_KHAC_HO_SO` (W6009), không chặn, không sửa hồ sơ |
| Q3 | Theo đề xuất (a) | Ca đêm 30% vẫn tính ở M5 – không thêm loại phụ cấp mẫu |
| Q4 | **Làm tròn 2 chữ số thập phân** | `Math.Round(x, 2, AwayFromZero)` (BE), `lamTron2` (FE) |
| Q5 | Từ tuyển dụng mặc định HĐ thử việc hoặc chọn loại HĐ sẽ ký | Ghi nhận cho 3D (`taoHopDongTuTuyenDung`) – chưa cài |
| Q6 | Tùy chính sách khách sạn – xây dựng riêng | Hiện trả đủ phụ cấp trong thử việc; chính sách riêng là hạng mục sau |
| Q7 | Theo đề xuất | `LoaiPhuCap.CoSoTinh` chọn theo loại: lương cơ bản (mặc định) / lương thỏa thuận / lương đóng BH |
| Q8 | Mặc định | Theo quý chi vào tháng cuối quý (M5 áp dụng); BH / thuế theo cờ của loại |
| Q9 | Không cho đổi; HĐ cũ vẫn tính theo tỷ lệ đã ghi | `LOAI_PHU_CAP_DA_SU_DUNG` (E6038) |
| Q10 | Chuyển đổi tự động | Migration `BoSungNhomLaoDongVaDonViPhuCap` (HotelHR_Dev chưa có HĐ nên không có bản ghi bị đổi) |
| Q11 | **Không giới hạn trên** | Tỷ lệ phụ cấp chỉ cần > 0 (`CK_HopDongPhuCap_TyLe`, `decimal(9,2)`) |

Khác với đề xuất ban đầu khi cài:
- `luongChinhThucDuKien` **bỏ khỏi input** `taoHopDongLaoDong` / `capNhatHopDong` (nay tự tính = CB + HQ chính thức); input thêm `nhomLaoDong` (null ⇒ theo hồ sơ), `tyLeLuongThuViec`, `luongCoBanChinhThuc`, `luongHieuQuaChinhThuc`. HĐ thử việc: backend tính lại `luongCoBan` / `luongHieuQua` từ lương chính thức × tỷ lệ, bỏ qua giá trị client gửi.
- `PhuCapInput` = `{ loaiPhuCapId, soTien?, tyLe? }` – đúng một giá trị theo `LoaiPhuCap.DonViTinh` (E6037). `soTienUocTinhThang` không thêm vào API; FE tự quy đổi để hiển thị.
- `goiYHopDong` thêm cả `thoiGioLamViecBo`, `thoiGioLamViecXoayCa` để form điền lại khi HR đổi nhóm (query `thongTinDonVi` cần quyền cấu hình).
- W6002 chỉ cộng phụ cấp **khoán tháng** thuộc loại tính BH (tỷ lệ quy ra tiền theo cơ sở tính).
- `taoLoaiPhuCap` / `capNhatLoaiPhuCap`: `donViTinh` tùy chọn (mặc định `SO_TIEN`) để giữ tương thích.

## 11. Bằng chứng

| Kết luận | Nguồn | Trạng thái |
|---|---|---|
| HĐ chưa có nhóm lao động | `backend/src/HotelHR.Domain/Entities/HopDong/HopDong.cs` | Đã xác minh |
| NV có nhóm lao động, bộ phận có nhóm mặc định | `NhanVien.cs:91`, `BoPhan.cs:23` | Đã xác minh |
| Sàn lương thử việc 85% (luật, tham số, M2) | `ThamSoMacDinh.cs:22`, `KiemTraDeNghiTuyenDung.cs:12–29` | Đã xác minh |
| BR-32 hiện tại so `(CB + HQ)` với chính thức nhập tay | `KiemTraHopDong.cs:124` | Đã xác minh |
| Phụ cấp chỉ có số tiền, cách tính tháng / ngày công | `HopDongPhuCap.cs`, `LoaiPhuCap.cs`, `CachTinhPhuCap.cs` | Đã xác minh |
| Ca đêm +30% tính ở bảng lương theo chấm công | `docs/PRD.md` §1 (58), §7 (614–615) | Theo tài liệu |
| Đề nghị tuyển dụng có lương thử việc / chính thức / nhóm | `DeNghiTuyenDung.cs:20–23` | Đã xác minh |
