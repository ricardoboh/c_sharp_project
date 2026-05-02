using Microsoft.Data.Sqlite;
using project_web.Models;
using System.Data;
using System.Collections.Generic;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace project_web.SqlCommands
{
    public class UserCommands
    {
        private readonly string connectionString;

        public UserCommands(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IEnumerable<User> GetAllUsers()
        {
            using var db = new SqliteConnection(connectionString);
            return db.Query<User>("SELECT * FROM User");
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            using var db = new SqliteConnection(connectionString);
            return await db.QueryAsync<User>("SELECT * FROM User");
        }

        public User GetUserByEmail(string email)
        {
            using var db = new SqliteConnection(connectionString);
            string sql = "SELECT * FROM User WHERE Email = @Email";

            return db.QueryFirstOrDefault<User>(sql, new { Email = email });
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            using var db = new SqliteConnection(connectionString);
            string sql = "SELECT * FROM User WHERE Email = @Email";
            return await db.QueryFirstOrDefaultAsync<User>(sql, new { Email = email });
        }

        public User GetUserById(int id)
        {
            using var db = new SqliteConnection(connectionString);
            return db.QueryFirstOrDefault<User>("SELECT * FROM User WHERE Id = @Id", new { Id = id });
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            using var db = new SqliteConnection(connectionString);
            string sql = "SELECT * FROM User WHERE Id = @Id";
            return await db.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
        }

        public void CreateUser(User user)
        {
            using var db = new SqliteConnection(connectionString);
            db.Open();
            using var trans = db.BeginTransaction();

            try
            {
				string checkSql = "SELECT COUNT(1) FROM User WHERE Email = @Email";
				int emailCount = db.ExecuteScalar<int>(checkSql, new { user.Email }, trans);

				if (emailCount > 0)
				{
					throw new InvalidOperationException("User with this email already exists.");
				}

				string userSql = @"INSERT INTO User (Name, Surname, Password, Email) 
                                   VALUES (@Name, @Surname, @Password, @Email)
                                   RETURNING Id;";
                int newUserId = db.QuerySingle<int>(userSql, user, trans);

                string historySql = @"INSERT INTO UserHistory (UserId, Name, Surname, Password, Email, ChangeDate, ChangerId, LogReason)
                                      VALUES (@UserId, @Name, @Surname, @Password, @Email, @ChangeDate, @ChangerId, 'New User has ben created')";

                db.Execute(historySql, new
                {
                    UserId = newUserId,
                    user.Name,
                    user.Surname,
                    user.Password,
                    user.Email,
                    ChangeDate = DateTime.Now,
                    ChangerId = newUserId
                }, trans);

                trans.Commit();
            }
            catch 
            { 
                trans.Rollback(); 
                throw; 
            }
        }

        public async Task CreateUserAsync(User user)
        {
            using var db = new SqliteConnection(connectionString);
            await db.OpenAsync();
            using var trans = db.BeginTransaction();

            try
            {
                string checkSql = "SELECT COUNT(1) FROM User WHERE Email = @Email";
                int emailCount = await db.ExecuteScalarAsync<int>(checkSql, new { user.Email }, trans);

                if (emailCount > 0)
                {
                    throw new InvalidOperationException("User with this email already exists.");
                }

                string userSql = @"INSERT INTO User (Name, Surname, Password, Email) 
                           VALUES (@Name, @Surname, @Password, @Email)
                           RETURNING Id;";

                int newUserId = await db.QuerySingleAsync<int>(userSql, user, trans);

                string historySql = @"INSERT INTO UserHistory (UserId, Name, Surname, Password, Email, ChangeDate, ChangerId, LogReason)
                              VALUES (@UserId, @Name, @Surname, @Password, @Email, @ChangeDate, @ChangerId, 'New User has ben created')";

                await db.ExecuteAsync(historySql, new
                {
                    UserId = newUserId,
                    user.Name,
                    user.Surname,
                    user.Password,
                    user.Email,
                    ChangeDate = DateTime.Now,
                    ChangerId = newUserId
                }, trans);

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        public void UpdateUser(User user)
        {
            using var db = new SqliteConnection(connectionString);
            db.Open();
            using var trans = db.BeginTransaction();

            try
            {
                string updateSql = @"UPDATE User SET Name=@Name, Surname=@Surname, Password=@Password, Email=@Email WHERE Id=@Id";
                db.Execute(updateSql, user, trans);

                string historySql = @"INSERT INTO UserHistory (UserId, Name, Surname, Password, Email, ChangeDate, ChangerId, LogReason)
                                      VALUES (@Id, @Name, @Surname, @Password, @Email, @ChangeDate, @ChangerId, 'Editation of customer')";
                db.Execute(historySql, new
                {
                    user.Id,
                    user.Name,
                    user.Surname,
                    user.Password,
                    user.Email,
                    ChangeDate = DateTime.Now,
                    ChangerId = user.Id
                }, trans);

                trans.Commit();
            }
            catch 
            { 
                trans.Rollback(); 
                throw; 
            }
        }

        public async Task UpdateUserAsync(User user)
        {
            using var db = new SqliteConnection(connectionString);
            await db.OpenAsync();
            using var trans = db.BeginTransaction();

            try
            {
                string updateSql = @"UPDATE User SET Name=@Name, Surname=@Surname, Password=@Password, Email=@Email WHERE Id=@Id";
                await db.ExecuteAsync(updateSql, user, trans);

                string historySql = @"INSERT INTO UserHistory (UserId, Name, Surname, Password, Email, ChangeDate, ChangerId, LogReason)
                              VALUES (@Id, @Name, @Surname, @Password, @Email, @ChangeDate, @ChangerId, 'Editation of customer')";
                await db.ExecuteAsync(historySql, new
                {
                    user.Id,
                    user.Name,
                    user.Surname,
                    user.Password,
                    user.Email,
                    ChangeDate = DateTime.Now,
                    ChangerId = user.Id
                }, trans);

                trans.Commit();
            }
            catch 
            { 
                trans.Rollback(); 
                throw; 
            }
        }

        public void DeleteUser(int id, User adminUser)
		{
			using var db = new SqliteConnection(connectionString);
			db.Open();
			using var trans = db.BeginTransaction();

			try
			{
				var userToDel = db.QueryFirstOrDefault<User>("SELECT * FROM User WHERE Id = @Id", new { Id = id }, trans);

				if (userToDel != null)
				{
					db.Execute(@"DELETE FROM ReservationHistory WHERE ReservationId 
                                IN (SELECT Id FROM Reservation WHERE UserId = @Id)", new { Id = id }, trans);
					db.Execute("DELETE FROM Reservation WHERE UserId = @Id", new { Id = id }, trans);
					db.Execute("UPDATE RoomHistory SET UserId = NULL WHERE UserId = @Id", new { Id = id }, trans);
					db.Execute("UPDATE UserHistory SET ChangerId = NULL WHERE ChangerId = @Id", new { Id = id }, trans);
					db.Execute("DELETE FROM UserHistory WHERE UserId = @Id", new { Id = id }, trans);
					db.Execute("DELETE FROM User WHERE Id = @Id", new { Id = id }, trans);
				}

				trans.Commit();
			}
			catch
			{
				trans.Rollback();
				throw;
			}
		}

        public async Task DeleteUserAsync(int id, User adminUser)
        {
            using var db = new SqliteConnection(connectionString);
            await db.OpenAsync();
            using var trans = db.BeginTransaction();

            try
            {
                var userToDel = await db.QueryFirstOrDefaultAsync<User>("SELECT * FROM User WHERE Id = @Id", new { Id = id }, trans);

                if (userToDel != null)
                {
                    await db.ExecuteAsync(@"DELETE FROM ReservationHistory WHERE ReservationId 
                        IN (SELECT Id FROM Reservation WHERE UserId = @Id)", new { Id = id }, trans);
                    await db.ExecuteAsync("DELETE FROM Reservation WHERE UserId = @Id", new { Id = id }, trans);
                    await db.ExecuteAsync("UPDATE RoomHistory SET UserId = NULL WHERE UserId = @Id", new { Id = id }, trans);
                    await db.ExecuteAsync("UPDATE UserHistory SET ChangerId = NULL WHERE ChangerId = @Id", new { Id = id }, trans);
                    await db.ExecuteAsync("DELETE FROM UserHistory WHERE UserId = @Id", new { Id = id }, trans);
                    await db.ExecuteAsync("DELETE FROM User WHERE Id = @Id", new { Id = id }, trans);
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