namespace Application.Features.Users
{
    public sealed record UserDTO(string Id, string Login, string UserName, string Mail, DateTime DateRegistration, int IdStatus, int IdRole);
}
