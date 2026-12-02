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
            var result = await _authService.RegisterAsync(request);
            return result.IsSuccsess ? Ok() : BadRequest(new { errors=result.Errors });
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);
            return result.IsSuccsess ? Ok(result.Data) : BadRequest(new { errors=result.Errors });
        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromQuery]string userId,[FromQuery] string token)
        {
            var result = await _authService.ConfirmEmailAsync(userId, token);
            return result.IsSuccsess? Ok("Email confirmed successfully") : BadRequest(new { errors=result.Errors });
        }
    }
}
