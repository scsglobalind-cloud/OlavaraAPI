using OlavaraAPI.Application.Admin.Interfaces.Repositories.AuthRepositories;
using OlavaraAPI.Application.Admin.Interfaces.Repositories.Menu;
using OlavaraAPI.Application.Admin.Interfaces.Repositories.Password;

namespace OlavaraAPI.Application.Admin.Interfaces.UnitOfWork
{
    public interface IUnitOfWork
    {
        IAdminAuthRepository AdminAuthRepository { get; }
        IAdminMenuRepository AdminMenuRepository { get; }
        IAdminPasswordRepository AdminPasswordRepository { get; }
    }
}
