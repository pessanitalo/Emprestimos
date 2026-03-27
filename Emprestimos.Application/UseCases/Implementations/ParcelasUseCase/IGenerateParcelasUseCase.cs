using Emprestimos.Application.UseCases.Parcelas;
using Emprestimos.Domain.Common;
using Emprestimos.Domain.Entities;
using Emprestimos.Domain.Interfaces.Repositories;
using Emprestimos.Domain.Validation;
using Emprestimos.Domain.ValueObjects;

namespace Emprestimos.Application.UseCases.Implementations.BoletoUseCase
{
    public class GenerateParcelasUseCase : IGenerateParcelasUseCase
    {
        private readonly IParcelaRepository _parcelaRepository;

        public GenerateParcelasUseCase(IParcelaRepository parcelaRepository)
        {
            _parcelaRepository = parcelaRepository;
        }

        public async Task<Result<ICollection<Parcela>>> ExecuteAsync(decimal valorTotal, int quantidadeParcelas, int emprestimoId, decimal valorDaParcela)
        {
            try
            {
                var parcelas = new List<Parcela>();
                var dataParcela = DateTime.Now;
                var numeroParcela = 1;

                for (int i = 0; i < quantidadeParcelas; i++)
                {
                    var dataVencimentoParcela = dataParcela;
                    var parcela = new Parcela()
                    {
                        ParcelaId = 0,
                        NumeroParcela = numeroParcela + i,
                        EmprestimoId = emprestimoId,
                        ValorDaParcela = valorDaParcela,
                        DataDePagamento = new DataPagamentoEmprestimo(dataVencimentoParcela.AddDays(30))
                    };

                    parcelas.Add(parcela);
                }
                await _parcelaRepository.AddAsync(parcelas);
                return Result<ICollection<Parcela>>.Ok(parcelas);
            }
            catch (DomainExceptionValidation ex)
            {
                return Result<ICollection<Parcela>>.Fail(ex.Message);
            }
        }
    }
}
