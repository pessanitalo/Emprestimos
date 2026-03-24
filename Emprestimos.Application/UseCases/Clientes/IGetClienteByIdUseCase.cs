using Emprestimos.Domain.Common;
using Emprestimos.Domain.Entities;

namespace Emprestimos.Application.UseCases.Clientes
{
    public interface IGetClienteByIdUseCase
    {
        Task<Result<Cliente>> GetByIdAsync(int id);
    }
}
