using Emprestimos.Domain.Validation;

namespace Emprestimos.Domain.ValueObjects
{
    public class QuantidadeParcelas
    {
        public int Parcela { get; set; }
        public QuantidadeParcelas(int parcela)
        {
            DomainExceptionValidation.When(parcela <= 2,
             "A quantidade de parcela minima é no minimo duas parcelas.");
            Parcela = parcela;
        }
    }
}
