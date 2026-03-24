using Emprestimos.Domain.Validation;

namespace Emprestimos.Domain.ValueObjects
{
    public class Score
    {
        public double Valor { get; set; }
        public Score(double valor)
        {
            DomainExceptionValidation.When(valor <= 0,
                "O score deve ser maior que zero.");
            Valor = valor;
        }
    }
}
