using System.ComponentModel.DataAnnotations;
namespace UniversityIdentityApp.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Email міндетті")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөз міндетті")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}