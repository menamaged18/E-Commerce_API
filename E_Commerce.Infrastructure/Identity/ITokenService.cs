using E_Commerce.Domain.Identity;

namespace E_Commerce.Infrastructure.Identity;

public interface ITokenService
{
    Task<string> GenerateTokenAsync(User user);
}
