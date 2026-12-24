# Khái quát chức năng – Đợt 3D: Phụ lục hợp đồng, lương áp dụng, tích hợp quyết định & tuyển dụng

| Thuộc tính | Giá trị |
|---|---|
| Module | M3 – Hợp đồng lao động |
| Mã tài liệu | AN-M3-3D-00 |
| Ngày phân tích | 2026-12-23 |
| Trạng thái | **Approved** 2026-12-23 – người dùng đồng ý toàn bộ đề xuất Q-3D-01…17; đã đồng bộ PRD v0.9 và 01–07 |
| Người lập | Claude Code (Opus 5.5) theo skill `business-analyze` |
| Phạm vi khảo sát | Working tree nhánh `develop` sau đợt 3C bản cơ bản (migration mới nhất `20261223070250_ThemMauVanBanVaInTrinhKy`) |
| Tài liệu liên quan | PRD v0.8 §3.6, §4.3, §4.8 · [01](../01-dac-ta-yeu-cau.md) FR-PL-01…08, FR-LG-01…02, FR-TH-01…03, FR-HD-15, BR-37, BR-43, BR-45 · [02](../02-thiet-ke-nghiep-vu.md) §7, §8, §11, §12 · [03](../03-thiet-ke-csdl.md) §3.2, §3.3, §5 · [04](../04-thiet-ke-api.md) §2, §4, §8, §9 · [05](../05-thiet-ke-giao-dien.md) · [06](../06-ke-hoach-trien-khai.md) B3D.1…F3D.2 · [07](../07-ke-hoach-kiem-thu.md) TC-PL, TC-LG, TC-TH |

Tài liệu chi tiết của đợt:

| Mã | Tài liệu | Nội dung |
|---|---|---|
| AN-M3-3D-01 | [phu-luc-hop-dong-api-analysis.md](phu-luc-hop-dong-api-analysis.md) | Lập / sửa / xóa / duyệt / in / ký / kích hoạt / hủy phụ lục |
| AN-M3-3D-02 | [luong-ap-dung-api-analysis.md](luong-ap-dung-api-analysis.md) | `vw_LuongApDung`, `luongApDungTheoNgay`, `luongApDungTheoKhoang`, tab "Lương & phụ lục" |
| AN-M3-3D-03 | [tich-hop-quyet-dinh-tuyen-dung-api-analysis.md](tich-hop-quyet-dinh-tuyen-dung-api-analysis.md) | QĐ `ThayDoiLuong` / bổ nhiệm / miễn nhiệm / điều chuyển → phụ lục; QĐ thôi việc → chấm dứt HĐ; chấm dứt HĐ trực tiếp; tiếp nhận → HĐ nháp; hủy tiếp nhận |

## 1. Mục tiêu

Hoàn thiện **dòng thời gian lương** của nhân viên: mọi thay đổi lương / phụ cấp / chức danh trong thời hạn HĐ đi qua **phụ lục** (lập tay hoặc sinh từ QĐ), và cung cấp **lương áp dụng tại một ngày / trong một khoảng** làm nguồn duy nhất cho tính lương (M5). Đồng thời đóng hai điểm nối còn để `TODO(M3)` ở M2: QĐ thôi việc chấm dứt HĐ, tiếp nhận ứng viên sinh HĐ nháp.

## 2. Phạm vi

| Trong phạm vi 3D | Ngoài phạm vi / đợt khác |
|---|---|
| Phụ lục: lập (trang riêng), sửa nháp, xóa nháp, trình – duyệt – trả lại – thu hồi – hủy, in trình ký (mẫu loại `PhuLuc`), xác nhận đã ký (không scan – như 3C), kích hoạt (thủ công + job) | Bản scan phụ lục (tạm hoãn cùng scan HĐ – PRD v0.8) |
| `vw_LuongApDung` + `luongApDungTheoNgay` + `luongApDungTheoKhoang`; tab "Lương & phụ lục" trên chi tiết HĐ / hồ sơ NV | Tính lương (M5), hệ số hiệu quả tháng, đề xuất tăng lương (PRD §4.8 – chờ phân tích) |
| Mở QĐ `ThayDoiLuong`; nội dung phụ cấp cho QĐ (`QuyetDinhPhuCap` – bảng đã có, chưa dùng); QĐ `ThayDoiLuong` / `BoNhiem` / `MienNhiem` / `DieuChuyen` sinh phụ lục `ChoKy` | Biến động BHXH sinh từ phụ lục / chấm dứt (FR-PL-07, FR-BH-0x – đợt 3E, B3E.3); 3D chỉ để sẵn điểm gọi |
| QĐ thôi việc ⇒ chấm dứt HĐ hiệu lực, hủy HĐ / phụ lục chưa hiệu lực | Job hết hạn HĐ (3E, B3E.1), cảnh báo sắp hết hạn (3E) |
| Chấm dứt HĐ trực tiếp `chamDutHopDong` (FR-HD-15) – **chưa được giao task nào trong 06** ⇒ đề xuất đưa vào 3D (Q-3D-12) | Nhập HĐ / phụ lục đã ký trước go-live (hoãn) |
| Tiếp nhận ⇒ HĐ nháp (NK-05); hủy tiếp nhận chặn / hủy HĐ | Xem trước mẫu, tra cứu bản in (3C còn nợ) |

## 3. Tác nhân & quyền (*Đã xác minh* `DanhSachQuyen.cs`, `VaiTroMacDinh.cs`)

| Tác nhân | Quyền | Thao tác 3D |
|---|---|---|
| HR | `HOP_DONG.QUAN_LY`, `HOP_DONG.XEM_LUONG`, `QUYET_DINH.*` (M2) | Lập / sửa / trình / thu hồi / hủy / in / xác nhận ký / kích hoạt phụ lục; chấm dứt HĐ; lập QĐ thay đổi lương |
| GM | `HOP_DONG.DUYET` | Duyệt / trả lại phụ lục (hàng chờ Dashboard loại 12) |
| TBP | `HOP_DONG.XEM` (bộ phận) | Xem phụ lục **không có lương** (BR-44) |
| Nhân viên | (chính mình) | Xem phụ lục & lương áp dụng của chính mình qua "HĐ của tôi" |
| Hệ thống | job `HopDongHangNgayJob` (00:30) và job áp dụng QĐ M2 | Kích hoạt phụ lục `DaKy` tới ngày; áp dụng QĐ ⇒ sinh phụ lục / chấm dứt HĐ |

## 4. Luồng nghiệp vụ

```mermaid
flowchart LR
    subgraph Thủ công
      HR([HR lập phụ lục]) --> PLN[Phụ lục Nhap]
      PLN -->|trình| GM{GM duyệt}
      GM -->|duyệt| PLK[Phụ lục ChoKy]
      GM -->|trả lại| PLN
    end
    subgraph Từ quyết định M2
      QD[QĐ ThayDoiLuong / BoNhiem /<br/>MienNhiem / DieuChuyen] -->|thời điểm: Q-3D-01| PLK
    end
    PLK -->|in trình ký mẫu PhuLuc| IN[Bản in]
    IN -->|xác nhận đã ký| KY{Ngày hiệu lực ≤ hôm nay?}
    KY -- có --> HL[Phụ lục HieuLuc]
    KY -- chưa --> DK[Phụ lục DaKy] -->|job 00:30| HL
    HL --> PC[HopDongPhuCap dòng mới<br/>gắn PhuLucHopDongId]
    HL --> NV[Cập nhật chức danh NV<br/>nếu chưa do QĐ cập nhật]
    HL --> V[(vw_LuongApDung)]
    V --> LA[luongApDungTheoNgay / Khoang → M5]
    QDT[QĐ thôi việc áp dụng] --> CD[HĐ HieuLuc → ChamDut<br/>HĐ / phụ lục chưa hiệu lực → DaHuy]
    TN[Tiếp nhận ứng viên] --> HDN[HĐ Nhap NguonTao = TuyenDung]
```

## 5. Chức năng → yêu cầu → API → màn hình

| Chức năng | FR / BR | API (*Planned*) | Màn hình (05) |
|---|---|---|---|
| Lập / sửa / xóa phụ lục | FR-PL-01, 02, 06, BR-37 | `taoPhuLucHopDong`, `capNhatPhuLucHopDong`, `xoaPhuLucHopDong` | `FormPhuLucView` – `/nhan-su/hop-dong/:id/phu-luc/tao`, `/phu-luc/:plId/sua` |
| Quy trình phụ lục | FR-PL-03 | `trinhDuyetPhuLuc`, `duyetPhuLuc`, `traLaiPhuLuc`, `thuHoiPhuLuc`, `huyPhuLuc`; `hangChoDuyet` loại 12 | `ChiTietPhuLucView` + thanh hành động (dùng lại `ThanhHanhDongHopDong`) |
| In / ký / kích hoạt phụ lục | FR-PL-03, 05 | `thongTinIn(phuLucId)`, `inTrinhKyPhuLuc`, `xacNhanDaKyPhuLuc`, `kichHoatPhuLuc`; job | Trang in dùng lại `InHopDongView`; dialog ký / kích hoạt dùng lại 3C |
| Xem phụ lục | FR-HD-18, BR-44 | `chiTietPhuLuc`, `HopDong.phuLuc` | Tab "Lương & phụ lục" |
| Lương áp dụng | FR-LG-01, 02, BR-45 | `luongApDungTheoNgay`, `luongApDungTheoKhoang` | `DongThoiGianLuong` trên tab "Lương & phụ lục" |
| QĐ → phụ lục | FR-TH-01, FR-PL-04, 08 | Mở rộng `taoQuyetDinh` / `capNhatQuyetDinh` (nội dung lương + phụ cấp), `apDungQuyetDinh` | Form QĐ M2 (F3D.2) |
| QĐ thôi việc → chấm dứt | FR-TH-03, BR-43 | `apDungQuyetDinh` (không đổi hợp đồng API) | – |
| Chấm dứt HĐ trực tiếp | FR-HD-15 | `chamDutHopDong` | `ChamDutHopDongView` (05 §… – chưa có task) |
| Tiếp nhận → HĐ nháp; hủy tiếp nhận | FR-TH-02 | `tiepNhanUngVien`, `huyTiepNhan` (đã có – M2) | Kết quả tiếp nhận hiện liên kết HĐ nháp |

## 6. Phụ thuộc & hiện trạng (*Đã xác minh*)

| Thành phần | Hiện trạng | Bằng chứng |
|---|---|---|
| Entity `PhuLucHopDong` | Có từ M1: `HopDongId`, `SoPhuLuc` (unique), `NgayKy`, `NgayHieuLuc`, `LuongCoBanMoi`, `LuongDongBaoHiemMoi`, `ChucDanhMoiId`, `QuyetDinhId`, `NoiDung`. **Thiếu** trạng thái, nguồn, lương hiệu quả, các cột quy trình / in / ký | `Domain/Entities/HopDong/PhuLucHopDong.cs`; `HopDongConfiguration.cs` (`CK_PhuLucHopDong_Luong`) |
| Dữ liệu dev | 0 phụ lục, 1 HĐ (không hiệu lực), 0 `QuyetDinhPhuCap`, 0 QĐ thay đổi lương ⇒ migration không có dữ liệu cũ cần chuyển | Truy vấn `HotelHR_Dev` 2026-12-23 |
| `HopDongPhuCap` | Đã có `PhuLucHopDongId`, `NgayHieuLuc`, `SoTien` **hoặc** `TyLe` (3B+) | `HopDongPhuCap.cs` |
| `LichSuXuLyHopDong`, `LichSuInVanBan` | Đã có cột `PhuLucHopDongId` + CK "đúng một trong HĐ / phụ lục" | `HopDongConfiguration.cs` dòng 85; `MauVanBan.cs` dòng 47–51 |
| `LoaiVanBan.PhuLuc = 2` | Có enum; **chưa** có nhóm trường trộn `PL.*` trong `DanhMucTruongTron`; mẫu khởi đầu chỉ cho HĐ | `DanhMucTruongTron.cs` (nhóm DonVi, NguoiKy, NLD, HD, HeThong) |
| Tham số `HD_DINH_DANG_SO_PHU_LUC` | `{SoHD}/PL-{00}` | `ThamSoMacDinh.cs` dòng 25 |
| QĐ `ThayDoiLuong` | **Bị chặn khi lập** (`LOAI_CHUA_HO_TRO` – "sẽ hỗ trợ cùng M3"); `ApDungTheoLoai` cũng rơi vào `default` ⇒ lỗi; FE `LOAI_CHUA_HO_TRO = ['THAY_DOI_LUONG']` | `KiemTraQuyetDinh.GanAsync` dòng 25; `ApDungTheoLoai.cs`; `frontend/src/composables/useQuyetDinh.ts` dòng 39 |
| `QuyetDinhPhuCap` | Bảng có (`QuyetDinhId`, `LoaiPhuCapId`, `SoTienMoi`) nhưng **không service / API nào dùng**; không có `TyLe` | `QuyetDinhPhuCap.cs`; grep `Services/QuyetDinh` |
| QĐ thôi việc | Cập nhật NV, đóng nhiệm kỳ, vô hiệu tài khoản; `TODO(M3): chấm dứt hợp đồng` | `ApDungTheoLoai.ThoiViecAsync` dòng 159 |
| Tiếp nhận | `TODO(M3): sinh HĐ thử việc / chính thức nháp` | `TiepNhanService.cs` dòng 113 |
| Máy trạng thái QĐ | `DaApDung` là trạng thái cuối – **không hủy được QĐ đã áp dụng** | `MayTrangThaiQuyetDinh.cs` dòng 15–17 |
| Kích hoạt HĐ (3C) | `KichHoatHopDong` cập nhật chức danh / bộ phận NV + lịch sử công tác, giao dịch đầy đủ | `KichHoatHopDong.cs` |
| `chamDutHopDong`, job hết hạn | **Chưa có** | grep `GraphQL/`, `HopDongHangNgayJob.cs` |
| Dashboard hàng chờ | `LoaiYeuCauDuyet.HopDong = 11`; chưa có 12 | `DashboardModels.cs` dòng 76 |

## 7. Thay đổi CSDL dự kiến (migration `MoRongPhuLucHopDong` – chỉ thêm)

| Đối tượng | Thay đổi | Nguồn |
|---|---|---|
| `PhuLucHopDong` | Thêm `TrangThai` int default 1, `NguonTao` int, `LuongHieuQuaMoi` decimal(18,2) null, `NguoiDuyetId`, `NgayDuyet`, `LyDoTraLai`, `LyDoHuy`, `NguoiKyDaiDienId`, `LichSuInDaKyId`, `NgayXacNhanKy`, `SoThuTu` int; mở rộng `CK_PhuLucHopDong_Luong` cho `LuongHieuQuaMoi ≥ 0` | 03 §3.2 (bỏ `BanScanTaiLieuId` – scan hoãn) |
| Chỉ mục | Unique lọc `(HopDongId, NgayHieuLuc) WHERE TrangThai <> 8 AND DaXoa = 0`; unique `(HopDongId, SoThuTu)` | 03 §3.2, FR-PL-06 |
| `PhuLucPhuCapDeXuat` **(mới)** | `PhuLucHopDongId`, `LoaiPhuCapId`, `SoTienMoi`, *đề xuất thêm* `TyLeMoi` (Q-3D-03); unique `(PhuLucHopDongId, LoaiPhuCapId)` | 03 §3.3 |
| `QuyetDinhPhuCap` | *Đề xuất* thêm `TyLeMoi` decimal null, `SoTienMoi` → null được (Q-3D-03) | Suy luận từ 3B+ (`HopDongPhuCap.TyLe`) |
| `vw_LuongApDung` **(mới)** | View đoạn lương (03 §5) – SQL Server qua `DinhNghiaView`; SQLite test dùng định nghĩa tương đương | 03 §5 |
| Seed | `LoaiYeuCauDuyet` 12 không cần DB (enum code) | – |

Không xóa / đổi kiểu cột hiện có ⇒ an toàn áp thẳng DB dev (đã được phép).

## 8. Tiêu chí nghiệm thu (tóm tắt)

1. Lập phụ lục cho HĐ `HieuLuc`: số `HD-2026-00012/PL-01`, ngày hiệu lực ngoài thời hạn HĐ bị chặn (E6019), trùng ngày bị chặn (E6020), không thay đổi gì bị chặn (E6021).
2. Phụ lục đi đủ vòng: nháp → GM duyệt → in mẫu phụ lục → xác nhận ký → hiệu lực (ngay hoặc job); hủy HĐ cha / chấm dứt ⇒ phụ lục chưa hiệu lực `DaHuy`.
3. `luongApDungTheoNgay` coalesce **từng trường** (TC-LG-01, 07); `luongApDungTheoKhoang` tháng 07 với phụ lục 16/07 trả 2 đoạn (TC-LG-04); người không có `HOP_DONG.XEM_LUONG` gọi cho người khác ⇒ lỗi quyền (TC-LG-06).
4. QĐ thay đổi lương lập được, áp dụng sinh phụ lục `ChoKy` `NguonTao = QuyetDinh`, bỏ duyệt (TC-PL-03); NV chưa có HĐ hiệu lực ⇒ E6017 (TC-TH-01).
5. QĐ thôi việc áp dụng ⇒ HĐ `ChamDut` đúng ngày (Q-3D-10), HĐ / phụ lục chưa hiệu lực `DaHuy` (TC-TH-04, trừ biến động `Giam` – 3E).
6. Tiếp nhận sinh đúng 1 HĐ `Nhap` (thử việc / XĐTH), hủy tiếp nhận hủy HĐ nháp hoặc bị chặn E6018 khi HĐ đã ký (TC-TH-02, 03).
7. i18n vi/en/fr cho mọi nhãn & mã mới; BE build + test xanh; FE type-check, test, build xanh.

## 9. Rủi ro

| Rủi ro | Mức | Giảm thiểu |
|---|---|---|
| Phụ lục sinh lúc QĐ **áp dụng** luôn có ngày hiệu lực đã qua ⇒ lương áp dụng thay đổi hồi tố khi phụ lục được ký muộn | High | Chốt Q-3D-01 (đề xuất sinh khi QĐ **ký**) |
| Hai nguồn đổi chức danh (QĐ điều chuyển và phụ lục tay) lệch nhau | Medium | Q-3D-07: phụ lục tay không đổi chức danh |
| Thứ tự job ở 02 §9 (phụ lục trước HĐ) làm phụ lục của HĐ cùng ngày hiệu lực không kích hoạt được (HĐ cha chưa `HieuLuc`) | Medium | Đổi thứ tự: HĐ trước, phụ lục sau (đề xuất sửa 02 §9) |
| `vw_LuongApDung` dùng `OUTER APPLY` – khác SQLite test | Medium | Định nghĩa SQLite tương đương + test chung qua service |
| Phụ cấp tính theo % (3B+) chưa có chỗ trong `PhuLucPhuCapDeXuat` / `QuyetDinhPhuCap` | Medium | Q-3D-03 |
| Gợi ý tái ký (`goiYHopDong`) đang chép lương / phụ cấp từ HĐ gốc – sau 3D phải lấy lương **đang áp dụng** (FR-HD-13) | Low | Đổi nguồn sang `LuongApDungService` trong B3D.2 |
| BHXH (FR-PL-07, `Giam`) dời sang 3E ⇒ giữa 3D và 3E phụ lục / chấm dứt chưa sinh biến động | Low | Ghi NK, test 3E bổ sung |

## 10. Câu hỏi cần chốt (tổng hợp)

| ID | Câu hỏi | Mức | Đề xuất |
|---|---|---|---|
| Q-3D-01 | Phụ lục từ QĐ sinh **lúc nào**? Tài liệu: khi QĐ **áp dụng** (= ngày hiệu lực QĐ đã tới) ⇒ phụ lục `ChoKy` luôn ký trễ, lương mới chỉ vào lương áp dụng sau khi ký (hồi tố). Và quy tắc "hủy QĐ ⇒ hủy phụ lục" (02 §7) **không xảy ra được** vì QĐ `DaApDung` không hủy được | High | Sinh phụ lục `ChoKy` khi QĐ chuyển **`DaKy`** (ngày hiệu lực = ngày hiệu lực QĐ, tương lai được); QĐ `DaKy` bị hủy ⇒ phụ lục chưa hiệu lực `DaHuy`; khi QĐ áp dụng **không** sinh thêm. Phần cập nhật NV / nhiệm kỳ vẫn chạy lúc áp dụng như M2 |
| Q-3D-02 | Phụ lục (tay hoặc từ QĐ) có ngày hiệu lực **trong quá khứ** được không? | Medium | Cho phép (ký bù) nhưng cảnh báo W (dùng lại W6010 khi ký sau ngày hiệu lực); M5 tự truy lĩnh |
| Q-3D-03 | Phụ cấp tính **theo %** trong phụ lục / QĐ: thêm `TyLeMoi` vào `PhuLucPhuCapDeXuat` và `QuyetDinhPhuCap`? | Medium | Có – dùng lại `PhuCapInput` (đúng một trong `soTien` / `tyLe` theo loại); "bỏ phụ cấp" = `soTien = 0` hoặc `tyLe = 0` |
| Q-3D-04 | Có lập phụ lục cho **HĐ thử việc** không (đổi lương thử việc / lương chính thức dự kiến)? | Medium | Không – HĐ thử việc chỉ đổi bằng thu hồi (nếu chưa ký) hoặc HĐ mới; lỗi mới `PHU_LUC_KHONG_AP_DUNG_THU_VIEC` (cần cấp mã E) |
| Q-3D-05 | Phụ lục cho HĐ `DaKy` (chưa hiệu lực) có cho phép không (FR-PL-01 ghi "hoặc DaKy")? | Low | Cho phép, ngày hiệu lực phụ lục > ngày hiệu lực HĐ; kích hoạt phụ lục chờ HĐ `HieuLuc` |
| Q-3D-06 | Nhiều phụ lục **đang xử lý** (`Nhap…DaKy`) song song trên cùng HĐ? | Low | Cho phép, khác ngày hiệu lực (unique); cột "đang áp dụng" trên form lấy lương áp dụng **tại ngày hiệu lực phụ lục** tính cả phụ lục `DaKy` trước đó |
| Q-3D-07 | Phụ lục **lập tay** có được đổi **chức danh** không (hay đổi chức danh bắt buộc qua QĐ điều chuyển M2)? | High | Không – chức danh chỉ đổi qua QĐ (một nguồn lịch sử công tác); phụ lục tay chỉ đổi lương, phụ cấp, nội dung. Phụ lục từ QĐ mang `ChucDanhMoiId` để in, **không** cập nhật NV lần 2 (FR-PL-08) |
| Q-3D-08 | Bộ phận trên HĐ (`HopDong.BoPhanId`) khi QĐ điều chuyển đổi bộ phận: phụ lục có cần `BoPhanMoiId`? | Low | Không thêm; bộ phận hiện tại đọc từ NV / lịch sử công tác; phụ lục ghi trong `NoiDung` |
| Q-3D-09 | Tiếp nhận → HĐ nháp: ánh xạ lương đề nghị (lương thỏa thuận) sang HĐ thử việc mới (CB / HQ chính thức + tỷ lệ %) và lương đóng BH | Medium | Xem AN-M3-3D-03 §3: CB chính thức = `LuongChinhThuc`, HQ = 0, tỷ lệ = `LuongThuViec / LuongChinhThuc` (làm tròn 2 số, kẹp [sàn tham số, 100]), lương BH = max(CB chính thức, lương tối thiểu vùng); không thử việc ⇒ XĐTH 12 tháng |
| Q-3D-10 | QĐ thôi việc: `NgayChamDut` HĐ = **ngày hiệu lực QĐ** (ngày nghỉ việc ghi hồ sơ NV) hay ngày liền trước? Ảnh hưởng lương áp dụng ngày cuối | High | Cần HR xác nhận ý nghĩa "ngày nghỉ việc" trong M2 (ngày làm việc cuối cùng hay ngày đầu tiên không còn làm) |
| Q-3D-11 | QĐ thôi việc gặp HĐ `DaKy` / phụ lục `DaKy` (đã ký, chưa hiệu lực): hủy (`DaHuy`) theo FR-TH-03? Vì đã ký giấy | Medium | Hủy với lý do hệ thống "Thôi việc theo QĐ {số}" – vẫn lưu bản in |
| Q-3D-12 | `chamDutHopDong` (FR-HD-15, `ChamDutHopDongView`) chưa có task trong 06 – đưa vào 3D? | Medium | Có – gộp vào B3D.3 (dùng chung `ChamDutHopDong` với QĐ thôi việc) + F3D.1 |
| Q-3D-13 | Mẫu phụ lục: danh mục trường trộn `PL.*` (số, ngày, lương cũ → mới, phụ cấp thay đổi, chức danh mới, nội dung) và mẫu khởi đầu phụ lục làm trong 3D? | Medium | Có – danh sách trường đề xuất ở AN-M3-3D-01 §6 |
| Q-3D-14 | QĐ bổ nhiệm / miễn nhiệm: form QĐ có nhập **phụ cấp** (thêm phụ cấp chức vụ / cắt về 0) không? Hệ thống tự gợi ý phụ cấp theo chức vụ? | Medium | Có ô phụ cấp trên form QĐ (bổ nhiệm, miễn nhiệm, điều chuyển, thay đổi lương); **không** tự gợi ý (chưa có liên kết chức vụ ↔ loại phụ cấp) |
| Q-3D-15 | `vw_LuongApDung`: quy ước view dự án là cú pháp chung SQL Server + SQLite (không `TOP`) – 03 §5 dùng `OUTER APPLY TOP 1`; "− 1 ngày" khác cú pháp giữa hai CSDL | Medium | View chung dùng truy vấn con theo `MAX(NgayHieuLuc)`, trả `TuNgayKeTiep` (exclusive); service tính `DenNgay` |
| Q-3D-16 | `luongApDungTheoKhoang` gộp các đoạn liền kề có mức giống hệt? | Low | Gộp |
| Q-3D-17 | Lương / phụ cấp trên QĐ thay đổi lương hiển thị cho ai (type `QuyetDinh` chưa có cơ chế ẩn lương) | High | Ẩn khi không có `HOP_DONG.XEM_LUONG` (thêm `anLuong` như HĐ) |

Sau khi chốt: cập nhật PRD / 01–07 và lập task chi tiết B3D.1…F3D.2 (+ chấm dứt HĐ nếu Q-3D-12 đồng ý).
