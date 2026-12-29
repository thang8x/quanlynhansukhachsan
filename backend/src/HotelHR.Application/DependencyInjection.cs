using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.Dashboard;
using HotelHR.Application.Services.DanhMucChung;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.HopDongLaoDong.InVanBan;
using HotelHR.Application.Services.HopDongLaoDong.LuongApDung;
using HotelHR.Application.Services.HopDongLaoDong.PhuLuc;
using HotelHR.Application.Services.BangCongThang;
using HotelHR.Application.Services.CaLich;
using HotelHR.Application.Services.ChamCong;
using HotelHR.Application.Services.DinhBienMua;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.NghiPhep.CapPhep;
using HotelHR.Application.Services.NghiPhep.ChotKy;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Application.Services.NghiPhep.KyPhep;
using HotelHR.Application.Services.NghiPhep.NghiBu;
using HotelHR.Application.Services.NghiPhep.NghiViec;
using HotelHR.Application.Services.NghiPhep.SoDu;
using HotelHR.Application.Services.NghiPhep.TangCa;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.Luong;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Application.Services.QuyetDinh;
using HotelHR.Application.Services.ToChuc;
using HotelHR.Application.Services.TuyenDung;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Đăng ký service nghiệp vụ. Options (vd. <see cref="DashboardOptions"/>) được bind ở tầng Api;
    /// <see cref="IAppDbContext"/>, <see cref="ILuuTruTep"/> do Infrastructure cung cấp.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CanhBaoHetHan>();
        services.AddScoped<IDashboardService, DashboardService>();

        // Hạ tầng chung M2 (B2A.4)
        services.AddScoped<IMaTuSinhService, MaTuSinhService>();
        services.AddScoped<IThamSoService, ThamSoService>();
        services.AddScoped<IKiemTraTepService, KiemTraTepService>();
        services.AddScoped<INguonTep, NguonTepTaiLieu>();

        // Danh mục & tỉnh thành (B2A.1)
        services.AddScoped<IDanhMucService, DanhMucService>();
        services.AddScoped<ITinhThanhService, TinhThanhService>();

        // Tổ chức (B2A.3)
        services.AddScoped<IBoPhanService, BoPhanService>();
        services.AddScoped<IChucDanhService, ChucDanhService>();
        services.AddScoped<ICapBacService, CapBacService>();
        services.AddScoped<INhanVienTomTatService, NhanVienTomTatService>();

        // Hồ sơ nhân viên (2B)
        services.AddScoped<IPhamViDuLieuService, PhamViDuLieuService>();
        services.AddScoped<INhanVienTruyVanService, NhanVienTruyVanService>();
        services.AddScoped<IHoSoPhuTruyVanService, HoSoPhuTruyVanService>();
        services.AddScoped<ApDungTabNhanVien>();
        services.AddScoped<INhanVienGhiService, NhanVienGhiService>();
        services.AddScoped<INguoiPhuThuocService, NguoiPhuThuocService>();
        services.AddScoped<IAnhDaiDienService, AnhDaiDienService>();
        services.AddScoped<INguonTep, NguonTepAnhDaiDien>();
        services.AddScoped<IChungChiService, ChungChiService>();
        services.AddScoped<ITaiLieuService, TaiLieuService>();
        services.AddScoped<IXuatNhanVienService, XuatNhanVienService>();
        services.AddSingleton<KhoTepXuat>();
        services.AddScoped<INguonTep, NguonTepXuat>();

        // Quyết định nhân sự (2D)
        services.AddScoped<IChucVuService, ChucVuService>();
        services.AddScoped<KiemTraQuyetDinh>();
        services.AddScoped<IQuyetDinhService, QuyetDinhService>();
        services.AddScoped<ApDungTheoLoai>();
        services.AddScoped<IApDungQuyetDinhService, ApDungQuyetDinhService>();
        services.AddScoped<IQuyetDinhTruyVanService, QuyetDinhTruyVanService>();
        services.AddScoped<INguonTep, NguonTepQuyetDinh>();

        // Tuyển dụng (2E)
        services.AddScoped<LichSuTuyenDung>();
        services.AddScoped<IQuyTrinhDuyetTuyenDung, QuyTrinhDuyetTuyenDung>();
        services.AddScoped<KiemTraPhieuNhuCau>();
        services.AddScoped<IPhieuNhuCauService, PhieuNhuCauService>();
        services.AddScoped<IPhieuNhuCauTruyVanService, PhieuNhuCauTruyVanService>();
        services.AddScoped<IKiemTraTrungUngVien, KiemTraTrungUngVien>();
        services.AddScoped<KiemTraHoSoTuyenDung>();
        services.AddScoped<IHoSoTuyenDungService, HoSoTuyenDungService>();
        services.AddScoped<IHoSoTuyenDungTruyVanService, HoSoTuyenDungTruyVanService>();
        services.AddScoped<ITepHoSoTuyenDungService, TepHoSoTuyenDungService>();
        services.AddScoped<INguonTep, NguonTepHoSoTuyenDung>();
        services.AddScoped<IPhongVanService, PhongVanService>();
        services.AddScoped<KiemTraDeNghiTuyenDung>();
        services.AddScoped<IDeNghiTuyenDungService, DeNghiTuyenDungService>();
        services.AddScoped<KiemTraTiepNhan>();
        services.AddScoped<ITiepNhanService, TiepNhanService>();
        services.AddScoped<IHuyTiepNhanService, HuyTiepNhanService>();
        services.AddScoped<IAnDanhHoSoTuyenDungService, AnDanhHoSoTuyenDungService>();
        services.AddScoped<IBaoCaoTuyenDungService, BaoCaoTuyenDungService>();

        // Hợp đồng – nền tảng (3A)
        services.AddScoped<ILoaiPhuCapService, LoaiPhuCapService>();
        services.AddScoped<INguoiKyDaiDienService, NguoiKyDaiDienService>();
        services.AddScoped<IThongTinDonViService, ThongTinDonViService>();
        services.AddScoped<ILuongToiThieuVungService, LuongToiThieuVungService>();

        // Hợp đồng – vòng đời (3B)
        services.AddScoped<LichSuHopDong>();
        services.AddScoped<IHopDongService, HopDongService>();
        services.AddScoped<IGoiYHopDongService, GoiYHopDongService>();
        services.AddScoped<KiemTraHopDongCsdl>();
        services.AddScoped<IHopDongTruyVanService, HopDongTruyVanService>();
        services.AddScoped<IQuyTrinhHopDongService, QuyTrinhHopDongService>();

        // Hợp đồng – mẫu văn bản, in trình ký, xác nhận ký, kích hoạt (3C)
        services.AddScoped<PhanTichMauVanBan>();
        services.AddScoped<IMauVanBanService, MauVanBanService>();
        services.AddScoped<DuLieuTronHopDong>();
        services.AddScoped<IInVanBanService, InVanBanService>();
        services.AddScoped<KichHoatHopDong>();
        services.AddScoped<IKyHopDongService, KyHopDongService>();
        // Đợt 3D – phụ lục, lương áp dụng
        services.AddScoped<ILuongApDungService, LuongApDungService>();
        services.AddScoped<KiemTraPhuLuc>();
        services.AddScoped<SinhPhuLuc>();
        services.AddScoped<HuyPhuLucHopDong>();
        services.AddScoped<IPhuLucTruyVanService, PhuLucTruyVanService>();
        services.AddScoped<IPhuLucService, PhuLucService>();
        services.AddScoped<IQuyTrinhPhuLucService, QuyTrinhPhuLucService>();
        services.AddScoped<KichHoatPhuLuc>();
        services.AddScoped<IKyPhuLucService, KyPhuLucService>();
        services.AddScoped<PhuLucTuQuyetDinh>();
        services.AddScoped<IChamDutHopDongService, ChamDutHopDongService>();
        // Đợt 3E – hết hạn, biến động BHXH từ HĐ
        services.AddScoped<IHetHanHopDongService, HetHanHopDongService>();
        services.AddScoped<BienDongBaoHiemTuHopDong>();
        services.AddScoped<IXuatHopDongService, XuatHopDongService>();
        services.AddScoped<HopDongTuTuyenDung>();
        services.AddScoped<DuLieuTronPhuLuc>();
        services.AddScoped<IInPhuLucService, InPhuLucService>();
        services.AddScoped<INguonTep, NguonTepVanBanIn>();
        services.AddScoped<INguonTep, NguonTepMauVanBan>();
        services.AddScoped<INguonTep, NguonTepMauKhoiDau>();

        // Nghỉ phép & OT – nền tảng (4A). M5 thay ILichLamViecNguon bằng cài đặt đọc lịch phân ca.
        // M5 (5B, D-M5-02): nguồn lịch theo NV × ngày – bọc lịch quy ước M4.
        services.AddScoped<LichQuyUocService>();
        services.AddScoped<ILichLamViecNguon, LichPhanCaNguon>();
        // Ca & chấm công – Module 5 (đợt 5A)
        services.AddScoped<PhamViCaLich>();
        services.AddScoped<ICaService, CaService>();
        services.AddScoped<IMauXoayVongService, MauXoayVongService>();
        services.AddScoped<IKipService, KipService>();
        services.AddScoped<IDinhBienService, DinhBienService>();
        services.AddScoped<IMuaKinhDoanhService, MuaKinhDoanhService>();
        services.AddScoped<IKeHoachCongSuatService, KeHoachCongSuatService>();
        services.AddScoped<IDinhMucNangSuatService, DinhMucNangSuatService>();
        services.AddScoped<IDeXuatDinhBienService, DeXuatDinhBienService>();
        services.AddScoped<IHieuChinhDinhMucService, HieuChinhDinhMucService>();
        // Lịch làm việc (5B)
        services.AddScoped<PhamViLich>();
        services.AddScoped<NapRangBuocLich>();
        services.AddScoped<IPhanCaTuDongService, PhanCaTuDongService>();
        services.AddScoped<ILichLamViecTruyVanService, LichLamViecTruyVanService>();
        services.AddScoped<ILichLamViecService, LichLamViecService>();
        services.AddScoped<ILichHanhChinhService, LichHanhChinhService>();
        // Đổi ca (5B) – service đọc dùng chung cho service ghi.
        services.AddScoped<DoiCaTruyVanService>();
        services.AddScoped<IDoiCaTruyVanService>(sp => sp.GetRequiredService<DoiCaTruyVanService>());
        services.AddScoped<IDoiCaService, DoiCaService>();
        // Module 5 – chấm công (5C)
        services.AddScoped<NapNgayCong>();
        services.AddScoped<INgayCongService, NgayCongService>();
        services.AddScoped<INgayCongThayDoi, NgayCongThayDoi>();
        services.AddScoped<IGioThucTeNguon, GioThucTeNguon>();
        services.AddScoped<IGoiYGioOTService, GoiYGioOTService>();
        services.AddScoped<IImportChamCongService, ImportChamCongService>();
        services.AddScoped<DungNgayCongDto>();
        services.AddScoped<IChamCongTruyVanService, ChamCongTruyVanService>();
        services.AddScoped<IChamCongService, ChamCongService>();
        services.AddScoped<GiaiTrinhTruyVanService>();
        services.AddScoped<IGiaiTrinhTruyVanService>(sp => sp.GetRequiredService<GiaiTrinhTruyVanService>());
        services.AddScoped<IGiaiTrinhService, GiaiTrinhService>();
        // Module 5 – bảng công & chốt kỳ hợp nhất (5D)
        services.AddScoped<NapBangCong>();
        services.AddScoped<KyLuongBangCong>();
        services.AddScoped<DoiSoatBangCong>();
        services.AddScoped<BangCongService>();
        services.AddScoped<IBangCongService>(sp => sp.GetRequiredService<BangCongService>());
        services.AddScoped<IHuyXacNhanBangCong>(sp => sp.GetRequiredService<BangCongService>());
        services.AddScoped<IBangCongTruyVanService, BangCongTruyVanService>();
        services.AddScoped<IXuatBangCongService, XuatBangCongService>();
        services.AddScoped<IChotKyService, ChotKyService>();
        services.AddScoped<ILoaiNghiPhepService, LoaiNghiPhepService>();
        services.AddScoped<INgayLeService, NgayLeService>();
        services.AddScoped<IDinhMucPhepService, DinhMucPhepService>();
        services.AddScoped<INgayNghiTuanService, NgayNghiTuanService>();
        // Số dư & kỳ phép năm (4B).
        services.AddScoped<ISoDuNghiService, SoDuNghiService>();
        services.AddScoped<ICapPhepService, CapPhepService>();
        services.AddScoped<ISoDuNghiTruyVanService, SoDuNghiTruyVanService>();
        services.AddScoped<IDieuChinhSoDuService, DieuChinhSoDuService>();
        services.AddScoped<KyPhepNamTinhToan>();
        services.AddScoped<IKyPhepNamService, KyPhepNamService>();
        // Đợt 4C – đơn nghỉ & duyệt (module-4/02 §4)
        services.AddScoped<KiemTraDonNghi>();
        services.AddScoped<QuyenDonNghi>();
        services.AddScoped<TinHieuBaoHiemDonNghi>();
        services.AddScoped<IDonNghiPhepService, DonNghiPhepService>();
        services.AddScoped<IDuyetDonService, DuyetDonService>();
        services.AddScoped<IDonNghiTruyVanService, DonNghiTruyVanService>();
        services.AddScoped<ILichNghiPhepService, LichNghiPhepService>();
        // Đợt 4D – tăng ca (module-4/02 §5)
        services.AddScoped<TinhPhieuOT>();
        services.AddScoped<ChuyenDoiPhieuOT>();
        services.AddScoped<IPhieuOTService, PhieuOTService>();
        services.AddScoped<IDuyetPhieuOTService, DuyetPhieuOTService>();
        services.AddScoped<IPhieuOTTruyVanService, PhieuOTTruyVanService>();
        // Đợt 4E – nghỉ bù, nghỉ việc, chốt kỳ (module-4/02 §6–8)
        services.AddScoped<INghiBuService, NghiBuService>();
        services.AddScoped<IChotNghiViec, ChotNghiViecService>();
        services.AddScoped<IKyDonTuService, KyDonTuService>();
        services.AddScoped<ITongHopThangService, TongHopThangService>();
        services.AddScoped<HotelHR.Application.Services.Dashboard.HangChoDonNghi>();
        services.AddScoped<HotelHR.Application.Services.Dashboard.HangChoBangCong>();
        services.AddScoped<INguonTep, NguonTepGiayToDon>();
        // Module 6 – cấu hình lương & biến động (6A)
        services.AddScoped<TrangThaiKyLuongLuong>();
        services.AddScoped<IKhoanLuongService, KhoanLuongService>();
        services.AddScoped<IBieuThueService, BieuThueService>();
        services.AddScoped<IThamSoLuongService, ThamSoLuongService>();
        services.AddScoped<IBienDongLuongService, BienDongLuongService>();
        services.AddScoped<IKyLuongLuongService, KyLuongLuongService>();
        services.AddScoped<IImportBienDongLuongService, ImportBienDongLuongService>();
        // Module 6 – engine tính lương + bảng lương (6B)
        services.AddScoped<Services.Luong.TinhLuong.INapDuLieuLuong, Services.Luong.TinhLuong.NapDuLieuLuong>();
        services.AddScoped<Services.Luong.TinhLuong.IGhiBangLuong, Services.Luong.TinhLuong.GhiBangLuong>();
        services.AddScoped<Services.Luong.TinhLuong.ITinhLuongService, Services.Luong.TinhLuong.TinhLuongService>();
        services.AddScoped<Services.Luong.TinhLuong.IBangLuongTruyVanService, Services.Luong.TinhLuong.BangLuongTruyVanService>();
        services.AddScoped<Services.Luong.TinhLuong.IXuatBangLuongService, Services.Luong.TinhLuong.XuatBangLuongService>();
        return services;
    }
}
