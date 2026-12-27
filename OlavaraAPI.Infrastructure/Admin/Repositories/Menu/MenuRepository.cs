using Dapper;
using OlavaraAPI.Application.Admin.DTOs.Authentication;
using OlavaraAPI.Application.Admin.DTOs.Menu;
using OlavaraAPI.Application.Admin.DTOs.Menu.OlavaraAPI.Application.Admin.DTOs.Menu;
using OlavaraAPI.Application.Admin.Interfaces.Repositories.Menu;
using OlavaraAPI.Infrastructure.Persistence.Context;
using Microsoft.Extensions.Logging;
using System.Data;

namespace OlavaraAPI.Infrastructure.Admin.Repositories.Menu
{
    public class MenuRepository : IAdminMenuRepository
    {
        private readonly DapperContext _context;
        private readonly ILogger<MenuRepository> _logger;

        public MenuRepository(DapperContext context, ILogger<MenuRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
    }
}
