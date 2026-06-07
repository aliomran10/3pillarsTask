
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Core.DTOs
{
    public record CreateEmployeeDto(
    [Required, MaxLength(100)] string FullName,
    [Required, MaxLength(50)] string Department,
    [Required, MaxLength(20), RegularExpression(@"^\+?[\d\s\-()\d]{7,20}$", ErrorMessage = "Enter a valid mobile number.")] string MobileNumber,
    [Required, EmailAddress, MaxLength(150)] string Email,
    DateOnly? DateOfBirth
);
}
