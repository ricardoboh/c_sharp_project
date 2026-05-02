using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using project_web.Models;
using project_web.SqlCommands;
using System.Diagnostics;

namespace project_web.Controllers
{
    public class ReservationController : Controller
    {
        private readonly ReservationCommands reservationCommands;
        private readonly ReservationLogic resLogic;
        private readonly RoomCommands roomCommands;
        private readonly UserCommands userCommands;

        public ReservationController(RoomCommands roomCommandsparam, ReservationLogic resLogicparam, ReservationCommands paramReservationCommands, UserCommands paramUserCommands)
        {
            reservationCommands = paramReservationCommands;
            userCommands = paramUserCommands;
            resLogic = resLogicparam;
            roomCommands = roomCommandsparam;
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
                return RedirectToAction("Profile", "User");
            }

            var reservations = reservationCommands.GetAllReservations();
            return View(reservations);
        }

        [HttpGet]
        public IActionResult UserReservations()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if ( userId == null)
            {
                TempData["Error"] = "Please log in first";
                return RedirectToAction("Login", "User");
            }

            var reservations = reservationCommands.GetAllReservations().Where(x => x.User.Id == userId);
            return View(reservations);
        }

        [HttpGet]
        public IActionResult Create(int? roomId)
        {
            if(HttpContext.Session.GetInt32("UserId") == null)
            {
                TempData["Error"] = "Please log in first";
                return RedirectToAction("Login", "User");
            }

            ViewBag.Rooms = roomCommands.GetAllRooms();
            Reservation newRes = new Reservation();

            if(roomId != null)
            {
                newRes.Room = new Room
                {
                    Id = roomId.Value
                };
            }

            return View(newRes);
        }

        [HttpPost]
        public IActionResult Create(Reservation res)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["Error"] = "Please log in first";
                return RedirectToAction("Login", "User");
            }

            if (ModelState.IsValid)
            {
                res.User = new User 
                { 
                    Id = userId.Value
                };
                res.Id = -1;
                string error = resLogic.CreateReservation(res, userId.Value);

                if (error != null)
                {
                    TempData["Error"] = error;
                    ViewBag.Rooms = roomCommands.GetAllRooms();
                    return View(res);
                }
                else
                {
                    TempData["Reservation succesfully saved"] = "Your reservation is saved in our system";
                    return RedirectToAction("UserReservations");
                }

            } else
            {
                TempData["Error"] = "Form is filled invalid";
                ViewBag.Rooms = roomCommands.GetAllRooms();
                return View(res);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["Error"] = "Please Log in first";
                return RedirectToAction("Login", "User");
            }

            var res = reservationCommands.GetReservationById(id);

            if (res == null)
            {
                TempData["Error"] = "This reservation was not found";
                return RedirectToAction("UserReservations");
            }

            if (userId != res.User.Id && HttpContext.Session.GetInt32("IsAdmin") != 1)
            {
                TempData["Error"] = "The reservation could be edited only by whom created it!";
                return RedirectToAction("UserReservations");
            }

            ViewBag.Rooms = roomCommands.GetAllRooms();
            return View(res);
        }

        [HttpPost]
        public IActionResult Edit(Reservation res)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["Error"] = "Please Log in first";
                return RedirectToAction("Login", "User"); 
            }

            if (userId != res.User.Id && HttpContext.Session.GetInt32("IsAdmin") != 1)
            {
                TempData["Error"] = "The reservation could be edited only by whom created it!";
                return RedirectToAction("UserReservations");
            }

            if (ModelState.IsValid)
            {
                string error = resLogic.UpdateReservation(res, userId.Value);

                if (error != null)
                {
                    TempData["Error"] = error;
                    ViewBag.Rooms = roomCommands.GetAllRooms();
                    return View(res);
                }
                else
                {
                    TempData["Success"] = "Your reservation is saved in our system";
                    return RedirectToAction("UserReservations");
                }
            } else
            {
                TempData["Error"] = "Form is filled invalid";
                ViewBag.Rooms = roomCommands.GetAllRooms();
                return View(res);
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["Error"] = "Please log in first";
                return RedirectToAction("Login", "User");
            }

            var reservation = reservationCommands.GetReservationById(id);
            if (reservation == null)
            {
                TempData["Error"] = "No such reservation was found";
                return RedirectToAction("UserReservations");
            }
            if (userId != reservation.User.Id && HttpContext.Session.GetInt32("IsAdmin") != 1)
            {
                TempData["Error"] = "You are allowed to delete only your own reservations!";
                return RedirectToAction("UserReservations");
            }

            reservationCommands.DeleteReservation(id, userId.Value);
            return RedirectToAction("UserReservations");
        }
    }
}
