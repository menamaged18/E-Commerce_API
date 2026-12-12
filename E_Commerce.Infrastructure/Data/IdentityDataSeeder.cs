using E_Commerce.Domain.Identity;
using Microsoft.AspNetCore.Identity;

namespace E_Commerce.Infrastructure.Data;

public sealed class IdentityDataSeeder(
    UserManager<User> userManager,
    RoleManager<IdentityRole> roleManager)
{
    public async Task SeedAsync()
    {
        const string adminRole = "Admin";
        if (!await roleManager.RoleExistsAsync(adminRole))
        {
            var roleResult = await roleManager.CreateAsync(new IdentityRole(adminRole));
            if (!roleResult.Succeeded)
                throw new InvalidOperationException($"Role creation failed: {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");
        }

        const string adminEmail = "admin@ecommerce.local";
        if (await userManager.FindByEmailAsync(adminEmail) is not null)
            return;

        var adminUser = new User
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,
            FirstName = "Omar",
            LastName = "Hassan",
            Address = new Address
            {
                Street = "14 Nile Corniche",
                City = "Giza",
                State = "Giza",
                ZipCode = "12511",
                Country = "Egypt"
            }
        };

        var createResult = await userManager.CreateAsync(adminUser, "ChangeMe@123");
        if (!createResult.Succeeded)
            throw new InvalidOperationException($"User creation failed: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");

        var addRoleResult = await userManager.AddToRoleAsync(adminUser, adminRole);
        if (!addRoleResult.Succeeded)
            throw new InvalidOperationException($"Role assignment failed: {string.Join(", ", addRoleResult.Errors.Select(e => e.Description))}");
    }
}
