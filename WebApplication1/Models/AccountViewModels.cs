using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class RegisterModel
{
    [Required]
    public string UserName { get; set; } = string.Empty;
    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
    public string? Email { get; set; }
}

public class LoginModel
{
    [Required]
    public string UserName { get; set; } = string.Empty;
    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}
