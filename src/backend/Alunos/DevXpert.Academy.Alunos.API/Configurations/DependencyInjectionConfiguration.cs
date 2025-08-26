using DevXpert.Academy.Alunos.Data.Repositories;
using DevXpert.Academy.Alunos.Domain.Alunos.Commands;
using DevXpert.Academy.Alunos.Domain.Alunos.Handlers;
using DevXpert.Academy.Alunos.Domain.Alunos.Interfaces;
using DevXpert.Academy.Alunos.Domain.Alunos.Services;
using DevXpert.Academy.Alunos.Domain.Cursos.Handlers;
using DevXpert.Academy.Alunos.Domain.Cursos.Interfaces;
using DevXpert.Academy.Alunos.Domain.IntegrationMessages;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace DevXpert.Academy.Alunos.API.Configurations
{
    public static class DependencyInjectionConfiguration
    {
        public static void AddDIConfiguration(this IServiceCollection services)
        {
            // DI / IoC - Alunos
            services.AddScoped<IAlunoRepository, AlunoRepository>();
            services.AddScoped<IAlunoService, AlunoService>();
            services.AddScoped<ICursoRepository, CursoRepository>();

            // Handlers
            services.AddScoped<IRequestHandler<RegistrarAlunoCommand, bool>, AlunoService>();

            // Events
            services.AddScoped<INotificationHandler<PagamentoAprovadoEvent>, AlunoEventHandler>();
            services.AddScoped<INotificationHandler<PagamentoEstornadoEvent>, AlunoEventHandler>();
            services.AddScoped<INotificationHandler<PagamentoCanceladoEvent>, AlunoEventHandler>();
            services.AddScoped<INotificationHandler<CursoCadastradoEvent>, CursoEventHandler>();
            services.AddScoped<INotificationHandler<CursoTituloAlteradoEvent>, CursoEventHandler>();
            services.AddScoped<INotificationHandler<CursoValorAlteradoEvent>, CursoEventHandler>();
            services.AddScoped<INotificationHandler<CursoAtivadoEvent>, CursoEventHandler>();
            services.AddScoped<INotificationHandler<CursoInativadoEvent>, CursoEventHandler>();
            services.AddScoped<INotificationHandler<AulaCadastradaEvent>, CursoEventHandler>();
            services.AddScoped<INotificationHandler<AulaExcluidaEvent>, CursoEventHandler>();
        }
    }
}
