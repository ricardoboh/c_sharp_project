using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_web.Models
{
    public class RoomHistory
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Reservation has to have Room")]
        public Room Room { get; set; }
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        [Range(1, 200, ErrorMessage = "Capacity must be between 1 a 200")]
        public int Capacity { get; set; }
        public string Equipment { get; set; }
        [Range(30, 120, ErrorMessage = "Duration must be between 30 and 120 minutes")]
        public int MaxTime { get; set; }
        [Required(ErrorMessage = "Timestamp is required")]
        public DateTime ChangeDate { get; set; }
        [Required(ErrorMessage = "Must be chosen who made the reservation")]
        public User User { get; set; }
        [Required(ErrorMessage = "No log Reason")]
        public string LogReason { get; set; }
    }
}