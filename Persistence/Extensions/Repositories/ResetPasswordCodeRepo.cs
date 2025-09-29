using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.DataContext;

namespace Persistence.Extensions.Repositories;

public class ResetPasswordCodeRepo : IResetPasswordCodeRepo
{
    private readonly AppDbContext _context;
    public ResetPasswordCodeRepo(AppDbContext context)
    {
        _context = context;
    }
    public async Task<string> ResetPasswordCode(string emailId, int userId, string ipAddress)
    {
        var resetCode = new ResetPasswordCode(userId, emailId, ipAddress);

        _context.ResetPasswordCodes.Add(resetCode);
        await _context.SaveChangesAsync();

        return resetCode.Code;
    }

    public async Task<ResetPasswordCode?> ValidateResetPasswordCode(string code)
    {

        return await _context.ResetPasswordCodes
             .FirstOrDefaultAsync(x => x.Code == code
             && x.ValidDate >= DateTime.UtcNow
             && x.Status == ResetPasswordStatus.Created);
    }

    public async Task UpdateResetPasswordCode(ResetPasswordCode input)
    {
        _context.ResetPasswordCodes.Update(input);

        await _context.SaveChangesAsync();
    }
}
