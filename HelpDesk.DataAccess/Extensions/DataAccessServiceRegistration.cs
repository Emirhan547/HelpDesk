using HelpDesk.DataAccess.Context;
using HelpDesk.DataAccess.Repositories.CategoryRepositories;
using HelpDesk.Entities.Concrete;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDesk.DataAccess.Extensions;

public static class DataAccessServiceRegistration
{
    public static IServiceCollection AddDataAccessServiceExt(this IServiceCollection services,IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("SqlServer"));
        });

       

        services.AddScoped<ICategoryRepository, CategoryRepository>();

        return services;
    }
}
