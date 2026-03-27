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

        public static Emprestimo Criar(decimal valorEmprestimo, int quantidadeParcelas, int clienteId)
        {
            var emprestimo = new Emprestimo();

            emprestimo.ClienteId = clienteId;
            emprestimo.ValorEmprestimo = new ValorEmprestimo(valorEmprestimo);
            emprestimo.QuantidadeParcelas = new QuantidadeParcelas(quantidadeParcelas);
            emprestimo.DataAquisicaoEmprestimo = new DataAquisicaoEmprestimo(DateTime.Now);

            // ← a entidade calcula seus próprios valores!
            var valorTotal = valorEmprestimo + (valorEmprestimo * 0.39m);
            emprestimo.ValorTotal = new ValorTotalEmprestimo(valorTotal);
            emprestimo.ValorDaParcela = new ValorParcela(valorTotal / quantidadeParcelas);
            emprestimo.Ativo = true;

            return emprestimo;
        }

        public Emprestimo() { }

        public Emprestimo(decimal valorEmprestimo, int quantidadeParcelas, DateTime dataAquisicaoEmprestimo)
        {
            ValorEmprestimo = new ValorEmprestimo(valorEmprestimo);
            QuantidadeParcelas = new QuantidadeParcelas(quantidadeParcelas);
            DataAquisicaoEmprestimo = new DataAquisicaoEmprestimo(dataAquisicaoEmprestimo);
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
