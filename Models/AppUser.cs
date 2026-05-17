namespace TwoFactorAuthMvc.Models;

public class AppUser
{
    public string UserName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? TwoFactorSecret { get; set; }
    public bool TwoFactorEnabled { get; set; }
}
