using DevXpert.Academy.Core.Domain.DomainObjects;
using DevXpert.Academy.Financeiro.Domain.Pagamentos;
using System;
using System.Collections.Generic;

namespace DevXpert.Academy.Financeiro.Domain.Alunos
{
    public class Matricula : Entity
    {
        public Guid AlunoId { get; private set; }
        public Guid CursoId { get; private set; }
        public bool Ativa { get; private set; }

        public virtual Aluno Aluno { get; private set; }
        public virtual IEnumerable<Pagamento> Pagamentos { get; private set; }

        private Matricula() { }
        public Matricula(Guid id, Guid alunoId, Guid cursoId)
        {
            Id = id;
            AlunoId = alunoId;
            CursoId = cursoId;
            Ativa = false;
        }

        public void Ativar()
        {
            Ativa = true;
        }

        public override bool EhValido()
        {
            return true; // TODO: Implementar validações
        }
    }
}
