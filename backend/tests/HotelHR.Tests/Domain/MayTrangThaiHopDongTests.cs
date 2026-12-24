using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using T = HotelHR.Domain.Enums.TrangThaiHopDong;
using A = HotelHR.Domain.Enums.HanhDongHopDong;

namespace HotelHR.Tests.Domain;

/// <summary>B3A.3 – bảng chuyển trạng thái hợp đồng (module-3/02 §2).</summary>
public class MayTrangThaiHopDongTests
{
    private static readonly MayTrangThai<T, A> May = MayTrangThaiHopDong.May;

    [Theory]
    [InlineData(T.Nhap, A.CapNhat, T.Nhap)]
    [InlineData(T.Nhap, A.TrinhDuyet, T.ChoDuyet)]
    [InlineData(T.Nhap, A.Huy, T.DaHuy)]
    [InlineData(T.ChoDuyet, A.Duyet, T.ChoKy)]
    [InlineData(T.ChoDuyet, A.TraLai, T.Nhap)]
    [InlineData(T.ChoDuyet, A.Huy, T.DaHuy)]
    [InlineData(T.ChoKy, A.ThuHoi, T.Nhap)]
    [InlineData(T.ChoKy, A.InTrinhKy, T.ChoKy)]
    [InlineData(T.ChoKy, A.XacNhanDaKy, T.DaKy)]
    [InlineData(T.ChoKy, A.Huy, T.DaHuy)]
    [InlineData(T.DaKy, A.InTrinhKy, T.DaKy)]
    [InlineData(T.DaKy, A.KichHoat, T.HieuLuc)]
    [InlineData(T.DaKy, A.Huy, T.DaHuy)]
    [InlineData(T.HieuLuc, A.InTrinhKy, T.HieuLuc)]
    [InlineData(T.HieuLuc, A.HetHan, T.HetHan)]
    [InlineData(T.HieuLuc, A.ChamDut, T.ChamDut)]
    [InlineData(T.HieuLuc, A.TaiKy, T.HieuLuc)]
    [InlineData(T.HetHan, A.TaiKy, T.HetHan)]
    public void Chuyen_hop_le(T tu, A hanhDong, T den)
    {
        Assert.True(May.ThuChuyen(tu, hanhDong, out var moi));
        Assert.Equal(den, moi);
    }

    [Fact]
    public void Bang_chuyen_dung_18_dong()
    {
        Assert.Equal(18, May.BangChuyen.Count());
    }

    [Theory]
    [InlineData(T.Nhap, A.Duyet)]            // phải trình trước
    [InlineData(T.ChoDuyet, A.CapNhat)]      // BR-38: chờ duyệt không sửa
    [InlineData(T.ChoKy, A.CapNhat)]         // sau duyệt bất biến – phải thu hồi
    [InlineData(T.ChoKy, A.KichHoat)]        // chưa ký
    [InlineData(T.HieuLuc, A.Huy)]           // BR-42
    [InlineData(T.HetHan, A.Huy)]
    [InlineData(T.ChamDut, A.Huy)]
    [InlineData(T.DaHuy, A.TrinhDuyet)]
    [InlineData(T.Nhap, A.InTrinhKy)]        // in khi chưa duyệt (HOP_DONG_CHUA_DUYET)
    public void Chuyen_sai_bi_tu_choi(T tu, A hanhDong)
    {
        Assert.False(May.CoTheThucHien(tu, hanhDong));
    }

    [Fact]
    public void Trang_thai_ket_thuc_khong_con_hanh_dong()
    {
        Assert.Empty(May.HanhDongHopLe(T.ChamDut));
        Assert.Empty(May.HanhDongHopLe(T.DaHuy));
    }

    [Fact]
    public void Chi_nhap_duoc_sua_va_luu_tru_khong_xoa()
    {
        Assert.True(MayTrangThaiHopDong.DuocSua(T.Nhap));
        Assert.All(Enum.GetValues<T>().Where(t => t != T.Nhap), t => Assert.False(MayTrangThaiHopDong.DuocSua(t)));
        Assert.True(MayTrangThaiHopDong.LaLuuTru(T.HieuLuc));
        Assert.True(MayTrangThaiHopDong.LaLuuTru(T.ChamDut));
        Assert.False(MayTrangThaiHopDong.LaLuuTru(T.DaKy));
    }
}
