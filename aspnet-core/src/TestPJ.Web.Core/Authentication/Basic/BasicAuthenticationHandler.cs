using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Abp.Runtime.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TestPJ.Authorization.Users;

namespace TestPJ.Authentication.Basic
{
    public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly UserManager<User> _userManager;

        private static readonly HashSet<string> AllowedRoles = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Admin"
        };

        public BasicAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            ISystemClock clock,
            UserManager<User> userManager
        ) : base(options, logger, encoder, clock)
        {
            _userManager = userManager;
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.ContainsKey("Authorization"))
            {
                Context.Items["auth_failure"] = "missing_header";
                return AuthenticateResult.Fail("missing header");
            }

            var authHeader = Request.Headers["Authorization"].ToString();

            if (!authHeader.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
            {
                Context.Items["auth_failure"] = "invalid_scheme";
                return AuthenticateResult.Fail("invalid scheme");
            }

            try
            {
                var base64 = authHeader.Substring("Basic ".Length).Trim();
                var credentialString = Encoding.UTF8.GetString(Convert.FromBase64String(base64));

                var separatorIndex = credentialString.IndexOf(':');
                if (separatorIndex < 0)
                {
                    Context.Items["auth_failure"] = "invalid_format";
                    return AuthenticateResult.Fail("invalid format");
                }

                var username = credentialString.Substring(0, separatorIndex);
                var password = credentialString.Substring(separatorIndex + 1);

                var user = await _userManager.FindByNameAsync(username);
                if (user == null)
                {
                    Context.Items["auth_failure"] = "not_found";
                    return AuthenticateResult.Fail("not found");
                }

                if (!user.IsActive)
                {
                    Context.Items["auth_failure"] = "user_inactive";
                    return AuthenticateResult.Fail("user inactive");
                }

                var validPassword = await _userManager.CheckPasswordAsync(user, password);
                if (!validPassword)
                {
                    Context.Items["auth_failure"] = "invalid_credentials";
                    return AuthenticateResult.Fail("invalid credentials");
                }

                var userRoles = await _userManager.GetRolesAsync(user);
                var hasAllowedRole = userRoles.Any(r => AllowedRoles.Contains(r));

                var claims = new List<Claim>
                {
                    new Claim(AbpClaimTypes.UserId, user.Id.ToString()),
                    new Claim(AbpClaimTypes.UserName, user.UserName),
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
                };

                if (user.TenantId.HasValue)
                    claims.Add(new Claim(AbpClaimTypes.TenantId, user.TenantId.Value.ToString()));

                foreach (var role in userRoles)
                    claims.Add(new Claim(ClaimTypes.Role, role));

                var identity = new ClaimsIdentity(claims, Scheme.Name);
                var principal = new ClaimsPrincipal(identity);
                var ticket = new AuthenticationTicket(principal, Scheme.Name);

                return AuthenticateResult.Success(ticket);
            }
            catch
            {
                Context.Items["auth_failure"] = "invalid_header";
                return AuthenticateResult.Fail("invalid header");
            }
        }

        protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
        {

            await HandleAuthenticateOnceAsync();

            var failure = Context.Items.TryGetValue("auth_failure", out var val)
                          ? val?.ToString()
                          : null;

            //Logger.LogWarning("Challenge called. Failure: '{Failure}'", failure ?? "NULL");

            Response.ContentType = "application/json";

            switch (failure)
            {
                case "user_inactive":
                    Response.StatusCode = 403;
                    await Response.WriteAsJsonAsync(new { message = "user is inactive" });
                    break;
                case "miss_header":
                    Response.StatusCode = 403;
                    await Response.WriteAsJsonAsync(new { message = "miss header" });
                    break;
                case "invalid_credentials":
                    Response.StatusCode = 401;
                    await Response.WriteAsJsonAsync(new { message = "invalid credentials" });
                    break;
                case "not_found":
                    Response.StatusCode = 401;
                    await Response.WriteAsJsonAsync(new { message = "not found user" });
                    break;
                default:
                    Response.StatusCode = 401;
                    await Response.WriteAsJsonAsync(new { message = "invalid username or password" });
                    break;
            }
        }

        protected override Task HandleForbiddenAsync(AuthenticationProperties properties)
        {
            Response.StatusCode = 403;
            Response.ContentType = "application/json";
            return Response.WriteAsync("{\"message\": \"You do not have permission to access this resource\"}");
        }
    }
}