using DevXpert.Academy.Financeiro.AntiCorruption;
using DevXpert.Academy.Financeiro.Data.Repositories;
using DevXpert.Academy.Financeiro.Domain.Alunos.Handlers;
using DevXpert.Academy.Financeiro.Domain.Alunos.Interfaces;
using DevXpert.Academy.Financeiro.Domain.IntegrationMessages;
using DevXpert.Academy.Financeiro.Domain.Pagamentos.Commands;
using DevXpert.Academy.Financeiro.Domain.Pagamentos.Handlers;
using DevXpert.Academy.Financeiro.Domain.Pagamentos.Interfaces;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace DevXpert.Academy.Financeiro.API.Configurations
{
    public static class DependencyInjectionConfiguration
    {
        public static void AddDIConfiguration(this IServiceCollection services)
        {
            // DI / IoC - Alunos
            services.AddScoped<IPagamentoRepository, PagamentoRepository>();
            services.AddScoped<IPagamentoCartaoCreditoFacade, PagamentoCartaoCreditoFacade>();
            services.AddScoped<IConfigurationManager, ConfigurationManager>();
            services.AddScoped<IPayPalGateway, PayPalGateway>();
            services.AddScoped<IAlunoRepository, AlunoRepository>();

            // Handlers
            services.AddScoped<IRequestHandler<RegistrarPagamentoCommand, bool>, PagamentoCommandHandler>();
            services.AddScoped<IRequestHandler<ProcessarPagamentoCommand, bool>, PagamentoCommandHandler>();
            services.AddScoped<IRequestHandler<SolicitarEstornoPagamentoDaMatriculaCommand, bool>, PagamentoCommandHandler>();
            services.AddScoped<IRequestHandler<EstornarPagamentoCommand, bool>, PagamentoCommandHandler>();
            services.AddScoped<IRequestHandler<RegistrarAlunoCommand, bool>, AlunoHandler>();

            // Events
            services.AddScoped<INotificationHandler<PagamentoRegistradoEvent>, PagamentoEventHandler>();
            services.AddScoped<INotificationHandler<PagamentoAprovadoEvent>, PagamentoEventHandler>();
            services.AddScoped<INotificationHandler<PagamentoRecusadoEvent>, PagamentoEventHandler>();
            services.AddScoped<INotificationHandler<PagamentoEstornadoEvent>, PagamentoEventHandler>();
            services.AddScoped<INotificationHandler<PagamentoCanceladoEvent>, PagamentoEventHandler>();
            services.AddScoped<INotificationHandler<MatriculaCadastradaEvent>, AlunoHandler>();
        }
    }
}
