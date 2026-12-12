using System;
using System.Collections.Generic;


namespace PreganaPOS.Domain.Common
{
    /// <summary>
    ///Represents the root entity of a domain aggregate and manages its domain events.
    /// </summary>
    /// <remarks>Domain events can be recorded by aggregate operations and cleared after
    /// publication.</remarks>
    /// <typeparam name="TId">The type of the aggregate root's unique identifier.</typeparam>
    public abstract class AggregateRoot<TId> : Entity<TId>
    where TId : notnull
    {
        private readonly List<IDomainEvent> _domainEvents = [];

        protected AggregateRoot()
        {
        }

        protected AggregateRoot(TId id)
            : base(id)
        {
        }

        /// <summary>
        /// Gets the domain events recorded by the aggregate.
        /// </summary>
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        /// <summary>
        /// Adds a domain event to the aggregate.
        /// </summary>
        /// <param name="domainEvent">The domain event to add.</param>
        protected void AddDomainEvent(IDomainEvent domainEvent)
        {
            ArgumentNullException.ThrowIfNull(domainEvent);
            _domainEvents.Add(domainEvent);
        }

        /// <summary>
        /// Clears all domain events recorded by the aggregate root.
        /// </summary>
        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }
    }
}
