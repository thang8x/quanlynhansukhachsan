using HotelHR.Application.Common;
using HotelHR.Application.Services.TaiKhoan;
using HotelHR.Application.Services.ToChuc;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.QuyetDinh;

/// <summary>
/// Ghi thay đổi của từng loại QĐ khi áp dụng (02 §7.2) – gọi bên trong transaction của
/// <see cref="ApDungQuyetDinhService"/>, chưa SaveChanges. Lỗi nghiệp vụ ném ra ⇒ rollback toàn bộ.
/// </summary>
public sealed class ApDungTheoLoai(
    IAppDbContext db, KiemTraQuyetDinh kiemTra, IBoPhanService boPhan, IThuHoiTaiKhoanNhanVien taiKhoan,
    HopDongLaoDong.IChamDutHopDongService chamDut, NghiPhep.NghiViec.IChotNghiViec chotNghiViec)
{
    /// <returns>Id tài khoản bị vô hiệu (thôi việc) để xóa cache phiên sau commit.</returns>
    public async Task<int?> ApDungAsync(QuyetDinhNhanSu qd, NhanVien nv, CancellationToken ct)
    {
        switch (qd.Loai)
        {
            case LoaiQuyetDinh.TiepNhan or LoaiQuyetDinh.DieuChuyen:
                await CongTacAsync(qd, nv, ct);
                return null;
            case LoaiQuyetDinh.BoNhiem:
                await BoNhiemAsync(qd, nv, ct);
                return null;
            case LoaiQuyetDinh.MienNhiem:
                await MienNhiemAsync(qd, nv, ct);
                return null;
            case LoaiQuyetDinh.ThoiViec:
                return await ThoiViecAsync(qd, nv, ct);
            case LoaiQuyetDinh.KhenThuong or LoaiQuyetDinh.KyLuat:
                return null; // chỉ lưu hồ sơ – khoản tiền đưa vào biến động lương ở M5
            case LoaiQuyetDinh.ThayDoiLuong:
                return null; // 3D: lương đổi qua phụ lục sinh khi ký QĐ – áp dụng không đổi hồ sơ NV
            default:
                throw new LoiNghiepVuException(MaLoiQuyetDinh.LoaiChuaHoTro, "Loại quyết định chưa được hỗ trợ.");
        }
    }

    private async Task CongTacAsync(QuyetDinhNhanSu qd, NhanVien nv, CancellationToken ct)
    {
        int boPhanMoi = qd.BoPhanMoiId!.Value, chucDanhMoi = qd.ChucDanhMoiId!.Value;
        if (!await db.BoPhan.AnyAsync(b => b.Id == boPhanMoi && b.DangHoatDong, ct))
            throw new LoiNghiepVuException("BO_PHAN_DA_NGUNG", "Bộ phận mới đã ngừng hoạt động.");

        // Tái tuyển (B2E.6): tiếp nhận đã ghi dòng TaiTuyen gắn QĐ này (giữ công tác cũ + snapshot) ⇒ chỉ cập nhật phần mới.
        var ls = await db.LichSuCongTac.FirstOrDefaultAsync(x => x.QuyetDinhId == qd.Id, ct);
        if (ls is null)
        {
            ls = new LichSuCongTac
            {
                NhanVienId = nv.Id, QuyetDinhId = qd.Id, LoaiThayDoi = LoaiThayDoi(qd, nv),
                BoPhanCuId = nv.BoPhanId, ChucDanhCuId = nv.ChucDanhId, CapBacCuId = nv.CapBacId, NhomLaoDongCu = nv.NhomLaoDong,
            };
            db.LichSuCongTac.Add(ls);
        }
        ls.NgayHieuLuc = qd.NgayHieuLuc;
        var doiBoPhan = boPhanMoi != nv.BoPhanId;
        var nhomMacDinh = doiBoPhan
            ? await db.BoPhan.Where(b => b.Id == boPhanMoi).Select(b => b.NhomLaoDongMacDinh).FirstAsync(ct)
            : nv.NhomLaoDong;
        nv.BoPhanId = boPhanMoi;
        nv.ChucDanhId = chucDanhMoi;
        nv.CapBacId = qd.CapBacMoiId ?? nv.CapBacId;
        nv.NhomLaoDong = qd.NhomLaoDongMoi ?? nhomMacDinh;
        ls.BoPhanMoiId = nv.BoPhanId;
        ls.ChucDanhMoiId = nv.ChucDanhId;
        ls.CapBacMoiId = nv.CapBacId;
        ls.NhomLaoDongMoi = nv.NhomLaoDong;

        if (doiBoPhan) await DongNhiemKyNgoaiBoPhanAsync(qd, nv, ct);
    }

    private static LoaiThayDoiCongTac LoaiThayDoi(QuyetDinhNhanSu qd, NhanVien nv) =>
        qd.Loai == LoaiQuyetDinh.TiepNhan ? LoaiThayDoiCongTac.TiepNhan
        : qd.BoPhanMoiId != nv.BoPhanId ? LoaiThayDoiCongTac.DieuChuyen
        : qd.ChucDanhMoiId != nv.ChucDanhId ? LoaiThayDoiCongTac.ThayDoiChucDanh
        : qd.CapBacMoiId is int cb && cb != nv.CapBacId ? LoaiThayDoiCongTac.ThayDoiCapBac
        : LoaiThayDoiCongTac.ThayDoiNhomLaoDong;

    /// <summary>
    /// Điều chuyển sang bộ phận không còn thuộc bộ phận của chức vụ đang giữ ⇒ đóng nhiệm kỳ đó (gắn QĐ này),
    /// TBP ⇒ gỡ trưởng bộ phận (BR-15: người giữ chức vụ phải thuộc bộ phận).
    /// </summary>
    private async Task DongNhiemKyNgoaiBoPhanAsync(QuyetDinhNhanSu qd, NhanVien nv, CancellationToken ct)
    {
        var bangCha = await boPhan.BangChaAsync(ct);
        var dangMo = await kiemTra.NhiemKyMo(qd.NgayHieuLuc).Include(n => n.ChucVu)
            .Where(n => n.NhanVienId == nv.Id).ToListAsync(ct);
        foreach (var nk in dangMo.Where(n => !CayBoPhan.HauDueVaChinhNo(n.BoPhanId, bangCha).Contains(nv.BoPhanId)))
            await DongAsync(nk, qd, ct);
    }

    private async Task BoNhiemAsync(QuyetDinhNhanSu qd, NhanVien nv, CancellationToken ct)
    {
        int chucVuId = qd.ChucVuId!.Value, boPhanId = qd.BoPhanMoiId!.Value;
        var chucVu = await db.ChucVu.FirstOrDefaultAsync(c => c.Id == chucVuId && c.DangHoatDong, ct)
            ?? throw new LoiNghiepVuException(MaLoiQuyetDinh.ChucVuKhongTonTai, "Chức vụ không tồn tại hoặc đã ngừng.");
        var bp = await db.BoPhan.FirstOrDefaultAsync(b => b.Id == boPhanId && b.DangHoatDong, ct)
            ?? throw new LoiNghiepVuException("BO_PHAN_DA_NGUNG", "Bộ phận không tồn tại hoặc đã ngừng hoạt động.");
        var laTbp = chucVu.Ma == ChucVuHeThong.TruongBoPhan;
        var mo = kiemTra.NhiemKyMo(qd.NgayHieuLuc);

        // BR-15: một chức vụ chính đang mở / NV; không trùng chính chức vụ đó ở bộ phận đó.
        if (await mo.AnyAsync(n => n.NhanVienId == nv.Id
                && ((!qd.LaKiemNhiem && !n.LaKiemNhiem) || (n.ChucVuId == chucVuId && n.BoPhanId == boPhanId)), ct))
            throw new LoiNghiepVuException(MaLoiQuyetDinh.TrungNhiemKy,
                "Nhân viên đang giữ một chức vụ chính – lập quyết định miễn nhiệm trước hoặc chọn kiêm nhiệm.");
        if (laTbp)
        {
            if (!CayBoPhan.HauDueVaChinhNo(boPhanId, await boPhan.BangChaAsync(ct)).Contains(nv.BoPhanId))
                throw new LoiNghiepVuException(MaLoiQuyetDinh.TbpKhongThuocBoPhan,
                    "Trưởng bộ phận phải là nhân viên thuộc bộ phận đó.");
            if (await mo.AnyAsync(n => n.BoPhanId == boPhanId && n.ChucVuId == chucVuId && n.NhanVienId != nv.Id, ct))
                throw new LoiNghiepVuException(MaLoiQuyetDinh.TrungNhiemKy,
                    "Bộ phận đã có trưởng bộ phận đang giữ nhiệm kỳ – lập quyết định miễn nhiệm trước.");
        }

        db.BoNhiemChucVu.Add(new BoNhiemChucVu
        {
            NhanVienId = nv.Id, ChucVuId = chucVuId, BoPhanId = boPhanId, TuNgay = qd.NgayHieuLuc,
            DenNgay = qd.NgayHetHieuLuc, LaKiemNhiem = qd.LaKiemNhiem, QuyetDinhBoNhiemId = qd.Id,
        });
        if (laTbp) bp.TruongBoPhanId = nv.Id;
    }

    private async Task MienNhiemAsync(QuyetDinhNhanSu qd, NhanVien nv, CancellationToken ct)
    {
        var dsNhiemKy = await kiemTra.NhiemKyMo(qd.NgayHieuLuc).Include(n => n.ChucVu)
            .Where(n => n.NhanVienId == nv.Id && n.ChucVuId == qd.ChucVuId && n.BoPhanId == qd.BoPhanMoiId)
            .ToListAsync(ct);
        if (dsNhiemKy.Count == 0)
            throw new LoiNghiepVuException(MaLoiQuyetDinh.KhongGiuChucVu,
                "Nhân viên không giữ chức vụ này tại bộ phận đã chọn.");
        foreach (var nk in dsNhiemKy) await DongAsync(nk, qd, ct);
    }

    private async Task<int?> ThoiViecAsync(QuyetDinhNhanSu qd, NhanVien nv, CancellationToken ct)
    {
        if (qd.NgayHieuLuc < nv.NgayVaoLam) // BR-16
            throw new LoiNghiepVuException(MaLoiQuyetDinh.KhoangNgay, "Ngày nghỉ việc phải từ ngày vào làm trở đi.");

        db.LichSuCongTac.Add(new LichSuCongTac
        {
            NhanVienId = nv.Id, QuyetDinhId = qd.Id, NgayHieuLuc = qd.NgayHieuLuc, LoaiThayDoi = LoaiThayDoiCongTac.NghiViec,
            BoPhanCuId = nv.BoPhanId, ChucDanhCuId = nv.ChucDanhId, CapBacCuId = nv.CapBacId, NhomLaoDongCu = nv.NhomLaoDong,
            GhiChu = qd.NoiDung is { Length: > 500 } nd ? nd[..500] : qd.NoiDung,
        });
        nv.TrangThai = TrangThaiNhanVien.DaNghiViec;
        nv.NgayNghiViec = qd.NgayHieuLuc;
        nv.LyDoNghiViecId = qd.LyDoNghiViecId;
        nv.GhiChuNghiViec = qd.NoiDung is { Length: > 500 } g ? g[..500] : qd.NoiDung;

        // Đóng mọi nhiệm kỳ còn mở (kể cả kết thúc sau ngày nghỉ) – bản ghi miễn nhiệm gắn cùng QĐ (BR-16).
        var dangMo = await kiemTra.NhiemKyMo(qd.NgayHieuLuc).Include(n => n.ChucVu)
            .Where(n => n.NhanVienId == nv.Id).ToListAsync(ct);
        foreach (var nk in dangMo) await DongAsync(nk, qd, ct);
        await chamDut.TheoQuyetDinhAsync(nv.Id, qd, ct); // 3D – BR-43
        await chotNghiViec.ChotAsync(nv.Id, qd.NgayHieuLuc, qd.Id, ct); // M4 4E – 02 §7: hủy / rút ngắn đơn, chốt phép + nghỉ bù
        // TODO(M6): sinh biến động BHXH giảm lao động.
        return await taiKhoan.VoHieuHoaAsync(nv.Id, ct);
    }

    /// <summary>Đóng nhiệm kỳ tại ngày hiệu lực QĐ; nhiệm kỳ TBP ⇒ gỡ trưởng bộ phận nếu đang là người này.</summary>
    private async Task DongAsync(BoNhiemChucVu nk, QuyetDinhNhanSu qd, CancellationToken ct)
    {
        nk.DenNgay = qd.NgayHieuLuc < nk.TuNgay ? nk.TuNgay : qd.NgayHieuLuc;
        nk.QuyetDinhMienNhiemId = qd.Id;
        if (nk.ChucVu.Ma != ChucVuHeThong.TruongBoPhan) return;
        var bp = await db.BoPhan.FirstAsync(b => b.Id == nk.BoPhanId, ct);
        if (bp.TruongBoPhanId == nk.NhanVienId) bp.TruongBoPhanId = null;
    }
}
