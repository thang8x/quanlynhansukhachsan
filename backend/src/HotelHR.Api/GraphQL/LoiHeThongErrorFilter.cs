using HotChocolate.Execution;
using HotelHR.Application.Common;

namespace HotelHR.Api.GraphQL;

/// <summary>
/// Lỗi nghiệp vụ ném ra từ query => giữ thông điệp + gắn mã. Lỗi không lường trước => ghi log;
/// ngoài môi trường Development thay bằng thông điệp chung để không lộ chi tiết nội bộ.
/// </summary>
public sealed class LoiHeThongErrorFilter(ILogger<LoiHeThongErrorFilter> logger, IHostEnvironment env) : IErrorFilter
{
    public IError OnError(IError error)
    {
        switch (error.Exception)
        {
            case null:
                return error;
            case LoiNghiepVuException loi:
                return error.WithMessage(loi.Message).WithCode(loi.Ma).WithException(null);
            default:
                logger.LogError(error.Exception, "Lỗi không xử lý khi thực thi GraphQL tại {Path}", error.Path);
                return env.IsDevelopment()
                    ? error
                    : error.WithMessage("Đã xảy ra lỗi hệ thống. Vui lòng thử lại sau.").WithCode("LOI_HE_THONG").WithException(null);
        }
    }
}
