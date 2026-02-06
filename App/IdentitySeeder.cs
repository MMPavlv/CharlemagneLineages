using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ExampleWork.App
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
        {
            using var scope = services.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<IdentityContext>();
            await db.Database.MigrateAsync();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            var section = config.GetSection("SeedUsers");

            var adminEmail = section["AdminEmail"]!;
            var adminPassword = section["AdminPassword"]!;
            var userEmail = section["DefaultEmail"]!;
            var userPassword = section["DefaultPassword"]!;

            // Admin user
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin is null)
            {
                admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
                var created = await userManager.CreateAsync(admin, adminPassword);
                if (!created.Succeeded)
                    throw new InvalidOperationException("Admin creation failed: " + string.Join("; ", created.Errors.Select(e => e.Description)));
            }

            if (!await userManager.IsInRoleAsync(admin, "Admin"))
                await userManager.AddToRoleAsync(admin, "Admin");

            // Default user
            var user = await userManager.FindByEmailAsync(userEmail);
            if (user is null)
            {
                user = new IdentityUser { UserName = userEmail, Email = userEmail, EmailConfirmed = true };
                var created = await userManager.CreateAsync(user, userPassword);
                if (!created.Succeeded)
                    throw new InvalidOperationException("Default user creation failed: " + string.Join("; ", created.Errors.Select(e => e.Description)));
            }
        }
    }
}
