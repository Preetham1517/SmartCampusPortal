
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using SmartCampusPortal.Data;
using System.Linq;

namespace SmartCampusPortal.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Admin Login Page
        public IActionResult Login()
        {
            return View();
        }

        // Admin Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string username, string password)
        {
            // Demo credentials
            if (username == "admin" && password == "Admin@123")
            {
                HttpContext.Session.SetString("IsAdmin", "true");
                return RedirectToAction("Dashboard");
            }

            ViewBag.Error = "Invalid admin username or password.";
            return View();
        }

        // Admin Dashboard
        public IActionResult Dashboard()
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true")
            {
                return RedirectToAction("Login");
            }

            var requests = _context.ServiceRequests
                .OrderByDescending(r => r.RequestDate)
                .ToList();

            ViewBag.Students = _context.Students
                .ToDictionary(s => s.StudentId, s => s.Name);

            ViewBag.TotalRequests = requests.Count;
            ViewBag.PendingRequests =
                requests.Count(r => r.Status == "Pending");
            ViewBag.CompletedRequests =
                requests.Count(r => r.Status == "Completed");

            return View(requests);
        }

        // Update Request Status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int requestId, string status)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true")
            {
                return RedirectToAction("Login");
            }

            string[] allowedStatuses =
            {
                "Pending", "Approved", "Rejected", "Completed"
            };

            if (!allowedStatuses.Contains(status))
            {
                return BadRequest("Invalid status.");
            }

            var request = _context.ServiceRequests
                .FirstOrDefault(r => r.RequestId == requestId);

            if (request == null)
            {
                return NotFound();
            }

            request.Status = status;
            _context.SaveChanges();

            TempData["Success"] = "Request status updated successfully!";

            return RedirectToAction("Dashboard");
        }

        // Admin Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("IsAdmin");
            return RedirectToAction("Login");
        }
    }
}
