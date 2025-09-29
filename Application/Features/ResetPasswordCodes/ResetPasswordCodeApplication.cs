using Application.Dtos.ResetPasswordDto;
using Application.Interfaces.Applications.ResetPasswordCodes;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Application.Features.ResetPasswordCodes;

public class ResetPasswordCodeApplication : IResetPasswordCodeApplication
{
    private readonly IResetPasswordCodeRepo _resetPasswordCodeRepo;
    private readonly IEmployeeRepo _employeeRepo;
    public ResetPasswordCodeApplication(IResetPasswordCodeRepo resetPasswordCodeRepo,
        IEmployeeRepo employeeRepo)
    {
        _resetPasswordCodeRepo = resetPasswordCodeRepo;
        _employeeRepo = employeeRepo;
    }
    public async Task<string> ForgetPasswordAsync(string emailId, string ipAddress)
    {
        var checkEmployee = await _employeeRepo.GetByEmail(emailId);

        if (checkEmployee == null)
        {
            throw new Exception("Email Id not Exists");
        }

        var code = await _resetPasswordCodeRepo.ResetPasswordCode(emailId, checkEmployee.Id, ipAddress);

        return code;

    }

    public async Task ResetPassword(ResetPasswordDto input)
    {
        var result = await _resetPasswordCodeRepo.ValidateResetPasswordCode(input.Code);
        if (result == null)
        {
            throw new Exception(" code is not valid");
        }
        var employee = await _employeeRepo.GetById(result.UserId);
        if (employee == null)
        {
            throw new Exception("Employee not found");
        }
        employee.PasswordHash = input.Password;
        await _employeeRepo.UpdateEmployee(employee);
        result.Status = ResetPasswordStatus.Used;
        await _resetPasswordCodeRepo.UpdateResetPasswordCode(result);
    }
}
