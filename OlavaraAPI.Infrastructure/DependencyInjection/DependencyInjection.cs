using OlavaraAPI.Application.Admin.Interfaces.Repositories.Audit;
using OlavaraAPI.Application.Admin.Interfaces.Repositories.AuthRepositories;
using OlavaraAPI.Application.Admin.Interfaces.Repositories.Dashboard;
using OlavaraAPI.Application.Admin.Interfaces.Repositories.Menu;
using OlavaraAPI.Application.Admin.Interfaces.Repositories.Password;
using OlavaraAPI.Application.Admin.Interfaces.Services.Audit;
using OlavaraAPI.Application.Admin.Interfaces.Services.AuthServices;
using OlavaraAPI.Application.Admin.Interfaces.Services.Dashboard;
using OlavaraAPI.Application.Admin.Interfaces.Services.Menu;
using OlavaraAPI.Application.Admin.Interfaces.Services.Password;
using OlavaraAPI.Application.Admin.Interfaces.UnitOfWork;
using OlavaraAPI.Infrastructure.Admin.Repositories.Audit;
using OlavaraAPI.Infrastructure.Admin.Repositories.Authentication;
using OlavaraAPI.Infrastructure.Admin.Repositories.Dashboard;
using OlavaraAPI.Infrastructure.Admin.Repositories.Menu;
using OlavaraAPI.Infrastructure.Admin.Repositories.Password;
using OlavaraAPI.Infrastructure.Admin.Services.Audit;
using OlavaraAPI.Infrastructure.Admin.Services.AuthService;
using OlavaraAPI.Infrastructure.Admin.Services.Dashboard;
using OlavaraAPI.Infrastructure.Admin.Services.Menue;
using OlavaraAPI.Infrastructure.Admin.Services.Password;
using OlavaraAPI.Infrastructure.Admin.UnitOfWorks;
using OlavaraAPI.Infrastructure.Persistence.Context;
using OlavaraAPI.Infrastructure.Security;
using Microsoft.Extensions.DependencyInjection;

namespace OlavaraAPI.Infrastructure.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<DapperContext>();
            services.AddScoped<JwtService>();

            services.AddHttpContextAccessor();

            services.AddScoped<IAdminAuthRepository, AdminAuthRepository>();
            services.AddScoped<IAdminMenuRepository, MenuRepository>();
            services.AddScoped<IAdminPasswordRepository, PasswordRepository>();

            services.AddScoped<IAdminAuthService, AdminAuthService>();
            services.AddScoped<IAdminMenuService, MenuService>();
            services.AddScoped<IAdminPasswordService, PasswordService>();

            services.AddScoped<IAuditRepository, AuditRepository>();
            services.AddScoped<IAuditService, AuditService>();

            services.AddScoped<IAdminMenuRepository, MenuRepository>();
            services.AddScoped<IAdminMenuService, MenuService>();

            services.AddScoped<IDashboardRepository, DashboardRepository>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}