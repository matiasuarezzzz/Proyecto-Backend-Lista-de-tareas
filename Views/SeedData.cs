using AspNetCoreTodo.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualBasic;
using System;
using System.Linq;
using System.Threading.Tasks;
namespace AspNetCoreTodo
{
    public static class Constants
    {
        public const string AdministratorRole = "Administrator";
    }
    public static class SeedData
    {
        public static async Task InitializeAsync(
        IServiceProvider services)
        {
            var roleManager = services
            .GetRequiredService<RoleManager<IdentityRole>>();
            await EnsureRolesAsync(roleManager);
            var userManager = services
            .GetRequiredService<UserManager<ApplicationUser>>();
            await EnsureTestAdminAsync(userManager);
        }
        private static async Task EnsureRolesAsync(
RoleManager<IdentityRole> roleManager)
        {
            var alreadyExists = await roleManager
            .RoleExistsAsync(Constants.AdministratorRole);
            if (alreadyExists) return;
            await roleManager.CreateAsync(
            new IdentityRole(Constants.AdministratorRole));
        }
        private static async Task EnsureTestAdminAsync(
UserManager<ApplicationUser> userManager)
        {
            var testAdmin = await userManager.Users
            .Where(x => x.UserName == "admin@todo.local")
            .SingleOrDefaultAsync();
            if (testAdmin != null)
            {
                // Ensure existing seeded admin has confirmed email and Administrator role
                var needsUpdate = false;
                if (!testAdmin.EmailConfirmed)
                {
                    testAdmin.EmailConfirmed = true;
                    needsUpdate = true;
                }
                if (needsUpdate)
                {
                    await userManager.UpdateAsync(testAdmin);
                }
                var isInRole = await userManager.IsInRoleAsync(testAdmin, Constants.AdministratorRole);
                if (!isInRole)
                {
                    await userManager.AddToRoleAsync(testAdmin, Constants.AdministratorRole);
                }
                return;
            }

            testAdmin = new ApplicationUser
            {
                UserName = "admin@todo.local",
                Email = "admin@todo.local",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(
            testAdmin, "NotSecure123!!");
            await userManager.AddToRoleAsync(
            testAdmin, Constants.AdministratorRole);
        }
    }
}