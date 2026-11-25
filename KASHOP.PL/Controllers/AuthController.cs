using KASHOP.BLL.Settings;
using KASHOP.DAL.DTO.Requests;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KASHOP.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService) {
        _authService = authService;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var (success, errors) = await _authService.RegisterAsync(request);
            return success ? Ok() : BadRequest(new { errors });
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var (success, errors, response) = await _authService.LoginAsync(request);
            return success ? Ok(response) : BadRequest(new { errors });
        }
    }
}
