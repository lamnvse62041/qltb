namespace ApiDotNetDemo.Dtos
{
    public class Dtos
    {
        public class ChangePasswordRequest
        {
            public string Username { get; set; } = null!;
            public string OldPassword { get; set; } = null!;
            public string NewPassword { get; set; } = null!;
            public string ConfirmPassword { get; set; } = null!;
        }


        public class LoginRequest
        {
            public string Username { get; set; } = null!;
            public string Password { get; set; } = null!;
        }

        public class CreateUserRequest
        {
            public string Username { get; set; } = null!;
            public string Password { get; set; } = null!;
            public string Role { get; set; } = "Employee";
        }

        public class RefreshTokenRequest
        {
            public string RefreshToken { get; set; } = null!;
        }
    }
}
