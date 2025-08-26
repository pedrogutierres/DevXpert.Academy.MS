using DevXpert.Academy.Alunos.Domain.Alunos;
using DevXpert.Academy.Core.Domain.DomainObjects;
using DevXpert.Academy.Core.Domain.Messages.CommonMessages.Notifications;
using System;
using System.Collections.Generic;

namespace DevXpert.Academy.Alunos.Domain.Cursos
{
    public sealed class Curso : Entity, IAggregateRoot
    {
        public string Titulo { get; private set; }
        public decimal Valor { get; private set; }
        public bool Ativo { get; private set; }

        public List<Matricula> Matriculas { get; private set; }
        public List<Aula> Aulas { get; private set; }

        private Curso() { }
        public Curso(Guid id, string titulo, decimal valor, List<Aula> aulas)
        {
            Id = id;
            Titulo = titulo;
            Valor = valor;
            Aulas = aulas;
            Ativo = Aulas?.Count > 0;
        }

        public void AlterarTitulo(string titulo)
        {
            Titulo = titulo;
        }
        public void AlterarValor(decimal valor)
        {
            Valor = valor;
        }
        public void Ativar()
        {
            Ativo = true;
        }
        public void Inativar()
        {
            Ativo = false;
        }

        public void AdicionarAula(Aula aula)
        {
            Aulas ??= [];
            Aulas.Add(aula);
        }

        public void RemoverAula(Aula aula)
        {
            Aulas?.Remove(aula);

            if (Aulas?.Count == 0)
            {
                Inativar();
                AddEvent(new DomainNotification("RemoverAula", "O curso foi inativado pois não tem nenhuma aula mais.", false));
            }
        }

        public override bool EhValido()
        {
            // REFATORAR DEPOIS
            return true;
        }
    }
}
