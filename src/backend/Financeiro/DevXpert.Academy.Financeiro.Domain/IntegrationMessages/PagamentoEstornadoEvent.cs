using DevXpert.Academy.Core.Domain.Messages;
using System;

namespace DevXpert.Academy.Financeiro.Domain.IntegrationMessages
{
    public class PagamentoEstornadoEvent : Event
    {
        public Guid MatriculaId { get; private set; }
        public string Motivo { get; private set; }

        public PagamentoEstornadoEvent(Guid id, Guid matriculaId, string motivo) : base("Pagamento")
        {
            Queue = true; // TODO: Refatorar, provavelmente alguem olhar o evento em enfileirar com Command ou todos eventos de dominio serem enfileirados

            AggregateId = id;
            MatriculaId = matriculaId;
            Motivo = motivo;
        }
    }
}
