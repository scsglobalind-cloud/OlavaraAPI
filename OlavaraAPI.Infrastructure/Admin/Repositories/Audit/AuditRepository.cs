using Dapper;
using OlavaraAPI.Application.Admin.DTOs.Audit;
using OlavaraAPI.Application.Admin.Interfaces.Repositories.Audit;
using OlavaraAPI.Infrastructure.Persistence.Context;
using Microsoft.Extensions.Logging;
using System.Data;

namespace OlavaraAPI.Infrastructure.Admin.Repositories.Audit
{
    public class AuditRepository : IAuditRepository
    {
        private readonly DapperContext _context;
        private readonly ILogger<AuditRepository> _logger;

        public AuditRepository(DapperContext context, ILogger<AuditRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
    }
}
