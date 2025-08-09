using Domain.Results;
using MediatR;

namespace Application.Features.Users.Registration
{
    public sealed record RegisterCommand(string Login, string Password, string UserName, string Mail, int IdRole) : IRequest<Result>;
}
