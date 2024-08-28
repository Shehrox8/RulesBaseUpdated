using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using System.Threading.Tasks;

public class PersistentAuthenticationStateProvider : AuthenticationStateProvider
{
    private readonly IHttpContextAccessor httpContextAccessor;

    public PersistentAuthenticationStateProvider(IHttpContextAccessor httpContextAccessor)
    {
        this.httpContextAccessor = httpContextAccessor;
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var user = httpContextAccessor.HttpContext.User;

        if (user.Identity.IsAuthenticated)
        {
            // Create a ClaimsPrincipal with the authenticated user
            var identity = new ClaimsIdentity(user.Identity);
            var authenticatedUser = new ClaimsPrincipal(identity);

            return Task.FromResult(new AuthenticationState(authenticatedUser));
        }

        return Task.FromResult(new AuthenticationState(new ClaimsPrincipal()));
    }

    public void MarkUserAsAuthenticated(ClaimsPrincipal user)
    {
     //   Csla.ApplicationContext.User = user;
        //  ClaimsPrincipal.Current = principal.ToClaimsPrincipal();
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());

        // No direct method available to update the authentication state
        // Trigger a re-render of the component that uses the authentication state
    }

    public void MarkUserAsLoggedOut()
    {
        // No direct method available to update the authentication state
        // Trigger a re-render of the component that uses the authentication state
    }
}
