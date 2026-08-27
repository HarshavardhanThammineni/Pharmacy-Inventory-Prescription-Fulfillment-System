using Microsoft.AspNetCore.Identity;
using PharmaComponents.Models;
using PharmaDatabase;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace PharmaApplication.Services
{
    public class SeedService
    {
        public static async Task SeedDatabase(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<PharmaAppDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Users>>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<SeedService>>();

            try
            {
                // IMPORTANT: Use MigrateAsync instead of EnsureCreatedAsync when using Migrations
                // This applies any pending migrations (like the one adding IsApproved) automatically
                logger.LogInformation("Applying pending migrations...");
                await context.Database.MigrateAsync();

                // Add roles
                logger.LogInformation("Seeding roles.");
                string[] roles = { "Admin", "Doctor", "Pharmacist", "StoreKeeper", "Cashier" };
                foreach (var role in roles)
                {
                    await AddRoleAsync(roleManager, role);
                }

                // Add or Update admin user
                logger.LogInformation("Checking for admin user.");
                var adminEmail = "admin@pharmaapp.com";
                var existingAdmin = await userManager.FindByEmailAsync(adminEmail);

                if (existingAdmin == null)
                {
                    // Case 1: Admin doesn't exist at all (Fresh Database)
                    var adminUser = new Users
                    {
                        FullName = "Harsha Vardhan",
                        UserName = adminEmail,
                        Email = adminEmail,
                        EmailConfirmed = true,
                        IsActive = true,
                        IsApproved = true // Set true for the new user
                    };

                    var result = await userManager.CreateAsync(adminUser, "Admin@123");
                    if (result.Succeeded)
                    {
                        logger.LogInformation("Admin user created successfully.");
                        await userManager.AddToRoleAsync(adminUser, "Admin");
                    }
                    else
                    {
                        logger.LogError("Failed to create admin: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }
                else
                {
                    // Case 2: Admin exists but needs to be "Approved" (After Migration)
                    if (!existingAdmin.IsApproved || !existingAdmin.IsActive)
                    {
                        existingAdmin.IsApproved = true;
                        existingAdmin.IsActive = true;

                        var updateResult = await userManager.UpdateAsync(existingAdmin);
                        if (updateResult.Succeeded)
                        {
                            logger.LogInformation("Existing admin status updated to Approved/Active.");
                        }
                    }

                    // Ensure existing Admin has the Admin role
                    if (!await userManager.IsInRoleAsync(existingAdmin, "Admin"))
                    {
                        await userManager.AddToRoleAsync(existingAdmin, "Admin");
                        logger.LogInformation("Assigned 'Admin' role to existing admin user.");
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding the database.");
            }
        }

        private static async Task AddRoleAsync(RoleManager<IdentityRole> roleManager, string roleName)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(roleName));
                if (!result.Succeeded)
                {
                    throw new Exception($"Failed to create role '{roleName}': {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
        }
    }
}