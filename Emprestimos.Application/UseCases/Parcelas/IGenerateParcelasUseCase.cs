using Emprestimos.Domain.Common;
using Emprestimos.Domain.Entities;

namespace Emprestimos.Application.UseCases.Parcelas
{
    public interface IGenerateParcelasUseCase
    {
        Task<Result<ICollection<Parcela>>> ExecuteAsync(decimal valorTotal, int quantidadeParcelas, int emprestimoId, decimal valorDaParcela);
    }
}
