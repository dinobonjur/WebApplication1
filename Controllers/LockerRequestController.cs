using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class LockerRequestController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LockerRequestController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var lockers = _context.LockerRequest.ToList();
            return View(lockers);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(LockerRequest locker)
        {
            if (ModelState.IsValid)
            {
                _context.LockerRequest.Add(locker);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(locker);
        }

        public IActionResult Details(int id)
        {
            var locker = _context.LockerRequest.Find(id);
            if (locker == null)
                return NotFound();

            return View(locker);
        }

        public IActionResult Edit(int id)
        {
            var locker = _context.LockerRequest.Find(id);
            if (locker == null)
                return NotFound();

            return View(locker);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, LockerRequest locker)
        {
            if (id != locker.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                _context.Update(locker);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(locker);
        }

        public IActionResult Delete(int id)
        {
            var locker = _context.LockerRequest.Find(id);
            if (locker == null)
                return NotFound();

            return View(locker);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var locker = _context.LockerRequest.Find(id);
            if (locker != null)
            {
                _context.LockerRequest.Remove(locker);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
