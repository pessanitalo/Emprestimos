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

        protected Cliente() { }

        public Cliente(string nome, int idade, string cpf, double score, decimal saldoAtual)
        {
            Nome = new Nome(nome);
            Idade = new Idade(idade);
            Cpf = new Cpf(cpf);
            Score = new Score(score);
            SaldoAtual = new Saldo(saldoAtual);
        }
    }
}
