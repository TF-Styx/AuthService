using Domain.Results;
using MediatR;

namespace Application.Features.Users.Authentication
{
    public sealed record AuthenticationCommand(string Login, string Password) : IRequest<Result<UserDTO>>;
}
