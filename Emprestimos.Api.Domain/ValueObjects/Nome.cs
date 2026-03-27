using Emprestimos.Domain.Validation;

namespace Emprestimos.Domain.ValueObjects
{
    public class Nome
    {
        public string Valor { get; set; }

        public Nome(string valor)
        {
            DomainExceptionValidation.When(string.IsNullOrEmpty(valor),
                "O nome do cliente é obrigatório.");
            DomainExceptionValidation.When(valor.Length < 3,
                "O nome do cliente precisa ter no minimo tres caracteres.");
            Valor = valor;
        }
    }
}
