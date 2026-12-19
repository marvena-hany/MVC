using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Identity;
using MVC.Entites.Identity;

namespace MVC.DataSeeding
{
    public class IdentityDataSeeding
    {
        public static class IdentityDataSeeder
        {
            public static async Task SeedIdentityAsync(RoleManager<IdentityRole> roleManager,
                UserManager<ApplicationUser> userManager, ILogger logger)
            {
                if (!roleManager.Roles.Any())
                {
                    await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                }

                if (!userManager.Users.Any())
                {
                    var superadmin = new ApplicationUser
                    {
                        FirstName = "Gym",
                        LastName = "Admin",
                        UserName = "GymAdmin",
                        Email = "admin@gym.com",
                        PhoneNumber = "01011111111"
                    };
                    var admin = new ApplicationUser
                    {
                        FirstName = "Front",
                        LastName = "Desk",
                        UserName = "FrontDesk",
                        Email = "desk@gym.com",
                        PhoneNumber = "0120001111"
                    };
                   var result = await userManager.CreateAsync(superadmin, "Password123!");
                    if (result.Succeeded)
                        await userManager.AddToRoleAsync(superadmin, "SuperAdmin");

                    result = await userManager.CreateAsync(admin, "Password123!");
                    if (result.Succeeded)
                        await userManager.AddToRoleAsync(admin, "Admin");
                    logger.LogInformation("Seeded Identity Users");
                }

            }
        }
    }
}
