using System.ComponentModel.DataAnnotations;

namespace School.API.Models.DTO.AuthDTOs
{
  public class SignUpDTO
  {
    public string UserName { get; set; }
    public string Email { get; set; }

    public string Password { get; set; }

    [Compare(nameof(Password))]
    public string ConfirmPassword { get; set; }
  }
}
