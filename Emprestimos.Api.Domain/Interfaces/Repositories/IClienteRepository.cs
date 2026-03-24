using Emprestimos.Domain.Common;
using Emprestimos.Domain.Entities;

namespace Emprestimos.Domain.Interfaces.Repositories
{
    public interface IClienteRepository
    {
        Task AddAsync(Cliente cliente);
        Task<Cliente> GetByIdAsync(int id);
    }
}
