using System.ComponentModel.DataAnnotations;

namespace School.API.Models.DTO.AuthDTOs
{
  public class SignInDTO
  {
    [Required]
    public string UserName { get; set; }

    [MinLength(6)]
    public string Password { get; set; }
  }
}
