using System.ComponentModel.DataAnnotations;

namespace SmartCampusPortal.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        public string Department { get; set; }

        public string Phone { get; set; }

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}