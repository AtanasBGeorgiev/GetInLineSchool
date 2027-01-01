using Microsoft.AspNetCore.Mvc;
using GetInLineSchool.DTOs.Request;
using GetInLineSchool.Services;
using GetInLineSchool.DTOs.Response;
using Microsoft.AspNetCore.RateLimiting;
using System.Collections.Concurrent;

namespace GetInLineSchool.Controllers
{
    [ApiController]
    [Route("api/login")]
    public class LoginController : BaseController
    {
        private readonly LoginService _service = new LoginService();

        private static readonly ConcurrentDictionary<string, ConcurrentQueue<DateTime>> _loginAttempts = new ConcurrentDictionary<string, ConcurrentQueue<DateTime>>();

        [HttpPost]
        [EnableRateLimiting("limitIP")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            request.Username = request.Username.Trim();
            request.Password = request.Password.Trim();

            LimiterService LimiterService = new LimiterService(_loginAttempts);

            if (LimiterService.IsBlocked(request.Username))
                return await ReturnStatusCode<LoginResponse>(Services.StatusCodes.RequestsLimit, "Too many attempts. Please try again later.", null);

            char firstChar = request.Username[0];

            var result = await _service.LoginAsync(request.Username, request.Password, firstChar);

            return await ReturnStatusCode<LoginResponse>(result.Code, result.Message, new LoginResponse { Token = result.Token });
        }
    }
}
