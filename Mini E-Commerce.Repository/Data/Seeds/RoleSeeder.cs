using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Mini_E_Commerce.Core.Entities.AuthModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_E_Commerce.Repository.Data.Seeds
{
    public enum Roles
    {
        Admin,
        User
    }
    public static class RoleSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            foreach (var roleName in Enum.GetNames(typeof(Roles)))
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                    Console.WriteLine($"Role {roleName} created: {roleResult.Succeeded}");
                }
                else
                {
                    Console.WriteLine($"Role {roleName} already exists");
                }
            }

            string adminEmail = "admin@example.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin",
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FirstName = "Admin",    
                    LastName = "Admin"
                };

                var createUserResult = await userManager.CreateAsync(adminUser, "AdminPassword123!");
                if (createUserResult.Succeeded)
                {
                    var addRoleResult = await userManager.AddToRoleAsync(adminUser, Roles.Admin.ToString());
                    Console.WriteLine($"Admin user created and role assigned: {addRoleResult.Succeeded}");
                }
                else
                {
                    var errors = string.Join(", ", createUserResult.Errors.Select(e => e.Description));
                    Console.WriteLine($"Failed to create admin user: {errors}");
                }
            }
            else
            {
                Console.WriteLine("Admin user already exists");
            }
        }


    }
}