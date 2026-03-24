using Emprestimos.Application.UseCases.Emprestimos;
using Emprestimos.Domain.Common;
using Emprestimos.Domain.Entities;
using Emprestimos.Domain.Interfaces.Repositories;

namespace Emprestimos.Application.UseCases.Implementations.CreateEmprestimoUseCase
{
    public class GetEmprestimoByIdUseCase : IGetEmprestimoByIdUseCase
    {
        private readonly IEmprestimoRepository _emprestimoRepository;

        public GetEmprestimoByIdUseCase(IEmprestimoRepository emprestimoRepository)
        {
            _emprestimoRepository = emprestimoRepository;
        }

        public async Task<Result<Emprestimo>> GetByIdAsync(int id)
        {
            try
            {
                var emprestimo = await _emprestimoRepository.GetByIdAsync(id);

                if (emprestimo == null)
                    return Result<Emprestimo>.Fail("Cliente não encontrado.");

                return Result<Emprestimo>.Ok(emprestimo);
            }
            catch (Exception)
            {
                return Result<Emprestimo>.Fail("Erro ao buscar cliente.");
            }
        }
    }
}
