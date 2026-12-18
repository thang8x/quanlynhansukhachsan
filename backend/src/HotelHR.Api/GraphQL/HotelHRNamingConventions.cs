using System.Reflection;
using HotChocolate.Types.Descriptors;

namespace HotelHR.Api.GraphQL;

/// <summary>
/// Record trả về của service tầng Application đặt hậu tố <c>Dto</c> (vd. <c>DanhMucDto</c>) để không trùng tên entity;
/// tên type GraphQL bỏ hậu tố này cho khớp hợp đồng (module-2/04): <c>DanhMuc</c>, <c>TinhThanh</c>…
/// Lệnh ghi dạng record lồng trong input (hậu tố <c>Lenh</c>) được đặt tên <c>…Input</c>.
/// </summary>
public sealed class HotelHRNamingConventions() : DefaultNamingConventions(new KhongMoTa())
{
    private const string HauTo = "Dto";

    /// <summary>Lệnh ghi của service (<c>DinhDanhNhanVienLenh</c>) ⇒ input <c>DinhDanhNhanVienInput</c>.</summary>
    private const string HauToLenhInput = "LenhInput";

    public override string GetTypeName(Type type, TypeKind kind)
    {
        var ten = base.GetTypeName(type, kind);
        if (kind == TypeKind.Object && ten.Length > HauTo.Length && ten.EndsWith(HauTo, StringComparison.Ordinal))
            return ten[..^HauTo.Length];
        if (kind == TypeKind.InputObject && ten.EndsWith(HauToLenhInput, StringComparison.Ordinal))
            return ten[..^HauToLenhInput.Length] + "Input";
        return ten;
    }

    /// <summary>Schema không xuất mô tả từ XML doc (giữ như Module 0).</summary>
    private sealed class KhongMoTa : IDocumentationProvider
    {
        public string? GetDescription(Type type) => null;
        public string? GetDescription(MemberInfo member) => null;
        public string? GetDescription(ParameterInfo parameter) => null;
    }
}
