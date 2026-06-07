

namespace EmployeeManagement.Core.DTOs
{
    public record EmployeeDto(
    int Id,
    string FullName,
    string Department,
    string MobileNumber,
    string Email,
    DateOnly? DateOfBirth
);
}
