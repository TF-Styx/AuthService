using Domain.Primitives;

namespace Domain.Events
{
    public sealed record UserChangedUserPasswordEvent
        (
            Guid IdEvent, DateTime OccurredOnUtc,
            Guid IdUser
        ) : IDomainEvent;
}
