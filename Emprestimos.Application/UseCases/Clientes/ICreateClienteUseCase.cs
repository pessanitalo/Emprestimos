using Emprestimos.Application.DTOs;
using Emprestimos.Domain.Common;

namespace Emprestimos.Application.UseCases.Clientes
{
    public interface ICreateClienteUseCase
    {
        Task<Result<string>> AddAsync(ClienteDTO clienteDTO);
    }
}
