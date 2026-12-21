namespace GetInLineSchool.Services
{
    using GetInLineSchool.DTOs.Request;
    using GetInLineSchool.DTOs.Response;
    using GetInLineSchool.Repositories;
    using Microsoft.Data.SqlClient;

    public class ParticipantService
    {
        private readonly ParticipantRepository _repository = new ParticipantRepository();

        public async Task<(StatusCodes Code, string? Message, CreateParticipantResponse? Response)> CreateParticipantAsync(CreateParticipantRequest request, int idStudent)
        {
            try
            {
                var queue = await _repository.GetQueueDataAsync(idStudent, request.Code);

                if (queue == null)
                    return (StatusCodes.NotFound, "Queue not found or has expired.", null);

                if (queue.IDClass != null)//means queue is for a specific class
                {
                    var checkStudentClass = await _repository.CheckQueueAndStudentClassAsync(idStudent, queue.IDQueue);
                    if (checkStudentClass == 0)
                        return (StatusCodes.Forbidden, "You cannot join this queue because it is not for your class.", null);
                }

                var checkParticipantExists = await _repository.CheckIfStudentIsInQueueAsync(idStudent, queue.IDQueue);
                if (checkParticipantExists > 0)
                    return (StatusCodes.Conflict, "You are already in this queue.", null);

                if (request.Place > 0)//only student creator of a queue can choose a place
                {
                    if (queue.IDStudent != idStudent)
                        return (StatusCodes.Forbidden, "You cannot book a place because you have not created this queue.", null);
                }

                var participant = await _repository.CreateParticipantAsync(queue.IDQueue, idStudent, request.Place);
                return participant != null
                    ? (StatusCodes.Created, null, participant)
                    : (StatusCodes.ServerError, "Failed to create participant.", null);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                return (StatusCodes.Conflict, "A record with this unique value already exists.", null);
            }
            catch (Exception ex)
            {
                return (StatusCodes.ServerError, "SQL error occured.", null);
            }
        }
        public async Task<(StatusCodes Code, string? Message, List<GetQueueParticipantsResponse>? Response)> GetQueueParticipantsAsync(int idStudent, int idQueue)
        {
            try
            {
                var check = await _repository.CheckStudentQueue(idStudent, idQueue);
                if (check == 0)
                    return (StatusCodes.BadRequest, "You are not enrolled in that queue.", null);

                var result = await _repository.GetQueueParticipantsAsync(idQueue);

                return result != null ?
                    (StatusCodes.Success, null,result)
                    : (StatusCodes.ServerError, "No participants.",null);
            }
            catch (Exception ex)
            {
                return (StatusCodes.ServerError, "SQL error occured.", null);
            }
        }

        public async Task<(StatusCodes Code, string? Message)> PassQueueAsync(int idStudent, int idQueue)
        {
            try
            {
                var result = await _repository.PassQueueAsync(idStudent, idQueue);

                return result > 0 ?
                    (StatusCodes.Success, null)
                    : (StatusCodes.ServerError, "Failed to pass the queue. Are you enrolled?");
            }
            catch (Exception ex)
            {
                return (StatusCodes.ServerError, "SQL error occured.");
            }
        }
    }
}
