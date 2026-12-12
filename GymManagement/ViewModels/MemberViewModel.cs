using GymManagement.Models;

namespace GymManagement.ViewModels
{
    public class MemberViewModel
    {
        public Member Member { get; set; } = new Member();

        public string MembershipTier { get; set; } = string.Empty;

        public decimal MembershipPrice { get; set; }

    }
}
