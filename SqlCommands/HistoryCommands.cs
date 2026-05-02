using Microsoft.Data.Sqlite;
using project_web.Models;
using Dapper;

namespace project_web.SqlCommands
{
    public class HistoryCommands
    {
        private readonly string connectionString;

        public HistoryCommands(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<HistoryRecord>> GetGlobalHistoryAsync()
        {
            using var db = new SqliteConnection(connectionString);

            string sql = @"
                SELECT 
                    ChangeDate, 
                    'Room' AS EntityType, 
                    RoomId AS EntityId, 
                    LogReason, 
                    UserId AS ChangerId, 
                    'Name: ' || Name || ', Capacity: ' || Capacity AS Details 
                FROM RoomHistory

                UNION ALL

                SELECT 
                    ChangeDate, 
                    'User' AS EntityType, 
                    UserId AS EntityId, 
                    LogReason, 
                    ChangerId, 
                    'Email: ' || Email || ', Name: ' || Name || ' ' || Surname AS Details 
                FROM UserHistory

                UNION ALL

                SELECT 
                    ChangeDate, 
                    'Reservation' AS EntityType, 
                    ReservationId AS EntityId, 
                    LogReason, 
                    UserId AS ChangerId, 
                    'From: ' || TimeFrom || ', To: ' || TimeTo AS Details 
                FROM ReservationHistory

                ORDER BY ChangeDate DESC;
            ";

            return await db.QueryAsync<HistoryRecord>(sql);
        }
    }
}
