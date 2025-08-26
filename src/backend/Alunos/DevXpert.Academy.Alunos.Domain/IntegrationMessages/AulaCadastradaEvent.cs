using DevXpert.Academy.Alunos.Domain.Cursos;
using DevXpert.Academy.Core.Domain.Messages;
using System;

namespace DevXpert.Academy.Alunos.Domain.IntegrationMessages
{
    public sealed class AulaCadastradaEvent : Event
    {
        public Guid Id { get; private set; }
        public string Titulo { get; private set; }
        public string VideoUrl { get; private set; }

        public AulaCadastradaEvent(Guid aggregateId, Guid id, string titulo, string videoUrl) : base(nameof(Curso))
        {
            Queue = true; // TODO: Refatorar, provavelmente alguem olhar o evento em enfileirar com Command ou todos eventos de dominio serem enfileirados

            AggregateId = aggregateId;
            Id = id;
            Titulo = titulo;
            VideoUrl = videoUrl;
        }
    }
}
