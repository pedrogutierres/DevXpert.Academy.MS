using DevXpert.Academy.Alunos.Domain.Cursos;
using DevXpert.Academy.Alunos.Domain.Cursos.Interfaces;

namespace DevXpert.Academy.Alunos.Data.Repositories
{
    public class CursoRepository : Repository<Curso>, ICursoRepository
    {
        public CursoRepository(AlunosContext context) : base(context)
        { }
    }
}
