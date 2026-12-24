# Phân tích API – Quy trình duyệt hợp đồng (Đợt 3B)

## 1. Thông tin tài liệu

| Thuộc tính | Giá trị |
|---|---|
| Module / chức năng | M3 – Trình duyệt, duyệt, trả lại, thu hồi, hủy HĐ; lịch sử xử lý; hàng chờ GM |
| Mã tài liệu | M3-3B-API-DUYET |
| Phiên bản / ngày | v0.1 – 2026-12-23 |
| Trạng thái | **Approved** 2026-12-23 |
| Người lập | Claude Code |
| Task | B3B.2, F3B.3 (thanh hành động, dialog) · FR-HD-06…09 · BR-38, BR-42 |

## 2. Tổng quan

- **Mục đích:** đưa HĐ nháp qua GM duyệt trước khi in ký (D2), cho phép quay lại nháp có kiểm soát và hủy có lý do.
- **Người dùng:** HR (trình, thu hồi, hủy – `HOP_DONG.QUAN_LY`), GM (duyệt, trả lại – `HOP_DONG.DUYET`).
- **Nguyên tắc chung cho mọi lệnh:** nhận `id` + `rowVersion` (khóa lạc quan, `DongThoi`); chuyển trạng thái qua `MayTrangThaiHopDong.May` (*Đã xác minh*), sai ⇒ `CHUYEN_TRANG_THAI_KHONG_HOP_LE`; ghi một dòng `LichSuXuLyHopDong`; một `SaveChanges`.
- **Ngoài phạm vi 3B:** vô hiệu `LichSuInVanBan` khi thu hồi / hủy (bảng tạo ở 3C – Q7); thông báo email / push (không có trong 01).

## 3. Quy trình

```mermaid
stateDiagram-v2
    [*] --> NHAP: taoHopDongLaoDong
    NHAP --> CHO_DUYET: trinhDuyetHopDong (HR, kiểm lại BR)
    CHO_DUYET --> NHAP: traLaiHopDong (GM, lý do bắt buộc)
    CHO_DUYET --> CHO_KY: duyetHopDong (GM)
    CHO_KY --> NHAP: thuHoiHopDong (HR, lý do bắt buộc)
    NHAP --> DA_HUY: huyHopDong
    CHO_DUYET --> DA_HUY: huyHopDong
    CHO_KY --> DA_HUY: huyHopDong
    CHO_KY --> DA_KY: (3C) xác nhận đã ký
```

`huyHopDong` từ `DA_KY` có trong máy trạng thái (*Đã xác minh*) nhưng chỉ xảy ra sau 3C.

## 4. Danh sách API

| Mã | API (dự kiến) | Loại | Mục đích | Quyền | Trạng thái |
|---|---|---|---|---|---|
| API-HD-101 | `trinhDuyetHopDong` | Mutation | `NHAP → CHO_DUYET` | `HOP_DONG.QUAN_LY` | **Planned** |
| API-HD-102 | `duyetHopDong` | Mutation | `CHO_DUYET → CHO_KY` | `HOP_DONG.DUYET` | **Planned** |
| API-HD-103 | `traLaiHopDong` | Mutation | `CHO_DUYET → NHAP` | `HOP_DONG.DUYET` | **Planned** |
| API-HD-104 | `thuHoiHopDong` | Mutation | `CHO_KY → NHAP` | `HOP_DONG.QUAN_LY` | **Planned** |
| API-HD-105 | `huyHopDong` | Mutation | `NHAP/CHO_DUYET/CHO_KY/DA_KY → DA_HUY` | `HOP_DONG.QUAN_LY` | **Planned** |
| API-HD-106 | `hangChoDuyet` (mở rộng) | Query (đã có) | Thêm loại 11 `HOP_DONG` | Hiện có (Dashboard) | **Existing** – cần sửa |

Source dự kiến: `Api/GraphQL/Mutations/HopDongMutations.cs` (hoặc tách `QuyTrinhHopDongMutations.cs` nếu > 300 dòng) → `Application/Services/HopDongLaoDong/QuyTrinhHopDongService.cs` + `LichSuHopDong.cs` (khuôn `TuyenDung/LichSuTuyenDung.cs`, *Đã xác minh*).

## 5. Chi tiết

### Khung chung (áp dụng API-HD-101…105)

**Đầu vào**

| Field | .NET | GraphQL | Nullable | Required | Validation |
|---|---|---|---:|---:|---|
| `id` | `int` | `Int!` | Không | Có | Tồn tại (E0012), NV trong phạm vi |
| `rowVersion` | `string` | `String!` | Không | Có | base64, khớp (`DU_LIEU_DA_THAY_DOI`) |
| `yKien` (trình, duyệt) | `string?` | `String` | Có | Không | ≤ 1000 |
| `lyDo` (trả lại, thu hồi, hủy) | `string` | `String!` theo 04 | Không | Có | Không rỗng sau trim (`THIEU_LY_DO` E6011), ≤ 1000 |

> Nếu `lyDo` khai báo `String!` thì thiếu trường là lỗi GraphQL validation, không ra `THIEU_LY_DO`; chuỗi rỗng / khoảng trắng mới ra E6011. Đề xuất khai báo `String` (nullable) để luôn trả mã nghiệp vụ thống nhất (V-DUYET-01).

**Đầu ra:** `ketQua: HopDong` (trạng thái mới, `rowVersion` mới, `hanhDongDuocPhep` tính lại) – *Suy luận* theo khuôn M2 (`QuyetDinhMutations`).

**Flow chung**
1. `[Authorize(Policy = …)]` theo bảng §4.
2. Service tải HĐ (tracking), `DamBaoTrongPhamViAsync(hd.NhanVienId, quyền)`.
3. `db.KiemTra(hd, rowVersion)`.
4. `MayTrangThaiHopDong.May` chuyển trạng thái theo hành động.
5. Kiểm tra riêng của từng lệnh (bên dưới).
6. Cập nhật cột, `LichSuHopDong.Ghi(hd, hanhDong, truoc, yKien/lyDo)`.
7. `LuuCoKiemTraAsync` (bắt xung đột đồng thời) ⇒ trả HĐ.

### API-HD-101 — `trinhDuyetHopDong(id, rowVersion, yKien?)`
- Chạy lại **toàn bộ** BR như lúc tạo (FR-HD-06) – vì tham số / LTTV / HĐ khác có thể đã đổi. Lỗi BR trả mã như API-HD-002.
- Xóa `LyDoTraLai` (02 §2). Lịch sử `TrinhDuyet`.
- Sau khi trình, GM thấy trong `hangChoDuyet` (API-HD-106).
- FE: nút "Trình duyệt" (dialog Q6001) hoặc "Lưu & trình" trên form; toast N6002.

### API-HD-102 — `duyetHopDong(id, rowVersion, yKien?)`
- Ghi `NguoiDuyetId = user.Id`, `NgayDuyet = UTC now` (`datetime2`, GraphQL `DateTime` ISO UTC – hiển thị `dinhDangNgayGio`).
- **Không** kiểm lại BR (nội dung đã kiểm khi trình, sau đó bất biến – BR-38). *Suy luận*: nếu LTTV mới có hiệu lực giữa trình và duyệt thì vẫn duyệt được – V-DUYET-02.
- Người duyệt có được là người lập không? Không có quy định (V-DUYET-03).
- FE: dialog Q6002, toast N6003. Lịch sử `Duyet`.

### API-HD-103 — `traLaiHopDong(id, rowVersion, lyDo)`
- Bắt buộc lý do ⇒ lưu `LyDoTraLai`; về `NHAP` để HR sửa. Lịch sử `TraLai` + ý kiến. Toast N6004. Badge nháp hiển thị icon ↩ khi `lyDoTraLai != null` (05 §4).

### API-HD-104 — `thuHoiHopDong(id, rowVersion, lyDo)`
- Chỉ `CHO_KY` (chưa xác nhận ký). Về `NHAP`; xóa `NguoiDuyetId`/`NgayDuyet`? – 02 không nói (V-DUYET-04; đề xuất **giữ** trong lịch sử, xóa trên HĐ để lần duyệt sau ghi lại).
- 3C bổ sung: mọi `LichSuInVanBan.ConHieuLuc = false` (FR-HD-08, TC-HD-11). 3B: chỉ đổi trạng thái (Q7).
- Dialog Q6003, toast N6005.

### API-HD-105 — `huyHopDong(id, rowVersion, lyDo)`
- Từ `NHAP`, `CHO_DUYET`, `CHO_KY`, `DA_KY`; từ `HIEU_LUC`/`HET_HAN`/`CHAM_DUT` ⇒ `CHUYEN_TRANG_THAI_KHONG_HOP_LE` (FR-HD-09, BR-42, TC-HD-12).
- Lưu `LyDoHuy`; không xóa dữ liệu; số HĐ không tái sử dụng. Dialog Q6005 (tone danger), toast N6006.

### API-HD-106 — `hangChoDuyet` (mở rộng)
- *Đã xác minh:* `LoaiYeuCauDuyet` có 1–10; `DashboardService` dựng mục theo loại (vd `QuyetDinhChoKy` dòng ~156).
- Thêm `HopDong = 11`: người có `HOP_DONG.DUYET` thấy HĐ `CHO_DUYET` – `TieuDe` = số HĐ + tên NV, `NguoiGui` = người trình (lấy từ lịch sử `TrinhDuyet`), `NgayGui` = thời điểm trình, `HanDuyet` = null.
- Enum GraphQL `LoaiYeuCauDuyet` thêm `HOP_DONG` ⇒ FE `KhoiHangChoDuyet` thêm nhãn i18n + điều hướng `nhan-su/hop-dong/:id`. Loại 12 (phụ lục) để 3D.

## 6. Ma trận quyền

| Vai trò | Trình | Duyệt / trả lại | Thu hồi | Hủy | Bằng chứng |
|---|---|---|---|---|---|
| HR | ✔ | ✖ | ✔ | ✔ | `HOP_DONG.QUAN_LY` 2T |
| GM | ✖ | ✔ | ✖ | ✖ | `HOP_DONG.DUYET` 5T (seed 3A) |
| Khác | ✖ | ✖ | ✖ | ✖ | – |

`hanhDongDuocPhep` = giao giữa hành động hợp lệ của máy trạng thái và quyền người gọi (02 §2) – TC-HD-21: GM với `CHO_DUYET` ⇒ `[DUYET, TRA_LAI]`.

## 7. Ma trận trạng thái (3B)

| Hiện tại | Hành động | Tiếp theo | Vai trò | Điều kiện | API |
|---|---|---|---|---|---|
| NHAP | TrinhDuyet | CHO_DUYET | HR | BR-31…36 đạt | 101 |
| CHO_DUYET | Duyet | CHO_KY | GM | – | 102 |
| CHO_DUYET | TraLai | NHAP | GM | lý do | 103 |
| CHO_KY | ThuHoi | NHAP | HR | lý do; chưa xác nhận ký | 104 |
| NHAP, CHO_DUYET, CHO_KY, DA_KY | Huy | DA_HUY | HR | lý do | 105 |

## 8. Dữ liệu & tác động

- UPDATE `HopDong` (`TrangThai`, `LyDoTraLai`, `NguoiDuyetId`, `NgayDuyet`, `LyDoHuy`, `RowVersion`); INSERT `LichSuXuLyHopDong`.
- Bảng mới `LichSuXuLyHopDong`: `HopDongId` (FK, null khi là phụ lục ở 3D), `PhuLucHopDongId` (null), `HanhDong` int, `TuTrangThai` int null, `DenTrangThai` int, `YKien` ≤ 1000, `NguoiThucHienId`, `ThoiDiem` UTC. Chỉ thêm, không sửa / xóa.
- Đồng thời: hai người thao tác cùng HĐ ⇒ người sau nhận `DU_LIEU_DA_THAY_DOI` (rowVersion).
- Không tác động hồ sơ NV, BHXH ở 3B.

## 9. Lỗi & thông báo

| Trường hợp | Mã BE | Mã FE | FE xử lý |
|---|---|---|---|
| Không tìm thấy / đã xóa | `KHONG_TIM_THAY` | E0012 | InfoBar, quay lại danh sách |
| Thiếu quyền chức năng | lỗi auth HotChocolate | (chung) | Ẩn nút theo `hanhDongDuocPhep` |
| Ngoài phạm vi | `KHONG_DU_QUYEN` | (đã ánh xạ) | Toast lỗi |
| Sai trạng thái | `CHUYEN_TRANG_THAI_KHONG_HOP_LE` | (đã có M2) | Toast, refetch |
| Thiếu lý do | `THIEU_LY_DO` | E6011 | Lỗi dưới ô trong dialog |
| Dữ liệu đổi | `DU_LIEU_DA_THAY_DOI` | (đã có) | Toast + refetch |
| Vi phạm BR khi trình | E6003…E6008 | như tạo | Toast; mở trang sửa |

Dialog xác nhận dùng `WinDialog` (Q6001–Q6005), dialog có lý do dùng lại `DialogYKien` của M2 nếu phù hợp (05 §5).

## 10. Hợp đồng Frontend

- `composables/useQuyTrinhHopDong.ts`: 5 mutation, `moPayload`, refetch `ChiTietHopDong`, `DanhSachHopDong`, `DemHopDongTheoTrangThai`, `HangChoDuyet`.
- `ThanhHanhDongHopDong.vue` render theo `hanhDongDuocPhep` (không tự suy từ vai trò); `TienTrinhHopDong.vue` theo trạng thái + lịch sử.
- Trang chi tiết tab "Lịch sử" dùng `lichSuXuLy` (khuôn `TimelineXuLy` M2).

## 11. Test đề xuất

TC-HD-09, 10, 12, 21; trình khi BR không còn đạt (LTTV mới); duyệt bằng HR ⇒ lỗi auth; `rowVersion` cũ; hủy từ `HIEU_LUC` (dữ liệu mẫu) ⇒ lỗi trạng thái; `hangChoDuyet` của GM có HĐ, của HR không; lịch sử đủ dòng theo thứ tự.

## 12. Vấn đề & câu hỏi

> **Đã chốt 2026-12-23:** người dùng đồng ý mọi đề xuất trong bảng dưới; nội dung đã cập nhật vào PRD v0.7 và 01–07.

| ID | Vấn đề | Mức | Đề xuất |
|---|---|---|---|
| Q7 | Thu hồi / hủy chưa có bản in để vô hiệu ở 3B | Medium | Chỉ đổi trạng thái; bổ sung ở 3C; TC-HD-11 nghiệm thu ở 3C |
| V-DUYET-01 | `lyDo: String!` làm thiếu trường thành lỗi schema thay vì `THIEU_LY_DO` | Low | Khai báo `String`, kiểm ở service |
| V-DUYET-02 | Duyệt có kiểm lại BR không? | Medium | Không (BR-38); nếu cần, GM trả lại |
| V-DUYET-03 | GM có thể duyệt HĐ do chính mình lập? (GM không có `QUAN_LY` nên hiện không xảy ra) | Low | Không chặn |
| V-DUYET-04 | Thu hồi có xóa `NguoiDuyetId`/`NgayDuyet`? | Low | Xóa trên HĐ, giữ trong lịch sử |
| V-DUYET-05 | 04 §9 dùng `KHONG_CO_QUYEN`, code dùng `KHONG_DU_QUYEN` (TC-HD-10 ghi `KHONG_CO_QUYEN`) | Low | Theo code; thiếu policy thì là lỗi auth HotChocolate, không phải `loi.ma` |
| V-DUYET-06 | 05 §6 có Q6010 cho rời trang – đã quyết dùng Q5007 ở 3A | Info | Giữ |

## 13. Bằng chứng

| Kết luận | Nguồn | Trạng thái |
|---|---|---|
| Bảng chuyển trạng thái, `DuocSua`, `LaLuuTru` | `Domain/Common/MayTrangThaiHopDong.cs`, `Tests/Domain/MayTrangThaiHopDongTests.cs` | Đã xác minh |
| Mã `CHUYEN_TRANG_THAI_KHONG_HOP_LE` | `Application/Common/MayTrangThaiExtensions.cs` | Đã xác minh |
| Khuôn lịch sử + ý kiến bắt buộc | `Services/TuyenDung/LichSuTuyenDung.cs` (`THIEU_Y_KIEN` cho M2) | Đã xác minh |
| `LoaiYeuCauDuyet` 1–10 | `Services/Dashboard/DashboardModels.cs` | Đã xác minh |
| Quyền 49 `HOP_DONG.DUYET` – GM | `DanhSachQuyen.cs`, `VaiTroMacDinh.cs` | Đã xác minh |
| Mã E6010, E6011; Q6001–Q6005; N6002–N6006 | 04 §9, 05 §6 | Theo tài liệu |
