using HotelHR.Application.Common.VanBan;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.HopDongLaoDong.InVanBan;

/// <summary>Mẫu phụ lục HĐ khởi đầu (đợt 3D, Q-3D-13) – bản nháp, HR / pháp chế rà trước khi dùng.</summary>
public static class MauKhoiDauPhuLuc
{
    public static IReadOnlyList<KhoiVanBan> Khoi()
    {
        var k = new List<KhoiVanBan>
        {
            new DoanVan("CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM", Dam: true, CanGiua: true, CoChu: 13),
            new DoanVan("Độc lập - Tự do - Hạnh phúc", Dam: true, CanGiua: true, CoChu: 13),
            new DoanVan("PHỤ LỤC HỢP ĐỒNG LAO ĐỘNG", Dam: true, CanGiua: true, CoChu: 14),
            new DoanVan("Số: {{PL.So}}", CanGiua: true),
            new DoanVan("Căn cứ hợp đồng lao động số {{HD.So}} ký ngày {{HD.NgayKy}}; hôm nay, {{PL.NgayKy:ngay-dai}}, chúng tôi gồm:"),
            new DoanVan("BÊN A – NGƯỜI SỬ DỤNG LAO ĐỘNG", Dam: true),
            new DoanVan("Tên đơn vị: {{DonVi.TenPhapNhan}} – Mã số thuế: {{DonVi.MaSoThue}}"),
            new DoanVan("Người đại diện: Ông/Bà {{NguoiKy.HoTen}} – Chức vụ: {{NguoiKy.ChucVu}} ({{NguoiKy.CanCuDaiDien}})"),
            new DoanVan("BÊN B – NGƯỜI LAO ĐỘNG", Dam: true),
            new DoanVan("Họ và tên: {{NLD.HoTen}} – Ngày sinh: {{NLD.NgaySinh}} – Số CCCD: {{NLD.SoCCCD}}"),
            new DoanVan("Hai bên thỏa thuận thay đổi nội dung hợp đồng như sau, có hiệu lực từ {{PL.NgayHieuLuc}}:", Dam: true),
            new DoanVan("{{?PL.ChucDanhMoi}}Chức danh: {{PL.ChucDanhMoi}}.{{/PL.ChucDanhMoi}}"),
            new DoanVan("{{?PL.LuongCoBanMoi}}Lương cơ bản: từ {{PL.LuongCoBanCu}} thành {{PL.LuongCoBanMoi}} đồng/tháng (Bằng chữ: {{PL.LuongCoBanMoi:chu}}).{{/PL.LuongCoBanMoi}}"),
            new DoanVan("{{?PL.LuongHieuQuaMoi}}Lương hiệu quả (hệ số 1.0): từ {{PL.LuongHieuQuaCu}} thành {{PL.LuongHieuQuaMoi}} đồng/tháng.{{/PL.LuongHieuQuaMoi}}"),
            new DoanVan("{{?PL.LuongDongBaoHiemMoi}}Lương đóng bảo hiểm xã hội: từ {{PL.LuongDongBaoHiemCu}} thành {{PL.LuongDongBaoHiemMoi}} đồng/tháng.{{/PL.LuongDongBaoHiemMoi}}"),
            new BangVanBan([
                ["STT", "Phụ cấp", "Mức cũ", "Mức mới"],
                ["{{#PhuCapPL}}{{STT}}", "{{Ten}}", "{{MucCu}}", "{{MucMoi}}{{/PhuCapPL}}"],
            ]),
            new DoanVan("{{PL.NoiDung}}"),
            new DoanVan("Các điều khoản khác của hợp đồng lao động giữ nguyên. Phụ lục lập thành 02 bản, mỗi bên giữ 01 bản."),
            new BangVanBan([
                ["NGƯỜI LAO ĐỘNG", "NGƯỜI SỬ DỤNG LAO ĐỘNG"],
                ["{{NLD.HoTen}}", "{{NguoiKy.HoTen}}"],
            ]),
            new DoanVan(""),
            new DoanVan("DANH MỤC TRƯỜNG TRỘN PHỤ LỤC (xóa phần này khi dùng)", Dam: true),
        };
        var dong = new List<IReadOnlyList<string>> { new[] { "Trường", "Bắt buộc", "Định dạng" } };
        dong.AddRange(DanhMucTruongTron.Theo(LoaiVanBan.PhuLuc).Select(t =>
            (IReadOnlyList<string>)[t.Ma, t.BatBuoc ? "Có" : "", string.Join(", ", t.DinhDangHoTro.Select(d => ":" + d))]));
        k.Add(new BangVanBan(dong));
        return k;
    }
}
