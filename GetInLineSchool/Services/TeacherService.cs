using GetInLineSchool.DTOs.Request;
using GetInLineSchool.DTOs.Response;
using GetInLineSchool.Models;
using GetInLineSchool.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace GetInLineSchool.Services
{
    public class TeacherService
    {
        private readonly TeacherRepository _repository = new TeacherRepository();

        public async Task<(StatusCodes Code, string? Message)> CreateTeacherAsync(CreateTeacherRequest teacher, bool directorCheck = false)
        {
            try
            {
                if (directorCheck)
                {
                    var directorExists = await _repository.CheckDirectorExistsAsync(teacher);
                    if (directorExists > 0)
                        return (StatusCodes.Conflict, "Director already exists for this school.");
                }

                if (!directorCheck)//director is added by admin
                {
                    CodeRepository _codeRepository = new CodeRepository();

                    if (await _codeRepository.GetSignUpCodeAsync(teacher.IDSchool, 1, teacher.SignUpCode) == 0)
                        return (StatusCodes.NotFound, "Wrong sign up code.");
                }

                SchoolRepository schoolRepository = new SchoolRepository();
                string schoolCode = await schoolRepository.GetCodeBySchoolAsync(teacher.IDSchool);

                if (schoolCode == null)
                    return (StatusCodes.NotFound, "School not found.");

                string username = schoolCode + teacher.Username;
                teacher.Username = username;

                var result = await _repository.CheckUniqueFieldsAsync(teacher);

                if (result > 0)
                    return (StatusCodes.Conflict, "Unique fields violation.");

                string hashedPassword = HashingService.Hash(teacher.Password);
                teacher.Password = hashedPassword;

                var rows = await _repository.CreateTeacherAsync(teacher);

                return rows > 0 ? (StatusCodes.Created, null) : (StatusCodes.ServerError, "Failed to create teacher.");
            }
            catch (Exception ex)
            {
                return (StatusCodes.ServerError, "SQL error occurred.");
            }
        }

        public async Task<(StatusCodes Code, string? Message, GetUsertDataResponse? Response)> GetStudentDataAsync(int idTeacher)
        {
            try
            {
                var response = await _repository.GetSchoolStaffDataAsync(idTeacher);

                return response == null ?
                    (StatusCodes.NotFound, "School servant not found.", null)
                    : (StatusCodes.Success, null, response);
            }
            catch (Exception ex)
            {
                return (StatusCodes.ServerError, "SQL error occured.", null);
            }
        }

        public async Task<(StatusCodes Code, string? Message)> UpdatePasswordAsync(UpdatePasswordRequest request, int idStudent)
        {
            try
            {
                var hashedPassword = HashingService.Hash(request.Password.Trim());

                var result = await _repository.UpdatePasswordAsync(hashedPassword, idStudent);

                if (result < 1)
                    return (StatusCodes.ServerError, "Failed to update password.");

                return (StatusCodes.Success, null);
            }
            catch (Exception ex)
            {
                return (StatusCodes.ServerError, "SQL error occured.");
            }
        }

        public async Task<(StatusCodes Code, string? Message)> UpdateEmailAsync(UpdateEmailRequest request, int idTeacher)
        {
            try
            {
                var result = await _repository.UpdateEmailAsync(request.Email, idTeacher);

                if (result < 1)
                    return (StatusCodes.ServerError, "Failed to update email.");

                var sendEmailResult = await HelperService.SendEmail(request.Email, "Verification code", null);

                return (StatusCodes.Success, sendEmailResult.Message);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                return (StatusCodes.Conflict, "Email already exists.");
            }
            catch (Exception ex)
            {
                return (StatusCodes.ServerError, "SQL error occured.");
            }
        }
    }
}
