using Application.Dtos.ChangePasswordDtos;
using Application.Dtos.EmployeeDtos;
using Application.Dtos.LoginDtos;
using Application.Interfaces.Applications.Employees;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Application.Features.Employees;

public class EmployeeApplication : IEmployeeApplication
{
    private readonly IEmployeeRepo _employeeRepo;
    private readonly IRoleRepo _roleRepo;
    public EmployeeApplication(IEmployeeRepo employeeRepo, IRoleRepo roleRepo)
    {
        _employeeRepo = employeeRepo;
        _roleRepo = roleRepo;
    }

    public async Task<EmployeeDto> CreateEmployee(GetEmployeeDto input)
    {
        var checkEmployee = await _employeeRepo.GetByEmail(input.Email);
        if (checkEmployee != null)
        {
            throw new Exception("Email Id already Exists");
        }
        var employee = new Employee();
        employee.UserName = input.UserName;
        employee.Email = input.Email;
        employee.PasswordHash = input.Password;
        employee.CreatedDate = DateTime.Now;
        employee.RoleId = 12;
        employee.IsEnabled = true;
        var response = await _employeeRepo.CreateEmployee(employee);
        var employeedto = new EmployeeDto();
        employee.Id = response.Id;
        return employeedto;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _employeeRepo.LoginAsync(dto.Email, dto.Password);
        if (user == null)
        {
            throw new Exception("Invalid username/email or password");
        }

        var role = await _roleRepo.GetRoleById(user.RoleId);

        return new LoginResponseDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            Role = role.Name
        };
    }   

    public async Task<bool> ChangePasswordAsync(int id, ChangePasswordDto dto)
    {
        var employee = await _employeeRepo.GetByIdAndPassword(id, dto.OldPassword);
        if (employee == null)
        {
            throw new Exception("Employee Not Found !");
        }
        employee.PasswordHash = dto.NewPassword;
        await _employeeRepo.UpdateEmployee(employee);
        return true;
    }
}
