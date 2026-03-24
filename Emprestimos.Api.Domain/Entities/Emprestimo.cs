
using Emprestimos.Domain.Validation;
using Emprestimos.Domain.ValueObjects;
using System.Text.Json.Serialization;

namespace Emprestimos.Domain.Entities
{
    public class Emprestimo
    {
        public int EmprestimoId { get; set; }

        public ValorEmprestimo ValorEmprestimo { get; set; }

        public QuantidadeParcelas QuantidadeParcelas { get; set; }

        public ValorParcela ValorDaParcela { get; set; }

        public ValorTotalEmprestimo ValorTotal { get; set; }

        public DataAquisicaoEmprestimo DataAquisicaoEmprestimo { get; set; }
        public bool Ativo { get; set; }

        [JsonIgnore]
        public IList<Parcela> Parcelas { get; set; }

        // Mapeamento
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        public Emprestimo() { }

        public Emprestimo(decimal valorEmprestimo, int quantidadeParcelas, DateTime dataAquisicaoEmprestimo)
        {
            ValorEmprestimo = new ValorEmprestimo(valorEmprestimo);
            QuantidadeParcelas = new QuantidadeParcelas(quantidadeParcelas);
            DataAquisicaoEmprestimo = new DataAquisicaoEmprestimo(dataAquisicaoEmprestimo);
            ValidateDomain();
        }

        private void ValidateDomain()
        {
            var errors = new List<string>();

            // Lança todos os erros de uma vez
            if (errors.Any())
                throw new DomainExceptionValidation(errors);

        }

        public decimal CalcularValorTotalComJuros(decimal valorEmprestimo)
        {
            decimal juros = 0.39m;
            return valorEmprestimo + (valorEmprestimo * juros);
        }

        public decimal CalcularValorParcela(decimal valorTotal, int qtdParcelas)
        {
            return valorTotal / qtdParcelas;
        }
    }
}
