using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using project_web.Models;
using project_web.SqlCommands;

namespace project_web.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersApiController : ControllerBase
    {
        private readonly UserCommands userCommands;
        public UsersApiController(UserCommands userCommandsParams)
        {
            userCommands = userCommandsParams;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await userCommands.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await userCommands.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] User user)
        {
            try
            {
                await userCommands.CreateUserAsync(user);
                return Ok(new { message = "User was created successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(
                    new { error = ex.Message }
                    );
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] User user)
        {
            user.Id = id;

            if (string.IsNullOrWhiteSpace(user.Password))
            {
                var originalUser = await userCommands.GetUserByIdAsync(user.Id);
                if (originalUser != null)
                {
                    user.Password = originalUser.Password;
                }
            }

            await userCommands.UpdateUserAsync(user);
            return Ok(
                new { message = "User was edited successfully"}
                );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var systemAdmin = new User { Id = 1 };

            await userCommands.DeleteUserAsync(id, systemAdmin);
            return Ok(
                new { message = "Uživatel byl smazán." }
                );
        }
    }
}
