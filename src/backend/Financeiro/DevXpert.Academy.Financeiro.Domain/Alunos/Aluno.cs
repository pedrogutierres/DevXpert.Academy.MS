using DevXpert.Academy.Core.Domain.DomainObjects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DevXpert.Academy.Financeiro.Domain.Alunos
{
    public sealed class Aluno : Entity, IAggregateRoot
    {
        public string Nome { get; private set; }

        public List<Matricula> Matriculas { get; private set; }

        public bool EstaMatriculado(Guid cursoId) => Matriculas?.Any(p => p.CursoId == cursoId) ?? false;

        private Aluno() { }
        public Aluno(Guid id, string nome)
        {
            Id = id;
            Nome = nome;
            Matriculas = new List<Matricula>();
        }

        public void Matricular(Matricula matricula)
        {
            if (EstaMatriculado(matricula.CursoId))
                return;

            Matriculas ??= [];
            Matriculas.Add(matricula);
        }

        public override bool EhValido()
        {
            return true; // TODO: Implementar validações
        }
    }
}
