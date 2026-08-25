using System;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
using System.Net;
using Ecommerce.Wcf.Auth;
using Ecommerce.Wcf.Contracts;
using Ecommerce.Wcf.Models;
using Microsoft.AspNet.Identity;

namespace Ecommerce.Wcf.Services
{
    // Authentication REST API backed by ASP.NET Identity 2 (same database
    // and password policy as the legacy Web Forms app).
    // POST /Services/AuthService.svc/login
    // POST /Services/AuthService.svc/register
    // GET  /Services/AuthService.svc/me
    // POST /Services/AuthService.svc/logout
    //
    // Error handling: no exceptions are thrown from these operations -
    // the HTTP status is set and an {"error": "..."} body is returned.
    // (Thrown WebFaultExceptions read as "unhandled in user code" under the
    // VS debugger and pause the whole host.)
    [ServiceContract(Namespace = "")]
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
    public class AuthService
    {
        private static ApplicationUserManager CreateUserManager()
        {
            return new ApplicationUserManager(
                new Microsoft.AspNet.Identity.EntityFramework.UserStore<ApplicationUser>(new ApplicationDbContext()));
        }

        // Shared helper: protected services call this to identify the caller
        // from the "Authorization: Bearer <token>" header.
        internal static string CurrentUserId()
        {
            var header = WebOperationContext.Current != null
                ? WebOperationContext.Current.IncomingRequest.Headers["Authorization"]
                : null;
            if (string.IsNullOrEmpty(header) || !header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }
            return TokenStore.GetUserId(header.Substring(7).Trim());
        }

        internal static UserDto CurrentUser()
        {
            var userId = CurrentUserId();
            if (userId == null) return null;
            using (var manager = CreateUserManager())
            {
                var user = manager.FindById(userId);
                return user == null ? null : ToDto(user);
            }
        }

        internal static void SetStatus(HttpStatusCode code)
        {
            if (WebOperationContext.Current != null)
            {
                WebOperationContext.Current.OutgoingResponse.StatusCode = code;
            }
        }

        private static UserDto ToDto(ApplicationUser user)
        {
            return new UserDto { Id = user.Id, Email = user.Email, FullName = user.FullName };
        }

        private static AuthResponse Ok(ApplicationUser user)
        {
            return new AuthResponse { Token = TokenStore.Issue(user.Id), User = ToDto(user) };
        }

        private static AuthResponse Fail(string message)
        {
            SetStatus(HttpStatusCode.BadRequest);
            return new AuthResponse { Error = message };
        }

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "login", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare)]
        public AuthResponse Login(LoginRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
            {
                return Fail("The Email field is required.");
            }

            using (var manager = CreateUserManager())
            {
                var user = manager.Find(request.Email, request.Password);
                if (user == null)
                {
                    return Fail("Invalid login attempt.");
                }
                return Ok(user);
            }
        }

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "register", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare)]
        public AuthResponse Register(RegisterRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Email)
                || string.IsNullOrEmpty(request.FullName) || string.IsNullOrEmpty(request.Password))
            {
                return Fail("The Email field is required.");
            }

            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FullName = request.FullName
            };

            using (var manager = CreateUserManager())
            {
                var result = manager.Create(user, request.Password);
                if (!result.Succeeded)
                {
                    return Fail(string.Join(" ", result.Errors.ToArray()));
                }
                // The legacy app signs the user in right after registration.
                return Ok(user);
            }
        }

        [OperationContract]
        [WebGet(UriTemplate = "me", ResponseFormat = WebMessageFormat.Json)]
        public UserDto Me()
        {
            var user = CurrentUser();
            if (user == null)
            {
                SetStatus(HttpStatusCode.Unauthorized);
                return null;
            }
            return user;
        }

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "logout", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare)]
        public void Logout()
        {
            var header = WebOperationContext.Current != null
                ? WebOperationContext.Current.IncomingRequest.Headers["Authorization"]
                : null;
            if (!string.IsNullOrEmpty(header) && header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                TokenStore.Revoke(header.Substring(7).Trim());
            }
        }
    }
}
