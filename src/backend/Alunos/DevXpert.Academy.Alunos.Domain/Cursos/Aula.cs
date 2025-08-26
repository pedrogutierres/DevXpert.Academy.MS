using DevXpert.Academy.Core.Domain.DomainObjects;
using System;

namespace DevXpert.Academy.Alunos.Domain.Cursos
{
    public class Aula : Entity
    {
        private Aula() { }
        public Aula(Guid id)
        {
            Id = id;
        }

        public override bool EhValido()
        {
            // TODO: Refatorar depois
            return true;
        }
    }
}
