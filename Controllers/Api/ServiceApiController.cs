
using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.Data;
using SmartCampusPortal.Models;
using SmartCampusPortal.DTOs;
using System.Linq;

namespace SmartCampusPortal.Controllers.Api
{
    [ApiController]
    [Route("api/ServiceApi")]
    public class ServiceApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ServiceApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/ServiceApi
        [HttpGet]
        public IActionResult GetAllRequests()
        {
            var requests = _context.ServiceRequests
                .Select(r => new
                {
                    r.RequestId,
                    r.StudentId,
                    r.ServiceType,
                    r.Description,
                    r.Status,
                    r.RequestDate
                })
                .ToList();

            return Ok(requests);
        }

        // GET: api/ServiceApi/1
        [HttpGet("{id}")]
        public IActionResult GetRequest(int id)
        {
            var request = _context.ServiceRequests
                .FirstOrDefault(r => r.RequestId == id);

            if (request == null)
                return NotFound("Request not found.");

            return Ok(request);
        }

        // POST: api/ServiceApi
        [HttpPost]
        public IActionResult CreateRequest(
            [FromBody] CreateServiceRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!_context.Students.Any(
                s => s.StudentId == dto.StudentId))
                return BadRequest("Student not found.");

            var request = new ServiceRequest
            {
                StudentId = dto.StudentId,
                ServiceType = dto.ServiceType,
                Description = dto.Description,
                Status = "Pending",
                RequestDate = DateTime.Now
            };

            _context.ServiceRequests.Add(request);
            _context.SaveChanges();

            return Ok(new
            {
                Message = "Request created successfully!",
                RequestId = request.RequestId
            });
        }

        // PUT: api/ServiceApi/1/status
        [HttpPut("{id}/status")]
        public IActionResult UpdateStatus(
            int id, [FromBody] string status)
        {
            string[] allowedStatuses =
            {
                "Pending", "Approved",
                "Rejected", "Completed"
            };

            if (!allowedStatuses.Contains(status))
                return BadRequest("Invalid status.");

            var request = _context.ServiceRequests.Find(id);

            if (request == null)
                return NotFound("Request not found.");

            request.Status = status;
            _context.SaveChanges();

            return Ok("Status updated successfully!");
        }
    }
}
