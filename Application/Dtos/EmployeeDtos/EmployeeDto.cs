using System.ComponentModel.DataAnnotations;

namespace Application.Dtos.EmployeeDtos;

public class EmployeeDto
{
    public int Id { get; set; }

    //[Required(ErrorMessage = "UserName is required")]
    public string UserName { get; set; } = string.Empty;

    //[Required(ErrorMessage = "Email is required")]
    //[EmailAddress(ErrorMessage = "Invalid Email Address")]
    public string Email { get; set; } = string.Empty;

    //[Required(ErrorMessage ="Password is required")]
    public string PasswordHash { get; set; }
    public string IsEnabled { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
}
