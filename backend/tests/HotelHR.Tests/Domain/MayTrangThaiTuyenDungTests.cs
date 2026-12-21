using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Tests.Domain;

/// <summary>
/// B2E.2 / TC-TD-06 – kiểm TOÀN BỘ cặp (trạng thái × hành động): cặp có trong bảng kỳ vọng phải chuyển đúng đích,
/// mọi cặp còn lại phải bị từ chối. Bảng kỳ vọng chép tay từ sơ đồ module-2/02 §8.1–8.3 (không sinh từ code).
/// </summary>
public class MayTrangThaiTuyenDungTests
{
    private const string Phieu = """
        Nhap CapNhat Nhap
        Nhap Gui ChoThamDinh
        Nhap GuiDuyet ChoDuyet
        Nhap Huy DaHuy
        ChoThamDinh ThamDinhDat ChoDuyet
        ChoThamDinh TraLai Nhap
        ChoThamDinh TuChoi TuChoi
        ChoThamDinh Huy DaHuy
        ChoDuyet Duyet DangTuyen
        ChoDuyet TraLai Nhap
        ChoDuyet TuChoi TuChoi
        DangTuyen TamDung TamDung
        DangTuyen Dong HoanThanh
        DangTuyen Huy DaHuy
        TamDung MoLai DangTuyen
        TamDung Dong HoanThanh
        """;

    private const string HoSoChuyenTay = """
        Moi SangLoc SangLoc
        SangLoc PhongVan PhongVan
        DeNghi PhongVan PhongVan
        Moi KhongTuyen KhongTuyen
        SangLoc KhongTuyen KhongTuyen
        PhongVan KhongTuyen KhongTuyen
        DeNghi KhongTuyen KhongTuyen
        NhanViec KhongTuyen KhongTuyen
        """;

    private const string HoSoNghiepVu = """
        Moi DatLichPhongVan PhongVan
        SangLoc DatLichPhongVan PhongVan
        PhongVan DatLichPhongVan PhongVan
        PhongVan TaoDeNghi DeNghi
        DeNghi TaoDeNghi DeNghi
        DeNghi GhiNhanPhanHoi NhanViec
        DeNghi TuChoi KhongTuyen
        NhanViec TiepNhan DaTiepNhan
        DaTiepNhan HuyTiepNhan NhanViec
        KhongTuyen AnDanh KhongTuyen
        """;

    private const string DeNghi = """
        Nhap CapNhat Nhap
        Nhap Gui DaGui
        Nhap GuiDuyet ChoDuyet
        Nhap Huy DaHuy
        ChoDuyet Duyet DaGui
        ChoDuyet TraLai Nhap
        ChoDuyet Huy DaHuy
        DaGui GhiNhanPhanHoi DongY
        DaGui TuChoi TuChoi
        DaGui Huy DaHuy
        """;

    [Fact]
    public void Phieu_nhu_cau_dung_toan_bo_bang_chuyen() =>
        KiemToanBo<TrangThaiPhieuNhuCau, HanhDongTuyenDung>(MayTrangThaiPhieuNhuCau.May, Phieu);

    [Fact]
    public void Ho_so_chuyen_tay_dung_toan_bo_bang_chuyen() =>
        KiemToanBo<TrangThaiHoSoTuyenDung, TrangThaiHoSoTuyenDung>(MayTrangThaiHoSoTuyenDung.ChuyenTay, HoSoChuyenTay);

    [Fact]
    public void Ho_so_nghiep_vu_dung_toan_bo_bang_chuyen() =>
        KiemToanBo<TrangThaiHoSoTuyenDung, HanhDongTuyenDung>(MayTrangThaiHoSoTuyenDung.NghiepVu, HoSoNghiepVu);

    [Fact]
    public void De_nghi_dung_toan_bo_bang_chuyen() =>
        KiemToanBo<TrangThaiDeNghi, HanhDongTuyenDung>(MayTrangThaiDeNghi.May, DeNghi);

    [Fact]
    public void Ho_so_moi_khong_chuyen_thang_sang_nhan_viec_va_trang_thai_cuoi_khong_chuyen_tay()
    {
        // FR-TD-06 tiêu chí chấp nhận.
        Assert.False(MayTrangThaiHoSoTuyenDung.ChuyenTay.CoTheThucHien(TrangThaiHoSoTuyenDung.Moi, TrangThaiHoSoTuyenDung.NhanViec));
        Assert.Empty(MayTrangThaiHoSoTuyenDung.ChuyenTay.HanhDongHopLe(TrangThaiHoSoTuyenDung.DaTiepNhan));
        Assert.Empty(MayTrangThaiHoSoTuyenDung.ChuyenTay.HanhDongHopLe(TrangThaiHoSoTuyenDung.KhongTuyen));
    }

    [Fact]
    public void Quy_tac_phu_ho_so_va_de_nghi()
    {
        Assert.False(MayTrangThaiHoSoTuyenDung.DuocSua(TrangThaiHoSoTuyenDung.DaTiepNhan, false)); // BR-27
        Assert.False(MayTrangThaiHoSoTuyenDung.DuocSua(TrangThaiHoSoTuyenDung.KhongTuyen, true));
        Assert.True(MayTrangThaiHoSoTuyenDung.DuocSua(TrangThaiHoSoTuyenDung.NhanViec, false));
        Assert.Equal([TrangThaiDeNghi.Nhap, TrangThaiDeNghi.ChoDuyet, TrangThaiDeNghi.DaGui],
            Enum.GetValues<TrangThaiDeNghi>().Where(MayTrangThaiDeNghi.DangMo));
    }

    private static void KiemToanBo<TTrangThai, THanhDong>(MayTrangThai<TTrangThai, THanhDong> may, string bang)
        where TTrangThai : struct, Enum
        where THanhDong : struct, Enum
    {
        var kyVong = bang.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(d => d.Split(' '))
            .ToDictionary(c => (Enum.Parse<TTrangThai>(c[0]), Enum.Parse<THanhDong>(c[1])), c => Enum.Parse<TTrangThai>(c[2]));

        foreach (var tu in Enum.GetValues<TTrangThai>())
        foreach (var hanhDong in Enum.GetValues<THanhDong>())
        {
            var duocPhep = may.ThuChuyen(tu, hanhDong, out var den);
            if (kyVong.TryGetValue((tu, hanhDong), out var denKyVong))
            {
                Assert.True(duocPhep, $"({tu}, {hanhDong}) phải hợp lệ");
                Assert.Equal(denKyVong, den);
            }
            else
            {
                Assert.False(duocPhep, $"({tu}, {hanhDong}) phải bị từ chối");
            }
        }
        Assert.Equal(kyVong.Count, may.BangChuyen.Count());
    }
}
