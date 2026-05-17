using System.ComponentModel.DataAnnotations;

namespace TwoFactorAuthMvc.Models;

public class VerifyTwoFactorViewModel
{
    public string UserName { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Authenticator code")]
    [StringLength(6, MinimumLength = 6, ErrorMessage = "Enter the 6 digit code.")]
    public string Code { get; set; } = string.Empty;
}
