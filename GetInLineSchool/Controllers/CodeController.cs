using GetInLineSchool.DTOs.Request;
using GetInLineSchool.DTOs.Response;
using GetInLineSchool.Models;
using GetInLineSchool.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.RateLimiting;
using System.Collections.Concurrent;

namespace GetInLineSchool.Controllers
{
    [ApiController]
    [Route("api/code")]
    public class CodeController : BaseController
    {
        private readonly CodeService _service = new CodeService();
        private static readonly ConcurrentDictionary<string, ConcurrentQueue<DateTime>> _verEmailAttempts = new ConcurrentDictionary<string, ConcurrentQueue<DateTime>>();
        private static readonly ConcurrentDictionary<string, ConcurrentQueue<DateTime>> _verCodeAttempts = new ConcurrentDictionary<string, ConcurrentQueue<DateTime>>();
        private static readonly ConcurrentDictionary<string, ConcurrentQueue<DateTime>> _signCodeClassAttempts = new ConcurrentDictionary<string, ConcurrentQueue<DateTime>>();
        private static readonly ConcurrentDictionary<string, ConcurrentQueue<DateTime>> _signCodeTeachersAttempts = new ConcurrentDictionary<string, ConcurrentQueue<DateTime>>();

        [HttpPost("verify-email")]
        [EnableRateLimiting("limitIP")]
        [Authorize]
        public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailRequest request)
        {
            string userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
            string role = User.FindFirst(ClaimTypes.Role)?.Value;

            LimiterService limiterService = new LimiterService(_verEmailAttempts);

            if (limiterService.IsBlocked(userId))
                return await ReturnStatusCode<VerificationCode>(Services.StatusCodes.RequestsLimit, "Too many attempts to verify email. Please try again later.", null);

            var result = await _service.VerifyEmailAsync(request, userId, role);

            return await ReturnStatusCode<VerificationCode>(result.Code, result.Message, null);
        }

        [HttpPost("create-ver-code")]
        [EnableRateLimiting("limitIP")]
        [Authorize]
        public async Task<IActionResult> CreateVerificationCode()
        {
            string userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
            string role = User.FindFirst(ClaimTypes.Role)?.Value;

            LimiterService limiterService = new LimiterService(_verCodeAttempts);

            if (limiterService.IsBlocked(userId))
                return await ReturnStatusCode<VerificationCode>(Services.StatusCodes.RequestsLimit, "Too many attempts to create ver code. Please try again later.", null);

            var result = await _service.CreateVerificationCode(userId, role);

            return await ReturnStatusCode<VerificationCode>(result.Code, result.Message, null);
        }

        [HttpPost("sign-up-code")]
        [EnableRateLimiting("limitIP")]
        [Authorize(Policy = "TeacherOrDirector")]
        public async Task<IActionResult> CreateSignUpCode([FromBody] SignUpCodeRequest request)
        {
            string userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
            string role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (request.IDClass == 0)//0 means code is requested by the director and is intended for teachers at one school so we can limit director's id
            {
                LimiterService limiterService = new LimiterService(_signCodeTeachersAttempts);

                if (limiterService.IsBlocked(userId))
                    return await ReturnStatusCode<VerificationCode>(Services.StatusCodes.RequestsLimit, "Too many attempts to create signup code for your school. Please try again later.", null);
            }
            else //otherwise code is intended for class so we can limit classID
            {
                LimiterService limiterService = new LimiterService(_signCodeClassAttempts);

                if (limiterService.IsBlocked(request.IDClass.ToString()))
                    return await ReturnStatusCode<VerificationCode>(Services.StatusCodes.RequestsLimit, "Too many attempts to create signup code for this class. Please try again later.", null);
            }

            var result = await _service.CreateSignUpCode(userId, role, request.CodeType, request.IDClass);

            return await ReturnStatusCode<CreateSignUpCodeResponse>(result.Code, result.Message, new CreateSignUpCodeResponse { Code = result.signUpCode });
        }
    }
}
