using MediatR;
using System;

namespace DevXpert.Academy.Core.Domain.Messages
{
    public abstract class Event : Message<bool>, INotification
    {
        public bool Queue { get; protected set; } = false; // TODO: Refatorar, provavelmente alguem olhar o evento em enfileirar com Command ou todos eventos de dominio serem enfileirados
        public DateTime Timestamp { get; private set; }

        protected Event(string aggregateRoot)
        {
            AggregateRoot = aggregateRoot;
            Timestamp = DateTime.Now;
        }

        public void RegisterAggregateId(Guid id) => AggregateId = id;
    }
}
