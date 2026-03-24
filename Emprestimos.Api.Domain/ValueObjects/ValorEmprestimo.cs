using Emprestimos.Domain.Validation;

namespace Emprestimos.Domain.ValueObjects
{
    public class ValorEmprestimo
    {
        public decimal Valor { get; set; }
        public ValorEmprestimo(decimal valor)
        {
            DomainExceptionValidation.When(valor <= 0,
               "O valor a ser solicitado é obrigatório.");

            DomainExceptionValidation.When(valor <= 400,
                "O valor do emprestimo deve ser maior que quinhentos reais.");
            Valor = valor;
        }
    }
}
