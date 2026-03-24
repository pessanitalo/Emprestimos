using Emprestimos.Application.DTOs;
using Emprestimos.Domain.Common;
using Emprestimos.Domain.Entities;

namespace Emprestimos.Application.UseCases.Emprestimos
{
    public interface ICreateEmprestimoUseCase
    {
        Task<Result<Emprestimo>> AddAsync(EmprestimoDTO emprestimoDTO, int id);
    }
}
