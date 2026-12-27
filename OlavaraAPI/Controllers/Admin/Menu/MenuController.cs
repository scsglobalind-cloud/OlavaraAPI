using OlavaraAPI.Application.Admin.DTOs.Authentication;
using OlavaraAPI.Application.Admin.DTOs.Menu;
using OlavaraAPI.Application.Admin.Interfaces.Services.Menu;
using OlavaraAPI.Domain.Admin.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OlavaraAPI.Controllers.Admin.Menu
{
    [Route("api/admin/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {
        private readonly IAdminMenuService _menuService;

        public MenuController(IAdminMenuService service)
        {
            _menuService = service;
        }

        // TODO: Olavara ke endpoints yahan add karein
    }
}
