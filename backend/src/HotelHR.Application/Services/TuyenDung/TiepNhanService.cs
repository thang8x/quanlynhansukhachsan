using System.Text.Json;
using HotelHR.Application.Common;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.TaiKhoan;
using HotelHR.Application.Services.ToChuc;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using A = HotelHR.Domain.Enums.HanhDongTuyenDung;

namespace HotelHR.Application.Services.TuyenDung;

/// <summary>
/// Tiếp nhận ứng viên thành NV – một transaction (FR-TD-11/12, BR-22, BR-24; module-2/02 §8.4): NV mới hoặc tái tuyển,
/// chứng chỉ, tài liệu (trỏ cùng tệp), QĐ tiếp nhận nháp, hồ sơ đã tiếp nhận, phiếu +1 (đủ ⇒ hoàn thành).
/// </summary>
public interface ITiepNhanService
{
    Task<KetQuaTiepNhanDto> TiepNhanAsync(TiepNhanUngVienLenh lenh, CancellationToken ct = default);
    Task<IReadOnlyList<string>> TruongConThieuAsync(int hoSoId, CancellationToken ct = default);
    /// <summary>DataLoader <c>NhanVien.nguonTuyenDung</c>: theo Id hồ sơ tuyển dụng của NV.</summary>
    Task<IReadOnlyDictionary<int, NguonTuyenDungNhanVienDto>> NguonTuyenDungAsync(IReadOnlyCollection<int> dsHoSoId, CancellationToken ct = default);
}

public sealed class TiepNhanService(
    IAppDbContext db, TimeProvider time, KiemTraTiepNhan kiemTra, IKiemTraTrungUngVien trung, IChucDanhService chucDanh,
    IMaTuSinhService maTuSinh, IThuHoiTaiKhoanNhanVien taiKhoan, LichSuTuyenDung lichSu,
    HopDongLaoDong.HopDongTuTuyenDung hopDong) : ITiepNhanService
{
    public Task<IReadOnlyList<string>> TruongConThieuAsync(int hoSoId, CancellationToken ct = default) =>
        kiemTra.TruongConThieuAsync(hoSoId, null, ct);

    public async Task<IReadOnlyDictionary<int, NguonTuyenDungNhanVienDto>> NguonTuyenDungAsync(
        IReadOnlyCollection<int> dsHoSoId, CancellationToken ct = default) =>
        await db.HoSoTuyenDung.AsNoTracking().Where(h => dsHoSoId.Contains(h.Id))
            .Select(h => new NguonTuyenDungNhanVienDto(h.Id, h.MaHoSo, h.NguonUngTuyenId, h.PhieuNhuCauTuyenDungId,
                h.PhieuNhuCauTuyenDung.SoPhieu))
            .ToDictionaryAsync(x => x.HoSoTuyenDungId, ct);

    public async Task<KetQuaTiepNhanDto> TiepNhanAsync(TiepNhanUngVienLenh lenh, CancellationToken ct = default)
    {
        return await db.TrongTransactionAsync(c => ThucHienAsync(lenh, c), ct);
    }

    private async Task<KetQuaTiepNhanDto> ThucHienAsync(TiepNhanUngVienLenh l, CancellationToken ct)
    {
        var h = await db.HoSoTuyenDung.Include(x => x.ChungChi).Include(x => x.Tep)
            .FirstOrDefaultAsync(x => x.Id == l.HoSoTuyenDungId, ct)
            ?? throw new LoiNghiepVuException(MaLoiTuyenDung.HoSoKhongTonTai, "Hồ sơ tuyển dụng không tồn tại.");
        db.KiemTra(h, l.RowVersionHoSo);
        if (h.DaAnDanh) throw new LoiNghiepVuException(MaLoiTuyenDung.HoSoDaKhoa, "Hồ sơ đã ẩn danh.");
        var truocHoSo = h.TrangThai;
        var moiHoSo = MayTrangThaiHoSoTuyenDung.NghiepVu.Chuyen(truocHoSo, A.TiepNhan);

        // BR-24: đủ trường, có đề nghị đồng ý, phiếu đang tuyển & chưa đủ số.
        var thieu = await kiemTra.TruongConThieuAsync(h.Id, l.BoPhanId, ct);
        if (thieu.Count > 0)
            throw new LoiNghiepVuException(MaLoiTuyenDung.ThieuThongTinTiepNhan,
                $"Còn thiếu thông tin để tiếp nhận: {string.Join(", ", thieu)}.");
        var deNghi = await db.DeNghiTuyenDung.AsNoTracking()
            .Where(d => d.HoSoTuyenDungId == h.Id && d.TrangThai == TrangThaiDeNghi.DongY)
            .OrderByDescending(d => d.LanDeNghi).FirstAsync(ct);
        var phieu = await db.PhieuNhuCauTuyenDung.AsNoTracking().FirstAsync(p => p.Id == h.PhieuNhuCauTuyenDungId, ct);
        DamBaoRowVersion(phieu.RowVersion, l.RowVersionPhieu);
        if (phieu.TrangThai != TrangThaiPhieuNhuCau.DangTuyen)
            throw new LoiNghiepVuException(MaLoiTuyenDung.PhieuKhongDangTuyen, "Phiếu nhu cầu không ở trạng thái đang tuyển.");
        await KiemTraCongViecAsync(l, h, ct);

        // BR-22 / BR-02 lần cuối – trong transaction.
        var trungKq = await trung.DamBaoKhongChanAsync(h.SoCCCD, null, null, h.Id, ct);
        var nvCu = trungKq.NhanVienCuId is int cuId ? await db.NhanVien.FirstAsync(n => n.Id == cuId, ct) : null;
        await KiemTraDuyNhatAsync(h, nvCu?.Id, ct);

        // Phiếu +1 nguyên tử: hai HR tiếp nhận slot cuối cùng lúc ⇒ chỉ một người thành công.
        var homNay = time.HomNay();
        var soDong = await db.PhieuNhuCauTuyenDung
            .Where(p => p.Id == phieu.Id && p.TrangThai == TrangThaiPhieuNhuCau.DangTuyen && p.SoDaTiepNhan < p.SoLuong)
            .ExecuteUpdateAsync(s => s
                .SetProperty(p => p.SoDaTiepNhan, p => p.SoDaTiepNhan + 1)
                .SetProperty(p => p.TrangThai, p => p.SoDaTiepNhan + 1 >= p.SoLuong
                    ? TrangThaiPhieuNhuCau.HoanThanh : TrangThaiPhieuNhuCau.DangTuyen), ct);
        if (soDong == 0)
            throw new LoiNghiepVuException(MaLoiTuyenDung.PhieuDaDuSoLuong, "Phiếu đã tuyển đủ số lượng.");
        var phieuSau = phieu.SoDaTiepNhan + 1 >= phieu.SoLuong ? TrangThaiPhieuNhuCau.HoanThanh : TrangThaiPhieuNhuCau.DangTuyen;
        lichSu.PhieuTheoId(phieu.Id, A.TiepNhan, phieu.TrangThai, phieuSau, $"Tiếp nhận {h.MaHoSo} – {h.HoTen}");

        // NV: tái tuyển cập nhật hồ sơ cũ (giữ mã) hoặc tạo mới.
        var laTaiTuyen = nvCu is not null;
        var snapshot = nvCu is null ? null : AnhXaHoSoNhanVien.Chup(nvCu);
        var nv = nvCu ?? new NhanVien
        {
            MaNhanVien = await maTuSinh.SinhMaTiepTheoAsync(db.NhanVien.IgnoreQueryFilters().Select(x => x.MaNhanVien),
                DinhDangMa.TienToNhanVien, DinhDangMa.SoChuSoNhanVien, ct),
            HoTen = h.HoTen, TrangThaiBaoHiem = TrangThaiBaoHiem.ChuaThamGia, TinhTrangCuTru = TinhTrangCuTru.CuTru,
        };
        AnhXaHoSoNhanVien.ChepCaNhan(h, nv);
        AnhXaHoSoNhanVien.ChepCongViec(l, deNghi.SoNgayThuViec, nv);
        nv.HoSoTuyenDungId = h.Id;
        if (nvCu is null) db.NhanVien.Add(nv);

        foreach (var c in h.ChungChi)
            nv.ChungChi.Add(new ChungChi
            {
                Loai = c.Loai, Ten = c.Ten, SoHieu = c.SoHieu, NoiCap = c.NoiCap, NgayCap = c.NgayCap, NgayHetHan = c.NgayHetHan,
            });
        foreach (var t in h.Tep)
            nv.TaiLieu.Add(new TaiLieu
            {
                Loai = t.Loai, TenFile = t.TenFile, DuongDan = t.DuongDan, KieuNoiDung = t.KieuNoiDung, KichThuoc = t.KichThuoc,
                MoTa = $"Từ hồ sơ tuyển dụng {h.MaHoSo}",
            });

        // 3D (NK-05, Q-3D-11): HĐ nháp theo đề nghị – HR rà soát, trình duyệt sau.
        var hdNhap = await hopDong.SinhNhapAsync(nv, h, deNghi, l.BoPhanId, l.ChucDanhId, l.NhomLaoDong, l.NgayVaoLam, ct);
        var qd = new QuyetDinhNhanSu
        {
            Loai = LoaiQuyetDinh.TiepNhan, NhanVien = nv, TrangThai = TrangThaiQuyetDinh.Nhap, NgayHieuLuc = l.NgayVaoLam,
            BoPhanMoiId = l.BoPhanId, ChucDanhMoiId = l.ChucDanhId, CapBacMoiId = l.CapBacId, NhomLaoDongMoi = l.NhomLaoDong,
            NoiDung = $"Tiếp nhận từ hồ sơ tuyển dụng {h.MaHoSo} (phiếu {phieu.SoPhieu}).",
        };
        db.QuyetDinhNhanSu.Add(qd);
        if (laTaiTuyen)
            db.LichSuCongTac.Add(new LichSuCongTac
            {
                NhanVien = nv, QuyetDinh = qd, LoaiThayDoi = LoaiThayDoiCongTac.TaiTuyen, NgayHieuLuc = l.NgayVaoLam,
                BoPhanCuId = snapshot!.BoPhanId, ChucDanhCuId = snapshot.ChucDanhId, CapBacCuId = snapshot.CapBacId,
                NhomLaoDongCu = snapshot.NhomLaoDong, BoPhanMoiId = l.BoPhanId, ChucDanhMoiId = l.ChucDanhId,
                CapBacMoiId = l.CapBacId, NhomLaoDongMoi = l.NhomLaoDong, GhiChu = JsonSerializer.Serialize(snapshot),
            });

        h.NhanVien = nv;
        h.QuyetDinhTiepNhan = qd;
        h.TrangThai = moiHoSo;
        h.NgayKetThuc = homNay;
        lichSu.HoSo(h, A.TiepNhan, truocHoSo, laTaiTuyen ? "Tái tuyển" : null);
        await db.LuuCoKiemTraAsync(ct);

        var tk = await taiKhoan.TaiKhoanCuaNhanVienAsync(nv.Id, ct);
        return new KetQuaTiepNhanDto(nv.Id, qd.Id, laTaiTuyen, tk is { DangHoatDong: false } ? tk.Id : null, tk is null,
            hdNhap.Id);
    }

    private async Task KiemTraCongViecAsync(TiepNhanUngVienLenh l, HoSoTuyenDung h, CancellationToken ct)
    {
        if (!await db.BoPhan.AnyAsync(b => b.Id == l.BoPhanId && b.DangHoatDong, ct))
            throw new LoiNghiepVuException("BO_PHAN_DA_NGUNG", "Bộ phận đã ngừng hoạt động.");
        await chucDanh.KiemTraThuocBoPhanAsync(l.ChucDanhId, l.BoPhanId, ct);
        if (l.CapBacId is int cb && !await db.CapBac.AnyAsync(c => c.Id == cb, ct))
            throw new LoiNghiepVuException("CAP_BAC_KHONG_TON_TAI", "Cấp bậc không tồn tại.");
        if (l.QuanLyTrucTiepId is int ql && !await db.NhanVien.AnyAsync(n => n.Id == ql && n.TrangThai != TrangThaiNhanVien.DaNghiViec, ct))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Quản lý trực tiếp không hợp lệ.");
        var homNay = time.HomNay();
        if (l.NgayVaoLam > homNay.AddDays(DinhDangNhanVien.SoNgayVaoLamToiDaTuongLai))
            throw new LoiNghiepVuException(KiemTra.MaLoi,
                $"Ngày vào làm không quá {DinhDangNhanVien.SoNgayVaoLamToiDaTuongLai} ngày kể từ hôm nay.");
        if (DinhDangNhanVien.Tuoi(h.NgaySinh, l.NgayVaoLam) < DinhDangNhanVien.TuoiToiThieu)
            throw new LoiNghiepVuException("CHUA_DU_TUOI_LAO_DONG", $"Người lao động phải đủ {DinhDangNhanVien.TuoiToiThieu} tuổi.");
    }

    /// <summary>BR-02: CCCD / MST / mã BHXH duy nhất giữa các NV (trừ chính NV tái tuyển).</summary>
    private async Task KiemTraDuyNhatAsync(HoSoTuyenDung h, int? nvCuId, CancellationToken ct)
    {
        if (h.MaSoThue is { } mst && await db.NhanVien.AnyAsync(n => n.MaSoThue == mst && n.Id != nvCuId, ct))
            throw new LoiNghiepVuException("MA_SO_THUE_DA_TON_TAI", "Mã số thuế đã thuộc nhân viên khác.");
        if (h.MaSoBHXH is { } bh && await db.NhanVien.AnyAsync(n => n.MaSoBHXH == bh && n.Id != nvCuId, ct))
            throw new LoiNghiepVuException("MA_SO_BHXH_DA_TON_TAI", "Mã số BHXH đã thuộc nhân viên khác.");
    }

    /// <summary>Phiếu đọc không theo dõi (cập nhật bằng ExecuteUpdate) ⇒ tự so RowVersion. SQLite (test) không có rowversion.</summary>
    internal static void DamBaoRowVersion(byte[] hienTai, string rowVersion)
    {
        if (hienTai.Length == 0) return;
        byte[] gui;
        try { gui = Convert.FromBase64String(rowVersion); }
        catch (FormatException) { throw new LoiNghiepVuException(DongThoi.MaLoi, "Dữ liệu vừa được người khác cập nhật. Vui lòng tải lại."); }
        if (!hienTai.AsSpan().SequenceEqual(gui))
            throw new LoiNghiepVuException(DongThoi.MaLoi, "Dữ liệu vừa được người khác cập nhật. Vui lòng tải lại.");
    }
}
