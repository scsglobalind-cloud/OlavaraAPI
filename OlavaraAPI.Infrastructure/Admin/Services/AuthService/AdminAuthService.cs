using OlavaraAPI.Application.Admin.DTOs.Audit;
using OlavaraAPI.Application.Admin.DTOs.Authentication;
using OlavaraAPI.Application.Admin.Interfaces.Services.Audit;
using OlavaraAPI.Application.Admin.Interfaces.Services.AuthServices;
using OlavaraAPI.Application.Admin.Interfaces.UnitOfWork;
using OlavaraAPI.Domain.Admin.Common;
using Microsoft.Extensions.Logging;

namespace OlavaraAPI.Infrastructure.Admin.Services.AuthService
{
    public class AdminAuthService : IAdminAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AdminAuthService> _logger;
        private readonly IAuditService _auditService;

        public AdminAuthService(IUnitOfWork unitOfWork, ILogger<AdminAuthService> logger, IAuditService auditService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _auditService = auditService;
        }
    }
}
