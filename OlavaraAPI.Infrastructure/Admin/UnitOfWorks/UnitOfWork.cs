using OlavaraAPI.Application.Admin.Interfaces.Repositories.AuthRepositories;
using OlavaraAPI.Application.Admin.Interfaces.Repositories.Password;
using OlavaraAPI.Application.Admin.Interfaces.UnitOfWork;
using OlavaraAPI.Application.Admin.Interfaces.Repositories.Menu;
namespace OlavaraAPI.Infrastructure.Admin.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        public IAdminAuthRepository AdminAuthRepository { get; }

        public IAdminMenuRepository AdminMenuRepository { get; }

        public IAdminPasswordRepository AdminPasswordRepository { get; }

        public UnitOfWork(
            IAdminAuthRepository adminAuthRepository,
            IAdminMenuRepository adminMenuRepository,
            IAdminPasswordRepository adminPasswordRepository)
        {
            AdminAuthRepository = adminAuthRepository;
            AdminMenuRepository = adminMenuRepository;
            AdminPasswordRepository = adminPasswordRepository;
        }
    }
}
