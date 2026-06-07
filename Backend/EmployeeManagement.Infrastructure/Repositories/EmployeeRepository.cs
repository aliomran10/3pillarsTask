using EmployeeManagement.Core.Models;
using EmployeeManagement.Core.Repositories;
using EmployeeManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Infrastructure.Repositories
{
    public class EmployeeRepository(ApplicationDbContext db) : IEmployeeRepository
    {
        public async Task<IEnumerable<Employee>> GetAllAsync(string? search, string? department)
        {
            var query = db.Employees.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                // SQL Server searches are not case-sensitive by default, so searching
                // for "ali" will also find "Ali" and "ALI". No toLower() needed.
                query = query.Where(e =>
                    e.FullName.Contains(term) ||
                    e.Email.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(department))
                query = query.Where(e => e.Department == department.Trim());

            return await query.OrderBy(e => e.FullName).ToListAsync();
        }

        public async Task<Employee?> GetByIdAsync(int id) =>
            await db.Employees.FindAsync(id);

        public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            var query = db.Employees.Where(e => e.Email == email.Trim());
            // When editing an employee, skip their own record in the check.
            // Otherwise saving the same email they already have would fail.
            if (excludeId.HasValue)
                query = query.Where(e => e.Id != excludeId.Value);
            return await query.AnyAsync();
        }

        public async Task AddAsync(Employee employee) =>
            await db.Employees.AddAsync(employee);

        // Update and Delete only mark the record as changed in memory.
        // The actual database save happens later when SaveChangesAsync is called.
        public Task UpdateAsync(Employee employee)
        {
            db.Employees.Update(employee);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Employee employee)
        {
            db.Employees.Remove(employee);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync() =>
            await db.SaveChangesAsync();
    }

}
