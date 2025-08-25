using DevXpert.Academy.Core.Domain.Messages;
using System;

namespace DevXpert.Academy.Financeiro.Domain.IntegrationMessages
{
    public class PagamentoAprovadoEvent : Event
    {
        public Guid MatriculaId { get; private set; }

        public PagamentoAprovadoEvent(Guid id, Guid matriculaId) : base("Pagamento")
        {
            Queue = true; // TODO: Refatorar, provavelmente alguem olhar o evento em enfileirar com Command ou todos eventos de dominio serem enfileirados

            AggregateId = id;
            MatriculaId = matriculaId;
        }
    }
}
