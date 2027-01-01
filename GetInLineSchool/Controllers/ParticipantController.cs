using GetInLineSchool.DTOs.Request;
using GetInLineSchool.Models;
using GetInLineSchool.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace GetInLineSchool.Controllers
{
    [ApiController]
    [Route("api/participant")]
    public class ParticipantController : BaseController
    {
        private readonly ParticipantService _service = new ParticipantService();

        [HttpPost]
        [EnableRateLimiting("limitIP")]
        [Authorize(Policy = "Student")]
        public async Task<IActionResult> CreateParticipant([FromBody] CreateParticipantRequest request)
        {
            int idStudent = int.Parse(User.Claims.FirstOrDefault(c => c.Type == "id")?.Value);

            var result = await _service.CreateParticipantAsync(request, idStudent);

            return await ReturnStatusCode(result.Code, result.Message, result.Response);
        }

        [HttpGet]
        [EnableRateLimiting("limitIP")]
        [Authorize(Policy = "StudentTeacher")]
        public async Task<IActionResult>GetQueueParticipants([FromBody] PassQueueRequest request)
        {
            int idStudent = int.Parse(User.Claims.FirstOrDefault(c => c.Type == "id")?.Value);

            var result = await _service.GetQueueParticipantsAsync(idStudent, request.IDQueue);

            return await ReturnStatusCode(result.Code, result.Message, result.Response);
        }

        [HttpPut("pass-queue")]
        [EnableRateLimiting("limitIP")]
        [Authorize(Policy = "Student")]
        public async Task<IActionResult> PassQueue([FromBody] PassQueueRequest request)
        {
            int idStudent = int.Parse(User.Claims.FirstOrDefault(c => c.Type == "id")?.Value);

            var result = await _service.PassQueueAsync(idStudent, request.IDQueue);

            return await ReturnStatusCode<Participant>(result.Code, result.Message, null);
        }
    }
}
