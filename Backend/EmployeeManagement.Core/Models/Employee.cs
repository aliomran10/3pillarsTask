using System.ComponentModel.DataAnnotations;


namespace EmployeeManagement.Core.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Department { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string MobileNumber { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        public DateOnly? DateOfBirth { get; set; }
    }
}
