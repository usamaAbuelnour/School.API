using Microsoft.AspNetCore.Identity;

namespace School.API.Services
{
  public class SignUpResult
  {
    public bool Succeeded { get; set; }
    public string? AccessToken { get; set; }
    public IEnumerable<IdentityError> Errors { get; set; }
  }
}
