using DevXpert.Academy.Core.Domain.Messages;
using DevXpert.Academy.Alunos.Domain.Cursos;
using System;

namespace DevXpert.Academy.Alunos.Domain.IntegrationMessages
{
    public sealed class CursoValorAlteradoEvent : Event
    {
        public decimal Valor { get; private set; }

        public CursoValorAlteradoEvent(Guid id, decimal valor) : base(nameof(Curso))
        {
            Queue = true; // TODO: Refatorar, provavelmente alguem olhar o evento em enfileirar com Command ou todos eventos de dominio serem enfileirados

            AggregateId = id;
            Valor = valor;
        }
    }
}
