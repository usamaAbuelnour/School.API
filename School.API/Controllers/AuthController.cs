using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.API.Models.DTO.AuthDTOs;
using School.API.Services;

namespace School.API.Controllers
{
  [Route("api/v1/[controller]")]
  [ApiController]
  public class AuthController(AuthService authService) : ControllerBase
  {
    private readonly AuthService _authService = authService;

    [HttpPost("signup")]
    public async Task<IActionResult> SignUp(SignUpDTO signUpDTO)
    {
      var userCreateResult = await _authService.SignUpAsync(signUpDTO);

      if (!userCreateResult.Succeeded)
        return BadRequest(userCreateResult.Errors);

      return Ok(new { Message = "SignUp successful", userCreateResult.AccessToken });
    }

    [HttpPost("signin")]

    public async Task<IActionResult> SignIn(SignInDTO signInDTO)
    {
      var userSignInResult = await _authService.SignInAsync(signInDTO);

      if (!userSignInResult.Succeeded) return BadRequest("Invalid username or password");

      if (!userSignInResult.Roles.Contains("User"))
        return StatusCode(StatusCodes.Status403Forbidden, "Users only");

      return Ok(new { Message = "SignIn successful", userSignInResult.AccessToken });
    }




    [HttpPost("admin/signup")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> AdminSignUp(SignUpDTO signUpDTO)
    {
      var adminCreateResult = await _authService.SignUpAsync(signUpDTO, true);

      if (!adminCreateResult.Succeeded)
        return BadRequest(adminCreateResult.Errors);

      return Ok(new { Message = "Admin created successfully", adminCreateResult.AccessToken });
    }


    [HttpPost("admin/signin")]
    public async Task<IActionResult> AdminSignIn(SignInDTO signInDTO)
    {
      var adminSignInResult = await _authService.SignInAsync(signInDTO);

      if (!adminSignInResult.Succeeded) return BadRequest("Invalid username or password");

      if (!adminSignInResult.Roles.Contains("SuperAdmin") && !adminSignInResult.Roles.Contains("Admin"))
        return StatusCode(StatusCodes.Status403Forbidden, "Admins only");

      return Ok(new { Message = "SignIn successful", adminSignInResult.AccessToken });
    }


    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh()
    {
      var result = await _authService.RefreshTokenAsync();
      if (result == null)
        return Unauthorized(new { Message = "Refresh token is invalid or expired. Please login again." });

      return Ok(new { Message = "access token refreshed successfully", result.AccessToken });
    }


    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
      var success = await _authService.LogoutAsync();
      if (!success) return BadRequest("No refresh token found.");

      return Ok(new { Message = "Logged out successfully." });
    }



  }
}
