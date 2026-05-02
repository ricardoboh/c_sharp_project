using Microsoft.AspNetCore.Mvc;
using project_web.Models;
using project_web.SqlCommands;

namespace project_web.Controllers
{
    public class UserController : Controller
    {
        private readonly UserCommands userCommands;

        public UserController(UserCommands userCommandsParams)
        {
            userCommands = userCommandsParams;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                try
                {
					userCommands.CreateUser(user);
                    TempData["Success"] = "The User has been successfully created";
                    return RedirectToAction("Login");
				}
                catch (InvalidOperationException ex)
                {
                    TempData["Error"] = ex.Message;
                    return View(user);
                }
            }
            return View(user);
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = userCommands.GetUserByEmail(email);

            if (user != null && user.Password == password)
            {
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserName", user.Name);
                HttpContext.Session.SetInt32("IsAdmin", user.IsAdmin ? 1 : 0);

                return RedirectToAction("Profile");
            }

            ViewBag.Error = "Invalid email or password";
            return View();
        }

        public IActionResult Logout()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                TempData["Error"] = "Please log in first";
                return RedirectToAction("Login", "User");
            }

            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
        public IActionResult Profile()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            var user = userCommands.GetUserById(userId.Value);
            return View(user);
        }

        [HttpGet]
        public IActionResult GetProfileData()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return Unauthorized();
            }

            var user = userCommands.GetUserById(userId.Value);
            return Json(new { name = user.Name, surname = user.Surname, email = user.Email });
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                TempData["Error"] = "Please log in first";
                return RedirectToAction("Login", "User");
            }

            if (HttpContext.Session.GetInt32("IsAdmin") != 1)
            {
                TempData["Error"] = "Access Denied";
                return RedirectToAction("Profile");
            }

            var users = userCommands.GetAllUsers();
            return View(users);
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
                return RedirectToAction("Profile");
            }

            var user = userCommands.GetUserById(id);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        public IActionResult Edit(User user)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                TempData["Error"] = "Please log in first";
                return RedirectToAction("Login", "User");
            }

            if (HttpContext.Session.GetInt32("IsAdmin") != 1)
            {
                TempData["Error"] = "Access Denied";
                return RedirectToAction("Profile");
            }

            if (string.IsNullOrWhiteSpace(user.Password))
            {
                ModelState.Remove("Password");
                var originalUser = userCommands.GetUserById(user.Id);

                if (originalUser != null)
                {
                    user.Password = originalUser.Password;
                }
            }

            if (ModelState.IsValid)
            {
                userCommands.UpdateUser(user);
                TempData["Success"] = "User was edited successfully";
                return RedirectToAction("Index");
            }
            return View(user);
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
                return RedirectToAction("Profile");
            }

            int? currentUserId = HttpContext.Session.GetInt32("UserId");
            if (currentUserId != null)
            {
                var currentUser = userCommands.GetUserById(currentUserId.Value);

                if (currentUser != null)
                {
                    userCommands.DeleteUser(id, currentUser);
                }
            }
            return RedirectToAction("Index");
        }
    }
}