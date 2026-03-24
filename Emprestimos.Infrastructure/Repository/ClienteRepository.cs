using Emprestimos.Domain.Entities;
using Emprestimos.Domain.Interfaces.Repositories;
using Emprestimos.Infrastructure.Context;

namespace Emprestimos.Infrastructure.Repository
{
    public class ClienteRepository : IClienteRepository
    {

        private readonly DataContext _dataContext;

        public ClienteRepository(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        public async Task AddAsync(Cliente cliente)
        {
            _dataContext.Add(cliente);
            await _dataContext.SaveChangesAsync();
        }

        public async Task<Cliente> GetByIdAsync(int id)
        {
            return await _dataContext.Clientes.FindAsync(id);
        }
    }
}
