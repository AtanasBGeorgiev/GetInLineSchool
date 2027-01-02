using Dapper;
using GetInLineSchool.DTOs.Response;
using GetInLineSchool.Models;

namespace GetInLineSchool.Repositories
{
    public class AdminRepository : BaseRepository
    {
        public async Task<GetAdminDataResponse> GetAdminDataAsync(int adminId)
        {
            using var connection = dbConnection;

            string sql="SELECT Username,Email,Phone FROM Admins WHERE IDAdmin = @AdminId";

            return await connection.QueryFirstOrDefaultAsync<GetAdminDataResponse>(sql, new { AdminId = adminId });
        }

        public async Task<int> UpdateAdminPasswordAsync(int adminId, string newPassword)
        {
            using var connection = dbConnection;

            string sql = "UPDATE Admins SET Password = @NewPassword WHERE IDAdmin = @IDAdmin";

            return await connection.ExecuteAsync(sql, new { NewPassword = newPassword, IDAdmin = adminId });
        }
        public async Task<int> UpdateAdminPhoneAsync(int adminId, string newPhone)
        {
            using var connection = dbConnection;

            string sql = "UPDATE Admins SET Phone = @Phone WHERE IDAdmin = @IDAdmin";

            return await connection.ExecuteAsync(sql, new { Phone = newPhone, IDAdmin = adminId });
        }
        public async Task<List<SubscriptionPlan>> GetSubPlansAsync()
        {
            using var connection = dbConnection;

            string sql = "SELECT * FROM SubscriptionPlans";

            var result = await connection.QueryAsync<SubscriptionPlan>(sql);

            return result.ToList();
        }
        public async Task<int> UpdateSubPlansAsync(SubscriptionPlan plan)
        {
            using var connection = dbConnection;

            string sql = "UPDATE SubscriptionPlans SET Name = @Name, Price = @Price WHERE IDSubscriptionPlan = @IDSubscriptionPlan";

            return await connection.ExecuteAsync(sql, plan);
        }
    }
}
