using Emprestimos.Application.DTOs;
using Emprestimos.Application.UseCases.Clientes;
using Emprestimos.Application.UseCases.Emprestimos;
using Emprestimos.Application.UseCases.Parcelas;
using Emprestimos.Domain.Common;
using Emprestimos.Domain.Entities;
using Emprestimos.Domain.Interfaces.Repositories;
using Emprestimos.Domain.Validation;
using Emprestimos.Domain.ValueObjects;

namespace Emprestimos.Application.UseCases.Implementations.CreateEmprestimoUseCase
{
    public class CreateEmprestimoUseCase : ICreateEmprestimoUseCase
    {
        private readonly IEmprestimoRepository _emprestimoRepository;
        private readonly IGetClienteByIdUseCase _getClienteByIdUseCase;
        private readonly IGetEmprestimoByIdUseCase _getEmprestimoByIdUseCase;
        private readonly IGenerateParcelasUseCase _generateParcelasUseCase;

        public CreateEmprestimoUseCase(IEmprestimoRepository emprestimoRepository, IGetClienteByIdUseCase getClienteByIdUseCase,
            IGetEmprestimoByIdUseCase getEmprestimoByIdUseCase, IGenerateParcelasUseCase generateParcelasUseCase)
        {
            _emprestimoRepository = emprestimoRepository;
            _getClienteByIdUseCase = getClienteByIdUseCase;
            _getEmprestimoByIdUseCase = getEmprestimoByIdUseCase;
            _generateParcelasUseCase = generateParcelasUseCase;

        }

        public async Task<Result<Emprestimo>> AddAsync(EmprestimoDTO dto, int id)
        {
            try
            {
                var emprestimoIsTrue = await _getEmprestimoByIdUseCase.GetByIdAsync(id);

                if (emprestimoIsTrue.Success && emprestimoIsTrue.Data.Ativo)
                {
                    return Result<Emprestimo>.Fail("Já existe um emprestimo ativo para esse cliente.");
                }

                var clienteResult = await _getClienteByIdUseCase.GetByIdAsync(id);
                if (!clienteResult.Success)
                    return Result<Emprestimo>.Fail(clienteResult.Error);

                // 3. Cria e salva o empréstimo
                var newEmprestimo = Emprestimo.Criar(dto.ValorEmprestimo, dto.QuantidadeParcelas, clienteResult.Data.ClienteId);
                var novoEmprestimo = await _emprestimoRepository.AddAsync(newEmprestimo);

                // gera as parcelas
                await _generateParcelasUseCase.ExecuteAsync(
                    newEmprestimo.ValorTotal.ValorTotal, // ← usa newEmprestimo!
                    dto.QuantidadeParcelas,
                    novoEmprestimo.EmprestimoId,
                    newEmprestimo.ValorDaParcela.Parcela);

                return Result<Emprestimo>.Ok(novoEmprestimo);
            }
            catch (DomainExceptionValidation ex)
            {
                return Result<Emprestimo>.Fail(ex.Message);
            }
        }
    }
}
