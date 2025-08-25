using DevXpert.Academy.Core.Domain.Messages;
using DevXpert.Academy.Financeiro.Domain.Alunos;
using System;

namespace DevXpert.Academy.Financeiro.Domain.IntegrationMessages
{
    public sealed class MatriculaCadastradaEvent : Event
    {
        public Guid MatriculaId { get; private set; }
        public Guid CursoId { get; private set; }

        public MatriculaCadastradaEvent(Guid matriculaId, Guid alunoId, Guid cursoId) : base(nameof(Aluno))
        {
            AggregateId = alunoId;
            MatriculaId = matriculaId;
            CursoId = cursoId;
        }
    }
}
