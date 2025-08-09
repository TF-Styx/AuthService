using Domain.Primitives;
using Domain.ValueObjects.User;

namespace Domain.Events
{
    public sealed record UserChangedUserNameEvent
        (
            Guid IdEvent, DateTime OccurredOnUtc,
            Guid IdUser, UserName OldUserName, UserName NewUserName
        ) : IDomainEvent;
}
