using System.ComponentModel.DataAnnotations;

namespace TwoFactorAuthMvc.Models;

public class SetupTwoFactorViewModel
{
    public string UserName { get; set; } = string.Empty;
    public string ManualEntryKey { get; set; } = string.Empty;
    public string AuthenticatorUri { get; set; } = string.Empty;
    public string QrCodeUrl { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Authenticator code")]
    [StringLength(6, MinimumLength = 6, ErrorMessage = "Enter the 6 digit code.")]
    public string Code { get; set; } = string.Empty;
}
