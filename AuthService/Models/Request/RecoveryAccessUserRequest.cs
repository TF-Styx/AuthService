namespace AuthService.Models.Request
{
    public sealed record RecoveryAccessUserRequest(string Login, string Mail, string NewPassword);
}
