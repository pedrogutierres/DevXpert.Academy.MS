using DevXpert.Academy.Core.Domain.Messages;
using System;

namespace DevXpert.Academy.Conteudo.Domain.Cursos.Events
{
    public sealed class AulaExcluidaEvent : Event
    {
        public Guid Id { get; private set; }

        public AulaExcluidaEvent(Guid aggregateId, Guid id) : base(nameof(Curso))
        {
            Queue = true; // TODO: Refatorar, provavelmente alguem olhar o evento em enfileirar com Command ou todos eventos de dominio serem enfileirados

            AggregateId = aggregateId;
            Id = id;
        }
    }
}
