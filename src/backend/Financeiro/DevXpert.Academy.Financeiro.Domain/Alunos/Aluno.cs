using DevXpert.Academy.Core.Domain.DomainObjects;
using System;
using System.Collections.Generic;

namespace DevXpert.Academy.Financeiro.Domain.Alunos
{
    public sealed class Aluno : ReadOnlyEntity, IAggregateRoot
    {
        public string Nome { get; private set; }

        public List<Matricula> Matriculas { get; private set; }

        private Aluno() { }
        public Aluno(Guid id, string nome)
        {
            Id = id;
            Nome = nome;
            Matriculas = new List<Matricula>();
        }
    }
}
