using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong;

/// <summary>
/// Đọc HĐ theo phạm vi <c>HOP_DONG.XEM</c> (bộ phận hiện tại của NV – V-TC-05) và che lương theo
/// <c>HOP_DONG.XEM_LUONG</c> (BR-44) – analyze/tra-cuu-hop-dong API-HD-201…207.
/// </summary>
public interface IHopDongTruyVanService
{
    /// <summary>Đã lọc phạm vi + bộ lọc, mới nhất trước (ngày hiệu lực, Id) – GraphQL phân trang.</summary>
    Task<IQueryable<HopDongDto>> DanhSachAsync(BoLocHopDong boLoc, CancellationToken ct = default);

    /// <summary>Như <see cref="DanhSachAsync"/> nhưng chưa chiếu (xuất Excel – 3E). Không chứa lương đã ẩn ⇒ người gọi không lấy cột lương.</summary>
    Task<IQueryable<HopDong>> LocAsync(BoLocHopDong boLoc, CancellationToken ct = default);

    /// <summary>Đếm theo trạng thái (bỏ qua bộ lọc trạng thái) + số HĐ hiệu lực sắp hết hạn.</summary>
    Task<DemHopDongDto> DemAsync(BoLocHopDong boLoc, CancellationToken ct = default);

    /// <summary>Không tồn tại ⇒ <c>KHONG_TIM_THAY</c>; ngoài phạm vi / trạng thái không được xem ⇒ <c>KHONG_DU_QUYEN</c>.</summary>
    Task<HopDongDto> ChiTietAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<HopDongDto>> CuaNhanVienAsync(int nhanVienId, CancellationToken ct = default);

    /// <summary>HĐ của NV liên kết tài khoản, trừ nháp / chờ duyệt / đã hủy (FR-CN-01); chưa liên kết ⇒ rỗng.</summary>
    Task<IReadOnlyList<HopDongDto>> CuaToiAsync(CancellationToken ct = default);

    /// <summary>DataLoader <c>hopDongTruoc</c>, <c>GoiYHopDong.hopDongHienHanh</c>: HĐ ngoài phạm vi không có trong kết quả.</summary>
    Task<IReadOnlyDictionary<int, HopDongDto>> TheoIdAsync(IReadOnlyCollection<int> dsId, CancellationToken ct = default);

    /// <summary>DataLoader <c>NhanVien.hopDongHienHanh</c>: HĐ hiệu lực trong phạm vi (V-TC-10: ngoài phạm vi ⇒ không có).</summary>
    Task<IReadOnlyDictionary<int, HopDongDto>> HienHanhTheoNhanVienAsync(
        IReadOnlyCollection<int> dsNhanVienId, CancellationToken ct = default);

    /// <summary>Phụ cấp gốc (không thuộc phụ lục) của HĐ – type tự trả rỗng khi <c>anLuong</c>.</summary>
    Task<ILookup<int, HopDongPhuCapDto>> PhuCapTheoHopDongAsync(IReadOnlyCollection<int> dsHopDongId, CancellationToken ct = default);

    Task<IReadOnlyList<LichSuXuLyHopDongDto>> LichSuAsync(int hopDongId, CancellationToken ct = default);

    /// <summary>Số HĐ XĐTH liên tiếp kết thúc tại HĐ này (02 §3).</summary>
    Task<int> SoLanXacDinhThoiHanLienTiepAsync(HopDongDto hd, CancellationToken ct = default);

    /// <summary>Máy trạng thái ∩ quyền người gọi; gồm hành động đã có API (V-TC-07; 3C thêm in, xác nhận ký, kích hoạt).</summary>
    IReadOnlyList<HanhDongHopDong> HanhDongDuocPhep(HopDongDto hd);
}

public sealed class HopDongTruyVanService(
    IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, IThamSoService thamSo, TimeProvider time)
    : IHopDongTruyVanService
{
    private const string Xem = DanhSachQuyen.HopDongXem;

    /// <summary>Trạng thái chỉ người có phạm vi toàn KS thấy (Q6: TBP thấy từ chờ ký).</summary>
    private static readonly TrangThaiHopDong[] TrangThaiTruocKy = [TrangThaiHopDong.Nhap, TrangThaiHopDong.ChoDuyet];

    private static readonly HanhDongHopDong[] HanhDongQuanLy =
        [HanhDongHopDong.CapNhat, HanhDongHopDong.TrinhDuyet, HanhDongHopDong.ThuHoi, HanhDongHopDong.Huy,
         HanhDongHopDong.InTrinhKy, HanhDongHopDong.XacNhanDaKy, HanhDongHopDong.KichHoat, HanhDongHopDong.ChamDut];

    private static readonly HanhDongHopDong[] HanhDongDuyet = [HanhDongHopDong.Duyet, HanhDongHopDong.TraLai];

    public async Task<IQueryable<HopDongDto>> DanhSachAsync(BoLocHopDong boLoc, CancellationToken ct = default)
    {
        var q = await LocAsync(boLoc, ct);
        return await ChieuAsync(q.OrderByDescending(x => x.NgayHieuLuc).ThenByDescending(x => x.Id), ct);
    }

    public async Task<IQueryable<HopDong>> LocAsync(BoLocHopDong boLoc, CancellationToken ct = default)
    {
        var q = Loc(await TheoPhamViAsync(ct), boLoc, SapHetHanDen(boLoc));
        return boLoc.TrangThai is { Count: > 0 } tt ? q.Where(x => tt.Contains(x.TrangThai)) : q;
    }

    public async Task<DemHopDongDto> DemAsync(BoLocHopDong boLoc, CancellationToken ct = default)
    {
        var goc = Loc(await TheoPhamViAsync(ct), boLoc with { SapHetHanTrongNgay = null }, null);
        var dem = await goc.GroupBy(x => x.TrangThai).Select(g => new { g.Key, SoLuong = g.Count() }).ToListAsync(ct);
        var den = SapHetHanDen(boLoc) ?? await MacDinhSapHetHanAsync(ct);
        var sapHetHan = await goc.CountAsync(x => x.TrangThai == TrangThaiHopDong.HieuLuc && x.NgayHetHan <= den, ct);
        return new DemHopDongDto(
            [.. Enum.GetValues<TrangThaiHopDong>()
                .Select(t => new SoLuongHopDongTheoTrangThaiDto(t, dem.FirstOrDefault(d => d.Key == t)?.SoLuong ?? 0))],
            sapHetHan);
    }

    public async Task<HopDongDto> ChiTietAsync(int id, CancellationToken ct = default)
    {
        var hd = await (await ChieuAsync((await TheoPhamViAsync(ct)).Where(x => x.Id == id), ct)).FirstOrDefaultAsync(ct);
        if (hd is not null) return hd;
        if (!await db.HopDong.AnyAsync(x => x.Id == id, ct))
            throw new LoiNghiepVuException(MaLoiHopDong.KhongTimThay, "Hợp đồng không tồn tại.");
        throw new LoiNghiepVuException(PhamViDuLieuService.MaLoiKhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
    }

    public async Task<IReadOnlyList<HopDongDto>> CuaNhanVienAsync(int nhanVienId, CancellationToken ct = default)
    {
        await phamVi.DamBaoTrongPhamViAsync(nhanVienId, Xem, ct);
        var q = (await TheoPhamViAsync(ct)).Where(x => x.NhanVienId == nhanVienId)
            .OrderByDescending(x => x.NgayHieuLuc).ThenByDescending(x => x.Id);
        return await (await ChieuAsync(q, ct)).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<HopDongDto>> CuaToiAsync(CancellationToken ct = default)
    {
        if (user.NhanVienId is not int id) return [];
        var q = db.HopDong.AsNoTracking()
            .Where(x => x.NhanVienId == id && !TrangThaiTruocKy.Contains(x.TrangThai) && x.TrangThai != TrangThaiHopDong.DaHuy)
            .OrderByDescending(x => x.NgayHieuLuc).ThenByDescending(x => x.Id);
        return await (await ChieuAsync(q, ct)).ToListAsync(ct);
    }

    public async Task<IReadOnlyDictionary<int, HopDongDto>> TheoIdAsync(
        IReadOnlyCollection<int> dsId, CancellationToken ct = default) =>
        await (await ChieuAsync((await TheoPhamViAsync(ct)).Where(x => dsId.Contains(x.Id)), ct))
            .ToDictionaryAsync(x => x.Id, ct);

    public async Task<IReadOnlyDictionary<int, HopDongDto>> HienHanhTheoNhanVienAsync(
        IReadOnlyCollection<int> dsNhanVienId, CancellationToken ct = default)
    {
        var q = (await TheoPhamViAsync(ct))
            .Where(x => dsNhanVienId.Contains(x.NhanVienId) && x.TrangThai == TrangThaiHopDong.HieuLuc);
        var ds = await (await ChieuAsync(q, ct)).ToListAsync(ct);
        // Unique index bảo đảm tối đa một HĐ hiệu lực / NV; vẫn chọn ổn định nếu dữ liệu lệch.
        return ds.GroupBy(x => x.NhanVienId).ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.NgayHieuLuc).First());
    }

    public async Task<ILookup<int, HopDongPhuCapDto>> PhuCapTheoHopDongAsync(
        IReadOnlyCollection<int> dsHopDongId, CancellationToken ct = default) =>
        (await db.HopDongPhuCap.AsNoTracking()
            .Where(p => dsHopDongId.Contains(p.HopDongId) && p.PhuLucHopDongId == null)
            .OrderBy(p => p.LoaiPhuCapId)
            .Select(p => new { p.HopDongId, Dto = new HopDongPhuCapDto(p.LoaiPhuCapId, p.LoaiPhuCap.Ten, p.SoTien, p.TyLe,
                p.LoaiPhuCap.DonViTinh, p.LoaiPhuCap.CoSoTinh, p.LoaiPhuCap.CachTinh, p.LoaiPhuCap.TinhBaoHiem) })
            .ToListAsync(ct))
        .ToLookup(x => x.HopDongId, x => x.Dto);

    public async Task<IReadOnlyList<LichSuXuLyHopDongDto>> LichSuAsync(int hopDongId, CancellationToken ct = default) =>
        await db.LichSuXuLyHopDong.AsNoTracking().Where(l => l.HopDongId == hopDongId)
            .OrderBy(l => l.ThoiDiem).ThenBy(l => l.Id)
            .Select(l => new LichSuXuLyHopDongDto(
                l.Id, l.HanhDong, l.TuTrangThai, l.DenTrangThai, l.NguoiThucHienId, l.ThoiDiem, l.YKien))
            .ToListAsync(ct);

    public async Task<int> SoLanXacDinhThoiHanLienTiepAsync(HopDongDto hd, CancellationToken ct = default)
    {
        var daCo = await db.HopDong.AsNoTracking().Where(h => h.NhanVienId == hd.NhanVienId)
            .Select(h => new HopDongDaCo(h.Id, h.Loai, h.TrangThai, h.NgayHieuLuc, h.NgayHetHan, h.ChucDanhId, h.HopDongTruocId))
            .ToListAsync(ct);
        return KiemTraHopDong.DemXdthLienTiep(daCo.FirstOrDefault(h => h.Id == hd.Id), daCo);
    }

    public IReadOnlyList<HanhDongHopDong> HanhDongDuocPhep(HopDongDto hd)
    {
        var quanLy = user.CoQuyen(DanhSachQuyen.HopDongQuanLy);
        var duyet = user.CoQuyen(DanhSachQuyen.HopDongDuyet);
        return [.. MayTrangThaiHopDong.May.HanhDongHopLe(hd.TrangThai)
            .Where(h => (quanLy && HanhDongQuanLy.Contains(h)) || (duyet && HanhDongDuyet.Contains(h)))
            // 3C: in trình ký chỉ khi chờ ký (sau đó chỉ tải lại bản lưu); kích hoạt khi đã đến ngày hiệu lực.
            .Where(h => h != HanhDongHopDong.InTrinhKy || hd.TrangThai == TrangThaiHopDong.ChoKy)
            .Where(h => h != HanhDongHopDong.KichHoat || hd.NgayHieuLuc <= time.HomNay())];
    }

    /// <summary>
    /// HĐ của NV trong phạm vi xem. Toàn KS thấy mọi trạng thái; bộ phận không thấy nháp / chờ duyệt (Q6);
    /// cá nhân chỉ thấy HĐ của mình từ chờ ký, trừ đã hủy (FR-CN-01).
    /// </summary>
    private async Task<IQueryable<HopDong>> TheoPhamViAsync(CancellationToken ct)
    {
        var q = db.HopDong.AsNoTracking();
        var phamViXem = phamVi.PhamVi(Xem);
        if (phamViXem == PhamViDuLieu.ToanKhachSan) return q;
        var dsNv = (await phamVi.LocTheoPhamViAsync(db.NhanVien, Xem, ct)).Select(nv => nv.Id);
        q = q.Where(x => dsNv.Contains(x.NhanVienId) && !TrangThaiTruocKy.Contains(x.TrangThai));
        return phamViXem == PhamViDuLieu.CaNhan ? q.Where(x => x.TrangThai != TrangThaiHopDong.DaHuy) : q;
    }

    /// <summary>Chiếu sang DTO, che lương khi người gọi không có <c>XEM_LUONG</c> trên NV đó (HĐ của chính mình luôn thấy).</summary>
    private async Task<IQueryable<HopDongDto>> ChieuAsync(IQueryable<HopDong> q, CancellationToken ct)
    {
        var phamViLuong = phamVi.PhamVi(DanhSachQuyen.HopDongXemLuong);
        var tatCa = phamViLuong == PhamViDuLieu.ToanKhachSan;
        var boPhan = phamViLuong == PhamViDuLieu.BoPhan
            ? (await phamVi.LayBoPhanTrongPhamViAsync(DanhSachQuyen.HopDongXemLuong, ct))?.ToList() ?? []
            : [];
        var nvId = user.NhanVienId ?? -1;
        return q.Select(x => new HopDongCoAnLuong
        {
            X = x,
            An = !(tatCa || boPhan.Contains(x.NhanVien.BoPhanId) || x.NhanVienId == nvId),
        }).Select(HopDongDto.ChieuTu);
    }

    private static IQueryable<HopDong> Loc(IQueryable<HopDong> q, BoLocHopDong b, DateOnly? sapHetHanDen)
    {
        if (b.Loai is { Count: > 0 } loai) q = q.Where(x => loai.Contains(x.Loai));
        if (b.NhanVienId is int nvId) q = q.Where(x => x.NhanVienId == nvId);
        if (b.BoPhanId is int bp) q = q.Where(x => x.NhanVien.BoPhanId == bp);
        if (b.NhomLaoDong is { } nhom) q = q.Where(x => x.NhomLaoDong == nhom);
        if (sapHetHanDen is DateOnly den)
            q = q.Where(x => x.TrangThai == TrangThaiHopDong.HieuLuc && x.NgayHetHan <= den);
        var khoa = ChuoiTiengViet.TaoKhoaTimKiem(b.TimKiem);
        if (khoa.Length > 0)
        {
            var ma = khoa.ToUpperInvariant();
            var so = b.TimKiem!.Trim();
            q = q.Where(x => x.SoHopDong.Contains(so) || x.NhanVien.TenKhongDau.Contains(khoa)
                || x.NhanVien.MaNhanVien.Contains(ma));
        }
        return q;
    }

    private DateOnly? SapHetHanDen(BoLocHopDong b)
    {
        if (b.SapHetHanTrongNgay is not int n) return null;
        if (n < 0) throw new LoiNghiepVuException(KiemTra.MaLoi, "Số ngày sắp hết hạn không hợp lệ.");
        return time.HomNay().AddDays(n);
    }

    private async Task<DateOnly> MacDinhSapHetHanAsync(CancellationToken ct) =>
        time.HomNay().AddDays(await thamSo.LaySoNguyenAsync(MaThamSo.HdCanhBaoHetHanNgay, ct: ct));
}
