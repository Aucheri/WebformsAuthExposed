using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Owin.Security.Cookies;

namespace WebformsAuthExposed
{
    public class LoginHelper
    {
        public List<Claim> LoginClaims(string username, bool persistCookie, HttpContext ctx)
        {
            var user = Membership.GetUser(username);
            var claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.Name, user.UserName));
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.ProviderUserKey.ToString()));

            if (Roles.Enabled)
            {
                var roles = Roles.GetRolesForUser(user.UserName);
                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationType);
            var principal = new ClaimsPrincipal(identity);

            var location = ConfigurationManager.AppSettings.Get("SharedKeyFileLocation");
            var application_name = ConfigurationManager.AppSettings.Get("ApplicationName");
            var cookie_name = ConfigurationManager.AppSettings.Get("CookieName");
            var domain_name = ConfigurationManager.AppSettings.Get("DomainName");

            // Create data protector used by both apps
            var provider = DataProtectionProvider.Create(new System.IO.DirectoryInfo(location), (builder) =>
            {
                builder.SetApplicationName(application_name);
            });
            var protector = provider.CreateProtector(
                "Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationMiddleware",
                cookie_name,
                "v2");

            // Use data protector to protect ticket
            var ticketFormat = new TicketDataFormat(protector);
            var tkt = new AuthenticationTicket(principal, "Cookies");
            var protectedTkt = ticketFormat.Protect(tkt);

            HttpCookie ck = new HttpCookie(cookie_name, protectedTkt)
            {
                Domain = domain_name,
                Path = "/",
                Expires = DateTime.Now.AddMinutes(60),
                HttpOnly = false
            };

            ctx.Response.Cookies.Add(ck);

            var props = new Microsoft.Owin.Security.AuthenticationProperties
            {
                IsPersistent = persistCookie
            };
            ctx.GetOwinContext().Authentication.SignIn(props, identity);

            return claims;

        }


        public void Logout(HttpContext ctx)
        {
            ctx.GetOwinContext().Authentication.SignOut(CookieAuthenticationDefaults.AuthenticationType);
            FormsAuthentication.SignOut();
            var cookie_name = ConfigurationManager.AppSettings.Get("CookieName");

            HttpCookie cookie;
            if (ctx.Response.Cookies.AllKeys.Contains(cookie_name))
            {
                cookie = ctx.Response.Cookies[cookie_name];
            } else if (ctx.Request.Cookies.AllKeys.Contains(cookie_name)) {
                cookie= ctx.Request.Cookies[cookie_name];
            } else
            {
                cookie = new HttpCookie(cookie_name);
            }

            cookie.Expires = DateTime.Now.AddDays(-1);
            ctx.Response.Cookies.Set(cookie);
            ctx.Request.Cookies.Remove(cookie_name);
            ctx.Request.Cookies.Clear();
        }
    }
}