using Emprestimos.Domain.Entities;
using Emprestimos.Domain.Validation;
using Emprestimos.Domain.ValueObjects;
using FluentAssertions;

namespace Emprestimos.Tests.ClienteTests
{
    public class CreateClienteTests
    {

        [Fact]
        public void DeveValidarNomeNulo()
        {
            Action action = () => new Nome(null); // ok
            action.Should().Throw<DomainExceptionValidation>()
                .WithMessage("*O nome do cliente é obrigatório.*");
        }

        [Fact]
        public void DeveValidarOTamanhoMinimoDeCaracteres()
        {
            Action action = () => new Nome("it");
            action.Should().Throw<DomainExceptionValidation>() //ok
                .WithMessage("*O nome do cliente precisa ter no minimo tres caracteres.*");
        }

        [Fact]
        public void ValidarIdadeObrigatoria()
        {
            Action action = () => new Idade(0);
            action.Should().Throw<DomainExceptionValidation>()
                .WithMessage("*A idade do cliente é obrigatória.*");
        }


        [Fact]
        public void DeveValidaIdadeMinima()
        {
            Action action = () => new Idade(15);
            action.Should().Throw<DomainExceptionValidation>()
                .WithMessage("*O cliente precisa ser maior que dezoito anos.*");
        }

        [Fact]
        public void DeveValidarOCpf()
        {
            Action action = () => new Cpf("123");
            action.Should().Throw<DomainExceptionValidation>()
                .WithMessage("*O cpf precisa ter 11 caracteres.*");
        }

        [Fact]
        public void DeveValidarOScore()
        {
            Action action = () => new Score(0); // ok
            action.Should().Throw<DomainExceptionValidation>()
                .WithMessage("*O score deve ser maior que zero.*");
        }

        [Fact]
        public void DeveValidarSaldoMinio()
        {
            Action action = () => new Saldo(0); 
            action.Should().Throw<DomainExceptionValidation>()
                .WithMessage("*O saldo deve ser maior que cem reais.*");
        }

        [Fact]
        public void Deve_criar_um_cliente_com_sucessoa()
        {
            var assinatura = new Cliente("João Silva", 18, "23024189807", 10, 200);
            assinatura.Should().NotBeNull();
        }
    }
}
