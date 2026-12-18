namespace HotelHR.Application.Services.ToChuc;

/// <summary>Hàm thuần trên cây bộ phận dạng phẳng (Id → Id cha). Dùng cho BR-04, BR-06 và lọc phạm vi gồm bộ phận con (D3).</summary>
public static class CayBoPhan
{
    /// <summary>Chính nó + mọi tổ tiên, từ gần đến xa. Dừng an toàn nếu dữ liệu lỗi có vòng.</summary>
    public static IReadOnlyList<int> ToTienVaChinhNo(int boPhanId, IReadOnlyDictionary<int, int?> chaTheoId)
    {
        var kq = new List<int>();
        var daQua = new HashSet<int>();
        int? hienTai = boPhanId;
        while (hienTai is int id && daQua.Add(id))
        {
            kq.Add(id);
            hienTai = chaTheoId.TryGetValue(id, out var cha) ? cha : null;
        }
        return kq;
    }

    /// <summary>Chính nó + mọi hậu duệ (con, cháu…).</summary>
    public static IReadOnlySet<int> HauDueVaChinhNo(int boPhanId, IReadOnlyDictionary<int, int?> chaTheoId)
    {
        var conTheoCha = chaTheoId
            .Where(kv => kv.Value is not null)
            .GroupBy(kv => kv.Value!.Value)
            .ToDictionary(g => g.Key, g => g.Select(kv => kv.Key).ToList());

        var kq = new HashSet<int> { boPhanId };
        var hangDoi = new Queue<int>([boPhanId]);
        while (hangDoi.TryDequeue(out var id))
        {
            if (!conTheoCha.TryGetValue(id, out var dsCon)) continue;
            foreach (var con in dsCon.Where(kq.Add)) hangDoi.Enqueue(con);
        }
        return kq;
    }

    /// <summary>Đặt <paramref name="boPhanChaMoiId"/> làm cha của <paramref name="boPhanId"/> có tạo vòng không (BR-04).</summary>
    public static bool TaoVongLap(int boPhanId, int boPhanChaMoiId, IReadOnlyDictionary<int, int?> chaTheoId) =>
        HauDueVaChinhNo(boPhanId, chaTheoId).Contains(boPhanChaMoiId);
}
