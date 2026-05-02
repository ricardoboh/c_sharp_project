using Dapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.Sqlite;
using project_web.Models;
using System.Reflection;
using System.Security.Cryptography.Xml;
using System.Xml;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

namespace project_web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            builder.Services.AddScoped<project_web.SqlCommands.RoomCommands>();
            builder.Services.AddScoped<project_web.SqlCommands.UserCommands>();
            builder.Services.AddScoped<project_web.SqlCommands.ReservationCommands>();
            builder.Services.AddScoped<project_web.ReservationLogic>();
            builder.Services.AddScoped<project_web.SqlCommands.HistoryCommands>();

            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var secretKey = "SecretAPIKey123SecretAPIKey123SecretAPIKey123SecretAPIKey123";

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = false,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
                };
            });

            builder.Services.AddSwaggerGen(x =>
            {
                x.SwaggerDoc("version", new OpenApiInfo { Title = "Reservation API", Version = "version" });
                x.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "Insert the security key: Bearer {token}",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                x.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] { }
                    }
                });
            });



            var app = builder.Build();


            using (var connection = new SqliteConnection(builder.Configuration.GetConnectionString("DefaultConnection")))
            {
                connection.Open();
                string createTablesSql = @"
                    CREATE TABLE IF NOT EXISTS Room (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Capacity INTEGER NOT NULL,
                        Equipment TEXT,
                        MaxTime INTEGER NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS User (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Surname TEXT NOT NULL,
                        Email TEXT NOT NULL UNIQUE,
                        Password TEXT NOT NULL,
                        IsAdmin INTEGER NOT NULL DEFAULT 0
                    );

                    CREATE TABLE IF NOT EXISTS Reservation (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        TimeFrom TEXT NOT NULL,
                        TimeTo TEXT NOT NULL,
                        Reason TEXT,
                        PeopleNum INTEGER NOT NULL,
                        State INTEGER NOT NULL,
                        UserId INTEGER NOT NULL,
                        RoomId INTEGER NOT NULL,
                        FOREIGN KEY(UserId) REFERENCES User(Id),
                        FOREIGN KEY(RoomId) REFERENCES Room(Id)
                    );

                    CREATE TABLE IF NOT EXISTS ReservationHistory (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        ReservationId INTEGER NOT NULL,
                        ChangeDate TEXT NOT NULL,
                        LogReason TEXT NOT NULL,
                        TimeFrom TEXT NOT NULL,
                        TimeTo TEXT NOT NULL,
                        Reason TEXT,
                        PeopleNum INTEGER NOT NULL,
                        State INTEGER NOT NULL,
                        UserId INTEGER NOT NULL,
                        FOREIGN KEY(ReservationId) REFERENCES Reservation(Id),
                        FOREIGN KEY(UserId) REFERENCES User(Id)
                    );

                    CREATE TABLE IF NOT EXISTS RoomHistory (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        RoomId INTEGER NOT NULL,
                        Name TEXT NOT NULL,
                        Capacity INTEGER NOT NULL,
                        Equipment TEXT,
                        MaxTime INTEGER NOT NULL,
                        ChangeDate TEXT NOT NULL,
                        UserId INTEGER NOT NULL,
                        LogReason TEXT NOT NULL,
                        FOREIGN KEY(RoomId) REFERENCES Room(Id),
                        FOREIGN KEY(UserId) REFERENCES User(Id)
                    );


                    CREATE TABLE IF NOT EXISTS UserHistory(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserId INTEGER NOT NULL,
                        Name TEXT NOT NULL,
                        Surname TEXT NOT NULL,
                        Email TEXT NOT NULL,
                        Password TEXT NOT NULL,
                        ChangeDate TEXT NOT NULL,
                        ChangerId INTEGER,
                        LogReason TEXT NOT NULL,
                        FOREIGN KEY(UserId) REFERENCES User(Id),
                        FOREIGN KEY(ChangerId) REFERENCES User(Id)
                    );
                    ";

                connection.Execute(createTablesSql);

                string firstUserSql = @"
                    INSERT INTO User (Name, Surname, Email, Password, IsAdmin) 
                    SELECT @Name, @Surname, @Email, @Password, @IsAdmin
                    WHERE NOT EXISTS (SELECT 1 FROM User WHERE Email = @Email)";
                connection.Execute(firstUserSql, new
                {
                    Name = "Admin",
                    Surname = "Admin",
                    Email = "admin@gmail.com",
                    Password = "Password123*",
                    IsAdmin = 1
                });
            }

                // Configure the HTTP request pipeline.
                if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();

            app.UseSwagger();
            app.UseSwaggerUI(x => x.SwaggerEndpoint("/swagger/version/swagger.json", "Reservation API version"));
            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
