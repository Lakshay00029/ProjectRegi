using Application.Dtos.ResetPasswordDto;

namespace Application.Interfaces.Applications.ResetPasswordCodes;

public interface IResetPasswordCodeApplication
{
    Task<string> ForgetPasswordAsync(string emailId, string ipAddress);

    Task ResetPassword(ResetPasswordDto input);
}
