using Emprestimos.Domain.Entities;

namespace Emprestimos.Domain.Interfaces.Repositories
{
    public interface IParcelaRepository
    {
        Task AddAsync(ICollection<Parcela> parcelas);
    }
}
