using Microsoft.AspNetCore.DataProtection;
using System.Security.Claims;

namespace API
{
    public interface IFormsAuthService
    {
        Task<ClaimsPrincipal?> GetUserFromFormsAuthCookieAsync(HttpContext context);
    }

    public class FormsAuthService : IFormsAuthService
    {
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _accessor;

        public FormsAuthService(IConfiguration config, IHttpContextAccessor accessor)
        {
            _config = config;
            _accessor = accessor;
        }

        public Task<ClaimsPrincipal?> GetUserFromFormsAuthCookieAsync(HttpContext context)
        {
            var cookieName = _config["FormsAuth:CookieName"];
            var appName = _config["FormsAuth:ApplicationName"];
            var sharedKeyLocation = _config["FormsAuth:SharedKeyFileLocation"];

            if (string.IsNullOrEmpty(cookieName) ||
                string.IsNullOrEmpty(appName) ||
                string.IsNullOrEmpty(sharedKeyLocation))
            {
                throw new InvalidOperationException("Forms authentication is not properly configured.");
            }

            if (!context.Request.Cookies.TryGetValue(cookieName, out var cookieValue))
                return Task.FromResult<ClaimsPrincipal?>(null);

            try
            {
                var provider = DataProtectionProvider.Create(new DirectoryInfo(sharedKeyLocation),
                    builder => builder.SetApplicationName(appName));

                var protector = provider.CreateProtector(
                    "Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationMiddleware",
                    cookieName, "v2");

                var ticketFormat = new Microsoft.AspNetCore.Authentication.TicketDataFormat(protector);
                var ticket = ticketFormat.Unprotect(cookieValue);

                return Task.FromResult(ticket?.Principal);
            }
            catch
            {
                // decryption failed or invalid cookie
                return Task.FromResult<ClaimsPrincipal?>(null);
            }
        }
        }
    }
