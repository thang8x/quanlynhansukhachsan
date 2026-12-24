# HANDOFF — Module 3 / Đợt 3A (Nền tảng hợp đồng)

## Trạng thái hiện tại

- Nhánh `develop`. Không commit/push, không hoàn tác thay đổi M2 có sẵn trong working tree.
- **Đợt 3A xong ở mức code** (B3A.1–B3A.3, F3A.1–F3A.2); chi tiết, sai khác và nợ kỹ thuật tại [TIEN_DO M3](../docs/module-3/TIEN_DO.md).
- Backend: enum M3, entity `ThongTinDonVi`/`LuongToiThieuVung`/`NguoiKyDaiDien`, seed phụ cấp/tham số `HD_*`/quyền 49–51/lương tối thiểu vùng, migration `ThemNenTangHopDong`, `MayTrangThaiHopDong`, service `Services/HopDongLaoDong/*`, GraphQL `CauHinhHopDongQueries/Mutations`.
- Frontend: màn `/nhan-su/hop-dong/cau-hinh` (4 tab) + 4 trang form (`views/hop-dong/`, route trong `router/routeHopDong.ts`), i18n `hopDong` vi/en/fr, mã E0012, E6001, E6028–E6034, N6014–N6020, Q6009, Q6011, Q6012.

## Kiểm chứng đã chạy

- `dotnet build`: 0 cảnh báo · `dotnet test`: 338/338 · `has-pending-model-changes`: sạch.
- Đã sinh `database/schema.sql`, `database/init_schema.sql`, `backend/schema.graphql`; migration đã áp lên DB dev `HotelHR_Dev` (sao lưu trước khi áp).
- `npm run codegen` · `vue-tsc -b` sạch · `npm test` 101/101 · `npm run build` đạt (cảnh báo chunk lớn có sẵn).
- Lưu ý Windows: chạy `npm test` từ đường dẫn `D:\` viết hoa, nếu không Vitest báo "reading 'config'".

## Việc còn lại

1. Khởi động lại API rồi thử UI thật màn Cấu hình hợp đồng.
2. Chốt NK-M3-06, NK-M3-07 với người dùng/HR.
3. Bắt đầu đợt 3B.

## Lịch sử

Danh sách file ở lần bàn giao trước được giữ phía dưới để tham khảo; không dùng như danh sách diff hiện tại.

## File đã sửa ở lần bàn giao trước (lịch sử, 58 tracked)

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

## File mới ở lần bàn giao trước (lịch sử, 160 untracked)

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