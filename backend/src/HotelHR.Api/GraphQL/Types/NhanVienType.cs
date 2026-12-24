using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Application.Services.DanhMucChung;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.QuyetDinh;
using HotelHR.Application.Services.ToChuc;
using HotelHR.Domain.Entities;
using HotChocolate.CostAnalysis.Types;

namespace HotelHR.Api.GraphQL.Types;

/// <summary>
/// Hồ sơ nhân viên (module-2/04 §5). Bind tường minh từng trường – trường không khai báo ở đây không lộ ra GraphQL.
/// CCCD / MST / mã BHXH / STK che theo D4 (giữ 4 ký tự cuối) trừ khi người xem có phạm vi toàn KS hoặc là chính NV.
/// </summary>
[ObjectType<NhanVien>]
public static partial class NhanVienType
{
    static partial void Configure(IObjectTypeDescriptor<NhanVien> descriptor)
    {
        descriptor.BindFieldsExplicitly();
        descriptor.Field(x => x.Id);
        descriptor.Field(x => x.MaNhanVien);
        descriptor.Field(x => x.HoTen);
        descriptor.Field(x => x.GioiTinh);
        descriptor.Field(x => x.NgaySinh);
        descriptor.Field(x => x.TinhTrangHonNhan);
        descriptor.Field(x => x.NoiSinhChiTiet);
        descriptor.Field(x => x.QueQuan).Name("queQuanChiTiet");
        descriptor.Field(x => x.NgayCapCCCD);
        descriptor.Field(x => x.NoiCapCCCD);
        descriptor.Field(x => x.NoiKCBMa);
        descriptor.Field(x => x.NoiKCBTen);
        descriptor.Field(x => x.NgayThamGiaBHXH);
        descriptor.Field(x => x.TrangThaiBaoHiem);
        descriptor.Field(x => x.TinhTrangCuTru);
        descriptor.Field(x => x.LaDoanVienCongDoan);
        descriptor.Field(x => x.SoDienThoai);
        descriptor.Field(x => x.Email);
        descriptor.Field(x => x.DiaChiThuongTru);
        descriptor.Field(x => x.DiaChiTamTru);
        descriptor.Field(x => x.LienHeKhanCapTen);
        descriptor.Field(x => x.LienHeKhanCapSdt);
        descriptor.Field(x => x.ChiNhanhNganHang);
        descriptor.Field(x => x.ChuTaiKhoan);
        descriptor.Field(x => x.NgayVaoLam);
        descriptor.Field(x => x.LoaiHinhLamViec);
        descriptor.Field(x => x.NhomLaoDong);
        descriptor.Field(x => x.TrangThai);
        descriptor.Field(x => x.NgayNghiViec);
        descriptor.Field(x => x.GhiChuNghiViec);
        // Id thô cho form sửa / bộ lọc FE (đối tượng đầy đủ lấy qua trường quan hệ bên dưới).
        descriptor.Field(x => x.BoPhanId);
        descriptor.Field(x => x.ChucDanhId);
        descriptor.Field(x => x.CapBacId);
        descriptor.Field(x => x.QuanLyTrucTiepId);
        descriptor.Field(x => x.QuocTichId);
        descriptor.Field(x => x.DanTocId);
        descriptor.Field(x => x.TonGiaoId);
        descriptor.Field(x => x.TrinhDoHocVanId);
        descriptor.Field(x => x.NganHangId);
        descriptor.Field(x => x.NoiSinhTinhThanhId);
        descriptor.Field(x => x.QueQuanTinhThanhId);
    }

    public static string? GetAnhDaiDienUrl([Parent] NhanVien nv) =>
        nv.AnhDaiDien is null ? null : DuongDanTep.AnhDaiDien(nv.Id);

    public static string GetRowVersion([Parent] NhanVien nv) => DongThoi.MaHoa(nv.RowVersion);

    // ── Che thông tin nhạy cảm (D4) ──
    public static string? GetSoCCCD([Parent] NhanVien nv, INhanVienTruyVanService s) => Che(nv, nv.SoCCCD, s);
    public static string? GetMaSoThue([Parent] NhanVien nv, INhanVienTruyVanService s) => Che(nv, nv.MaSoThue, s);
    public static string? GetMaSoBHXH([Parent] NhanVien nv, INhanVienTruyVanService s) => Che(nv, nv.MaSoBHXH, s);
    public static string? GetSoTaiKhoan([Parent] NhanVien nv, INhanVienTruyVanService s) => Che(nv, nv.SoTaiKhoan, s);

    /// <summary>FE hiện ghi chú "Một số thông tin đã được ẩn".</summary>
    public static bool GetDaCheThongTinNhayCam([Parent] NhanVien nv, INhanVienTruyVanService s) => !s.DuocXemNhayCam(nv.Id);

    private static string? Che(NhanVien nv, string? giaTri, INhanVienTruyVanService s) =>
        s.DuocXemNhayCam(nv.Id) ? giaTri : CheThongTin.Che(giaTri);

    // ── Quan hệ (DataLoader) ──
    // DataLoader gom các khóa của trang thành batch, không phát sinh một truy vấn DB cho mỗi nhân viên.
    [Cost(1)]
    public static Task<BoPhanDto> GetBoPhanAsync([Parent] NhanVien nv, IBoPhanTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(nv.BoPhanId, ct);

    [Cost(1)]
    public static Task<ChucDanhDto> GetChucDanhAsync([Parent] NhanVien nv, IChucDanhTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(nv.ChucDanhId, ct);

    public static async Task<CapBacDto?> GetCapBacAsync([Parent] NhanVien nv, ICapBacTheoIdDataLoader l, CancellationToken ct)
        => nv.CapBacId is int id ? await l.LoadAsync(id, ct) : null;

    public static async Task<NhanVienTomTatDto?> GetQuanLyTrucTiepAsync(
        [Parent] NhanVien nv, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct)
        => nv.QuanLyTrucTiepId is int id ? await l.LoadAsync(id, ct) : null;

    /// <summary>HĐ hiệu lực (module-3/04 §8); null khi chưa có hoặc người xem không có quyền xem HĐ của NV (V-TC-10).</summary>
    public static Task<HopDongDto?> GetHopDongHienHanhAsync(
        [Parent] NhanVien nv, IHopDongHienHanhTheoNhanVienDataLoader l, CancellationToken ct)
        => l.LoadAsync(nv.Id, ct);

    public static Task<DanhMucDto?> GetQuocTichAsync([Parent] NhanVien nv, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => DanhMuc(nv.QuocTichId, l, ct);

    public static Task<DanhMucDto?> GetDanTocAsync([Parent] NhanVien nv, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => DanhMuc(nv.DanTocId, l, ct);

    public static Task<DanhMucDto?> GetTonGiaoAsync([Parent] NhanVien nv, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => DanhMuc(nv.TonGiaoId, l, ct);

    public static Task<DanhMucDto?> GetTrinhDoHocVanAsync([Parent] NhanVien nv, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => DanhMuc(nv.TrinhDoHocVanId, l, ct);

    public static Task<DanhMucDto?> GetNganHangAsync([Parent] NhanVien nv, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => DanhMuc(nv.NganHangId, l, ct);

    public static Task<DanhMucDto?> GetLyDoNghiViecAsync([Parent] NhanVien nv, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => DanhMuc(nv.LyDoNghiViecId, l, ct);

    public static async Task<TinhThanhDto?> GetNoiSinhTinhThanhAsync(
        [Parent] NhanVien nv, ITinhThanhTheoIdDataLoader l, CancellationToken ct)
        => nv.NoiSinhTinhThanhId is int id ? await l.LoadAsync(id, ct) : null;

    public static async Task<TinhThanhDto?> GetQueQuanTinhThanhAsync(
        [Parent] NhanVien nv, ITinhThanhTheoIdDataLoader l, CancellationToken ct)
        => nv.QueQuanTinhThanhId is int id ? await l.LoadAsync(id, ct) : null;

    /// <summary>BR-09 – FE mở/khóa ô công việc.</summary>
    public static Task<bool> GetDuocSuaTruongCongViecAsync(
        [Parent] NhanVien nv, IDuocSuaTruongCongViecDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(nv.Id, ct);

    /// <summary>Chức vụ đang giữ (ưu tiên chức vụ chính) – 2D, FR-QD-08.</summary>
    public static Task<BoNhiemChucVuDto?> GetChucVuHienTaiAsync(
        [Parent] NhanVien nv, IChucVuHienTaiTheoNhanVienDataLoader l, CancellationToken ct)
        => l.LoadAsync(nv.Id, ct);

    // ── Danh sách con ──
    public static async Task<IReadOnlyList<NguoiPhuThuocDto>> GetNguoiPhuThuocAsync(
        [Parent] NhanVien nv, INguoiPhuThuocTheoNhanVienDataLoader l, CancellationToken ct)
        => await l.LoadAsync(nv.Id, ct) ?? [];

    public static async Task<IReadOnlyList<ChungChiDto>> GetChungChiAsync(
        [Parent] NhanVien nv, IChungChiTheoNhanVienDataLoader l, CancellationToken ct)
        => await l.LoadAsync(nv.Id, ct) ?? [];

    public static async Task<IReadOnlyList<TaiLieuDto>> GetTaiLieuAsync(
        [Parent] NhanVien nv, ITaiLieuTheoNhanVienDataLoader l, CancellationToken ct)
        => await l.LoadAsync(nv.Id, ct) ?? [];

    private static async Task<DanhMucDto?> DanhMuc(int? id, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => id is int x ? await l.LoadAsync(x, ct) : null;
}

/// <summary>Người phụ thuộc – CCCD/MST che như hồ sơ cha (D4).</summary>
[ObjectType<NguoiPhuThuocDto>]
public static partial class NguoiPhuThuocType
{
    static partial void Configure(IObjectTypeDescriptor<NguoiPhuThuocDto> descriptor)
    {
        descriptor.Ignore(x => x.SoCCCD);
        descriptor.Ignore(x => x.MaSoThue);
    }

    public static string? GetSoCCCD([Parent] NguoiPhuThuocDto x, INhanVienTruyVanService s) =>
        s.DuocXemNhayCam(x.NhanVienId) ? x.SoCCCD : CheThongTin.Che(x.SoCCCD);

    public static string? GetMaSoThue([Parent] NguoiPhuThuocDto x, INhanVienTruyVanService s) =>
        s.DuocXemNhayCam(x.NhanVienId) ? x.MaSoThue : CheThongTin.Che(x.MaSoThue);

    public static Task<DanhMucDto> GetQuanHeAsync([Parent] NguoiPhuThuocDto x, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(x.QuanHeId, ct);
}
