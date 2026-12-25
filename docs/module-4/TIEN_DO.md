# Tiến độ Module 4 – Nghỉ phép, Nghỉ bù & Tăng ca

> Ký hiệu: ⬜ chưa làm · 🟨 đang làm · ✅ xong · ⛔ bị chặn · Kế hoạch: [06](06-ke-hoach-trien-khai.md)

## 1. Trạng thái giai đoạn

| Giai đoạn | Trạng thái | Ngày | Ghi chú |
|---|---|---|---|
| Phân tích nghiệp vụ (analyze/) | ✅ | 2026-12-23 | Chấp nhận theo đề xuất BA; mục High chờ pháp chế |
| PRD v0.12 §6 + đánh số lại ROADMAP | ✅ | 2026-12-23 | M4 Nghỉ & OT · M5 Ca & Chấm công · M6 Lương · M7 BH & Thuế |
| Đặc tả yêu cầu (01) | ✅ | 2026-12-23 | |
| Thiết kế nghiệp vụ (02) | ✅ | 2026-12-23 | |
| Thiết kế CSDL (03) | ✅ | 2026-12-23 | Chưa tạo migration |
| Thiết kế API (04) | ✅ | 2026-12-23 | Planned |
| Thiết kế giao diện (05) | ✅ | 2026-12-23 | |
| Kế hoạch triển khai (06) / kiểm thử (07) | ✅ | 2026-12-23 | |
| **Duyệt bộ tài liệu (G3 / G4)** | ✅ | 2026-12-24 | Người dùng: "đồng ý, triển khai đợt 4A" |
| **Đợt 4A – kiểm tra G5 / G6** | ✅ | 2026-12-24 | Người dùng duyệt (gồm điểm lệch §5) |
| **Đợt 4B – kiểm tra G5 / G6** | ✅ | 2026-12-24 | Người dùng duyệt (gồm điểm lệch §5b); E2E-50 / TC-FE-11 chạy ở 4F |
| **Đợt 4C – kiểm tra G5 / G6** | ✅ | 2026-12-25 | Người dùng duyệt (gồm điểm lệch §5c); E2E-49 chạy ở 4F |
| **Đợt 4D – kiểm tra G5 / G6** | ✅ | 2026-12-25 | Người dùng duyệt (gồm điểm lệch §5d); E2E tăng ca chạy ở 4F |
| **Đợt 4E – 4F – kiểm tra G5 / G6** | ✅ | 2026-12-25 | Người dùng duyệt (gồm điểm lệch §5e và điều chỉnh E2E); §5e #16, E2E-35 (M3) chưa sửa |
| Ý kiến pháp chế (Q-4C-02, 03, 04, 11, 12, 14) | ⏳ | – | Chặn UAT, không chặn code |

## 2. Task

| Đợt | Task | Trạng thái |
|---|---|---|
| 4A | B4A.1 · B4A.2 · B4A.3 · F4A.1 · F4A.2 | ✅ ✅ ✅ ✅ ✅ |
| 4B | B4B.1 · B4B.2 · B4B.3 · B4B.4 · B4B.5 · F4B.1 · F4B.2 · F4B.3 | ✅ ✅ ✅ ✅ ✅ ✅ ✅ ✅ |
| 4C | B4C.1 · B4C.2 · B4C.3 · B4C.4 · B4C.5 · F4C.1 · F4C.2 · F4C.3 | ✅ ✅ ✅ ✅ ✅ ✅ ✅ ✅ |
| 4D | B4D.1 · B4D.2 · B4D.3 · B4D.4 · F4D.1 · F4D.2 | ✅ ✅ ✅ ✅ ✅ ✅ |
| 4E | B4E.1 · B4E.2 · B4E.3 · F4E.1 | ✅ ✅ ✅ ✅ |
| 4F | D4F.1 · T4F.1 · T4F.2 | ✅ ✅ ✅ |

## 3. Nhật ký

| Ngày | Nội dung |
|---|---|
| 2026-12-23 | Lập báo cáo phân tích (Draft, Q-4C-01…22). Người dùng tách phần nghỉ / OT thành Module 4 riêng, chọn "tự đủ + cắm sau", chấp nhận đề xuất BA. Cập nhật PRD v0.12 (§1.4, §6, §7.2, §8 ERD, §9.2, §11.1 #27), đánh số lại ROADMAP M4–M7, lập README + 01–07 + TIEN_DO. Dừng chờ duyệt G3 / G4 |
| 2026-12-24 | Theo yêu cầu người dùng: thêm màn **Lịch nghỉ phép** (Gantt / danh sách) và đổi thời gian đơn chưa duyệt trên thẻ – 05 §3.11, FR-NP-11/12, BR-DN-14, `lichNghiPhep`, `doiThoiGianDonNghi`, task B4C.5 / F4C.3, TC-DN-20…25, E2E-49; PRD §6.3, §9.2 |
| 2026-12-24 | **Triển khai đợt 4A.** BE: enum + `LoaiNghiPhep`, `NgayNghiTuanKhaiBao`, cột `NgayLe.Loai`, `ChucDanh.SoNgayPhepNamCoBan`, `NhanVien.SoNgayPhepNamRieng`; seed 13 loại nghỉ, quyền `PHEP.QUAN_LY` (52), 25 tham số; migration `ThemNenTangNghiPhep` (chỉ thêm, đã áp dụng HotelHR_Dev); `ILichLamViecNguon` (lịch quy ước); 4 service + 4 query + 9 mutation; `schema.graphql`, `database/schema.sql`, `init_schema.sql`. FE: màn Cấu hình nghỉ phép (3 tab) + 2 trang form, Lịch nghỉ tuần, `WinTimePicker`, i18n vi/en/fr, menu + mốc M4–M7. Kiểm tra: `dotnet build` 0 cảnh báo · `dotnet test` **511/511** · `vitest` **156/156** · `vite build` đạt · `vue-tsc -b` còn 1 lỗi có sẵn ở `e2e/07-mau-truong-la.e2e.ts` (M3) |
| 2026-12-24 | Phân tích bổ sung **Kỳ phép năm** ([analyze/ky-phep-nam.md](analyze/ky-phep-nam.md), Draft). Người dùng chốt: phép tồn còn lại khi chốt tồn ⇒ quy đổi tiền (thay PRD #5); nghỉ bù giữ hạn 3 tháng, kỳ năm chỉ tổng hợp; job cấp phép, HR chốt. Chưa đồng bộ PRD / 01–07 – chờ duyệt. Dự kiến triển khai ở 4B |
| 2026-12-24 | Người dùng **đồng ý** phân tích Kỳ phép năm ⇒ đồng bộ: PRD v0.13 (§6.2, §6.6, §7.2, §9.2, §11.1 #5 sửa, #28 mới); 01 (UC-22, FR-PN-03 đổi, FR-PN-08/09, BR-CN-02/03 đổi, BR-KP); 02 (§8a, §3.1, §3.2, §9 bước 4, §10); 03 (§3.9–3.10, enum, migration 4B); 04 (type, 3 query, 4 mutation, E7029–E7032, W7010); 05 (§3.12, route, badge, N7022–23, Q7010–11); 06 (4B ≈ 6 ngày, B4B.5, F4B.3); 07 (§2.2a TC-KP-01…13, TC-PN-06/08 đổi, TC-FE-11, E2E-50, UAT); ROADMAP 4.2; phân tích 4C ghi chú BR-CN-02/03 bị thay |
| 2026-12-24 | **Triển khai đợt 4B** (số dư nghỉ + kỳ phép năm). BE: `SoDuNghi.MaNguon` + index lọc, `KyPhepNam`, `KyPhepNamNhanVien`, `TrangThaiKyPhep`, `QuyDoiTienPhepTon`; migration `ThemKhoaNguonSoDuNghi` (chỉ thêm, đã áp dụng HotelHR_Dev; `schema.sql`, `init_schema.sql` xuất lại); `PhanBoSoDu` (thuần), `SoDuNghiService`, `SoDuNghiTruyVanService`, `DieuChinhSoDuService` (+ `XlsxDocDonGian`), `KeHoachCapPhep` (thuần), `CapPhepService`, `KyPhepNamService` + `KyPhepNamTinhToan`; `NghiPhepHangNgayJob` bước 1–4; 9 query + 7 mutation; Dashboard thẻ cá nhân dùng số dư thật + `canhBaoKyPhep` (W7010). FE: `graphql/soDuNghi.ts`, `useSoDuNghi`, `useKyPhepNam`, `utils/formSoDu` (+ test), `TheSoDu`, `BangButToan`; trang Đơn của tôi (tab Số dư), Số dư nghỉ (bảng + drawer + cấp phép), chi tiết số dư, điều chỉnh, nhập đầu kỳ; tab Kỳ phép năm + hộp thoại mở lại / sửa hạn tồn; trang xem trước & chốt; khối W7010 Dashboard; i18n `soDu` vi/en/fr, mã E7002, E7018, E7023, E7024, E7026, E7029–E7033, W7010, N7014–16, N7022–24, Q7010–11; menu "Số dư nghỉ" (mới), "Đơn của tôi" sẵn sàng. Kiểm tra: `dotnet build` 0 cảnh báo · `dotnet test` **546/546** · `vue-tsc -p tsconfig.app.json` sạch · `vitest` **166/166** · `vite build` đạt · chưa chạy E2E / chưa thử trên trình duyệt |
| 2026-12-24 | Người dùng **duyệt G5 / G6 đợt 4A, 4B** (gồm §5, §5b) – "mình duyệt G5/G6 hãy tiếp tục công việc của bạn" |
| 2026-12-25 | **Triển khai đợt 4C** (đơn nghỉ & duyệt, lịch nghỉ phép). BE: enum `BuoiNghi`, `HanhDongDuyet` +3, `LoaiTaiLieu.GiayToNghi`; cột `DonTu.NguoiLapId / TaiLieuId`, `DonNghiPhep.LoaiNghiPhepId / BuoiBatDau / BuoiKetThuc`, bảng `DonNghiPhepNgay`; migration `MoRongDonNghiPhep` (chỉ thêm, đã áp dụng HotelHR_Dev; `schema.sql`, `init_schema.sql` xuất lại); `TinhNgayNghi` (thuần), `KiemTraDonNghi` (02 §4.2 theo thứ tự), `QuyenDonNghi` (thaoTac), `DonNghiPhepService` (xem trước, gửi / đơn hộ / giấy tờ, đổi thời gian, bổ sung), `DuyetDonService` (duyệt cấp 1 / 2, duyệt nhiều, từ chối, hủy, rút ngắn), `TinHieuBaoHiemDonNghi` (02 §4.5), `DonNghiTruyVanService`, `LichNghiPhepService`, nguồn tệp `giay-to-don`, hàng chờ Dashboard `NghiPhep`; `LoaiNghiPhep.daSuDung` tính thật; 6 query + 8 mutation, DataLoader. FE: `graphql/donNghi.ts`, `useDonNghi`, `useLichNghiPhep`, `useKeoThaDon`, `useMoTaDon`, `utils/donNghi`, `formDonNghi`, `keoThaDon` (+ 14 test); trang Gửi đơn (NV / đơn hộ) + xem trước, Danh sách đơn nghỉ + drawer, Chi tiết, Hộp duyệt (chọn nhiều), hộp thoại duyệt / từ chối / hủy / rút ngắn / bổ sung giấy tờ / đổi thời gian; Lịch nghỉ phép (Gantt kéo thả chuột + bàn phím, danh sách theo tuần, đồng bộ URL); Đơn của tôi thêm tab Đơn nghỉ, Lịch; menu Duyệt đơn (sẵn sàng), Lịch nghỉ phép, Đơn nghỉ; i18n `donTu` vi/en/fr + E7003–E7010, E7022, W7002/5/7/9, N7001–06, N7019–20, Q7001–03, Q7008–09. Kiểm tra: `dotnet test` **574/574** · `vue-tsc` sạch phần app (còn lỗi e2e cũ §6) · `vitest` **180/180** · `vite build` đạt · chưa chạy E2E / chưa thử trên trình duyệt (API dev không chạy) |
| 2026-12-25 | Sửa lỗi HC0047 (vượt trần chi phí 1000) ở `danhSachDonNghi` trang 25: resolver quan hệ dùng DataLoader của `DonNghiPhep`, `LichSuDuyet`, `HangLichNghi`, `DonTrenLich` gắn `[Cost(1)]` theo quy ước sẵn có; thêm test hồi quy chạy đúng truy vấn FE (danh sách, hàng chờ, đơn của tôi, lịch). `dotnet test` **575/575** |
| 2026-12-25 | Người dùng **duyệt G5 / G6 đợt 4C** và chọn **mutation riêng cho phiếu OT** (§5d #1). **Triển khai đợt 4D** (tăng ca). BE: `PhieuOT` +7 cột (giờ thực tế, `GioCongNhan`, `DaXacNhanGio`, người / lúc xác nhận, `LaLamLeTrongCa`), bảng `PhieuOTPhanDoan`, `HanhDongDuyet.XacNhanGio`; migration `ThemPhanDoanOT` (chỉ thêm, đã áp dụng HotelHR_Dev; `schema.sql`, `init_schema.sql` xuất lại); `PhanDoanOT` + `TranOT` (thuần, 02 §5.2–5.3), `TinhPhieuOT`, `PhieuOTService` (xem trước, lập nhiều NV – BR-OT-11), `DuyetPhieuOTService` (duyệt cấp 1 / 2 kiểm trần lại, từ chối, hủy theo trạng thái, xác nhận giờ, tính lại phiếu đêm BR-OT-09), `PhieuOTTruyVanService`, `PhamViDuyetDon`; `donCuaToi` / `donChoDuyet` / `duyetNhieuDon` nhận phiếu OT; `xoaNgayLe` chặn E7025; hàng chờ Dashboard `TangCa`; 4 query + 5 mutation, DataLoader `[Cost(1)]`. Test mới: 31 thuần + 10 + 8 service + 4 GraphQL. FE: `graphql/phieuOT.ts`, `usePhieuOT`, `useChonNhieu`, `utils/formPhieuOT`, `utils/phieuOT` (+ 10 test); trang Lập phiếu (TBP nhiều NV / NV tự đăng ký) + xem trước từng NV (dải phân đoạn, thanh trần ngày / tháng / năm), Danh sách tăng ca + drawer, Chi tiết (bảng phân đoạn, xác nhận giờ), Báo cáo OT; hộp duyệt tách tab Nghỉ phép / Tăng ca (`HopDuyetDonNghi`, `HopDuyetPhieuOT`); Đơn của tôi thêm tab Tăng ca + nút Đăng ký; Dashboard `TANG_CA` mở chi tiết phiếu; menu Tăng ca, Báo cáo OT; `LichSuXuLy` tách dùng chung; i18n `tangCa` vi/en/fr + E7011–E7017, E7025, W7001, W7003, N7007–08. Kiểm tra: `dotnet test` **628/628** · `vue-tsc` app sạch · `vitest` **190/190** · `vite build` đạt (`vue-tsc -b` vẫn vướng lỗi e2e cũ §6) · chưa chạy E2E / chưa thử trên trình duyệt (API trong Visual Studio đang chạy bản trước 4D) |
| 2026-12-25 | Người dùng **duyệt G5 / G6 đợt 4D**. **Triển khai đợt 4E** (nghỉ bù, chốt nghỉ việc, chốt kỳ): BE `NghiBuService` (ghi `QuyDoiOT` khi xác nhận phiếu nghỉ bù, `quyDoiOTSangNghiBu`, `nghiBuDuKien`, E7020 khi hủy phiếu đã quy đổi), `HanhDongDuyet.DoiNghiBu`, `ChotNghiViecService` + `TyLePhepNghiViec` gắn QĐ thôi việc (`IChotNghiViec`), `KyDonTuService` (`chotKyDonTu` / `moKhoaKyDonTu` / `trangThaiKyDonTu`), `TongHopThangService` (`tongHopNghiVaOTThang`, xuất Excel), job hằng ngày bước 5–6; mã E7020, E7021, W7004; không đổi schema CSDL. FE: trang **Chốt kỳ & tổng hợp** (`KyDonTuView`, `ThanhKyDonTu`, `BangTongHopThang`), bảng **Nguồn giờ nghỉ bù** trong Đơn của tôi › Số dư, đổi phiếu sang nghỉ bù; i18n `kyDonTu`, `soDu.nguonBu` vi/en/fr. **Đợt 4F**: seed `NghiPhepMauSeeder` (sau cờ `Seed:DuLieuMau`, chỉ Dev / E2E) + `NgayLeMau`, tài khoản `nvfb.demo`; E2E-41..50 (`e2e/09`–`14`, helper `tien-ich-don-tu.ts`); kịch bản, báo cáo, checklist UAT ở `docs/tests/module-4/don-tu-nghi-phep-ot/`. Sửa lỗi 4D: số giờ nghỉ bù dự kiến trên phiếu OT (§5e #15). Kiểm tra: `dotnet test` **661/661** · `vue-tsc` app sạch · `vitest` **197/197** · `vite build` đạt · E2E M4 **11/11 hai lượt liên tiếp** · toàn bộ E2E 22/23 (E2E-35 M3 lỗi kịch bản có từ trước, §6) |

## 4. Nợ kỹ thuật & việc phải đồng bộ

| # | Nội dung | Khi nào |
|---|---|---|
| 1 | Mã nguồn còn ghi mốc cũ: `frontend/src/config/menu.ts` (`MocTrienKhai` chưa có `'M7'`; `moc: 'M4'` của ca / chấm công ⇒ `M5`; `M5` lương ⇒ `M6`; `M6` BH / thuế ⇒ `M7`), chú thích `TODO(M4/M5/M6)` ở BE (DashboardService, KiemTraQuyetDinh, ApDungQuyetDinhService…) và thông điệp "sắp có" của khối Dashboard | **Menu + `TEN_MOC` đã sửa ở 4A**; chú thích BE và thông điệp Dashboard sửa dần khi chạm file |
| 2 | Lịch quy ước dùng nhóm lao động **hiện tại** của NV cho cả khoảng ngày cũ (NV đổi nhóm giữa tháng) | Hết khi M5 có lịch thật |
| 3 | `TBPDaDuyet` trong `TrangThaiDon` không dùng ở M4 | Xem lại khi M5 thêm đổi ca |
| 4 | Giấy tờ đơn nghỉ chỉ một tệp (`DonTu.TaiLieuId`) | Mở rộng nếu HR yêu cầu |
| 5 | Tổng hợp tháng truy vấn LINQ; cân nhắc view nếu > 5 s | Sau UAT |
| 6 | Hủy QĐ thôi việc đã áp dụng không tự đảo bút toán nghỉ việc (HR điều chỉnh tay) | Theo cách M3 xử lý QĐ |

## 5. Điểm lệch so với 03 / 04 / 05 ở đợt 4A (đã duyệt G5 / G6 ngày 2026-12-24)

| # | Điểm lệch | Lý do |
|---|---|---|
| 1 | Migration không seed `NgayLe`; HR tự nhập, dữ liệu mẫu ở 4F | Ngày nghỉ bù / lễ âm lịch đổi theo năm |
| 2 | Thêm query `danhSachDinhMucPhep`; `capNhatDinhMucPhepNhanVien` trả `DinhMucPhepNhanVien` | Tab định mức cần đọc danh sách chức danh |
| 3 | `LoaiNghiPhep.daSuDung` luôn `false` đến 4C | Chưa có đơn nghỉ |
| 4 | E7025 hoãn sang 4D | Thuộc phần OT |
| 5 | Mã kiểm tra phía client mới: E7027 (định dạng mã), E7028 (đơn vị giờ), N7021 (đã xóa ngày lễ) | Chưa có trong 04 / 05 |
| 6 | Quy tắc chặt hơn: quỹ trừ phải khớp nhóm nghỉ; đơn vị "Giờ" chỉ khi trừ quỹ nghỉ bù | Tránh cấu hình vô nghĩa |
| 7 | Thêm `IThamSoService.LaySoThapPhanAsync` | Đọc `OT_GIO_CHUAN_NGAY` |
| 8 | `xoaNgayLe` trả `Int` (id) | Theo khuôn mutation xóa hiện có |
| 9 | `WinTimePicker` dựng trên `WinComboBox` (bước 15 phút) thay vì `type="time"` của rules/ui-design | 05 yêu cầu WinTimePicker; chưa dùng ở 4A |
| 10 | Test M3 `MoHinhHopDongTests` thu hẹp khoảng quyền về 49–51 | Quyền 52 mới làm lệch phép đếm mở |
| 11 | Lịch nghỉ tuần: bộ lọc bộ phận lấy từ `cayBoPhan` (cần `TO_CHUC.XEM`); thay đổi chưa lưu giữ khi đổi tuần / bộ phận, lưu mỗi NV một lệnh | Không cần query mới |

## 5b. Điểm lệch so với 03 / 04 / 05 ở đợt 4B (đã duyệt G5 / G6 ngày 2026-12-24)

| # | Điểm lệch | Lý do |
|---|---|---|
| 1 | W7010 tính khi đọc Dashboard (`canhBaoKyPhep`); job bước 4 chỉ đếm và ghi log | Không cần bảng nhắc việc; luôn đúng trạng thái hiện tại |
| 2 | Khóa đồng thời theo NV dùng `IAppDbContext.KhoaUngDungAsync` (`sp_getapplock` trong transaction), không tạo interface `ISoDuNghiKhoa` riêng | Dùng lại DbContext; SQLite test bỏ qua |
| 3 | Thêm bộ đọc `XlsxDocDonGian` (không thư viện mới) | Dự án mới có bộ ghi xlsx |
| 4 | `KyPhepNam.kyLuongQuyDoi` trả `KyLuongTomTat` thay cho `TrangThaiKyDonTu` | Type kỳ đơn từ thuộc 4E |
| 5 | `xemTruocChotKyPhep` trả `{ tongCong, dong (phân trang) }` | Tổng phải tính trên toàn bộ, không theo trang |
| 6 | Thêm query `danhSachKyLuongMo` | Combobox kỳ lương nhận quy đổi khi chốt tồn |
| 7 | Dashboard giữ tên trường cũ `soNgayPhepConLai` / `soGioNghiBuConLai`, thêm `soGioNghiBuSapHetHan` và `canhBaoKyPhep` | Không phá hợp đồng FE đã có |
| 8 | Mở lại chốt tồn đổi `MaNguon` bút toán QDT thành `QDT:{N}:HUY{id}` | Giải phóng khóa nguồn để chốt lại |
| 9 | Hoàn đơn sau chốt tồn: bút toán QDT bổ sung có `NgayHieuLuc` = ngày hoàn (không có cột `KyLuongId`) | M6 gom theo ngày hiệu lực ↔ kỳ lương |
| 10 | `nghiBuDuKien` = 0 đến 4D; loại trừ tháng nghỉ không lương khỏi tích lũy chờ 4C | Chưa có phiếu OT / đơn nghỉ |
| 11 | Nghỉ bù: `HoanLai` trỏ bút toán `Tru`, `HoanTamGiu` trỏ `TamGiu` (chuỗi) | Tính phần còn lại theo nguồn |
| 12 | Nhập đầu kỳ: `NgayHieuLuc` = ngày nhập; mỗi (NV, quỹ, năm) một dòng (TRUNG_DONG) | Khóa nguồn `DAUKY:{quỹ}:{năm}` |
| 13 | `capPhepNam` trả `KetQuaCapPhep` (số NV được cấp / bỏ qua, tổng ngày) | Cần số liệu cho N7016 |
| 14 | Kỳ lương mở có thể chưa có đến 4E / M6 ⇒ trang chốt tồn hiện InfoBar, nút Chốt tắt | Không chặn chốt năm |
| 15 | "Đơn của tôi" chỉ có tab Số dư; tab đơn nghỉ / tăng ca thêm ở 4C / 4D | Theo phạm vi đợt |
| 16 | Mã FE mới: N7024 (đã sửa hạn tồn), E7033 (hạn tồn phải sau 31/12/N – kiểm phía client) | Chưa có trong 04 / 05 |
| 17 | Chọn NV ở trang điều chỉnh dùng `useChonNhanVienLienKet` (tìm theo tên / mã, NV đang làm) | Dùng lại composable sẵn có |
| 18 | `KhoiTheCaNhan` chuyển sang i18n (`soDu.dashboard`), số dư là liên kết tới "Đơn của tôi"; `chung.donVi.gio` mới | Chạm file nên chuyển i18n theo rules |
## 5c. Điểm lệch so với 03 / 04 / 05 ở đợt 4C (đã duyệt G5 / G6 ngày 2026-12-25)

| # | Điểm lệch | Lý do |
|---|---|---|
| 1 | Thêm `HanhDongDuyet.BoSungGiayTo` (7) và `ThaoTacDon.boSungGiayTo` | Ghi lịch sử bổ sung giấy tờ; FE biết khi nào hiện nút |
| 2 | Payload các mutation đơn trả `KetQuaDonNghi { don, canhBao }` (trừ `boSungGiayToDon` trả `DonNghiPhep`) | Cần trả cảnh báo W7007 / W7009 kèm đơn |
| 3 | `DonNghiPhep.ngay` chỉ liệt kê ngày được tính (bảng `DonNghiPhepNgay`); xem trước vẫn trả đủ ngày kèm `tinh` | Không lưu ngày không tính |
| 4 | Nghỉ bù: ngày không đủ giờ chuẩn ghi `SoNgay = 0,5`, `Buoi = CaNgay`, số giờ thật ở `SoGio` | Đơn vị giờ không gắn buổi |
| 5 | Đơn do admin chưa liên kết hồ sơ lập: `NguoiLapId = null` | Người lập là NV; tài khoản quản trị thuần không có hồ sơ |
| 6 | `lichNghiPhep` trả `{ hang (phân trang 50), tongNghiTheoNgay, ngayLe }`; ngưỡng cảnh báo = max(1, ⌈tỷ lệ × số NV sau lọc⌉) | Tổng / ngày tính trên toàn bộ, không theo trang |
| 7 | `IAppDbContext` thêm `DonTu`, `DonNghiPhep`, `DonNghiPhepNgay`, `LichSuDuyet`; `LoaiTaiLieu.GiayToNghi` (9) thực ra mới thêm ở 4C (03 ghi 4A) | Service Application cần truy cập |
| 8 | Hàng chờ Dashboard đơn nghỉ đặt ở `HangChoDonNghi` (Application/Dashboard); test Dashboard đổi kỳ vọng `daTrienKhai` = true cho TBP | Tách khỏi `DashboardService` cho gọn file |
| 9 | Tham số `lyDo` của `tuChoiDon` / `rutNganDonNghi` nullable trong schema | Để service trả E7026 theo mã thay vì lỗi validate GraphQL |
| 10 | FE: duyệt / từ chối / hủy dùng một hộp thoại trong `ThanhThaoTacDon` (thay 3 tệp `HopThoai{Duyet,TuChoi,Huy}`); rút ngắn, bổ sung giấy tờ, đổi thời gian có tệp riêng | Cùng khuôn ô ý kiến / lý do |
| 11 | FE: kéo thả xong luôn mở hộp thoại đổi thời gian, lỗi E7xxx hiện trong khối xem trước (nút xác nhận khóa); đóng hộp thoại thì thẻ về chỗ cũ. Chưa có biểu tượng khóa cột kỳ chốt và tô đỏ thẻ bị chồng lúc kéo | Một luồng duy nhất cho chuột / bàn phím / nút; phần tô đỏ cần xem trước liên tục khi kéo |
| 12 | FE: bộ lọc loại nghỉ trên lịch chọn một loại (API nhận nhiều) | `WinComboBox` chọn một |
| 13 | FE: `TrangFormCauHinh` thêm prop `nhanLuu`, `khoaLuu`; nhãn `GIAY_TO_NGHI` thêm vào `NHAN_LOAI_TAI_LIEU`; mã 4C đặt ở `thongBaoDonTu.ts` rồi gộp vào `thongBao` | Tái dùng khung form; giữ tệp ≤ 300 dòng |
| 14 | FE: hộp duyệt chỉ có tab Nghỉ phép; "Đăng ký tăng ca" ở Đơn của tôi | Thuộc 4D |
| 15 | Test GraphQL 4C trên CSDL test: tài khoản demo chưa liên kết hồ sơ nên chỉ kiểm quyền + mã lỗi payload; luồng đầy đủ đã kiểm ở test service | Giới hạn dữ liệu fixture API |

## 5d. Điểm lệch so với 02 / 03 / 04 / 05 ở đợt 4D (đã duyệt G5 / G6 ngày 2026-12-25)

| # | Điểm lệch | Lý do |
|---|---|---|
| 1 | Phiếu OT dùng mutation riêng `duyetPhieuOT` / `tuChoiPhieuOT` / `huyPhieuOT` (04 §5 dự kiến dùng chung `duyetDon`…); `duyetNhieuDon` rẽ nhánh theo loại | **Người dùng chọn 2026-12-25**; giữ nguyên mutation và FE đơn nghỉ 4C |
| 2 | E7012 = khoảng < 0,5 giờ hoặc giờ bắt đầu = giờ kết thúc; vượt 12 giờ / ngày báo E7015 (trần ngày) | Để TC-OT-13 ra đúng mã trần ngày |
| 3 | Hoãn sang 4E: ghi `QuyDoiOT` khi xác nhận phiếu nghỉ bù, `quyDoiOTSangNghiBu`, E7020, `nghiBuDuKien`; 4D chỉ lưu `HinhThucBu` và hiện dòng "sẽ cộng X giờ nghỉ bù (4E)" | Theo phân đợt 06 |
| 4 | Thêm W7003: phiếu của NV khối hành chính trùng 08:00–17:00 thứ Hai – thứ Sáu | Nhắc TBP khi lập OT trong giờ hành chính |
| 5 | Người lập phiếu (TBP) không tự duyệt phiếu mình lập | Dùng lại quy tắc không tự duyệt của 4C |
| 6 | `tongHopGioOT` chỉ cộng phiếu `DaDuyet`; `tyLeTran` là tỷ lệ (0–1), trần = tháng khi có `thang`, năm khi không | Báo cáo giờ đã được chấp thuận |
| 7 | Tối đa 50 NV một lần lập phiếu | Giới hạn giao dịch và khối xem trước |
| 8 | `chiTietPhieuOT` chỉ gắn `[Authorize]`, phạm vi kiểm trong service (NV, người lập luôn xem được; ngoài phạm vi trả null) | Cùng cách `chiTietDonNghi` |
| 9 | Hộp thoại xác nhận giờ xem trước bằng cách cắt phân đoạn đã duyệt phía client (ghi rõ "ước tính"); backend phân đoạn lại khi lưu | `xemTruocPhieuOT` sẽ tự báo trùng giờ với chính phiếu đang xác nhận |
| 10 | FE: Báo cáo OT là trang riêng `don-tu.bao-cao-ot` (theo 05 §2) thay vì tab trong danh sách như kế hoạch; hộp duyệt chuyển tab qua `?loai=`, số lượng nằm trên tab | Khớp sitemap 05 |
| 11 | FE: `DuyetDonView` tách thành `HopDuyetDonNghi` + `HopDuyetPhieuOT`, chọn nhiều qua `useChonNhieu`; lịch sử xử lý tách `LichSuXuLy` dùng chung đơn nghỉ / phiếu OT | Giữ tệp ≤ 300 dòng, không lặp mã |
| 12 | FE: chọn hình thức bù bằng radio gốc (chưa có `WinRadio` trong bộ Win*); thêm nhiều NV bằng `WinComboBox` + thẻ có nút bỏ | Chưa có control chọn nhiều |
| 13 | Test GraphQL 4D cũng chỉ kiểm quyền, mã lỗi payload, trần chi phí truy vấn FE (tài khoản demo chưa liên kết hồ sơ) | Như §5c #15 |

## 5e. Điểm lệch so với 02 / 03 / 04 / 05 / 07 ở đợt 4E – 4F (đã duyệt G5 / G6 ngày 2026-12-25)

| # | Điểm lệch | Lý do |
|---|---|---|
| 1 | Khóa chống trùng khi nghỉ việc chi tiết hơn 02: `NV:{qd}:PHEP:DC`, `NV:{qd}:PHEP:{nam}`, `NV:{qd}:BU:{butToanId}` (một bút toán / năm phép / nguồn bù) | Chạy lại an toàn khi QĐ áp dụng lại; truy vết từng nguồn |
| 2 | Cộng giờ lễ trùng nghỉ tuần (job bước 5) chỉ xét các ngày lễ còn trong hạn dùng (≥ hôm nay − hạn tháng) | Ngày lễ quá hạn mà cộng thì phải chuyển tiền ngay |
| 3 | Tháng đủ điều kiện cho phép tỷ lệ nghỉ việc tính theo ngày lịch (≥ tỷ lệ × số ngày của tháng) | Thống nhất với `KeHoachCapPhep` |
| 4 | Thôi việc cũng hủy phiếu OT có ngày OT sau ngày nghỉ (chưa xác nhận, chờ duyệt / đã duyệt) | Không để phiếu treo của NV đã nghỉ |
| 5 | Rút ngắn đơn khi nghỉ việc không phát tín hiệu BHXH | Biến động BHXH đã theo QĐ thôi việc (M3) |
| 6 | QĐ do job áp dụng (không có người dùng): lịch sử duyệt ghi theo tài khoản của người tạo QĐ; không có tài khoản ⇒ bỏ dòng lịch sử | `LichSuDuyet.NguoiThucHienId` bắt buộc FK tài khoản |
| 7 | Bút toán chuyển tiền giờ bù hết hạn ghi ngày hạn + 1; nếu ngày đó thuộc kỳ đã chốt thì ghi hôm nay | Không ghi vào kỳ đã chốt |
| 8 | Thêm `HanhDongDuyet.DoiNghiBu = 9` cho lịch sử "đổi sang nghỉ bù" | 04 chưa có giá trị riêng |
| 9 | Chốt / mở khóa kỳ sai trạng thái trả `DON_SAI_TRANG_THAI` (E7006); chốt tạo bản ghi `KyLuong` nếu tháng chưa có | Dùng lại mã sẵn có; M6 chưa tạo kỳ lương |
| 10 | `QuyDoiOT.NgayHieuLuc` = ngày OT (hạn = ngày OT + hạn tháng) | Hạn tính từ sự kiện, khớp TC-NB |
| 11 | Excel tổng hợp tháng dùng tiêu đề cột tiếng Việt cố định | Theo mẫu xuất Excel sẵn có của dự án |
| 12 | FE: bảng nguồn nghỉ bù suy ra dòng "sắp hết hạn" từ tổng `nghiBuSapHetHan` (cộng dồn nguồn hạn sớm nhất) | Ngưỡng ngày là tham số backend, không lặp ở FE |
| 13 | Seed 4F: thêm tài khoản `nvfb.demo` (DEMO02 – F&B) vào cấu hình Development / E2E; khai báo nghỉ tuần đặt cho DEMO03; tạo sẵn kỳ lương tháng trước / tháng này (Mở) và kỳ phép năm trước "Đã chốt năm" | Để E2E có NV thuộc phạm vi `tbp.demo` và đủ tiền điều kiện E2E-50 |
| 14 | E2E: điều chỉnh E2E-44 / 45 / 49 / 50 theo `docs/tests/module-4/don-tu-nghi-phep-ot/01-kich-ban-e2e.md` mục "Điều chỉnh" | Ràng buộc nghiệp vụ đã duyệt (xác nhận giờ sau sự kiện, trần ngày, không tự duyệt) |
| 15 | Sửa lỗi 4D phát hiện khi chạy E2E-45: dòng "Sẽ cộng X giờ nghỉ bù" ở `ThongTinPhieuOT` hiện `gioQuyDoi` (giờ × hệ số OT, VD 6) thay cho giờ OT (4). Nay dùng `gioCongNhan ?? soGio` | Khớp backend ghi `QuyDoiOT` theo giờ × `NGHI_BU_HE_SO_QUY_DOI` (= 1); nếu tham số khác 1 thì dòng FE chưa nhân hệ số |
| 16 | Phát hiện chưa sửa (ngoài phạm vi, có từ trước): tiêu đề `h1` của `AppLayout` lấy `route.meta.tieuDe` viết cứng tiếng Việt ⇒ trang M4 có view tự hiện tiêu đề bị **trùng 2 tiêu đề**, và không đổi theo en / fr; sidebar cũng chưa i18n. E2E-48 chỉ xét vùng nội dung view | Đề xuất: `anTieuDe: true` cho route M4 có tiêu đề riêng + chuyển tiêu đề menu sang i18n – chờ người dùng quyết |


## 6. Tồn đọng Module 3 (ghi lại, không thuộc M4)
- `vue-tsc -b` (bước đầu của `npm run build`) lỗi TS2339 `navigator.clipboard` ở `frontend/e2e/07-mau-truong-la.e2e.ts:34` – có từ commit `m3`, chưa sửa vì ngoài phạm vi 4A.
- E2E-35 (`frontend/e2e/08-phu-luc.e2e.ts`) đã viết, chưa chạy xác nhận (bị ngắt). → 2026-12-25 chạy cùng toàn bộ E2E: lỗi locator thẻ "Lương áp dụng 12 tháng gần nhất" (`.last()` khớp div chỉ chứa tiêu đề) – chưa sửa.
- Chưa chạy lại `dotnet test`, `npm test`, type-check, build sau các thay đổi cuối của M3 (lần gần nhất BE 460/460). → 2026-12-24 đã chạy lại cùng đợt 4A: BE 511/511, FE vitest 156/156.
- TIEN_DO M3 đợt 3F và checklist UAT chưa cập nhật; danh sách điểm lệch 3F chờ duyệt.
