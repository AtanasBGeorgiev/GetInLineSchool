using Dapper;
using GetInLineSchool.DTOs.Request;
using GetInLineSchool.DTOs.Response;
using GetInLineSchool.Models;

namespace GetInLineSchool.Repositories
{
    public class TeacherRepository : BaseRepository
    {
        public async Task<int> CreateTeacherAsync(CreateTeacherRequest teacher)
        {
            using var connection = dbConnection;

            string sql = @"INSERT INTO Teachers (Username, Password, Email, IDSchool, Role)
                        VALUES (@Username, @Password, @Email, @IDSchool, @Role)";

            return await connection.ExecuteAsync(sql, teacher);
        }

        public async Task<int> CheckUniqueFieldsAsync(CreateTeacherRequest teacher)
        {
            using var connection = dbConnection;

            return await connection.QueryFirstOrDefaultAsync<int>
                ("SELECT COUNT(*) FROM TEACHERS WHERE Username=@Username OR Email=@Email", teacher);
        }

        public async Task<int> CheckDirectorExistsAsync(CreateTeacherRequest teacher)
        {
            using var connection = dbConnection;

            string sql = "SELECT COUNT(*) FROM TEACHERS WHERE Role=2 AND IDSchool=@IDSchool";

            return await connection.ExecuteScalarAsync<int>(sql, new { IDSchool = teacher.IDSchool });
        }

        public async Task<GetUsertDataResponse> GetSchoolStaffDataAsync(int IDTeacher)
        {
            using var connection = dbConnection;

            string sql = @"SELECT Username, Email FROM Teachers WHERE IDTeacher = @IDTeacher";

            return await connection.QueryFirstOrDefaultAsync<GetUsertDataResponse>(sql, new { IDTeacher = IDTeacher });
        }

        public async Task<int> UpdatePasswordAsync(string password, int idTeacher)
        {
            using var connection = dbConnection;

            string sql = @"UPDATE Teachers SET Password=@Password WHERE IDTeacher=@IDTeacher";

            return await connection.ExecuteAsync(sql, new { Password = password, IDTeacher = idTeacher });
        }

        public async Task<int> UpdateEmailAsync(string email, int idTeacher)
        {
            using var connection = dbConnection;

            string sql = @"UPDATE Teachers SET Email=@Email, IsActive = 0 WHERE IDTeacher=@IDTeacher";

            return await connection.ExecuteAsync(sql, new { Email = email, IDTeacher = idTeacher });
        }
    }
}
