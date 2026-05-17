using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TwoFactorAuthMvc.Models;
using TwoFactorAuthMvc.Services;

namespace TwoFactorAuthMvc.Controllers;

public class AuthController : Controller
{
    private const string PendingUserSessionKey = "Pending2FaUser";
    private const string Issuer = "ASP.NET Core 2FA Microservice";
    private readonly IUserStore _userStore;
    private readonly ITotpService _totpService;

    public AuthController(IUserStore userStore, ITotpService totpService)
    {
        _userStore = userStore;
        _totpService = totpService;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = _userStore.ValidateCredentials(model.UserName, model.Password);
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return View(model);
        }

        HttpContext.Session.SetString(PendingUserSessionKey, user.UserName);

        return user.TwoFactorEnabled
            ? RedirectToAction(nameof(Verify2Fa))
            : RedirectToAction(nameof(Setup2Fa));
    }

    [HttpGet]
    public IActionResult Setup2Fa()
    {
        var user = GetPendingUser();
        if (user is null)
        {
            return RedirectToAction(nameof(Login));
        }

        user.TwoFactorSecret ??= _totpService.GenerateSecret();
        _userStore.Save(user);

        return View(BuildSetupModel(user));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Setup2Fa(SetupTwoFactorViewModel model)
    {
        var user = GetPendingUser();
        if (user is null || string.IsNullOrWhiteSpace(user.TwoFactorSecret))
        {
            return RedirectToAction(nameof(Login));
        }

        if (!ModelState.IsValid)
        {
            return View(BuildSetupModel(user, model.Code));
        }

        if (!_totpService.ValidateCode(user.TwoFactorSecret, model.Code))
        {
            ModelState.AddModelError(nameof(model.Code), "Invalid authenticator code.");
            return View(BuildSetupModel(user, model.Code));
        }

        user.TwoFactorEnabled = true;
        _userStore.Save(user);
        await SignInAsync(user);

        return RedirectToAction(nameof(Dashboard));
    }

    [HttpGet]
    public IActionResult Verify2Fa()
    {
        var user = GetPendingUser();
        if (user is null)
        {
            return RedirectToAction(nameof(Login));
        }

        return View(new VerifyTwoFactorViewModel { UserName = user.UserName });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Verify2Fa(VerifyTwoFactorViewModel model)
    {
        var user = GetPendingUser();
        if (user is null || string.IsNullOrWhiteSpace(user.TwoFactorSecret))
        {
            return RedirectToAction(nameof(Login));
        }

        model.UserName = user.UserName;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!_totpService.ValidateCode(user.TwoFactorSecret, model.Code))
        {
            ModelState.AddModelError(nameof(model.Code), "Invalid authenticator code.");
            return View(model);
        }

        await SignInAsync(user);
        return RedirectToAction(nameof(Dashboard));
    }

    [Authorize]
    public IActionResult Dashboard()
    {
        return View();
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("AppCookie");
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }

    private AppUser? GetPendingUser()
    {
        var userName = HttpContext.Session.GetString(PendingUserSessionKey);
        return string.IsNullOrWhiteSpace(userName) ? null : _userStore.FindByUserName(userName);
    }

    private SetupTwoFactorViewModel BuildSetupModel(AppUser user, string code = "")
    {
        var secret = user.TwoFactorSecret ?? string.Empty;
        var uri = _totpService.BuildAuthenticatorUri(Issuer, user.UserName, secret);

        return new SetupTwoFactorViewModel
        {
            UserName = user.UserName,
            ManualEntryKey = secret,
            AuthenticatorUri = uri,
            QrCodeUrl = $"https://api.qrserver.com/v1/create-qr-code/?size=180x180&data={Uri.EscapeDataString(uri)}",
            Code = code
        };
    }

    private async Task SignInAsync(AppUser user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.GivenName, user.DisplayName),
            new("amr", "pwd"),
            new("amr", "otp")
        };

        var identity = new ClaimsIdentity(claims, "AppCookie");
        await HttpContext.SignInAsync("AppCookie", new ClaimsPrincipal(identity));
        HttpContext.Session.Remove(PendingUserSessionKey);
    }
}
