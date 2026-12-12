using System.ComponentModel.DataAnnotations;

namespace GymManagementAPI.Models
{
    public class Trainer
    {
        public int TrainerId { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Specialization { get; set; } = string.Empty;

        // Navigation
        public ICollection<FitnessClass> FitnessClasses { get; set; } = new List<FitnessClass>();
    }
}
