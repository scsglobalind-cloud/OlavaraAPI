using Asp.Versioning;
using OlavaraAPI.Application.Admin.DTOs.Authentication;
using OlavaraAPI.Application.Admin.Interfaces.Services.AuthServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OlavaraAPI.Controllers.Admin.Authentication
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/admin/auth")]
    [Authorize]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAdminAuthService _service;

        public AuthenticationController(IAdminAuthService service)
        {
            _service = service;
        }

        // TODO: Olavara ke endpoints yahan add karein
    }
}
