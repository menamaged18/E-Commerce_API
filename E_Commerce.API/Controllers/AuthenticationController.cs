using E_Commerce.Application.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthenticationController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthenticationController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
    {
        var user = await _authService.LoginAsync(loginDto);
        return user is null ? Unauthorized("Invalid email or password.") : Ok(user);
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
    {
        try
        {
            return Ok(await _authService.RegisterAsync(registerDto));
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpGet("emailexists")]
    public async Task<ActionResult<bool>> EmailExists([FromQuery] string email)
    {
        return Ok(await _authService.EmailExistsAsync(email));
    }

    [Authorize]
    [HttpGet("currentuser")]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        var user = await _authService.GetCurrentUserAsync(User);
        return user is null ? Unauthorized() : Ok(user);
    }

    [Authorize]
    [HttpGet("address")]
    public async Task<ActionResult<AddressDto>> GetAddress()
    {
        var address = await _authService.GetAddressAsync(User);
        return address is null ? NotFound() : Ok(address);
    }

    [Authorize]
    [HttpPut("address")]
    public async Task<ActionResult<AddressDto>> UpdateAddress(AddressDto addressDto)
    {
        try
        {
            return Ok(await _authService.UpdateAddressAsync(User, addressDto));
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }
}
