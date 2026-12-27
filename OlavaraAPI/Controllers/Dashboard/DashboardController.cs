using OlavaraAPI.Application.Admin.DTOs.Dashboard;
using OlavaraAPI.Application.Admin.Interfaces.Services.Dashboard;
using OlavaraAPI.Domain.Admin.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OlavaraAPI.Controllers.Dashboard
{
    [Route("api/admin/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService service)
        {
            _dashboardService = service;
        }

        // TODO: Olavara ke endpoints yahan add karein
    }
}
