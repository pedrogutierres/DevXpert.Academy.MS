using DevXpert.Academy.Core.Domain.Messages;
using System;

namespace DevXpert.Academy.Alunos.Domain.Alunos.Events
{
    public sealed class MatriculaCadastradaEvent : Event
    {
        public Guid MatriculaId { get; private set; }
        public Guid CursoId { get; private set; }

        public MatriculaCadastradaEvent(Guid matriculaId, Guid alunoId, Guid cursoId) : base(nameof(Aluno))
        {
            Queue = true; // TODO: Refatorar, provavelmente alguem olhar o evento em enfileirar com Command ou todos eventos de dominio serem enfileirados

            AggregateId = alunoId;
            MatriculaId = matriculaId;
            CursoId = cursoId;
        }
    }
}
