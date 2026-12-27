using Dapper;
using OlavaraAPI.Application.Admin.DTOs.Authentication;
using OlavaraAPI.Application.Admin.Interfaces.Repositories.AuthRepositories;
using OlavaraAPI.Infrastructure.Persistence.Context;
using OlavaraAPI.Infrastructure.Security;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Security.Cryptography;

namespace OlavaraAPI.Infrastructure.Admin.Repositories.Authentication
{
    public class AdminAuthRepository : IAdminAuthRepository
    {
        private readonly DapperContext _context;
        private readonly JwtService _jwtService;
        private readonly ILogger<AdminAuthRepository> _logger;

        public AdminAuthRepository(DapperContext context, JwtService jwtService, ILogger<AdminAuthRepository> logger)
        {
            _context = context;
            _jwtService = jwtService;
            _logger = logger;
        }
    }
}
