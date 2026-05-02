using project_web.Models;
using project_web.SqlCommands;

namespace project_web
{
    public class ReservationLogic
    {
        private readonly ReservationCommands resCommands;
        private readonly RoomCommands roomCommands;

        public ReservationLogic(ReservationCommands resCommandsparam, RoomCommands roomCommandsparam)
        {
            resCommands = resCommandsparam;
            roomCommands = roomCommandsparam;
        }

        public string CreateReservation(Reservation res, int changerId)
        {
            if (res.TimeTo <= res.TimeFrom)
            {
                return "Time of ending is same or before the time of beggining";
            }
            if (res.TimeFrom < DateTime.Now)
            {
                return "You cannot create the reservation in the past";
            }

            var room = roomCommands.GetRoomById(res.Room.Id);

            if (room == null)
            {
                return "Chosen room does not exist";
            }
            if (res.PeopleNum > room.Capacity)
            {
                return $"Capacity is overexceded. The room has ({room.Capacity} of people).";
            }
            
            double durationMinutes = (res.TimeTo - res.TimeFrom).TotalMinutes;
            if (durationMinutes > room.MaxTime)
            {
                return $"Max time is overexceded. The room has ({room.MaxTime} minutes).";
            }

            if (!resCommands.IsRoomAvailable(res.Room.Id, res.TimeFrom, res.TimeTo, res.Id))
            {
                return "The room is already booked";
            }

            res.State = ReservationState.Active;
            resCommands.CreateReservation(res, changerId);

            return null;
        }

        public async Task<string> CreateReservationAsync(Reservation res, int changerId)
        {
            if (res.TimeTo <= res.TimeFrom)
            {
                return "Time of ending is same or before the time of beggining";
            }
            if (res.TimeFrom < DateTime.Now)
            {
                return "You cannot create the reservation in the past";
            }
            
            var room = await roomCommands.GetRoomByIdAsync(res.Room.Id);
            if (room == null)
            {
                return "Chosen room does not exist";
            }
            if (res.PeopleNum > room.Capacity)
            {
                return $"Capacity is overexceded. The room has ({room.Capacity} of people).";
            }
            if ((res.TimeTo - res.TimeFrom).TotalMinutes > room.MaxTime)
            {
                return $"Max time is overexceded. The room has ({room.MaxTime} minutes).";
            }
            if (!await resCommands.IsRoomAvailableAsync(res.Room.Id, res.TimeFrom, res.TimeTo, res.Id))
            {
                return "The room is already booked";
            }

            res.State = ReservationState.Active;
            await resCommands.CreateReservationAsync(res, changerId);
            return null;
        }

        public string UpdateReservation(Reservation res, int changerId)
        {
            if (res.TimeTo <= res.TimeFrom)
            {
                return "Time of ending is same or before the time of beggining";
            }
            if (res.TimeFrom < DateTime.Now)
            {
                return "You cannot edit the room what already has been done";
            }

            var room = roomCommands.GetRoomById(res.Room.Id);
            if (room == null)
            {
                return "Chosen room does not exist";
            }
            if (res.PeopleNum > room.Capacity)
            {
                return $"Capacity is overexceded. The room has ({room.Capacity} of people).";
            }

            double durationMinutes = (res.TimeTo - res.TimeFrom).TotalMinutes;
            if (durationMinutes > room.MaxTime)
            {
                return $"Max time is overexceded. The room has ({room.MaxTime} minutes).";
            }
            if (!resCommands.IsRoomAvailable(res.Room.Id, res.TimeFrom, res.TimeTo, res.Id))
            {
                return "The room is already booked";
            }

            res.State = ReservationState.Active;
            resCommands.UpdateReservation(res, changerId);

            return null;
        }

        public async Task<string> UpdateReservationAsync(Reservation res, int changerId)
        {
            if (res.TimeTo <= res.TimeFrom)
            {
                return "Time of ending is same or before the time of beggining";
            }
            if (res.TimeFrom < DateTime.Now)
            {
                return "You cannot edit the room what already has been done";
            }

            var room = await roomCommands.GetRoomByIdAsync(res.Room.Id);
            if (room == null)
            {
                return "Chosen room does not exist";
            }
            if (res.PeopleNum > room.Capacity)
            {
                return $"Capacity is overexceded. The room has ({room.Capacity} of people).";
            }
            if ((res.TimeTo - res.TimeFrom).TotalMinutes > room.MaxTime)
            {
                return $"Max time is overexceded. The room has ({room.MaxTime} minutes).";
            }
            if (!await resCommands.IsRoomAvailableAsync(res.Room.Id, res.TimeFrom, res.TimeTo, res.Id))
            {
                return "The room is already booked";
            }

            res.State = ReservationState.Active;
            await resCommands.UpdateReservationAsync(res, changerId);
            return null;
        }
    }
}