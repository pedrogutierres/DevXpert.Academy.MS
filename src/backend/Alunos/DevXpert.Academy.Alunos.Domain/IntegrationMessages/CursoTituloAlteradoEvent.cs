using DevXpert.Academy.Core.Domain.Messages;
using DevXpert.Academy.Alunos.Domain.Cursos;
using System;

namespace DevXpert.Academy.Alunos.Domain.IntegrationMessages
{
    public sealed class CursoTituloAlteradoEvent : Event
    {
        public string Titulo { get; private set; }

        public CursoTituloAlteradoEvent(Guid id, string titulo) : base(nameof(Curso))
        {
            Queue = true; // TODO: Refatorar, provavelmente alguem olhar o evento em enfileirar com Command ou todos eventos de dominio serem enfileirados

            AggregateId = id;
            Titulo = titulo;
        }
    }
}
