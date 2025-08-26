using Dapper;
using DevXpert.Academy.Alunos.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading.Tasks;

namespace DevXpert.Academy.Alunos.API.Helpers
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

            var context = scope.ServiceProvider.GetRequiredService<AlunosContext>();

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

            #region Criar Cursos Exemplos
            await context.Database.GetDbConnection().ExecuteAsync(@"
                INSERT INTO Cursos (Id, Titulo, Valor, Ativo, DataHoraCriacao)
                            VALUES (@Id, @Titulo, @Valor, @Ativo, @DataHoraCriacao)",
                           new
                           {
                               Id = Guid.Parse("4caf0c97-f39c-49ee-bb2a-5b12c0a5e1c5"),
                               Titulo = $"Curso 1",
                               Valor = 100,
                               Ativo = true,
                               DataHoraCriacao = DateTime.UtcNow
                           });

            await context.Database.GetDbConnection().ExecuteAsync(@"
                INSERT INTO CursosAulas (Id, CursoId, DataHoraCriacao)
                                 VALUES (@Id, @CursoId, @DataHoraCriacao)",
                   new
                   {
                       Id = Guid.Parse("aa7d7d82-0204-427d-8a50-3208a0ba5295"),
                       CursoId = Guid.Parse("4caf0c97-f39c-49ee-bb2a-5b12c0a5e1c5"),
                       DataHoraCriacao = DateTime.UtcNow
                   });

            await context.Database.GetDbConnection().ExecuteAsync(@"
                INSERT INTO CursosAulas (Id, CursoId, DataHoraCriacao)
                                 VALUES (@Id, @CursoId, @DataHoraCriacao)",
                   new
                   {
                       Id = Guid.Parse("89c49688-b5d0-4730-8746-461a793b7376"),
                       CursoId = Guid.Parse("4caf0c97-f39c-49ee-bb2a-5b12c0a5e1c5"),
                       DataHoraCriacao = DateTime.UtcNow
                   });


            await context.Database.GetDbConnection().ExecuteAsync(@"
                INSERT INTO Cursos (Id, Titulo, Valor, Ativo, DataHoraCriacao)
                            VALUES (@Id, @Titulo, @Valor, @Ativo, @DataHoraCriacao)",
                           new
                           {
                               Id = Guid.Parse("c0de608f-0fe8-442b-9a2c-0d6dfb996f65"),
                               Titulo = $"Curso 2",
                               Valor = 199.90,
                               Ativo = true,
                               DataHoraCriacao = DateTime.UtcNow
                           });

            await context.Database.GetDbConnection().ExecuteAsync(@"
                INSERT INTO CursosAulas (Id, CursoId, DataHoraCriacao)
                                 VALUES (@Id, @CursoId, @DataHoraCriacao)",
                   new
                   {
                       Id = Guid.Parse("f74ab81e-b057-4f25-9c8e-f2dc4dd06b32"),
                       CursoId = Guid.Parse("c0de608f-0fe8-442b-9a2c-0d6dfb996f65"),
                       DataHoraCriacao = DateTime.UtcNow
                   });

            await context.Database.GetDbConnection().ExecuteAsync(@"
                INSERT INTO Cursos (Id, Titulo, Valor, Ativo, DataHoraCriacao)
                            VALUES (@Id, @Titulo, @Valor, @Ativo, @DataHoraCriacao)",
                           new
                           {
                               Id = Guid.Parse("207b7f1c-fe91-435b-80b1-0d715952bf7b"),
                               Titulo = $"Curso Inativo",
                               Valor = 150,
                               Ativo = false,
                               DataHoraCriacao = DateTime.UtcNow
                           });
            #endregion

            await context.SaveChangesAsync();
        }
    }
}
