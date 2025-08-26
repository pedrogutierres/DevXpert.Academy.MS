using DevXpert.Academy.Core.Domain.Messages;
using DevXpert.Academy.Alunos.Domain.Cursos;
using System;
using System.Collections.Generic;

namespace DevXpert.Academy.Alunos.Domain.IntegrationMessages
{
    public sealed class CursoCadastradoEvent : Event
    {
        public string Titulo { get; private set; }
        public string Descricao { get; private set; }
        public int CargaHoraria { get; private set; }
        public decimal Valor { get; private set; }
        public List<AulaCadastradaEvent> Aulas { get; private set; }

        public CursoCadastradoEvent(Guid id, string titulo, string descricao, int cargaHorario, decimal valor, List<AulaCadastradaEvent> aulas) : base(nameof(Curso))
        {
            Queue = true; // TODO: Refatorar, provavelmente alguem olhar o evento em enfileirar com Command ou todos eventos de dominio serem enfileirados

            AggregateId = id;
            Titulo = titulo;
            Descricao = descricao;
            CargaHoraria = cargaHorario;
            Valor = valor;
            Aulas = aulas;
        }
    }
}
