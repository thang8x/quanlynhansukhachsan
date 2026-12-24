using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Application.Common.VanBan;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong.InVanBan;

/// <summary><c>GET /tep/van-ban-in/{lichSuInId}</c> – tải lại bản đã in (kể cả bản vô hiệu); HOP_DONG.QUAN_LY trong phạm vi (Q-IN-04).</summary>
public sealed class NguonTepVanBanIn(IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi) : INguonTep
{
    public string Loai => InVanBanService.MaLoaiTep;

    public async Task<ThongTinTep?> LayAsync(int id, CancellationToken ct = default)
    {
        var x = await db.LichSuInVanBan.AsNoTracking().Where(l => l.Id == id)
            .Select(l => new { l.DuongDan, l.TenFile, NhanVienId = l.HopDongId != null
                ? l.HopDong!.NhanVienId : l.PhuLucHopDong!.HopDong.NhanVienId }) // 3D: bản in phụ lục
            .FirstOrDefaultAsync(ct);
        if (x is null) return null;
        if (!user.CoQuyen(DanhSachQuyen.HopDongQuanLy)) throw KhongDuQuyen();
        await phamVi.DamBaoTrongPhamViAsync(x.NhanVienId, DanhSachQuyen.HopDongQuanLy, ct);
        return new ThongTinTep(x.DuongDan, x.TenFile, null);
    }

    internal static LoiNghiepVuException KhongDuQuyen() =>
        new(PhamViDuLieuService.MaLoiKhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
}

/// <summary><c>GET /tep/mau-van-ban/{phienBanId}</c> – tải tệp mẫu một phiên bản (MAU_VAN_BAN.QUAN_LY).</summary>
public sealed class NguonTepMauVanBan(IAppDbContext db, ICurrentUser user) : INguonTep
{
    public string Loai => MauVanBanService.MaLoaiTep;

    public async Task<ThongTinTep?> LayAsync(int id, CancellationToken ct = default)
    {
        if (!user.CoQuyen(DanhSachQuyen.MauVanBanQuanLy)) throw NguonTepVanBanIn.KhongDuQuyen();
        return await db.MauVanBanPhienBan.AsNoTracking().Where(p => p.Id == id)
            .Select(p => new ThongTinTep(p.DuongDan, p.TenFile, null, null)).FirstOrDefaultAsync(ct);
    }
}

/// <summary>
/// <c>GET /tep/mau-khoi-dau/{loaiVanBan}</c> – .docx khởi đầu sinh trong bộ nhớ (FR-MAU-06, Q-MAU-03): bản nháp HĐ lao động
/// dùng đủ cú pháp (trường, định dạng, lặp phụ cấp, điều kiện) + bảng toàn bộ trường. HR / pháp chế rà trước khi dùng.
/// </summary>
public sealed class NguonTepMauKhoiDau(ICurrentUser user, ITronVanBan tron) : INguonTep
{
    public const string MaLoai = "mau-khoi-dau";

    public string Loai => MaLoai;

    public Task<ThongTinTep?> LayAsync(int id, CancellationToken ct = default)
    {
        if (!user.CoQuyen(DanhSachQuyen.MauVanBanQuanLy)) throw NguonTepVanBanIn.KhongDuQuyen();
        var (khoi, ten) = id switch
        {
            (int)LoaiVanBan.HopDong => (MauKhoiDauHopDong.Khoi(), "Mau_khoi_dau_HDLD.docx"),
            (int)LoaiVanBan.PhuLuc => (MauKhoiDauPhuLuc.Khoi(), "Mau_khoi_dau_PLHD.docx"), // 3D
            _ => (null, ""),
        };
        if (khoi is null) return Task.FromResult<ThongTinTep?>(null);
        var noiDung = tron.TaoVanBan(khoi);
        return Task.FromResult<ThongTinTep?>(new ThongTinTep(string.Empty, ten,
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document", noiDung));
    }
}

/// <summary>Nội dung mẫu HĐ lao động khởi đầu (bản nháp theo BLLĐ 2019, NĐ 145/2020 – Q-3C-11, cần pháp chế duyệt).</summary>
public static class MauKhoiDauHopDong
{
    public static IReadOnlyList<KhoiVanBan> Khoi()
    {
        var k = new List<KhoiVanBan>
        {
            new DoanVan("CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM", Dam: true, CanGiua: true, CoChu: 13),
            new DoanVan("Độc lập - Tự do - Hạnh phúc", Dam: true, CanGiua: true, CoChu: 13),
            new DoanVan("{{HD.Loai:hoa}}", Dam: true, CanGiua: true, CoChu: 14),
            new DoanVan("Số: {{HD.So}}", CanGiua: true),
            new DoanVan("Hôm nay, {{HD.NgayKy:ngay-dai}}, tại {{DonVi.TenPhapNhan}}, chúng tôi gồm:"),
            new DoanVan("BÊN A – NGƯỜI SỬ DỤNG LAO ĐỘNG", Dam: true),
            new DoanVan("Tên đơn vị: {{DonVi.TenPhapNhan}} – Mã số thuế: {{DonVi.MaSoThue}}"),
            new DoanVan("Địa chỉ: {{DonVi.DiaChi}} – Điện thoại: {{DonVi.DienThoai}}"),
            new DoanVan("Người đại diện: Ông/Bà {{NguoiKy.HoTen}} – Chức vụ: {{NguoiKy.ChucVu}} ({{NguoiKy.CanCuDaiDien}})"),
            new DoanVan("BÊN B – NGƯỜI LAO ĐỘNG", Dam: true),
            new DoanVan("Họ và tên: {{NLD.HoTen}} – Giới tính: {{NLD.GioiTinh}} – Ngày sinh: {{NLD.NgaySinh}}"),
            new DoanVan("Số CCCD: {{NLD.SoCCCD}} cấp ngày {{NLD.NgayCapCCCD}} tại {{NLD.NoiCapCCCD}}"),
            new DoanVan("Địa chỉ thường trú: {{NLD.DiaChiThuongTru}}"),
            new DoanVan("Điều 1. Công việc, thời hạn và địa điểm làm việc", Dam: true),
            new DoanVan("Chức danh: {{HD.ChucDanh}} – Bộ phận: {{HD.BoPhan}} – Nhóm lao động: {{HD.NhomLaoDong}}"),
            new DoanVan("Hiệu lực từ {{HD.NgayHieuLuc}}{{?HD.NgayHetHan}} đến {{HD.NgayHetHan}}{{/HD.NgayHetHan}}."),
            new DoanVan("Địa điểm làm việc: {{HD.DiaDiemLamViec}}. Thời giờ làm việc: {{HD.ThoiGioLamViec}}."),
            new DoanVan("Điều 2. Tiền lương và phụ cấp", Dam: true),
            new DoanVan("Lương cơ bản: {{HD.LuongCoBan}} đồng/tháng (Bằng chữ: {{HD.LuongCoBan:chu}})."),
            new DoanVan("Lương hiệu quả (mức chuẩn hệ số 1.0): {{HD.LuongHieuQua}} đồng/tháng."),
            new DoanVan("Lương đóng bảo hiểm xã hội: {{HD.LuongDongBaoHiem}} đồng/tháng. Hình thức trả lương: {{HD.HinhThucTraLuong}}."),
            new DoanVan("Các khoản phụ cấp:"),
            new BangVanBan([
                ["STT", "Phụ cấp", "Mức hưởng"],
                ["{{#PhuCap}}{{STT}}", "{{Ten}}", "{{GiaTri}}{{/PhuCap}}"],
            ]),
            new DoanVan("Điều 3. Quyền và nghĩa vụ của các bên", Dam: true),
            new DoanVan("Hai bên thực hiện quyền và nghĩa vụ theo Bộ luật Lao động 2019, nội quy lao động và thỏa ước lao động tập thể của đơn vị."),
            new DoanVan("Hợp đồng lập thành 02 bản có giá trị như nhau, mỗi bên giữ 01 bản."),
            new BangVanBan([
                ["NGƯỜI LAO ĐỘNG", "NGƯỜI SỬ DỤNG LAO ĐỘNG"],
                ["{{NLD.HoTen}}", "{{NguoiKy.HoTen}}"],
            ]),
            new DoanVan(""),
            new DoanVan("PHỤ LỤC – DANH MỤC TRƯỜNG TRỘN: đặt tên trường trong cặp ngoặc nhọn kép, có thể thêm :định dạng (xóa phần này khi dùng)", Dam: true),
        };
        var dong = new List<IReadOnlyList<string>> { new[] { "Trường", "Bắt buộc", "Định dạng" } };
        dong.AddRange(DanhMucTruongTron.Theo(LoaiVanBan.HopDong).Select(t =>
            (IReadOnlyList<string>)[t.Ma, t.BatBuoc ? "Có" : "", string.Join(", ", t.DinhDangHoTro.Select(d => ":" + d))]));
        k.Add(new BangVanBan(dong));
        return k;
    }
}
