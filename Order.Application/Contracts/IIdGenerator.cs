namespace Order.Application.Contracts;

// gives the id of a new entity. The ids are ordered by the time they are created, so the primary key index of the
// database grows at its end instead of being filled at random places
public interface IIdGenerator
{
    Guid New();
}
