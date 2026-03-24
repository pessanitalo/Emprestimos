using Emprestimos.Application.UseCases.Clientes;
using Emprestimos.Domain.Common;
using Emprestimos.Domain.Entities;
using Emprestimos.Domain.Interfaces.Repositories;

namespace Emprestimos.Application.UseCases.Implementations.CreateClienteUseCase
{
    public class GetClienteByIdUseCase : IGetClienteByIdUseCase
    {
        private readonly IClienteRepository _clienteRepository;

        public GetClienteByIdUseCase(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }
        public async Task<Result<Cliente>> GetByIdAsync(int id)
        {
            try
            {
                var cliente = await _clienteRepository.GetByIdAsync(id);

                if (cliente == null)
                    return Result<Cliente>.Fail("Cliente não encontrado.");

                return Result<Cliente>.Ok(cliente);
            }
            catch (Exception)
            {
                return Result<Cliente>.Fail("Erro ao buscar cliente.");
            }
        }

    }
}
