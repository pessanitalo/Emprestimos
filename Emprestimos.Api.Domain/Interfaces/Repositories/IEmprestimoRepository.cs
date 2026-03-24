using Emprestimos.Domain.Entities;

namespace Emprestimos.Domain.Interfaces.Repositories
{
    public interface IEmprestimoRepository
    {
        Task<Emprestimo> AddAsync(Emprestimo cliente);
        Task<Emprestimo> GetByIdAsync(int id);
    }
}
