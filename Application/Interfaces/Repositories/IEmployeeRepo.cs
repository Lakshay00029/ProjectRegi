using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IEmployeeRepo
{
    Task<Employee> CreateEmployee(Employee employee);
    Task<Employee?> GetByEmail(string email);
    Task<Employee?> GetById(int id);
    Task<Employee?> GetByIdAndPassword(int id, string password);    
    Task UpdateEmployee(Employee employee);
    Task<Employee?> LoginAsync (string email,string password);
}
