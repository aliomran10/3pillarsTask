using EmployeeManagement.Core.DTOs;
using EmployeeManagement.Core.Models;
using EmployeeManagement.Core.Repositories;
using EmployeeManagement.Core.Exceptions;

namespace EmployeeManagement.Core.Services
{
    public class EmployeeService(IEmployeeRepository repository) : IEmployeeService
    {
        public async Task<IEnumerable<EmployeeDto>> GetAllAsync(string? search, string? department)
        {
            var employees = await repository.GetAllAsync(search, department);
            return employees.Select(ToDto);
        }

        public async Task<EmployeeDto?> GetByIdAsync(int id)
        {
            var employee = await repository.GetByIdAsync(id);
            return employee is null ? null : ToDto(employee);
        }

        public async Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto)
        {
            if (await repository.EmailExistsAsync(dto.Email))
                throw new DuplicateEmailException($"An employee with email '{dto.Email}' already exists.");

            var employee = new Employee
            {
                FullName = dto.FullName,
                Department = dto.Department,
                MobileNumber = dto.MobileNumber,
                Email = dto.Email,
                DateOfBirth = dto.DateOfBirth
            };

            await repository.AddAsync(employee);
            await repository.SaveChangesAsync();
            return ToDto(employee);
        }

        public async Task<EmployeeDto?> UpdateAsync(int id, UpdateEmployeeDto dto)
        {
            var employee = await repository.GetByIdAsync(id);
            if (employee is null) return null;

            if (await repository.EmailExistsAsync(dto.Email, excludeId: id))
                throw new DuplicateEmailException($"Another employee with email '{dto.Email}' already exists.");

            employee.FullName = dto.FullName;
            employee.Department = dto.Department;
            employee.MobileNumber = dto.MobileNumber;
            employee.Email = dto.Email;
            employee.DateOfBirth = dto.DateOfBirth;

            await repository.UpdateAsync(employee);
            await repository.SaveChangesAsync();
            return ToDto(employee);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var employee = await repository.GetByIdAsync(id);
            if (employee is null) return false;

            await repository.DeleteAsync(employee);
            await repository.SaveChangesAsync();
            return true;
        }

        private static EmployeeDto ToDto(Employee e) =>
            new(e.Id, e.FullName, e.Department, e.MobileNumber, e.Email, e.DateOfBirth);
    }

}
