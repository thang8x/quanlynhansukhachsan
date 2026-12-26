using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Application.Services.NghiPhep.SoDu;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.Don;

/// <summary>Kết quả kiểm tra đơn – điền dần để xem trước trả được phần đã tính khi gặp lỗi.</summary>
public sealed class KetQuaKiemTraDon
{
    public IReadOnlyList<NgayTrongDonDto> Ngay { get; set; } = [];
    public IReadOnlyList<PhanBoQuyDto> PhanBo { get; set; } = [];
    public decimal? SoDuSauDon { get; set; }
    public bool CanDuyetCap2 { get; set; }
    public List<string> CanhBao { get; } = [];

    public decimal TongNgay => Ngay.Where(x => x.Tinh).Sum(x => x.SoNgay);
    public decimal? TongGio => Ngay.Any(x => x.SoGio is not null) ? Ngay.Sum(x => x.SoGio ?? 0) : null;

    /// <summary>Lượng trừ quỹ theo ngày (phép: số ngày; nghỉ bù: số giờ).</summary>
    public IReadOnlyList<NgayTru> NgayTru(LoaiQuyNghi quy) => [.. Ngay.Where(x => x.Tinh)
        .Select(x => new NgayTru(x.Ngay, quy == LoaiQuyNghi.NghiBu ? x.SoGio ?? 0 : x.SoNgay))];
}

/// <summary>Các bước kiểm tra đơn nghỉ theo thứ tự (module-4/02 §4.2 bước 1–9) – lỗi đầu tiên ném ra.</summary>
public sealed class KiemTraDonNghi(
    IAppDbContext db, ILichLamViecNguon lich, ISoDuNghiService soDu, IThamSoService thamSo, TimeProvider time)
{
    private static readonly TrangThaiDon[] ConHieuLuc =
        [TrangThaiDon.ChoDuyet, TrangThaiDon.TBPDaDuyet, TrangThaiDon.ChoGMDuyet, TrangThaiDon.DaDuyet];

    public async Task<NhanVien> LayNhanVienDangLamAsync(int nhanVienId, CancellationToken ct)
    {
        var nv = await db.NhanVien.AsNoTracking().FirstOrDefaultAsync(x => x.Id == nhanVienId, ct)
            ?? throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTimThay, "Nhân viên không tồn tại.");
        if (nv.TrangThai == TrangThaiNhanVien.DaNghiViec)
            throw new LoiNghiepVuException(MaLoiNghiPhep.NhanVienDaNghiViec, "Nhân viên đã nghỉ việc.");
        return nv;
    }

    public async Task<LoaiNghiPhep> LayLoaiDungDuocAsync(int loaiNghiPhepId, CancellationToken ct)
    {
        var loai = await db.LoaiNghiPhep.AsNoTracking().FirstOrDefaultAsync(x => x.Id == loaiNghiPhepId, ct)
            ?? throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTimThay, "Loại nghỉ không tồn tại.");
        if (!loai.DangSuDung || loai.Nhom == LoaiNghi.NghiLe)
            throw new LoiNghiepVuException(MaLoiNghiPhep.LoaiNghiNgungSuDung, "Loại nghỉ không dùng để gửi đơn.");
        return loai;
    }

    /// <param name="boQuaDonTuId">Đơn đang đổi thời gian: bỏ qua khi kiểm trùng, cộng lại tạm giữ của nó.</param>
    /// <param name="khoangCu">Khoảng cũ của đơn đang đổi – kỳ chốt kiểm cả ngày cũ (02 §4.4a).</param>
    /// <param name="kiemLyDo">false khi xem trước (chỉ cảnh báo W7002, không đòi lý do).</param>
    public async Task KiemTraAsync(KetQuaKiemTraDon kq, NhanVien nv, LoaiNghiPhep loai, ThoiGianDon tg, string? lyDo,
        int? boQuaDonTuId, (DateOnly Tu, DateOnly Den)? khoangCu, bool kiemLyDo, CancellationToken ct)
    {
        var toiDa = await thamSo.LaySoNguyenAsync(MaThamSo.DonNghiToiDaNgay, ct: ct);
        if (tg.TuNgay > tg.DenNgay || tg.DenNgay.DayNumber - tg.TuNgay.DayNumber + 1 > toiDa)
            throw new LoiNghiepVuException(MaLoiNghiPhep.DuLieuKhongHopLe,
                $"Khoảng ngày không hợp lệ (tối đa {toiDa} ngày).");

        var lichNv = (await lich.LayLichAsync([nv.Id], tg.TuNgay, tg.DenNgay, ct)).GetValueOrDefault(nv.Id) ?? [];
        kq.Ngay = TinhNgayNghi.Tinh(lichNv, loai.DonViToiThieu, loai.CachDemNgay, tg.TuNgay, tg.DenNgay,
            tg.BuoiBatDau, tg.BuoiKetThuc, tg.SoGio);

        await db.DamBaoKyMoAsync(tg.TuNgay, tg.DenNgay, ct);
        if (khoangCu is { } cu) await db.DamBaoKyMoAsync(cu.Tu, cu.Den, ct);

        await KiemTrungAsync(nv.Id, kq.Ngay, boQuaDonTuId, ct);

        if (loai.GioiHanNgay is decimal gioiHan && kq.TongNgay > gioiHan)
            throw new LoiNghiepVuException(MaLoiNghiPhep.VuotGioiHanLoaiNghi, "Vượt giới hạn ngày của loại nghỉ.",
                [gioiHan.ToString(CultureInfo.InvariantCulture)]);

        if (loai.QuyTru is LoaiQuyNghi quy) await PhanBoAsync(kq, nv.Id, quy, tg, boQuaDonTuId, ct);

        if (tg.TuNgay < time.HomNay())
        {
            if (kiemLyDo && string.IsNullOrWhiteSpace(lyDo))
                throw new LoiNghiepVuException(MaLoiNghiPhep.LyDoBatBuoc, "Đơn hồi tố phải có lý do.");
            kq.CanhBao.Add(MaLoiNghiPhep.CanhBaoHoiTo);
            // module-5 Q-M5-28: đơn cả ngày cho ngày đã có log đủ ⇒ W8042 (không chặn).
            var caNgay = kq.Ngay.Where(x => x.Tinh && (x.Buoi ?? BuoiNghi.CaNgay) == BuoiNghi.CaNgay).Select(x => x.Ngay).ToList();
            if (await ChamCong.MaCanhBaoNgayCong.CoNgayLogDuAsync(db, nv.Id, caNgay, ct))
                kq.CanhBao.Add(ChamCong.MaCanhBaoNgayCong.NghiCoLogDu);
        }
        kq.CanDuyetCap2 = loai.NguongCap2Ngay is decimal nguong && kq.TongNgay > nguong;
    }

    private async Task KiemTrungAsync(int nhanVienId, IReadOnlyList<NgayTrongDonDto> ngay, int? boQua, CancellationToken ct)
    {
        var tinh = ngay.Where(x => x.Tinh).ToDictionary(x => x.Ngay, x => x.Buoi ?? BuoiNghi.CaNgay);
        if (tinh.Count == 0) return;
        var tu = tinh.Keys.Min();
        var den = tinh.Keys.Max();
        var trung = await db.DonNghiPhepNgay.AsNoTracking()
            .Where(x => x.DonTu.NhanVienId == nhanVienId && ConHieuLuc.Contains(x.DonTu.TrangThai)
                && x.Ngay >= tu && x.Ngay <= den && (boQua == null || x.DonTuId != boQua))
            .Select(x => new { x.DonTuId, x.Ngay, x.Buoi })
            .ToListAsync(ct);
        var don = trung.FirstOrDefault(x => tinh.TryGetValue(x.Ngay, out var b) && TinhNgayNghi.ChongBuoi(b, x.Buoi));
        if (don is not null)
            throw new LoiNghiepVuException(MaLoiNghiPhep.DonNghiTrungNgay, "Trùng ngày với đơn nghỉ khác.",
                [don.DonTuId.ToString(CultureInfo.InvariantCulture)]);
    }

    private async Task PhanBoAsync(KetQuaKiemTraDon kq, int nhanVienId, LoaiQuyNghi quy, ThoiGianDon tg, int? boQua,
        CancellationToken ct)
    {
        var ngayTru = kq.NgayTru(quy);
        if (quy == LoaiQuyNghi.PhepNam)
        {
            var khaDung = await soDu.KhaDungPhepAsync(nhanVienId, boQua, ct);
            var hanTon = await soDu.HanTonAsync(tg.TuNgay.Year - 1, ct);
            kq.SoDuSauDon = PhanBoSoDu.TongKhaDung(khaDung, tg.TuNgay, _ => hanTon) - kq.TongNgay;
            var phanBo = await soDu.PhanBoPhepAsync(nhanVienId, ngayTru, boQua, ct);
            kq.PhanBo = [.. phanBo.Select(p => new PhanBoQuyDto(quy, p.NamPhep, null, p.NgayHetHan, p.SoLuong))];
            if (phanBo.Any(p => p.NamPhep < tg.TuNgay.Year)) kq.CanhBao.Add(MaLoiNghiPhep.CanhBaoTonSapHetHan);
            return;
        }
        var gio = ngayTru.Sum(x => x.SoLuong);
        var cuoi = ngayTru.Max(x => x.Ngay);
        var nguon = await soDu.NguonNghiBuAsync(nhanVienId, boQua, ct);
        kq.SoDuSauDon = nguon.Where(n => n.HanDung >= cuoi).Sum(n => n.ConLai) - gio;
        kq.PhanBo = [.. PhanBoSoDu.PhanBoNghiBu(nguon, cuoi, gio)
            .Select(p => new PhanBoQuyDto(quy, null, p.ButToanGocId, p.HanDung, p.SoGio))];
    }
}
