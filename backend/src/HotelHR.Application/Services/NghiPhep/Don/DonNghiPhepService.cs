using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.NghiPhep.SoDu;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.Don;

/// <summary>Gửi / xem trước / đổi thời gian đơn nghỉ, bổ sung giấy tờ (module-4/02 §4.2, §4.4a; 04 §5).</summary>
public interface IDonNghiPhepService
{
    Task<XemTruocDonNghiDto> XemTruocAsync(TinhSoNgayNghiLenh lenh, CancellationToken ct = default);
    Task<KetQuaDonNghiDto> GuiAsync(GuiDonNghiLenh lenh, CancellationToken ct = default);
    Task<KetQuaDonNghiDto> DoiThoiGianAsync(int id, string rowVersion, ThoiGianDon thoiGian, CancellationToken ct = default);
    Task<DonNghiPhepDto> BoSungGiayToAsync(int id, string rowVersion, TepTaiLen tep, CancellationToken ct = default);
}

public sealed class DonNghiPhepService(
    IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, KiemTraDonNghi kiemTra, ISoDuNghiService soDu,
    QuyenDonNghi quyen, IKiemTraTepService kiemTraTep, ILuuTruTep luuTru, TimeProvider time) : IDonNghiPhepService
{
    private const int DoDaiLyDo = 1000;

    public async Task<XemTruocDonNghiDto> XemTruocAsync(TinhSoNgayNghiLenh lenh, CancellationToken ct = default)
    {
        var kq = new KetQuaKiemTraDon();
        var loi = new List<LoiNghiepVuException>();
        try
        {
            int nvId; int loaiId; int? boQua = null; (DateOnly, DateOnly)? khoangCu = null;
            if (lenh.DonTuId is int donId)
            {
                var don = await LayDonDoiDuocAsync(donId, ct, theoDoi: false);
                (nvId, loaiId, boQua, khoangCu) = (don.NhanVienId, don.LoaiNghiPhepId ?? 0, don.Id, (don.TuNgay, don.DenNgay));
            }
            else (nvId, loaiId) = (XacDinhNhanVien(lenh.NhanVienId).NhanVienId, lenh.LoaiNghiPhepId);
            var nv = await kiemTra.LayNhanVienDangLamAsync(nvId, ct);
            var loai = lenh.DonTuId is null ? await kiemTra.LayLoaiDungDuocAsync(loaiId, ct)
                : await db.LoaiNghiPhep.AsNoTracking().FirstAsync(x => x.Id == loaiId, ct);
            await kiemTra.KiemTraAsync(kq, nv, loai, lenh.ThoiGian, null, boQua, khoangCu, kiemLyDo: false, ct);
        }
        catch (LoiNghiepVuException ex)
        {
            loi.Add(ex);
        }
        return new XemTruocDonNghiDto(kq.Ngay, kq.TongNgay, kq.TongGio, kq.PhanBo, kq.SoDuSauDon, kq.CanDuyetCap2,
            kq.CanhBao, loi);
    }

    public async Task<KetQuaDonNghiDto> GuiAsync(GuiDonNghiLenh lenh, CancellationToken ct = default)
    {
        var (nvId, nguoiLapId) = XacDinhNhanVien(lenh.NhanVienId);
        var lyDo = KiemTra.TuyChon(lenh.LyDo, "lý do", DoDaiLyDo);
        var tep = lenh.GiayTo is { } g ? await LuuTepAsync(g, ct) : null;
        try
        {
            return await db.TrongTransactionAsync(async c =>
            {
                await soDu.KhoaNhanVienAsync(nvId, c);
                var nv = await kiemTra.LayNhanVienDangLamAsync(nvId, c);
                var loai = await kiemTra.LayLoaiDungDuocAsync(lenh.LoaiNghiPhepId, c);
                var kq = new KetQuaKiemTraDon();
                await kiemTra.KiemTraAsync(kq, nv, loai, lenh.ThoiGian, lyDo, null, null, kiemLyDo: true, c);

                var don = new DonNghiPhep
                {
                    NhanVienId = nvId, NguoiLapId = nguoiLapId, NgayGui = time.GetUtcNow().UtcDateTime, LyDo = lyDo,
                    LoaiNghiPhepId = loai.Id, LoaiNghi = loai.Nhom, TuNgay = lenh.ThoiGian.TuNgay,
                    DenNgay = lenh.ThoiGian.DenNgay, BuoiBatDau = lenh.ThoiGian.BuoiBatDau,
                    BuoiKetThuc = lenh.ThoiGian.BuoiKetThuc, CanDuyetCap2 = kq.CanDuyetCap2,
                    TaiLieu = tep is null ? null : TaoTaiLieu(nvId, tep),
                };
                DonNghiAnhXa.GanNgay(db, don, kq.Ngay);
                DonNghiAnhXa.GhiLichSu(don, HanhDongDuyet.Gui, null, NguoiDungId(), don.NgayGui, null);
                db.DonNghiPhep.Add(don);
                await db.SaveChangesAsync(c);
                if (loai.QuyTru is LoaiQuyNghi quy)
                {
                    await soDu.TamGiuAsync(nvId, don.Id, quy, kq.NgayTru(quy), c);
                    await db.SaveChangesAsync(c);
                }
                return new KetQuaDonNghiDto(await SangDtoAsync(don, c), kq.CanhBao);
            }, ct);
        }
        catch when (tep is not null)
        {
            await luuTru.XoaAsync(tep.DuongDan, CancellationToken.None);
            throw;
        }
    }

    public Task<KetQuaDonNghiDto> DoiThoiGianAsync(int id, string rowVersion, ThoiGianDon thoiGian,
        CancellationToken ct = default) =>
        db.TrongTransactionAsync(async c =>
        {
            var don = await LayDonDoiDuocAsync(id, c, theoDoi: true);
            db.KiemTra(don, rowVersion);
            await soDu.KhoaNhanVienAsync(don.NhanVienId, c);
            var nv = await kiemTra.LayNhanVienDangLamAsync(don.NhanVienId, c);
            var loai = await db.LoaiNghiPhep.AsNoTracking().FirstAsync(x => x.Id == don.LoaiNghiPhepId, c);
            var kq = new KetQuaKiemTraDon();
            await kiemTra.KiemTraAsync(kq, nv, loai, thoiGian, don.LyDo, don.Id, (don.TuNgay, don.DenNgay),
                kiemLyDo: true, c);

            if (loai.QuyTru is LoaiQuyNghi quy)
            {
                await soDu.HoanTamGiuAsync(don.Id, time.HomNay(), c);
                await db.SaveChangesAsync(c);
                await soDu.TamGiuAsync(don.NhanVienId, don.Id, quy, kq.NgayTru(quy), c);
            }
            var ghiChu = $"{DonNghiAnhXa.KhoangNgan(don.TuNgay, don.DenNgay)} → {DonNghiAnhXa.KhoangNgan(thoiGian.TuNgay, thoiGian.DenNgay)}";
            DonNghiAnhXa.GanNgay(db, don, kq.Ngay);
            (don.TuNgay, don.DenNgay, don.BuoiBatDau, don.BuoiKetThuc) =
                (thoiGian.TuNgay, thoiGian.DenNgay, thoiGian.BuoiBatDau, thoiGian.BuoiKetThuc);
            don.CanDuyetCap2 = kq.CanDuyetCap2;
            var truoc = don.TrangThai;
            if (truoc == TrangThaiDon.ChoGMDuyet)
            {
                don.TrangThai = TrangThaiDon.ChoDuyet;
                kq.CanhBao.Add(MaLoiNghiPhep.CanhBaoVeCap1);
            }
            DonNghiAnhXa.GhiLichSu(don, HanhDongDuyet.DoiThoiGian, truoc, NguoiDungId(), time.GetUtcNow().UtcDateTime, ghiChu);
            await db.LuuCoKiemTraAsync(c);
            return new KetQuaDonNghiDto(await SangDtoAsync(don, c), kq.CanhBao);
        }, ct);

    public async Task<DonNghiPhepDto> BoSungGiayToAsync(int id, string rowVersion, TepTaiLen tep, CancellationToken ct = default)
    {
        var don = await db.DonNghiPhep.Include(x => x.Ngay).FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTimThay, "Đơn không tồn tại.");
        var cuaToi = user.NhanVienId is int me && (me == don.NhanVienId || me == don.NguoiLapId);
        if (!cuaToi) await phamVi.DamBaoTrongPhamViAsync(don.NhanVienId, DanhSachQuyen.DonDuyet, ct);
        if (don.TrangThai is TrangThaiDon.TuChoi or TrangThaiDon.DaHuy)
            throw new LoiNghiepVuException(MaLoiNghiPhep.DonSaiTrangThai, "Đơn đã từ chối / hủy.");
        await db.DamBaoKyMoAsync(don.TuNgay, don.DenNgay, ct);
        db.KiemTra(don, rowVersion);
        var luu = await LuuTepAsync(tep, ct);
        try
        {
            don.TaiLieu = TaoTaiLieu(don.NhanVienId, luu);
            DonNghiAnhXa.GhiLichSu(don, HanhDongDuyet.BoSungGiayTo, don.TrangThai, NguoiDungId(),
                time.GetUtcNow().UtcDateTime, luu.TenFile);
            await db.LuuCoKiemTraAsync(ct);
        }
        catch
        {
            await luuTru.XoaAsync(luu.DuongDan, CancellationToken.None);
            throw;
        }
        return await SangDtoAsync(don, ct);
    }

    /// <summary>Tự gửi (null / chính mình) hoặc đơn hộ – chỉ DON.TAO toàn KS (HR).</summary>
    private (int NhanVienId, int? NguoiLapId) XacDinhNhanVien(int? nhanVienId)
    {
        if (nhanVienId is null || nhanVienId == user.NhanVienId)
            return (user.NhanVienId ?? throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTimThay,
                "Tài khoản chưa liên kết hồ sơ nhân viên."), null);
        if (user.PhamVi(DanhSachQuyen.DonTao) != PhamViDuLieu.ToanKhachSan)
            throw new LoiNghiepVuException(MaLoiNghiPhep.KhongDuQuyen, "Bạn không được gửi đơn hộ.");
        return (nhanVienId.Value, user.NhanVienId);
    }

    /// <summary>Đơn chưa duyệt của người gửi / người lập (đổi thời gian – BR-DN-14).</summary>
    private async Task<DonNghiPhep> LayDonDoiDuocAsync(int id, CancellationToken ct, bool theoDoi)
    {
        var q = theoDoi ? db.DonNghiPhep.Include(x => x.Ngay) : db.DonNghiPhep.AsNoTracking();
        var don = await q.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTimThay, "Đơn không tồn tại.");
        if (user.NhanVienId is not int me || me != don.NhanVienId && me != don.NguoiLapId)
            throw new LoiNghiepVuException(MaLoiNghiPhep.KhongDuQuyen, "Chỉ người gửi / người lập được đổi thời gian.");
        if (don.TrangThai is not (TrangThaiDon.ChoDuyet or TrangThaiDon.ChoGMDuyet))
            throw new LoiNghiepVuException(MaLoiNghiPhep.DonSaiTrangThai, "Chỉ đổi được đơn chưa duyệt.");
        return don;
    }

    private async Task<DonNghiPhepDto> SangDtoAsync(DonNghiPhep don, CancellationToken ct) =>
        DonNghiAnhXa.SangDto(don, (await quyen.TinhAsync([DonNghiAnhXa.ThongTin(don)], ct))[don.Id]);

    private int NguoiDungId() => user.Id ?? throw new LoiNghiepVuException(MaLoiNghiPhep.KhongDuQuyen, "Chưa đăng nhập.");

    private async Task<TepDaLuu> LuuTepAsync(
        TepTaiLen tep, CancellationToken ct)
    {
        await kiemTraTep.KiemTraAsync(tep.TenFile, tep.KichThuoc, ct: ct);
        var ten = Path.GetFileName(tep.TenFile);
        if (ten.Length > TaiLieuService.DoDaiTenFile) ten = ten[^TaiLieuService.DoDaiTenFile..];
        var duongDan = await luuTru.LuuAsync(NguonTepTaiLieu.MaLoai, ten, tep.NoiDung, ct);
        var kieu = tep.KieuNoiDung is { Length: > 0 and <= TaiLieuService.DoDaiKieuNoiDung } ? tep.KieuNoiDung : null;
        return new TepDaLuu(duongDan, ten, tep.KichThuoc, kieu);
    }

    private static TaiLieu TaoTaiLieu(int nhanVienId, TepDaLuu t) =>
        new()
        {
            NhanVienId = nhanVienId, Loai = LoaiTaiLieu.GiayToNghi, TenFile = t.TenFile, DuongDan = t.DuongDan,
            KichThuoc = t.KichThuoc, KieuNoiDung = t.KieuNoiDung, MoTa = "Giấy tờ đơn nghỉ",
        };

    private sealed record TepDaLuu(string DuongDan, string TenFile, long KichThuoc, string? KieuNoiDung);
}
