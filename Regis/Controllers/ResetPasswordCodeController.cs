using Application.Dtos.ResetPasswordDto;
using Application.Interfaces.Applications.ResetPasswordCodes;
using Microsoft.AspNetCore.Mvc;
using Regis.Services;

namespace Regis.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ResetPasswordCodeController : ControllerBase
{
    private readonly IResetPasswordCodeApplication _reset;
    private readonly IConfiguration _configuration;
    private readonly IEmailService _emailService;

    public ResetPasswordCodeController(
        IResetPasswordCodeApplication reset,
        IConfiguration configuration,
        IEmailService emailService)
    {
        _reset = reset;
        _configuration = configuration;
        _emailService = emailService;
    }

    [HttpGet("forget-password/{emailId}")]
    public async Task<IActionResult> ForgotPassword(string emailId)
    {
        try
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var code = await _reset.ForgetPasswordAsync(emailId, ipAddress);
            await SendResetPasswordEmail(emailId, code);
            return Ok("Reset password link sended to your Email");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto input)
    {
        try
        {
            await _reset.ResetPassword(input);
            return Ok("reset successfully");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    private async Task SendResetPasswordEmail(string email, string code)
    {
        var subject = "Reset Your Password _ Your Website";

        //suppose your website reset URL
        var resetUrl = $"https://localhost:7282/api/Employee/change-password/{code}";
        var body = $@"
    <html>
    <body style='font-family: Arial, sans-serif; font-size: 14px; color: #333;'>
        <p>Hi,</p>
        <p>We received a request to reset your password.</p>
        <p>
            Please click the link below to reset your password:
        </p>
        <p>
            <a href='{resetUrl}' style='background-color: #007bff; color: #fff; padding: 8px 12px; text-decoration: none; border-radius: 4px;'>Reset Password</a>
        </p>
        <p>If you did not request a password reset, you can safely ignore this email or consider changing your password for security purposes.</p>
        <p>Thank you,<br/>Your Website Team</p>
    </body>
    </html>";
        await _emailService.SendEmailAsync(email, subject, body);
    }
}
