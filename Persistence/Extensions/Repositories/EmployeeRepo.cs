using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.DataContext;

namespace Persistence.Extensions.Repositories;

public class EmployeeRepo : IEmployeeRepo
{
    private readonly AppDbContext _context;
    public EmployeeRepo(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Employee> CreateEmployee(Employee employee)
    {
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
        return employee;
    }
    public async Task UpdateEmployee(Employee input)
    {
        _context.Employees.Update(input);
        await _context.SaveChangesAsync();
    }

    public async Task<Employee?> GetByEmail(string email)
    {
        return await _context.Employees.FirstOrDefaultAsync(x => x.Email == email);
    }
    public async Task<Employee?> LoginAsync(string email, string password)
    {
        return await _context.Employees
            .FirstOrDefaultAsync(x => (x.Email == email) 
            && x.PasswordHash == password);
    }

    public async Task<Employee?> GetByIdAndPassword(int id, string password)
    {
        return await _context.Employees
          .FirstOrDefaultAsync(x => x.Id == id 
          && x.PasswordHash == password);
    }

    public async Task<Employee?> GetById(int id)
    {
        return await _context.Employees.FindAsync(id);
    }
}
