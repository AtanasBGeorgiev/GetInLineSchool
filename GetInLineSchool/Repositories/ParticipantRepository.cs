namespace GetInLineSchool.Repositories
{
    using Dapper;
    using GetInLineSchool.DTOs.Response;
    using GetInLineSchool.Models;
    public class ParticipantRepository : BaseRepository
    {
        public async Task<CreateParticipantResponse> CreateParticipantAsync(int idQueue, int idStudent,int place)
        {
            using var connection = dbConnection;

            string sql = place == 0 ? @"
                            BEGIN TRAN;
                            SET XACT_ABORT ON;

                            DECLARE @Place SMALLINT =1;

                            WHILE EXISTS
                            (
                                SELECT 1
                                FROM Participants WITH(UPDLOCK,HOLDLOCK)
                                WHERE IDQueue = @IDQueue AND Place = @Place
                            )
                                SET @Place=@Place+1;

                            INSERT INTO Participants(IDQueue,IDStudent,Place)
                            OUTPUT INSERTED.IDQueue, INSERTED.Place
                            VALUES(@IDQueue,@IDStudent,@Place)

                            COMMIT
                            "
                         :
                            @"INSERT INTO Participants(IDQueue,IDStudent,Place)
                            OUTPUT INSERTED.IDQueue, INSERTED.Place
                            VALUES(@IDQueue,@IDStudent,@BookedPlace)";

            return await connection.QuerySingleAsync<CreateParticipantResponse>(sql, new { IDQueue = idQueue, IDStudent = idStudent, BookedPlace = place });
        }

        //Gets only active queue from student's school
        public async Task<Queue>GetQueueDataAsync(int idStudent,string code)
        {
            using var connection = dbConnection;

            string sql = @"
                            SELECT Q.IDQueue,Q.IDStudent,Q.IDClass,Q.Duration,Q.Date 
                            FROM Classes C JOIN Students S
                            ON C.IDClass = S.IDClass
                            JOIN Queues Q
                            ON Q.IDSchool = C.IDSchool
                            WHERE S.IDStudent = @IDStudent AND Code = @Code AND Q.Date+Q.Duration*60>
	                            DATEDIFF_BIG(
                                    SECOND,
                                    '2025-01-01',
                                    CONVERT(
                                        DATETIME2,
                                        SYSUTCDATETIME()
                                            AT TIME ZONE 'UTC'
                                            AT TIME ZONE 'E. Europe Standard Time'
                                    )
                                );";

            return await connection.QueryFirstOrDefaultAsync<Queue>(sql, new { IDStudent = idStudent, Code = code });
        }

        //student can join queue only for his class
        public async Task<int> CheckQueueAndStudentClassAsync(int idStudent, int idQueue)
        {
            using var connection = dbConnection;

            string sql = @"SELECT Q.IDClass
                            FROM Queues Q JOIN Students S
                            ON Q.IDClass = S.IDClass
                            WHERE S.IDStudent = @IDStudent AND Q.IDQueue = @IDQueue";

            return await connection.QueryFirstOrDefaultAsync<int>(sql, new { IDStudent = idStudent, IDQueue = idQueue });
        }

        public async Task<int> CheckIfStudentIsInQueueAsync(int idStudent, int idQueue)
        {
            using var connection = dbConnection;
            string sql = @"SELECT COUNT(*)
                            FROM Participants
                            WHERE IDStudent = @IDStudent AND IDQueue = @IDQueue";
            return await connection.QueryFirstOrDefaultAsync<int>(sql, new { IDStudent = idStudent, IDQueue = idQueue });
        }

        public async Task<int> CheckStudentQueue(int idStudent,int idQueue)
        {
            using var connection = dbConnection;

            string sql = @"
                            SELECT COUNT(*)
                            FROM Participants
                            WHERE IDQueue = @IDQueue AND IDStudent=@IDStudent";

            return await connection.ExecuteScalarAsync<int>(sql, new { IDStudent = idStudent, IDqueue = idQueue });
        }
        public async Task<List<GetQueueParticipantsResponse>> GetQueueParticipantsAsync(int idQueue)
        {
            using var connection = dbConnection;

            string sql = @"
                            SELECT S.Username,P.Place
                            FROM Students S JOIN Participants P
                            ON S.IDStudent = P.IDStudent
                            WHERE P.IDQueue = @IDQueue AND P.Passed = 0
                            ORDER BY Place";

            var result = await connection.QueryAsync<GetQueueParticipantsResponse>(sql, new { IDqueue = idQueue });

            return result.ToList();
        }

        public async Task<int> PassQueueAsync(int idStudent, int idQueue)
        {
            using var connection = dbConnection;

            string sql = @"UPDATE Participants SET Passed=1 WHERE IDStudent=@IDStudent AND IDQueue=@IDQueue";

            return await connection.ExecuteAsync(sql, new { IDStudent = idStudent, IDQueue = idQueue });
        }
    }
}
