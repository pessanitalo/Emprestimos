using Emprestimos.Domain.Validation;

namespace Emprestimos.Domain.ValueObjects
{
    public class DataPagamentoEmprestimo
    {
        public DateTime DataPagamento { get; set; }

        public DataPagamentoEmprestimo(DateTime dataPagamento)
        {
            DomainExceptionValidation.When(dataPagamento.Date <= DateTime.Now.Date,
             "A data de pagamento não pode ser menor que a data atual.");
            DataPagamento = dataPagamento;
        }
    }
}
