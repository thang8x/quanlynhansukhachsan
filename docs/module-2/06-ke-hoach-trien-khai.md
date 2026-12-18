# 06 – Kế hoạch triển khai (WBS) – Module 2

> Thiết kế: [02 nghiệp vụ](02-thiet-ke-nghiep-vu.md) · [03 CSDL](03-thiet-ke-csdl.md) · [04 API](04-thiet-ke-api.md) · [05 giao diện](05-thiet-ke-giao-dien.md) · Theo dõi: [TIEN_DO.md](TIEN_DO.md)
> Ước lượng tính theo **ngày công (d)** cho 1 lập trình viên full-stack, đã gồm unit test của task. Mỗi task đóng khi đạt *Tiêu chí xong* + `dotnet build`/`dotnet test`/`npm run build` xanh (CLAUDE.md quy tắc 4).

## 1. Nguyên tắc thực hiện
1. **Chiều dọc trong từng đợt**: DB/entity → service + test → GraphQL + test → `schema.graphql` → codegen → Vue UI (CLAUDE.md quy tắc 3).
2. Thay đổi entity: skill `ef-sql-sync` (migration + `/database/schema.sql`); giao diện: skill `win11-fluent-ui`; mọi file: skill `coding-conventions` (≤ 300 dòng, tiếng Việt không dấu, không hardcode, không `any`).
3. Một nhánh mỗi đợt từ `develop` (`feature/m2-2a-nen-tang`, `feature/m2-2b-ho-so`…); commit theo task khi người dùng yêu cầu; PR vào `develop` khi đợt đạt tiêu chí.
4. Ghi nhật ký vào [TIEN_DO.md](TIEN_DO.md) sau mỗi task (trạng thái, file chính, sai khác so với thiết kế, nợ kỹ thuật).

## 2. Sơ đồ phụ thuộc task

```mermaid
flowchart LR
    subgraph A[2A Nền tảng]
        B2A4[B2A.4 Hạ tầng chung] --> B2A1[B2A.1 Tỉnh thành & danh mục]
        B2A2[B2A.2 Seed tổ chức] --> B2A3[B2A.3 API tổ chức]
        F2A1[F2A.1 Component Win11] --> F2A2[F2A.2 UI danh mục]
        F2A4[F2A.4 Codegen, upload, menu] --> F2A2
        F2A1 --> F2A3[F2A.3 UI tổ chức]
        B2A1 --> F2A2
        B2A3 --> F2A3
    end
    subgraph B[2B Hồ sơ NV]
        B2B1[B2B.1 Phạm vi + claim] --> B2B2[B2B.2 Đọc NV + che]
        B2B2 --> B2B3[B2B.3 Ghi NV] --> B2B4[B2B.4 Chứng chỉ, tài liệu]
        B2B2 --> B2B5[B2B.5 Hồ sơ của tôi]
        B2B4 --> B2B6[B2B.6 Test phạm vi]
        B2B5 --> B2B6
        B2B6 --> F2B1[F2B.1 Danh sách] --> F2B2[F2B.2 Chi tiết] --> F2B3[F2B.3 Tạo trực tiếp]
        F2B2 --> F2B4[F2B.4 Hồ sơ của tôi]
        F2B3 --> F2B5[F2B.5 Menu, guard]
    end
    subgraph C[2C Tài khoản]
        B2C1[B2C.1 Tài khoản] --> B2C4[B2C.4 Test]
        B2C2[B2C.2 Ma trận] --> B2C4
        B2C3[B2C.3 Nhật ký] --> B2C4
        B2C4 --> F2C1[F2C.1 UI tài khoản] --> F2C3[F2C.3 Menu]
        B2C4 --> F2C2[F2C.2 UI ma trận] --> F2C3
    end
    subgraph D[2D Quyết định]
        B2D1[B2D.1 Lập, ký, hủy] --> B2D2[B2D.2 Áp dụng] --> B2D3[B2D.3 Job + tiện ích]
        B2D1 --> B2D4[B2D.4 Chức vụ, nhiệm kỳ, scan]
        B2D3 --> B2D5[B2D.5 Test]
        B2D4 --> B2D5
        B2D5 --> F2D1[F2D.1 UI QĐ] --> F2D2[F2D.2 Điều chuyển, timeline] --> F2D3[F2D.3 Gợi ý vai trò]
    end
    subgraph E[2E Tuyển dụng]
        B2E1[B2E.1 Entity, migration] --> B2E2[B2E.2 Máy trạng thái]
        B2E2 --> B2E3[B2E.3 Phiếu] --> B2E4[B2E.4 Hồ sơ, PV] --> B2E5[B2E.5 Đề nghị] --> B2E6[B2E.6 Tiếp nhận] --> B2E7[B2E.7 Ẩn danh, báo cáo]
        B2E3 --> F2E1[F2E.1 UI phiếu]
        B2E4 --> F2E2[F2E.2 UI hồ sơ, kanban] --> F2E3[F2E.3 UI phỏng vấn]
        B2E6 --> F2E4[F2E.4 UI đề nghị, tiếp nhận]
        B2E7 --> F2E5[F2E.5 UI báo cáo, menu]
    end
    subgraph F[2F Hoàn thiện]
        B2F1[B2F.1 Dashboard] --> F2F1[F2F.1 UI Dashboard]
        B2F2[B2F.2 Seed 50 NV + demo] --> T2F2[T2F.2 E2E]
        T2F1[T2F.1 Dựng Playwright] --> T2F2 --> T2F3[T2F.3 UAT]
        B2F3[B2F.3 Hiệu năng, tài liệu CSDL] --> T2F3
    end
    A --> B --> C --> D --> E --> F
```

## 3. WBS chi tiết

### Đợt 2A – Nền tảng (lát cắt 2.0, 2.1, 2.2) · ~13d
| Task | Nội dung | File / đầu ra chính | Tiêu chí xong | Ước lượng |
|---|---|---|---|---|
| B2A.4 | Hạ tầng chung: `IMaTuSinhService` (D7), khung **máy trạng thái** Domain (`MayTrangThai<TTrangThai, THanhDong>` – D10), `ChuoiTiengViet.BoDau()`, `IThamSoService` đọc `ThamSoHeThong` theo ngày hiệu lực, `ILuuTruTep` (thư mục cấu hình) + endpoint `GET /tep/{loai}/{id}`, bật scalar `Upload` | `Application/Common/*`, `Infrastructure/LuuTru/LuuTruTepCucBo.cs`, `Api/Endpoints/TepEndpoints.cs` | Test sinh mã song song không trùng; test bỏ dấu; test tham số theo ngày; endpoint trả 403 khi thiếu quyền | 2d |
| B2A.1 | `TinhThanh` + 4 cột NV + tham số tệp/chứng chỉ – migration `ThemTinhThanh`; GraphQL danh mục & tỉnh thành ([04 §3](04-thiet-ke-api.md#3-danh-mục--tỉnh-thành-20)); DataLoader danh mục, tỉnh thành | `Domain/Entities/DanhMuc/TinhThanh.cs`, `Seed/DuLieuTinhThanh.cs`, `Application/Services/DanhMuc/*`, `GraphQL/Queries/DanhMucQueries.cs`, `Mutations/DanhMucMutations.cs` | 63 bản ghi seed khớp [03 §4.1](03-thiet-ke-csdl.md#41-tỉnh-thành--63-bản-ghi-themtinhthanh); FR-DM-01…05 có test; `schema.sql` cập nhật | 2d |
| B2A.2 | Seed bộ phận / chức danh / cấp bậc – migration `ThemToChucMacDinh` | `Seed/ToChucMacDinh.cs` | 23 / 27 / 6 bản ghi; test cây không vòng, chức danh gắn đúng bộ phận | 1d |
| B2A.3 | API tổ chức: cây/danh sách bộ phận, chức danh (gồm tổ tiên), cấp bậc, chức vụ; tạo/sửa/ngừng; BR-04…07; che khung lương | `Application/Services/ToChuc/*`, `GraphQL/*/ToChuc*.cs` | FR-TC-01…06 có test service + GraphQL (quyền, lỗi); `schema.graphql` xuất lại | 2d |
| F2A.1 | 6 component `WinComboBox`, `WinDatePicker`, `WinTabs`, `WinDrawer`, `WinTreeView`, `WinFileUpload` + trang demo dev | `components/ui/*` | Dùng được bằng bàn phím, light/dark, ≤ 300 dòng/file; thêm vào `components/ui/index.ts` | 3d |
| F2A.4 | Codegen operation danh mục & tổ chức; `apollo-upload-client` vào link chain (giữ `errorLink → authLink` của Module 0); bổ sung mã lỗi M2 vào `utils/loi.ts` | `graphql/danhMuc.ts`, `graphql/toChuc.ts`, `plugins/apollo.ts`, `utils/loi.ts` | `npm run codegen` + `npm run build` xanh; upload thử qua trang demo | 0,5d |
| F2A.2 | Màn hình Danh mục + tab Tỉnh thành; composable `useDanhMuc`, `useTinhThanh` (cache Apollo) | `views/he-thong/DanhMucView.vue`, `composables/useDanhMuc.ts`, `useTinhThanh.ts` | Wireframe [05 §3.5](05-thiet-ke-giao-dien.md#35-danh-mục--tỉnh-thành-2a); menu *Danh mục* sẵn sàng | 1d |
| F2A.3 | Màn hình Tổ chức: cây bộ phận, drawer sửa, tab chức danh, cấp bậc, chức vụ | `views/nhan-su/ToChucView.vue`, `components/to-chuc/*` | Wireframe [05 §3.1](05-thiet-ke-giao-dien.md#31-tổ-chức--cây-bộ-phận-2a); menu *Tổ chức* sẵn sàng | 1,5d |

### Đợt 2B – Hồ sơ nhân viên (2.3, 2.4, 2.6, 2.7) · ~15,5d
| Task | Nội dung | File / đầu ra chính | Tiêu chí xong | Ước lượng |
|---|---|---|---|---|
| B2B.1 | Claim `nhan_vien`, `ICurrentUser.NhanVienId` (D12); `IPhamViDuLieuService` + `LocTheoPhamVi` gồm bộ phận con (D3, BR-12) | `JwtTokenService.cs`, `HttpCurrentUser.cs`, `Application/Services/PhanQuyen/IPhamViDuLieuService.cs` | Test 3 phạm vi × có/không liên kết; token có claim | 1,5d |
| B2B.2 | Đọc NV: `danhSachNhanVien` (cursor, filter, sort, `timKiem` không dấu), `chiTietNhanVien`, `lichSuCongTac`; middleware **che trường** (D4); DataLoader | `Application/Services/NhanVien/NhanVienTruyVanService.cs`, `GraphQL/Types/NhanVienType.cs` | FR-NV-01, 03, 08, FR-PV-01/02 có test; 500 NV < 1s (đo trên SQL Server dev) | 2,5d |
| B2B.3 | Ghi NV: `taoNhanVien`, `capNhatNhanVien` theo tab (BR-02, 03, 06, 08, 09), ảnh đại diện, người phụ thuộc | `NhanVienGhiService.cs`, `NguoiPhuThuocService.cs` | FR-NV-04…07 có test; audit ghi lý do khởi tạo | 2,5d |
| B2B.4 | Chứng chỉ, tài liệu (upload qua `ILuuTruTep`), `chungChiSapHetHan`; xuất Excel danh sách (S) | `ChungChiService.cs`, `TaiLieuService.cs`, `XuatNhanVienService.cs` | FR-NV-09…11, FR-NV-02 có test; tệp sai đuôi bị chặn | 2d |
| B2B.5 | `hoSoCuaToi`, `capNhatHoSoCuaToi` (BR-13) | `HoSoCuaToiService.cs` | FR-CN-01/02 có test | 0,5d |
| B2B.6 | Test tích hợp phạm vi cho 6 tài khoản demo; xuất `schema.graphql` | `tests/.../Api/NhanVienGraphQLTests.cs` | Ma trận [07 §4](07-ke-hoach-kiem-thu.md#4-ma-trận-tài-khoản-demo--chức-năng--phạm-vi) phần NV xanh | 0,5d |
| F2B.1 | Danh sách NV: bộ lọc (query string), tìm, phân trang, badge, mobile dạng thẻ | `views/nhan-su/NhanVienView.vue`, `components/nhan-vien/BangNhanVien.vue`, `BoLocNhanVien.vue`, `composables/useDanhSachNhanVien.ts` | Wireframe [05 §3.2](05-thiet-ke-giao-dien.md#32-danh-sách-nhân-viên-2b) | 1,5d |
| F2B.2 | Chi tiết NV: header, 10 tab, sửa theo tab, xử lý `DU_LIEU_DA_THAY_DOI` | `views/nhan-su/ChiTietNhanVienView.vue`, `components/nhan-vien/Tab*.vue` | Wireframe [05 §3.3](05-thiet-ke-giao-dien.md#33-chi-tiết-nhân-viên-2b-2d) | 2d |
| F2B.3 | Wizard tạo trực tiếp; UI người phụ thuộc, chứng chỉ, tài liệu | `views/nhan-su/TaoNhanVienView.vue`, `components/nhan-vien/FormNhanVienBuoc*.vue` | Wireframe [05 §3.4](05-thiet-ke-giao-dien.md#34-form-nhân-viên--tạo-trực-tiếp-2b); zod schema chung với form sửa | 1,5d |
| F2B.4 | Hồ sơ của tôi + drawer cập nhật liên hệ | `views/ca-nhan/HoSoCuaToiView.vue` | [05 §3.9](05-thiet-ke-giao-dien.md#39-hồ-sơ-của-tôi-2b) | 0,5d |
| F2B.5 | Registry: *Nhân viên*, *Hồ sơ của tôi* sẵn sàng; route chi tiết/tạo dùng chung `dieuKien`; InfoBar chưa liên kết hồ sơ | `config/menu.ts`, `router/index.ts` | Ma trận menu Module 0 vẫn đúng | 0,5d |

### Đợt 2C – Tài khoản & phân quyền (2.9) · ~7,25d
| Task | Nội dung | File / đầu ra chính | Tiêu chí xong | Ước lượng |
|---|---|---|---|---|
| B2C.1 | Tài khoản: danh sách, tạo (mật khẩu tạm), cập nhật, khóa/mở (thu hồi token), đặt lại MK, gán vai trò (BR-17, 18) | `Infrastructure/Identity/TaiKhoanService.cs`, `GraphQL/*/TaiKhoan*.cs` | FR-TK-01…05 có test | 2d |
| B2C.2 | Vai trò & ma trận: CRUD vai trò tùy biến, `maTranQuyen`, `capNhatQuyenVaiTro` (diff + audit, bảo vệ quyền Admin) | `VaiTroService.cs` | FR-TK-06/07 có test; đổi ma trận → token kế tiếp mang quyền mới | 1,5d |
| B2C.3 | `nhatKyDangNhap` (cursor, lọc) | `NhatKyDangNhapQueries.cs` | FR-TK-08 có test | 0,5d |
| B2C.4 | Test GraphQL quyền + xuất schema | `tests/.../Api/TaiKhoanGraphQLTests.cs` | Toàn bộ xanh | 0,5d |
| F2C.1 | Màn hình tài khoản, drawer, dialog mật khẩu tạm một lần, tab nhật ký | `views/he-thong/TaiKhoanView.vue`, `components/tai-khoan/*` | [05 §3.7](05-thiet-ke-giao-dien.md#37-tài-khoản--ma-trận-quyền-2c) | 1,5d |
| F2C.2 | Ma trận quyền (nhóm theo phân hệ, chọn phạm vi, lưu theo lô, cảnh báo rời trang) | `views/he-thong/VaiTroView.vue`, `components/tai-khoan/MaTranQuyen.vue` | Quyền bảo vệ hiển thị khóa | 1d |
| F2C.3 | Menu *Tài khoản*, *Vai trò & phân quyền* sẵn sàng | `config/menu.ts` | – | 0,25d |

### Đợt 2D – Quyết định nhân sự (2.5, 2.10) · ~10d
| Task | Nội dung | File / đầu ra chính | Tiêu chí xong | Ước lượng |
|---|---|---|---|---|
| B2D.1 | Máy trạng thái QĐ; lập/sửa (theo loại, kiểm tra trường theo loại), ký, hủy; từ chối `ThayDoiLuong` | `Domain/QuyetDinh/MayTrangThaiQuyetDinh.cs`, `Application/Services/QuyetDinh/QuyetDinhService.cs` | FR-QD-01…03, 05 có test | 2d |
| B2D.2 | Áp dụng QĐ – transaction ([02 §7.2](02-thiet-ke-nghiep-vu.md#72-áp-dụng-quyết-định--một-transaction-fr-qd-04)): tiếp nhận, điều chuyển, bổ nhiệm (cập nhật trưởng BP), miễn nhiệm, thôi việc (vô hiệu TK, thu hồi token, đóng nhiệm kỳ), khen thưởng/kỷ luật | `ApDungQuyetDinhService.cs` | FR-QD-04, 07; BR-14…16 có test từng loại; rollback khi lỗi | 2,5d |
| B2D.3 | Job áp dụng tự động 00:15; `dieuChuyenNhanVien`, `choNghiViec` | `Infrastructure/Jobs/ApDungQuyetDinhJob.cs` | FR-QD-06; job lỗi một QĐ không dừng lô | 1d |
| B2D.4 | Chức vụ (`taoChucVu`, sửa), `nhiemKyChucVu`, `quyetDinhCuaToi`, upload bản scan | `ChucVuService.cs` | FR-QD-08/09 có test | 1d |
| B2D.5 | Test GraphQL + xuất schema | `tests/.../Api/QuyetDinhGraphQLTests.cs` | Xanh | 0,5d |
| F2D.1 | Danh sách QĐ (tab trạng thái), chi tiết, dialog ký, áp dụng, hủy | `views/nhan-su/QuyetDinhView.vue`, `ChiTietQuyetDinhView.vue`, `components/quyet-dinh/*` | [05 §3.6](05-thiet-ke-giao-dien.md#36-quyết-định-nhân-sự-2d) | 1,5d |
| F2D.2 | Drawer điều chuyển / cho nghỉ việc từ hồ sơ NV; timeline lịch sử công tác, tab chức vụ; nút *Lập QĐ bổ nhiệm* ở Tổ chức | `components/nhan-vien/TimelineCongTac.vue`, `components/quyet-dinh/FormQuyetDinh.vue` | Luồng từ hồ sơ NV → QĐ nháp → ký → áp dụng chạy trọn | 1d |
| F2D.3 | InfoBar gợi ý gán vai trò TBP sau bổ nhiệm; menu *Quyết định* sẵn sàng | – | – | 0,5d |

### Đợt 2E – Tuyển dụng & tiếp nhận (2.11) · ~19,5d
| Task | Nội dung | File / đầu ra chính | Tiêu chí xong | Ước lượng |
|---|---|---|---|---|
| B2E.1 | 8 entity + `NhanVien.HoSoTuyenDungId`, enum, migration `ThemTuyenDung` (quyền 45–48 + ma trận, danh mục 8–10, tham số, `vw_TienDoTuyenDung` qua `DinhNghiaView`) | `Domain/Entities/TuyenDung/*`, `Configurations/TuyenDung*.cs`, `Data/DinhNghiaView.cs` | Migration chạy SQL Server + `SqliteTestHost` tạo view; `schema.sql` cập nhật | 2d |
| B2E.2 | Máy trạng thái phiếu / hồ sơ / đề nghị (Domain) + `hanhDongDuocPhep` | `Domain/TuyenDung/MayTrangThai*.cs` | Test **toàn bộ** cặp (trạng thái × hành động) hợp lệ / không hợp lệ | 1d |
| B2E.3 | Phiếu nhu cầu: tạo/sửa/gửi/thẩm định/duyệt/từ chối/trả lại/tạm dừng/mở lại/đóng/hủy; thông tin thẩm định; `IQuyTrinhDuyetTuyenDung` (§11.2 #9) | `Application/Services/TuyenDung/PhieuNhuCauService.cs` | FR-TD-01…04, BR-19, 20 có test | 2d |
| B2E.4 | Hồ sơ: tạo/sửa (đồng ý dữ liệu), `kiemTraTrungUngVien`, chuyển trạng thái, sao chép, tệp, phỏng vấn (lịch, hủy, ghi kết quả theo tiêu chí, `lichPhongVanCuaToi`) | `HoSoTuyenDungService.cs`, `PhongVanService.cs` | FR-TD-05…07, 14, 17; BR-21, 22 có test | 3d |
| B2E.5 | Đề nghị: tạo, gửi (tính `CanDuyet`), duyệt/trả lại (GM), hủy, ghi nhận phản hồi; `capNhatThongTinNhanViec` | `DeNghiTuyenDungService.cs` | FR-TD-08…10; BR-23 có test | 1,5d |
| B2E.6 | **Tiếp nhận** (NV mới + tái tuyển) và **hủy tiếp nhận** – một transaction, `RowVersion` phiếu | `TiepNhanService.cs` | FR-TD-11…13; BR-24, 25, 27; test rollback, test tiếp nhận đồng thời vượt số lượng | 2,5d |
| B2E.7 | Job ẩn danh 01:00 + `anDanhHoSoTuyenDung`; `baoCaoTuyenDung` (đọc view); thêm `TUYEN_DUNG.DUYET` vào chế độ hàng chờ Dashboard | `Infrastructure/Jobs/AnDanhHoSoTuyenDungJob.cs`, `BaoCaoTuyenDungService.cs`, `DashboardService.cs` | FR-TD-15, 16; BR-26 có test | 1,5d |
| F2E.1 | Tab Phiếu nhu cầu, form, chi tiết + thẩm định/duyệt theo `hanhDongDuocPhep`, timeline lịch sử | `views/nhan-su/TuyenDungView.vue`, `ChiTietPhieuView.vue`, `components/tuyen-dung/BangPhieuNhuCau.vue`, `FormPhieuNhuCau.vue` | [05 §3.8](05-thiet-ke-giao-dien.md#38-tuyển-dụng-2e) | 1,5d |
| F2E.2 | Hồ sơ ứng viên: bảng + kanban (kéo-thả + bàn phím), form hồ sơ, cảnh báo trùng | `components/tuyen-dung/KanbanHoSo.vue`, `TheHoSo.vue`, `FormHoSo.vue` | Kéo sang cột không hợp lệ bị chặn | 1,5d |
| F2E.3 | Chi tiết hồ sơ: tab phỏng vấn (lịch, chấm điểm tiêu chí), tệp, lịch sử; trang *Lịch phỏng vấn của tôi* | `views/nhan-su/ChiTietHoSoView.vue`, `views/ca-nhan/PhongVanCuaToiView.vue` | Người phỏng vấn chỉ thấy phần được phép (không có *thông tin nhận việc*) | 1d |
| F2E.4 | Đề nghị (form, trạng thái duyệt), thông tin nhận việc, **drawer Tiếp nhận** + dialog kết quả (mở hồ sơ NV, QĐ, tạo/mở lại tài khoản) | `components/tuyen-dung/FormDeNghi.vue`, `TiepNhanDrawer.vue` | Nút *Tiếp nhận* chỉ bật khi đủ trường; tái tuyển hiện cảnh báo | 1,5d |
| F2E.5 | Báo cáo tuyển dụng (phễu, thời gian tuyển, theo nguồn); menu *Tuyển dụng*, *Lịch phỏng vấn* | `components/tuyen-dung/BaoCaoTuyenDung.vue`, `config/menu.ts` | Theo skill `dataviz` cho biểu đồ | 0,5d |

### Đợt 2F – Hoàn thiện & nghiệm thu (2.8) · ~8d
| Task | Nội dung | File / đầu ra chính | Tiêu chí xong | Ước lượng |
|---|---|---|---|---|
| B2F.1 | Dashboard dữ liệu thật: `vw_KpiNhanSu` + migration, `kpiNhanSu` theo phạm vi, cảnh báo chứng chỉ, mục hàng chờ QĐ/phiếu/đề nghị | `DashboardService.cs` (thay các `TODO(M2)`) | FR-DB-01…03 có test; số liệu khớp truy vấn kiểm chứng | 1,5d |
| B2F.2 | Seed Development: 50+ NV, QĐ bổ nhiệm TBP mẫu, liên kết tài khoản demo (FR-TK-09), phiếu & hồ sơ mẫu | `Infrastructure/Data/Seed/DuLieuMauM2.cs`, `DbInitializer.cs` | Idempotent; `tbp.demo` thấy chip bộ phận; đóng nợ kỹ thuật B6 Module 0 | 1d |
| B2F.3 | Đo NFR-01/02 trên SQL Server dev, bổ sung index nếu cần; THIET_KE_CSDL.md v2.1; rà `schema.sql` | `docs/THIET_KE_CSDL.md` | Số đo ghi vào TIEN_DO | 0,5d |
| F2F.1 | Khối KPI, Cơ cấu nhân sự, Cảnh báo (chứng chỉ) hiển thị dữ liệu thật; hàng chờ mục mới có liên kết | `components/dashboard/*` | Không còn EmptyState "chưa triển khai" ở khối KPI | 1d |
| T2F.1 | Dựng **Playwright**: `@playwright/test`, config (baseURL Vite, khởi động API + Vite), fixture đăng nhập theo tài khoản demo, job CI | `frontend/e2e/`, `playwright.config.ts`, `.github/workflows/ci.yml` | Chạy được `npx playwright test` cục bộ và trên CI | 1d |
| T2F.2 | Viết & chạy kịch bản E2E ([07 §3](07-ke-hoach-kiem-thu.md#3-kịch-bản-e2e-playwright)) | `frontend/e2e/m2/*.spec.ts` | Toàn bộ xanh 3 lần liên tiếp | 2d |
| T2F.3 | UAT với HR theo checklist, sửa lỗi, biên bản; cập nhật ROADMAP & TIEN_DO; HR xác nhận §11.2 #9–#13 | Biên bản trong TIEN_DO | DoD [README §6](README.md#6-definition-of-done--module-2) đạt | 1d |

## 4. Tổng hợp & lịch dự kiến

| Đợt | BE | FE | Kiểm thử | Tổng |
|---|---|---|---|---|
| 2A | 7d | 6d | – | 13d |
| 2B | 9,5d | 6d | – | 15,5d |
| 2C | 4,5d | 2,75d | – | 7,25d |
| 2D | 7d | 3d | – | 10d |
| 2E | 13,5d | 6d | – | 19,5d |
| 2F | 3d | 1d | 4d | 8d |
| **Cộng** | **44,5d** | **24,75d** | **4d** | **≈ 73 ngày công** (+15% dự phòng ≈ 84d) |

```mermaid
gantt
    title Module 2 – lịch dự kiến (1 người, ngày làm việc)
    dateFormat YYYY-MM-DD
    excludes weekends
    section Nền tảng
    2A Danh mục, tỉnh thành, tổ chức      :a, 2026-12-21, 13d
    section Hồ sơ
    2B Hồ sơ NV, phạm vi                  :b, after a, 16d
    section Quản trị
    2C Tài khoản, ma trận quyền           :c, after b, 8d
    2D Quyết định nhân sự                 :d, after c, 10d
    section Tuyển dụng
    2E Tuyển dụng & tiếp nhận             :e, after d, 20d
    section Hoàn thiện
    2F Dashboard, seed, E2E, UAT          :f, after e, 8d
```
> Lịch chỉ là ước lượng ban đầu (chưa trừ ngày lễ Tết Nguyên đán 2027) – cập nhật lại sau đợt 2A dựa trên tốc độ thực tế.

## 5. Mốc kiểm soát (quality gate)

| Mốc | Điều kiện qua cổng | Người xác nhận |
|---|---|---|
| G1 – hết 2A | Seed tỉnh thành đã rà; component Win11 qua review UI | HR (danh mục), người dùng (UI) |
| G2 – hết 2B | TBP chỉ thấy bộ phận mình; che CCCD đúng; 500 NV < 1s | Người dùng |
| G3 – hết 2D | Bổ nhiệm TBP / thôi việc qua QĐ chạy trọn, không sửa thẳng NV | HR |
| G4 – hết 2E | Trọn quy trình tuyển dụng → tiếp nhận (gồm tái tuyển, hủy tiếp nhận) | HR, GM |
| G5 – hết 2F | E2E xanh, UAT ký, §11.2 #9–#13 được HR xác nhận | HR, người dùng |
