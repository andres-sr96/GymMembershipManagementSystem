using GymManagement.Data;
using GymManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class BookingsController : Controller
    {
        private readonly GymContext _context;

        public BookingsController(GymContext context)
        {
            _context = context;
        }

        // Display all bookings
        public async Task<IActionResult> Index()
        {
            var bookings = await _context.Bookings
                .Include(b => b.Member)
                .Include(b => b.FitnessClass)
                .ToListAsync();

            return View(bookings);
        }

        // Display Create form
        public async Task<IActionResult> Create()
        {
            ViewBag.Members = await _context.Members.ToListAsync();
            ViewBag.FitnessClasses = await _context.FitnessClasses.ToListAsync();

            return View();
        }

        // Save a booking
        [HttpPost]
        public async Task<IActionResult> Create(Booking booking)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Members = await _context.Members.ToListAsync();
                ViewBag.FitnessClasses = await _context.FitnessClasses.ToListAsync();
                return View(booking);
            }

            // Check if member is already booked in this class
            bool alreadyBooked = await _context.Bookings.AnyAsync(b =>
                b.MemberId == booking.MemberId &&
                b.FitnessClassId == booking.FitnessClassId);

            if (alreadyBooked)
            {
                ModelState.AddModelError("", "This member is already booked in this class.");
            }
            else
            {
                // Finding the selected fitness class
                var fitnessClass = await _context.FitnessClasses
                    .FirstOrDefaultAsync(c => c.FitnessClassId == booking.FitnessClassId);

                if (fitnessClass == null)
                {
                    ModelState.AddModelError("", "The selected fitness class does not exist.");
                }
                else
                {
                    // Count existing bookings for this class
                    int bookingCount = await _context.Bookings
                        .CountAsync(b => b.FitnessClassId == booking.FitnessClassId);

                    // Class is full
                    if (bookingCount >= fitnessClass.Capacity)
                    {
                        ModelState.AddModelError("", "This class is already full.");
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Members = await _context.Members.ToListAsync();
                ViewBag.FitnessClasses = await _context.FitnessClasses.ToListAsync();
                return View(booking);
            }

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Delete a booking
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
