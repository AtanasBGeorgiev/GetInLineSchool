using GetInLineSchool.DTOs.Request;
using GetInLineSchool.Models;
using GetInLineSchool.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GetInLineSchool.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Policy = "Admin")]
    public class AdminController : BaseController
    {
        private readonly AdminService _service = new AdminService();

        [HttpGet("data")]
        public async Task<IActionResult> GetAdminData()
        {
            int adminId = int.Parse(User.Claims.FirstOrDefault(c => c.Type == "id").Value);

            var result = await _service.GetAdminDataAsync(adminId);

            return await ReturnStatusCode(result.Code, result.Message, result.AdminData);
        }

        [HttpPost("update-password")]
        public async Task<IActionResult> UpdatePassword([FromBody] UpdatePasswordRequest request)
        {
            int adminId = int.Parse(User.Claims.FirstOrDefault(c => c.Type == "id").Value);

            var result = await _service.UpdateAdminPasswordAsync(adminId, request.Password);

            return await ReturnStatusCode<Admin>(result.Code, result.Message, null);
        }

        [HttpPost("update-phone")]
        public async Task<IActionResult> UpdatePhone([FromBody] UpdatePhoneRequest request)
        {
            int adminId = int.Parse(User.Claims.FirstOrDefault(c => c.Type == "id").Value);

            var result = await _service.UpdateAdminPhoneAsync(adminId, request.Phone);

            return await ReturnStatusCode<Admin>(result.Code, result.Message, null);
        }

        [HttpGet("subplans")]
        public async Task<IActionResult> GetSubPlans()
        {
            var result = await _service.GetSubPlansAsync();
            return await ReturnStatusCode(result.Code, result.Message, result.Plans);
        }

        [HttpPut("upd-subplans")]
        public async Task<IActionResult> UpdateSubPlans([FromBody] SubscriptionPlan request)
        {
            string adminId = User.Claims.FirstOrDefault(c => c.Type == "id").Value;
            var result = await _service.UpdateSubPlansAsync(request, adminId);

            return await ReturnStatusCode<SubscriptionPlan>(result.Code, result.Message, null);
        }
    }
}
