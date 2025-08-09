namespace AuthService.Models.Request
{
    public sealed record AuthenticationUserRequest(string Login, string Password);
}
