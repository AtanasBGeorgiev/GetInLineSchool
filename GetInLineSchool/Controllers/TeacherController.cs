using GetInLineSchool.DTOs.Request;
using GetInLineSchool.DTOs.Response;
using GetInLineSchool.Models;
using GetInLineSchool.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Collections.Concurrent;
using System.Security.Claims;

namespace GetInLineSchool.Controllers
{
    [ApiController]
    [Route("api/teachers")]
    public class TeacherController : BaseController
    {
        private readonly TeacherService _service = new TeacherService();
        private readonly LoginService _loginService = new LoginService();

        private static readonly ConcurrentDictionary<string, ConcurrentQueue<DateTime>> _updEmailAttempts = new ConcurrentDictionary<string, ConcurrentQueue<DateTime>>();

        [HttpPost]
        [EnableRateLimiting("limitIP")]
        public async Task<IActionResult> Create([FromBody] CreateTeacherRequest teacher)
        {
            string password = teacher.Password;
            //Only admin can create director
            string role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (teacher.Role == 2 && role != "1")
                return Unauthorized(ServiceResult<Teacher>.Failure(null, new List<Error>() { new Error { Key = "Authorization", Message = "You have not permission to create a director." } }));

            var result = (teacher.Role == 2 && role == "1") ?
                await _service.CreateTeacherAsync(teacher, true) :
                await _service.CreateTeacherAsync(teacher);

            if (result.Code == Services.StatusCodes.Created)
            {
                var emailResult = await HelperService.SendEmail(teacher.Email, "Потвърждение на регистрацията и верификационен код", teacher.Username);

                if (teacher.Role != 2)//because director is created from an admin so token can not be accessed by a director
                {
                    var loginResult = await _loginService.LoginAsync(teacher.Username, password, teacher.Username.Trim()[0]);

                    if (loginResult.Code == Services.StatusCodes.Success)
                        return StatusCode(201, ServiceResult<LoginResponse>.Success(new LoginResponse { Token = loginResult.Token }));

                    return StatusCode(201, ServiceResult<LoginResponse>.Success(new LoginResponse { Token = loginResult.Token }, new List<Error>() { new Error { Key = "Login", Message = "Created successfully but login failed." } }));
                }

                if (emailResult.Code == Services.StatusCodes.Success)
                    return StatusCode(201, ServiceResult<Teacher>.Success(null));

                return StatusCode(500, ServiceResult<Teacher>.Failure(null, new List<Error>() { new Error { Key = "Global", Message = "User is created successfully but " + emailResult.Message } }));
            }

            return await ReturnStatusCode<Teacher>(result.Code, result.Message, null);
        }

        [HttpGet]
        [EnableRateLimiting("limitIP")]
        [Authorize(Policy = "SchoolStaff")]
        public async Task<IActionResult> GetStudentData()
        {
            int idTeacher = Convert.ToInt32(User.Claims.FirstOrDefault(c => c.Type == "id")?.Value);

            var result = await _service.GetStudentDataAsync(idTeacher);

            return await ReturnStatusCode(result.Code, result.Message, result.Response);
        }

        [HttpPut("update-password")]
        [EnableRateLimiting("limitIP")]
        [Authorize(Policy = "SchoolStaff")]
        public async Task<IActionResult> UpdatePassword([FromBody] UpdatePasswordRequest request)
        {
            int idTeacher = Convert.ToInt32(User.Claims.FirstOrDefault(c => c.Type == "id")?.Value);

            var result = await _service.UpdatePasswordAsync(request, idTeacher);

            return await ReturnStatusCode<Teacher>(result.Code, result.Message, null);
        }

        [HttpPut("update-email")]
        [EnableRateLimiting("limitIP")]
        [Authorize(Policy = "SchoolStaff")]
        public async Task<IActionResult> UpdateEmail([FromBody] UpdateEmailRequest request)
        {
            int idTeacher = Convert.ToInt32(User.Claims.FirstOrDefault(c => c.Type == "id")?.Value);

            LimiterService LimiterService = new LimiterService(_updEmailAttempts, 2);//2 attempts per minute

            if (LimiterService.IsBlocked(idTeacher.ToString()))
                return await ReturnStatusCode<LoginResponse>(Services.StatusCodes.RequestsLimit, "Too many attempts. Please try again later.", null);

            var result = await _service.UpdateEmailAsync(request, idTeacher);

            return await ReturnStatusCode<Teacher>(result.Code, result.Message, null);
        }
    }
}
