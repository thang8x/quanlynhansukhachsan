using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace HotelHR.Application.Services.Dashboard;

public sealed class DashboardService(
    IOptions<DashboardOptions> options,
    IAppDbContext db,
    IPhamViDuLieuService phamVi,
    ICurrentUser user,
    CanhBaoHetHan canhBao,
    TimeProvider time) : IDashboardService
{
    private readonly DashboardOptions _options = options.Value;

    /// <summary>Có một trong các quyền này ⇒ hàng chờ ở chế độ "Cần tôi duyệt" (PRD §2.3).</summary>
    private static readonly string[] QuyenDuyet =
    [
        DanhSachQuyen.DonDuyet, DanhSachQuyen.DonDuyetCap2, DanhSachQuyen.BangCongXacNhan,
        DanhSachQuyen.BangCongChot, DanhSachQuyen.BangLuongDuyet, DanhSachQuyen.QuyetDinhKy,
        DanhSachQuyen.TuyenDungQuanLy, DanhSachQuyen.TuyenDungDuyet, // thẩm định / duyệt phiếu, đề nghị (FR-DB-03)
        DanhSachQuyen.HopDongDuyet, // HĐ chờ duyệt (3B)
    ];

    public TongQuanDashboard TaoTongQuan(ICurrentUser user) => new(
        user.Id,
        user.PhamVi(DanhSachQuyen.DashboardXem) ?? PhamViDuLieu.CaNhan,
        user.NhomGiaoDien,
        XacDinhCheDoHangCho(user));

    /// <returns>null khi không có quyền duyệt lẫn quyền tạo đơn (vd. Admin, Kế toán) ⇒ FE ẩn khối.</returns>
    public static CheDoHangCho? XacDinhCheDoHangCho(ICurrentUser user) =>
        QuyenDuyet.Any(ma => user.CoQuyen(ma)) ? CheDoHangCho.CanToiDuyet
        : user.CoQuyen(DanhSachQuyen.DonTao) ? CheDoHangCho.DonCuaToi
        : null;

    public async Task<KpiNhanSu?> LayKpiNhanSuAsync(TongQuanDashboard tongQuan, CancellationToken ct = default)
    {
        if (tongQuan.PhamVi == PhamViDuLieu.CaNhan) return null;

        var dsBoPhan = await phamVi.LayBoPhanTrongPhamViAsync(DanhSachQuyen.DashboardXem, ct);
        var tongHop = db.KpiNhanSu.AsNoTracking();
        var nhanVien = db.NhanVien.AsNoTracking();
        if (dsBoPhan is not null)
        {
            tongHop = tongHop.Where(x => dsBoPhan.Contains(x.BoPhanId));
            nhanVien = nhanVien.Where(x => dsBoPhan.Contains(x.BoPhanId));
        }

        var cacDong = await tongHop.ToListAsync(ct);
        var dangLam = cacDong.Where(x => x.TrangThai != TrangThaiNhanVien.DaNghiViec).ToArray();
        var homNay = time.HomNay();
        var dauThang = new DateOnly(homNay.Year, homNay.Month, 1);
        var soNhanVienMoi = await nhanVien.CountAsync(x => x.NgayVaoLam >= dauThang && x.NgayVaoLam <= homNay, ct);
        var soNghiViec = await nhanVien.CountAsync(x => x.NgayNghiViec >= dauThang && x.NgayNghiViec <= homNay, ct);
        var dauKy = await nhanVien.CountAsync(x => x.NgayVaoLam < dauThang
            && (x.NgayNghiViec == null || x.NgayNghiViec >= dauThang), ct);
        var cuoiKy = await nhanVien.CountAsync(x => x.NgayVaoLam <= homNay
            && (x.NgayNghiViec == null || x.NgayNghiViec > homNay), ct);
        var binhQuan = (dauKy + cuoiKy) / 2m;

        var theoBoPhan = dangLam.GroupBy(x => x.TenBoPhan)
            .Select(g => new SoLuongTheoNhom(g.Key, g.Sum(x => x.SoNhanVien)))
            .OrderByDescending(x => x.SoLuong).ThenBy(x => x.Ten).ToArray();
        var theoNhom = dangLam.GroupBy(x => x.NhomLaoDong)
            .Select(g => new SoLuongTheoNhom(TenNhomLaoDong(g.Key), g.Sum(x => x.SoNhanVien)))
            .OrderBy(x => x.Ten).ToArray();

        return new KpiNhanSu(
            true,
            dangLam.Sum(x => x.SoNhanVien),
            soNhanVienMoi,
            soNghiViec,
            binhQuan == 0 ? 0m : Math.Round(soNghiViec / binhQuan, 4, MidpointRounding.AwayFromZero),
            dangLam.Where(x => x.TrangThai == TrangThaiNhanVien.ThuViec).Sum(x => x.SoNhanVien),
            theoBoPhan,
            theoNhom);
    }

    // TODO(M2/M4): hồ sơ của chính người dùng + số dư phép/nghỉ bù.
    public Task<TheCaNhan?> LayTheCaNhanAsync(TongQuanDashboard tongQuan, CancellationToken ct = default) =>
        Task.FromResult<TheCaNhan?>(tongQuan.PhamVi == PhamViDuLieu.CaNhan
            ? new TheCaNhan(false, null, null, null, null, null)
            : null);

    /// <summary>HĐ + chứng chỉ sắp hết hạn / quá hạn (3E – <see cref="CanhBaoHetHan"/>).</summary>
    public Task<CanhBaoHopDong> LayCanhBaoHopDongAsync(TongQuanDashboard tongQuan, CancellationToken ct = default) =>
        canhBao.LayAsync(tongQuan, ct);

    public async Task<HangChoDuyet?> LayHangChoDuyetAsync(
        TongQuanDashboard tongQuan, CancellationToken ct = default)
    {
        if (tongQuan.CheDoHangCho is not { } cheDo) return null;
        if (cheDo != CheDoHangCho.CanToiDuyet)
            return new HangChoDuyet(false, cheDo, 0, [], []);
        if (!user.CoQuyen(DanhSachQuyen.QuyetDinhKy)
            && !user.CoQuyen(DanhSachQuyen.TuyenDungQuanLy)
            && !user.CoQuyen(DanhSachQuyen.TuyenDungDuyet)
            && !user.CoQuyen(DanhSachQuyen.HopDongDuyet))
            return new HangChoDuyet(false, cheDo, 0, [], []);

        var soMuc = Math.Max(0, _options.SoMucToiDa);
        var theoLoai = new List<SoLuongChoDuyet>();
        var danhSach = new List<MucChoDuyet>();

        if (user.CoQuyen(DanhSachQuyen.QuyetDinhKy))
        {
            var nhanVienQd = (await phamVi.LocTheoPhamViAsync(
                db.NhanVien.AsNoTracking(), DanhSachQuyen.QuyetDinhXem, ct)).Select(x => x.Id);
            var qd = db.QuyetDinhNhanSu.AsNoTracking()
                .Where(x => x.TrangThai == TrangThaiQuyetDinh.Nhap && nhanVienQd.Contains(x.NhanVienId));
            var soLuong = await qd.CountAsync(ct);
            theoLoai.Add(new(LoaiYeuCauDuyet.QuyetDinhChoKy, soLuong));
            danhSach.AddRange(await qd.OrderBy(x => x.NgayTao).ThenBy(x => x.Id).Take(soMuc)
                .Select(x => new MucChoDuyet(
                    x.Id, LoaiYeuCauDuyet.QuyetDinhChoKy, x.SoQuyetDinh ?? "Quyết định nhân sự",
                    x.NguoiTao ?? string.Empty, x.NgayTao, null, "Chờ ký"))
                .ToListAsync(ct));
        }

        if (user.CoQuyen(DanhSachQuyen.TuyenDungQuanLy) || user.CoQuyen(DanhSachQuyen.TuyenDungDuyet))
        {
            var dsBoPhan = await phamVi.LayBoPhanTrongPhamViAsync(DanhSachQuyen.TuyenDungXem, ct);
            var phieu = db.PhieuNhuCauTuyenDung.AsNoTracking();
            var deNghi = db.DeNghiTuyenDung.AsNoTracking();
            if (dsBoPhan is not null)
            {
                phieu = phieu.Where(x => dsBoPhan.Contains(x.BoPhanId));
                deNghi = deNghi.Where(x => dsBoPhan.Contains(x.BoPhanId));
            }

            if (user.CoQuyen(DanhSachQuyen.TuyenDungQuanLy))
            {
                var choThamDinh = phieu.Where(x => x.TrangThai == TrangThaiPhieuNhuCau.ChoThamDinh);
                var soLuong = await choThamDinh.CountAsync(ct);
                theoLoai.Add(new(LoaiYeuCauDuyet.PhieuNhuCauChoThamDinh, soLuong));
                danhSach.AddRange(await choThamDinh.OrderBy(x => x.NgayCanCo).ThenBy(x => x.Id).Take(soMuc)
                    .Select(x => new MucChoDuyet(
                        x.Id, LoaiYeuCauDuyet.PhieuNhuCauChoThamDinh, x.SoPhieu,
                        x.NguoiTao ?? string.Empty, x.NgayTao, x.NgayCanCo, "Chờ thẩm định"))
                    .ToListAsync(ct));
            }

            if (user.CoQuyen(DanhSachQuyen.TuyenDungDuyet))
            {
                var choDuyet = phieu.Where(x => x.TrangThai == TrangThaiPhieuNhuCau.ChoDuyet);
                var soLuongPhieu = await choDuyet.CountAsync(ct);
                theoLoai.Add(new(LoaiYeuCauDuyet.PhieuNhuCauChoDuyet, soLuongPhieu));
                danhSach.AddRange(await choDuyet.OrderBy(x => x.NgayCanCo).ThenBy(x => x.Id).Take(soMuc)
                    .Select(x => new MucChoDuyet(
                        x.Id, LoaiYeuCauDuyet.PhieuNhuCauChoDuyet, x.SoPhieu,
                        x.NguoiTao ?? string.Empty, x.NgayTao, x.NgayCanCo, "Chờ duyệt"))
                    .ToListAsync(ct));

                var deNghiChoDuyet = deNghi.Where(x => x.TrangThai == TrangThaiDeNghi.ChoDuyet);
                var soLuongDeNghi = await deNghiChoDuyet.CountAsync(ct);
                theoLoai.Add(new(LoaiYeuCauDuyet.DeNghiTuyenDungChoDuyet, soLuongDeNghi));
                danhSach.AddRange(await deNghiChoDuyet.OrderBy(x => x.HanPhanHoi).ThenBy(x => x.Id).Take(soMuc)
                    .Select(x => new MucChoDuyet(
                        x.HoSoTuyenDungId, LoaiYeuCauDuyet.DeNghiTuyenDungChoDuyet, x.HoSoTuyenDung.HoTen,
                        x.NguoiTao ?? string.Empty, x.NgayTao, x.HanPhanHoi, "Chờ duyệt"))
                    .ToListAsync(ct));
            }
        }

        if (user.CoQuyen(DanhSachQuyen.HopDongDuyet))
        {
            // Người gửi / thời điểm gửi = lần cập nhật cuối: HĐ chờ duyệt không sửa được, cập nhật cuối chính là lần trình.
            var nhanVienHd = (await phamVi.LocTheoPhamViAsync(
                db.NhanVien.AsNoTracking(), DanhSachQuyen.HopDongDuyet, ct)).Select(x => x.Id);
            var hd = db.HopDong.AsNoTracking()
                .Where(x => x.TrangThai == TrangThaiHopDong.ChoDuyet && nhanVienHd.Contains(x.NhanVienId));
            var soLuong = await hd.CountAsync(ct);
            theoLoai.Add(new(LoaiYeuCauDuyet.HopDong, soLuong));
            danhSach.AddRange(await hd.OrderBy(x => x.NgayCapNhat ?? x.NgayTao).ThenBy(x => x.Id).Take(soMuc)
                .Select(x => new MucChoDuyet(
                    x.Id, LoaiYeuCauDuyet.HopDong, x.SoHopDong + " – " + x.NhanVien.HoTen,
                    x.NguoiCapNhat ?? x.NguoiTao ?? string.Empty, x.NgayCapNhat ?? x.NgayTao, null, "Chờ duyệt"))
                .ToListAsync(ct));

            var pl = db.PhuLucHopDong.AsNoTracking()
                .Where(x => x.TrangThai == TrangThaiHopDong.ChoDuyet && nhanVienHd.Contains(x.HopDong.NhanVienId));
            var soPhuLuc = await pl.CountAsync(ct);
            theoLoai.Add(new(LoaiYeuCauDuyet.PhuLucHopDong, soPhuLuc));
            danhSach.AddRange(await pl.OrderBy(x => x.NgayCapNhat ?? x.NgayTao).ThenBy(x => x.Id).Take(soMuc)
                .Select(x => new MucChoDuyet(
                    x.Id, LoaiYeuCauDuyet.PhuLucHopDong, x.SoPhuLuc + " – " + x.HopDong.NhanVien.HoTen,
                    x.NguoiCapNhat ?? x.NguoiTao ?? string.Empty, x.NgayCapNhat ?? x.NgayTao, null, "Chờ duyệt"))
                .ToListAsync(ct));
        }

        var mucHienThi = danhSach.OrderBy(x => x.HanDuyet is null).ThenBy(x => x.HanDuyet)
            .ThenBy(x => x.NgayGui).ThenBy(x => x.Id).Take(soMuc).ToArray();
        var demHienThi = theoLoai.Where(x => x.SoLuong > 0).ToArray();
        return new HangChoDuyet(true, cheDo, theoLoai.Sum(x => x.SoLuong), demHienThi, mucHienThi);
    }

    private static string TenNhomLaoDong(NhomLaoDong nhom) => nhom switch
    {
        NhomLaoDong.BO => "BO",
        NhomLaoDong.XoayCa => "Xoay ca",
        _ => nhom.ToString(),
    };
}
