using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UniversityIdentityApp.Models;
namespace UniversityIdentityApp.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider sp)
    {
        var db = sp.GetRequiredService<AppDbContext>();
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();
        var config = sp.GetRequiredService<IConfiguration>();

        await db.Database.MigrateAsync();

        foreach (var role in new[] { "Admin", "Student" })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        var email = config["SeedAdmin:Email"];
        var password = config["SeedAdmin:Password"];
        if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password)
            && await userManager.FindByEmailAsync(email) is null)
        {
            var admin = new ApplicationUser
            {
                UserName = email, Email = email,
                FirstName = "Admin", LastName = "User", EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(admin, password);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }

        // Пагинацияны тексеру үшін 12 студент (3 бет)
        if (!await db.Students.AnyAsync())
        {
            db.Students.AddRange(
                new Student { FirstName = "Әсем", LastName = "Нурлаева", Specialty = "Информатика" },
                new Student { FirstName = "Айбек", LastName = "Серіков", Specialty = "Информатика" },
                new Student { FirstName = "Данияр", LastName = "Омаров", Specialty = "Экономика" },
                new Student { FirstName = "Айгерім", LastName = "Төлеубаева", Specialty = "Құқықтану" },
                new Student { FirstName = "Ерлан", LastName = "Жақсыбеков", Specialty = "Информатика" },
                new Student { FirstName = "Мадина", LastName = "Қасымова", Specialty = "Математика" },
                new Student { FirstName = "Нұрлан", LastName = "Әбілов", Specialty = "Информатика" },
                new Student { FirstName = "Томирис", LastName = "Сатыбалдиева", Specialty = "Экономика" },
                new Student { FirstName = "Арман", LastName = "Байжанов", Specialty = "Құқықтану" },
                new Student { FirstName = "Дана", LastName = "Мұратова", Specialty = "Информатика" },
                new Student { FirstName = "Санжар", LastName = "Ким", Specialty = "Математика" },
                new Student { FirstName = "Лаура", LastName = "Ахметова", Specialty = "Информатика" });
            await db.SaveChangesAsync();
        }
    }
}
