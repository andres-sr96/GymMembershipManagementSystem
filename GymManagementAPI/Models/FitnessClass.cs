using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace GymManagementAPI.Models
{
    public class FitnessClass
    {
        public int FitnessClassId { get; set; }
        [Required]
        [StringLength(50)]
        public string ClassName { get; set; } = string.Empty;
        [Required]
        public DateOnly Date { get; set; }
        [Required]
        public TimeOnly Time { get; set; }
        [Range(1, 30)]
        public int Capacity { get; set; }
        [Required]
        public int TrainerId { get; set; }

        // Navigation
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        [ValidateNever]
        public Trainer Trainer { get; set; } = null!;
    }
}
