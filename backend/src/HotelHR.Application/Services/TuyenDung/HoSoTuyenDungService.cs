using HotelHR.Application.Common;
using HotelHR.Application.Services.DanhMucChung;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using H = HotelHR.Domain.Enums.TrangThaiHoSoTuyenDung;

namespace HotelHR.Application.Services.TuyenDung;

/// <summary>Hồ sơ ứng viên (FR-TD-05, 06, 10, 14; module-2/02 §8.2). Người gọi có <c>TUYEN_DUNG.QUAN_LY</c> (toàn KS).</summary>
public interface IHoSoTuyenDungService
{
    Task<HoSoTuyenDungDto> TaoAsync(TaoHoSoTuyenDungLenh lenh, CancellationToken ct = default);
    Task<HoSoTuyenDungDto> CapNhatAsync(CapNhatHoSoTuyenDungLenh lenh, CancellationToken ct = default);
    Task<HoSoTuyenDungDto> ChuyenTrangThaiAsync(ChuyenTrangThaiHoSoTuyenDungLenh lenh, CancellationToken ct = default);
    /// <summary>Hồ sơ mới ở phiếu đích (đang tuyển), sao chép cá nhân + chứng chỉ + tệp (trỏ cùng tệp); hồ sơ cũ giữ nguyên.</summary>
    Task<HoSoTuyenDungDto> SaoChepAsync(SaoChepHoSoTuyenDungLenh lenh, CancellationToken ct = default);
    Task<HoSoTuyenDungDto> CapNhatThongTinNhanViecAsync(CapNhatThongTinNhanViecLenh lenh, CancellationToken ct = default);
}

public sealed class HoSoTuyenDungService(
    IAppDbContext db, TimeProvider time, KiemTraHoSoTuyenDung kiemTra, IMaTuSinhService maTuSinh,
    IDanhMucService danhMuc, LichSuTuyenDung lichSu) : IHoSoTuyenDungService
{
    private const int DoDaiGhiChu = 1000;

    public async Task<HoSoTuyenDungDto> TaoAsync(TaoHoSoTuyenDungLenh lenh, CancellationToken ct = default)
    {
        var phieu = await PhieuDangTuyenAsync(lenh.PhieuNhuCauTuyenDungId, ct);
        var h = new HoSoTuyenDung { MaHoSo = string.Empty, HoTen = string.Empty, PhieuNhuCauTuyenDung = phieu };
        await kiemTra.GanUngVienAsync(h, lenh.ThongTin, ct);
        db.HoSoTuyenDung.Add(h);
        lichSu.HoSo(h, HanhDongTuyenDung.Tao, null, null);
        await LuuMoiAsync(h, ct);
        return await DocAsync(h.Id, ct);
    }

    public async Task<HoSoTuyenDungDto> CapNhatAsync(CapNhatHoSoTuyenDungLenh lenh, CancellationToken ct = default)
    {
        var h = await TimDuocSuaAsync(lenh.Id, lenh.RowVersion, ct);
        await kiemTra.GanUngVienAsync(h, lenh.ThongTin, ct);
        await db.LuuCoKiemTraAsync(ct);
        return await DocAsync(h.Id, ct);
    }

    public async Task<HoSoTuyenDungDto> ChuyenTrangThaiAsync(ChuyenTrangThaiHoSoTuyenDungLenh lenh, CancellationToken ct = default)
    {
        var h = await TimDuocSuaAsync(lenh.Id, lenh.RowVersion, ct);
        var truoc = h.TrangThai;
        var moi = MayTrangThaiHoSoTuyenDung.ChuyenTay.Chuyen(truoc, lenh.TrangThaiMoi);
        if (truoc == H.DeNghi && await CoDeNghiDangMoAsync(h.Id, ct))
            throw new LoiNghiepVuException(MaLoiTuyenDung.DaCoDeNghiDangMo, "Hồ sơ đã có đề nghị đang xử lý – hãy hủy đề nghị trước.");

        var ghiChu = KiemTra.TuyChon(lenh.GhiChu, "ghi chú", DoDaiGhiChu);
        if (moi == H.KhongTuyen)
        {
            if (lenh.LyDoKhongTuyenId is null)
                throw new LoiNghiepVuException(MaLoiTuyenDung.ThieuYKien, "Vui lòng chọn lý do không tuyển.");
            await danhMuc.KiemTraThuocLoaiAsync(lenh.LyDoKhongTuyenId, MaLoaiDanhMuc.LyDoKhongTuyen, ct: ct);
            KetThuc(h, lenh.LyDoKhongTuyenId.Value, ghiChu);
        }
        h.TrangThai = moi;
        lichSu.HoSo(h, HanhDongTuyenDung.ChuyenTrangThai, truoc, ghiChu);
        await db.LuuCoKiemTraAsync(ct);
        return await DocAsync(h.Id, ct);
    }

    public async Task<HoSoTuyenDungDto> SaoChepAsync(SaoChepHoSoTuyenDungLenh lenh, CancellationToken ct = default)
    {
        var goc = await db.HoSoTuyenDung.Include(x => x.ChungChi).Include(x => x.Tep)
            .FirstOrDefaultAsync(x => x.Id == lenh.Id, ct)
            ?? throw new LoiNghiepVuException(MaLoiTuyenDung.HoSoKhongTonTai, "Hồ sơ tuyển dụng không tồn tại.");
        if (goc.DaAnDanh) throw new LoiNghiepVuException(MaLoiTuyenDung.HoSoDaKhoa, "Hồ sơ đã ẩn danh, không sao chép được.");
        if (goc.PhieuNhuCauTuyenDungId == lenh.PhieuNhuCauDichId)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Chọn phiếu nhu cầu khác phiếu hiện tại.");
        var phieu = await PhieuDangTuyenAsync(lenh.PhieuNhuCauDichId, ct);

        var moi = SaoChepHoSo.Tao(goc, phieu, time.HomNay());
        db.HoSoTuyenDung.Add(moi);
        lichSu.HoSo(moi, HanhDongTuyenDung.SaoChep, null, $"Sao chép từ hồ sơ {goc.MaHoSo}");
        await LuuMoiAsync(moi, ct);
        return await DocAsync(moi.Id, ct);
    }

    public async Task<HoSoTuyenDungDto> CapNhatThongTinNhanViecAsync(CapNhatThongTinNhanViecLenh lenh, CancellationToken ct = default)
    {
        var h = await TimDuocSuaAsync(lenh.Id, lenh.RowVersion, ct);
        await kiemTra.GanNhanViecAsync(h, lenh.ThongTin, ct);
        lichSu.HoSo(h, HanhDongTuyenDung.CapNhat, h.TrangThai, "Cập nhật thông tin nhận việc");
        await db.LuuCoKiemTraAsync(ct);
        return await DocAsync(h.Id, ct);
    }

    /// <summary>Kết thúc hồ sơ không tuyển – mốc tính hạn ẩn danh (BR-26).</summary>
    internal void KetThuc(HoSoTuyenDung h, int lyDoId, string? ghiChu)
    {
        h.LyDoKhongTuyenId = lyDoId;
        h.GhiChuKetQua = ghiChu;
        h.NgayKetThuc = time.HomNay();
    }

    private Task<bool> CoDeNghiDangMoAsync(int hoSoId, CancellationToken ct) =>
        db.DeNghiTuyenDung.AnyAsync(d => d.HoSoTuyenDungId == hoSoId && (d.TrangThai == TrangThaiDeNghi.Nhap
            || d.TrangThai == TrangThaiDeNghi.ChoDuyet || d.TrangThai == TrangThaiDeNghi.DaGui), ct);

    private async Task<PhieuNhuCauTuyenDung> PhieuDangTuyenAsync(int id, CancellationToken ct)
    {
        var p = await db.PhieuNhuCauTuyenDung.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new LoiNghiepVuException(MaLoiTuyenDung.PhieuKhongTonTai, "Phiếu nhu cầu không tồn tại.");
        return p.TrangThai == TrangThaiPhieuNhuCau.DangTuyen ? p
            : throw new LoiNghiepVuException(MaLoiTuyenDung.PhieuKhongDangTuyen, "Phiếu nhu cầu không ở trạng thái đang tuyển.");
    }

    private async Task<HoSoTuyenDung> TimDuocSuaAsync(int id, string rowVersion, CancellationToken ct)
    {
        var h = await db.HoSoTuyenDung.Include(x => x.ChungChi).FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new LoiNghiepVuException(MaLoiTuyenDung.HoSoKhongTonTai, "Hồ sơ tuyển dụng không tồn tại.");
        db.KiemTra(h, rowVersion);
        if (!MayTrangThaiHoSoTuyenDung.DuocSua(h.TrangThai, h.DaAnDanh))
            throw new LoiNghiepVuException(MaLoiTuyenDung.HoSoDaKhoa, "Hồ sơ đã tiếp nhận, không sửa được.");
        return h;
    }

    private Task LuuMoiAsync(HoSoTuyenDung h, CancellationToken ct) =>
        maTuSinh.LuuVoiMaTuSinhAsync(async c => h.MaHoSo = await maTuSinh.SinhMaTiepTheoAsync(
            db.HoSoTuyenDung.IgnoreQueryFilters().Select(x => x.MaHoSo),
            DinhDangMa.TienToHoSoTuyenDung, DinhDangMa.SoChuSoHoSoTuyenDung, c), ct);

    private async Task<HoSoTuyenDungDto> DocAsync(int id, CancellationToken ct) =>
        await db.HoSoTuyenDung.AsNoTracking().Where(x => x.Id == id).Select(HoSoTuyenDungDto.ChieuTu).FirstAsync(ct);
}

/// <summary>FR-TD-14: sao chép thông tin cá nhân + nhận việc + chứng chỉ + tệp (cùng đường dẫn – không sao chép vật lý).</summary>
internal static class SaoChepHoSo
{
    public static HoSoTuyenDung Tao(HoSoTuyenDung g, PhieuNhuCauTuyenDung phieu, DateOnly homNay) => new()
    {
        MaHoSo = string.Empty, PhieuNhuCauTuyenDung = phieu, HoSoGocId = g.Id, NgayNop = homNay,
        NguonUngTuyenId = g.NguonUngTuyenId, NguoiGioiThieuId = g.NguoiGioiThieuId, LuongMongMuon = g.LuongMongMuon,
        NgayCoTheDiLam = g.NgayCoTheDiLam, DongYXuLyDuLieu = true, NgayDongY = g.NgayDongY,
        HoTen = g.HoTen, TenKhongDau = g.TenKhongDau, GioiTinh = g.GioiTinh, NgaySinh = g.NgaySinh,
        NoiSinhTinhThanhId = g.NoiSinhTinhThanhId, NoiSinhChiTiet = g.NoiSinhChiTiet,
        QueQuanTinhThanhId = g.QueQuanTinhThanhId, QueQuanChiTiet = g.QueQuanChiTiet, QuocTichId = g.QuocTichId,
        SoDienThoai = g.SoDienThoai, Email = g.Email, DiaChiLienHe = g.DiaChiLienHe, TrinhDoHocVanId = g.TrinhDoHocVanId,
        ChuyenNganh = g.ChuyenNganh, KinhNghiem = g.KinhNghiem, NgoaiNgu = g.NgoaiNgu,
        SoCCCD = g.SoCCCD, NgayCapCCCD = g.NgayCapCCCD, NoiCapCCCD = g.NoiCapCCCD, DanTocId = g.DanTocId,
        TonGiaoId = g.TonGiaoId, TinhTrangHonNhan = g.TinhTrangHonNhan, DiaChiThuongTru = g.DiaChiThuongTru,
        DiaChiTamTru = g.DiaChiTamTru, MaSoThue = g.MaSoThue, MaSoBHXH = g.MaSoBHXH, NganHangId = g.NganHangId,
        ChiNhanhNganHang = g.ChiNhanhNganHang, SoTaiKhoan = g.SoTaiKhoan, ChuTaiKhoan = g.ChuTaiKhoan,
        LienHeKhanCapTen = g.LienHeKhanCapTen, LienHeKhanCapSdt = g.LienHeKhanCapSdt, AnhDaiDien = g.AnhDaiDien,
        NhanVienCuId = g.NhanVienCuId, TrangThai = TrangThaiHoSoTuyenDung.Moi,
        ChungChi = [.. g.ChungChi.Select(c => new HoSoTuyenDungChungChi
        {
            Loai = c.Loai, Ten = c.Ten, SoHieu = c.SoHieu, NoiCap = c.NoiCap, NgayCap = c.NgayCap, NgayHetHan = c.NgayHetHan,
        })],
        Tep = [.. g.Tep.Select(t => new HoSoTuyenDungTep
        {
            Loai = t.Loai, TenFile = t.TenFile, DuongDan = t.DuongDan, KieuNoiDung = t.KieuNoiDung, KichThuoc = t.KichThuoc,
        })],
    };
}
