using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using project_web.Models;
using project_web.SqlCommands;

namespace project_web.Controllers
{
    public class RoomController : Controller
    {
        private readonly RoomCommands roomCommands;
        private readonly UserCommands userCommands;

        public RoomController(RoomCommands resRoomCommands, UserCommands resUserCommands)
        {
            roomCommands = resRoomCommands;
            userCommands = resUserCommands;
        }

        public IActionResult Index()
        {
            var rooms = roomCommands.GetAllRooms();
            return View(rooms);
        }

        [HttpGet("api/rooms")]
        public IActionResult GetRoomsApi()
        {
            var rooms = roomCommands.GetAllRooms();
            return Ok(rooms);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                TempData["Error"] = "Please log in first";
                return RedirectToAction("Login", "User");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Create(Room room)
        {
            if (ModelState.IsValid)
            {
                int? currentUserId = HttpContext.Session.GetInt32("UserId");
                if (currentUserId != null)
                {
                    var currentUser = userCommands.GetUserById(currentUserId.Value);
                    roomCommands.CreateRoom(room, currentUser);
                } else
                {
                    TempData["Error"] = "Please log in first";
                    return RedirectToAction("Login", "User");
                }

                return RedirectToAction("Index");
            }
            return View(room);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                TempData["Error"] = "Please log in first";
                return RedirectToAction("Login", "User");
            }

            if (HttpContext.Session.GetInt32("IsAdmin") != 1)
            {
                TempData["Error"] = "Access Denied";
                return RedirectToAction("Index");
            }

            var room = roomCommands.GetRoomById(id);
            if (room == null) return NotFound();

            return View(room);
        }

        [HttpPost]
        public IActionResult Edit(Room room)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                TempData["Error"] = "Please log in first";
                return RedirectToAction("Login", "User");
            }

            if (HttpContext.Session.GetInt32("IsAdmin") != 1)
            {
                TempData["Error"] = "Access Denied";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                int? currentUserId = HttpContext.Session.GetInt32("UserId");
                if (currentUserId != null)
                {
                    var currentUser = userCommands.GetUserById(currentUserId.Value);
                    roomCommands.UpdateRoom(room, currentUser);
                }

                return RedirectToAction("Index");
            }
            return View(room);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                TempData["Error"] = "Please log in first";
                return RedirectToAction("Login", "User");
            }

            if (HttpContext.Session.GetInt32("IsAdmin") != 1)
            {
                TempData["Error"] = "Access Denied";
                return RedirectToAction("Index");
            }

            var room = roomCommands.GetRoomById(id);

            if (room != null)
            {
                int? currentUserId = HttpContext.Session.GetInt32("UserId");
                if (currentUserId != null)
                {
                    var currentUser = userCommands.GetUserById(currentUserId.Value);
                    roomCommands.DeleteRoom(room, currentUser);
                }
            }

            return RedirectToAction("Index");
        }
    }
}