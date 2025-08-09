using Domain.Primitives;
using Domain.ValueObjects.User;

namespace Domain.Events
{
    public sealed record UserCreatedEvent
        (
            Guid IdEvent, DateTime OccurredOnUtc, 
            Guid IdUser, Mail UserMail
        ) : IDomainEvent;
}
