using DevXpert.Academy.Alunos.Domain.Cursos.Interfaces;
using DevXpert.Academy.Alunos.Domain.IntegrationMessages;
using DevXpert.Academy.Core.Domain.Communication.Mediatr;
using DevXpert.Academy.Core.Domain.Exceptions;
using DevXpert.Academy.Core.Domain.Messages.CommonMessages.Notifications;
using DevXpert.Academy.Core.Domain.Services;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DevXpert.Academy.Alunos.Domain.Cursos.Handlers
{
    public class CursoEventHandler : DomainService,
        INotificationHandler<CursoCadastradoEvent>,
        INotificationHandler<CursoTituloAlteradoEvent>,
        INotificationHandler<CursoValorAlteradoEvent>,
        INotificationHandler<CursoAtivadoEvent>,
        INotificationHandler<CursoInativadoEvent>,
        INotificationHandler<AulaCadastradaEvent>,
        INotificationHandler<AulaExcluidaEvent>
    {
        private readonly ICursoRepository _cursoRepository;

        public CursoEventHandler(
            IMediatorHandler mediator,
            INotificationHandler<DomainNotification> notifications,
            ICursoRepository cursoRepository)
            : base(cursoRepository.UnitOfWork, mediator, notifications)
        {
            _cursoRepository = cursoRepository;
        }

        public Task Handle(CursoCadastradoEvent notification, CancellationToken cancellationToken)
        {
            return Cadastrar(new Curso(
                notification.AggregateId,
                notification.Titulo,
                notification.Valor,
                notification.Aulas?.Select(a => new Aula(a.Id)).ToList()
            ));
        }

        public async Task Handle(CursoTituloAlteradoEvent notification, CancellationToken cancellationToken)
        {
            var curso = await ObterEntidade(_cursoRepository, notification.AggregateId, "CursoTituloAlteradoEvent", "Curso não encontrado", true);
            if (curso == null)
                return;

            curso.AlterarTitulo(notification.Titulo);

            await Alterar(curso);
        }

        public async Task Handle(CursoValorAlteradoEvent notification, CancellationToken cancellationToken)
        {
            var curso = await ObterEntidade(_cursoRepository, notification.AggregateId, "CursoTituloAlteradoEvent", "Curso não encontrado", true);
            if (curso == null)
                return;

            curso.AlterarValor(notification.Valor);

            await Alterar(curso);
        }

        public Task Handle(CursoAtivadoEvent notification, CancellationToken cancellationToken)
        {
            return Ativar(notification.AggregateId);
        }

        public Task Handle(CursoInativadoEvent notification, CancellationToken cancellationToken)
        {
            return Inativar(notification.AggregateId);
        }

        public Task Handle(AulaCadastradaEvent notification, CancellationToken cancellationToken)
        {
            return AdicionarAula(notification.AggregateId, new Aula(notification.Id));
        }

        public Task Handle(AulaExcluidaEvent notification, CancellationToken cancellationToken)
        {
            return RemoverAula(notification.AggregateId, notification.Id);
        }

        public async Task<bool> Cadastrar(Curso curso)
        {
            if (!EntidadeValida(curso))
                return false;

            await _cursoRepository.Cadastrar(curso);

            return await CommitAsync();
        }

        public async Task<bool> Alterar(Curso curso)
        {
            if (!EntidadeValida(curso))
                return false;

            return await CommitAsync();
        }

        public async Task<bool> Ativar(Guid id)
        {
            var curso = await ObterEntidade(_cursoRepository, id, "Ativar", "Curso não encontrado", true);
            if (curso == null)
                return false;

            curso.Ativar();

            if (!EntidadeValida(curso))
                return false;

            return await CommitAsync(ignoreNoChangeUpdated: true);
        }

        public async Task<bool> Inativar(Guid id)
        {
            var curso = await ObterEntidade(_cursoRepository, id, "Inativar", "Curso não encontrado", true);
            if (curso == null)
                return false;

            curso.Inativar();

            if (!EntidadeValida(curso))
                return false;

            return await CommitAsync(ignoreNoChangeUpdated: true);
        }

        public async Task<bool> AdicionarAula(Guid cursoId, Aula aula)
        {
            var curso = await ObterEntidade(_cursoRepository, cursoId, "AdicionarAula", "Curso não encontrado", true);
            if (curso == null)
                return false;

            curso.AdicionarAula(aula);

            if (!EntidadeValida(curso))
                return false;

            return await CommitAsync();
        }

        public async Task<bool> RemoverAula(Guid cursoId, Guid aulaId)
        {
            var curso = await ObterEntidade(_cursoRepository, cursoId, "RemoverAula", "Curso não encontrado", true);
            if (curso == null)
                return false;

            var aulaParaRemover = curso.Aulas.FirstOrDefault(a => a.Id == aulaId) ?? throw new BusinessException("Aula não encontrada no curso");

            curso.RemoverAula(aulaParaRemover);

            if (!EntidadeValida(curso))
                return false;

            return await CommitAsync();
        }
    }
}
