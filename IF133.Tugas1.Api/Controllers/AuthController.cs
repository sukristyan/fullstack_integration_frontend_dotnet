using IF133.Tugas1.Api.Data;
using IF133.Tugas1.Api.Dtos;
using IF133.Tugas1.Api.Entities;
using IF133.Tugas1.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IF133.Tugas1.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly TokenService _tokenService;
    private readonly IPasswordHasher<User> _hasher;
    private readonly ILogger<AuthController> _logger;

    public AuthController(AppDbContext context, TokenService tokenService, IPasswordHasher<User> hasher, ILogger<AuthController> logger)
    {
        _context = context;
        _tokenService = tokenService;
        _hasher = hasher;
        _logger = logger;
    }

    // POST /api/auth/login
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto request)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);

        // Pesan sama untuk "user tidak ada" dan "password salah" supaya username tidak bisa ditebak.
        // Password dan token tidak pernah dicatat di log.
        if (user == null ||
            _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning("Login gagal untuk username {Username}", request.Username);
            return Problem(statusCode: StatusCodes.Status401Unauthorized,
                title: "Login gagal.", detail: "Username atau password salah.");
        }

        var (token, expires) = _tokenService.CreateToken(user);
        _logger.LogInformation("Login berhasil untuk user {Username} dengan role {Role}", user.Username, user.Role);

        return new LoginResponseDto
        {
            AccessToken = token,
            ExpiresAtUtc = expires,
            Username = user.Username,
            Role = user.Role
        };
    }
}
