using Domain.Results;
using MediatR;

namespace Application.Features.Users.RecoveryAccess
{
    public sealed record RecoveryAccessCommand(string Login, string Mail, string NewPassword) : IRequest<Result>;
}
