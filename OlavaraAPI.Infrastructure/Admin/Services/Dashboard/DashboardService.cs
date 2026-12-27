using OlavaraAPI.Application.Admin.DTOs.Dashboard;
using OlavaraAPI.Application.Admin.Interfaces.Repositories.Dashboard;
using OlavaraAPI.Application.Admin.Interfaces.Services.Dashboard;
using OlavaraAPI.Domain.Admin.Common;
using Microsoft.Extensions.Logging;

namespace OlavaraAPI.Infrastructure.Admin.Services.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;
        private readonly ILogger<DashboardService> _logger;

        public DashboardService(IDashboardRepository dashboardRepository, ILogger<DashboardService> logger)
        {
            _dashboardRepository = dashboardRepository;
            _logger = logger;
        }
    }
}
