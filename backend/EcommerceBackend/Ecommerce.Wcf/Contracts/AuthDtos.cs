using System.Runtime.Serialization;

namespace Ecommerce.Wcf.Contracts
{
    [DataContract]
    public class LoginRequest
    {
        [DataMember(Name = "email")]
        public string Email { get; set; }

        [DataMember(Name = "password")]
        public string Password { get; set; }

        [DataMember(Name = "rememberMe")]
        public bool RememberMe { get; set; }
    }

    [DataContract]
    public class RegisterRequest
    {
        [DataMember(Name = "email")]
        public string Email { get; set; }

        [DataMember(Name = "fullName")]
        public string FullName { get; set; }

        [DataMember(Name = "password")]
        public string Password { get; set; }
    }

    [DataContract]
    public class UserDto
    {
        [DataMember(Name = "id")]
        public string Id { get; set; }

        [DataMember(Name = "email")]
        public string Email { get; set; }

        [DataMember(Name = "fullName")]
        public string FullName { get; set; }
    }

    [DataContract]
    public class AuthResponse
    {
        [DataMember(Name = "token", EmitDefaultValue = false)]
        public string Token { get; set; }

        [DataMember(Name = "user", EmitDefaultValue = false)]
        public UserDto User { get; set; }

        // Present only on failures (HTTP 400): {"error": "..."}
        [DataMember(Name = "error", EmitDefaultValue = false)]
        public string Error { get; set; }
    }

    [DataContract]
    public class ErrorDto
    {
        [DataMember(Name = "error")]
        public string Error { get; set; }

        public ErrorDto(string error)
        {
            Error = error;
        }
    }
}
