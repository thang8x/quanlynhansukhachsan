using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.Dashboard;
using HotelHR.Application.Services.DanhMucChung;
using HotelHR.Application.Services.HoSoNhanVien;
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
        return services;
    }
}
