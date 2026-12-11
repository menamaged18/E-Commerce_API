using Microsoft.AspNetCore.Identity;

namespace E_Commerce.Domain.Identity;

public class User : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public Address? Address { get; set; }
}
