using DevXpert.Academy.Core.Domain.Communication.Mediatr;
using DevXpert.Academy.Core.Domain.Messages.CommonMessages.Notifications;
using DevXpert.Academy.Core.Domain.Services;
using DevXpert.Academy.Financeiro.Domain.Alunos.Interfaces;
using DevXpert.Academy.Financeiro.Domain.IntegrationMessages;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace DevXpert.Academy.Financeiro.Domain.Alunos.Handlers
{
    public class AlunoCommandHandler : DomainService, IRequestHandler<RegistrarAlunoCommand, bool>
    {
        private readonly IAlunoRepository _alunoRepository;

        public AlunoCommandHandler(
            IAlunoRepository alunoRepository,
            IMediatorHandler mediator,
            INotificationHandler<DomainNotification> notifications)
            : base(alunoRepository.UnitOfWork, mediator, notifications)
        {
            _alunoRepository = alunoRepository;
        }

        public Task<bool> Handle(RegistrarAlunoCommand request, CancellationToken cancellationToken)
        {
            return Cadastrar(new Aluno(request.AggregateId, request.Nome));
        }

        public async Task<bool> Cadastrar(Aluno aluno)
        {
            if (!EntidadeValida(aluno))
                return false;

            await _alunoRepository.Cadastrar(aluno);

            return await CommitAsync();
        }
    }
}
