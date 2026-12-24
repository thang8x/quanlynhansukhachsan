# Phân tích API – Cảnh báo hợp đồng & danh sách sắp hết hạn

| Thuộc tính | Giá trị |
|---|---|
| Module / chức năng | M3 – Cảnh báo HĐ (B3E.2, F3E.1) |
| Mã tài liệu | M3-AN-3E-02 |
| Phiên bản / ngày | v0.1 – 2026-12-23 |
| Trạng thái | **Approved** 2026-12-23 – người dùng đồng ý toàn bộ đề xuất Q-3E-01…17, Q-3F-01…09; đã đồng bộ PRD v0.11 và 01–07 |
| Người lập | Claude Code (Opus 5.5) |
| Liên quan | PRD §4.4 · 01 FR-CB-02…04 · 03 §5 · 04 §5, §8 · 05 §3.10 · 07 TC-CB-03 · [tra-cuu-hop-dong-api-analysis.md](tra-cuu-hop-dong-api-analysis.md) |

## 1. Tổng quan

- **Mục đích**: HR / TBP / NV thấy trước các HĐ sắp hết hạn, đã quá hạn và các trường hợp thử việc sắp kết thúc. HR lọc danh sách theo ngưỡng ngày, xuất Excel, rồi tái ký hoặc lập HĐ chính thức.
- **Điều kiện**: có HĐ `HIEU_LUC` / `HET_HAN`; tham số `HD_CANH_BAO_HET_HAN_NGAY` (seed 30 – `ThamSoMacDinh.cs:19`).
- **Ngoài phạm vi**: thông báo đẩy / email; chức năng đánh giá thử việc.

## 2. Danh sách API

| Mã | Tên API thực tế | Loại | Mục đích | Quyền | Trạng thái | Source |
|---|---|---|---|---|---|---|
| API-CB-01 | `tongQuanDashboard { canhBaoHopDong }` | Query (field resolver) | Cảnh báo trên Dashboard | `DASHBOARD.XEM` + phạm vi | **Existing** (chỉ chứng chỉ) → mở rộng | `Api/GraphQL/Types/TongQuanDashboardType.cs:24`; `Application/Services/Dashboard/DashboardService.cs:90` |
| API-CB-02 | `danhSachHopDong(sapHetHanTrongNgay)` | Query, cursor | Tab "Sắp hết hạn" | `HOP_DONG.XEM` + phạm vi | **Existing** | `Api/GraphQL/Queries/HopDongQueries.cs:22-28`; `HopDongTruyVanService.cs:64` |
| API-CB-03 | `demHopDongTheoTrangThai.sapHetHan` | Query | Badge tab | `HOP_DONG.XEM` | **Existing** | `HopDongTruyVanService.cs:71-81` |
| API-CB-04 | `hopDongSapHetHan(soNgay?, boPhanId?, cursor)` | Query | Danh sách riêng từ `vw_HopDongSapHetHan` | `HOP_DONG.XEM` | **Planned (04 §5)** – đề xuất **bỏ** (Q-3E-09) | – |
| API-CB-05 | *(đề xuất)* query xuất Excel danh sách HĐ | Query trả `TepXuat` | FR-CB-04 xuất Excel | `HOP_DONG.XEM` | **Đề xuất – chưa có trong 04** (Q-3E-16) | Khuôn: `xuatDanhSachNhanVien` (`NhanVienQueries.cs:55-66`) |

Không có REST mới. Tệp Excel tải qua REST hiện có `GET /tep/xuat/{id}` (`KhoTepXuat`: tải một lần, chỉ người tạo được tải, hết hạn sau 10 phút).

---

## API-CB-01 — `canhBaoHopDong` (mở rộng)

### 7.1 Định danh

| Thuộc tính | Giá trị |
|---|---|
| Field | `TongQuanDashboard.canhBaoHopDong: CanhBaoHopDong` (nullable) |
| Operation FE | `DashboardCanhBao` – `frontend/src/graphql/dashboard.ts:48` |
| Resolver | `TongQuanDashboardType.GetCanhBaoHopDongAsync` → `IDashboardService.LayCanhBaoHopDongAsync` |
| Authorization | `tongQuanDashboard` gắn `DASHBOARD.XEM` (`DashboardQueries.cs:12`); phạm vi lấy từ `TongQuanDashboard.PhamVi` |
| FE | `frontend/src/components/dashboard/KhoiCanhBaoHopDong.vue` |

### 7.2 Quy tắc nghiệp vụ (đề xuất – cần duyệt)

| Loại (`LoaiCanhBao`) | Điều kiện chọn | `mucDo` | `ngayHetHan` | `noiDung` | Nguồn |
|---|---|---|---|---|---|
| `HOP_DONG_SAP_HET_HAN` | HĐ `HIEU_LUC`, `Loai ≠ THU_VIEC`, `NgayHetHan` trong [hôm nay, hôm nay + N] và **chưa có HĐ kế tiếp** đang xử lý (`HopDongTruocId = Id` ở `NHAP…DA_KY`) | `SAP_HET_HAN` | `NgayHetHan` | Số HĐ | 01 FR-CB-02; 03 §5 (`CoHopDongKeTiep`) |
| `THU_VIEC_SAP_KET_THUC` | Như trên nhưng `Loai = THU_VIEC` | `SAP_HET_HAN` | `NgayHetHan` | Số HĐ | 01 FR-CB-02, 03 |
| `HOP_DONG_QUA_HAN` | (a) HĐ `HIEU_LUC` có `NgayHetHan < hôm nay` (job chưa chạy), hoặc (b) HĐ `HET_HAN` là HĐ mới nhất của NV, NV chưa `DA_NGHI_VIEC`, không có HĐ `HIEU_LUC` nào khác | `DA_HET_HAN` | `NgayHetHan` | Số HĐ | **Suy luận** – Q-3E-08 |
| `CHUNG_CHI_SAP_HET_HAN` | Giữ như hiện tại | như hiện tại | | Tên chứng chỉ | `DashboardService.cs:95-131` |

- N = `HD_CANH_BAO_HET_HAN_NGAY` (qua `IThamSoService`). Chứng chỉ hiện dùng `DashboardOptions.SoNgayCanhBaoHetHan` (appsettings). Tham số `CHUNG_CHI_CANH_BAO_NGAY` đã có và đang được `ChungChiService` dùng ⇒ đề xuất thống nhất (Q-3E-10, NK-M3-02). `soNgayCanhBao` trả N của HĐ.
- Phạm vi: cá nhân ⇒ chỉ NV của người dùng (`user.NhanVienId`); bộ phận ⇒ `phamVi.LayBoPhanTrongPhamViAsync(DASHBOARD.XEM)` theo **bộ phận hiện tại của NV**, giống cách lọc chứng chỉ (Đã xác minh) và cách lọc danh sách HĐ (04 §5).
- Sắp xếp và giới hạn: gộp tất cả loại, `DA_HET_HAN` trước, rồi `ngayHetHan` tăng dần, rồi `Id`; tối đa `DashboardOptions.SoMucToiDa` (10) (Q-3E-11). FE hiện chỉ hiển thị 5 dòng (`SO_DONG_TOI_DA = 5`).
- Không trả lương ⇒ không cần kiểm tra `HOP_DONG.XEM_LUONG`.

### 7.3 Endpoint

```graphql
query DashboardCanhBao {
  tongQuanDashboard {
    canhBaoHopDong {
      daTrienKhai
      soNgayCanhBao
      danhSach { loai mucDo nhanVienId hoTen boPhan noiDung ngayHetHan hopDongId }
    }
  }
}
```

`hopDongId` là field **đề xuất mới** (Q-3E-12); các field còn lại đã có trong `backend/schema.graphql:745-748, 1640-1648`.

### 7.4 Input

Không có argument. Phạm vi lấy từ người dùng đăng nhập (`ICurrentUser`), không nhận từ client.

### 7.5 Output

| Field | Kiểu | Nullable | Ý nghĩa |
|---|---|---:|---|
| `daTrienKhai` | `Boolean!` | Không | `true` |
| `soNgayCanhBao` | `Int!` | Không | Ngưỡng N |
| `danhSach[].loai` | `LoaiCanhBao!` | Không | 4 giá trị (đã có) |
| `danhSach[].mucDo` | `MucDoCanhBao!` | Không | `SAP_HET_HAN` / `DA_HET_HAN` |
| `danhSach[].nhanVienId` | `Int!` | Không | |
| `danhSach[].hoTen` | `String!` | Không | |
| `danhSach[].boPhan` | `String` | Có | Bộ phận hiện tại |
| `danhSach[].noiDung` | `String!` | Không | Dữ liệu (số HĐ / tên chứng chỉ) – không phải câu thông báo |
| `danhSach[].ngayHetHan` | `LocalDate!` | Không | `date` ngày nghiệp vụ, `yyyy-MM-dd` |
| `danhSach[].hopDongId` *(mới)* | `Int` | Có | null với chứng chỉ |

### 7.6 Flow

```mermaid
flowchart TD
    A[KhoiCanhBaoHopDong] --> B[tongQuanDashboard – DASHBOARD.XEM]
    B --> C[DashboardService.LayCanhBaoHopDongAsync]
    C --> D[IThamSoService: HD_CANH_BAO_HET_HAN_NGAY]
    C --> E[Lọc phạm vi: cá nhân / bộ phận / toàn bộ]
    E --> F[(HopDong + NhanVien + BoPhan – AsNoTracking, projection)]
    E --> G[(ChungChi – như hiện tại)]
    F --> H[Gộp, sắp xếp, cắt SoMucToiDa]
    G --> H
    H --> A
    A -- bấm mục có hopDongId --> I[Drawer tóm tắt HĐ: chiTietHopDong]
```

### 7.7 Điều kiện biên

- `NgayHetHan = hôm nay` ⇒ `SAP_HET_HAN` (còn 0 ngày); `hôm nay − 1` ⇒ `DA_HET_HAN`.
- HĐ KXĐTH (`NgayHetHan` null) không bao giờ xuất hiện.
- NV `DA_NGHI_VIEC` bị loại (giống chứng chỉ).
- HĐ có HĐ kế tiếp `DA_KY` (chờ hiệu lực) ⇒ không cảnh báo sắp hết hạn (đã xử lý).
- Ngày "hôm nay" lấy theo `time.HomNay()` (múi giờ ứng dụng), giống job.

### 7.8 Authorization

| Nội dung | Kết quả |
|---|---|
| Đăng nhập | Có (JWT) |
| Policy | `DASHBOARD.XEM` trên `tongQuanDashboard` |
| Phạm vi | Theo phạm vi `DASHBOARD.XEM` (cá nhân / bộ phận / toàn bộ) – không theo `HOP_DONG.XEM` |
| Không đủ quyền | Field cha lỗi `AUTH_NOT_AUTHORIZED` (HotChocolate) |
| Lưu ý | TBP có `DASHBOARD.XEM` bộ phận nên thấy số HĐ của NV bộ phận mình – nhất quán với `HOP_DONG.XEM` bộ phận |

### 7.9 Database

| Bảng | Thao tác | Trường |
|---|---|---|
| `HopDong` | SELECT | `Id`, `SoHopDong`, `Loai`, `TrangThai`, `NgayHetHan`, `NhanVienId`, `HopDongTruocId` |
| `NhanVien`, `BoPhan` | SELECT | `HoTen`, `TrangThai`, `BoPhanId`, `Ten` |
| `ThamSoHeThong` | SELECT | `HD_CANH_BAO_HET_HAN_NGAY` |

Chỉ đọc; không có transaction. Đề xuất tính bằng LINQ thay cho view (Q-3E-09) – lý do ở mục 3.

### 7.10 Lỗi và thông báo

Không có lỗi nghiệp vụ mới. Lỗi tải ⇒ `KhungKhoi` hiện trạng thái lỗi + "Thử lại" (đã có). Nhãn loại / mức độ / tiêu đề chuyển sang i18n (NK-M3-01). Đề xuất khóa `dashboard.canhBao.*` cho vi/en/fr. Không cần mã N/Q/E/W.

### 7.11 Hợp đồng FE

| Nội dung | Quy định |
|---|---|
| Component | `KhoiCanhBaoHopDong.vue` (sửa) |
| i18n | `TEN_LOAI`, `MUC_DO`, tiêu đề, `thong-diep-chua-trien-khai`, empty state ⇒ `t(...)`; tách nhãn "Hợp đồng sắp hết hạn", "Hợp đồng quá hạn", "Thử việc sắp kết thúc", "Chứng chỉ" |
| Tương tác | Mục có `hopDongId` ⇒ mở drawer tóm tắt HĐ (05 §1, dùng lại drawer của `HopDongView`); mục `THU_VIEC_SAP_KET_THUC` / `HOP_DONG_SAP_HET_HAN` / `HOP_DONG_QUA_HAN` có nút "Lập HĐ" (tái ký / chính thức) **chỉ khi** `coQuyen('HOP_DONG.QUAN_LY')` ⇒ route `nhan-su.hop-dong.tao` với `nhanVienId`, `hopDongTruocId` (Q-3E-13) |
| Xem tất cả | Liên kết sang `HopDongView` tab `sap-het-han` |
| Ngày | `dinhDangNgay(ngayHetHan)`; phụ đề "còn N ngày / quá N ngày" tính bằng tiện ích ngày `LocalDate` (không dùng `new Date('yyyy-MM-dd')`) |
| Cache | Không có mutation; `refetch` khi bấm Thử lại |

### 7.12 Phân trang

Không phân trang – cắt `SoMucToiDa`. Danh sách đầy đủ ở API-CB-02.

### 7.13 Kiểm thử đề xuất

| TC | Nội dung | Mong đợi |
|---|---|---|
| TC-CB-03 (07) | TBP F&B; HĐ F&B và Bếp sắp hết hạn | Chỉ F&B; đủ loại `HOP_DONG_SAP_HET_HAN`, `THU_VIEC_SAP_KET_THUC` |
| TC-CB-03b | HĐ hết hạn sau 20 ngày / 31 ngày (N = 30) | Có / không |
| TC-CB-03c | HĐ đã có HĐ kế tiếp `CHO_DUYET` | Không cảnh báo |
| TC-CB-03d | HĐ `HET_HAN`, NV còn làm, không HĐ khác | `HOP_DONG_QUA_HAN`, `DA_HET_HAN` |
| TC-CB-03e | NV phạm vi cá nhân | Chỉ HĐ của mình |
| TC-CB-03f | Đổi tham số N = 60 | Danh sách mở rộng, `soNgayCanhBao = 60` |
| FE | i18n en/fr khối cảnh báo không còn chuỗi tiếng Việt cố định | Pass `i18n.spec.ts` + kiểm tay |

### 7.14 Bằng chứng

| Kết luận | Nguồn | Trạng thái |
|---|---|---|
| Hiện chỉ trả chứng chỉ | `DashboardService.cs:95, 124-125` | Đã xác minh |
| Enum đủ 4 loại | `DashboardModels.cs:37-43`; `schema.graphql:4142` | Đã xác minh |
| FE gắn cứng tiếng Việt | `KhoiCanhBaoHopDong.vue:14-22, 30-33, 41, 48` | Đã xác minh |
| Ngưỡng đọc appsettings | `DashboardOptions.cs:8` | Đã xác minh |

---

## API-CB-02 / 03 — Tab "Sắp hết hạn" (Existing)

Đã phân tích ở [tra-cuu-hop-dong-api-analysis.md](tra-cuu-hop-dong-api-analysis.md). Ghi nhận cho 3E:

- `sapHetHanTrongNgay: Int` (nullable). Có giá trị ⇒ chỉ HĐ `HIEU_LUC` có `NgayHetHan ≤ hôm nay + n` (kể cả HĐ đã quá ngày mà job chưa chạy). Giá trị âm ⇒ `DU_LIEU_KHONG_HOP_LE` (`HopDongTruyVanService.cs:209-214`).
- `demHopDongTheoTrangThai.sapHetHan` mặc định theo tham số khi không truyền n.
- FR-CB-04 "lọc 60 ngày" ⇒ FE truyền `sapHetHanTrongNgay: 60`. Cần ô chọn ngưỡng (30/60/90 hoặc nhập số) trên tab – **chưa có**, cần xác minh `HopDongView.vue` khi triển khai F3E.1.
- **Khác biệt với cảnh báo**: tab không loại HĐ đã có HĐ kế tiếp. Đề xuất (Low) thêm cột / biểu tượng "đã có HĐ kế tiếp" và **không** đổi bộ lọc (giữ tương thích).

## API-CB-04 — `hopDongSapHetHan` (Planned trong 04) – đề xuất bỏ

| Lý do | Bằng chứng |
|---|---|
| Trùng chức năng với API-CB-02 (cùng quyền, phạm vi, cursor) | `schema.graphql:75-100` |
| Định nghĩa `vw_HopDongSapHetHan` dùng `GETDATE()` / `DATEDIFF` – không chạy được trên SQLite test, trái quy tắc view cú pháp chung | 03 §5; `backend/.claude/rules/data-access.md` |
| `SoNgayConLai` tính theo ngày máy chủ DB, không theo múi giờ ứng dụng | Suy luận |

Nếu người dùng muốn giữ view (vd. cho báo cáo SQL): view **không** có cột phụ thuộc ngày hiện tại; service tính số ngày còn lại.

## API-CB-05 — Xuất Excel danh sách HĐ (đề xuất)

| Mục | Đề xuất (chờ duyệt) |
|---|---|
| Tên | `xuatDanhSachHopDong` (theo khuôn `xuatDanhSachNhanVien`; tuân thủ đặt tên camelCase, động từ + đối tượng) |
| Argument | Cùng bộ lọc `danhSachHopDong` trừ cursor: `timKiem`, `trangThai`, `loai`, `boPhanId`, `nhanVienId`, `sapHetHanTrongNgay`, `nhomLaoDong` |
| Kết quả | `TepXuat!` (`duongDanTai`, `tenFile`, `hetHanLuc`) |
| Quyền | `HOP_DONG.XEM` + phạm vi như danh sách |
| Cột | Số HĐ, mã NV, họ tên, bộ phận, chức danh, loại, ngày hiệu lực, ngày hết hạn, còn (ngày), trạng thái. **Không có cột lương** (Q-3E-16) |
| Tên tệp | `hop-dong-{yyyyMMdd-HHmm}.xlsx` |
| Giới hạn | Áp dụng giới hạn như xuất NV (nếu có) – cần xác minh `XuatNhanVienService` khi triển khai |
| Ngôn ngữ tiêu đề cột | `XlsxDonGian` hiện ghi tiêu đề tiếng Việt từ BE (khuôn NV) – **lệch quy tắc i18n**; đề xuất giữ khuôn hiện có, ghi nợ kỹ thuật (Q-3E-16) |
| FE | Nút "Xuất Excel" trên `HopDongView` (mọi tab, dùng bộ lọc đang chọn) → mở `duongDanTai` qua `useTepBaoMat` |
| Kiểm thử | TC-CB-04 (đề xuất): lọc 60 ngày ⇒ số dòng Excel = `totalCount`; TBP chỉ xuất NV bộ phận |

## 3. Ma trận quyền

| Vai trò | Cảnh báo Dashboard | Tab sắp hết hạn / xuất | Lập HĐ từ cảnh báo | Bằng chứng |
|---|---|---|---|---|
| HR | Toàn bộ | Toàn bộ | Có | `VaiTroMacDinh` seed quyền HĐ (3A) |
| TBP | Bộ phận | Bộ phận (không cột lương) | Không | 04 §5 |
| GM | Theo `DASHBOARD.XEM` | Theo `HOP_DONG.XEM` | Không (trừ khi có `QUAN_LY`) | – |
| NV | Cá nhân (Q-3E-14) | Không (`HOP_DONG.XEM` cá nhân – dùng "HĐ của tôi") | Không | – |

## 4. Câu hỏi

| ID | Vấn đề | Mức | Đề xuất |
|---|---|---|---|
| Q-3E-08 | Định nghĩa `HOP_DONG_QUA_HAN` | High | Như 7.2 (a)+(b) |
| Q-3E-09 | Bỏ view và `hopDongSapHetHan` | Medium | Bỏ; sửa 03 §5, 04 §5, 06 B3E.2 |
| Q-3E-10 | Nguồn ngưỡng | Low | Tham số theo loại; giữ appsettings làm dự phòng khi thiếu tham số |
| Q-3E-11 | Sắp xếp / giới hạn | Low | Quá hạn trước, 10 mục |
| Q-3E-12 | `hopDongId` vào `MucCanhBao` | Low | Có |
| Q-3E-13 | Hành động "Đánh giá & tạo HĐ chính thức" | Medium | Chỉ "Lập HĐ chính thức" mở form lập HĐ; phần đánh giá để module sau |
| Q-3E-14 | NV thấy cảnh báo HĐ của mình | Low | Có |
| Q-3E-16 | Tên / cột / i18n file xuất | Medium | Như API-CB-05 |
