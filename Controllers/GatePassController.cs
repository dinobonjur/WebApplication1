using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class GatePassController : Controller
    {
        // Mock data for demo purposes (in-memory list)
        private static List<GatePass> _gatePasses = new List<GatePass>
        {
            new GatePass {
                Id = 1,
                FullName = "Juan Dela Cruz",
                Address = "Cebu City",
                StaffType = "Student",
                Department = "Computer Science",
                CourseYear = "BSIT - 3rd Year",
                DateApplied = DateTime.Now.AddDays(-5),
                VehiclePlateNo = "ABC-123",
                VehicleType = "Car",
                Maker = "Toyota",
                Color = "Black",
                RegistrationExpiryDate = DateTime.Now.AddMonths(6),
                AttachedStudyLoadAndRegistration = "/docs/studyload.pdf"
            }
        };

        // Show list of gate passes
        public IActionResult Index()
        {
            return View(_gatePasses);
        }

        // Show details of a single gate pass
        public IActionResult Details(int id)
        {
            var gatePass = _gatePasses.FirstOrDefault(x => x.Id == id);
            if (gatePass == null)
                return NotFound();

            return View(gatePass);
        }

        // Display form (GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Handle form submission (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(GatePass model, IFormFile? AttachedFile)
        {
            if (ModelState.IsValid)
            {
                // Handle file upload if provided
                if (AttachedFile != null && AttachedFile.Length > 0)
                {
                    var filePath = Path.Combine("wwwroot/docs", AttachedFile.FileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        AttachedFile.CopyTo(stream);
                    }
                    model.AttachedStudyLoadAndRegistration = "/docs/" + AttachedFile.FileName;
                }

                // Add new GatePass
                model.Id = _gatePasses.Max(x => x.Id) + 1;
                _gatePasses.Add(model);

                // Redirect to Index
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }
    }
}
