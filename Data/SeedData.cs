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
                UserName = email,
                Email = email,
                FirstName = "Admin",
                LastName = "User",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(admin, password);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }

        if (!await db.Students.AnyAsync())
        {
            db.Students.AddRange(
                new Student { FullName = "Нурлаева Әсем", Group = "ИСК243" },
                new Student { FullName = "Тест Студент 1", Group = "ИСК243" },
                new Student { FullName = "Тест Студент 2", Group = "ИСК243" });
            await db.SaveChangesAsync();
        }
    }
}