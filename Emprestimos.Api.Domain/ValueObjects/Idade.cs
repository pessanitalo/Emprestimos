using Emprestimos.Domain.Validation;

namespace Emprestimos.Domain.ValueObjects
{
    public class Idade
    {
        public int Valor { get; set; }

        public Idade(int valor)
        {
            DomainExceptionValidation.When(valor <= 0,
              "A idade do cliente é obrigatória.");
            DomainExceptionValidation.When(valor < 18,
                "O cliente precisa ser maior que dezoito anos.");
            Valor = valor;
        }
    }
}
