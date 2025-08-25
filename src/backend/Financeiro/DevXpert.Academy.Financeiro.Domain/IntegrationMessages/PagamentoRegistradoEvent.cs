using DevXpert.Academy.Core.Domain.Messages;
using System;

namespace DevXpert.Academy.Financeiro.Domain.IntegrationMessages
{
    public class PagamentoRegistradoEvent : Event
    {
        public Guid MatriculaId { get; private set; }

        public PagamentoRegistradoEvent(Guid id, Guid matriculaId) : base("Pagamento")
        {
            AggregateId = id;
            MatriculaId = matriculaId;
        }
    }
}
