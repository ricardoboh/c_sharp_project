using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace project_web.Models
{
    public enum ReservationState
    {
        Active,
        Canceled
    }
    public class Reservation
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Start time must be set")]
        public DateTime TimeFrom {  get; set; }
        [Required(ErrorMessage = "End time must be set")]
        public DateTime TimeTo { get; set; }
        [Required(ErrorMessage = "Reason must be set")]
        [StringLength(200, ErrorMessage = "Reason is too long")]
        public string Reason { get; set; }
        [Required(ErrorMessage = "No people were assigned")]
        [Range(1, 200, ErrorMessage = "Wrong range, correct is 1-200")]
        public int PeopleNum { get; set; }
		[ValidateNever]
		public User User { get; set; }
		[ValidateNever]
		public Room Room { get; set; }
        public ReservationState State { get; set; }
    }
}