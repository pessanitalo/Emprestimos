using Emprestimos.Domain.Entities;
using Emprestimos.Domain.Interfaces.Repositories;
using Emprestimos.Infrastructure.Context;

namespace Emprestimos.Infrastructure.Repository
{
    public class EmprestimoRepository : IEmprestimoRepository
    {
        private readonly DataContext _dataContext;

        public EmprestimoRepository(DataContext dataContext)
        {
            _dataContext = dataContext;
        }
        public async Task<Emprestimo> AddAsync(Emprestimo emprestimo)
        {
            _dataContext.Add(emprestimo);
            await _dataContext.SaveChangesAsync();
            return emprestimo;
        }

        public async Task<Emprestimo> GetByIdAsync(int id)
        {
            return await _dataContext.Emprestimos.FindAsync(id);
        }
    }
}
