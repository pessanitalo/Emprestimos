using Emprestimos.Domain.Common;
using Emprestimos.Domain.Entities;

namespace Emprestimos.Application.UseCases.Emprestimos
{
    public interface IGetEmprestimoByIdUseCase
    {
        Task<Result<Emprestimo>> GetByIdAsync(int id);
    }
}
