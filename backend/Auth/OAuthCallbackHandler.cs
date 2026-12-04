using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Identity;

namespace Backend.Auth;

/// <summary>
/// Shared OnTicketReceived handler for Google and GitHub OAuth.
/// Runs after the provider validates the user and before the cookie is issued.
/// Implements link-by-verified-email: if an account exists for the email,
/// attach the external login to it. Otherwise create a new account.
/// </summary>
public static class OAuthCallbackHandler
{
    public static async Task HandleAsync(TicketReceivedContext ctx)
    {
        var userManager   = ctx.HttpContext.RequestServices.GetRequiredService<UserManager<IdentityUser>>();
        var signInManager = ctx.HttpContext.RequestServices.GetRequiredService<SignInManager<IdentityUser>>();
        var config        = ctx.HttpContext.RequestServices.GetRequiredService<IConfiguration>();
        var frontendBase  = config["Frontend:BaseUrl"] ?? "http://localhost:5173";

        var email = ctx.Principal?.FindFirstValue(ClaimTypes.Email);
        if (email is null)
        {
            ctx.Response.Redirect($"{frontendBase}/auth/login?error=no_email");
            ctx.HandleResponse();
            return;
        }

        var provider    = ctx.Scheme.Name;
        var providerKey = ctx.Principal?.FindFirstValue(ClaimTypes.NameIdentifier) ?? email;

        // Check if this external login is already linked to an account
        var existingUser = await userManager.FindByLoginAsync(provider, providerKey);
        if (existingUser is not null)
        {
            await signInManager.SignInAsync(existingUser, isPersistent: true);
            ctx.Response.Redirect(GetReturnUrl(ctx.Properties, frontendBase));
            ctx.HandleResponse();
            return;
        }

        // Link-by-verified-email: find or create account
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var createResult = await userManager.CreateAsync(user);
            if (!createResult.Succeeded)
            {
                ctx.Response.Redirect($"{frontendBase}/auth/login?error=account_creation_failed");
                ctx.HandleResponse();
                return;
            }
        }

        var loginInfo  = new UserLoginInfo(provider, providerKey, provider);
        var addResult  = await userManager.AddLoginAsync(user, loginInfo);
        if (!addResult.Succeeded)
        {
            ctx.Response.Redirect($"{frontendBase}/auth/login?error=login_link_failed");
            ctx.HandleResponse();
            return;
        }

        await signInManager.SignInAsync(user, isPersistent: true);
        ctx.Response.Redirect(GetReturnUrl(ctx.Properties, frontendBase));
        ctx.HandleResponse();
    }

    private static string GetReturnUrl(AuthenticationProperties? props, string frontendBase)
    {
        string? url = null;
        props?.Items.TryGetValue("returnUrl", out url);
        if (!string.IsNullOrEmpty(url) && url.StartsWith('/'))
            return $"{frontendBase}{url}";
        return frontendBase;
    }
}
