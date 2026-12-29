using System.Diagnostics;
using System.Text.Json;
using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HotelHR.Application.Services.Luong.TinhLuong;

public sealed record TinhLuongThangLenh(int KyLuongId, string? RowVersion);

public sealed record CanhBaoLuongDto(string Ma, MucRangBuoc Muc, string MaThongBao, int? NhanVienId, IReadOnlyList<string> ChiTiet);

public sealed record TomTatTinhLuongDto(int BangLuongId, int SoNhanVien, decimal TongThucLinh, int SoCanhBaoChan, int SoCanhBao,
    IReadOnlyList<CanhBaoLuongDto> CanhBaoCapBang, int ThoiGianMs, string RowVersion);

public interface ITinhLuongService
{
    /// <summary>TL-01 <c>tinhLuongThang</c> (module-6/04 §4): khóa kỳ → nạp → engine → ghi, một transaction.</summary>
    Task<TomTatTinhLuongDto> TinhLuongThangAsync(TinhLuongThangLenh lenh, CancellationToken ct = default);
}

/// <summary>Điều phối tính lương – không chứa công thức (M6-AN-07 §3). Log thời gian từng pha, không log số tiền (KT-10).</summary>
public sealed class TinhLuongService(
    IAppDbContext db, INapDuLieuLuong nap, IGhiBangLuong ghi, ICurrentUser user, TimeProvider time, ILogger<TinhLuongService> log)
    : ITinhLuongService
{
    /// <summary>Thời gian chờ khóa kỳ trước khi trả W9001.</summary>
    public const int ChoKhoaMs = 10_000;
    private const int ThuTuPhuCapMoi = 60;

    public Task<TomTatTinhLuongDto> TinhLuongThangAsync(TinhLuongThangLenh lenh, CancellationToken ct = default) =>
        db.TrongTransactionAsync(async c =>
        {
            var dongHo = Stopwatch.StartNew();
            if (!await db.ThuKhoaUngDungAsync(TrangThaiKyLuongLuong.TaiNguyenKhoa(lenh.KyLuongId), ChoKhoaMs, c))
                throw new LoiNghiepVuException(MaLoiLuong.DangTinhLuong, "Bảng lương của kỳ đang được xử lý – thử lại sau.");

            var ky = await db.KyLuong.AsNoTracking().FirstOrDefaultAsync(k => k.Id == lenh.KyLuongId, c)
                ?? throw new LoiNghiepVuException(MaLoiLuong.KhongTimThay, "Kỳ lương không tồn tại.");
            if (ky.TrangThai == TrangThaiKyLuong.Mo)
                throw new LoiNghiepVuException(MaLoiLuong.KyLuongChuaChotCong, "Kỳ lương chưa chốt công.");

            var bang = await db.BangLuong.FirstOrDefaultAsync(b => b.KyLuongId == ky.Id, c);
            if (ky.TrangThai == TrangThaiKyLuong.DaKhoa || bang is not null && bang.TrangThai != TrangThaiBangLuong.Nhap)
                throw new LoiNghiepVuException(MaLoiLuong.BangLuongDaTrinh, "Bảng lương đã trình duyệt hoặc đã khóa – không tính lại.");
            if (bang is not null && lenh.RowVersion is { } rv) db.KiemTra(bang, rv);

            await DamBaoKhoanPhuCapAsync(c);
            var msChuanBi = dongHo.ElapsedMilliseconds;

            var duLieu = await nap.NapAsync(ky, c);
            var msNap = dongHo.ElapsedMilliseconds;
            var ketQua = EngineLuong.Tinh(duLieu);
            var msTinh = dongHo.ElapsedMilliseconds;

            var tuTrangThai = bang?.TrangThai;
            if (bang is null)
            {
                bang = new BangLuong { KyLuongId = ky.Id, TrangThai = TrangThaiBangLuong.Nhap };
                db.BangLuong.Add(bang);
                await db.SaveChangesAsync(c);
            }
            await ghi.GhiAsync(bang, ketQua, duLieu, c);
            CapNhatTieuDe(bang, ketQua, duLieu);

            var thoiGianMs = (int)dongHo.ElapsedMilliseconds;
            db.LichSuBangLuong.Add(new LichSuBangLuong
            {
                BangLuongId = bang.Id, HanhDong = HanhDongBangLuong.Tinh, TuTrangThai = tuTrangThai, DenTrangThai = TrangThaiBangLuong.Nhap,
                NguoiThucHienId = user.Id ?? 0, ThoiDiem = time.GetUtcNow().UtcDateTime,
                ThongTinThem = JsonSerializer.Serialize(new
                {
                    soNhanVien = bang.SoNhanVien, tongThucLinh = bang.TongThucLinh, soCanhBaoChan = ketQua.SoCanhBaoChan, thoiGianMs,
                }, GhiBangLuong.Json),
            });
            await db.LuuCoKiemTraAsync(c);

            log.LogInformation(
                "Tính lương kỳ {KyLuongId}: {SoNhanVien} NV, chuẩn bị {ChuanBi} ms, nạp {Nap} ms, tính {Tinh} ms, ghi {Ghi} ms",
                ky.Id, bang.SoNhanVien, msChuanBi, msNap - msChuanBi, msTinh - msNap, dongHo.ElapsedMilliseconds - msTinh);

            return new TomTatTinhLuongDto(bang.Id, bang.SoNhanVien, bang.TongThucLinh, ketQua.SoCanhBaoChan, ketQua.SoCanhBao,
                [.. ketQua.CanhBaoCapBang.Select(ChuyenDto)], (int)dongHo.ElapsedMilliseconds, DongThoi.MaHoa(bang.RowVersion ?? []));
        }, ct);

    private void CapNhatTieuDe(BangLuong bang, KetQuaKy kq, DuLieuKy d)
    {
        bang.TrangThai = TrangThaiBangLuong.Nhap;
        bang.ThoiDiemTinh = time.GetUtcNow().UtcDateTime;
        bang.CanTinhLai = false;
        bang.SoNhanVien = kq.Dong.Count;
        bang.TongThuNhap = kq.Dong.Sum(x => x.TongThuNhap);
        bang.TongBaoHiemNLD = kq.Dong.Sum(x => x.KhauTruBaoHiem);
        bang.TongThueTNCN = kq.Dong.Sum(x => x.ThueTNCN);
        bang.TongThucLinh = kq.Dong.Sum(x => x.ThucLinh);
        bang.TongSVCChiRieng = kq.Dong.Sum(x => x.TienSVCChiRieng);
        bang.HinhThucChiSVC = d.ThamSo.HinhThucChiSVC;
        bang.ThamSoSnapshot = GhiBangLuong.SnapshotBang(d, kq);
    }

    /// <summary>Loại phụ cấp chưa có khoản <c>PC_&lt;Ma&gt;</c> ⇒ tạo trong khóa (idempotent, 03 §5) – không sửa M3.</summary>
    private async Task DamBaoKhoanPhuCapAsync(CancellationToken ct)
    {
        var loai = await db.LoaiPhuCap.AsNoTracking().Select(l => new { l.Ma, l.Ten, l.ChiuThue, l.TinhBaoHiem }).ToListAsync(ct);
        var coSan = (await db.KhoanLuong.IgnoreQueryFilters().Where(k => k.Ma.StartsWith(MaKhoanHeThong.TienToPhuCap))
            .Select(k => k.Ma).ToListAsync(ct)).ToHashSet(StringComparer.Ordinal);
        var moi = loai.Where(l => MaKhoanHeThong.PhuCap(l.Ma).Length <= 30 && !coSan.Contains(MaKhoanHeThong.PhuCap(l.Ma))).ToList();
        if (moi.Count == 0) return;
        db.KhoanLuong.AddRange(moi.Select(l => new KhoanLuong
        {
            Ma = MaKhoanHeThong.PhuCap(l.Ma), Ten = l.Ten.Length <= 200 ? l.Ten : l.Ten[..200], Loai = LoaiKhoanLuong.ThuNhap,
            ChiuThue = l.ChiuThue, TinhBaoHiem = l.TinhBaoHiem, CachTinh = CachTinhKhoanLuong.TheoCong,
            ThuTuHienThi = ThuTuPhuCapMoi, LaHeThong = true,
        }));
        await db.SaveChangesAsync(ct);
    }

    internal static CanhBaoLuongDto ChuyenDto(CanhBaoTinh c) =>
        new(c.Ma, c.Muc, MaCanhBaoLuong.TraMaThongBao(c.Ma), c.NhanVienId, c.ThamSo);
}
