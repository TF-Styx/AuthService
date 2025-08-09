namespace AuthService.Models.Request
{
    public sealed record PasswordChangeUserRequest(Guid IdUser, string OldPassword, string NewPassword);
}
