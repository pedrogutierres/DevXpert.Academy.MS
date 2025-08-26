using DevXpert.Academy.Core.Domain.Messages;
using System;

namespace DevXpert.Academy.Conteudo.Domain.Cursos.Events
{
    public sealed class CursoInativadoEvent : Event
    {
        public CursoInativadoEvent(Guid id) : base(nameof(Curso))
        {
            Queue = true; // TODO: Refatorar, provavelmente alguem olhar o evento em enfileirar com Command ou todos eventos de dominio serem enfileirados

            AggregateId = id;
        }
    }
}
