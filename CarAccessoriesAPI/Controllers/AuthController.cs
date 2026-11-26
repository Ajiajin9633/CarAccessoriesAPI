using CarAccessoriesAPI.DTOs;
using CarAccessoriesAPI.Models;
using CarAccessoriesAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarAccessoriesAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly JwtTokenService _jwtService;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        JwtTokenService jwtService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtService = jwtService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.PhoneNumber) || string.IsNullOrWhiteSpace(dto.Password))
        {
            return BadRequest(new AuthResponseDto(false, "Phone number and password are required.", null, null, null, null));
        }

        var user = await _userManager.FindByNameAsync(dto.PhoneNumber);
        if (user == null || !user.IsActive)
        {
            return Unauthorized(new AuthResponseDto(false, "Invalid phone number or account inactive.", null, null, null, null));
        }

        var checkPassword = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
        if (!checkPassword.Succeeded)
        {
            return Unauthorized(new AuthResponseDto(false, "Invalid credentials.", null, null, null, null));
        }

        var token = _jwtService.GenerateToken(user);
        return Ok(new AuthResponseDto(
            true,
            "Login successful",
            token,
            user.FullName,
            user.PhoneNumber,
            user.Role
        ));
    }

    [HttpGet("staff")]
    public async Task<ActionResult<List<StaffUserDto>>> GetAllStaff()
    {
        var users = await _userManager.Users
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new StaffUserDto(
                u.Id,
                u.FullName,
                u.PhoneNumber ?? "",
                u.Role,
                u.IsActive,
                u.CreatedAt
            ))
            .ToListAsync();

        return Ok(users);
    }

    [HttpPost("staff")]
    public async Task<ActionResult<AuthResponseDto>> CreateStaff([FromBody] CreateStaffDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.PhoneNumber) || string.IsNullOrWhiteSpace(dto.Name))
        {
            return BadRequest(new AuthResponseDto(false, "Name and Phone number are required.", null, null, null, null));
        }

        var cleanPhone = dto.PhoneNumber.Trim();
        var cleanName = dto.Name.Trim();

        var existing = await _userManager.FindByNameAsync(cleanPhone);
        if (existing != null)
        {
            return BadRequest(new AuthResponseDto(false, "A staff member with this phone number already exists.", null, null, null, null));
        }

        var user = new ApplicationUser
        {
            UserName = cleanPhone,
            PhoneNumber = cleanPhone,
            FullName = cleanName,
            Role = string.IsNullOrWhiteSpace(dto.Role) ? "Staff" : dto.Role,
            Email = $"{cleanPhone}@caraccessories.local",
            EmailConfirmed = true,
            PhoneNumberConfirmed = true,
            IsActive = true
        };

        // As requested: "password will be the name and the username will be the phone number"
        var result = await _userManager.CreateAsync(user, cleanName);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            return BadRequest(new AuthResponseDto(false, errors, null, null, null, null));
        }

        await _userManager.AddToRoleAsync(user, user.Role);

        return Ok(new AuthResponseDto(
            true,
            $"Staff '{cleanName}' created successfully with username '{cleanPhone}'.",
            null,
            user.FullName,
            user.PhoneNumber,
            user.Role
        ));
    }

    [HttpPut("staff/{id}/toggle-status")]
    public async Task<IActionResult> ToggleStaffStatus(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound("Staff member not found.");

        user.IsActive = !user.IsActive;
        await _userManager.UpdateAsync(user);

        return Ok(new { success = true, isActive = user.IsActive });
    }
}
