using System.Security.Claims;

namespace E_Commerce.Application.Identity;

public interface IAuthService
{
    Task<UserDto?> LoginAsync(LoginDto loginDto);

    Task<UserDto> RegisterAsync(RegisterDto registerDto);

    Task<bool> EmailExistsAsync(string email);

    Task<UserDto?> GetCurrentUserAsync(ClaimsPrincipal principal);

    Task<AddressDto?> GetAddressAsync(ClaimsPrincipal principal);

    Task<AddressDto> UpdateAddressAsync(ClaimsPrincipal principal, AddressDto addressDto);
}
