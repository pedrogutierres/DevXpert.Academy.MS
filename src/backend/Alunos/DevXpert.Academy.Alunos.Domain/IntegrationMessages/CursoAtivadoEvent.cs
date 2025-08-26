using DevXpert.Academy.Core.Domain.Messages;
using System;

namespace DevXpert.Academy.Alunos.Domain.IntegrationMessages
{
    public sealed class CursoAtivadoEvent : Event
    {
        public CursoAtivadoEvent(Guid id) : base("Curso")
        {
            Queue = true; // TODO: Refatorar, provavelmente alguem olhar o evento em enfileirar com Command ou todos eventos de dominio serem enfileirados

            AggregateId = id;
        }
    }
}
