# Tiến độ Module 3 – Hợp đồng lao động

> Ký hiệu: ⬜ chưa làm · 🟨 đang làm · ✅ xong · ⛔ bị chặn · Kế hoạch: [06](06-ke-hoach-trien-khai.md)

## 1. Trạng thái giai đoạn

| Giai đoạn | Trạng thái | Ngày | Ghi chú |
|---|---|---|---|
| Phân tích yêu cầu (01) | ✅ | 2026-12-21 | Chờ HR rà |
| Thiết kế nghiệp vụ (02) | ✅ | 2026-12-21 | |
| Thiết kế CSDL (03) | ✅ | 2026-12-21 | |
| Thiết kế API (04) | ✅ | 2026-12-21 | |
| Thiết kế giao diện (05) | ✅ | 2026-12-21 | Quy tắc D11 |
| Kế hoạch triển khai (06) / kiểm thử (07) | ✅ | 2026-12-21 | |
| Duyệt bộ tài liệu với người dùng | ✅ | 2026-12-21 | Người dùng yêu cầu bắt đầu 3A |
| Đợt 3A – Nền tảng | ✅ (code) | 2026-12-21 | Đã áp migration DB dev; chưa xem trên trình duyệt |

## 2. Task

| Đợt | Task | Trạng thái |
|---|---|---|
| 3A | B3A.1 · B3A.2 · B3A.3 · F3A.1 · F3A.2 | ✅ ✅ ✅ ✅ ✅ |
| 3B | Phân tích (analyze/) · B3B.1 · B3B.2 · B3B.3 · B3B.4 · F3B.1 · F3B.2 · F3B.3 | ✅ ✅ ✅ ✅ ⬜ ✅ ✅ ✅ |
| 3C | Phân tích (analyze/) · B3C.0 (spike) · B3C.1 · B3C.2 · B3C.3 · F3C.1 · F3C.2 · F3C.3 · D3C.1 | ✅ – ✅ ✅ ✅ ✅ ✅ 🟨 ⬜ – bản cơ bản; spike gộp vào B3C.1; F3C.3 chưa có nhập HĐ đã ký; scan pending |
| 3D | B3D.1 · B3D.2 · B3D.3 · B3D.4 · F3D.1 · F3D.2 | ✅ ✅ ✅ ✅ ✅ ✅ – điểm lệch đã duyệt (PRD v0.10); chưa có E2E Playwright |
| 3E | Phân tích (analyze/) · B3E.1 · B3E.2 · B3E.3 · F3E.1 | ✅ ✅ ✅ ✅ ✅ – BE 457/457 test, FE 142/142 test + build; chưa kiểm tra trực quan trên trình duyệt |
| 3F | Phân tích (analyze/) · B3F.1 · T3F.1 · T3F.2 | ✅ ⬜ ⬜ ⬜ – phân tích duyệt (PRD v0.11) |

## 3. Nhật ký

### 2026-12-23 – Triển khai đợt 3E (BE + FE)
- **B3E.1** `HetHanTuDongAsync` (`HetHanHopDongService`): job hằng ngày thêm bước 3 – HĐ hiệu lực có `NgayHetHan < hôm nay` ⇒ `HET_HAN` + lịch sử; không đổi NV, không sinh BH.
- **B3E.3** `BienDongBaoHiemTuHopDong`: sinh `ChoKeKhai` trong cùng transaction khi kích hoạt HĐ (TangMoi / TangLai / DieuChinhMucDong / DieuChinhChucDanh / ngoại lệ Giam 06b), kích hoạt phụ lục, áp dụng QĐ thôi việc (Giam từ tháng sau). Chống trùng theo nguồn + phương án.
- **B3E.2** `CanhBaoHetHan`: 3 loại cảnh báo HĐ + chứng chỉ, ngưỡng từ tham số (appsettings dự phòng – đóng NK-M3-02), `MucCanhBao.hopDongId`; query `xuatDanhSachHopDong` (`HOP_DONG.XEM`, không cột lương).
- **F3E.1** khối cảnh báo Dashboard i18n vi/en/fr (đóng NK-M3-01), bấm mở tóm tắt HĐ, nút "Lập HĐ" (HOP_DONG.QUAN_LY), "Xem tất cả" ⇒ tab `sap-het-han`; tab Sắp hết hạn có ngưỡng 30/60/90; nút Xuất Excel.
- Test mới: `HopDongHangNgayBaoHiemTests` (10), `CanhBaoHopDongTests` (3), GraphQL `xuatDanhSachHopDong` (1), util `nhanHanCanhBao`. Phát hiện + sửa khi test: QĐ thôi việc với HĐ đã hết hạn để trống `LuongDongCu` ⇒ nay lấy lương tại ngày cuối HĐ gần nhất.
- Không có migration. Schema GraphQL xuất lại (+`xuatDanhSachHopDong`, +`MucCanhBao.hopDongId`), FE codegen.

### 2026-12-23 – Duyệt phân tích 3E, 3F, đồng bộ PRD v0.11 và 01–07
- Người dùng đồng ý toàn bộ đề xuất Q-3E-01…17, Q-3F-01…09. 5 tài liệu `analyze/` chuyển **Approved**.
- Đã cập nhật: PRD **v0.11** (§4.4, §7.5a, §11.1 #26, ghi chú §11.2 #6); 01 (bảng "Điều chỉnh sau phân tích 3E/3F"); 02 (§9, §10 ghi chú v0.11); 03 (bỏ `vw_HopDongSapHetHan`, bảng migration 3E/3F, tham số ngưỡng); 04 (bỏ `hopDongSapHetHan`, thêm `xuatDanhSachHopDong`, `MucCanhBao.hopDongId`); 05 (§3.1 ngưỡng + Xuất Excel, §3.10 cảnh báo); 06 (B3E.*, F3E.1, B3F.1, T3F.1); 07 (TC-CB-04…06, TC-BH-05…08, TC-FE-06, E2E-39, dữ liệu mẫu, UAT); ROADMAP 3.5 / 3.6.
- Điểm chốt đáng chú ý: `Giam` do nghỉ việc chỉ sinh khi áp dụng QĐ thôi việc (kể cả HĐ đã hết hạn); ngoại lệ HĐ kế tiếp không thuộc diện ⇒ `Giam` từ tháng hiệu lực HĐ mới. Không cần migration bắt buộc cho 3E.

### 2026-12-23 – Phân tích đợt 3E, 3F (Draft, chờ review)
- Tạo 5 tài liệu Draft trong `analyze/`: khái quát 3E, job hằng ngày, cảnh báo HĐ, biến động BHXH, khái quát 3F. Không sửa source / DB.
- Phát hiện chính: job chưa có bước hết hạn; `canhBaoHopDong` mới trả chứng chỉ; chưa có code sinh `BienDongBaoHiem`; `vw_HopDongSapHetHan` (03 §5) dùng `GETDATE` / `DATEDIFF`, trái quy tắc view cú pháp chung; `hopDongSapHetHan` (04) trùng `danhSachHopDong(sapHetHanTrongNgay)`; QĐ thôi việc khi HĐ đã `HET_HAN` không sinh được `Giam`; repo chưa có seed NV mẫu; Playwright chưa cài.
- Chờ người dùng chốt Q-3E-01…17, Q-3F-01…09.

### 2026-12-23 – Duyệt điểm lệch 3D, đồng bộ PRD v0.10 và 01–07
- Người dùng đồng ý 10 điểm lệch khi triển khai 3D. Đã cập nhật: PRD **v0.10** (§3.6, §4.3, §4.4, §4.7, bảng quyết định #25); 01 (bảng "Điều chỉnh sau triển khai 3D" sau FR-TH-04); 02 (§7, §8, §12); 03 (§3.3 – `CK_HopDongPhuCap_TyLe` ≥ 0); 04 (`HopDong.quyetDinhChamDutId`, `CHAM_DUT`, ngày chấm dứt, in trước khi ký phụ lục từ QĐ, `PhuCapPL`, lương QĐ theo quyền, `hopDongNhapId`, `danhSachMauVanBan`); 05 (§3.4 bố cục chi tiết HĐ không tab, §3.11, Q6019 / Q6020); 06 (trạng thái B3D.1…F3D.2); 07 (TC-HD-30, TC-PL-14, TC-TH-07, TC-FE-04…05).
- Bổ sung kèm theo: trang chấm dứt hiện thông báo riêng "Ngày chấm dứt phải nằm trong thời hạn hợp đồng" (khóa `phuLuc.chamDut.ngoaiThoiHan`, 3 ngôn ngữ) thay cho E6019 (nội dung của phụ lục); test BE thêm assertion ngày chấm dứt ngoài thời hạn và phụ lục từ QĐ chưa in không xác nhận ký được.
- Kiểm tra: `dotnet test` 443/443 (build ra thư mục riêng vì `HotelHR.Api` đang chạy trong Visual Studio khóa DLL); `npm run type-check`, `npm test` 141/141, `npm run build` sạch.

### 2026-12-23 – Triển khai đợt 3D (BE + FE), migration đã áp dụng DB dev
- **DB**: migration `20261223080242_MoRongPhuLucHopDong` (mở rộng `PhuLucHopDong`, `PhuLucPhuCapDeXuat`, `QuyetDinhNhanSu.LuongHieuQuaMoi`, `QuyetDinhPhuCap.SoTienMoi` null + `TyLeMoi`, view `vw_LuongApDung`) – đã áp lên `HotelHR_Dev`; `database/schema.sql` sinh lại; `has-pending-model-changes` = không.
- **BE**: phụ lục (lập / sửa / xóa / trình / duyệt / trả lại / thu hồi / hủy / in / xác nhận ký / kích hoạt), job HĐ → phụ lục, lương áp dụng theo ngày / khoảng, chấm dứt HĐ thủ công, QĐ sinh phụ lục khi ký + hủy QĐ hủy phụ lục, QĐ thôi việc chấm dứt HĐ, tiếp nhận sinh HĐ thử việc nháp, gợi ý tái ký theo lương đang áp dụng. `dotnet test` **443/443**.
- **FE**: `FormPhuLucView`, `ChiTietPhuLucView`, `InPhuLucView`, `ChamDutHopDongView`; danh sách phụ lục + dòng thời gian lương + InfoBar chấm dứt trên chi tiết HĐ; nút "Chấm dứt"; khối lương & phụ cấp trên form / chi tiết QĐ (ẩn theo `HOP_DONG.XEM_LUONG`), mở loại "Thay đổi lương"; liên kết HĐ nháp trong kết quả tiếp nhận; mẫu văn bản loại "Phụ lục". `npm test` **141/141**, `type-check` và `build` sạch.
- **Điểm lệch / bổ sung so với tài liệu đã duyệt** (đã được người dùng duyệt – PRD v0.10):
  1. `CK_HopDongPhuCap_TyLe` nới thành `>= 0` (phụ cấp 0 = bỏ trên phụ lục).
  2. Khối lặp phụ cấp trong mẫu phụ lục tên `PhuCapPL`.
  3. Phụ lục sinh từ QĐ cũng phải in trình ký trước khi xác nhận ký (như phụ lục tay).
  4. Ngày chấm dứt HĐ thủ công phải nằm trong thời hạn HĐ.
  5. Số HĐ nháp sinh khi tiếp nhận được cấp trong transaction M2, không có retry riêng khi trùng số.
  6. `hanhDongDuocPhep` của HĐ thêm `CHAM_DUT`; `HopDong` GraphQL thêm `ngayChamDut`, `lyDoChamDutLoai`, `lyDoChamDut`, `quyetDinhChamDutId`.
  7. Danh sách mẫu văn bản hiện mọi loại (HĐ + phụ lục).
  8. Mã xác nhận mới **Q6019** (duyệt phụ lục) và **Q6020** (thu hồi phụ lục) – đã thêm vào 05 §6 và 3 ngôn ngữ.
  9. Lương trên QĐ: người thiếu `HOP_DONG.XEM_LUONG` gửi lương ⇒ `KHONG_DU_QUYEN`; sửa QĐ không gửi lương ⇒ backend giữ nguyên mức đã có (tránh xóa trắng).
  10. Dòng thời gian lương + danh sách phụ lục đặt trên **chi tiết HĐ** (không tạo tab "Lương & phụ lục" riêng trong hồ sơ NV như F3D.1 mô tả).
- **Còn lại**: E2E Playwright cho TC-PL / TC-LG / TC-TH; nhãn `PHU_LUC_HOP_DONG` trong hàng chờ Dashboard vẫn viết cứng như các loại cũ.

### 2026-12-23 – Duyệt phân tích 3D, đồng bộ PRD v0.9 và 01–07
- Người dùng đồng ý toàn bộ đề xuất Q-3D-01…17. Hai điểm vẫn chờ HR xác nhận (đã áp phương án tạm): ngày chấm dứt HĐ theo QĐ thôi việc = ngày hiệu lực QĐ (PRD §11.2 #21); lý do "thỏa thuận" bắt buộc QĐ thôi việc (#22).
- Đã cập nhật: PRD **v0.9** (§3.6, §4.3, §4.4, bảng quyết định #24, câu hỏi mở #21–#22); 01 (FR-HD-15, FR-MAU-05, FR-PL-01/03/04/08, FR-LG-01/02, FR-TH-01…03); 02 (§7 máy trạng thái phụ lục, §8 chấm dứt, §9 đảo thứ tự job, §11 view, §12 tích hợp M2); 03 (§3.2, §3.3, §3.3a cột QĐ, §5 view một định nghĩa, §8 migration 3D); 04 (§1, §2, §3, §4, §8, mã E6040, E6041); 05 (route, §3.4, §3.11 mới, mã E6040–E6041, N6024–N6030, Q6015–Q6018 dự kiến); 06 (task 3D, ≈ 6 ngày); 07 (TC-HD-20, TC-PL-08…13, TC-LG-08…10, TC-TH-05…06); ROADMAP 3.4; analyze 3D → Approved.
- Bước tiếp: code B3D.1 (migration `MoRongPhuLucHopDong` + `PhuLucService`).

### 2026-12-23 – Phân tích đợt 3D (Draft, chờ review)
- Dev DB: nhập `ThongTinDonVi` **dữ liệu mẫu** (tên "Công ty TNHH Khách sạn Demo (dữ liệu dev)", MST 0000000000, địa chỉ mẫu, thời giờ làm việc BO / xoay ca) để in thử được – cần thay bằng thông tin thật qua màn Cấu hình (Admin).
- Lập 4 tài liệu trong [analyze/](analyze/README.md): khái quát 3D, phụ lục (AN-M3-3D-01), lương áp dụng (AN-M3-3D-02), tích hợp QĐ / tuyển dụng (AN-M3-3D-03). Chỉ tài liệu – không đổi source / DB (ngoài dữ liệu đơn vị nêu trên).
- Phát hiện chính: QĐ `ThayDoiLuong` đang bị chặn ngay khi lập; QĐ `DaApDung` không hủy được ⇒ phụ lục sinh lúc áp dụng luôn ký trễ và quy tắc "hủy QĐ ⇒ hủy phụ lục" không xảy ra được (đề xuất sinh khi QĐ ký); `QuyetDinhPhuCap` chưa dùng, thiếu `TyLe`; `vw_LuongApDung` theo 03 §5 trái quy ước view cú pháp chung; `chamDutHopDong` (FR-HD-15) chưa có task; thứ tự job 02 §9 (phụ lục trước HĐ) cần đảo; `huyHopDong` 3B chưa hủy phụ lục.
- Chờ người dùng chốt Q-3D-01…17 trước khi code B3D.1.

### 2026-12-23 – Đồng bộ tài liệu theo 3C bản cơ bản
- Người dùng chấp nhận các điểm lệch so với thiết kế: Mẫu văn bản là tab trong Cấu hình hợp đồng; xác nhận ký / kích hoạt là dialog; mã mới E6039, W6010, W6011, N6022, N6023, Q6013, Q6014; Q6004 bỏ vế bản scan.
- Đã cập nhật: PRD → **v0.8**; 01 (FR-HD-10, FR-IN-05/06, FR-MAU-06, NFR-32… ghi chú hoãn / thực tế); 02 (luồng, máy trạng thái, sequence in–ký, ngoại lệ kích hoạt lỗi); 03 (không có `BanScanTaiLieuId` / `CK_HopDong_Scan`, migration 3C thực tế); 04 (`InTrinhKyHopDongInput`, `XacNhanDaKyHopDongInput` không `tepScan`, `KetQuaInVanBan.duongDanTai` = `/tep/xuat/{id}`, `/tep/mau-khoi-dau/{loai}`, W6006); 05 (route / dialog); 06 (trạng thái task 3C); 07 (TC-IN-07/09, TC-HD-13, TC-MAU-06, E2E-33/37); ROADMAP lát cắt 3.3; README analyze.
- Nội dung thiết kế gốc về scan được **giữ nguyên, chỉ đánh dấu tạm hoãn** để dùng lại khi chốt phương án.

### 2026-12-23 – Đợt 3C bản cơ bản: mẫu văn bản · in trình ký · xác nhận ký · kích hoạt (BE + FE)
- **Quyết định người dùng**: duyệt Q-3C-01…11 trừ phần bản scan – **tạm hoãn scan** (Q-3C-04, Q-3C-09; sẽ cân nhắc cùng chức năng "tạo HĐ mẫu"); xác nhận ký chỉ cần **lần in + ngày ký thực tế**, không đụng `TaiLieu`, không tạo `CK_HopDong_Scan`. Mẫu in: **tải .docx + in DOCX** (PDF chỉ khi cấu hình LibreOffice), kèm 1 mẫu khởi đầu; soạn mẫu trong hệ thống để đợt sau.
- **DB**: migration `ThemMauVanBanVaInTrinhKy` (chỉ thêm) – bảng `MauVanBan`, `MauVanBanPhienBan`, `LichSuInVanBan`; `HopDong` thêm `NguoiKyDaiDienId`, `LichSuInDaKyId`, `NgayXacNhanKy`. Đã áp HotelHR_Dev (sao lưu trước tại thư mục Backup SQL Server); `database/schema.sql`, `init_schema.sql` sinh lại.
- **Backend**: package `DocumentFormat.OpenXml` 3.5.1; bộ trộn OpenXML (gom run tách, `{{#Vong}}` theo dòng bảng / đoạn, `{{?X}}`, biến thể `:chu|so|ngay-dai|hoa`, chân trang "Số HĐ · Lần in · Mã"); chuyển PDF qua LibreOffice (tắt mặc định ⇒ W6006); service mẫu văn bản, in trình ký (mã tra cứu 8 ký tự, lưu bản in, link tải một lần `/tep/xuat`), xác nhận ký, kích hoạt (thủ công + job `HopDongHangNgayJob` 00:30); thu hồi / hủy vô hiệu bản in; `LoiNghiepVu.chiTiet` (trường thiếu của `THIEU_DU_LIEU_IN`); 4 query + 9 mutation; tệp `/tep/van-ban-in`, `/tep/mau-van-ban`, `/tep/mau-khoi-dau/1`.
- **Sửa lỗi phát hiện khi viết test**: `KichHoatHopDong` nạp HĐ / NV ngoài `TrongTransactionAsync` (hàm này `ChangeTracker.Clear()` trước khi chạy) ⇒ HĐ bị gắn lại như bản ghi mới, lỗi vòng FK. Đã chuyển toàn bộ nạp + kiểm tra vào trong transaction, khóa lạc quan truyền `rowVersion`.
- **Frontend**: tab "Mẫu văn bản" trong Cấu hình hợp đồng (★ mặc định, ngừng, xóa mẫu chưa in, tải mẫu khởi đầu, cảnh báo loại HĐ chưa có mẫu); trang tải mẫu mới; trang chi tiết mẫu (phiên bản, tải phiên bản mới, bảng trường trộn có sao chép); trang in trình ký `/nhan-su/hop-dong/:id/in` (mẫu → người ký → định dạng, kiểm tra dữ liệu, lần in trước); dialog xác nhận đã ký; nút + dialog kích hoạt; thẻ "Bản in" trên chi tiết HĐ. i18n vi/en/fr (file mới `vanBan.ts`).
- **Mã mới / sửa** (đã ghi 04 §9, 05 §6): E6039 `BAN_IN_KHONG_HOP_LE`; W6010 `KY_SAU_NGAY_HIEU_LUC`; W6011 (ký xong nhưng kích hoạt lỗi – FE); N6022 / Q6013 (kích hoạt); N6023 / Q6014 (xóa mẫu); Q6004 bỏ vế "bản scan".
- **Kiểm thử**: BE `dotnet test` 422/422 (mới: `TronVanBanTests`, `SoTienBangChuTests`, `MauVanBanServiceTests`, `InVanBanKyHopDongServiceTests`, `Api/InVanBanGraphQLTests`); FE `npm test` 127/127, `npm run build` đạt. Chưa chạy thử thủ công trên trình duyệt; Playwright chưa cấu hình.
- **Lưu ý dữ liệu dev**: `ThongTinDonVi` đang trống tên pháp nhân / MST / địa chỉ ⇒ in bị chặn `THIEU_DU_LIEU_IN` cho tới khi nhập thông tin đơn vị; DB dev chưa có mẫu nào – tải mẫu khởi đầu rồi tải lên.
- **Chưa làm**: bản scan + thay scan, `nhapHopDongDaKy`, `traCuuBanIn`, `xemTruocMauVanBan` (watermark), tự đóng nhiệm kỳ chức vụ khi kích hoạt HĐ đổi bộ phận, tự thử lại khi hai người in cùng lúc (hiện báo `DU_LIEU_DA_THAY_DOI`), mô tả i18n từng trường trộn (đang hiện mã trường), D3C.1 (4 mẫu chuẩn).

### 2026-12-23 – Phân tích đợt 3C (Draft, chờ review)
- Lập 4 tài liệu trong [analyze/](analyze/README.md): khái quát 3C, mẫu văn bản (AN-M3-3C-01), in trình ký (AN-M3-3C-02), xác nhận ký & kích hoạt (AN-M3-3C-03). Chỉ tài liệu – không đổi source / DB.
- Phát hiện chính: chưa có package OpenXML; máy dev không có LibreOffice (PDF tắt); endpoint tệp không đọc `?ma=` ⇒ đề xuất dùng lại `KhoTepXuat`; `LoiNghiepVu` không mang danh sách trường thiếu; lưu scan trong `TaiLieu` hồ sơ NV có thể lộ lương cho TBP và cho NV tự xóa – cần chặn; danh mục trường trộn 04 §7 lệch entity NV và thiếu trường 3B+; job kích hoạt cần ngay ở 3C (D2).
- Chờ người dùng chốt Q-3C-01…11 (và Q-MAU / Q-IN / Q-KY chi tiết) trước khi code B3C.0.

### 2026-12-23 – Điều chỉnh lập HĐ (analyze/dieu-chinh-lap-hop-dong – AN-M3-3B-04, Approved)
- **Phạm vi**: nhóm lao động BO / Xoay ca trên HĐ; HĐ thử việc nhập lương chính thức dự kiến (CB + HQ) + tỷ lệ – lương thử việc tự tính, làm tròn 2 chữ số (Q4); phụ cấp có đơn vị tính (số tiền / tỷ lệ % trên lương cơ bản · thỏa thuận · đóng BH) và kỳ chi trả tháng / ngày công / giờ / quý.
- **DB**: migration `20261223042051_BoSungNhomLaoDongVaDonViPhuCap` – `HopDong` + `NhomLaoDong` (default 1), `TyLeLuongThuViec decimal(5,2)`, `LuongCoBanChinhThuc`, `LuongHieuQuaChinhThuc`; `LoaiPhuCap` + `DonViTinh` (default 1), `CoSoTinh`; `HopDongPhuCap.SoTien` cho phép null + `TyLe decimal(9,2)`; `ThongTinDonVi.ThoiGioLamViecMacDinh` đổi tên → `ThoiGioLamViecXoayCa` + cột `ThoiGioLamViecBo` (chép giá trị cũ). CHECK mới: `CK_LoaiPhuCap_CoSoTinh`, `CK_HopDongPhuCap_MotGiaTri`, `CK_HopDongPhuCap_TyLe`, `CK_HopDong_TyLeLuongThuViec`; `CK_HopDong_ThuViec` thêm điều kiện CB chính thức + tỷ lệ. Chuyển dữ liệu (Q10) bằng `EXEC(N'…')` để script idempotent biên dịch được. `schema.sql` / `init_schema.sql` sinh lại. **Đã áp vào HotelHR_Dev**, sao lưu trước `HotelHR_Dev_truoc_BoSungNhomLaoDongVaDonViPhuCap_20261223.bak` (COPY_ONLY); lần chạy đầu lỗi biên dịch đã rollback toàn bộ trước khi sửa.
- **BE**: `ThongTinHopDongLenh.ChuanHoa()` (tính lương thử việc), `KiemTraHopDong` BR-32 theo tỷ lệ [tham số; 100], `KiemTraHopDongCsdl` (nhóm mặc định theo hồ sơ, đơn vị tính phụ cấp `PHU_CAP_SAI_DON_VI_TINH` E6037, W6002 chỉ phụ cấp khoán tháng, W6009 `NHOM_LAO_DONG_KHAC_HO_SO`), `LoaiPhuCapService` (`LOAI_PHU_CAP_DA_SU_DUNG` E6038 – Q9), `GoiYHopDongService` (+ nhóm, thời giờ theo nhóm, tỷ lệ tối thiểu; HĐ gốc thử việc gợi ý lương chính thức), lọc `danhSachHopDong(nhomLaoDong)`. Breaking nội bộ: bỏ input `luongChinhThucDuKien`; `thoiGioLamViecMacDinh` → 2 trường. Test: `dotnet test` **385/385** (+7 `DieuChinhLapHopDongTests`, sửa test BR-32).
- **FE**: form HĐ (ô nhóm lao động – đổi nhóm điền lại thời giờ; thử việc: CB / HQ chính thức + tỷ lệ, lương thử việc tự tính; phụ cấp nhập theo đơn vị của loại, hiện "≈ số tiền" cho tỷ lệ), khung "Trước khi lưu" (nhóm, chính thức × tỷ lệ, tổng chỉ cộng phụ cấp khoán tháng), chi tiết / drawer hiện phụ cấp "30% lương cơ bản, mỗi tháng", danh sách lọc + hiện nhóm; cấu hình loại phụ cấp (đơn vị tính, cơ sở tính, 4 kỳ chi trả) và thông tin đơn vị (2 ô thời giờ). Tách mutation quy trình sang `graphql/quyTrinhHopDong.ts` (giữ ≤ 300 dòng). i18n vi/en/fr, ánh xạ E6037/E6038/W6009. Kiểm tra: `type-check` OK, `npm test` **119/119**, `npm run build` OK.
- **Chưa làm**: Q5 (HĐ từ tuyển dụng – 3D), Q6 (chính sách phụ cấp thời gian thử việc – hạng mục riêng), mẫu in theo nhóm / phụ cấp tỷ lệ (3C); PRD và 01–07 chưa đồng bộ nội dung điều chỉnh này.

### 2026-12-23 – B3B.2 · B3B.3 (backend quy trình duyệt + tra cứu) · F3B.1–F3B.3 (frontend)
- **DB dev**: đã áp `MoRongVongDoiHopDong` vào `HotelHR_Dev` (người dùng cho phép "chạy luôn"); sao lưu trước `HotelHR_Dev_truoc_MoRongVongDoiHopDong_20261223.bak` (COPY_ONLY). B3B.2 / B3B.3 **không đổi CSDL** (`has-pending-model-changes`: không có thay đổi).
- **BE**: `KiemTraHopDongCsdl` (R1/R2 + ngữ cảnh – dùng chung tạo / sửa / trình), `HopDongTruyVanService` (danh sách cursor, đếm theo trạng thái + sắp hết hạn, chi tiết, của NV, của tôi, lịch sử, `hanhDongDuocPhep`, che lương BR-44 trong SQL), `QuyTrinhHopDongService` (trình / duyệt / trả lại / thu hồi / hủy – ghi `LichSuXuLyHopDong`, `THIEU_LY_DO` E6011); DataLoader HĐ / HĐ hiện hành / phụ cấp; Dashboard hàng chờ loại `HOP_DONG` (11). GraphQL: `danhSachHopDong`, `demHopDongTheoTrangThai`, `chiTietHopDong`, `hopDongCuaNhanVien`, `hopDongCuaToi`, `NhanVien.hopDongHienHanh`, 5 mutation quy trình. Test: `dotnet test` **377/377**.
- **FE**: `graphql/hopDong.ts`, `composables/useHopDong.ts`, `utils/formHopDong.ts` (+ tab / tiến trình trong `utils/hopDong.ts`); màn **Danh sách** (tab trạng thái + Sắp hết hạn + Đã kết thúc, drawer tóm tắt), **Lập / sửa / tái ký** (trang riêng D11 + khung "Trước khi lưu" có phương trình lương CB + HQ = thỏa thuận), **Chi tiết** (tiến trình Lập → Duyệt → Ký → Hiệu lực, thanh hành động theo `hanhDongDuocPhep`, lịch sử), tab "Hợp đồng" hồ sơ NV, **Hợp đồng của tôi**; menu "Hợp đồng" chuyển *sẵn sàng*, thêm "Hợp đồng của tôi"; hàng chờ Dashboard mở HĐ. i18n vi/en/fr + ánh xạ mã. Kiểm tra: `type-check` OK, `npm test` **117/117**, `npm run build` OK.
- **Quyết định triển khai (ghi lại để rà)**: thêm mã **E6036** (phụ cấp không hợp lệ – kiểm phía client) và **W6008** (HĐ XĐTH lần cuối – W2, FE tự tính); `THU_VIEC_VUOT_THOI_HAN` giữ ánh xạ E5010 có sẵn của M2 (E6003 chỉ dùng cho kiểm tra client có tham số {n}); nội dung E6004/E6005/E6007 không kèm tham số vì backend chỉ trả mã; tab "Sắp hết hạn" lọc 30 ngày (mặc định `HD_CANH_BAO_HET_HAN_NGAY`, FE chưa đọc được tham số) – số đếm lấy theo tham số backend; `nguoiDuyet` trả tên (String); không tạo `tomTatHopDong` (drawer dùng `chiTietHopDong`); TBP không thấy tab Nháp / Chờ duyệt (Q6).
- Còn lại 3B: **B3B.4** (dời cuối 3C theo kế hoạch); kiểm thử E2E Playwright chưa có cấu hình. Tiếp theo: **3C** – cần phân tích chi tiết (business-analyze) và duyệt trước khi code (backend/CLAUDE.md).

### 2026-12-23 – B3B.1 Backend lập / sửa / xóa HĐ nháp + gợi ý
- **DB**: migration `20261223024623_MoRongVongDoiHopDong` (chỉ thêm): 12 cột `HopDong` (`LuongHieuQua` NOT NULL default 0, `NguonTao` default 1, `LuongChinhThucDuKien`, `DiaDiemLamViec`, `ThoiGioLamViec`, `HoSoTuyenDungId`, `NguoiDuyetId`, `NgayDuyet`, `LyDoTraLai`, `LyDoHuy`, `LyDoChamDutLoai`, `QuyetDinhChamDutId`), `CK_HopDong_ThuViec`, `CK_HopDong_LuongHieuQua`, 2 index; bảng `LichSuXuLyHopDong`. `schema.sql` / `init_schema.sql` sinh lại; `schema.sql` chạy 2 lần trên CSDL tạm OK. Đã áp vào HotelHR_Dev ngày 2026-12-23 (xem mục trên).
- **BE**: `HopDongService` (tạo / sửa / xóa mềm), `KiemTraHopDong` (R3–R10, W1 – lớp thuần), `GoiYHopDongService`, `MauSoHopDong` (số theo năm tạo nháp), `LichSuHopDong`; GraphQL `goiYHopDong`, `taoHopDongLaoDong`, `capNhatHopDong`, `xoaHopDong`, type `HopDong` (phần 3B), `KetQuaLuuHopDong`, `GoiYHopDong`. `schema.graphql` xuất lại.
- **Mã BE mới cần FE ánh xạ (F3B.2)**: `THU_VIEC_VUOT_THOI_HAN` E6003, `LUONG_THU_VIEC_DUOI_TY_LE` E6004, `HOP_DONG_VUOT_THOI_HAN_TOI_DA` E6005, `VUOT_SO_LAN_HD_XAC_DINH_THOI_HAN` E6006, `LUONG_DONG_BH_DUOI_TOI_THIEU_VUNG` E6007, `HOP_DONG_CHONG_THOI_GIAN` E6008, `HOP_DONG_KHONG_THE_SUA` E6010, `DA_THU_VIEC_CHUC_DANH` E6035; cảnh báo `LUONG_DONG_BH_VUOT_LUONG_CO_BAN` W6002, `DA_DU_SO_LAN_HD_XAC_DINH_THOI_HAN` W6001 (trong `goiYHopDong.lyDo`).
- **Quyết định triển khai (trong phạm vi đã duyệt, ghi lại để rà)**: chưa cấu hình lương tối thiểu vùng tại ngày hiệu lực ⇒ chặn `DU_LIEU_KHONG_HOP_LE`; chuỗi XĐTH khi không khai báo HĐ trước nối với HĐ đã ký kết kết thúc liền trước ngày hiệu lực; `goiYHopDong` khóa loại thử việc khi NV đã thử việc chức danh hiện tại (BR-31); cảnh báo "XĐTH lần cuối" (W2) để FE tự tính từ `soLanXacDinhThoiHanLienTiep`, BE không trả; `hopDongTruoc` / `hopDongHienHanh` dạng object để B3B.3 (cần DataLoader HĐ).
- **Kiểm thử**: `dotnet build` 0 cảnh báo; `dotnet test` **368/368** (+30: `KiemTraHopDongTests` 19 ca, `HopDongServiceTests` 9, `HopDongGraphQLTests` 2). Khóa lạc quan trên SQLite chỉ kiểm được rowVersion sai định dạng (cột bị bỏ qua) – lệch phiên bản thật kiểm trên SQL Server.

### 2026-12-23 – Duyệt phân tích 3B, cập nhật PRD v0.7 và 01–07
- Người dùng "đồng ý các đề xuất": chấp nhận Q1–Q11, mọi V-LAP/V-DUYET/V-TC, L1–L4. Tài liệu [analyze/](analyze/README.md) chuyển **Approved**.
- **PRD v0.7**: §1 phạm vi (đề xuất tăng lương trong phạm vi, KPI chi tiết ngoài phạm vi), §4.1 (thử việc ngày lịch, 1 lần / chức danh, 85% lương thỏa thuận), §4.2 (lương thỏa thuận = CB + HQ, BH không gồm HQ), §4.4 (TBP không thấy nháp, HĐ thay thế, số HĐ, W6002), §4.8 mới (đề xuất tăng lương), §11.1 #22, §11.2 #14 chốt, #20 mới.
- **01**: FR-HD-01…05, 07, 08, 16, 17, FR-CN-01, FR-PL-01, FR-LG-01; BR-31, 32, 36, 44, **BR-45** mới; §3.6 FR-TL-01…03 (placeholder); UC-46; §5.1 thêm lương hiệu quả / lương thỏa thuận.
- **02**: gợi ý lương, số HĐ, HĐ thay thế, lương thỏa thuận, trình–duyệt 3B, tiếp nhận (lương đề nghị = thỏa thuận), §12a đề xuất tăng lương.
- **03**: `HopDong.LuongHieuQua` (NOT NULL default 0, CK ≥ 0), `PhuLucHopDong.LuongHieuQuaMoi`, `vw_LuongApDung.LuongHieuQua`, kế hoạch migration.
- **04**: sửa payload `loi`, tham số rời, `NhanVienTomTat`, `luongHieuQua`/`luongThoaThuan`, `GoiYHopDong` (`*GoiY`, `mucGioToiThieuVung`, `chucDanhId`, `boPhanId`), `KetQuaLuuHopDong`, `DemHopDong`, bỏ `tomTatHopDong`, `lyDo` nullable, `hopDongCuaToi` quyền `HOP_DONG.XEM`; mã: E6002 bỏ (dùng E2008), **E6035** `DA_THU_VIEC_CHUC_DANH`, W6002 `LUONG_DONG_BH_VUOT_LUONG_CO_BAN`, `KHONG_DU_QUYEN` / `AUTH_NOT_AUTHORIZED`.
- **05**: wireframe lương thỏa thuận (danh sách, drawer, form), E6035, N6021, ghi chú W6002 / N6005. **06**: ghi chú 3B, đợt "sau 3D" đề xuất tăng lương (A3G.0 phân tích). **07**: sửa TC-HD-01/02/04/10/11/20, TC-LG-06; thêm TC-HD-22…29, TC-LG-07.
- Ghi chú: W6002 thực ra đã có sẵn trong 05 §6 (bản phân tích ghi nhầm), đã đính chính.
- Tiếp theo: **B3B.1** (migration `MoRongVongDoiHopDong` + `HopDongService` tạo/sửa/xóa + `goiYHopDong`) khi người dùng cho bắt đầu code.

### 2026-12-23 – Phân tích chi tiết đợt 3B (Draft → Approved cùng ngày)
- Theo `CLAUDE.md` (SDLC, cổng G1–G4) và skill `business-analyze`: **chưa code**. Tạo [analyze/](analyze/README.md): khái quát chức năng 3B, phân tích API lập HĐ nháp, quy trình duyệt, tra cứu.
- Khảo sát: Backend chưa có API hợp đồng (mọi API 3B *Planned*); dùng lại máy trạng thái, tham số, LTTV (3A), `MaTuSinhService`, `PhamViDuLieuService`, khuôn `QuyetDinhQueries`/`LichSuTuyenDung` (M2).
- Sai lệch 04 ↔ code ghi nhận (không sửa 04): payload lỗi `loi` thay vì `errors`, `KHONG_DU_QUYEN` thay vì `KHONG_CO_QUYEN`, `NHAN_VIEN_DA_NGHI_VIEC` đã ánh xạ E2008, bộ lọc tham số rời thay vì `BoLocHopDongInput`.
- **Bổ sung nghiệp vụ (quyết định người dùng 2026-12-23)**: lương thỏa thuận = lương cơ bản + lương hiệu quả; lương hiệu quả trong HĐ là mức chuẩn ứng với **hệ số đánh giá hằng tháng 1.0** (M5 nhân hệ số); lương đóng BH dựa trên lương cơ bản (+ phụ cấp tính BH); BR-32 85% so trên lương thỏa thuận; **đề xuất tăng lương** theo hệ số là chức năng mới cần phân tích riêng. Chi tiết [khái quát §8a](analyze/khai-quat-chuc-nang-dot-3b.md). PRD §4.2, 01, 03, 04, 05, 07 đã sửa sau khi duyệt (mục trên).
- ~~Chờ người dùng chốt Q1–Q11~~ – đã chốt 2026-12-23 ([khái quát §10](analyze/khai-quat-chuc-nang-dot-3b.md#10-câu-hỏi-cần-chốt-trước-khi-code)) trước khi bắt đầu B3B.1.

### 2026-12-21 – Đợt 3A: nền tảng hợp đồng
- **Backend**: enum M3 đầy đủ (`TrangThaiHopDong` nối 5–8, `HanhDongHopDong`, `NguonTaoHopDong`, `LoaiVanBan`, `DinhDangIn`, `LyDoChamDutHopDong`, `VungLuongToiThieu`; `LoaiTaiLieu` +7, +8); entity `ThongTinDonVi` (Id = 1), `LuongToiThieuVung`, `NguoiKyDaiDien` (CK ủy quyền, CK hiệu lực, unique lọc một người mặc định); seed 6 loại phụ cấp, 7 tham số `HD_*` (Id 6–12), quyền 49–51 + VaiTroQuyen 130–137, 8 dòng lương tối thiểu vùng (NĐ 74/2024 từ 01/07/2024, NĐ 293/2025 từ 01/01/2026); migration `ThemNenTangHopDong`; `MayTrangThaiHopDong` (02 §2). Service `Application/Services/HopDongLaoDong/` (LoaiPhuCap, NguoiKyDaiDien, ThongTinDonVi, LuongToiThieuVung – gồm `KiemTraConHieuLucAsync`, `LayLuongToiThieuVungAsync` cho 3B/3C) + 4 query, 10 mutation GraphQL.
- **Frontend**: màn **Cấu hình hợp đồng** (`/nhan-su/hop-dong/cau-hinh`, 4 tab ẩn theo quyền, tab giữ ở `?tab=`) và 4 trang form riêng (phụ cấp, người ký, thông tin đơn vị, lương tối thiểu vùng) theo D11; `BadgeTrangThaiHopDong`, `utils/hopDong.ts`, `utils/formCauHinhHopDong.ts`, composable `useCauHinhHopDong`, `useHoiKhiRoiTrang` (tách từ khuôn FormHoSoView), `useBanNhapForm`; i18n `hopDong` vi/en/fr.
- **Kiểm chứng**: `dotnet build` 0 cảnh báo · `dotnet test` **338/338** (lọc `HopDong`: 49/49) · `has-pending-model-changes` sạch · xuất lại `database/schema.sql`, `init_schema.sql`, `backend/schema.graphql` · `npm run codegen` · `vue-tsc -b` sạch · `npm test` **101/101** · `npm run build` ✅ (cảnh báo chunk lớn có sẵn) · mọi tệp mới ≤ 300 dòng. **Chưa**: chạy trên trình duyệt với backend thật.
- **Áp migration DB dev (2026-12-21)**: `.\SQLEXPRESS` / `HotelHR_Dev`; sao lưu COPY_ONLY `HotelHR_Dev_truoc_ThemNenTangHopDong_20261221.bak` (thư mục Backup mặc định của instance). View `vw_KpiNhanSu` đã có sẵn (tạo tay, định nghĩa trùng migration) nhưng thiếu dòng lịch sử ⇒ ghi bổ sung `20261221070039_ThemViewKpiNhanSu` rồi chạy `database/schema.sql` (idempotent). Kết quả: LoaiPhuCap 6, ThongTinDonVi 1, LuongToiThieuVung 8, Quyen 51, VaiTroQuyen 137, ThamSoHeThong 12, có `UX_NguoiKyDaiDien_MacDinh`.
- **Sai khác so với thiết kế (đã ghi lại)**:
  - Menu: thêm mục riêng `nhan-su.hop-dong.cau-hinh` (sẵn sàng); mục "Hợp đồng" giữ *sắp có* tới F3B.1 (quyết định người dùng).
  - Ngừng người ký **đang mặc định** bị chặn – mã mới `NGUOI_KY_DANG_MAC_DINH`/E6031; người ký hoạt động đầu tiên tự thành mặc định (quyết định người dùng).
  - Mã mới: E0012 (`KHONG_TIM_THAY` – FE chưa ánh xạ trước đó), E6031–E6034, N6018–N6020, Q6011, Q6012; Q6010 không cấp, dùng lại Q5007. Đã ghi vào 04 §9, 05 §6.
  - Namespace service `HopDongLaoDong` (tránh trùng tên entity `HopDong`).
  - Lương tối thiểu vùng thêm / sửa cũng là trang riêng (05 chưa mô tả chi tiết).
  - `TrangThaiHopDong`/`LoaiHopDong`/`NguonTaoHopDong` phía FE tạm khai báo union trong `utils/hopDong.ts` vì schema chưa lộ type `HopDong` – 3B thay bằng type codegen.

### 2026-12-21 – Phân tích & thiết kế M3
- Người dùng chốt: mẫu = **tệp Word .docx tải lên có trường `{{…}}`**, xuất .docx + .pdf; luồng **duyệt online (GM) → in ký giấy → HR tải scan xác nhận → hiệu lực**; **người ký đại diện cấu hình được, mặc định GM**; giao diện **không dùng drawer cho form thêm/sửa/xóa**, drawer chỉ xem tóm tắt.
- Đối chiếu code hiện có: entity `HopDong`, `PhuLucHopDong`, `HopDongPhuCap` (đã theo ngày, đủ cho phụ lục phụ cấp), `LoaiPhuCap`, `BienDongBaoHiem` (FK HĐ/phụ lục) – giữ; enum `TrangThaiHopDong` chỉ nối cuối (D1). Dashboard đã khai báo `LoaiCanhBao.HopDongSapHetHan/ThuViecSapKetThuc/HopDongQuaHan`; menu `nhan-su.hop-dong` và tab "Hợp đồng" hồ sơ NV đang là chỗ giữ chỗ.
- **Phát sinh so với kế hoạch phân tích**: thêm quyền `HOP_DONG.XEM_LUONG` (Id 51) – hệ thống chưa có quyền xem lương mà TBP có `HOP_DONG.XEM` phạm vi bộ phận; thêm bảng `PhuLucPhuCapDeXuat` để phụ cấp đề xuất của phụ lục chưa hiệu lực không lẫn vào lương áp dụng; `ThongTinDonVi`, `LuongToiThieuVung` là bảng riêng (không nhét vào `ThamSoHeThong`).
- Cập nhật PRD lên v0.6 (§4.2–§4.7, §11.2 #14–#19) và ROADMAP M3.

## 4. Nợ kỹ thuật & điểm mở

| Mã | Nguồn | Nội dung | Xử lý dự kiến |
|---|---|---|---|
| NK-05 / NK-14 (M2) | M2 | Sinh HĐ thử việc khi tiếp nhận; QĐ thay đổi lương; kiểm HĐ khi hủy tiếp nhận | B3D.3, B3D.4 |
| NK-M3-01 | Rà soát | `KhoiCanhBaoHopDong.vue` gắn cứng nhãn tiếng Việt (vi phạm quy tắc 6) | F3E.1 – ✅ đã đóng |
| NK-M3-02 | Thiết kế | `Dashboard:SoNgayCanhBaoHetHan` (appsettings) trùng ý nghĩa tham số `HD_CANH_BAO_HET_HAN_NGAY` | B3E.2 – đọc tham số, appsettings làm dự phòng – ✅ đã đóng |
| NK-M3-03 | Thiết kế | Xuất PDF phụ thuộc LibreOffice trên máy chủ | Spike B3C.0; chốt với người dùng nếu cần thư viện thương mại |
| NK-M3-04 | Thiết kế | Số HĐ sinh khi tạo nháp ⇒ hủy gây lỗ số | Chờ HR trả lời PRD §11.2 #14 |
| NK-M3-05 | Thiết kế | Ký số / HĐ điện tử | Backlog ROADMAP |
| NK-M3-06 | 3A | `CAU_HINH.SUA_HE_THONG` chỉ Admin có ⇒ HR không sửa được thông tin đơn vị (03 §3.5 ghi "HR/Admin") – đang giữ theo 04 | Hỏi người dùng/HR; nếu cần cấp cho HR thì nối seed VaiTroQuyen |
| NK-M3-07 | 3A | Số liệu lương tối thiểu vùng seed (NĐ 74/2024, NĐ 293/2025) cần HR xác nhận (PRD §11.2 #16) | UAT |
| NK-M3-09 | 3C | Bản scan HĐ đã ký (tải, thay, nhập HĐ đã ký) tạm hoãn theo quyết định 2026-12-23 | Xem xét cùng chức năng "tạo HĐ mẫu" |
| NK-M3-10 | 3C | Kích hoạt HĐ đổi bộ phận chưa đóng nhiệm kỳ chức vụ (`NhiemKyChucVu`) | Làm cùng 3D / quyết định điều chuyển |
| NK-M3-11 | 3C | Hai người in cùng HĐ cùng lúc ⇒ người sau nhận `DU_LIEU_DA_THAY_DOI`, phải bấm lại | Thêm thử lại tự động nếu UAT thấy cần |
| NK-M3-08 | 3A | ~~Seed `LoaiPhuCap` Id 1–6 đụng dữ liệu DB dev~~ – đã kiểm: bảng rỗng, áp seed thành công | Đóng |
