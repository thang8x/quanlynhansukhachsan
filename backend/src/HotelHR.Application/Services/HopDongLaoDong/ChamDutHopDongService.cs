using HotelHR.Application.Common;
using HotelHR.Application.Services.HopDongLaoDong.PhuLuc;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong;

/// <summary>
/// Chấm dứt HĐ (BR-43, 04 §3 <c>chamDutHopDong</c> – v0.9): trực tiếp chỉ với lý do chuyển chính thức / khác; mọi lý do
/// nghỉ việc phải qua QĐ thôi việc (<see cref="TheoQuyetDinhAsync"/>). Phụ lục chưa hiệu lực của HĐ → đã hủy.
/// </summary>
public interface IChamDutHopDongService
{
    Task<HopDongDto> ChamDutAsync(
        int id, string rowVersion, DateOnly ngayChamDut, LyDoChamDutHopDong lyDoLoai, string? lyDo,
        CancellationToken ct = default);

    /// <summary>
    /// QĐ thôi việc áp dụng (trong transaction của M2, chưa lưu): HĐ hiệu lực → chấm dứt tại ngày hiệu lực QĐ;
    /// HĐ / phụ lục chưa hiệu lực → đã hủy. NV đang đóng BH ⇒ biến động <c>Giam</c> (3E, kể cả khi HĐ đã hết hạn).
    /// </summary>
    Task TheoQuyetDinhAsync(int nhanVienId, QuyetDinhNhanSu qd, CancellationToken ct = default);
}

public sealed class ChamDutHopDongService(
    IAppDbContext db, IPhamViDuLieuService phamVi, LichSuHopDong lichSu, HuyPhuLucHopDong huyPhuLuc,
    IHopDongTruyVanService truyVan, BienDongBaoHiemTuHopDong baoHiem) : IChamDutHopDongService
{
    private static readonly TrangThaiHopDong[] ChuaHieuLuc =
        [TrangThaiHopDong.Nhap, TrangThaiHopDong.ChoDuyet, TrangThaiHopDong.ChoKy, TrangThaiHopDong.DaKy];

    public async Task<HopDongDto> ChamDutAsync(
        int id, string rowVersion, DateOnly ngayChamDut, LyDoChamDutHopDong lyDoLoai, string? lyDo,
        CancellationToken ct = default)
    {
        if (lyDoLoai is not (LyDoChamDutHopDong.ChuyenChinhThuc or LyDoChamDutHopDong.Khac))
            throw new LoiNghiepVuException(MaLoiHopDong.CanQuyetDinhThoiViec,
                "Chấm dứt vì nghỉ việc phải lập quyết định thôi việc.");
        var ly = KiemTra.TuyChon(lyDo, "lý do", 500);
        if (lyDoLoai == LyDoChamDutHopDong.Khac && ly is null)
            throw new LoiNghiepVuException(MaLoiHopDong.ThieuLyDo, "Vui lòng nhập lý do.");

        var hd = await db.HopDong.FirstOrDefaultAsync(h => h.Id == id, ct)
            ?? throw new LoiNghiepVuException(MaLoiHopDong.KhongTimThay, "Hợp đồng không tồn tại.");
        await phamVi.DamBaoTrongPhamViAsync(hd.NhanVienId, DanhSachQuyen.HopDongQuanLy, ct);
        db.KiemTra(hd, rowVersion);
        if (ngayChamDut < hd.NgayHieuLuc || ngayChamDut > (hd.NgayHetHan ?? DateOnly.MaxValue))
            throw new LoiNghiepVuException(MaLoiHopDong.KhoangNgay, "Ngày chấm dứt phải nằm trong thời hạn hợp đồng.");

        var truoc = hd.TrangThai;
        hd.TrangThai = MayTrangThaiHopDong.May.Chuyen(truoc, HanhDongHopDong.ChamDut);
        hd.NgayChamDut = ngayChamDut;
        hd.LyDoChamDutLoai = lyDoLoai;
        hd.LyDoChamDut = ly;
        lichSu.HopDong(hd, HanhDongHopDong.ChamDut, truoc, ly);
        await huyPhuLuc.TheoHopDongAsync(hd.Id, $"Hợp đồng {hd.SoHopDong} chấm dứt", ct);
        await db.LuuCoKiemTraAsync(ct);
        return await truyVan.ChiTietAsync(hd.Id, ct);
    }

    public async Task TheoQuyetDinhAsync(int nhanVienId, QuyetDinhNhanSu qd, CancellationToken ct = default)
    {
        var lyDoHuy = $"Thôi việc theo QĐ {qd.SoQuyetDinh}";
        var dsHd = await db.HopDong.Where(h => h.NhanVienId == nhanVienId
            && (h.TrangThai == TrangThaiHopDong.HieuLuc || ChuaHieuLuc.Contains(h.TrangThai))).ToListAsync(ct);
        var maLyDo = qd.LyDoNghiViecId is int lyDoId
            ? await db.DanhMuc.Where(d => d.Id == lyDoId).Select(d => d.Ma).FirstOrDefaultAsync(ct)
            : null;
        HopDong? hdChamDut = null;
        foreach (var hd in dsHd)
        {
            var truoc = hd.TrangThai;
            if (truoc == TrangThaiHopDong.HieuLuc)
            {
                hdChamDut = hd;
                hd.TrangThai = MayTrangThaiHopDong.May.Chuyen(truoc, HanhDongHopDong.ChamDut);
                hd.NgayChamDut = qd.NgayHieuLuc < hd.NgayHieuLuc ? hd.NgayHieuLuc : qd.NgayHieuLuc; // Q-3D-10
                hd.LyDoChamDutLoai = TuLyDoNghiViec(maLyDo);
                hd.LyDoChamDut = $"Theo QĐ thôi việc {qd.SoQuyetDinh}";
                hd.QuyetDinhChamDutId = qd.Id;
                lichSu.HopDong(hd, HanhDongHopDong.ChamDut, truoc, hd.LyDoChamDut);
            }
            else
            {
                hd.TrangThai = MayTrangThaiHopDong.May.Chuyen(truoc, HanhDongHopDong.Huy);
                hd.LyDoHuy = lyDoHuy;
                lichSu.HopDong(hd, HanhDongHopDong.Huy, truoc, lyDoHuy);
                foreach (var ls in await db.LichSuInVanBan.Where(l => l.HopDongId == hd.Id && l.ConHieuLuc).ToListAsync(ct))
                    ls.ConHieuLuc = false;
            }
            await huyPhuLuc.TheoHopDongAsync(hd.Id, lyDoHuy, ct);
        }
        await baoHiem.KhiThoiViecAsync(nhanVienId, qd, hdChamDut, ct); // 3E – FR-BH-03 (Q-3E-02)
    }

    /// <summary>Ánh xạ mã danh mục lý do nghỉ việc → loại lý do chấm dứt (TH-01); không khớp ⇒ Khác.</summary>
    public static LyDoChamDutHopDong TuLyDoNghiViec(string? ma) => ma switch
    {
        "HET_HAN_HD" => LyDoChamDutHopDong.HetHanKhongTaiKy,
        "KY_LUAT" => LyDoChamDutHopDong.KyLuatSaThai,
        "NGHI_HUU" => LyDoChamDutHopDong.NghiHuu,
        _ => LyDoChamDutHopDong.Khac,
    };
}
