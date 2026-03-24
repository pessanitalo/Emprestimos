using Emprestimos.Domain.Validation;

namespace Emprestimos.Domain.ValueObjects
{
    public class Saldo
    {
        public decimal Valor { get; set; }
        public Saldo(decimal valor)
        {
            DomainExceptionValidation.When(valor <= 100,
                "O saldo deve ser maior que cem reais.");
            Valor = valor;
        }
    }
}
