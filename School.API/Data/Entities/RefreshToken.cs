using Microsoft.AspNetCore.Identity;

namespace School.API.Data.Entities
{
  public class RefreshToken
  {
    public int Id { get; set; }
    public string? TokenHash { get; set; }

    public DateTime ExpiresAt { get; set; }


    public string UserId { get; set; }
    public IdentityUser User { get; set; }
  }
}
