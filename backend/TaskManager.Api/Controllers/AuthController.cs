using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.Services;

namespace TaskManager.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("token")]
        public ActionResult<object> GetToken([FromBody] dynamic request)
        {
            try
            {
                string userId = request.userId ?? "anonymous";
                var token = _authService.GenerateToken(userId);
                return Ok(new { token, expiresIn = 3600 });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating token");
                return StatusCode(500, new { error = "Internal server error" });
            }
        }
    }
}
