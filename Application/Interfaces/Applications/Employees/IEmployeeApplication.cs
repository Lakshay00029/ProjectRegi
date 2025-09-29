using Application.Dtos.ChangePasswordDtos;
using Application.Dtos.EmployeeDtos;
using Application.Dtos.LoginDtos;

namespace Application.Interfaces.Applications.Employees;

public interface IEmployeeApplication
{
    Task<EmployeeDto> CreateEmployee(GetEmployeeDto input);
    Task<LoginResponseDto> LoginAsync(LoginDto dto);
    Task<bool> ChangePasswordAsync(int id, ChangePasswordDto dto);

}
