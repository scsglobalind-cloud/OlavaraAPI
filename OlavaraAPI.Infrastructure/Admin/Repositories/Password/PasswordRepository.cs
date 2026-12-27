using Dapper;
using OlavaraAPI.Application.Admin.DTOs.Authentication;
using OlavaraAPI.Application.Admin.Interfaces.Repositories.Password;
using OlavaraAPI.Infrastructure.Persistence.Context;
using Microsoft.Extensions.Logging;
using System.Data;

namespace OlavaraAPI.Infrastructure.Admin.Repositories.Password
{
    public class PasswordRepository : IAdminPasswordRepository
    {
        private readonly DapperContext _context;
        private readonly ILogger<PasswordRepository> _logger;

        public PasswordRepository(DapperContext context, ILogger<PasswordRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
    }
}
