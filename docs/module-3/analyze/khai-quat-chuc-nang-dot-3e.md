# Khái quát chức năng – Đợt 3E: Job hằng ngày, cảnh báo HĐ, biến động BHXH

| Thuộc tính | Giá trị |
|---|---|
| Module | M3 – Hợp đồng lao động |
| Đợt | 3E (06 §3E: B3E.1 · B3E.2 · B3E.3 · F3E.1, ≈ 2,5 ngày) |
| Mã tài liệu | M3-AN-3E-00 |
| Phiên bản / ngày | v0.1 – 2026-12-23 |
| Trạng thái | **Approved** 2026-12-23 – người dùng đồng ý toàn bộ đề xuất Q-3E-01…17, Q-3F-01…09; đã đồng bộ PRD v0.11 và 01–07 |
| Người lập | Claude Code (Opus 5.5) theo skill `business-analyze` |
| Phạm vi khảo sát | Nhánh `develop` (commit `46b63f4` và các thay đổi chưa commit của 3A–3D), DB dev `HotelHR_Dev` (chỉ đọc) |
| Tài liệu chi tiết | [job-hop-dong-hang-ngay-api-analysis.md](job-hop-dong-hang-ngay-api-analysis.md) · [canh-bao-hop-dong-api-analysis.md](canh-bao-hop-dong-api-analysis.md) · [bien-dong-bhxh-tu-hop-dong-api-analysis.md](bien-dong-bhxh-tu-hop-dong-api-analysis.md) |
| Nguồn nghiệp vụ | PRD v0.10 §4.4, §7.5, §11.2 #7 #15 · 01 FR-CB-01…04, FR-BH-01…03, FR-PL-07 · 02 §9, §10 · 03 §5 (`vw_HopDongSapHetHan`) · 04 §5, §8 · 05 §3.10 · 07 TC-CB-01…03, TC-BH-01…04 |

---

## 1. Mục tiêu

1. **Tự động hóa vòng đời cuối của HĐ**: HĐ hiệu lực đến hạn mà không có HĐ kế tiếp ⇒ `HET_HAN` (bước còn thiếu của `HopDongHangNgayJob`).
2. **Cảnh báo chủ động** trên Dashboard: HĐ sắp hết hạn, HĐ quá hạn, thử việc sắp kết thúc. Trang danh sách có lọc theo ngưỡng ngày và xuất Excel.
3. **Sinh biến động BHXH** (`BienDongBaoHiem`, trạng thái `ChoKeKhai`) tự động từ các sự kiện HĐ: kích hoạt, phụ lục hiệu lực, chấm dứt. Phân hệ BHXH sau này kê khai dựa trên các biến động này.

## 2. Phạm vi / ngoài phạm vi

| Trong phạm vi 3E | Ngoài phạm vi |
|---|---|
| Bước "hết hạn" của job; ghi lịch sử HĐ | Tự chuyển HĐ XĐTH thành KXĐTH khi quá 30 ngày (BLLĐ 2019 Đ.20 k.2) – chỉ cảnh báo (Q-3E-01) |
| `canhBaoHopDong` thêm 3 loại HĐ + `hopDongId`; i18n khối cảnh báo (NK-M3-01) | Chức năng "đánh giá thử việc" (chưa có trong PRD) – Q-3E-13 |
| Danh sách sắp hết hạn theo ngưỡng (đã có tab) + **xuất Excel** | Màn hình / quy trình kê khai BHXH (D02-LT, tờ khai), hủy / sửa biến động |
| Biến động `TangMoi`, `TangLai`, `DieuChinhMucDong`, `DieuChinhChucDanh`, `Giam` từ HĐ / phụ lục / chấm dứt | Biến động tạm dừng (thai sản, ốm, không lương), truy thu, thoái thu – thuộc M BHXH / M nghỉ phép |
| Đọc tham số `HD_CANH_BAO_HET_HAN_NGAY`, `HD_THU_VIEC_DONG_BH` | Thông báo email / push khi có cảnh báo (backlog) |

## 3. Tác nhân & quyền (đã xác minh trong `DanhSachQuyen` / service hiện có)

| Tác nhân | Vai trò trong 3E | Quyền / phạm vi |
|---|---|---|
| Hệ thống (job 00:30) | Kích hoạt HĐ/phụ lục (đã có), chuyển hết hạn (mới), sinh biến động BH khi kích hoạt | Không qua RBAC – chạy trong scope DI riêng |
| HR | Xem cảnh báo toàn KS, lọc / xuất danh sách sắp hết hạn, lập HĐ tái ký / chính thức từ cảnh báo | `DASHBOARD.XEM`, `HOP_DONG.XEM`, `HOP_DONG.QUAN_LY` (toàn bộ) |
| TBP | Xem cảnh báo của NV trong bộ phận; không có hành động lập HĐ | `DASHBOARD.XEM`, `HOP_DONG.XEM` (phạm vi bộ phận) |
| GM | Xem cảnh báo (phạm vi theo cấu hình vai trò) | `DASHBOARD.XEM` |
| NV | Dashboard phạm vi cá nhân – cảnh báo của chính mình (Q-3E-14) | `DASHBOARD.XEM` phạm vi cá nhân |

## 4. Luồng tổng thể

```mermaid
flowchart TD
    J[HopDongHangNgayJob 00:30] --> J1[1. Kích hoạt HĐ DA_KY đến ngày]
    J1 --> J2[2. Kích hoạt phụ lục DA_KY đến ngày]
    J2 --> J3[3. MỚI: HĐ HIEU_LUC có NgayHetHan nhỏ hơn hôm nay → HET_HAN]
    J1 -- trong cùng giao dịch --> BH1[Biến động TangMoi / TangLai / DieuChinhMucDong / DieuChinhChucDanh]
    J2 -- trong cùng giao dịch --> BH2[Biến động DieuChinhMucDong / DieuChinhChucDanh]
    CD[Chấm dứt HĐ: thủ công hoặc theo QĐ thôi việc] --> BH3[Biến động Giam từ tháng sau]
    KH[kichHoatHopDong / kichHoatPhuLuc thủ công] --> BH1
    D[Dashboard canhBaoHopDong] --> V[(HopDong + NhanVien – tính trực tiếp, không cần job)]
    L[Danh sách HĐ – tab Sắp hết hạn] --> X[Xuất Excel]
```

## 5. Chức năng → yêu cầu → API → màn hình

| # | Chức năng | FR / BR | API (trạng thái) | Màn hình | Tài liệu |
|---|---|---|---|---|---|
| 1 | Job: kích hoạt HĐ, phụ lục | FR-CB-01, FR-KY-* | `HopDongHangNgayJob.ChayAsync` (**Existing**) | – | job-… |
| 2 | Job: chuyển hết hạn | FR-CB-01 | Bước mới trong `HopDongHangNgayJob` (**Planned**) | – | job-… |
| 3 | Cảnh báo Dashboard 3 loại HĐ | FR-CB-02, 03 | `tongQuanDashboard.canhBaoHopDong` (**Existing**, cần mở rộng) | `KhoiCanhBaoHopDong.vue` | canh-bao-… |
| 4 | Danh sách sắp hết hạn theo ngưỡng | FR-CB-04 | `danhSachHopDong(sapHetHanTrongNgay)` + `demHopDongTheoTrangThai` (**Existing**); `hopDongSapHetHan` (04 – **Planned**, đề xuất bỏ, Q-3E-09) | `HopDongView` tab "Sắp hết hạn" (Existing) | canh-bao-… |
| 5 | Xuất Excel danh sách HĐ | FR-CB-04 | **Chưa có API** – đề xuất query xuất theo khuôn `xuatDanhSachNhanVien` (Q-3E-16) | Nút "Xuất Excel" trên `HopDongView` | canh-bao-… |
| 6 | Biến động BHXH từ HĐ | FR-BH-01…03, FR-PL-07 | Không có API công khai – logic nội bộ gọi từ kích hoạt / chấm dứt (**Planned**) | Chưa có (Q-3E-17) | bien-dong-… |

## 6. Hiện trạng code (đã xác minh)

| Hạng mục | Hiện trạng | Bằng chứng |
|---|---|---|
| Job HĐ | Có: kích hoạt HĐ rồi phụ lục; **không có bước hết hạn** (comment "bước hết hạn ở 3E") | `backend/src/HotelHR.Infrastructure/Jobs/HopDongHangNgayJob.cs` |
| Máy trạng thái | Có chuyển `HieuLuc --HetHan--> HetHan` | `Domain/Common/MayTrangThaiHopDong.cs:29` |
| Hết hạn lúc kích hoạt HĐ kế tiếp | Có: HĐ cũ hết hạn trước ngày HĐ mới ⇒ `HetHan`, ngược lại `ChamDut` (thay thế / chuyển chính thức) | `InVanBan/KichHoatHopDong.cs:63-90` |
| Cảnh báo Dashboard | Chỉ lấy **chứng chỉ**; enum `LoaiCanhBao` đã có 3 loại HĐ; ngưỡng đọc `DashboardOptions.SoNgayCanhBaoHetHan` (appsettings), không đọc tham số `HD_CANH_BAO_HET_HAN_NGAY` | `Application/Services/Dashboard/DashboardService.cs:90-133`, `DashboardModels.cs:37-61` |
| `MucCanhBao` | Không có `hopDongId` | `backend/schema.graphql:1640` |
| Lọc sắp hết hạn | `danhSachHopDong(sapHetHanTrongNgay)` lọc `HIEU_LUC` và `NgayHetHan ≤ hôm nay + n`; `demHopDongTheoTrangThai.sapHetHan` mặc định theo tham số | `HopDongTruyVanService.cs:64-81, 190-217` |
| View `vw_HopDongSapHetHan` | Chưa có (03 dự kiến migration `ThemViewHopDongSapHetHan`) | `Infrastructure/Data/DinhNghiaView.cs` |
| Xuất Excel | Chỉ có cho NV (`xuatDanhSachNhanVien`, `XlsxDonGian`, `KhoTepXuat`) | `Api/GraphQL/Queries/NhanVienQueries.cs:55-66` |
| Biến động BHXH | Bảng `BienDongBaoHiem` có đủ FK `HopDongId`, `PhuLucHopDongId`, `QuyetDinhId`; **không có service nào ghi** | `Domain/Entities/BaoHiem/BienDongBaoHiem.cs`; grep `BienDongBaoHiem` trong Application = 0 |
| Thông tin BH của NV | `MaSoBHXH`, `NgayThamGiaBHXH`, `TrangThaiBaoHiem` (`ChuaThamGia/DangDong/TamDung/DaBaoGiam`) | `Domain/Entities/NhanSu/NhanVien.cs:48-54` |
| FE khối cảnh báo | Nhãn tiếng Việt gắn cứng (NK-M3-01); không bấm được mục | `frontend/src/components/dashboard/KhoiCanhBaoHopDong.vue` |
| DB dev | 1 NV, 1 HĐ `HIEU_LUC`, 0 phụ lục, 0 biến động BH | Truy vấn chỉ đọc 2026-12-23 |

## 7. Thay đổi CSDL dự kiến

- **Không bắt buộc migration** nếu duyệt phương án tính cảnh báo bằng LINQ (Q-3E-09). Lý do: định nghĩa `vw_HopDongSapHetHan` trong 03 dùng `GETDATE()` / `DATEDIFF`, trái quy tắc "cú pháp SQL chung" (`backend/.claude/rules/data-access.md`).
- Tùy chọn (Q-3E-05): thêm index lọc `IX_BienDongBaoHiem_Nguon` (`HopDongId`, `PhuLucHopDongId`, `PhuongAn`) để chống trùng khi chạy lại. Đây là thay đổi bổ sung, không phá dữ liệu.
- Không đổi enum (enum `PhuongAnBaoHiem` và `LoaiCanhBao` đã đủ).

## 8. Thay đổi API dự kiến (tóm tắt)

| API | Thay đổi | Tương thích |
|---|---|---|
| `MucCanhBao` | Thêm `hopDongId: Int` (nullable) | Bổ sung – không phá FE |
| `CanhBaoHopDong.danhSach` | Có thêm mục loại `HOP_DONG_SAP_HET_HAN`, `HOP_DONG_QUA_HAN`, `THU_VIEC_SAP_KET_THUC` | Enum đã có trong schema |
| Query xuất Excel HĐ | Mới (tên chờ duyệt – Q-3E-16) | Bổ sung |
| `hopDongSapHetHan` (04) | Đề xuất **không làm**, dùng `danhSachHopDong(sapHetHanTrongNgay)` | Cần sửa 04 nếu duyệt |
| Mutation | Không có mutation mới | – |

## 9. Tiêu chí nghiệm thu (đối chiếu 07)

- TC-CB-01: chạy job 2 lần ⇒ lần 2 không đổi trạng thái, không sinh biến động trùng.
- TC-CB-02: HĐ hết hạn có HĐ kế tiếp `DA_KY` hiệu lực hôm nay ⇒ HĐ mới `HIEU_LUC`, HĐ cũ `HET_HAN`, **không** sinh `Giam`.
- TC-CB-03: TBP F&B chỉ thấy cảnh báo NV F&B; có loại `HOP_DONG_SAP_HET_HAN`, `THU_VIEC_SAP_KET_THUC`.
- TC-BH-01…04 như 07 §2.
- Bổ sung (đề xuất): TC-CB-04 lọc 60 ngày + xuất Excel đúng số dòng, không có cột lương khi thiếu `HOP_DONG.XEM_LUONG`; TC-FE i18n khối cảnh báo vi/en/fr.

## 10. Rủi ro

| Rủi ro | Mức | Giảm thiểu |
|---|---|---|
| Job chuyển `HET_HAN` khi NV vẫn đi làm ⇒ lương / công tháng sau không có HĐ hiệu lực (`vw_LuongApDung` dừng ở `NgayHetHan`) | High | Cảnh báo `HOP_DONG_QUA_HAN` nổi bật; HR tái ký kịp (Q-3E-01, Q-3E-02) |
| Sinh biến động trùng khi job chạy lại / người dùng kích hoạt tay song song | Medium | Sinh trong cùng giao dịch kích hoạt + kiểm tra tồn tại (Q-3E-05) |
| Hết hạn không tái ký nhưng không có QĐ thôi việc ⇒ không ai sinh `Giam` | High | Q-3E-02: sinh `Giam` khi áp dụng QĐ thôi việc kể cả khi HĐ đã `HET_HAN` |
| Xác định "đã từng có sổ" sai với NV nhập liệu cũ | Medium | Dựa `MaSoBHXH` (02 §10) + rà UAT (Q-3E-03) |
| Ngưỡng cảnh báo ở 2 nơi (appsettings và tham số) | Low | Đọc tham số, bỏ appsettings cho HĐ (NK-M3-02, Q-3E-10) |

## 11. Câu hỏi cần người dùng / HR chốt

Câu hỏi chi tiết (Q-3E-01…17) nằm trong 3 tài liệu API. Tổng hợp:

| ID | Câu hỏi | Mức | Đề xuất |
|---|---|---|---|
| Q-3E-01 | HĐ hết hạn mà NV vẫn đi làm: job chỉ đổi trạng thái HĐ sang `HET_HAN`? | High | Có. Không đổi trạng thái NV; cảnh báo `HOP_DONG_QUA_HAN` đến khi tái ký hoặc có QĐ thôi việc |
| Q-3E-02 | `Giam` khi hết hạn không tái ký (02 §10) khác quy tắc v0.9 "không tái ký ⇒ lập QĐ thôi việc" | High | Job **không** sinh `Giam`; sinh khi áp dụng QĐ thôi việc (kể cả khi HĐ đã `HET_HAN`) và khi chấm dứt trực tiếp không có HĐ kế tiếp |
| Q-3E-03 | `TangMoi` / `TangLai` và "đang đóng" xác định thế nào | Medium | `TangMoi` khi `MaSoBHXH` rỗng; "đang đóng" = biến động gần nhất (khác `DaHuy`) là tăng hoặc điều chỉnh, hoặc `TrangThaiBaoHiem = DangDong` |
| Q-3E-04 | `TuThang` khi hiệu lực giữa tháng | Low | Theo 02: tháng hiệu lực; HR chỉnh khi kê khai |
| Q-3E-05 | Chống trùng biến động | Medium | Kiểm tra trong cùng giao dịch; index lọc tùy chọn |
| Q-3E-06 | Thời vụ "< 1 tháng" tính thế nào | Low | `NgayHetHan < NgayHieuLuc.AddMonths(1).AddDays(-1)` ⇒ không đóng |
| Q-3E-07 | HĐ kế tiếp đổi cả lương BH lẫn chức danh ⇒ mấy biến động | Medium | 2 biến động riêng (mỗi phương án một dòng) |
| Q-3E-08 | Định nghĩa "HĐ quá hạn" | High | HĐ `HET_HAN` không có HĐ kế tiếp `HIEU_LUC`, NV chưa nghỉ việc; thêm HĐ `HIEU_LUC` có ngày hết hạn đã qua (trước khi job chạy) |
| Q-3E-09 | Bỏ `vw_HopDongSapHetHan` và `hopDongSapHetHan` | Medium | Bỏ, dùng LINQ + `danhSachHopDong` có sẵn |
| Q-3E-10 | Nguồn ngưỡng cảnh báo | Low | HĐ: `HD_CANH_BAO_HET_HAN_NGAY`; chứng chỉ: `CHUNG_CHI_CANH_BAO_NGAY` |
| Q-3E-11 | Thứ tự và giới hạn mục Dashboard | Low | Quá hạn trước, rồi theo ngày hết hạn; tối đa 10 mục + liên kết "Xem tất cả" |
| Q-3E-12 | Thêm `hopDongId` vào `MucCanhBao` | Low | Có (nullable) |
| Q-3E-13 | Hành động "Đánh giá & tạo HĐ chính thức" | Medium | Chỉ người có `HOP_DONG.QUAN_LY`: mở form lập HĐ với `hopDongTruocId`; phần "đánh giá" để module sau |
| Q-3E-14 | NV thấy cảnh báo HĐ của chính mình | Low | Có, không kèm lương |
| Q-3E-15 | Thứ tự kích hoạt và hết hạn trong cùng lượt job | Low | Giữ thứ tự 02 §9: kích hoạt HĐ → phụ lục → hết hạn |
| Q-3E-16 | Xuất Excel: tên API, cột, quyền lương | Medium | Query `xuatDanhSachHopDong` theo khuôn NV; không xuất cột lương |
| Q-3E-17 | Xem biến động BH để UAT khi chưa có M BHXH | Medium | Hiển thị chỉ đọc trong tab lịch sử của chi tiết HĐ, hoặc đối chiếu bằng SQL |
