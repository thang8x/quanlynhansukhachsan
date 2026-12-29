# Phân tích API – Trình duyệt, duyệt, trả lại, khóa bảng lương & điều chỉnh sau khóa

| Thuộc tính | Giá trị |
|---|---|
| Module | M6 – Tính lương |
| Chức năng | Luồng phê duyệt bảng lương: Kế toán trình → GM duyệt / trả lại → Kế toán khóa; hàng chờ Dashboard; chặn mở khóa công M5 khi bảng đã trình; nguyên tắc điều chỉnh sau khóa |
| Mã tài liệu | M6-AN-04 |
| Phiên bản / ngày | v0.1 · 2026-12-27 |
| Trạng thái | **Đã duyệt** (2026-12-27) – mọi câu hỏi Q-AN / quyết định KT theo đề xuất BA |
| Thực hiện | Claude Code (skill `business-analyze`) |
| Liên quan | PRD §7.1 · [khai quát](khai-quat-chuc-nang-m6.md) §6.1, §10 · [M6-AN-03](tinh-luong-thang-api-analysis.md) · [M6-AN-02](bien-dong-luong-api-analysis.md) (truy thu / truy lĩnh) |
| Đợt dự kiến | **6C** |

> Các mutation duyệt / khóa là **Planned**. Hai API **đã có** bị ảnh hưởng: `tongQuanDashboard.hangChoDuyet` (Existing – bổ sung nguồn dữ liệu) và `moKhoaBangCong` (Existing – thêm điều kiện chặn).

## 1. Tổng quan

| Nội dung | Mô tả |
|---|---|
| Mục đích | Bảng lương chỉ được chi trả sau khi GM duyệt; sau khi khóa thì **bất biến**; sai sót sửa ở kỳ sau |
| Người dùng | Kế toán (trình, khóa), GM (duyệt, trả lại) |
| Điều kiện | Bảng `Nhap`, không còn cảnh báo `CHAN`, không `CanTinhLai` |
| Kết quả cuối | `BangLuong = DaKhoa`, `KyLuong = DaKhoa`; mở phiếu lương cho NV (M6-AN-05), file chi trả (M6-AN-06), dữ liệu cho M7 |

### 1.1 Hiện trạng đã xác minh

| # | Kết luận | Nguồn | Trạng thái |
|---|---|---|---|
| H1 | Enum `TrangThaiBangLuong`: Nhap=1, ChoGMDuyet=2, DaDuyet=3, DaKhoa=4; `TrangThaiKyLuong` có `DaKhoa=3` | `Domain/Enums` | Đã xác minh |
| H2 | `BangLuong` có `NguoiDuyetId`, `ThoiDiemDuyet`, `ThoiDiemKhoa`; **không** có người trình, thời điểm trình, lý do trả lại, người khóa | `BangLuong.cs` | Đã xác minh |
| H3 | Quyền `BANG_LUONG.DUYET` (GM), `BANG_LUONG.KHOA` (Kế toán) đã có | `DanhSachQuyen.cs`, `VaiTroMacDinh.cs` | Đã xác minh |
| H4 | Dashboard đã khai báo `LoaiYeuCauDuyet.BangLuong = 6` (schema `BANG_LUONG`) và đưa `BANG_LUONG.DUYET` vào danh sách quyền xem hàng chờ, nhưng **chưa có nguồn đếm** bảng lương (chỉ có `donNghi`, `bangCong`, quyết định, tuyển dụng, HĐ) | `DashboardModels.cs:74`; `DashboardService.cs:27-31, 118-200` | Đã xác minh |
| H5 | Khuôn nguồn hàng chờ: lớp riêng (`HangChoBangCong`) có `CoQuyen` + `LayAsync(soMuc)` trả `(soLuong, MucChoDuyet[])` | `Dashboard/HangChoBangCong.cs`; `DashboardService.cs:152-157` | Đã xác minh |
| H6 | `MucChoDuyet.trangThai` là `String!` tiếng Việt cố định (VD "Chờ ký") | `DashboardService.cs:170`; `schema.graphql:3307-3315` | Đã xác minh – sai lệch nhỏ với quy tắc i18n (có từ trước) |
| H7 | `moKhoaBangCong` (`BANG_CONG.MO_KHOA`) chỉ kiểm `KyLuong = DaChotCong` rồi đưa về `Mo`; không đọc `BangLuong` | `ChotKyService.cs:96-117`; `schema.graphql:714` | Đã xác minh |
| H8 | M4 đã chặn mở lại chốt tồn phép khi kỳ lương nhận quy đổi `DaKhoa` (`KY_LUONG_QUY_DOI_DA_KHOA`) – khóa lương có tác động sang M4 | `KyPhepNamService.cs:163-164` | Đã xác minh |

## 2. Máy trạng thái

```mermaid
stateDiagram-v2
    [*] --> Nhap: tinhLuongThang
    Nhap --> Nhap: tinhLuongThang (tính lại)
    Nhap --> ChoGMDuyet: trinhDuyetBangLuong (KT)
    ChoGMDuyet --> Nhap: traLaiBangLuong (GM, lý do)
    ChoGMDuyet --> DaDuyet: duyetBangLuong (GM)
    DaDuyet --> Nhap: huyDuyetBangLuong? (Q-AN04-02)
    DaDuyet --> DaKhoa: khoaBangLuong (KT)
    DaKhoa --> [*]
```

| Từ | Thao tác | Đến | Vai trò | Điều kiện | API |
|---|---|---|---|---|---|
| Nhap | Trình | ChoGMDuyet | Kế toán | Không cảnh báo `CHAN`, `CanTinhLai = false`, có ≥ 1 dòng | DK-01 |
| ChoGMDuyet | Duyệt | DaDuyet | GM | — | DK-02 |
| ChoGMDuyet | Trả lại | Nhap | GM | Lý do bắt buộc | DK-03 |
| DaDuyet | Khóa | DaKhoa (+ `KyLuong` DaKhoa) | Kế toán | — | DK-04 |
| DaKhoa | — | — | — | Bất biến (PRD §7.1); Q-M6-12 đề xuất không mở khóa | — |

Phân tách nhiệm vụ (đề xuất BR-DK-01): người trình **không** được tự duyệt – nếu một tài khoản có cả `TINH` và `DUYET` (vai trò tùy biến) ⇒ chặn `KHONG_TU_DUYET`. Q-AN04-01.

## 3. Danh sách API

| Mã | Tên | Loại | Quyền | Trạng thái |
|---|---|---|---|---|
| API-LUONG-DK-01 | `trinhDuyetBangLuong` | Mutation | `BANG_LUONG.TINH` | Planned |
| API-LUONG-DK-02 | `duyetBangLuong` | Mutation | `BANG_LUONG.DUYET` | Planned |
| API-LUONG-DK-03 | `traLaiBangLuong` | Mutation | `BANG_LUONG.DUYET` | Planned |
| API-LUONG-DK-04 | `khoaBangLuong` | Mutation | `BANG_LUONG.KHOA` | Planned |
| API-LUONG-DK-05 | `tongQuanDashboard { hangChoDuyet }` | Query (field có sẵn) | theo quyền hiện có | **Existing – bổ sung** |
| API-LUONG-DK-06 | `moKhoaBangCong` | Mutation (M5) | `BANG_CONG.MO_KHOA` | **Existing – thêm điều kiện** |
| API-LUONG-DK-07 | `lichSuBangLuong` | Query | `BANG_LUONG.XEM` | Planned – **mới** (lịch sử trình / trả lại / duyệt / khóa) |

Quy ước chung: [M6-AN-01 §4](cau-hinh-luong-api-analysis.md#4-quy-ước-chung-cho-mọi-api-trong-tài-liệu-áp-dụng-mục-73--78--710-của-mẫu). Mọi mutation chuyển trạng thái chạy trong `TrongTransactionAsync` + `KhoaUngDungAsync($"BangLuong:{kyLuongId}")` (cùng khóa với `tinhLuongThang`, nhập biến động) và nhận `rowVersion` của `BangLuong`.

## 4. Phân tích chi tiết

### API-LUONG-DK-01 — `trinhDuyetBangLuong`

| 7.1 | Giá trị |
|---|---|
| Operation | `TrinhDuyetBangLuong(input: { bangLuongId: Int!, rowVersion: String!, ghiChu: String })` |
| Output | `TrinhDuyetBangLuongPayload { ketQua: BangLuongKy, loi }` (type của TL-02) |
| Authorization | `BANG_LUONG.TINH` |

**7.2 / 7.7 Quy tắc**
- BR-DK-02: trạng thái `Nhap`; `CanTinhLai = false` (nếu true ⇒ `BANG_LUONG_CAN_TINH_LAI` – đầu vào đã đổi sau lần tính); không dòng nào có cảnh báo `CHAN` (thực lĩnh âm, thiếu bảng công…) ⇒ `BANG_LUONG_CON_CANH_BAO_CHAN` kèm `chiTiet` = mã cảnh báo:số NV.
- BR-DK-03: `KyLuong` vẫn `DaChotCong` (phòng trường hợp M5 mở khóa trước khi DK-06 được sửa) ⇒ `KY_LUONG_CHUA_CHOT_CONG`.
- Ghi: `TrangThai = ChoGMDuyet`, người trình + thời điểm trình (*cột mới đề xuất* `NguoiTrinhId`, `ThoiDiemTrinh`), xóa `LyDoTraLai` cũ; thêm dòng lịch sử (DK-07).
- `ghiChu` ≤ 500 (tùy chọn – lời nhắn cho GM).

**7.10 Lỗi:** `BANG_LUONG_SAI_TRANG_THAI` · `BANG_LUONG_CAN_TINH_LAI` · `BANG_LUONG_CON_CANH_BAO_CHAN` · `KY_LUONG_CHUA_CHOT_CONG` · `DU_LIEU_DA_THAY_DOI`.

**7.11 FE:** nút "Trình GM duyệt" trong thanh hành động; disabled + tooltip khi còn cảnh báo chặn / cần tính lại (FE đọc từ `bangLuong`), BE vẫn kiểm.

**7.13 Test:** trình khi còn thực lĩnh âm ⇒ chặn · sau khi nhập biến động (cờ `CanTinhLai`) ⇒ chặn · trình thành công ⇒ GM thấy trong hàng chờ · HR gọi ⇒ thiếu quyền.

### API-LUONG-DK-02 — `duyetBangLuong`

| 7.1 | Giá trị |
|---|---|
| Operation | `DuyetBangLuong(input: { bangLuongId, rowVersion, ghiChu })` |
| Authorization | `BANG_LUONG.DUYET` (GM) |

- **7.2:** từ `ChoGMDuyet`; BR-DK-01 (không tự duyệt); ghi `NguoiDuyetId` (có sẵn, FK AspNetUsers), `ThoiDiemDuyet` (UTC); lịch sử.
- GM duyệt **cả bảng** (Q-M6-15: một bảng / kỳ). Không duyệt từng bộ phận.
- **7.10:** `BANG_LUONG_SAI_TRANG_THAI`, `KHONG_TU_DUYET`, `DU_LIEU_DA_THAY_DOI`.
- **7.11:** GM mở từ hàng chờ Dashboard → trang Bảng lương (chỉ xem) với nút "Duyệt" / "Trả lại"; xác nhận Q-code hiển thị tổng thực lĩnh và số NV.
- **7.13:** GM duyệt OK · Kế toán gọi ⇒ thiếu quyền · duyệt bảng Nhap ⇒ sai trạng thái · hai GM bấm cùng lúc ⇒ một thành công, một `DU_LIEU_DA_THAY_DOI`.

### API-LUONG-DK-03 — `traLaiBangLuong`

- **7.1:** `TraLaiBangLuong(input: { bangLuongId, rowVersion, lyDo: String! })` · `BANG_LUONG.DUYET`.
- **7.2:** từ `ChoGMDuyet` → `Nhap`; `lyDo` bắt buộc (`KiemTra.BatBuoc`, ≤ 500) lưu `LyDoTraLai` (*cột mới*) + lịch sử. Dữ liệu tính giữ nguyên (Kế toán sửa biến động rồi tính lại).
- **7.10:** `LY_DO_BAT_BUOC` (dùng lại mã chung nếu có – M4 có `MaLoiNghiPhep.LyDoBatBuoc`; chốt ở 04), `BANG_LUONG_SAI_TRANG_THAI`.
- **7.13:** thiếu lý do ⇒ lỗi · sau trả lại Kế toán thấy InfoBar lý do.

### API-LUONG-DK-04 — `khoaBangLuong`

| 7.1 | Giá trị |
|---|---|
| Operation | `KhoaBangLuong(input: { bangLuongId, rowVersion })` |
| Authorization | `BANG_LUONG.KHOA` (Kế toán) |

**7.2 Quy tắc**
- BR-DK-04: từ `DaDuyet`; ghi `ThoiDiemKhoa`, người khóa (*cột mới*); `KyLuong.TrangThai = DaKhoa`.
- BR-DK-05: Sau khóa **mọi** API ghi vào kỳ bị chặn: biến động (M6-AN-02), quỹ SVC, tính lương, chốt / mở khóa công M5 (`moKhoaBangCong` đã chặn vì chỉ nhận `DaChotCong` – H7), mở lại chốt tồn phép M4 (H8 – đã có).
- BR-DK-06: Khóa là thời điểm dữ liệu **chuyển cho M7** (BH, thuế) – M7 đọc trực tiếp bảng đã khóa (không cần sự kiện / hàng đợi ở bản đầu).
- Q-AN04-03: có cần chặn khóa khi kỳ trước chưa khóa (khóa theo thứ tự tháng)? Đề xuất **có** – thuế lũy kế / truy thu phụ thuộc thứ tự.

**7.9 DB:** UPDATE `BangLuong`, `KyLuong`; INSERT lịch sử. Không sửa dòng chi tiết.

**7.10:** `BANG_LUONG_SAI_TRANG_THAI`, `KY_LUONG_TRUOC_CHUA_KHOA`, `DU_LIEU_DA_THAY_DOI`.

**7.11 FE:** xác nhận Q-code mạnh ("không thể hoàn tác"); sau khóa refetch và bật nút "Xuất file chi trả", "Phiếu lương".

**7.13:** khóa ⇒ `KyLuong` DaKhoa · sau khóa `nhapBienDongLuong`, `tinhLuongThang`, `moKhoaBangCong` đều bị chặn · khóa kỳ 03 khi kỳ 02 chưa khóa ⇒ chặn (nếu Q-AN04-03 duyệt).

### API-LUONG-DK-05 — `hangChoDuyet` (Existing – bổ sung nguồn)

| 7.1 | Giá trị |
|---|---|
| API hiện có | `tongQuanDashboard { hangChoDuyet { daTrienKhai cheDo tongSo theoLoai { loai soLuong } danhSach { id loai tieuDe nguoiGui ngayGui hanDuyet trangThai } } }` – `TongQuanDashboardType.cs:32`, `DashboardService.LayHangChoDuyetAsync` |
| Thay đổi đề xuất | Thêm lớp `HangChoBangLuong` (khuôn `HangChoBangCong` – H5) và một nhánh trong `LayHangChoDuyetAsync` |
| Hợp đồng GraphQL | **Không đổi** – dùng `LoaiYeuCauDuyet.BANG_LUONG` đã có (H4) |

- **Ai thấy gì:** GM (`BANG_LUONG.DUYET`): bảng `ChoGMDuyet`. Kế toán (`BANG_LUONG.KHOA`): bảng `DaDuyet` chờ khóa – cần thêm `BANG_LUONG.KHOA` vào danh sách quyền xem hàng chờ (`DashboardService.cs:27-31`) và điều kiện `if` dòng 124-129. Kế toán có cần thấy bảng **bị trả lại**? – đề xuất có (mục `trangThai` = trả lại).
- `MucChoDuyet`: `id` = `BangLuongId`, `tieuDe` = "Bảng lương MM/yyyy", `nguoiGui` = người trình, `ngayGui` = thời điểm trình (UTC), `hanDuyet` = null (Q-AN04-04: có hạn duyệt theo ngày trả lương?), `trangThai` = chuỗi — **H6**: nên chuyển dần sang mã; trong phạm vi M6 giữ đúng cách hiện tại để không phá hợp đồng.
- **7.13:** GM thấy 1 mục khi có bảng chờ · Kế toán thấy mục chờ khóa · HR không thấy · đếm `theoLoai` đúng.

### API-LUONG-DK-06 — `moKhoaBangCong` (Existing M5 – thêm điều kiện)

| 7.1 | Giá trị |
|---|---|
| API hiện có | `moKhoaBangCong(input: MoKhoaBangCongInput!)` – `BANG_CONG.MO_KHOA`; `ChotKyService.MoKhoaAsync` |
| Thay đổi đề xuất | Trước khi đưa kỳ về `Mo`: đọc `BangLuong` của kỳ |

| Trạng thái bảng lương | Hành vi đề xuất | Mã |
|---|---|---|
| Chưa có | Như hiện tại | — |
| `Nhap` | Cho mở; đặt `BangLuong.CanTinhLai = true` (bảng nháp vẫn giữ để đối chiếu) | — |
| `ChoGMDuyet` / `DaDuyet` | **Chặn** – phải GM trả lại trước | `BANG_LUONG_DA_TRINH` (mã mới, cần ánh xạ FE ở màn Bảng công M5) |
| `DaKhoa` | Đã bị chặn bởi điều kiện hiện có (kỳ `DaKhoa ≠ DaChotCong`) | mã M4 `DonSaiTrangThai` hiện có |

- **Rủi ro hồi quy:** thay đổi service M5 đã duyệt G5/G6 ⇒ cần test hồi quy `ChotKyServiceTests` + E2E chốt / mở khóa công; báo người dùng phê duyệt thay đổi này (CLAUDE.md §3 – thay đổi module đã duyệt).
- Đồng thời: `MoKhoaAsync` khóa `KyDonTu:{nam}-{thang}`; M6 khóa `BangLuong:{kyLuongId}` ⇒ đề xuất `MoKhoaAsync` lấy **thêm** khóa `BangLuong:{id}` (thứ tự cố định KyDonTu → BangLuong để tránh deadlock) – xác minh khi thiết kế 03.

### API-LUONG-DK-07 — `lichSuBangLuong`

- **7.1:** Query `lichSuBangLuong(bangLuongId: Int!)` → `[LichSuBangLuong!]!` · `BANG_LUONG.XEM`.
- **7.5:** `hanhDong` (enum mới: `TINH`, `TRINH`, `TRA_LAI`, `DUYET`, `KHOA`), `nguoiThucHien String!`, `thoiDiem DateTime!` (UTC), `ghiChu String` (lý do trả lại / lời nhắn), `tongThucLinh Decimal` (tại thời điểm).
- **Nguồn dữ liệu:** Q-AN04-05 – bảng `LichSuBangLuong` riêng (đề xuất, truy vấn đơn giản, không phụ thuộc định dạng JSON của `AuditLog`) hay đọc `AuditLog`.

## 5. Điều chỉnh sau khóa (không có API riêng)

Theo PRD §7.1 và Q-M6-12 (đề xuất không mở khóa):

1. Phát hiện sai ở kỳ T đã khóa.
2. Kế toán nhập ở kỳ T+1 (còn mở) biến động `TRUY_LINH` (trả thêm) hoặc `TRUY_THU` (thu lại) với `kyGocId = T`, ghi chú bắt buộc – qua `nhapBienDongLuong` (M6-AN-02 BR-BD-06).
3. Engine T+1 cộng / trừ như khoản thường; ⚖️ **thuế của phần truy lĩnh** tính vào tháng nhận (T+1) – đề xuất, Q-AN04-06.
4. Báo cáo / phiếu lương kỳ T+1 hiển thị dòng truy thu / truy lĩnh kèm "kỳ gốc MM/yyyy".

## 6. Ma trận quyền

| Vai trò | Trình | Duyệt / trả lại | Khóa | Xem lịch sử | Hàng chờ |
|---|---|---|---|---|---|
| Kế toán | ✓ | — | ✓ | ✓ | Bảng chờ khóa / bị trả lại |
| GM | — | ✓ | — | ✓ | Bảng chờ duyệt |
| HR | — | — | — | ✓ | — |
| Admin, TBP, NV | — | — | — | — | — |

## 7. Tác động dữ liệu (đề xuất – add-only)

| Bảng | Cột / bảng mới | Lý do |
|---|---|---|
| `BangLuong` | `NguoiTrinhId`, `ThoiDiemTrinh`, `NguoiKhoaId`, `LyDoTraLai` (≤ 500), `CanTinhLai bit` | Luồng duyệt, cờ tính lại |
| `LichSuBangLuong` (mới, nếu Q-AN04-05 chọn) | `BangLuongId`, `HanhDong`, `NguoiThucHienId`, `ThoiDiem`, `GhiChu`, `TongThucLinh` | Lịch sử |
| — | Không sửa `BangLuongChiTiet` khi chuyển trạng thái | Bất biến dữ liệu tính |

## 8. Vấn đề & câu hỏi

| ID | Vấn đề | Mức | Ảnh hưởng | Bằng chứng | Đề xuất |
|---|---|---|---|---|---|
| Q-AN04-01 | Chặn một người vừa trình vừa duyệt? | Medium | Kiểm soát nội bộ | H3 | Chặn |
| Q-AN04-02 | GM có được **hủy duyệt** (DaDuyet → Nhap) trước khi khóa? | Medium | Luồng | — | Có, có lý do (Kế toán phát hiện sai sau khi GM duyệt) – thêm `huyDuyetBangLuong`; hoặc Kế toán khóa ngay sau duyệt nên không cần |
| Q-AN04-03 | Bắt buộc khóa theo thứ tự tháng? | Medium | Thuế, truy thu | — | Có |
| Q-AN04-04 | Có hạn duyệt (ngày trả lương cố định hằng tháng)? | Low | Dashboard `hanDuyet` | PRD chưa nêu | Tham số `LUONG_NGAY_TRA` (VD ngày 05) ⇒ `hanDuyet` |
| Q-AN04-05 | Lịch sử duyệt: bảng riêng hay `AuditLog`? | Low | Thiết kế | — | Bảng riêng |
| Q-AN04-06 ⚖️ | Thuế phần truy lĩnh tính vào kỳ nhận hay kỳ gốc? | Medium | Thuế | — | Kỳ nhận (đơn giản, khớp thực tế khấu trừ tại nguồn); quyết toán năm (M7) điều chỉnh |
| F-AN04-01 | `moKhoaBangCong` không kiểm bảng lương (DK-06) | **High** | Toàn vẹn | H7 | Sửa M5 ở 6C – cần người dùng duyệt thay đổi module đã nghiệm thu |
| F-AN04-02 | `MucChoDuyet.trangThai` là chuỗi tiếng Việt | Low | i18n | H6 | Ghi backlog chung Dashboard; M6 giữ hợp đồng hiện có |
