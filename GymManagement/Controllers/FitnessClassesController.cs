using GymManagement.Data;
using GymManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class FitnessClassesController : Controller
    {
        private readonly GymContext _context;

        public FitnessClassesController(GymContext context)
        {
            _context = context;
        }

        // Display all fitness classes
        public async Task<IActionResult> Index()
        {
            var classes = await _context.FitnessClasses
                .Include(c => c.Trainer)
                .ToListAsync();

            ViewBag.Trainers = await _context.Trainers.ToListAsync();

            return View(classes);
        }

        // Display the Create form
        public async Task<IActionResult> Create()
        {
            ViewBag.Trainers = await _context.Trainers.ToListAsync();
            return View();
        }

        // Save a new fitness class
        [HttpPost]
        public async Task<IActionResult> Create(FitnessClass fitnessClass)
        {
            if (ModelState.IsValid)
            {
                _context.FitnessClasses.Add(fitnessClass);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Trainers = await _context.Trainers.ToListAsync();
            return View(fitnessClass);
        }

        // Update
        [HttpPost]
        public async Task<IActionResult> Edit(FitnessClass fitnessClass)
        {
            if (ModelState.IsValid)
            {
                _context.FitnessClasses.Update(fitnessClass);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Delete
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var fitnessClass = await _context.FitnessClasses.FindAsync(id);

            if (fitnessClass != null)
            {
                _context.FitnessClasses.Remove(fitnessClass);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}