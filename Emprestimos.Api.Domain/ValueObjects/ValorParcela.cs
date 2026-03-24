using Emprestimos.Domain.Validation;

namespace Emprestimos.Domain.ValueObjects
{
    public class ValorParcela
    {
        public decimal Parcela { get; set; }
        public ValorParcela(decimal parcela)
        {
            DomainExceptionValidation.When(parcela <= 2,
             "A quantidade de parcela minima é no minimo duas parcelas.");
            Parcela = parcela;
        }
    }
}
