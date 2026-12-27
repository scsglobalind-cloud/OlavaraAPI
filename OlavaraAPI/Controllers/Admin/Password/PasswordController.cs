using Asp.Versioning;
using OlavaraAPI.Application.Admin.DTOs.Authentication;
using OlavaraAPI.Application.Admin.Interfaces.Services.Password;
using OlavaraAPI.Domain.Admin.Common;
using OlavaraAPI.Infrastructure.Admin.Services.Password;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace OlavaraAPI.Controllers.Admin.Password
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/admin/password")]
    public class PasswordController : ControllerBase
    {
        private readonly IAdminPasswordService _service;

        public PasswordController(IAdminPasswordService service)
        {
            _service = service;
        }

        // TODO: Olavara ke endpoints yahan add karein
    }
}
