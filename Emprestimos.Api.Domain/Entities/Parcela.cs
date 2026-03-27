using Emprestimos.Domain.Validation;
using Emprestimos.Domain.ValueObjects;

namespace Emprestimos.Domain.Entities
{
    public class Parcela
    {
        public int ParcelaId { get; set; }
        public int NumeroParcela { get; set; }
        public decimal ValorDaParcela { get; set; }
        public DataPagamentoEmprestimo DataDePagamento { get; set; }

        // mapeamento
        public int EmprestimoId { get; set; }
        public Emprestimo Emprestimo { get; set; }



        public Parcela(int numeroParcela, decimal valorParcela, DateTime dataPagamento)
        {
            NumeroParcela = numeroParcela;
            ValorDaParcela = valorParcela;
            DataDePagamento = new DataPagamentoEmprestimo(dataPagamento);
            ValidateDomain(numeroParcela, valorParcela);
        }

        public Parcela() { }

        private void ValidateDomain(int numeroParcela, decimal valorParcela)
        {
            var errors = new List<string>();

            if (numeroParcela <= 0)
                errors.Add("O numero de parcelas deve ser maior que zero.");

            if (valorParcela <= 0)
                errors.Add("O valor da parcela deve ser maior que zero."); //ok

            // Lança todos os erros de uma vez
            if (errors.Any())
                throw new DomainExceptionValidation(errors);

            NumeroParcela = numeroParcela;
            ValorDaParcela = valorParcela;
        }
    }
}
