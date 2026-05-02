using Microsoft.Data.Sqlite;
using project_web.Models;
using System.Data;
using System.Collections.Generic;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace project_web.SqlCommands
{
    public class ReservationCommands
    {
        private readonly string connectionString;
        public ReservationCommands(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IEnumerable<Reservation> GetAllReservations()
        {
            using var db = new SqliteConnection(connectionString);
            string sql = @"SELECT r.*, rm.*, u.* FROM Reservation r 
                           JOIN Room rm ON r.RoomId = rm.Id 
                           JOIN User u ON r.UserId = u.Id";

            return db.Query<Reservation, Room, User, Reservation>(sql, (res, room, user) => {
                res.Room = room;
                res.User = user;
                return res;
            });
        }

        public async Task<IEnumerable<Reservation>> GetAllReservationsAsync()
        {
            using var db = new SqliteConnection(connectionString);
            string sql = @"SELECT r.*, rm.*, u.* FROM Reservation r 
                   JOIN Room rm ON r.RoomId = rm.Id 
                   JOIN User u ON r.UserId = u.Id";

            return await db.QueryAsync<Reservation, Room, User, Reservation>(sql, (res, room, user) => {
                res.Room = room;
                res.User = user;
                return res;
            });
        }

        public Reservation GetReservationById(int id)
        {
            using var db = new SqliteConnection(connectionString);
            string sql = @"SELECT r.*, rm.*, u.* FROM Reservation r 
                           JOIN Room rm ON r.RoomId = rm.Id 
                           JOIN User u ON r.UserId = u.Id
                           WHERE r.Id = @Id";

            return db.Query<Reservation, Room, User, Reservation>(sql, (res, room, user) => {
                res.Room = room;
                res.User = user;
                return res;
            }, new { Id = id }).FirstOrDefault();
        }

        public async Task<Reservation> GetReservationByIdAsync(int id)
        {
            using var db = new SqliteConnection(connectionString);
            string sql = @"SELECT r.*, rm.*, u.* FROM Reservation r 
                   JOIN Room rm ON r.RoomId = rm.Id 
                   JOIN User u ON r.UserId = u.Id
                   WHERE r.Id = @Id";

            var result = await db.QueryAsync<Reservation, Room, User, Reservation>(sql, (res, room, user) => {
                res.Room = room;
                res.User = user;
                return res;
            }, new { Id = id });

            return result.FirstOrDefault();
        }

        public bool IsRoomAvailable(int roomId, DateTime fromTime, DateTime toTime, int currentReservation)
        {
            var allReservations = GetAllReservations().Where(r => r.Room.Id == roomId && r.State == ReservationState.Active && r.Id != currentReservation);

            foreach (var focusedReservation in allReservations)
            {
                bool StartCollision = fromTime >= focusedReservation.TimeFrom && fromTime < focusedReservation.TimeTo;
                bool EndColision = toTime > focusedReservation.TimeFrom && toTime <= focusedReservation.TimeTo;
                bool SameColision = fromTime <= focusedReservation.TimeFrom && toTime >= focusedReservation.TimeTo;

                if (StartCollision || EndColision || SameColision)
                {
                    return false;
                }
            }
            return true;
        }

        public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime fromTime, DateTime toTime, int currentReservation)
        {
            var allReservations = (await GetAllReservationsAsync())
                .Where(r => r.Room.Id == roomId && r.State == ReservationState.Active && r.Id != currentReservation);

            foreach (var focusedReservation in allReservations)
            {
                bool StartCollision = fromTime >= focusedReservation.TimeFrom && fromTime < focusedReservation.TimeTo;
                bool EndColision = toTime > focusedReservation.TimeFrom && toTime <= focusedReservation.TimeTo;
                bool SameColision = fromTime <= focusedReservation.TimeFrom && toTime >= focusedReservation.TimeTo;

                if (StartCollision || EndColision || SameColision)
                {
                    return false;
                }
            }
            return true;
        }

        public void CreateReservation(Reservation res, int changerId)
        {
            using var db = new SqliteConnection(connectionString);
            db.Open();
            using var trans = db.BeginTransaction();

            try
            {
                string sql = @"INSERT INTO Reservation (TimeFrom, TimeTo, Reason, PeopleNum, State, UserId, RoomId) 
                               VALUES (@TimeFrom, @TimeTo, @Reason, @PeopleNum, @State, @UserId, @RoomId)
                               RETURNING Id";

                int newId = db.QuerySingle<int>(sql, new
                {
                    res.TimeFrom,
                    res.TimeTo,
                    res.Reason,
                    res.PeopleNum,
                    State = (int)res.State,
                    UserId = res.User.Id,
                    RoomId = res.Room.Id
                }, trans);

                string historySql = @"INSERT INTO ReservationHistory (ReservationId, ChangeDate, TimeFrom, TimeTo, Reason, PeopleNum, State, UserId, LogReason)
                                      VALUES (@ResId, @Now, @TimeFrom, @TimeTo, @Reason, @PeopleNum, @State, @ChangerId, 'Creation of new Reservation')";

                db.Execute(historySql, new
                {
                    ResId = newId,
                    Now = DateTime.Now,
                    res.TimeFrom,
                    res.TimeTo,
                    res.Reason,
                    res.PeopleNum,
                    State = (int)res.State,
                    ChangerId = changerId
                }, trans);

                trans.Commit();
            }
            catch 
            { 
                trans.Rollback(); 
                throw; 
            }
        }

        public async Task CreateReservationAsync(Reservation res, int changerId)
        {
            using var db = new SqliteConnection(connectionString);
            await db.OpenAsync();
            using var trans = db.BeginTransaction();

            try
            {
                string sql = @"INSERT INTO Reservation (TimeFrom, TimeTo, Reason, PeopleNum, State, UserId, RoomId) 
                       VALUES (@TimeFrom, @TimeTo, @Reason, @PeopleNum, @State, @UserId, @RoomId)
                       RETURNING Id";

                int newId = await db.QuerySingleAsync<int>(sql, new
                {
                    res.TimeFrom,
                    res.TimeTo,
                    res.Reason,
                    res.PeopleNum,
                    State = (int)res.State,
                    UserId = res.User.Id,
                    RoomId = res.Room.Id
                }, trans);

                string historySql = @"INSERT INTO ReservationHistory (ReservationId, ChangeDate, TimeFrom, TimeTo, Reason, PeopleNum, State, UserId, LogReason)
                              VALUES (@ResId, @Now, @TimeFrom, @TimeTo, @Reason, @PeopleNum, @State, @ChangerId, 'Creation of new Reservation')";

                await db.ExecuteAsync(historySql, new
                {
                    ResId = newId,
                    Now = DateTime.Now,
                    res.TimeFrom,
                    res.TimeTo,
                    res.Reason,
                    res.PeopleNum,
                    State = (int)res.State,
                    ChangerId = changerId
                }, trans);

                trans.Commit();
            }
            catch 
            { 
                trans.Rollback(); 
                throw; 
            }
        }

        public void UpdateReservation(Reservation res, int changerId)
        {
            using var db = new SqliteConnection(connectionString);
            db.Open();
            using var trans = db.BeginTransaction();

            try
            {
                string updateSql = @"UPDATE Reservation 
                             SET TimeFrom = @TimeFrom, 
                                 TimeTo = @TimeTo, 
                                 Reason = @Reason, 
                                 PeopleNum = @PeopleNum, 
                                 State = @State, 
                                 RoomId = @RoomId 
                             WHERE Id = @Id";

                db.Execute(updateSql, new
                {
                    res.TimeFrom,
                    res.TimeTo,
                    res.Reason,
                    res.PeopleNum,
                    State = (int)res.State,
                    RoomId = res.Room.Id,
                    res.Id
                }, trans);

                string historySql = @"INSERT INTO ReservationHistory 
            (ReservationId, ChangeDate, LogReason, TimeFrom, TimeTo, Reason, PeopleNum, State, UserId)
            VALUES 
            (@Id, @Now, 'Editation of reservation', @TimeFrom, @TimeTo, @Reason, @PeopleNum, @State, @ChangerId)";

                db.Execute(historySql, new
                {
                    res.Id,
                    Now = DateTime.Now,
                    res.TimeFrom,
                    res.TimeTo,
                    res.Reason,
                    res.PeopleNum,
                    State = (int)res.State,
                    ChangerId = changerId
                }, trans);

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        public async Task UpdateReservationAsync(Reservation res, int changerId)
        {
            using var db = new SqliteConnection(connectionString);
            await db.OpenAsync();
            using var trans = db.BeginTransaction();

            try
            {
                string updateSql = @"UPDATE Reservation 
                     SET TimeFrom = @TimeFrom, 
                         TimeTo = @TimeTo, 
                         Reason = @Reason, 
                         PeopleNum = @PeopleNum, 
                         State = @State, 
                         RoomId = @RoomId 
                     WHERE Id = @Id";

                await db.ExecuteAsync(updateSql, new
                {
                    res.TimeFrom,
                    res.TimeTo,
                    res.Reason,
                    res.PeopleNum,
                    State = (int)res.State,
                    RoomId = res.Room.Id,
                    res.Id
                }, trans);

                string historySql = @"INSERT INTO ReservationHistory (ReservationId, ChangeDate, LogReason, TimeFrom, TimeTo, Reason, PeopleNum, State, UserId)
                                    VALUES (@Id, @Now, 'Editation of reservation', @TimeFrom, @TimeTo, @Reason, @PeopleNum, @State, @ChangerId)";

                await db.ExecuteAsync(historySql, new
                {
                    res.Id,
                    Now = DateTime.Now,
                    res.TimeFrom,
                    res.TimeTo,
                    res.Reason,
                    res.PeopleNum,
                    State = (int)res.State,
                    ChangerId = changerId
                }, trans);

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        public void DeleteReservation(int id, int changerId)
        {
            using var db = new SqliteConnection(connectionString);
            db.Open();
            using var trans = db.BeginTransaction();

            try
            {
                var res = GetReservationById(id);

                if (res != null)
                {
                    string historySql = @"INSERT INTO ReservationHistory 
                (ReservationId, ChangeDate, TimeFrom, TimeTo, Reason, PeopleNum, State, UserId, LogReason)
                VALUES 
                (@Id, @Now, @TimeFrom, @TimeTo, @Reason, @PeopleNum, @State, @ChangerId, 'Deletion of reservation')";

                    db.Execute(historySql, new
                    {
                        res.Id,
                        Now = DateTime.Now,
                        res.TimeFrom,
                        res.TimeTo,
                        res.Reason,
                        res.PeopleNum,
                        State = (int)ReservationState.Canceled,
                        ChangerId = changerId
                    }, trans);

					db.Execute("UPDATE Reservation SET State = @NewState WHERE Id = @Id",
				        new { 
                            NewState = (int)ReservationState.Canceled, Id = id 
                        }, trans);
				}

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        public async Task DeleteReservationAsync(int id, int changerId)
        {
            using var db = new SqliteConnection(connectionString);
            await db.OpenAsync();
            using var trans = db.BeginTransaction();

            try
            {
                var res = await GetReservationByIdAsync(id);

                if (res != null)
                {
                    string historySql = @"INSERT INTO ReservationHistory (ReservationId, ChangeDate, TimeFrom, TimeTo, Reason, PeopleNum, State, UserId, LogReason)
                                        VALUES (@Id, @Now, @TimeFrom, @TimeTo, @Reason, @PeopleNum, @State, @ChangerId, 'Deletion of reservation')";

                    await db.ExecuteAsync(historySql, new
                    {
                        res.Id,
                        Now = DateTime.Now,
                        res.TimeFrom,
                        res.TimeTo,
                        res.Reason,
                        res.PeopleNum,
                        State = (int)ReservationState.Canceled,
                        ChangerId = changerId
                    }, trans);

                    await db.ExecuteAsync("UPDATE Reservation SET State = @NewState WHERE Id = @Id",
                        new {
                            NewState = (int)ReservationState.Canceled,
                            Id = id
                        }, trans);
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