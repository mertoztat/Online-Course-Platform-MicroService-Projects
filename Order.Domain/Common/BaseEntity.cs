namespace Order.Domain.Common;

// the base of every entity: its identity.
// The setter is protected: only the entity itself (its factory method) can give it a value, nobody from outside
public abstract class BaseEntity
{
    public Guid Id { get; protected set; }
}
