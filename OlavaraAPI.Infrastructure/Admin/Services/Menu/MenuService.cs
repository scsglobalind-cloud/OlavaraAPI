using OlavaraAPI.Application.Admin.DTOs.Authentication;
using OlavaraAPI.Application.Admin.DTOs.Menu;
using OlavaraAPI.Application.Admin.Interfaces.Repositories.Menu;
using OlavaraAPI.Application.Admin.Interfaces.Services.Menu;
using OlavaraAPI.Domain.Admin.Common;

namespace OlavaraAPI.Infrastructure.Admin.Services.Menue
{
    public class MenuService : IAdminMenuService
    {
        private readonly IAdminMenuRepository _menuRepository;

        public MenuService(IAdminMenuRepository menuRepository)
        {
            _menuRepository = menuRepository;
        }
    }
}
