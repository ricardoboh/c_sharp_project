using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using project_web.Models;
using project_web.SqlCommands;

namespace project_web.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReservationsApiController : ControllerBase
    {
        private readonly ReservationCommands reservationCommands;
        private readonly ReservationLogic resLogic;

        public ReservationsApiController(ReservationCommands reservationCommands, ReservationLogic resLogic)
        {
            this.reservationCommands = reservationCommands;
            this.resLogic = resLogic;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllReservations()
        {
            var reservations = await reservationCommands.GetAllReservationsAsync();
            return Ok(reservations);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetReservationById(int id)
        {
            var res = await reservationCommands.GetReservationByIdAsync(id);
            if (res == null)
            {
                return NotFound();
            }
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> CreateReservation([FromBody] Reservation res)
        {
            int systemAdminId = 1;

            if (res.User == null || res.User.Id == 0)
            {
                res.User = new User { Id = systemAdminId };
            }

            string error = await resLogic.CreateReservationAsync(res, systemAdminId);
            if (error != null)
            {
                return BadRequest(new { error = error });
            }

            return Ok(
                new { message = "Rezervace byla úspěšně vytvořena." }
                );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReservation(int id, [FromBody] Reservation res)
        {
            int systemAdminId = 1;
            res.Id = id;

            if (res.User == null || res.User.Id == 0)
            {
                var originalRes = await reservationCommands.GetReservationByIdAsync(id);
                if (originalRes != null)
                {
                    res.User = originalRes.User;
                }
                else
                {
                    return NotFound("Reservation was not found");
                }
            }

            string error = await resLogic.UpdateReservationAsync(res, systemAdminId);

            if (error != null)
            {
                return BadRequest(new { error = error });
            }

            return Ok(
                new { message = "Reservation was successfully edited" }
                );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReservation(int id)
        {
            int systemAdminId = 1;

            var reservation = await reservationCommands.GetReservationByIdAsync(id);
            if (reservation == null)
            {
                return NotFound();
            }

            await reservationCommands.DeleteReservationAsync(id, systemAdminId);
            return Ok(
                new { message = "Reservation was deleted" }
                );
        }
    }
}
