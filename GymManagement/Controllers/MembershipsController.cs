using GymManagement.Data;
using GymManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class MembershipsController : Controller
    {
        private readonly GymContext _context;
        public MembershipsController (GymContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var memberships = await _context.Memberships.ToListAsync();
            return View(memberships);
        }
    }
}
