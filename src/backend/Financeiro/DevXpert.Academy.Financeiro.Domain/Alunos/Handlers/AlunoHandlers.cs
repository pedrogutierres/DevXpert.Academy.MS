using DevXpert.Academy.Core.Domain.Communication.Mediatr;
using DevXpert.Academy.Core.Domain.Exceptions;
using DevXpert.Academy.Core.Domain.Messages.CommonMessages.Notifications;
using DevXpert.Academy.Core.Domain.Services;
using DevXpert.Academy.Financeiro.Domain.Alunos.Interfaces;
using DevXpert.Academy.Financeiro.Domain.IntegrationMessages;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DevXpert.Academy.Financeiro.Domain.Alunos.Handlers
{
    public class AlunoHandler : DomainService, 
        IRequestHandler<RegistrarAlunoCommand, bool>,
        INotificationHandler<MatriculaCadastradaEvent>
    {
        private readonly IAlunoRepository _alunoRepository;

        public AlunoHandler(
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

        public async Task Handle(MatriculaCadastradaEvent notification, CancellationToken cancellationToken)
        {
            var aluno = await _alunoRepository.ObterPorId(notification.AggregateId, true) ?? throw new BusinessException("Aluno não encontrado.");

            if (aluno.EstaMatriculado(notification.CursoId))
            {
                var matriculado = aluno.Matriculas.FirstOrDefault(p => p.CursoId == notification.CursoId);
                if (matriculado.Ativa)
                    return;
            }

            var matricula = new Matricula(notification.MatriculaId, aluno.Id, notification.CursoId);

            aluno.Matricular(matricula);

            if (!EntidadeValida(aluno))
                return;

            await CommitAsync();
        }
    }
}
