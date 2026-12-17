using HotChocolate.Execution.Configuration;
using HotChocolate.Types;

namespace HotelHR.Api.GraphQL;

public static class GraphQLSetup
{
    public static IRequestExecutorBuilder AddHotelHRGraphQL(this IServiceCollection services, bool laDevelopment)
    {
        return services
            .AddGraphQLServer()
            .AddHotelHRTypes()
            .AddAuthorization()
            .AddFiltering()
            .AddSorting()
            .AddProjections()
            .AddMutationConventions(new MutationConventionOptions
            {
                ApplyToAllMutations = true,
                PayloadErrorsFieldName = "loi",
            })
            // Schema services của HotChocolate tách biệt với DI ứng dụng => lấy ILogger/IHostEnvironment từ root provider.
            .AddErrorFilter(sp =>
            {
                var app = sp.GetRootServiceProvider();
                return new LoiHeThongErrorFilter(
                    app.GetRequiredService<ILogger<LoiHeThongErrorFilter>>(),
                    app.GetRequiredService<IHostEnvironment>());
            })
            .AddMaxExecutionDepthRule(12)
            .DisableIntrospection(!laDevelopment)
            .ModifyRequestOptions(o => o.IncludeExceptionDetails = laDevelopment);
    }
}
