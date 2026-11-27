
using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.Data;
using SmartCampusPortal.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace SmartCampusPortal.Controllers
{
    public class ServiceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ServiceController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Create Service Request
        public IActionResult Create()
        {
            if (HttpContext.Session.GetInt32("StudentId") == null)
                return RedirectToAction("Login", "Student");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ServiceRequest request)
        {
            int? studentId =
                HttpContext.Session.GetInt32("StudentId");

            if (studentId == null)
                return RedirectToAction("Login", "Student");

            if (!ModelState.IsValid)
                return View(request);

            request.StudentId = studentId.Value;
            request.Status = "Pending";
            request.RequestDate = DateTime.Now;

            _context.ServiceRequests.Add(request);
            _context.SaveChanges();

            TempData["Success"] =
                "Service request submitted successfully!";

            return RedirectToAction("MyRequests");
        }

        // View Student Requests
        public IActionResult MyRequests()
        {
            int? studentId =
                HttpContext.Session.GetInt32("StudentId");

            if (studentId == null)
                return RedirectToAction("Login", "Student");

            var requests = _context.ServiceRequests
                .Where(r => r.StudentId == studentId.Value)
                .OrderByDescending(r => r.RequestDate)
                .ToList();

            return View(requests);
        }
    }
}
