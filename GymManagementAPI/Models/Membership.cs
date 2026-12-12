using System.ComponentModel.DataAnnotations;

namespace GymManagementAPI.Models
{
    public class Membership
    {
        public int MembershipId { get; set; }
        [Required]
        public string Tier { get; set; } = string.Empty;
        [Range(0.01, 500.00)]
        public decimal Price { get; set; }

        // Navigation
        public ICollection<Member> Members { get; set; } = new List<Member>();
    }
}
