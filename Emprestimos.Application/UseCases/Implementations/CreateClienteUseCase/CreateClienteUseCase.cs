using Emprestimos.Application.DTOs;
using Emprestimos.Application.UseCases.Clientes;
using Emprestimos.Domain.Common;
using Emprestimos.Domain.Entities;
using Emprestimos.Domain.Interfaces.Repositories;
using Emprestimos.Domain.Validation;

namespace Emprestimos.Application.UseCases.Implementations.CreateClienteUseCase
{
    public class CreateClienteUseCase : ICreateClienteUseCase
    {
        private readonly IClienteRepository _clienteRepository;

        public CreateClienteUseCase(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public async Task<Result<string>> AddAsync(ClienteDTO clienteDTO)
        {
            try
            {
                var cliente = new Cliente(clienteDTO.Nome, clienteDTO.Idade, clienteDTO.Cpf, clienteDTO.Score, clienteDTO.SaldoAtual);

                await _clienteRepository.AddAsync(cliente);
                return Result<string>.Ok("Cliente salvo com sucesso.");
            }
            catch (DomainExceptionValidation ex)
            {
                return Result<string>.Fail(ex.Message);
            }
        }


    }
}
