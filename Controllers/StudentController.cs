
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using SmartCampusPortal.Data;
using SmartCampusPortal.Models;
using System;
using System.Linq;

namespace SmartCampusPortal.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<Student> _hasher;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
            _hasher = new PasswordHasher<Student>();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(Student student)
        {
            if (!ModelState.IsValid)
                return View(student);

            if (_context.Students.Any(s => s.Email == student.Email))
            {
                ModelState.AddModelError(
                    "Email", "Email already registered.");
                return View(student);
            }

            student.Password = _hasher.HashPassword(
                student, student.Password);

            _context.Students.Add(student);
            _context.SaveChanges();

            TempData["Success"] = "Registration successful!";
            return RedirectToAction("Login");
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            var student = _context.Students
                .FirstOrDefault(s => s.Email == email);

            if (student == null)
            {
                ViewBag.Error = "Invalid email or password.";
                return View();
            }

            bool validPassword = false;

            if (student.Password.StartsWith(
                "AQAAAA", StringComparison.Ordinal))
            {
                try
                {
                    var result = _hasher.VerifyHashedPassword(
                        student, student.Password, password);

                    validPassword =
                        result != PasswordVerificationResult.Failed;

                    if (result ==
                        PasswordVerificationResult.SuccessRehashNeeded)
                    {
                        student.Password =
                            _hasher.HashPassword(student, password);
                        _context.SaveChanges();
                    }
                }
                catch (FormatException)
                {
                    validPassword = false;
                }
            }
            else if (student.Password == password)
            {
                student.Password =
                    _hasher.HashPassword(student, password);

                _context.SaveChanges();
                validPassword = true;
            }

            if (!validPassword)
            {
                ViewBag.Error = "Invalid email or password.";
                return View();
            }

            HttpContext.Session.SetInt32(
                "StudentId", student.StudentId);

            HttpContext.Session.SetString(
                "StudentName", student.Name);

            return RedirectToAction("Dashboard");
        }

        public IActionResult Dashboard()
        {
            int? id = HttpContext.Session.GetInt32("StudentId");

            if (id == null)
                return RedirectToAction("Login");

            var student = _context.Students.Find(id);

            if (student == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login");
            }

            return View(student);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
