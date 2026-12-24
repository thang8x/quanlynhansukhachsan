# Khái quát chức năng – Đợt 3B: Vòng đời hợp đồng

| Thuộc tính | Giá trị |
|---|---|
| Module | 3 – Hợp đồng lao động |
| Đợt | 3B (B3B.1–B3B.3, F3B.1–F3B.3; B3B.4 dời cuối 3C) |
| Mã tài liệu | M3-3B-KQ |
| Phiên bản / ngày | v0.1 – 2026-12-23 |
| Trạng thái | **Approved** 2026-12-23 – người dùng duyệt toàn bộ đề xuất (cổng G1–G4 cho 3B) |
| Người lập | Claude Code |
| Phạm vi khảo sát | Nhánh `develop`, working tree 2026-12-23 (sau 3A, đã áp migration `ThemNenTangHopDong` lên DB dev) |
| Liên quan | 01 §3.2, §4 · 02 §2–§3 · 03 §3.1, §3.5, §8 · 04 §1–§3, §8–§9 · 05 §2–§5 · 06 §1 (3B) · 07 TC-HD-01…21, TC-CN-01 |

## 1. Mục tiêu

Đưa hợp đồng lao động vào hệ thống từ lúc **lập nháp** tới khi **được GM duyệt chờ ký** (`CHO_KY`), cùng các màn hình tra cứu. Sau 3B, HR lập được HĐ đúng luật (thời hạn, 85% thử việc, lương tối thiểu vùng, số lần XĐTH), GM duyệt / trả lại trên hệ thống, TBP / Kế toán / NV tra cứu đúng phạm vi và đúng quyền xem lương.

Các bước **in trình ký → xác nhận đã ký → kích hoạt** (để HĐ thật sự `HIEU_LUC`) thuộc **3C**; phụ lục, lương áp dụng, chấm dứt thuộc **3D**; cảnh báo hết hạn thuộc **3E**.

## 2. Phạm vi

| Trong 3B | Ngoài 3B (đợt) |
|---|---|
| Gợi ý loại HĐ, lập / sửa / xóa HĐ nháp, tái ký (tạo HĐ mới từ HĐ cũ) | In trình ký, mẫu .docx, người ký trên bản in (3C) |
| Kiểm tra BR-31…36 ở Backend (và FE để phản hồi nhanh) | Xác nhận đã ký + scan, kích hoạt, cập nhật hồ sơ NV, BHXH (3C/3D) |
| Trình duyệt, duyệt, trả lại, thu hồi về nháp, hủy | Vô hiệu bản in khi thu hồi / hủy (cần `LichSuInVanBan` – 3C) |
| Lịch sử xử lý `LichSuXuLyHopDong` | Nhập HĐ đã ký `nhapHopDongDaKy` (B3B.4, dời cuối 3C vì cần scan) |
| Hàng chờ duyệt Dashboard loại 11 `HOP_DONG` (GM) | Phụ lục, lương áp dụng theo ngày, `vw_LuongApDung` (3D) |
| Danh sách / đếm tab / chi tiết / tóm tắt / HĐ của NV / HĐ của tôi | Chấm dứt HĐ, tích hợp QĐ thôi việc, tiếp nhận ứng viên sinh HĐ (3D) |
| Ẩn lương theo `HOP_DONG.XEM_LUONG` (BR-44) | Cảnh báo hết hạn, `vw_HopDongSapHetHan`, job hằng ngày (3E) |
| Mở mục menu "Hợp đồng" (bỏ "sắp có"), tab "Hợp đồng" hồ sơ NV, "HĐ của tôi" | Xuất Excel danh sách sắp hết hạn (3E) |

> Hệ quả: hết 3B **chưa có HĐ nào `HIEU_LUC`** được tạo qua giao diện (trừ dữ liệu có sẵn). Tab "Hiệu lực" / "Đã kết thúc", `hopDongHienHanh`, "HĐ của tôi" chỉ có dữ liệu thật sau 3C – test 3B dùng dữ liệu mẫu.

## 3. Tác nhân & quyền (đã seed ở 3A – *Đã xác minh* `DanhSachQuyen.cs`, `VaiTroMacDinh.cs`)

| Tác nhân | Quyền liên quan | Việc trong 3B |
|---|---|---|
| HR | `HOP_DONG.XEM` (T), `HOP_DONG.QUAN_LY` (T), `HOP_DONG.XEM_LUONG` (T) | Lập / sửa / xóa nháp, trình, thu hồi, hủy, tra cứu |
| GM | `HOP_DONG.XEM` (T), `HOP_DONG.DUYET` (T), `HOP_DONG.XEM_LUONG` (T) | Duyệt / trả lại, hàng chờ Dashboard |
| TBP | `HOP_DONG.XEM` (B) | Xem HĐ NV bộ phận, **không** thấy lương |
| Kế toán | `HOP_DONG.XEM` (T), `HOP_DONG.XEM_LUONG` (T) | Xem, có lương |
| Admin | `HOP_DONG.XEM` (T), `HOP_DONG.XEM_LUONG` (T) | Xem (không lập HĐ – ma trận hiện tại) |
| Nhân viên | `HOP_DONG.XEM` (C), `HOP_DONG.XEM_LUONG` (C) | HĐ của tôi (trừ `NHAP`, `CHO_DUYET`, `DA_HUY`) |

## 4. Luồng nghiệp vụ phần 3B

```mermaid
flowchart LR
    A([HR mở trang lập HĐ]) --> B[goiYHopDong<br/>loại gợi ý, HĐ trước,<br/>số lần XĐTH, tối thiểu vùng]
    B --> C[taoHopDongLaoDong<br/>BR-31…36 → NHAP + số HĐ]
    C --> D{HR}
    D -->|sửa| E[capNhatHopDong] --> D
    D -->|xóa| X[xoaHopDong<br/>xóa mềm]
    D -->|trình| F[trinhDuyetHopDong<br/>kiểm lại BR → CHO_DUYET]
    F --> G{GM}
    G -->|duyệt| H[duyetHopDong → CHO_KY]
    G -->|trả lại + lý do| I[traLaiHopDong → NHAP]
    I --> D
    H -->|HR thu hồi + lý do| J[thuHoiHopDong → NHAP]
    J --> D
    H -.->|3C: in, xác nhận ký, kích hoạt| K[(DA_KY / HIEU_LUC)]
    D & F & H -->|HR hủy + lý do| Z[huyHopDong → DA_HUY]
```

Phần máy trạng thái (`MayTrangThaiHopDong`, *Đã xác minh*) dùng ở 3B: `CapNhat` (Nhap→Nhap), `TrinhDuyet`, `Duyet`, `TraLai`, `ThuHoi`, `Huy` (từ Nhap/ChoDuyet/ChoKy/DaKy). Các hành động `InTrinhKy`, `XacNhanDaKy`, `KichHoat`, `ChamDut`, `HetHan`, `TaiKy` đã có trong máy nhưng API thuộc đợt sau (riêng **Tái ký** ở 3B chỉ là mở form lập HĐ mới với `hopDongTruocId`).

## 5. Danh sách chức năng → yêu cầu → API → màn hình

| # | Chức năng | FR / BR | API (Planned) | Màn hình / thành phần FE | Tài liệu chi tiết |
|---|---|---|---|---|---|
| 1 | Gợi ý khi lập / tái ký | FR-HD-13, 14 · BR-33 | `goiYHopDong` | `FormHopDongView` (khung "Trước khi lưu") | [lap-hop-dong-nhap](lap-hop-dong-nhap-api-analysis.md) |
| 2 | Lập HĐ nháp | FR-HD-01…04 · BR-31…36 | `taoHopDongLaoDong` | `FormHopDongView`, `useFormHopDong`, `utils/formHopDong.ts` | như trên |
| 3 | Sửa HĐ nháp | FR-HD-05 · BR-38 | `capNhatHopDong` | `FormHopDongView` (`/:id/sua`) | như trên |
| 4 | Xóa HĐ nháp | FR-HD-05 | `xoaHopDong` | `ChiTietHopDongView` (WinDialog) | như trên |
| 5 | Trình duyệt | FR-HD-06 | `trinhDuyetHopDong` | Thanh hành động chi tiết, nút "Lưu & trình" | [quy-trinh-duyet](quy-trinh-duyet-hop-dong-api-analysis.md) |
| 6 | Duyệt / trả lại | FR-HD-07 | `duyetHopDong`, `traLaiHopDong` | Chi tiết HĐ, `KhoiHangChoDuyet` | như trên |
| 7 | Thu hồi về nháp | FR-HD-08 · BR-38 | `thuHoiHopDong` | Chi tiết HĐ (dialog lý do) | như trên |
| 8 | Hủy HĐ | FR-HD-09 · BR-42 | `huyHopDong` | Chi tiết HĐ (dialog lý do) | như trên |
| 9 | Hàng chờ GM | FR-HD-06 | `hangChoDuyet` (mở rộng loại 11) | Dashboard | như trên |
| 10 | Danh sách + tab đếm | FR-HD-16 · BR-44 | `danhSachHopDong`, `demHopDongTheoTrangThai` | `HopDongView`, `BangHopDong` | [tra-cuu](tra-cuu-hop-dong-api-analysis.md) |
| 11 | Drawer tóm tắt | FR-HD-17 | `tomTatHopDong` | `TomTatHopDongDrawer` (chỉ đọc) | như trên |
| 12 | Chi tiết HĐ | FR-HD-18 | `chiTietHopDong` (+ `hanhDongDuocPhep`, `lichSuXuLy`) | `ChiTietHopDongView`, `TienTrinhHopDong`, `ThanhHanhDongHopDong` | như trên |
| 13 | Tab HĐ trong hồ sơ NV | FR-HD-16 | `hopDongCuaNhanVien` | `TabHopDongNhanVien` trong `ChiTietNhanVienView` | như trên |
| 14 | HĐ của tôi | FR-CN-01 | `hopDongCuaToi` | `ca-nhan/HopDongCuaToiView` | như trên |
| 15 | HĐ hiện hành trên NV | FR-TH-04 (một phần) | trường `NhanVien.hopDongHienHanh` | Hồ sơ NV | như trên |

## 6. Thay đổi dữ liệu dự kiến (migration `MoRongVongDoiHopDong` – 03 §8)

| Đối tượng | Thay đổi | Ghi chú |
|---|---|---|
| `HopDong` | Thêm cột `NguonTao` (int, mặc định 1), `LuongChinhThucDuKien`, `DiaDiemLamViec`, `ThoiGioLamViec`, `HoSoTuyenDungId`, `NguoiDuyetId`, `NgayDuyet`, `LyDoTraLai`, `LyDoHuy`, `LyDoChamDutLoai`, `QuyetDinhChamDutId` | Cột in/scan (`NguoiKyDaiDienId`, `LichSuInDaKyId`, `BanScanTaiLieuId`, `NgayXacNhanKy`) **để 3C** theo 03 §8 |
| `HopDong` | CK `CK_HopDong_ThuViec` (`Loai <> 1 OR LuongChinhThucDuKien IS NOT NULL`); chỉ mục `IX_HopDong_TrangThai_NgayHetHan`, `IX_HopDong_NhanVien_NgayHieuLuc` | Đã có: `CK_HopDong_NgayHetHan`, `CK_HopDong_CoThoiHan`, `CK_HopDong_Luong`, `UX_HopDong_MotHopDongHieuLuc`, unique `SoHopDong` (*Đã xác minh* `HopDongConfiguration.cs`) |
| `LichSuXuLyHopDong` | Bảng mới (HopDongId / PhuLucHopDongId, HanhDong, TuTrangThai, DenTrangThai, YKien ≤ 1000, NguoiThucHienId, ThoiDiem) | Khuôn `LichSuXuLyTuyenDung` + helper `LichSuTuyenDung` (M2) |
| Dashboard | `LoaiYeuCauDuyet.HopDong = 11` (enum C#, không đổi DB) | Đang tới 10 (*Đã xác minh* `DashboardModels.cs`) |
| Dữ liệu cũ | Không đổi dữ liệu; enum đã nối ở 3A | DB dev hiện chưa có dòng `HopDong` nào (*Đã xác minh* 2026-12-21) |

## 7. Phụ thuộc

- **3A (xong):** `MayTrangThaiHopDong`, tham số `HD_*` (`MaThamSo`), `ILuongToiThieuVungService.LayLuongToiThieuVungAsync`, danh mục `LoaiPhuCap`, quyền 49–51.
- **M2:** `NhanVien` (`BoPhanId`, `ChucDanhId`, `TrangThai`), `ChucDanh.TrinhDoYeuCau` + `ThoiHanThuViec.SoNgayToiDa`, `IPhamViDuLieuService`, `IMaTuSinhService`, `DongThoi`, `MayTrangThaiExtensions` (`CHUYEN_TRANG_THAI_KHONG_HOP_LE`), Dashboard `hangChoDuyet`, khuôn UI trang form (`FormHoSoView`, `useHoiKhiRoiTrang`, `TrangFormCauHinh`).

## 8. Tiêu chí nghiệm thu đợt 3B (rút từ 07)

TC-HD-01…10, 12 (phần trạng thái có ở 3B), 17, 18, 20, 21, TC-CN-01 (dữ liệu mẫu), TC-FE-01 đạt; `dotnet build`/`test`, `npm run build`/`test` đạt; migration `MoRongVongDoiHopDong` sạch, script idempotent; chạy thử trên DB dev: HR lập → trình → GM duyệt / trả lại → HR thu hồi / hủy; TBP chỉ thấy HĐ bộ phận và không thấy lương.

TC-HD-11 (thu hồi vô hiệu bản in), 13–16, 19 **không** nghiệm thu ở 3B (thuộc 3C/3D).

## 8a. Cơ cấu lương thỏa thuận (bổ sung 2026-12-23 – quyết định người dùng)

Nghiệp vụ HR thực tế: **lương thỏa thuận = lương cơ bản + lương hiệu quả**. Bộ tài liệu 01–05 và PRD §4.2 trước đó chỉ có lương cơ bản, lương đóng BH, phụ cấp ⇒ **thiếu**, nay bổ sung:

| # | Quyết định | Áp dụng |
|---|---|---|
| L1 | HĐ ghi **mức lương hiệu quả chuẩn**, ứng với **hệ số đánh giá 1.0**. Hằng tháng đánh giá ra hệ số (vd 0.8 / 1.0 / 1.2); lương hiệu quả thực nhận = mức chuẩn × hệ số – **M5 tính**, M3 chỉ lưu mức chuẩn | 3B: cột + API; M5: tính lương |
| L2 | **Lương đóng BH** dựa trên lương cơ bản (+ phụ cấp tính BH); lương hiệu quả (khoản biến động) **không** vào mức đóng BH. Mặc định `luongDongBaoHiem = luongCoBan`; vẫn ≥ tối thiểu vùng (BR-36) | 3B |
| L3 | **BR-32 (85% thử việc)** so trên **lương thỏa thuận**: `(luongCoBan + luongHieuQua)` thử việc ≥ 85% × lương thỏa thuận chính thức dự kiến | 3B |
| L4 | **Đề xuất tăng lương** dựa trên hệ số hiệu quả là **chức năng mới** – cần phân tích riêng (quy trình, người đề xuất / duyệt, nguồn hệ số hằng tháng) trước khi đưa vào kế hoạch; khi duyệt thì thực hiện bằng QĐ thay đổi lương (M2) sinh phụ lục (3D) đổi lương cơ bản và/hoặc lương hiệu quả | Ngoài 3B – đề xuất đợt riêng sau 3D |

**Tác động dữ liệu đề xuất** (cần duyệt sửa 03 trước khi tạo migration):
- `HopDong.LuongHieuQua` `decimal(18,2)` NOT NULL mặc định 0, CK ≥ 0 – thêm vào migration `MoRongVongDoiHopDong` (3B).
- `HopDong.LuongChinhThucDuKien` đổi nghĩa thành **lương thỏa thuận chính thức dự kiến** (cơ bản + hiệu quả) – không đổi cột.
- `PhuLucHopDong.LuongHieuQuaMoi` `decimal(18,2)` null – migration 3D.
- `vw_LuongApDung` (3D) thêm cột `LuongHieuQua`; trường trộn mẫu in (3C) thêm `HD.LuongHieuQua`, `HD.LuongThoaThuan`.
- Lưu **hệ số đánh giá hằng tháng** ở đâu, ai nhập – thuộc chức năng L4 / M5 (câu hỏi Q9).

**Tài liệu đã duyệt cần sửa khi được đồng ý:** PRD §4.2, 01 FR-HD-01/03 + BR-32 + §5.1, 03 §3.1/§3.2/§5, 04 §1/§3/§7, 05 §3.3–3.4, 07 TC-HD-04.

## 9. Rủi ro

| Rủi ro | Mức | Giảm thiểu |
|---|---|---|
| Quy tắc thử việc / XĐTH sai luật ⇒ HĐ không hợp lệ | High | Test biên TC-HD-02…05, 18; HR chốt câu hỏi Q1–Q3 trước khi code |
| Lộ lương với TBP qua API (không chỉ UI) | High | Ẩn ở resolver (`anLuong`, `luongCoBan = null`, `phuCap = []`); test GraphQL TC-HD-20 |
| Lỗ số HĐ khi hủy / xóa nháp | Medium | Chấp nhận theo 02 §3 (chờ HR #14); sinh số qua `IMaTuSinhService` với nguồn `IgnoreQueryFilters()` |
| Không có HĐ `HIEU_LUC` thật tới 3C ⇒ tab / kiểm chồng thời gian khó thử tay | Medium | Seed dữ liệu test qua SQLite; UAT tay sau 3C |
| Sai lệch quy ước lỗi trong 04 (payload, `KHONG_CO_QUYEN`) | Low | Theo code; xin chốt Q8 |

## 10. Câu hỏi cần chốt trước khi code

Tổng hợp từ 3 tài liệu chi tiết (mã Q tham chiếu mục "Vấn đề & câu hỏi" của từng file):

> **Đã duyệt 2026-12-23** (người dùng: "đồng ý các đề xuất"): toàn bộ đề xuất mặc định Q1–Q11, mọi mục V-*, L1–L4 được chấp nhận và đã cập nhật vào PRD v0.7 và 01–07. Các cột "Đề xuất" trong bảng vấn đề dưới đây là **kết luận đã chốt**.

| ID | Câu hỏi | **Kết luận đã chốt (2026-12-23)** |
|---|---|---|
| Q1 | Thử việc 6 ngày (phổ thông): ngày làm việc hay ngày lịch? | Kiểm theo **ngày lịch** = 6 (đơn giản, chặt hơn); ghi chú cho HR |
| Q2 | BR-31 "thử việc một lần cho một công việc": cùng chức danh hay mọi HĐ thử việc trước? | Chặn khi NV đã có HĐ thử việc (không `DA_HUY`) **cùng chức danh** – mã `DA_THU_VIEC_CHUC_DANH` / E6035 |
| Q3 | HĐ thay thế (FR-HD-04) nhận biết thế nào? | `hopDongTruocId` trỏ tới HĐ đang chồng ⇒ cho phép giao (HĐ cũ chấm dứt khi HĐ mới hiệu lực – 3C) |
| Q4 | Năm trong số HĐ `HD-{yyyy}-…` lấy theo ngày tạo hay ngày ký; đánh số lại mỗi năm? | Năm **tạo nháp**, đánh số lại theo năm |
| Q5 | Mã cảnh báo cho "lương đóng BH > lương CB + phụ cấp tính BH" | **W6002** (đã có sẵn trong 05 §6 đúng nghĩa – bản phân tích trước ghi nhầm "chưa có"); mã BE `LUONG_DONG_BH_VUOT_LUONG_CO_BAN` |
| Q6 | TBP có thấy HĐ `NHAP` / `CHO_DUYET` của bộ phận không? | **Không** – chỉ thấy từ `CHO_KY` trở đi (tránh lộ dự thảo) |
| Q7 | Thu hồi / hủy ở 3B chưa có bản in | Chỉ đổi trạng thái + lịch sử; phần vô hiệu bản in bổ sung ở 3C |
| Q8 | Mã lỗi quyền và cách mô tả payload trong 04 | Dùng `KHONG_DU_QUYEN` và payload `ketQua` + `loi` như code; cập nhật 04 khi được duyệt |
| Q9 | Hệ số đánh giá hằng tháng (L1) do ai nhập, ở đâu (TBP chấm trên hệ thống / nhập từ file / M5), khoảng giá trị và bước? | Phân tích trong chức năng đề xuất tăng lương (L4); 3B chỉ lưu mức chuẩn |
| Q10 | HĐ **theo giờ** có lương hiệu quả không (mức tháng hay theo giờ)? | Cho phép, hiểu là mức **tháng**; HR để 0 nếu không áp dụng |
| Q11 | Đề nghị tuyển dụng M2 đang có `LuongThuViec`, `LuongChinhThuc` (một con số) – có cần tách cơ bản / hiệu quả để chuyển sang HĐ nháp (3D)? | Coi là lương thỏa thuận; khi sinh HĐ nháp HR tự tách |
