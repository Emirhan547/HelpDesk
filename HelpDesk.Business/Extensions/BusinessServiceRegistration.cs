
using FluentValidation;
using HelpDesk.Business.Services.CategoryServices;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace HelpDesk.Business.Extensions;

public static class BusinessServiceRegistration
{
    public static IServiceCollection AddBusinessExt(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
     
        return services;
    }

}
