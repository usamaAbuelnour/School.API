namespace School.API.Services
{
  public class SignInResult
  {
    public bool Succeeded { get; set; }
    public IEnumerable<string> Roles { get; set; }
    public string? AccessToken { get; set; }
  }
}
