using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityIdentityApp.Data;
using UniversityIdentityApp.Models;
using UniversityIdentityApp.ViewModels;
namespace UniversityIdentityApp.Controllers;

[Authorize]
public class StudentsController : Controller
{
    private const int PageSize = 5;
    private const long MaxFileSize = 2 * 1024 * 1024; // 2 МБ
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };

    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public StudentsController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    // Іздеу + пагинация
    public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
    {
        var query = _db.Students.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            searchString = searchString.Trim();
            query = query.Where(s =>
                s.FirstName.Contains(searchString) ||
                s.LastName.Contains(searchString) ||
                s.Specialty.Contains(searchString));
        }
        else
        {
            searchString = null;
        }

        pageNumber = Math.Max(pageNumber, 1);

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max((int)Math.Ceiling(totalCount / (double)PageSize), 1);
        if (pageNumber > totalPages) pageNumber = totalPages;

        var students = await query
            .OrderBy(s => s.Id) // Skip алдында тұрақты сұрыптау
            .Skip((pageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var vm = new StudentListViewModel
        {
            Students = students,
            SearchString = searchString,
            PageNumber = pageNumber,
            TotalPages = totalPages,
            TotalCount = totalCount
        };
        return View(vm);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Create() => View(new StudentFormViewModel());

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentFormViewModel model)
    {
        var hasFile = model.ProfileImage is { Length: > 0 };

        if (hasFile)
        {
            var error = await ValidateImageAsync(model.ProfileImage!);
            if (error is not null)
                ModelState.AddModelError(nameof(model.ProfileImage), error);
        }

        // Қате болса студент жазбасы сақталмайды
        if (!ModelState.IsValid) return View(model);

        string? imagePath = null;
        if (hasFile)
            imagePath = await SaveImageAsync(model.ProfileImage!);

        var student = new Student
        {
            FirstName = model.FirstName.Trim(),
            LastName = model.LastName.Trim(),
            Specialty = model.Specialty.Trim(),
            ProfileImagePath = imagePath
        };

        _db.Students.Add(student);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Студент сәтті қосылды";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await _db.Students.FindAsync(id);
        if (student is not null)
        {
            DeleteImageFile(student.ProfileImagePath);
            _db.Students.Remove(student);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    // Файлды сервер жағында тексеру: өлшем, кеңейтім, MIME түрі, мазмұн (сигнатура)
    private static async Task<string?> ValidateImageAsync(IFormFile file)
    {
        if (file.Length > MaxFileSize)
            return "Файл өлшемі 2 МБ-тан аспауы керек.";

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            return "Тек .jpg, .jpeg және .png файлдарына рұқсат етіледі.";

        if (file.ContentType is not ("image/jpeg" or "image/png"))
            return "Файл түрі қате: тек JPEG немесе PNG суреті қабылданады.";

        var header = new byte[8];
        int read;
        await using (var stream = file.OpenReadStream())
        {
            read = await stream.ReadAsync(header, 0, header.Length);
        }

        var isJpeg = read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        var isPng = read >= 8 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E
                    && header[3] == 0x47 && header[4] == 0x0D && header[5] == 0x0A
                    && header[6] == 0x1A && header[7] == 0x0A;

        if (!isJpeg && !isPng)
            return "Файл мазмұны сурет емес (JPEG немесе PNG емес).";

        return null;
    }

    private async Task<string> SaveImageAsync(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid()}{extension}"; // клиент атауы сақталмайды

        var folder = Path.Combine(_env.WebRootPath, "uploads", "avatars");
        Directory.CreateDirectory(folder);

        var fullPath = Path.Combine(folder, fileName);
        await using var fs = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(fs);

        return $"/uploads/avatars/{fileName}"; // салыстырмалы жол дерекқорға жазылады
    }

    private void DeleteImageFile(string? relativePath)
    {
        if (string.IsNullOrEmpty(relativePath)) return;

        var fullPath = Path.Combine(_env.WebRootPath,
            relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (System.IO.File.Exists(fullPath))
            System.IO.File.Delete(fullPath);
    }
}
