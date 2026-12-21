# HANDOFF — Module 2 → GitHub Copilot

## Task hiện tại

Bàn giao công việc Module 2 (Hồ sơ nhân viên, Bộ phận & Tuyển dụng). Yêu cầu hiện tại là dừng triển khai tính năng mới và chuyển trạng thái cho Copilot. Không commit, push, xóa hoặc hoàn tác thay đổi.

Không thấy mã issue hoặc task cụ thể trong tài liệu handoff trước đó (cả `TASK.md` và `HANDOFF.md` khi bắt đầu đều rỗng). Phạm vi dưới đây được nhận diện từ tài liệu và nội dung working tree, không phải xác nhận mới từ người dùng.

## Tiến độ thực tế

- Nhánh `develop`, tracking `origin/develop`.
- Git ghi nhận 58 file tracked đã sửa (diff: 6,478 additions / 368 deletions) và 160 file untracked; không có staged changes. Các thay đổi đã tồn tại trước khi cập nhật tài liệu bàn giao. Giữ nguyên tất cả; không suy luận chủ sở hữu.
- Nhật ký `docs/module-2/TIEN_DO.md` ghi **46/53 task**; thiết kế và các đợt 2A–2E được đánh dấu hoàn tất; đợt 2F chưa bắt đầu.
- Phần nổi bật đã có trong working tree: backend/domain/migration/GraphQL cho tuyển dụng và quyết định, giao diện tuyển dụng/quyết định, tài liệu và các test tương ứng. Đây là trạng thái file; chưa xác nhận toàn bộ bằng build/test trong lượt bàn giao.
- `frontend/src/views/nhan-su/ToChucView.vue` được gắn thẻ trong yêu cầu nhưng không modified theo Git.
- Không có test/build chạy trong lượt bàn giao này.

## Những phần đã hoàn thành (theo nhật ký dự án)

- B2D.1–B2D.5, F2D.1–F2D.3: quyết định nhân sự, áp dụng quyết định, UI và test.
- B2E.1–B2E.7, F2E.1–F2E.5: backend và frontend quy trình tuyển dụng/tiếp nhận.
- Migrations/schema, GraphQL schema và test backend/frontend có cập nhật theo ghi nhận tại `docs/module-2/TIEN_DO.md`.
- Đợt 2A–2C cũng được nhật ký đánh dấu hoàn tất.

## Những phần còn thiếu

Đợt 2F chưa bắt đầu:

- B2F.1: Dashboard dữ liệu thật.
- B2F.2: Seed 50 nhân viên và liên kết tài khoản demo.
- B2F.3: đo hiệu năng và cập nhật `THIET_KE_CSDL.md` v2.1.
- F2F.1: UI Dashboard dữ liệu thật.
- T2F.1: Playwright và CI.
- T2F.2: kịch bản E2E.
- T2F.3: UAT với HR và biên bản.

Ngoài ra, nhật ký còn ghi chưa kiểm tra UI 2E trên trình duyệt/backend thật, kéo-thả Kanban thực tế và giao diện sáng/tối; cổng G1 cần HR/pháp chế rà seed 63 tỉnh thành và seed tổ chức trước khi chạy trên DB dùng thật. Kiểm tra các ghi chú/nợ kỹ thuật NK-01, NK-05, NK-07–NK-12, NK-14–NK-17 trong `docs/module-2/TIEN_DO.md` trước khi đóng Module 2.

## Lỗi đang tồn tại / rủi ro

- Không quan sát thấy lỗi build/test mới trong lượt bàn giao; không chạy xác minh lại.
- Nhật ký ghi chưa có kiểm thử trình duyệt/backend thật cho FE 2E; chưa có Playwright/E2E và UAT Module 2.
- Nợ kỹ thuật/điểm chờ đã biết: xác nhận dữ liệu seed (NK-07), chuẩn i18n chưa đồng nhất (NK-12, NK-17), TODO liên quan M3/M4/M5 (NK-05, NK-14), concurrency SQL Server và các mục khác trong bảng nợ kỹ thuật. Đây là các ghi nhận từ tài liệu, cần kiểm tra lại trước khi xử lý.
- `git diff` có cảnh báo chuyển LF sang CRLF cho một số file. Chưa có bằng chứng đây là lỗi ứng dụng; tránh thay đổi định dạng ngoài phạm vi.

## Kiểm thử đã ghi nhận

Kết quả bên dưới là kết quả lịch sử được ghi trong `docs/module-2/TIEN_DO.md`, không được chạy lại trong lượt bàn giao:

- Backend đợt 2E: `dotnet build` — 0 cảnh báo; `dotnet test` — 284/284; kiểm tra pending model changes sạch; `backend/schema.graphql` đã xuất lại.
- Frontend đợt 2E: `npm run codegen`, `vue-tsc -b`, `npm run build` — đạt; `npm test` — 78/78; kiểm tra palette đã chạy.
- Chưa có kết quả Playwright/E2E, thử UI thực tế trên browser với backend thật, hoặc UAT cho toàn Module 2.

## Hành động tiếp theo Copilot cần thực hiện

1. Đọc lại `AGENTS.md`, `AI_WORKFLOW/TASK.md`, file này và `docs/module-2/TIEN_DO.md`; kiểm tra lại `git status --short --untracked-files=all` và diff mới nhất trước khi sửa bất kỳ mã nào.
2. Giữ nguyên toàn bộ thay đổi sẵn có; không commit/push/xóa/hoàn tác. Xác nhận với người dùng nếu phạm vi hiện tại khác Module 2 hoặc có thay đổi không rõ quyền sở hữu.
3. Nếu được giao tiếp tục Module 2, làm rõ ưu tiên 2F và cổng G1; sau đó thực hiện theo tài liệu kế hoạch `docs/module-2/06-ke-hoach-trien-khai.md`, bổ sung kiểm tra tự động và browser/E2E/UAT phù hợp.
4. Cập nhật `docs/module-2/TIEN_DO.md`, `TASK.md` và `HANDOFF.md` với kết quả kiểm thử thực tế sau mỗi phần việc; không đánh dấu hoàn tất nếu chưa kiểm chứng.

## File đã sửa (58 tracked)

`CLAUDE.md`

`backend/schema.graphql`

`backend/src/HotelHR.Api/Program.cs`, `backend/src/HotelHR.Api/appsettings.json`

`backend/src/HotelHR.Application/Common/IAppDbContext.cs`, `backend/src/HotelHR.Application/DependencyInjection.cs`, `backend/src/HotelHR.Application/Services/DanhMucChung/DanhMucService.cs`, `backend/src/HotelHR.Application/Services/Dashboard/DashboardModels.cs`, `backend/src/HotelHR.Application/Services/Dashboard/DashboardService.cs`, `backend/src/HotelHR.Application/Services/HoSoNhanVien/NhanVienGhiService.cs`, `backend/src/HotelHR.Application/Services/HoSoNhanVien/NhanVienTruyVanService.cs`, `backend/src/HotelHR.Application/Services/QuyetDinh/ApDungTheoLoai.cs`, `backend/src/HotelHR.Application/Services/TaiKhoan/IThuHoiTaiKhoanNhanVien.cs`

`backend/src/HotelHR.Domain/Common/DanhSachQuyen.cs`, `backend/src/HotelHR.Domain/Common/MaLoaiDanhMuc.cs`, `backend/src/HotelHR.Domain/Entities/NhanSu/NhanVien.cs`, `backend/src/HotelHR.Domain/Enums/LoaiThayDoiCongTac.cs`

`backend/src/HotelHR.Infrastructure/Data/AppDbContext.cs`, `backend/src/HotelHR.Infrastructure/Data/Configurations/NhanVienConfiguration.cs`, `backend/src/HotelHR.Infrastructure/Data/Migrations/AppDbContextModelSnapshot.cs`, `backend/src/HotelHR.Infrastructure/Data/Seed/DuLieuDanhMuc.cs`, `backend/src/HotelHR.Infrastructure/Data/Seed/ThamSoMacDinh.cs`, `backend/src/HotelHR.Infrastructure/Data/Seed/VaiTroMacDinh.cs`, `backend/src/HotelHR.Infrastructure/DependencyInjection.cs`, `backend/src/HotelHR.Infrastructure/Identity/ThuHoiTaiKhoanNhanVien.cs`

`backend/tests/HotelHR.Tests/Api/HotelHRApiFactory.cs`, `backend/tests/HotelHR.Tests/Common/SqliteTestHost.cs`, `backend/tests/HotelHR.Tests/Infrastructure/DanhMucServiceTests.cs`, `backend/tests/HotelHR.Tests/Infrastructure/QuyetDinhServiceTests.cs`

`database/README.md`, `database/init_schema.sql`, `database/schema.sql`

`docs/ROADMAP.md`, `docs/module-2/01-dac-ta-yeu-cau.md`, `docs/module-2/02-thiet-ke-nghiep-vu.md`, `docs/module-2/03-thiet-ke-csdl.md`, `docs/module-2/04-thiet-ke-api.md`, `docs/module-2/05-thiet-ke-giao-dien.md`, `docs/module-2/README.md`, `docs/module-2/TIEN_DO.md`

`frontend/package-lock.json`, `frontend/package.json`, `frontend/src/assets/main.css`, `frontend/src/components/dashboard/KhoiHangChoDuyet.vue`, `frontend/src/components/layout/AppTitleBar.vue`, `frontend/src/components/nhan-vien/TabLichSuCongTac.vue`, `frontend/src/components/to-chuc/TabChucVu.vue`, `frontend/src/components/ui/WinTextBox.vue`, `frontend/src/components/ui/index.ts`, `frontend/src/composables/useNhanVien.ts`, `frontend/src/config/menu.ts`, `frontend/src/graphql/generated/gql.ts`, `frontend/src/graphql/generated/graphql.ts`, `frontend/src/graphql/nhanVien.ts`, `frontend/src/main.ts`, `frontend/src/router/index.ts`, `frontend/src/utils/loi.ts`, `frontend/src/views/nhan-su/ChiTietNhanVienView.vue`

## File mới / untracked (160)

`AGENTS.md`, `AI_WORKFLOW/DECISIONS.md`, `AI_WORKFLOW/HANDOFF.md`, `AI_WORKFLOW/TASK.md`

`backend/src/HotelHR.Api/GraphQL/DataLoaders/TuyenDungDataLoaders.cs`, `backend/src/HotelHR.Api/GraphQL/Mutations/DeNghiTuyenDungMutations.cs`, `backend/src/HotelHR.Api/GraphQL/Mutations/HoSoTuyenDungMutations.cs`, `backend/src/HotelHR.Api/GraphQL/Mutations/PhieuNhuCauMutations.cs`, `backend/src/HotelHR.Api/GraphQL/Mutations/TiepNhanMutations.cs`, `backend/src/HotelHR.Api/GraphQL/Queries/HoSoTuyenDungQueries.cs`, `backend/src/HotelHR.Api/GraphQL/Queries/PhieuNhuCauQueries.cs`, `backend/src/HotelHR.Api/GraphQL/Types/DeNghiTuyenDungTypes.cs`, `backend/src/HotelHR.Api/GraphQL/Types/HoSoTuyenDungTypes.cs`, `backend/src/HotelHR.Api/GraphQL/Types/PhieuNhuCauTypes.cs`, `backend/src/HotelHR.Api/GraphQL/Types/TiepNhanTypes.cs`

`backend/src/HotelHR.Application/Services/TaiKhoan/ITenNguoiDungService.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/AnDanhHoSoTuyenDungService.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/BaoCaoTuyenDungService.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/DeNghiTuyenDungModels.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/DeNghiTuyenDungService.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/HoSoTuyenDungModels.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/HoSoTuyenDungService.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/HoSoTuyenDungTruyVanService.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/HuyTiepNhanService.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/KiemTraDeNghiTuyenDung.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/KiemTraHoSoTuyenDung.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/KiemTraPhieuNhuCau.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/KiemTraTiepNhan.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/KiemTraTrungUngVien.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/LichSuTuyenDung.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/MaLoiTuyenDung.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/PhieuNhuCauModels.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/PhieuNhuCauService.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/PhieuNhuCauTruyVanService.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/PhongVanService.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/QuyTrinhDuyetTuyenDung.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/TepHoSoTuyenDungService.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/TiepNhanModels.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/TiepNhanService.cs`, `backend/src/HotelHR.Application/Services/TuyenDung/TuyenDungOptions.cs`

`backend/src/HotelHR.Domain/Common/MayTrangThaiTuyenDung.cs`, `backend/src/HotelHR.Domain/Entities/TuyenDung/DeNghiTuyenDung.cs`, `backend/src/HotelHR.Domain/Entities/TuyenDung/HoSoTuyenDung.cs`, `backend/src/HotelHR.Domain/Entities/TuyenDung/HoSoTuyenDungChungChi.cs`, `backend/src/HotelHR.Domain/Entities/TuyenDung/HoSoTuyenDungTep.cs`, `backend/src/HotelHR.Domain/Entities/TuyenDung/LichSuXuLyTuyenDung.cs`, `backend/src/HotelHR.Domain/Entities/TuyenDung/PhieuNhuCauTuyenDung.cs`, `backend/src/HotelHR.Domain/Entities/TuyenDung/PhongVanDanhGia.cs`, `backend/src/HotelHR.Domain/Entities/TuyenDung/PhongVanUngVien.cs`, `backend/src/HotelHR.Domain/Entities/TuyenDung/TienDoTuyenDungView.cs`, `backend/src/HotelHR.Domain/Enums/HanhDongTuyenDung.cs`, `backend/src/HotelHR.Domain/Enums/HinhThucPhongVan.cs`, `backend/src/HotelHR.Domain/Enums/KetQuaPhongVan.cs`, `backend/src/HotelHR.Domain/Enums/KetQuaThamDinh.cs`, `backend/src/HotelHR.Domain/Enums/LyDoTuyenDung.cs`, `backend/src/HotelHR.Domain/Enums/TrangThaiDeNghi.cs`, `backend/src/HotelHR.Domain/Enums/TrangThaiHoSoTuyenDung.cs`, `backend/src/HotelHR.Domain/Enums/TrangThaiPhieuNhuCau.cs`, `backend/src/HotelHR.Domain/Enums/TrangThaiPhongVan.cs`

`backend/src/HotelHR.Infrastructure/Data/Configurations/TuyenDungConfiguration.cs`, `backend/src/HotelHR.Infrastructure/Data/DinhNghiaView.cs`, `backend/src/HotelHR.Infrastructure/Data/Migrations/20261221015819_ThemTuyenDung.Designer.cs`, `backend/src/HotelHR.Infrastructure/Data/Migrations/20261221015819_ThemTuyenDung.cs`, `backend/src/HotelHR.Infrastructure/Identity/TenNguoiDungService.cs`, `backend/src/HotelHR.Infrastructure/Jobs/AnDanhHoSoTuyenDungJob.cs`

`backend/tests/HotelHR.Tests/Api/QuyetDinhGraphQLTests.cs`, `backend/tests/HotelHR.Tests/Api/TuyenDungGraphQLTests.cs`, `backend/tests/HotelHR.Tests/Common/TaoCsdlTest.cs`, `backend/tests/HotelHR.Tests/Common/TuyenDungMau.cs`, `backend/tests/HotelHR.Tests/Domain/MayTrangThaiTuyenDungTests.cs`, `backend/tests/HotelHR.Tests/Infrastructure/AnDanhBaoCaoTuyenDungTests.cs`, `backend/tests/HotelHR.Tests/Infrastructure/DeNghiTuyenDungServiceTests.cs`, `backend/tests/HotelHR.Tests/Infrastructure/HoSoTuyenDungServiceTests.cs`, `backend/tests/HotelHR.Tests/Infrastructure/MoHinhTuyenDungTests.cs`, `backend/tests/HotelHR.Tests/Infrastructure/PhieuNhuCauServiceTests.cs`, `backend/tests/HotelHR.Tests/Infrastructure/TiepNhanServiceTests.cs`

`frontend/src/components/layout/ChonNgonNgu.vue`, `frontend/src/components/nhan-vien/TabChucVuNhanVien.vue`, `frontend/src/components/quyet-dinh/BangQuyetDinh.vue`, `frontend/src/components/quyet-dinh/DialogHuyQuyetDinh.vue`, `frontend/src/components/quyet-dinh/DialogKyQuyetDinh.vue`, `frontend/src/components/quyet-dinh/DrawerCongTacNhanVien.vue`, `frontend/src/components/quyet-dinh/FormQuyetDinh.vue`, `frontend/src/components/quyet-dinh/GoiYGanVaiTro.vue`, `frontend/src/components/quyet-dinh/ThanhHanhDongQuyetDinh.vue`, `frontend/src/components/quyet-dinh/TheThongTinQuyetDinh.vue`, `frontend/src/components/quyet-dinh/TruongTheoLoaiQuyetDinh.vue`

`frontend/src/components/tuyen-dung/BangHoSo.vue`, `frontend/src/components/tuyen-dung/BangPhieuNhuCau.vue`, `frontend/src/components/tuyen-dung/BaoCaoTuyenDung.vue`, `frontend/src/components/tuyen-dung/BieuDoThanh.vue`, `frontend/src/components/tuyen-dung/CanhBaoTrung.vue`, `frontend/src/components/tuyen-dung/ChonNhomPhieu.vue`, `frontend/src/components/tuyen-dung/DanhSachChungChiUngVien.vue`, `frontend/src/components/tuyen-dung/DeNghiChoDuyet.vue`, `frontend/src/components/tuyen-dung/DialogChamDiem.vue`, `frontend/src/components/tuyen-dung/DialogDatLich.vue`, `frontend/src/components/tuyen-dung/DialogKetQuaTiepNhan.vue`, `frontend/src/components/tuyen-dung/DialogKhongTuyen.vue`, `frontend/src/components/tuyen-dung/DialogYKien.vue`, `frontend/src/components/tuyen-dung/FormDeNghi.vue`, `frontend/src/components/tuyen-dung/FormHoSo.vue`, `frontend/src/components/tuyen-dung/FormPhieuNhuCau.vue`, `frontend/src/components/tuyen-dung/FormThongTinNhanViec.vue`, `frontend/src/components/tuyen-dung/GheTuyenDung.vue`, `frontend/src/components/tuyen-dung/HanhTrinhUngVien.vue`, `frontend/src/components/tuyen-dung/KanbanHoSo.vue`, `frontend/src/components/tuyen-dung/LichPhongVanCuaToi.vue`, `frontend/src/components/tuyen-dung/MenuChuyenSang.vue`, `frontend/src/components/tuyen-dung/TabDeNghi.vue`, `frontend/src/components/tuyen-dung/TabHoSoUngVien.vue`, `frontend/src/components/tuyen-dung/TabNhanViec.vue`, `frontend/src/components/tuyen-dung/TabPhongVan.vue`, `frontend/src/components/tuyen-dung/TabTepHoSo.vue`, `frontend/src/components/tuyen-dung/TabUngTuyen.vue`, `frontend/src/components/tuyen-dung/ThanhHanhDongHoSo.vue`, `frontend/src/components/tuyen-dung/ThanhHanhDongPhieu.vue`, `frontend/src/components/tuyen-dung/TheHoSo.vue`, `frontend/src/components/tuyen-dung/TheThamDinhPhieu.vue`, `frontend/src/components/tuyen-dung/TiepNhanDrawer.vue`, `frontend/src/components/tuyen-dung/TimelineXuLy.vue`

`frontend/src/components/ui/WinTextArea.vue`, `frontend/src/composables/useHoSoTuyenDung.ts`, `frontend/src/composables/useQuyTrinhTuyenDung.ts`, `frontend/src/composables/useQuyetDinh.ts`, `frontend/src/composables/useTuyenDung.ts`, `frontend/src/graphql/hoSoTuyenDung.ts`, `frontend/src/graphql/quyetDinh.ts`, `frontend/src/graphql/tuyenDung.ts`

`frontend/src/i18n/__tests__/i18n.spec.ts`, `frontend/src/i18n/index.ts`, `frontend/src/i18n/locales/en/chung.ts`, `frontend/src/i18n/locales/en/index.ts`, `frontend/src/i18n/locales/en/quyetDinh.ts`, `frontend/src/i18n/locales/en/thongBao.ts`, `frontend/src/i18n/locales/en/tuyenDung.ts`, `frontend/src/i18n/locales/fr/chung.ts`, `frontend/src/i18n/locales/fr/index.ts`, `frontend/src/i18n/locales/fr/quyetDinh.ts`, `frontend/src/i18n/locales/fr/thongBao.ts`, `frontend/src/i18n/locales/fr/tuyenDung.ts`, `frontend/src/i18n/locales/vi/chung.ts`, `frontend/src/i18n/locales/vi/index.ts`, `frontend/src/i18n/locales/vi/quyetDinh.ts`, `frontend/src/i18n/locales/vi/thongBao.ts`, `frontend/src/i18n/locales/vi/tuyenDung.ts`, `frontend/src/i18n/maThongBao.ts`

`frontend/src/utils/__tests__/formQuyetDinh.spec.ts`, `frontend/src/utils/__tests__/formTuyenDung.spec.ts`, `frontend/src/utils/__tests__/tuyenDung.spec.ts`, `frontend/src/utils/formHoSoTuyenDung.ts`, `frontend/src/utils/formPhieuNhuCau.ts`, `frontend/src/utils/formQuyetDinh.ts`, `frontend/src/utils/tuyenDung.ts`

`frontend/src/views/ca-nhan/PhongVanCuaToiView.vue`, `frontend/src/views/nhan-su/ChiTietHoSoView.vue`, `frontend/src/views/nhan-su/ChiTietPhieuView.vue`, `frontend/src/views/nhan-su/ChiTietQuyetDinhView.vue`, `frontend/src/views/nhan-su/QuyetDinhView.vue`, `frontend/src/views/nhan-su/TuyenDungView.vue`