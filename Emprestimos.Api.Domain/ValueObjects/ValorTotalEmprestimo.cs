using Emprestimos.Domain.Entities;
using Emprestimos.Domain.Validation;

namespace Emprestimos.Domain.ValueObjects
{
    public class ValorTotalEmprestimo
    {
        public decimal ValorTotal { get; set; }
        public ValorTotalEmprestimo(decimal valorTotal)
        {
            DomainExceptionValidation.When(valorTotal <= 0,
           "O valor total do emprestimo deve ser maior que zero.");
            ValorTotal = valorTotal;
        }
    }
}
