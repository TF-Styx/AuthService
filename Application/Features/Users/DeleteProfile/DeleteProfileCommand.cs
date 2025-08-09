using Domain.Results;
using MediatR;

namespace Application.Features.Users.DeleteProfile
{
    public sealed record DeleteProfileCommand(Guid IdUser) : IRequest<Result>;
}
