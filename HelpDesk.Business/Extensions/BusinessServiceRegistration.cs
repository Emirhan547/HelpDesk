
using HelpDesk.Business.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDesk.Business.Extensions;

public static class BusinessServiceRegistration
{
    public static IServiceCollection AddBusinessExt(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();
        return services;
    }

}
