using Emprestimos.Domain.Validation;

namespace Emprestimos.Domain.ValueObjects
{
    public class Nome
    {
        public string nome { get; set; }

        public Nome(string palavra)
        {
            DomainExceptionValidation.When(string.IsNullOrEmpty(palavra),
                "O nome do cliente é obrigatório.");
            DomainExceptionValidation.When(palavra.Length < 3,
                "O nome do cliente precisa ter no minimo tres caracteres.");
            nome = palavra;
        }
    }
}
