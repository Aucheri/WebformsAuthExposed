using Owin;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace WebformsAuthExposed
{
    public partial class Startup
    {
        public void ConfigureAuth(IAppBuilder app)
        {

            var location = ConfigurationManager.AppSettings["SharedKeyFileLocation"];
            var cookie_name = ConfigurationManager.AppSettings["CookieName"];
            var domain_name = ConfigurationManager.AppSettings["DomainName"];
            var application_name = ConfigurationManager.AppSettings["ApplicationName"];
        }
    }
}