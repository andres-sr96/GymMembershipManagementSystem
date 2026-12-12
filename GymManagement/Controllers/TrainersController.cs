using GymManagement.Data;
using GymManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class TrainersController : Controller
    {
        private readonly GymContext _context;

        public TrainersController(GymContext context)
        {
            _context = context;
        }

        // Show all trainers
        public async Task<IActionResult> Index()
        {
            var trainers = await _context.Trainers.ToListAsync();
            return View(trainers);
        }

        // Show the Add Trainer form
        public IActionResult Create()
        {
            return View();
        }

        // Save a new trainer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Trainer trainer)
        {
            if (!ModelState.IsValid)
            {
                return View(trainer);
            }

            _context.Trainers.Add(trainer);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Update an existing trainer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Trainer trainer)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction(nameof(Index));
            }

            var existingTrainer = await _context.Trainers
                .FindAsync(trainer.TrainerId);

            if (existingTrainer == null)
            {
                return NotFound();
            }

            existingTrainer.FirstName = trainer.FirstName;
            existingTrainer.LastName = trainer.LastName;
            existingTrainer.Specialization = trainer.Specialization;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Delete a trainer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var trainer = await _context.Trainers.FindAsync(id);

            if (trainer == null)
            {
                return NotFound();
            }

            // Do not delete trainers who have scheduled classes
            bool hasClasses = await _context.FitnessClasses
                .AnyAsync(c => c.TrainerId == id);

            if (hasClasses)
            {
                TempData["Error"] = "This trainer cannot be deleted because they have fitness classes assigned to them.";

                return RedirectToAction(nameof(Index));
            }

            _context.Trainers.Remove(trainer);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
