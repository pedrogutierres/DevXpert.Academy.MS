using DevXpert.Academy.Financeiro.Domain.Alunos;
using DevXpert.Academy.Financeiro.Domain.Alunos.Interfaces;

namespace DevXpert.Academy.Financeiro.Data.Repositories
{
    public class AlunoRepository : Repository<Aluno>, IAlunoRepository
    {
        public AlunoRepository(FinanceiroContext context) : base(context)
        { }
    }
}
