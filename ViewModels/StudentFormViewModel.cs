using System.ComponentModel.DataAnnotations;
namespace UniversityIdentityApp.ViewModels;

public class StudentFormViewModel
{
    [Required(ErrorMessage = "Аты міндетті")]
    [StringLength(50)]
    [Display(Name = "Аты")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Тегі міндетті")]
    [StringLength(50)]
    [Display(Name = "Тегі")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Мамандығы міндетті")]
    [StringLength(100)]
    [Display(Name = "Мамандығы")]
    public string Specialty { get; set; } = string.Empty;

    [Display(Name = "Аватар (JPG немесе PNG, ең көбі 2 МБ)")]
    public IFormFile? ProfileImage { get; set; }
}
