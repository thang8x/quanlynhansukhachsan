using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HotelHR.Application.Services.TuyenDung;

/// <summary>
/// Ẩn danh hóa hồ sơ không tuyển (FR-TD-15, BR-26; 02 §8.6). Giữ: mã hồ sơ, phiếu, nguồn, trạng thái, lý do, năm sinh,
/// giới tính, người giới thiệu (NV), điểm phỏng vấn. Xóa mọi dữ liệu cá nhân còn lại, tệp (vật lý khi không còn ai dùng).
/// </summary>
public interface IAnDanhHoSoTuyenDungService
{
    /// <summary>HR ẩn danh ngay theo yêu cầu ứng viên – hồ sơ phải đã "không tuyển".</summary>
    Task<HoSoTuyenDungDto> AnDanhAsync(int id, CancellationToken ct = default);

    /// <summary>Job: hồ sơ không tuyển kết thúc trước hôm nay − N tháng (<c>TUYEN_DUNG_THOI_HAN_LUU_THANG</c>).</summary>
    Task<int> AnDanhDenHanAsync(CancellationToken ct = default);
}

public sealed partial class AnDanhHoSoTuyenDungService(
    IAppDbContext db, IThamSoService thamSo, ILuuTruTep luuTru, TimeProvider time, LichSuTuyenDung lichSu,
    ILogger<AnDanhHoSoTuyenDungService> logger) : IAnDanhHoSoTuyenDungService
{
    public async Task<HoSoTuyenDungDto> AnDanhAsync(int id, CancellationToken ct = default)
    {
        await AnDanhMotAsync(id, ct);
        return await db.HoSoTuyenDung.AsNoTracking().Where(h => h.Id == id).Select(HoSoTuyenDungDto.ChieuTu).FirstAsync(ct);
    }

    public async Task<int> AnDanhDenHanAsync(CancellationToken ct = default)
    {
        var homNay = time.HomNay();
        var soThang = await thamSo.LaySoNguyenAsync(MaThamSo.TuyenDungThoiHanLuuThang, homNay, ct);
        var moc = homNay.AddMonths(-soThang);
        var dsId = await db.HoSoTuyenDung.AsNoTracking()
            .Where(h => h.TrangThai == TrangThaiHoSoTuyenDung.KhongTuyen && !h.DaAnDanh && h.NgayKetThuc < moc)
            .OrderBy(h => h.Id).Select(h => h.Id).ToListAsync(ct);

        var soXong = 0;
        foreach (var id in dsId)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                await AnDanhMotAsync(id, ct);
                soXong++;
            }
#pragma warning disable CA1031 // một hồ sơ lỗi không dừng cả lô – lần chạy sau thử lại
            catch (Exception ex) when (ex is not OperationCanceledException)
#pragma warning restore CA1031
            {
                LogLoi(logger, id, ex);
            }
        }
        return soXong;
    }

    private async Task AnDanhMotAsync(int id, CancellationToken ct)
    {
        var dsTep = await db.TrongTransactionAsync(async c =>
        {
            var h = await db.HoSoTuyenDung.Include(x => x.Tep).Include(x => x.ChungChi).Include(x => x.PhongVan)
                .FirstOrDefaultAsync(x => x.Id == id, c)
                ?? throw new LoiNghiepVuException(MaLoiTuyenDung.HoSoKhongTonTai, "Hồ sơ tuyển dụng không tồn tại.");
            if (h.DaAnDanh) throw new LoiNghiepVuException(MaLoiTuyenDung.HoSoDaKhoa, "Hồ sơ đã ẩn danh.");
            MayTrangThaiHoSoTuyenDung.NghiepVu.Chuyen(h.TrangThai, HanhDongTuyenDung.AnDanh);

            var duongDan = h.Tep.Select(t => t.DuongDan).Append(h.AnhDaiDien).OfType<string>().ToList();
            XoaDuLieuCaNhan(h);
            foreach (var t in h.Tep.ToList()) h.Tep.Remove(t);
            foreach (var cc in h.ChungChi.ToList()) h.ChungChi.Remove(cc);
            foreach (var pv in h.PhongVan) pv.NhanXet = null; // giữ điểm
            h.DaAnDanh = true;
            h.NgayAnDanh = time.GetUtcNow().UtcDateTime;
            lichSu.HoSo(h, HanhDongTuyenDung.AnDanh, h.TrangThai, null);
            await db.SaveChangesAsync(c);
            return duongDan;
        }, ct);
        await TepDungChung.XoaNeuKhongConDungAsync(db, luuTru, dsTep, ct); // sau commit – tệp có thể còn dùng chung
    }

    private static void XoaDuLieuCaNhan(HoSoTuyenDung h)
    {
        h.HoTen = $"Ứng viên {h.MaHoSo}";
        h.TenKhongDau = ChuoiTiengViet.TaoKhoaTimKiem(h.HoTen);
        h.NgaySinh = new DateOnly(h.NgaySinh.Year, 1, 1);
        h.LuongMongMuon = null; h.NgayCoTheDiLam = null;
        h.NoiSinhTinhThanhId = null; h.NoiSinhChiTiet = null; h.QueQuanTinhThanhId = null; h.QueQuanChiTiet = null;
        h.QuocTichId = null; h.SoDienThoai = null; h.Email = null; h.DiaChiLienHe = null;
        h.TrinhDoHocVanId = null; h.ChuyenNganh = null; h.KinhNghiem = null; h.NgoaiNgu = null;
        h.SoCCCD = null; h.NgayCapCCCD = null; h.NoiCapCCCD = null; h.DanTocId = null; h.TonGiaoId = null;
        h.TinhTrangHonNhan = null; h.DiaChiThuongTru = null; h.DiaChiTamTru = null; h.MaSoThue = null; h.MaSoBHXH = null;
        h.NganHangId = null; h.ChiNhanhNganHang = null; h.SoTaiKhoan = null; h.ChuTaiKhoan = null;
        h.LienHeKhanCapTen = null; h.LienHeKhanCapSdt = null; h.AnhDaiDien = null; h.NhanVienCuId = null;
        h.GhiChuKetQua = null;
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Ẩn danh hồ sơ tuyển dụng {Id} lỗi")]
    private static partial void LogLoi(ILogger logger, int id, Exception ex);
}
