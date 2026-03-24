using Emprestimos.Domain.Entities;
using Emprestimos.Domain.Validation;
using FluentAssertions;

namespace Emprestimos.Tests.ParcelaTests
{
    public class CreateParcelaTests
    {
        [Fact]
        public void Boleto_DataPagamentoMenorQueDataAtual_DeveLancarException()
        {
            Action action = () => new Parcela(1, 150.00m, DateTime.Now.AddDays(-1));
            action.Should().Throw<DomainExceptionValidation>()
                .WithMessage("*A data de pagamento não pode ser menor que a data atual.*");
        }

        [Fact]
        public void Boleto_DataPagamentoIgualDataAtual_DeveLancarException()
        {
            Action action = () => new Parcela( 1, 150.00m, DateTime.Now);
            action.Should().Throw<DomainExceptionValidation>()
                .WithMessage("*A data de pagamento não pode ser menor que a data atual.*");
        }

        [Fact]
        public void Boleto_DataPagamentoValida_DeveCriarComSucesso()
        {
            var boleto = new Parcela(1, 150.00m, DateTime.Now.AddDays(1));
            boleto.Should().NotBeNull();
        }
    }
}
