using OlavaraAPI.Application.Admin.DTOs.Authentication;
using OlavaraAPI.Application.Admin.Interfaces.Repositories.AuthRepositories;
using OlavaraAPI.Application.Admin.Interfaces.Repositories.Menu;
using OlavaraAPI.Application.Admin.Interfaces.Repositories.Password;
using OlavaraAPI.Application.Admin.Interfaces.Services.Password;
using OlavaraAPI.Application.Admin.Interfaces.UnitOfWork;
using OlavaraAPI.Domain.Admin.Common;
using OlavaraAPI.Infrastructure.Admin.Repositories.Password;
using Microsoft.Extensions.Logging;

namespace OlavaraAPI.Infrastructure.Admin.Services.Password
{
    public class PasswordService : IAdminPasswordService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PasswordService> _logger;
        private readonly IAdminPasswordRepository _passwordRepository;

        public PasswordService(IUnitOfWork unitOfWork, ILogger<PasswordService> logger, IAdminPasswordRepository passwordRepository)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _passwordRepository = passwordRepository;
        }
    }
}
