using Dapper;
using OlavaraAPI.Application.Admin.DTOs.Dashboard;
using OlavaraAPI.Application.Admin.Interfaces.Repositories.Dashboard;
using OlavaraAPI.Infrastructure.Persistence.Context;
using Microsoft.Extensions.Logging;
using System.Data;

namespace OlavaraAPI.Infrastructure.Admin.Repositories.Dashboard
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly DapperContext _context;
        private readonly ILogger<DashboardRepository> _logger;

        public DashboardRepository(DapperContext context, ILogger<DashboardRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
    }
}
