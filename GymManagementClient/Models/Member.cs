using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementClient.Models
{
    public class Member
    {
        public int MemberId { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public int Age { get; set; }
        public string Email { get; set; } = "";
        public int MembershipId { get; set; }
    }
}
