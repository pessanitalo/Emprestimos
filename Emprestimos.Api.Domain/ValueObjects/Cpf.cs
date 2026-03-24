using Emprestimos.Domain.Validation;

namespace Emprestimos.Domain.ValueObjects
{
    public class Cpf
    {
        public string Numero { get; set; }

        public Cpf(string numero)
        {
            DomainExceptionValidation.When(string.IsNullOrEmpty(numero),
                "CPF é obrigatório.");
            DomainExceptionValidation.When(numero.Length != 11,
                "O cpf precisa ter 11 caracteres.");
            Numero = numero;
        }
    }
}
