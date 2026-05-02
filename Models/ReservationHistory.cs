using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_web.Models
{
    public class ReservationHistory
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Reservation is needed")]
        public Reservation Reservation { get; set; }
        [Required(ErrorMessage = "Timestamp is required")]
        public DateTime ChangeDate { get; set; }
        [Required(ErrorMessage = "Start time is required")]
        public DateTime TimeFrom { get; set; }
        [Required(ErrorMessage = "End time is required")]
        public DateTime TimeTo { get; set; }
        [Required(ErrorMessage = "Reason  is required")]
        public string Reason { get; set; }
        [Required(ErrorMessage = "No people were assigned")]
        [Range(1, 200, ErrorMessage = "Wrong range, correct is 1-200")]
        public int PeopleNum { get; set; }
        [Required(ErrorMessage = "No state was chosen")]
        public ReservationState State { get; set; }
        [Required(ErrorMessage = "Must be chosen who made the changes")]
        public User User { get; set; }
        [Required(ErrorMessage = "No log Reason")]
        public string LogReason { get; set; }
    }
}