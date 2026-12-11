using System.Security.Claims;
using E_Commerce.Application.Identity;
using E_Commerce.Domain.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly ITokenService _tokenService;
    private readonly AppDbContext _context;

    public AuthService(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        ITokenService tokenService,
        AppDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _context = context;
    }

    public async Task<UserDto?> LoginAsync(LoginDto loginDto)
    {
        var user = await _userManager.FindByEmailAsync(loginDto.Email);
        if (user is null)
        {
            return null;
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);
        if (!result.Succeeded)
        {
            return null;
        }

        return await CreateUserDtoAsync(user);
    }

    public async Task<UserDto> RegisterAsync(RegisterDto registerDto)
    {
        if (await EmailExistsAsync(registerDto.Email))
        {
            throw new InvalidOperationException("Email is already registered.");
        }

        var user = new User
        {
            UserName = registerDto.Email,
            Email = registerDto.Email,
            FirstName = registerDto.FirstName,
            LastName = registerDto.LastName
        };

        var result = await _userManager.CreateAsync(user, registerDto.Password);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
        }

        return await CreateUserDtoAsync(user);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _userManager.FindByEmailAsync(email) is not null;
    }

    public async Task<UserDto?> GetCurrentUserAsync(ClaimsPrincipal principal)
    {
        var user = await FindUserAsync(principal);
        return user is null ? null : await CreateUserDtoAsync(user);
    }

    public async Task<AddressDto?> GetAddressAsync(ClaimsPrincipal principal)
    {
        var user = await FindUserWithAddressAsync(principal);
        return user?.Address is null ? null : MapAddress(user.Address);
    }

    public async Task<AddressDto> UpdateAddressAsync(ClaimsPrincipal principal, AddressDto addressDto)
    {
        var user = await FindUserWithAddressAsync(principal);
        if (user is null)
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }

        if (user.Address is null)
        {
            user.Address = new Address { UserId = user.Id };
        }

        user.Address.FirstName = addressDto.FirstName;
        user.Address.LastName = addressDto.LastName;
        user.Address.Street = addressDto.Street;
        user.Address.City = addressDto.City;
        user.Address.State = addressDto.State;
        user.Address.ZipCode = addressDto.ZipCode;
        user.Address.Country = addressDto.Country;

        await _context.SaveChangesAsync();
        return MapAddress(user.Address);
    }

    private async Task<UserDto> CreateUserDtoAsync(User user)
    {
        return new UserDto
        {
            Email = user.Email ?? string.Empty,
            DisplayName = $"{user.FirstName} {user.LastName}".Trim(),
            Token = await _tokenService.GenerateTokenAsync(user)
        };
    }

    private async Task<User?> FindUserAsync(ClaimsPrincipal principal)
    {
        var email = principal.FindFirstValue(ClaimTypes.Email)
            ?? principal.FindFirstValue("email")
            ?? principal.FindFirstValue("preferred_username");

        if (!string.IsNullOrWhiteSpace(email))
        {
            return await _userManager.FindByEmailAsync(email);
        }

        var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue("sub");

        return string.IsNullOrWhiteSpace(userId)
            ? null
            : await _userManager.FindByIdAsync(userId);
    }

    private async Task<User?> FindUserWithAddressAsync(ClaimsPrincipal principal)
    {
        var email = principal.FindFirstValue(ClaimTypes.Email)
            ?? principal.FindFirstValue("email")
            ?? principal.FindFirstValue("preferred_username");

        if (!string.IsNullOrWhiteSpace(email))
        {
            return await _userManager.Users.Include(user => user.Address)
                .FirstOrDefaultAsync(user => user.Email == email);
        }

        var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue("sub");

        return string.IsNullOrWhiteSpace(userId)
            ? null
            : await _userManager.Users.Include(user => user.Address)
                .FirstOrDefaultAsync(user => user.Id == userId);
    }

    private static AddressDto MapAddress(Address address)
    {
        return new AddressDto
        {
            FirstName = address.FirstName,
            LastName = address.LastName,
            Street = address.Street,
            City = address.City,
            State = address.State,
            ZipCode = address.ZipCode,
            Country = address.Country
        };
    }
}
