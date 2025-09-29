using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IResetPasswordCodeRepo
{
    Task<string> ResetPasswordCode(string emailId, int UserId, string ipAddress);

    Task<ResetPasswordCode?> ValidateResetPasswordCode(string code);

    Task UpdateResetPasswordCode(ResetPasswordCode input);
}
