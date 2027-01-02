using GetInLineSchool.DTOs.Response;
using GetInLineSchool.Models;
using GetInLineSchool.Repositories;
using Microsoft.Data.SqlClient;

namespace GetInLineSchool.Services
{
    public class AdminService
    {
        private readonly AdminRepository _repository = new AdminRepository();

        public async Task<(StatusCodes Code, string? Message, GetAdminDataResponse? AdminData)> GetAdminDataAsync(int adminId)
        {
            try
            {
                var data = await _repository.GetAdminDataAsync(adminId);

                return data == null ?
                     (StatusCodes.NotFound, "Admin not found.", null)
                : (StatusCodes.Success, null, data);
            }
            catch (Exception ex)
            {
                return (StatusCodes.ServerError, "SQL error occured.", null);
            }
        }

        public async Task<(StatusCodes Code, string? Message)> UpdateAdminPasswordAsync(int adminId, string newPassword)
        {
            try
            {
                string hashedPassword = HashingService.Hash(newPassword);
                int result = await _repository.UpdateAdminPasswordAsync(adminId, hashedPassword);

                return result == 0 ?
                    (StatusCodes.NotFound, "Failed to update password.")
                : (StatusCodes.Success, null);
            }
            catch (Exception ex)
            {
                return (StatusCodes.ServerError, "SQL error occured.");
            }
        }

        public async Task<(StatusCodes Code, string? Message)> UpdateAdminPhoneAsync(int adminId, string newPhone)
        {
            try
            {
                int result = await _repository.UpdateAdminPhoneAsync(adminId, newPhone);

                return result == 0 ?
                    (StatusCodes.NotFound, "Failed to update phone number.")
                : (StatusCodes.Success, null);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                return (StatusCodes.Conflict, "Phone already in use.");
            }
            catch (Exception ex)
            {
                return (StatusCodes.ServerError, "SQL error occured.");
            }
        }

        public async Task<(StatusCodes Code, string? Message, List<SubscriptionPlan> Plans)> GetSubPlansAsync()
        {
            try
            {
                var plans = await _repository.GetSubPlansAsync();

                return plans.Count > 0 ?
                    (StatusCodes.Success, null, plans)
                    : (StatusCodes.NotFound, "No subscription plans found.", null);
            }
            catch (Exception ex)
            {
                return (StatusCodes.ServerError, "SQL error occured.", null);
            }
        }
        public async Task<(StatusCodes Code, string? Message)> UpdateSubPlansAsync(SubscriptionPlan plan, string adminId)
        {
            try
            {
                if (adminId != "1")
                    return (StatusCodes.Unauthorized, "You are not authorized to update subscription plans.");

                int result = await _repository.UpdateSubPlansAsync(plan);

                return result == 0 ?
                    (StatusCodes.NotFound, "Failed to update subscription plan.")
                : (StatusCodes.Success, null);
            }
            catch (Exception ex)
            {
                return (StatusCodes.ServerError, "SQL error occured.");
            }
        }
    }
}