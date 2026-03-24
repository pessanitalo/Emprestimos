using Emprestimos.Domain.Validation;
using Emprestimos.Domain.ValueObjects;
using System.Text.Json.Serialization;

namespace Emprestimos.Domain.Entities
{
    public class Cliente
    {
        public int ClienteId { get; set; }
        public Nome Nome { get; set; }
        public Idade Idade { get; set; }
        public Cpf Cpf { get; set; }
        public Score Score { get; set; }
        public Saldo SaldoAtual { get; set; }

        [JsonIgnore]
        public Emprestimo Emprestimo { get; set; }

        public Cliente(string nome, int idade, string cpf, double score, decimal saldoAtual)
        {
            Nome = new Nome(nome);
            Idade = new Idade(idade);
            Cpf = new Cpf(cpf);
            Score = new Score(score);
            SaldoAtual = new Saldo(saldoAtual);
            ValidateDomain();
        }

        private void ValidateDomain()
        {
            var errors = new List<string>();

            // Lança todos os erros de uma vez
            if (errors.Any())
                throw new DomainExceptionValidation(errors);

        }
    }
}
