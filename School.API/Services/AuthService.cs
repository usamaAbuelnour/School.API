using Azure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using School.API.Data;
using School.API.Data.Entities;
using School.API.Models.DTO.AuthDTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace School.API.Services
{
  public class AuthService(UserManager<IdentityUser> userManager, SchoolAuthDbContext authDbContext, IConfiguration config, IHttpContextAccessor httpContextAccessor)
  {
    private readonly UserManager<IdentityUser> _userManager = userManager;

    private readonly SchoolAuthDbContext _authDbContext = authDbContext;

    private readonly IConfiguration _config = config;

    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public async Task<SignUpResult> SignUpAsync(SignUpDTO signUpDTO, bool isAdmin = false)
    {
      var userToCreate = new IdentityUser { UserName = signUpDTO.UserName, Email = signUpDTO.Email };

      var userCreateResult = await _userManager.CreateAsync(userToCreate, signUpDTO.Password);

      string[] roles = isAdmin ? ["Admin"] : ["User"];

      if (!userCreateResult.Succeeded)
        return new SignUpResult() { Errors = userCreateResult.Errors };

      var roleAddResult = await _userManager.AddToRolesAsync(userToCreate, roles);

      if (!roleAddResult.Succeeded)
        return new SignUpResult() { Errors = roleAddResult.Errors };





      var rawRefreshToken = GenerateRefreshToken();

      var tokenEntity = new RefreshToken
      {
        UserId = userToCreate.Id,
        TokenHash = HashToken(rawRefreshToken),
        ExpiresAt = DateTime.UtcNow.AddDays(14)
      };
      await _authDbContext.RefreshTokens.AddAsync(tokenEntity);
      await _authDbContext.SaveChangesAsync();

      _httpContextAccessor.HttpContext?.Response.Cookies.Append("refreshToken", rawRefreshToken, new CookieOptions
      {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Expires = tokenEntity.ExpiresAt
      });

      return new SignUpResult { Succeeded = true, AccessToken = GenerateJWTToken(userToCreate, roles) };
    }


    public async Task<SignInResult> SignInAsync(SignInDTO signInDTO)
    {
      var user = await _userManager.FindByNameAsync(signInDTO.UserName);

      if (user is null) return new SignInResult();

      if (!await _userManager.CheckPasswordAsync(user, signInDTO.Password)) return new SignInResult();

      var roles = await _userManager.GetRolesAsync(user);


      var rawRefreshToken = GenerateRefreshToken();

      var tokenEntity = new RefreshToken
      {
        UserId = user.Id,
        TokenHash = HashToken(rawRefreshToken),
        ExpiresAt = DateTime.UtcNow.AddDays(14)
      };
      await _authDbContext.RefreshTokens.AddAsync(tokenEntity);
      await _authDbContext.SaveChangesAsync();

      _httpContextAccessor.HttpContext?.Response.Cookies.Append("refreshToken", rawRefreshToken, new CookieOptions
      {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Expires = tokenEntity.ExpiresAt
      });


      return new SignInResult() { Succeeded = true, Roles = roles, AccessToken = GenerateJWTToken(user, roles) };
    }


    public async Task<SignInResult?> RefreshTokenAsync()
    {
      var refreshToken = _httpContextAccessor.HttpContext?.Request.Cookies["refreshToken"];

      if (string.IsNullOrEmpty(refreshToken))
        return null;

      var hashedToken = HashToken(refreshToken);

      var tokenEntity = await _authDbContext.RefreshTokens
          .Include(rt => rt.User)
          .FirstOrDefaultAsync(rt => rt.TokenHash == hashedToken);

      if (tokenEntity == null || tokenEntity.ExpiresAt < DateTime.UtcNow)
        return null;

      var user = tokenEntity.User;
      var roles = await _userManager.GetRolesAsync(user);


      var newRawRefreshToken = GenerateRefreshToken();
      tokenEntity.TokenHash = HashToken(newRawRefreshToken);
      tokenEntity.ExpiresAt = DateTime.UtcNow.AddDays(14);
      await _authDbContext.SaveChangesAsync();


      _httpContextAccessor.HttpContext?.Response.Cookies.Append("refreshToken", newRawRefreshToken, new CookieOptions
      {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Expires = tokenEntity.ExpiresAt
      });

      return new SignInResult
      {
        Succeeded = true,
        Roles = roles,
        AccessToken = GenerateJWTToken(user, roles)
      };
    }


    public async Task<bool> LogoutAsync()
    {
      var refreshToken = _httpContextAccessor.HttpContext?.Request.Cookies["refreshToken"];
      if (string.IsNullOrEmpty(refreshToken))
        return false;

      var hashedToken = HashToken(refreshToken);

      var tokenEntity = await _authDbContext.RefreshTokens
          .FirstOrDefaultAsync(rt => rt.TokenHash == hashedToken);

      if (tokenEntity != null)
      {
        _authDbContext.RefreshTokens.Remove(tokenEntity);
        await _authDbContext.SaveChangesAsync();
      }

      _httpContextAccessor.HttpContext?.Response.Cookies.Delete("refreshToken");

      return true;
    }



    private string GenerateJWTToken(IdentityUser user, IEnumerable<string> roles)
    {

      List<Claim> claims =
        [
          new (ClaimTypes.Name, user.UserName!),
          new (ClaimTypes.Email, user.UserName!)
        ];

      claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

      var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:Key"]!));

      var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

      var token = new JwtSecurityToken
        (
          claims: claims,
          expires: DateTime.UtcNow.AddSeconds(30),
          signingCredentials: credentials
        );

      return new JwtSecurityTokenHandler().WriteToken(token);

    }

    private string GenerateRefreshToken()
    {
      var randomBytes = new byte[64];
      using var rng = RandomNumberGenerator.Create();
      rng.GetBytes(randomBytes);
      return Convert.ToBase64String(randomBytes);
    }

    private string HashToken(string token)
    {
      var bytes = Encoding.UTF8.GetBytes(token);
      var hash = SHA256.HashData(bytes);
      return Convert.ToBase64String(hash);
    }
  }
}
