using TwoFactorAuthMvc.Models;

namespace TwoFactorAuthMvc.Services;

public interface IUserStore
{
    AppUser? ValidateCredentials(string userName, string password);
    AppUser? FindByUserName(string userName);
    void Save(AppUser user);
}
