using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.CaLich;

/// <summary>Mùa kinh doanh tối thiểu cho việc tra mùa của một ngày (BR-MUA-01).</summary>
public sealed record MuaTra(int Id, DateOnly TuNgay, DateOnly DenNgay, int UuTien, bool LapHangNam)
{
    /// <summary>Mùa chứa ngày: lặp hằng năm ⇒ so (tháng, ngày), cho phép vắt qua năm; riêng năm ⇒ so ngày tuyệt đối.</summary>
    public bool Chua(DateOnly ngay)
    {
        if (!LapHangNam) return ngay >= TuNgay && ngay <= DenNgay;
        int Ma(DateOnly d) => d.Month * 100 + d.Day;
        var (tu, den, x) = (Ma(TuNgay), Ma(DenNgay), Ma(ngay));
        return tu <= den ? x >= tu && x <= den : x >= tu || x <= den;
    }
}

/// <summary>
/// Định biên đã nạp, giải quyết theo ngày (BR-MUA-02): ô (bộ phận, ca, loại ngày) lấy bản của <b>mùa ưu tiên cao nhất chứa ngày</b>,
/// không có thì lấy bản mặc định (mùa null). Hàm thuần – dùng chung cho RB-09, lưới lịch, kiểm định biên, phân ca tự động.
/// </summary>
public sealed class BangDinhBien
{
    public static readonly BangDinhBien Rong = new(new Dictionary<(int, int, LoaiNgay, int?), int>(), []);

    private readonly IReadOnlyDictionary<(int BoPhanId, int CaId, LoaiNgay Loai, int? MuaId), int> giaTri;
    private readonly IReadOnlyList<MuaTra> mua;

    public BangDinhBien(IReadOnlyDictionary<(int BoPhanId, int CaId, LoaiNgay Loai, int? MuaId), int> giaTri, IReadOnlyList<MuaTra> mua)
    {
        this.giaTri = giaTri;
        this.mua = [.. mua.OrderByDescending(m => m.UuTien).ThenBy(m => m.Id)];
    }

    public bool LaRong => giaTri.Count == 0;

    /// <summary>Mùa áp cho ngày (ưu tiên cao nhất, cùng ưu tiên lấy Id nhỏ – đã chặn lưu bằng E8060); null = không thuộc mùa nào.</summary>
    public static MuaTra? MuaCuaNgay(IEnumerable<MuaTra> ds, DateOnly ngay) =>
        ds.OrderByDescending(m => m.UuTien).ThenBy(m => m.Id).FirstOrDefault(m => m.Chua(ngay));

    public int? MuaIdCuaNgay(DateOnly ngay) => mua.FirstOrDefault(m => m.Chua(ngay))?.Id;

    /// <summary>Định biên &gt; 0 của các ô áp cho ngày (tùy chọn lọc một bộ phận).</summary>
    public IEnumerable<(int BoPhanId, int CaId, int SoNguoi)> TheoNgay(DateOnly ngay, IReadOnlySet<DateOnly> ngayLe, int? boPhanId = null)
    {
        var loai = DinhBienService.LoaiCuaNgay(ngay, ngayLe);
        var muaId = MuaIdCuaNgay(ngay);
        var o = giaTri.Keys.Where(k => k.Loai == loai && (boPhanId is null || k.BoPhanId == boPhanId))
            .Select(k => (k.BoPhanId, k.CaId)).Distinct();
        foreach (var (bp, caId) in o.OrderBy(x => x.BoPhanId).ThenBy(x => x.CaId))
        {
            var n = muaId is not null && giaTri.TryGetValue((bp, caId, loai, muaId), out var theoMua) ? theoMua
                : giaTri.GetValueOrDefault((bp, caId, loai, null));
            if (n > 0) yield return (bp, caId, n);
        }
    }
}
