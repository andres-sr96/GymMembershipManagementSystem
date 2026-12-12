using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace GymManagementAPI.Models
{
    public class Booking
    {
        public int BookingId { get; set; }
        [Required]
        public int MemberId { get; set; }
        [Required]
        public int FitnessClassId { get; set; }


        // Navigation
        [ValidateNever]
        public Member Member { get; set; } = null!;
        [ValidateNever]
        public FitnessClass FitnessClass { get; set; } = null!;
    }
}
