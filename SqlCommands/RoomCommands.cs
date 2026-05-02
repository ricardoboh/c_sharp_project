using Microsoft.Data.Sqlite;
using project_web.Models;
using System.Data;
using System.Collections.Generic;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace project_web.SqlCommands
{
    public class RoomCommands
    {
        private readonly string connectionString;

        public RoomCommands(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IEnumerable<Room> GetAllRooms()
        {
            using (IDbConnection db = new SqliteConnection(connectionString))
            {
                return db.Query<Room>("SELECT * FROM Room");
            }
        }

        public async Task<IEnumerable<Room>> GetAllRoomsAsync()
        {
            using var db = new SqliteConnection(connectionString);
            return await db.QueryAsync<Room>("SELECT * FROM Room");
        }

        public Room GetRoomById(int id)
        {
            using (IDbConnection db = new SqliteConnection(connectionString))
            {
                return db.QuerySingleOrDefault<Room>("SELECT * FROM Room WHERE Id = @Id", new { Id = id });
            }
        }

        public async Task<Room> GetRoomByIdAsync(int id)
        {
            using (IDbConnection db = new SqliteConnection(connectionString))
            {
                return db.QuerySingleOrDefault<Room>("SELECT * FROM Room WHERE Id = @Id", new { Id = id });
            }
        }

        public void CreateRoom(Room room, User user)
        {
            using var db = new SqliteConnection(connectionString);
            db.Open();
            using var trans = db.BeginTransaction();

            try
            {
                string sql = @"INSERT INTO Room (Name, Capacity, Equipment, MaxTime) 
                               VALUES (@Name, @Capacity, @Equipment, @MaxTime)
                               RETURNING Id;";
                int newRoomId = db.QuerySingle<int>(sql, room, trans);

                string historySql = @"INSERT INTO RoomHistory (RoomId, Name, Capacity, Equipment, MaxTime, ChangeDate, UserId, LogReason)
                                      VALUES (@RoomId, @Name, @Capacity, @Equipment, @MaxTime, @ChangeDate, @UserId, 'Create of new Room')";
                db.Execute(historySql, new
                {
                    RoomId = newRoomId,
                    room.Name,
                    room.Capacity,
                    room.Equipment,
                    room.MaxTime,
                    ChangeDate = DateTime.Now,
                    UserId = user.Id,
                }, trans);

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        public async Task CreateRoomAsync(Room room, User user)
        {
            using var db = new SqliteConnection(connectionString);
            await db.OpenAsync();
            using var trans = db.BeginTransaction();

            try
            {
                string sql = @"INSERT INTO Room (Name, Capacity, Equipment, MaxTime) 
                       VALUES (@Name, @Capacity, @Equipment, @MaxTime)
                       RETURNING Id;";

                int newRoomId = await db.QuerySingleAsync<int>(sql, room, trans);

                string historySql = @"INSERT INTO RoomHistory (RoomId, Name, Capacity, Equipment, MaxTime, ChangeDate, UserId, LogReason)
                              VALUES (@RoomId, @Name, @Capacity, @Equipment, @MaxTime, @ChangeDate, @UserId, 'Create of new Room')";

                await db.ExecuteAsync(historySql, new
                {
                    RoomId = newRoomId,
                    room.Name,
                    room.Capacity,
                    room.Equipment,
                    room.MaxTime,
                    ChangeDate = DateTime.Now,
                    UserId = user.Id,
                }, trans);

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }
        public void UpdateRoom(Room room, User user)
        {
            using var db = new SqliteConnection(connectionString);
            db.Open();
            using var trans = db.BeginTransaction();

            try
            {
                string sql = @"UPDATE Room SET Name = @Name, Capacity = @Capacity, 
                               Equipment = @Equipment, MaxTime = @MaxTime WHERE Id = @Id";
                db.Execute(sql, room, trans);

                string historySql = @"INSERT INTO RoomHistory (RoomId, Name, Capacity, Equipment, MaxTime, ChangeDate, UserId, LogReason)
                                      VALUES (@Id, @Name, @Capacity, @Equipment, @MaxTime, @ChangeDate, @UserId, 'Editation of room')";
                db.Execute(historySql, new
                {
                    room.Id,
                    room.Name,
                    room.Capacity,
                    room.Equipment,
                    room.MaxTime,
                    ChangeDate = DateTime.Now,
                    UserId = user.Id,
                }, trans);

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        public async Task UpdateRoomAsync(Room room, User user)
        {
            using var db = new SqliteConnection(connectionString);
            await db.OpenAsync();
            using var trans = db.BeginTransaction();

            try
            {
                string sql = @"UPDATE Room SET Name = @Name, Capacity = @Capacity, 
                       Equipment = @Equipment, MaxTime = @MaxTime WHERE Id = @Id";

                await db.ExecuteAsync(sql, room, trans);

                string historySql = @"INSERT INTO RoomHistory (RoomId, Name, Capacity, Equipment, MaxTime, ChangeDate, UserId, LogReason)
                              VALUES (@Id, @Name, @Capacity, @Equipment, @MaxTime, @ChangeDate, @UserId, 'Editation of room')";

                await db.ExecuteAsync(historySql, new
                {
                    room.Id,
                    room.Name,
                    room.Capacity,
                    room.Equipment,
                    room.MaxTime,
                    ChangeDate = DateTime.Now,
                    UserId = user.Id,
                }, trans);

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        public void DeleteRoom(Room room, User user)
        {
            using var db = new SqliteConnection(connectionString);
            db.Open();
            using var trans = db.BeginTransaction();

            try
            {
                var roomId = db.QueryFirstOrDefault<Room>("SELECT * FROM Room WHERE Id = @Id", new { Id = room.Id }, trans);

                if (roomId != null)
                {
                    int id = roomId.Id;
                    db.Execute(@"DELETE FROM ReservationHistory WHERE ReservationId 
                               IN (SELECT Id FROM Reservation WHERE RoomId = @RoomId)", new { RoomId = id }, trans);
                    db.Execute("DELETE FROM Reservation WHERE RoomId = @RoomId", new { RoomId = id }, trans);
                    db.Execute("DELETE FROM RoomHistory WHERE RoomId = @RoomId", new { RoomId = id }, trans);
                    db.Execute("DELETE FROM Room WHERE Id = @Id", new { Id = id }, trans);
                }

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        public async Task DeleteRoomAsync(Room room, User user)
        {
            using var db = new SqliteConnection(connectionString);
            await db.OpenAsync();
            using var trans = db.BeginTransaction();

            try
            {
                var roomId = await db.QueryFirstOrDefaultAsync<Room>("SELECT * FROM Room WHERE Id = @Id", new { Id = room.Id }, trans);

                if (roomId != null)
                {
                    int id = roomId.Id;

                    await db.ExecuteAsync(@"DELETE FROM ReservationHistory WHERE ReservationId 
                                    IN (SELECT Id FROM Reservation WHERE RoomId = @RoomId)", new { RoomId = id }, trans);
                    await db.ExecuteAsync("DELETE FROM Reservation WHERE RoomId = @RoomId", new { RoomId = id }, trans);
                    await db.ExecuteAsync("DELETE FROM RoomHistory WHERE RoomId = @RoomId", new { RoomId = id }, trans);
                    await db.ExecuteAsync("DELETE FROM Room WHERE Id = @Id", new { Id = id }, trans);
                }

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }
    }
}
