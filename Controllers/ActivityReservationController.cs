using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ActivityReservationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ActivityReservationController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var reservations = _context.ActivityReservation.ToList();
            return View(reservations);
        }

        public IActionResult Details(int id)
        {
            var reservation = _context.ActivityReservation.FirstOrDefault(x => x.Id == id);
            if (reservation == null) return NotFound();

            return View(reservation);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ActivityReservation reservation)
        {
            if (ModelState.IsValid)
            {
                _context.ActivityReservation.Add(reservation);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(reservation);
        }
    }
}
