using Dapper;
using DevXpert.Academy.Financeiro.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading.Tasks;

namespace DevXpert.Academy.Financeiro.API.Helpers
{
    public static class DbMigrationHelperExtension
    {
        public static void UseDbMigrationHelper(this WebApplication app)
        {
            DbMigrationHelpers.EnsureSeedData(app).Wait();
        }
    }

    public static class DbMigrationHelpers
    {
        public static async Task EnsureSeedData(WebApplication serviceScope)
        {
            var services = serviceScope.Services.CreateScope().ServiceProvider;
            await EnsureSeedData(services);
        }

        public static async Task EnsureSeedData(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.GetRequiredService<IServiceScopeFactory>().CreateScope();
            var env = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();

            var context = scope.ServiceProvider.GetRequiredService<FinanceiroContext>();

            if (env.IsDevelopment() || env.EnvironmentName == "Test")
            {
                await context.Database.MigrateAsync();
                
                await EnsureSeed(scope, context);
            }
        }

        private static async Task EnsureSeed(IServiceScope scope, DbContext context)
        {
            if (await context.Database.GetDbConnection().ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Alunos") > 0)
                return;

            #region Aluno Pedro
            await context.Database.GetDbConnection().ExecuteAsync(@"
                INSERT INTO Alunos (Id, Nome, DataHoraCriacao)
                            VALUES (@Id, @Nome, @DataHoraCriacao)",
                         new
                         {
                             Id = Guid.Parse("6e91fbf4-73dd-444c-9f5c-f1821e568634"),
                             Nome = "Pedro",
                             DataHoraCriacao = DateTime.UtcNow
                         });
            #endregion

            #region Aluno Eduardo
            await context.Database.GetDbConnection().ExecuteAsync(@"
                INSERT INTO Alunos (Id, Nome, DataHoraCriacao)
                            VALUES (@Id, @Nome, @DataHoraCriacao)",
                        new
                        {
                            Id = Guid.Parse("b4c5b1e0-8a55-4c12-8903-51bea5c3756a"),
                            Nome = "Eduardo",
                            DataHoraCriacao = DateTime.UtcNow
                        });
            #endregion

            await context.SaveChangesAsync();
        }
    }
}
