using Domain.Results;
using MediatR;

namespace Application.Features.Users.PasswordChange
{
    public sealed record PasswordChangeCommand(Guid IdUser, string OldPassword, string NewPassword) : IRequest<Result>;
}
