using System;
using System.Configuration;
using System.Web;

namespace Ecommerce.Wcf
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            UnityConfig.RegisterComponents();
        }

        // CORS support for the Vue.js frontend (Vite dev server runs on a
        // different origin than this WCF host). Handles preflight OPTIONS
        // requests and decorates responses with the required headers.
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            var request = HttpContext.Current.Request;
            var response = HttpContext.Current.Response;
            var origin = request.Headers["Origin"];

            if (string.IsNullOrEmpty(origin))
            {
                return;
            }

            var allowed = ConfigurationManager.AppSettings["Cors:AllowedOrigins"];
            if (allowed == "*" || Array.IndexOf(allowed.Split(','), origin) >= 0)
            {
                response.Headers["Access-Control-Allow-Origin"] = origin;
                response.Headers["Access-Control-Allow-Methods"] = "GET, POST, PUT, DELETE, OPTIONS";
                response.Headers["Access-Control-Allow-Headers"] = "Content-Type, Authorization";
                response.Headers["Access-Control-Allow-Credentials"] = "true";
            }

            if (request.HttpMethod == "OPTIONS")
            {
                response.StatusCode = 200;
                response.End();
            }
        }
    }
}
