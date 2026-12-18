using HotChocolate.Data.Filters;
using HotChocolate.Data.Sorting;
using HotelHR.Domain.Entities;

namespace HotelHR.Api.GraphQL.Types;

/// <summary>Chỉ mở các trường lọc cho phép (module-2/04 §5) – không lọc được trên trường nhạy cảm.</summary>
public sealed class NhanVienFilterInputType : FilterInputType<NhanVien>
{
    protected override void Configure(IFilterInputTypeDescriptor<NhanVien> d)
    {
        d.BindFieldsExplicitly();
        d.Field(x => x.BoPhanId);
        d.Field(x => x.ChucDanhId);
        d.Field(x => x.CapBacId);
        d.Field(x => x.TrangThai);
        d.Field(x => x.NhomLaoDong);
        d.Field(x => x.LoaiHinhLamViec);
        d.Field(x => x.NgayVaoLam);
        d.Field(x => x.GioiTinh);
    }
}

/// <summary>Sắp xếp: mã NV, họ tên (theo tên không dấu), ngày vào làm, tên bộ phận.</summary>
public sealed class NhanVienSortInputType : SortInputType<NhanVien>
{
    protected override void Configure(ISortInputTypeDescriptor<NhanVien> d)
    {
        d.BindFieldsExplicitly();
        d.Field(x => x.MaNhanVien);
        d.Field(x => x.TenKhongDau).Name("hoTen");
        d.Field(x => x.NgayVaoLam);
        d.Field(x => x.BoPhan).Type<BoPhanTheoTenSortInputType>();
    }
}

public sealed class BoPhanTheoTenSortInputType : SortInputType<BoPhan>
{
    protected override void Configure(ISortInputTypeDescriptor<BoPhan> d)
    {
        d.Name("BoPhanSortInput");
        d.BindFieldsExplicitly();
        d.Field(x => x.Ten);
    }
}
