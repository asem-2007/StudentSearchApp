using UniversityIdentityApp.Models;
namespace UniversityIdentityApp.ViewModels;

public class StudentListViewModel
{
    public List<Student> Students { get; set; } = new();
    public string? SearchString { get; set; }
    public int PageNumber { get; set; }
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
}
