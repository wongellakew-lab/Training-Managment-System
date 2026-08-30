using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using TmsApi.Domain.Entities;
using TmsApi.Infrastructure.Identity;
using TmsApi.Infrastructure.Persistence;
using TmsApi.Infrastructure.Services;

namespace TmsApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<TmsUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly TmsDbContext _dbContext;
    private readonly TokenService _tokenService;

    public AuthController(
        UserManager<TmsUser> userManager,
        RoleManager<IdentityRole> roleManager,
        TmsDbContext dbContext,
        TokenService tokenService)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _dbContext = dbContext;
        _tokenService = tokenService;
    }

    public record RegisterStudentRequest(
        string Email,
        string Password,
        string FirstName,
        string LastName,
        string? RegistrationNumber = null);

    public record RegisterInstructorRequest(
        string Email,
        string Password,
        string FirstName,
        string LastName,
        string? Department = null,
        string? EmployeeNumber = null);

    public record LegacyRegisterRequest(
        string Email,
        string Password,
        string FirstName,
        string LastName,
        string? Role = null);

    [HttpPost("register-student")]
    public async Task<IActionResult> RegisterStudent([FromBody] RegisterStudentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { detail = "Email and password are required." });
        }

        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
        {
            return Ok(new { message = "Registration request received." });
        }

        await using var transaction = await _dbContext.Database.BeginTransactionAsync();
        try
        {
            var user = new TmsUser
            {
                UserName = request.Email,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName
            };

            var userResult = await _userManager.CreateAsync(user, request.Password);
            if (!userResult.Succeeded)
            {
                await transaction.RollbackAsync();
                return BadRequest(new { errors = userResult.Errors.Select(e => e.Description) });
            }

            if (!await _roleManager.RoleExistsAsync("Student"))
            {
                var roleResult = await _roleManager.CreateAsync(new IdentityRole("Student"));
                if (!roleResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return StatusCode(500, new { errors = roleResult.Errors.Select(e => e.Description) });
                }
            }

            var addRoleResult = await _userManager.AddToRoleAsync(user, "Student");
            if (!addRoleResult.Succeeded)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { errors = addRoleResult.Errors.Select(e => e.Description) });
            }

            var regNumber = !string.IsNullOrWhiteSpace(request.RegistrationNumber)
                ? request.RegistrationNumber
                : $"STU-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}";

            var student = new Student
            {
                RegistrationNumber = regNumber,
                Name = $"{request.FirstName} {request.LastName}".Trim(),
                UserId = user.Id,
                IsActive = true
            };

            _dbContext.Students.Add(student);
            await _dbContext.SaveChangesAsync();

            await transaction.CommitAsync();

            return Ok(new
            {
                message = "Student registration successful.",
                userId = user.Id,
                studentId = student.Id,
                role = "Student"
            });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return StatusCode(500, new { detail = "An error occurred during student registration.", error = ex.Message });
        }
    }

    [HttpPost("register-instructor")]
    public async Task<IActionResult> RegisterInstructor([FromBody] RegisterInstructorRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { detail = "Email and password are required." });
        }

        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
        {
            return Ok(new { message = "Registration request received." });
        }

        await using var transaction = await _dbContext.Database.BeginTransactionAsync();
        try
        {
            var user = new TmsUser
            {
                UserName = request.Email,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Department = request.Department
            };

            var userResult = await _userManager.CreateAsync(user, request.Password);
            if (!userResult.Succeeded)
            {
                await transaction.RollbackAsync();
                return BadRequest(new { errors = userResult.Errors.Select(e => e.Description) });
            }

            if (!await _roleManager.RoleExistsAsync("Instructor"))
            {
                var roleResult = await _roleManager.CreateAsync(new IdentityRole("Instructor"));
                if (!roleResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return StatusCode(500, new { errors = roleResult.Errors.Select(e => e.Description) });
                }
            }

            var addRoleResult = await _userManager.AddToRoleAsync(user, "Instructor");
            if (!addRoleResult.Succeeded)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { errors = addRoleResult.Errors.Select(e => e.Description) });
            }

            var empNumber = !string.IsNullOrWhiteSpace(request.EmployeeNumber)
                ? request.EmployeeNumber
                : $"INS-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}";

            var instructor = new Instructor
            {
                EmployeeNumber = empNumber,
                Name = $"{request.FirstName} {request.LastName}".Trim(),
                Department = request.Department,
                UserId = user.Id,
                IsActive = true
            };

            _dbContext.Instructors.Add(instructor);
            await _dbContext.SaveChangesAsync();

            await transaction.CommitAsync();

            return Ok(new
            {
                message = "Instructor registration successful.",
                userId = user.Id,
                instructorId = instructor.Id,
                role = "Instructor"
            });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return StatusCode(500, new { detail = "An error occurred during instructor registration.", error = ex.Message });
        }
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] LegacyRegisterRequest request)
    {
        if (string.Equals(request.Role, "Instructor", StringComparison.OrdinalIgnoreCase))
        {
            return await RegisterInstructor(new RegisterInstructorRequest(
                request.Email,
                request.Password,
                request.FirstName,
                request.LastName));
        }

        // Default to student registration (prevent client spoofing Admin or arbitrary roles)
        return await RegisterStudent(new RegisterStudentRequest(
            request.Email,
            request.Password,
            request.FirstName,
            request.LastName));
    }

    public record LoginRequest(string Email, string Password);

    [EnableRateLimiting("AuthLimiter")]
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        [FromServices] IWebHostEnvironment env)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            return Unauthorized(new { detail = "Invalid credentials." });
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            return StatusCode(423, new { detail = "Account locked due to multiple failed login attempts. Try again in 15 minutes." });
        }

        var validPassword = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!validPassword)
        {
            await _userManager.AccessFailedAsync(user);
            return Unauthorized(new { detail = "Invalid credentials." });
        }

        // Reset failed attempt counter on successful login
        await _userManager.ResetAccessFailedCountAsync(user);

        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = _tokenService.GenerateJwt(user, roles);

        // Issue initial Refresh Token
        var refreshToken = new RefreshToken
        {
            Token = Guid.NewGuid().ToString("N"),
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsUsed = false,
            IsRevoked = false
        };

        _dbContext.RefreshTokens.Add(refreshToken);
        await _dbContext.SaveChangesAsync();

        var student = await _dbContext.Students.AsNoTracking().FirstOrDefaultAsync(s => s.UserId == user.Id);
        var instructor = await _dbContext.Instructors.AsNoTracking().FirstOrDefaultAsync(i => i.UserId == user.Id);

        Response.Cookies.Append("tms_auth", accessToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = !env.IsDevelopment(),
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddMinutes(15)
        });

        return Ok(new
        {
            accessToken,
            refreshToken = refreshToken.Token,
            userId = user.Id,
            email = user.Email,
            firstName = user.FirstName,
            lastName = user.LastName,
            displayName = $"{user.FirstName} {user.LastName}".Trim(),
            roles,
            studentId = student?.Id,
            instructorId = instructor?.Id
        });
    }

    public record RefreshRequest(string RefreshToken);

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
    {
        var storedToken = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken);

        if (storedToken == null)
        {
            return Unauthorized(new { detail = "Invalid refresh token." });
        }

        // Theft Detection: If an ALREADY-USED token is submitted, revoke ALL tokens for this user!
        if (storedToken.IsUsed)
        {
            var userTokens = await _dbContext.RefreshTokens
                .Where(rt => rt.UserId == storedToken.UserId)
                .ToListAsync();

            foreach (var t in userTokens)
            {
                t.IsRevoked = true;
            }

            await _dbContext.SaveChangesAsync();
            return Unauthorized(new { detail = "Token theft detected. All user sessions revoked." });
        }

        if (storedToken.IsRevoked || storedToken.ExpiresAt < DateTime.UtcNow)
        {
            return Unauthorized(new { detail = "Refresh token expired or revoked." });
        }

        // Mark current token as used
        storedToken.IsUsed = true;

        // Issue brand-new Refresh Token pair
        var newRefreshToken = new RefreshToken
        {
            Token = Guid.NewGuid().ToString("N"),
            UserId = storedToken.UserId,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsUsed = false,
            IsRevoked = false
        };

        _dbContext.RefreshTokens.Add(newRefreshToken);
        await _dbContext.SaveChangesAsync();

        var user = await _userManager.FindByIdAsync(storedToken.UserId);
        if (user == null)
        {
            return Unauthorized(new { detail = "User not found." });
        }

        var roles = await _userManager.GetRolesAsync(user);
        var newAccessToken = _tokenService.GenerateJwt(user, roles);

        return Ok(new
        {
            accessToken = newAccessToken,
            refreshToken = newRefreshToken.Token
        });
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        TmsUser? user = null;

        if (!string.IsNullOrEmpty(userId))
        {
            user = await _userManager.FindByIdAsync(userId);
        }

        if (user == null)
        {
            return Unauthorized(new { detail = "Session expired or missing authentication." });
        }

        var roles = await _userManager.GetRolesAsync(user);
        var student = await _dbContext.Students.AsNoTracking().FirstOrDefaultAsync(s => s.UserId == user.Id);
        var instructor = await _dbContext.Instructors.AsNoTracking().FirstOrDefaultAsync(i => i.UserId == user.Id);

        return Ok(new
        {
            userId = user.Id,
            email = user.Email,
            firstName = user.FirstName,
            lastName = user.LastName,
            displayName = $"{user.FirstName} {user.LastName}".Trim(),
            roles,
            studentId = student?.Id,
            instructorId = instructor?.Id
        });
    }
}


