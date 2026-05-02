using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using project_web.Models;
using project_web.SqlCommands;

namespace project_web.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RoomsApiController : ControllerBase
    {
        private readonly RoomCommands roomCommands;
        public RoomsApiController(RoomCommands roomCommands)
        {
            this.roomCommands = roomCommands;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRooms()
        {
            var rooms = await roomCommands.GetAllRoomsAsync();
            return Ok(rooms);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoomById(int id)
        {
            var room = await roomCommands.GetRoomByIdAsync(id);
            if (room == null)
            {
                return NotFound();
            }
            return Ok(room);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoom([FromBody] Room room)
        {
            var systemAdmin = new User { Id = 1 };

            await roomCommands.CreateRoomAsync(room, systemAdmin);
            return Ok(
                new { message = "Room was successfully created" }
                );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoom(int id, [FromBody] Room room)
        {
            room.Id = id;
            var systemAdmin = new User { Id = 1 };

            await roomCommands.UpdateRoomAsync(room, systemAdmin);
            return Ok(
                new { message = "Room was successfully edited" }
                );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            var roomToDel = await roomCommands.GetRoomByIdAsync(id);
            if (roomToDel == null)
            {
                return NotFound();
            }

            var systemAdmin = new User { Id = 1 };
            await roomCommands.DeleteRoomAsync(roomToDel, systemAdmin);

            return Ok(new { message = "Room was successfully deleted" });
        }
    }
}
