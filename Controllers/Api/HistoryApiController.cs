using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using project_web.SqlCommands;

namespace project_web.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class HistoryApiController : ControllerBase
    {
        private readonly HistoryCommands historyCommands;

        public HistoryApiController(HistoryCommands historyCommands)
        {
            this.historyCommands = historyCommands;
        }

        [HttpGet]
        public async Task<IActionResult> GetGlobalHistory()
        {
            var history = await historyCommands.GetGlobalHistoryAsync();
            return Ok(history);
        }
    }
}
