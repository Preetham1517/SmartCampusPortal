
using System.ComponentModel.DataAnnotations;

namespace SmartCampusPortal.DTOs
{
    public class CreateServiceRequestDto
    {
        [Range(1, int.MaxValue)]
        public int StudentId { get; set; }

        [Required]
        public string ServiceType { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;
    }
}
