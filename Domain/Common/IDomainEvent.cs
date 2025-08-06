using MediatR;

namespace Domain.Common;
public interface IDomainEvent : INotification
{
    DateTime OcurredOn { get; }
}

public abstract class DomainEvent : IDomainEvent
{
    public DateTime OcurredOn { get; protected set; } = DateTime.UtcNow;
}
