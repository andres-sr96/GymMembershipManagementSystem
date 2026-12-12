
using GymManagementAPI.Data;
using GymManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace GymManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly GymContext _context;

        public MembersController(GymContext context)
        {
            _context = context;
        }

        // GET: api/Members
        [HttpGet]
        public async Task<IActionResult> GetMembers()
        {
            var members = await _context.Members
                .AsNoTracking()
                .Include(m => m.Membership)
                .Select(m => new
                {
                    m.MemberId,
                    m.FirstName,
                    m.LastName,
                    m.Age,
                    m.Email,
                    m.MembershipId,
                    Membership = new
                    {
                        m.Membership.Tier,
                        m.Membership.Price
                    }
                })
                .ToListAsync();

            return Ok(members);
        }

        // GET: api/Members/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMember(int id)
        {
            var member = await _context.Members
                .AsNoTracking()
                .Where(m => m.MemberId == id)
                .Select(m => new
                {
                    m.MemberId,
                    m.FirstName,
                    m.LastName,
                    m.Age,
                    m.Email,
                    m.MembershipId,
                    Membership = new
                    {
                        m.Membership.Tier,
                        m.Membership.Price
                    }
                })
                .FirstOrDefaultAsync();

            if (member == null)
            {
                return NotFound();
            }

            return Ok(member);
        }

        // POST: api/Members
        [HttpPost]
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> CreateMember(Member member)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check that the membership exists in the API's database
            var membership = await _context.Memberships
                .FindAsync(member.MembershipId);

            if (membership == null)
            {
                return BadRequest("The selected membership does not exist.");
            }

            // Explicitly assign the existing membership
            member.Membership = membership;

            _context.Members.Add(member);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetMember),
                new { id = member.MemberId },
                member);
        }

        // PUT: api/Members/1
        [HttpPut("{id}")]
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> UpdateMember(int id, Member member)
        {
            if (id != member.MemberId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingMember = await _context.Members.FindAsync(id);

            if (existingMember == null)
            {
                return NotFound();
            }

            existingMember.FirstName = member.FirstName;
            existingMember.LastName = member.LastName;
            existingMember.Age = member.Age;
            existingMember.Email = member.Email;
            existingMember.MembershipId = member.MembershipId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Members/1
        [HttpDelete("{id}")]
        [Authorize(Policy = "StaffOnly")]
        public async Task<IActionResult> DeleteMember(int id)
        {
            var member = await _context.Members.FindAsync(id);

            if (member == null)
            {
                return NotFound();
            }

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
