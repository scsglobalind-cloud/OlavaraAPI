using OlavaraAPI.Application.Admin.DTOs.Audit;
using OlavaraAPI.Application.Admin.Interfaces.Repositories.Audit;
using OlavaraAPI.Application.Admin.Interfaces.Services.Audit;

namespace OlavaraAPI.Infrastructure.Admin.Services.Audit
{
    public class AuditService : IAuditService
    {
        private readonly IAuditRepository _repository;

        public AuditService(IAuditRepository repository)
        {
            _repository = repository;
        }
    }
}
