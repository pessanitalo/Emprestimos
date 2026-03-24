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
                var emprestimo = new Emprestimo(dto.ValorEmprestimo, dto.QuantidadeParcelas, dto.DataAquisicaoEmprestimo);

                var emprestimoIsTrue = await _getEmprestimoByIdUseCase.GetByIdAsync(id);

                if (emprestimoIsTrue.Success && emprestimoIsTrue.Data.Ativo)
                {
                    return Result<Emprestimo>.Fail("Já existe um emprestimo ativo para esse cliente.");
                }

                var clienteResult = await _getClienteByIdUseCase.GetByIdAsync(id);
                if (!clienteResult.Success)
                    return Result<Emprestimo>.Fail(clienteResult.Error);

                // 3. Cria e salva o empréstimo
                var newEmprestimo = CriarEmprestimo(dto, clienteResult.Data.ClienteId);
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

        private Emprestimo CriarEmprestimo(EmprestimoDTO dto, int clienteId)
        {
            var emprestimo = new Emprestimo(dto.ValorEmprestimo, dto.QuantidadeParcelas, dto.DataAquisicaoEmprestimo);

            emprestimo.ClienteId = clienteId;
            emprestimo.DataAquisicaoEmprestimo = new DataAquisicaoEmprestimo(DateTime.Now);
            emprestimo.Ativo = true;

            // ← calcula os valores como decimal primeiro
            var valorTotal = emprestimo.CalcularValorTotalComJuros(dto.ValorEmprestimo);
            var valorParcela = emprestimo.CalcularValorParcela(valorTotal, dto.QuantidadeParcelas);

            // ← depois cria os Value Objects
            emprestimo.ValorTotal = new ValorTotalEmprestimo(valorTotal);
            emprestimo.ValorDaParcela = new ValorParcela(valorParcela);

            return emprestimo;
        }
    }
}
