using GymManagement.Data;
using GymManagement.Models;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class MembersController : Controller
    {
        private readonly GymContext _context;
        public MembersController (GymContext context)
        {
            _context = context;
        }

        // GET Members
        public async Task<IActionResult> Index()
        {
            var members = await _context.Members
                .AsNoTracking()
                .Include(m => m.Membership)
                .ToListAsync();

            ViewBag.Memberships = await _context.Memberships
                .AsNoTracking()
                .OrderBy(m => m.Tier)
                .ToListAsync();

            return View(members);
        }

        // GET Members/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Memberships = await _context.Memberships
                .OrderBy(m => m.Tier)
                .ToListAsync();

            return View();
        }

        // POST Members/Create
        [HttpPost]
        public async Task<IActionResult> Create(Member member)
        {
            if (ModelState.IsValid)
            {
                _context.Members.Add(member);
                await _context.SaveChangesAsync();
                
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Memberships = await _context.Memberships.ToListAsync();

            return View(member);
        }

        // Member Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var member = await _context.Members
                .Include(m => m.Membership)
                .FirstOrDefaultAsync(m => m.MemberId == id);

            if (member == null)
            {
                return NotFound();
            }

            return View(member);
        }
        
        // POST Edit
        [HttpPost]
        public async Task<IActionResult> Edit(Member member)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction(nameof(Index));
            }

            _context.Members.Update(member);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // POST Delete
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var member = await _context.Members.FindAsync(id);

            if (member == null)
            {
                return NotFound();
            }

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // View Models
        public async Task<IActionResult> Summary(int id)
        {
            var member = await _context.Members
                .Include(m => m.Membership)
                .FirstOrDefaultAsync(m => m.MemberId == id);

            if (member == null)
            {
                return NotFound();
            }

            var viewModel = new MemberViewModel
            {
                Member = member,
                MembershipTier = member.Membership.Tier,
                MembershipPrice = member.Membership.Price
            };

            return View(viewModel);
        }

    }
}
