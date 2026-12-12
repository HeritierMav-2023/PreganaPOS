using System;
using System.Collections.Generic;


namespace PreganaPOS.Domain.Common
{
    public abstract class Entity<TId> : IEquatable<Entity<TId>>
    where TId : notnull
    {
        public TId Id { get; protected init; } = default!;

        protected Entity()
        {
        }

        protected Entity(TId id)
        {
            if (id is null)
            {
                throw new ArgumentNullException(nameof(id));
            }

            Id = id;
        }

        /// <summary>
        /// Determines whether the specified entity is equal to the current entity.
        /// </summary>
        /// <param name="other">The entity to compare with the current entity.</param>
        /// <returns><see langword="true"/> if the entity is the current instance or has the same identifier; otherwise, <see
        /// langword="false"/>.</returns>
        public bool Equals(Entity<TId>? other)
        {
            if (other is null)
            {
                return false;
            }

            return ReferenceEquals(this, other) || EqualityComparer<TId>.Default.Equals(Id, other.Id);
        }

        /// <summary>
        /// Determines whether the specified object is equal to the current entity.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object? obj)
        {
            return obj is Entity<TId> entity && Equals(entity);
        }

        /// <summary>
        ///Returns a hash code for this entity.
        /// </summary>
        /// <returns>A hash code based on the entity identifier.</returns>
        public override int GetHashCode()
        {
            return EqualityComparer<TId>.Default.GetHashCode(Id);
        }

        /// <summary>/// Determines whether two specified instances of <see cref="Entity{TId}"/> are equal./// </summary>
        public static bool operator ==(Entity<TId>? left, Entity<TId>? right)
        {
            return Equals(left, right);
        }

        // <summary>
        /// Determines whether two specified instances of <see cref="Entity{TId}"/> are not equal.
        /// </summary>
        /// <param name="left">The first instance to compare.</param>
        /// <param name="right">The second instance to compare.</param>
        /// <returns>true if the instances are not equal; otherwise, false.</returns>
        public static bool operator !=(Entity<TId>? left, Entity<TId>? right)
        {
            return !Equals(left, right);
        }
    }
}
