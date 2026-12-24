# 06 – Kế hoạch triển khai – Module 3

> Nguyên tắc (CLAUDE.md): làm theo lát cắt dọc **DB → GraphQL → Vue**, BE trước FE trong mỗi đợt; mỗi đợt kết thúc bằng cổng chất lượng §4. Ước lượng theo ngày công (1 dev full-stack có AI hỗ trợ), độ tin cậy ±30%.

## 1. WBS

### Đợt 3A – Nền tảng (≈ 3 ngày)

| Task | Nội dung | FR | Ước lượng |
|---|---|---|---|
| B3A.1 | Entity `ThongTinDonVi`, `LuongToiThieuVung`, `NguoiKyDaiDien`; enum mới (toàn bộ M3 để các đợt sau không đổi enum); tham số `HD_*`; quyền 49–51 + VaiTroQuyen 130–137; seed phụ cấp; migration `ThemNenTangHopDong`; schema.sql | FR-PC-03, FR-DV-01, FR-KY-01 | 1 |
| B3A.2 | Service + GraphQL: loại phụ cấp, người ký (một mặc định, hiệu lực), thông tin đơn vị, lương tối thiểu vùng (`LayLuongToiThieuVungAsync(ngay)`); test | FR-PC-01…02, FR-KY-01…02 | 1 |
| B3A.3 | `MayTrangThaiHopDong` + test bảng chuyển | – | 0,25 |
| F3A.1 | Route, menu (bỏ "sắp có"), i18n khung `hopDong.ts`, `CauHinhHopDongView` + các trang form cấu hình | FR-PC, FR-KY, FR-DV | 0,75 |
| F3A.2 | Badge/nhãn/utils dùng chung | – | (gộp) |

### Đợt 3B – Vòng đời hợp đồng (≈ 5 ngày)

> Phân tích nghiệp vụ & hợp đồng API đã duyệt 2026-12-23: [analyze/](analyze/README.md). Thu hồi / hủy ở 3B chỉ đổi trạng thái (vô hiệu bản in ở 3C); các trường `phuLuc`, `lichSuIn`, `banScan`, `nguoiKyDaiDien` không khai báo ở 3B.
> 3C bản cơ bản (2026-12-23, PRD v0.8): **scan tạm hoãn**, `banScan` không khai báo; xác nhận ký / kích hoạt là dialog.

| Task | Nội dung | FR | Ước lượng |
|---|---|---|---|
| B3B.1 | Migration `MoRongVongDoiHopDong` (gồm `HopDong.LuongHieuQua` NOT NULL default 0); `HopDongService` tạo/sửa/xóa + kiểm tra BR (`KiemTraHopDong` tách file; BR-31 một lần / chức danh, BR-32 85% lương thỏa thuận, cảnh báo W6002), `goiYHopDong` (lương `*GoiY`, mức giờ tối thiểu), số HĐ theo năm tạo nháp; `KetQuaLuuHopDong` | FR-HD-01…05, 13…14 | 1,5 |
| B3B.2 | Quy trình: trình, duyệt, trả lại, thu hồi, hủy; `LichSuXuLyHopDong`; Dashboard hàng chờ duyệt (loại 11) | FR-HD-06…09 | 1 |
| B3B.3 | Query danh sách (tham số rời) / đếm tab (`DemHopDong` + `sapHetHan`) / chi tiết (drawer dùng chung) / HĐ của tôi / tab NV; phạm vi theo bộ phận hiện tại, TBP không thấy `NHAP`/`CHO_DUYET`; ẩn lương (`HOP_DONG.XEM_LUONG`); DataLoader; `NhanVien.hopDongHienHanh` | FR-HD-16…18, FR-CN-01, FR-TH-04 | 0,75 |
| B3B.4 | `nhapHopDongDaKy` (scan bắt buộc → dùng sau khi có B3C.3; tạm để cuối đợt 3C) · **hoãn** (2026-12-23, cùng scan) | FR-HD-10 | 0,25 |
| F3B.1 | `HopDongView` + `BangHopDong` + `TomTatHopDongDrawer` | FR-HD-16…17 | 0,5 |
| F3B.2 | `FormHopDongView` + `useFormHopDong` + mục form (lương CB + HQ → lương thỏa thuận chỉ đọc) + `KhungTruocKhiLuu` + leave guard; utils kiểm tra BR (unit test); hiển thị `canhBao` | FR-HD-01…05, 13…14 | 1 |
| F3B.3 | `ChiTietHopDongView` (tab, tiến trình, thanh hành động, dialog), tab NV, `HopDongCuaToiView` | FR-HD-06…09, 18, FR-CN-01 | 0,75 |

### Đợt 3C – Mẫu văn bản & in trình ký (≈ 6 ngày – rủi ro cao nhất)

| Task | Nội dung | FR | Ước lượng |
|---|---|---|---|
| B3C.0 | **Spike** (0,5 ngày): OpenXML SDK – chuẩn hóa run, lặp dòng bảng, điều kiện; thử LibreOffice headless trên máy dev; chốt D4/D5; ghi kết quả vào TIEN_DO · ✅ gộp vào B3C.1–2 (OpenXML; PDF qua LibreOffice tùy chọn) | – | 0,5 |
| B3C.1 | Migration `ThemMauVanBanVaInTrinhKy`; `MauVanBanService` (tải, kiểm tra, phiên bản, mặc định, ngừng); danh mục trường (`DanhMucTruongTron` – nguồn sự thật trong code) · ✅ 2026-12-23 | FR-MAU-01…05, 07 | 1,5 |
| B3C.2 | `TronVanBanService` (Infrastructure): chuẩn hóa, thay trường, định dạng (`:chu` – `SoTienBangChu` trong Domain/Common có test), lặp, điều kiện, chân trang, watermark; `IBoChuyenPdf` + bản LibreOffice + bản rỗng · ✅ trừ watermark xem trước | FR-IN-02, 04, MAU-06 | 1,5 |
| B3C.3 | `InVanBanService`: `thongTinIn`, `inTrinhKy`, `xemTruoc`, mã tải một lần, `LichSuInVanBan`; endpoint tệp; `xacNhanDaKy`, `thayBanScan`; kích hoạt (cơ bản, chưa BHXH); `nhapHopDongDaKy` · 🟨 2026-12-23: xong `thongTinIn`, `inTrinhKy`, `LichSuInVanBan`, link tải một lần `/tep/xuat`, endpoint tệp, `xacNhanDaKy` (không scan), `kichHoat` + job 00:30; **chưa**: `xemTruoc`, `thayBanScan`, `nhapHopDongDaKy` | FR-IN-01…06, FR-HD-10…12 | 1,25 |
| F3C.1 | `MauVanBanView`, `FormMauVanBanView`, `ChiTietMauVanBanView` + `BangTruongTron` (sao chép), xem trước · ✅ dạng tab "Mẫu văn bản" trong Cấu hình hợp đồng; chưa có xem trước | FR-MAU-* | 0,75 |
| F3C.2 | `InHopDongView` / `TrangInVanBan` + `useInVanBan` (tải theo mã) · ✅ (`InHopDongView`, `BanInHopDong`, `KiemTraDuLieuIn`; tải qua `taiXuongTep`) | FR-IN-01…04 | 0,5 |
| F3C.3 | `XacNhanKyView` + `BuocXacNhanKy`; trang nhập HĐ đã ký · 🟨 `DialogXacNhanKy` + dialog kích hoạt; không scan, chưa nhập HĐ đã ký | FR-IN-05…06, FR-HD-10 | 0,5 |
| D3C.1 | Soạn **4 mẫu .docx chuẩn** (thử việc, XĐTH, KXĐTH, phụ lục) theo mẫu HĐ phổ biến của BLLĐ 2019 để seed / UAT; pháp chế KS rà · ⬜ (có mẫu khởi đầu sinh tự động `/tep/mau-khoi-dau/HopDong`) | – | 0,5 |

### Đợt 3D – Phụ lục, lương áp dụng, tích hợp (≈ 5 ngày)

> Đã chốt Q-3D-01…17 (2026-12-23, PRD v0.9): [analyze/khai-quat-chuc-nang-dot-3d.md](analyze/khai-quat-chuc-nang-dot-3d.md). Ước lượng tăng ≈ 6 ngày do thêm chấm dứt trực tiếp, mẫu phụ lục và ẩn lương trên QĐ.
>
> **Trạng thái (2026-12-23):** đã triển khai đủ B3D.1…F3D.2; các điểm lệch khi triển khai đã được duyệt (PRD v0.10 §11.1 #25). Còn E2E Playwright (đợt 3F).

| Task | Nội dung | FR | Ước lượng |
|---|---|---|---|
| B3D.1 | Migration `MoRongPhuLucHopDong` (gồm `LuongHieuQuaMoi`); `PhuLucService` (dùng chung quy trình + in + ký qua abstraction `IDoiTuongKy`) · *v0.9:* migration gồm `PhuLucPhuCapDeXuat.TyLeMoi`, `QuyetDinhNhanSu.LuongHieuQuaMoi`, `QuyetDinhPhuCap` (`SoTienMoi` null, `TyLeMoi`); chặn HĐ thử việc (E6040), phụ lục tay không chức danh; `huyHopDong` hủy kèm phụ lục; in phụ lục (`thongTinInPhuLuc`, `inTrinhKyPhuLuc`, nhóm trường `PL.*`, mẫu khởi đầu phụ lục); xác nhận ký / kích hoạt (E6041); job: **HĐ trước, phụ lục sau**; hàng chờ loại 12 · ✅ (migration áp DB dev; `CK_HopDongPhuCap_TyLe` nới ≥ 0; phụ lục từ QĐ cũng phải in trước khi ký; khối lặp `PhuCapPL`) | FR-PL-01…03, 05…06 | 1,25 |
| B3D.2 | `vw_LuongApDung` (SQL Server + SQLite, có cột `LuongHieuQua`) + `LuongApDungService` (`theoNgay`, `theoKhoang`); test nhiều phụ lục / coalesce từng trường · *v0.9:* view **một định nghĩa** (truy vấn con `MAX`, `TuNgayKeTiep`); phụ cấp tiền hoặc %; gộp đoạn; giới hạn 366 ngày; `GoiYHopDongService` (tái ký) đổi sang lương đang áp dụng · ✅ | FR-LG-01…02 | 1 |
| B3D.3 | Tích hợp QĐ: mở `ThayDoiLuong`; phụ lục `ChoKy` từ QĐ bổ nhiệm/miễn nhiệm/điều chuyển/thay đổi lương; QĐ thôi việc → chấm dứt; hủy QĐ → hủy phụ lục · *v0.9:* sinh phụ lục khi **`kyQuyetDinh`**; input QĐ lương CB / HQ / BH + phụ cấp; `QuyetDinh.anLuong`; `ChamDutHopDong` dùng chung cho QĐ thôi việc và **`chamDutHopDong`** (FR-HD-15) · ✅ (lương trên QĐ theo quyền xem lương: thiếu quyền ⇒ `KHONG_DU_QUYEN`, sửa giữ nguyên; HĐ thêm hành động `CHAM_DUT`, ngày chấm dứt trong thời hạn HĐ) | FR-TH-01, 03, FR-PL-04, 07…08 | 1,25 |
| B3D.4 | Tiếp nhận → HĐ nháp (đóng NK-05); hủy tiếp nhận chặn / hủy HĐ · *v0.9:* ánh xạ lương theo PRD §4.4 v0.9; không kiểm quy tắc chặn khi sinh · ✅ (số HĐ nháp cấp trong giao dịch tiếp nhận, không tự thử lại) | FR-TH-02 | 0,5 |
| F3D.1 | `FormPhuLucView` (cột "đang áp dụng" → "mới"), `ChiTietPhuLucView`, tab "Lương & phụ lục" + `DongThoiGianLuong`, dialog ký / kích hoạt phụ lục, trang in phụ lục; *v0.9:* `ChamDutHopDongView` · ✅ dòng thời gian lương + danh sách phụ lục đặt trên chi tiết HĐ (không tab riêng); `ThanhHanhDongPhuLuc` riêng; Q6019 / Q6020 | FR-PL-* | 0,75 |
| F3D.2 | Form QĐ M2: nội dung `ThayDoiLuong`; kết quả tiếp nhận hiện HĐ nháp + liên kết · *v0.9:* khối lương / phụ cấp cho 4 loại QĐ, ẩn theo `HOP_DONG.XEM_LUONG`; liên kết phụ lục trên chi tiết QĐ · ✅ | FR-TH-01…02 | 0,25 |

### Đợt 3E – Job, cảnh báo, BHXH (≈ 2,5 ngày)

| Task | Nội dung | FR | Ước lượng |
|---|---|---|---|
| B3E.1 | `HopDongHangNgayJob` (kích hoạt phụ lục/HĐ, hết hạn) idempotent; đăng ký cùng scheduler job M2 · *v0.11:* thêm bước hết hạn (`NgayHetHan < hôm nay`), không đổi NV, không sinh BH; lỗi đồng thời một HĐ chỉ bỏ qua HĐ đó | FR-CB-01 | 0,5 |
| B3E.2 | ~~`vw_HopDongSapHetHan`~~; Dashboard `canhBaoHopDong` 3 loại + `hopDongId`; ~~`hopDongSapHetHan`~~ ⇒ `xuatDanhSachHopDong` (không cột lương); tham số ngưỡng (`HD_CANH_BAO_HET_HAN_NGAY`, `CHUNG_CHI_CANH_BAO_NGAY` – NK-M3-02) *(v0.11)* | FR-CB-02…04 | 0,75 |
| B3E.3 | `BienDongBaoHiemTuHopDong` (tăng mới / tăng lại / điều chỉnh / giảm) gọi từ kích hoạt, phụ lục, chấm dứt · *v0.11:* giảm do nghỉ việc chỉ từ áp dụng QĐ thôi việc (kể cả HĐ đã hết hạn); cùng giao dịch, chống trùng (02 §10 v0.11) | FR-BH-01…03 | 0,75 |
| F3E.1 | Dashboard (i18n nhãn – NK-M3-01), danh sách sắp hết hạn, hành động "Đánh giá & lập HĐ chính thức" · *v0.11:* nút **Lập HĐ** (chỉ `HOP_DONG.QUAN_LY`), drawer tóm tắt, "Xem tất cả", ô ngưỡng + nút Xuất Excel trên danh sách | FR-CB-02…04 | 0,5 |

### Đợt 3F – Dữ liệu mẫu, E2E, UAT (≈ 3 ngày)

| Task | Nội dung | Ước lượng |
|---|---|---|
| B3F.1 | Seed demo: HĐ hiệu lực cho 100% NV mẫu, 1 NV có 2 phụ lục, 1 NV XĐTH lần 2, 2 HĐ sắp hết hạn, 1 thử việc sắp kết thúc; 4 mẫu D3C.1; 2 người ký · *v0.11:* chưa có seed NV mẫu ⇒ seed bằng code 8 + 1 NV (tiền tố `DEMO`, ngày tương đối, idempotent), gắn `nv.demo` / `tbp.demo` khi chưa gắn NV; bật cờ `Seed:DuLieuMau` chỉ Development / E2E; 4 mẫu soạn nháp từ mẫu khởi đầu, tệp ở `database/seed/mau-van-ban/`, nạp khi loại chưa có mẫu hoạt động; không seed biến động BH | 0,75 |
| T3F.1 | Playwright E2E ([07 §4](07-ke-hoach-kiem-thu.md#4-kịch-bản-e2e-playwright)) · *v0.11:* `@playwright/test` + Chromium trong `/frontend` (`e2e/`, `playwright.config.ts`, script `npm run e2e`), DB riêng `HotelHR_E2E` (kiểm tên chứa `E2E` trước khi chạy), `workers: 1`, thêm E2E-39 | 1,25 |
| T3F.2 | UAT với HR, sửa lỗi, cập nhật tài liệu, chốt câu hỏi PRD §11.2 | 1 |

### Đợt sau 3D – Đề xuất tăng lương theo hệ số hiệu quả (chưa ước lượng)

| Task | Nội dung | Ghi chú |
|---|---|---|
| A3G.0 | Phân tích nghiệp vụ & API (skill `business-analyze`): người nhập hệ số, khoảng giá trị, điều kiện đủ đề xuất, quy trình duyệt, liên kết QĐ `ThayDoiLuong` | Chốt PRD §11.2 #20 – cổng G1–G3 trước khi code |
| B/F3G.* | Bảng hệ số tháng, đề xuất tăng lương, sinh QĐ → phụ lục | Ước lượng sau A3G.0; phụ thuộc B3D.3 |

**Tổng ≈ 24,5 ngày công** (3A–3F) (chưa gồm đệm 20% cho rủi ro trộn mẫu / PDF).

## 2. Phụ thuộc

```mermaid
flowchart LR
    A1[B3A.1] --> A2[B3A.2] --> B1[B3B.1]
    A3[B3A.3] --> B2[B3B.2]
    B1 --> B2 --> B3[B3B.3]
    C0[B3C.0 spike] --> C2[B3C.2]
    B2 --> C1[B3C.1] --> C2 --> C3[B3C.3]
    C3 --> D1[B3D.1]
    B3 --> D2[B3D.2]
    D1 --> D3[B3D.3]
    C3 --> D4[B3D.4]
    C3 --> E1[B3E.1]
    D2 --> E3[B3E.3]
    E1 --> E3
    B3 --> F3B[F3B.*]
    C3 --> F3C[F3C.*]
    D3 --> F3D[F3D.*]
    E3 --> T[3F]
```

B3C.0 (spike) chạy **song song** với 3B để gỡ rủi ro sớm.

## 3. Thư viện & hạ tầng cần chốt

| Hạng mục | Đề xuất | Ghi chú |
|---|---|---|
| Trộn .docx | `DocumentFormat.OpenXml` (MIT, Microsoft) | Không cần Office trên server |
| Chuyển PDF | LibreOffice `soffice --headless --convert-to pdf` qua `IBoChuyenPdf` | Cấu hình `InVanBan:BoChuyenPdf:DuongDan`; không có ⇒ chỉ .docx (D5). Phương án dự phòng (thư viện thương mại) cần người dùng duyệt chi phí |
| Excel cảnh báo | Thư viện xuất Excel đã dùng ở M2 (nếu có) – không thêm mới | |
| FE | Không thêm thư viện; tải tệp bằng `fetch` + blob | |

## 4. Cổng chất lượng mỗi đợt
1. `dotnet build` 0 cảnh báo, `dotnet test` xanh (thêm test U/I theo [07](07-ke-hoach-kiem-thu.md)).
2. `dotnet ef migrations has-pending-model-changes` sạch; `database/schema.sql`, `init_schema.sql` cập nhật, chạy 2 lần trên CSDL tạm.
3. `backend/schema.graphql` xuất lại; FE `codegen`, `vue-tsc -b`, `npm run build`, `npm test` xanh.
4. Rà quy tắc: file ≤ 300 dòng; không chuỗi hiển thị cố định; mã thông báo 6xxx; **không form trong drawer**.
5. Cập nhật [TIEN_DO.md](TIEN_DO.md) (task, nhật ký, sai khác thiết kế).
6. Trước `database update` trên CSDL dev: sao lưu `.bak`, kiểm tra xung đột Id seed.

## 5. Rủi ro lịch
| Rủi ro | Dấu hiệu | Phản ứng |
|---|---|---|
| Trộn mẫu phức tạp hơn dự kiến (header/footer, textbox, bảng lồng) | Spike B3C.0 > 1 ngày | Giới hạn phạm vi: trường trong body + bảng + header/footer; textbox ghi "không hỗ trợ" |
| PDF không cài được trên server KS | Spike thất bại trên môi trường đích | Chỉ .docx; HR in từ Word |
| HR chậm chốt câu hỏi §11.2 | Tới 3D chưa trả lời | Dùng mặc định trong tham số, ghi vào nhật ký |
