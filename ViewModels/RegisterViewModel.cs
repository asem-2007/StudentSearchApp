using System.ComponentModel.DataAnnotations;
namespace UniversityIdentityApp.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Email міндетті")]
    [EmailAddress(ErrorMessage = "Email форматы қате")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Аты міндетті")]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Тегі міндетті")]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөз міндетті")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөзді қайталаңыз")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Құпиясөздер сәйкес емес")]
    public string ConfirmPassword { get; set; } = string.Empty;
}