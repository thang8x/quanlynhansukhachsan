using System.Text.Encodings.Web;
using System.Text.Json;
using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HoSoNhanVien;

/// <summary>Ghi hồ sơ NV (FR-NV-04/05, FR-CN-02) – 02 §3.2, §3.3, §5.</summary>
public interface INhanVienGhiService
{
    Task<NhanVien> TaoAsync(TaoNhanVienLenh lenh, CancellationToken ct = default);
    Task<NhanVien> CapNhatAsync(CapNhatNhanVienLenh lenh, CancellationToken ct = default);
    Task<NhanVien> CapNhatHoSoCuaToiAsync(CapNhatHoSoCuaToiLenh lenh, CancellationToken ct = default);
}

public sealed class NhanVienGhiService(
    IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, IMaTuSinhService maTuSinh,
    ApDungTabNhanVien tab, TimeProvider time) : INhanVienGhiService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public async Task<NhanVien> TaoAsync(TaoNhanVienLenh lenh, CancellationToken ct = default)
    {
        if (lenh.TrangThaiBanDau is not (TrangThaiNhanVien.ThuViec or TrangThaiNhanVien.ChinhThuc))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Trạng thái ban đầu chỉ là Thử việc hoặc Chính thức.");
        var lyDo = KiemTra.BatBuoc(lenh.LyDoKhoiTao, "lý do tạo trực tiếp", DinhDangNhanVien.DoDaiLyDo);

        var nv = new NhanVien { MaNhanVien = string.Empty, HoTen = string.Empty, TrangThai = lenh.TrangThaiBanDau };
        tab.DinhDanh(nv, lenh.DinhDanh);
        await tab.NhanThanAsync(nv, lenh.NhanThan, ct);
        tab.GiayTo(nv, lenh.GiayTo ?? new GiayToNhanVienLenh(null, null, null, null));
        tab.BaoHiemThue(nv, lenh.BaoHiemThue ?? new BaoHiemThueNhanVienLenh(null, null, null, null, TinhTrangCuTru.CuTru, false));
        tab.LienHe(nv, lenh.LienHe);
        await tab.NganHangAsync(nv, lenh.NganHang ?? new NganHangNhanVienLenh(null, null, null, null), ct);
        await tab.CongViecAsync(nv, lenh.CongViec, ct);
        await tab.KiemTraTongTheAsync(nv, coNhanThan: true, coGiayTo: true, ct);

        db.NhanVien.Add(nv);
        await maTuSinh.LuuVoiMaTuSinhAsync(async c => nv.MaNhanVien = await maTuSinh.SinhMaTiepTheoAsync(
            db.NhanVien.IgnoreQueryFilters().Select(x => x.MaNhanVien),
            DinhDangMa.TienToNhanVien, DinhDangMa.SoChuSoNhanVien, c), ct);

        // NV tạo trực tiếp không có QĐ tiếp nhận ⇒ không ghi LichSuCongTac; audit ghi lý do (02 §3.2).
        db.AuditLog.Add(new AuditLog
        {
            ThoiDiem = time.GetUtcNow().UtcDateTime,
            NguoiThucHien = user.TenDangNhap,
            TenBang = nameof(NhanVien),
            KhoaChinh = nv.Id.ToString(System.Globalization.CultureInfo.InvariantCulture),
            HanhDong = HanhDongAudit.Them,
            GiaTriMoi = JsonSerializer.Serialize(
                new { HanhDong = "TaoTrucTiep", nv.MaNhanVien, LyDoKhoiTao = lyDo }, JsonOptions),
        });
        await db.SaveChangesAsync(ct);
        return nv;
    }

    public async Task<NhanVien> CapNhatAsync(CapNhatNhanVienLenh lenh, CancellationToken ct = default)
    {
        await phamVi.DamBaoDuocSuaHoSoAsync(lenh.Id, ct);

        var nv = await db.NhanVien.FirstAsync(x => x.Id == lenh.Id, ct);
        db.KiemTra(nv, lenh.RowVersion);
        DamBaoDuocSuaNhayCam(lenh);

        if (lenh.DinhDanh is { } dinhDanh) tab.DinhDanh(nv, dinhDanh);
        if (lenh.NhanThan is { } nhanThan) await tab.NhanThanAsync(nv, nhanThan, ct);
        if (lenh.GiayTo is { } giayTo) tab.GiayTo(nv, giayTo);
        if (lenh.BaoHiemThue is { } bh) tab.BaoHiemThue(nv, bh);
        if (lenh.LienHe is { } lienHe) tab.LienHe(nv, lienHe);
        if (lenh.NganHang is { } nganHang) await tab.NganHangAsync(nv, nganHang, ct);
        if (lenh.CongViec is { } congViec)
        {
            await DamBaoDuocDoiCongViecAsync(nv, congViec, ct);
            await tab.CongViecAsync(nv, congViec, ct);
        }
        await tab.KiemTraTongTheAsync(nv, lenh.NhanThan is not null, lenh.GiayTo is not null, ct);

        await db.LuuCoKiemTraAsync(ct);
        return nv;
    }

    public async Task<NhanVien> CapNhatHoSoCuaToiAsync(CapNhatHoSoCuaToiLenh lenh, CancellationToken ct = default)
    {
        var id = user.NhanVienId
            ?? throw new LoiNghiepVuException("CHUA_LIEN_KET_HO_SO",
                "Tài khoản chưa liên kết hồ sơ nhân viên – liên hệ phòng Nhân sự.");
        var nv = await db.NhanVien.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new LoiNghiepVuException(PhamViDuLieuService.MaLoiKhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
        db.KiemTra(nv, lenh.RowVersion);

        // BR-13: đúng 5 trường; SĐT vẫn bắt buộc như hồ sơ.
        nv.SoDienThoai = DinhDangNhanVien.SoDienThoai(lenh.SoDienThoai)
            ?? throw new LoiNghiepVuException(KiemTra.MaLoi, "Vui lòng nhập số điện thoại.");
        nv.Email = DinhDangNhanVien.Email(lenh.Email);
        nv.DiaChiTamTru = KiemTra.TuyChon(lenh.DiaChiTamTru, "địa chỉ tạm trú", DinhDangNhanVien.DoDaiDiaChi);
        nv.LienHeKhanCapTen = KiemTra.TuyChon(lenh.LienHeKhanCapTen, "tên người liên hệ khẩn cấp", DinhDangNhanVien.DoDaiHoTen);
        nv.LienHeKhanCapSdt = DinhDangNhanVien.SoDienThoai(lenh.LienHeKhanCapSdt, "số điện thoại liên hệ khẩn cấp");

        await db.LuuCoKiemTraAsync(ct);
        return nv;
    }

    /// <summary>BR-09: đổi bộ phận / chức danh / cấp bậc / nhóm LĐ chỉ khi NV tạo trực tiếp và chưa có lịch sử công tác.</summary>
    /// <summary>
    /// D4: người không xem được bản rõ (CCCD/MST/BHXH/STK bị che) thì không được gửi tab giấy tờ / bảo hiểm–thuế /
    /// ngân hàng – tránh ghi đè giá trị thật bằng chuỗi đã che.
    /// </summary>
    private void DamBaoDuocSuaNhayCam(CapNhatNhanVienLenh lenh)
    {
        if (lenh.GiayTo is null && lenh.BaoHiemThue is null && lenh.NganHang is null) return;
        if (user.CoQuyen(DanhSachQuyen.NhanVienXem, PhamViDuLieu.ToanKhachSan)) return;
        throw new LoiNghiepVuException(PhamViDuLieuService.MaLoiKhongDuQuyen,
            "Bạn không được sửa giấy tờ, bảo hiểm – thuế hoặc tài khoản ngân hàng của nhân viên này.");
    }

    private async Task DamBaoDuocDoiCongViecAsync(NhanVien nv, CongViecNhanVienLenh l, CancellationToken ct)
    {
        var doi = l.BoPhanId != nv.BoPhanId || l.ChucDanhId != nv.ChucDanhId || l.CapBacId != nv.CapBacId
            || (l.NhomLaoDong is { } nhom && nhom != nv.NhomLaoDong);
        if (!doi) return;
        // BR-09: chỉ NV tạo trực tiếp (không qua tuyển dụng) và chưa có lịch sử công tác.
        if (nv.HoSoTuyenDungId is not null || await db.LichSuCongTac.AnyAsync(l => l.NhanVienId == nv.Id, ct))
            throw new LoiNghiepVuException("TRUONG_CONG_VIEC_DOI_QUA_QUYET_DINH",
                "Đổi bộ phận/chức danh cần lập quyết định điều chuyển.");
    }
}
