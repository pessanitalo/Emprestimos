using Emprestimos.Domain.Entities;
using Emprestimos.Domain.Validation;
using Emprestimos.Domain.ValueObjects;
using FluentAssertions;

namespace Emprestimos.Tests.ParcelaTests
{
    public class CreateParcelaTests
    {
        [Fact]
        public void Boleto_DataPagamentoMenorQueDataAtual_DeveLancarException()
        {
            Action action = () => new DataPagamentoEmprestimo(DateTime.Now.AddDays(-5));
            action.Should().Throw<DomainExceptionValidation>()
                .WithMessage("*A data de pagamento não pode ser menor que a data atual.*");
        }

        [Fact]
        public void Boleto_Validar_valor_fatura()
        {
            Action action = () => new Parcela(1, 0, DateTime.Now.AddDays(1));
            action.Should().Throw<DomainExceptionValidation>()
                .WithMessage("*O valor da parcela deve ser maior que zero.*");
        }

        [Fact]
        public void Boleto_Validar_numero_Parcela()
        {
            Action action = () => new Parcela(0, 300, DateTime.Now.AddDays(1));
            action.Should().Throw<DomainExceptionValidation>()
                .WithMessage("*O numero de parcelas deve ser maior que zero.*");
        }

        [Fact]
        public void Boleto_DataPagamentoValida_DeveCriarComSucesso()
        {
            var boleto = new Parcela(1, 150.00m, DateTime.Now.AddDays(1));
            boleto.Should().NotBeNull();
        }
    }
}
