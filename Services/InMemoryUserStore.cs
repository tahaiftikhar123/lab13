using System.Collections.Concurrent;
using TwoFactorAuthMvc.Models;

namespace TwoFactorAuthMvc.Services;

public class InMemoryUserStore : IUserStore
{
    private readonly ConcurrentDictionary<string, AppUser> _users = new(StringComparer.OrdinalIgnoreCase);

    public InMemoryUserStore()
    {
        _users["admin"] = new AppUser
        {
            UserName = "admin",
            DisplayName = "Administrator",
            Password = "Password@123"
        };
    }

    public AppUser? ValidateCredentials(string userName, string password)
    {
        var user = FindByUserName(userName);
        return user is not null && user.Password == password ? user : null;
    }

    public AppUser? FindByUserName(string userName)
    {
        return _users.TryGetValue(userName, out var user) ? user : null;
    }

    public void Save(AppUser user)
    {
        _users[user.UserName] = user;
    }
}
