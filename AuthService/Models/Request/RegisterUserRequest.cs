namespace AuthService.Models.Request
{
    public sealed record RegisterUserRequest(string Login, string Password, string UserName, string Mail);
}
