using Emprestimos.Domain.Entities;
using Emprestimos.Domain.Interfaces.Repositories;
using Emprestimos.Infrastructure.Context;

namespace Emprestimos.Infrastructure.Repository
{
    public class ParcelaRepository : IParcelaRepository
    {
        private readonly DataContext _dataContext;

        public ParcelaRepository(DataContext dataContext)
        {
            _dataContext = dataContext;
        }
        public async Task AddAsync(ICollection<Parcela> parcelas)
        {
            await _dataContext.AddRangeAsync(parcelas);
            await _dataContext.SaveChangesAsync();
        }
    }
}
