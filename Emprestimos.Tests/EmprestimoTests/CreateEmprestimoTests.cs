using Emprestimos.Application.DTOs;
using Emprestimos.Application.UseCases.Clientes;
using Emprestimos.Application.UseCases.Emprestimos;
using Emprestimos.Application.UseCases.Implementations.CreateEmprestimoUseCase;
using Emprestimos.Application.UseCases.Parcelas;
using Emprestimos.Domain.Common;
using Emprestimos.Domain.Entities;
using Emprestimos.Domain.Interfaces.Repositories;
using Emprestimos.Domain.Validation;
using Emprestimos.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace Emprestimos.Tests.EmprestimoTests
{
    public class CreateEmprestimoTests
    {

        private readonly Mock<IEmprestimoRepository> _repositoryMock;
        private readonly Mock<IGetClienteByIdUseCase> _getClienteMock;
        private readonly Mock<IGetEmprestimoByIdUseCase> _getEmprestimoMock;
        private readonly Mock<IGenerateParcelasUseCase> _generateParcelasMock;
        private readonly CreateEmprestimoUseCase _useCase;

        public CreateEmprestimoTests()
        {
            _repositoryMock = new Mock<IEmprestimoRepository>();
            _getClienteMock = new Mock<IGetClienteByIdUseCase>();
            _getEmprestimoMock = new Mock<IGetEmprestimoByIdUseCase>();
            _generateParcelasMock = new Mock<IGenerateParcelasUseCase>();

            _useCase = new CreateEmprestimoUseCase(
                _repositoryMock.Object,
                _getClienteMock.Object,
                _getEmprestimoMock.Object,
                _generateParcelasMock.Object
            );
        }

        [Fact]
        public void ValidarValorMinimoObrigatorio()
        {
            Action action = () => new ValorEmprestimo(0);
            action.Should().Throw<DomainExceptionValidation>()
                .WithMessage("*O valor a ser solicitado é obrigatório.*");
        }

        [Fact]
        public void ValidarValorMinimo()
        {
            Action action = () => new ValorEmprestimo(400);
            action.Should().Throw<DomainExceptionValidation>()
                .WithMessage("*O valor do emprestimo deve ser maior que quinhentos reais.*");
        }

        [Fact]
        public void ValidarQuantidadeMinimaDeParcela()
        {
            Action action = () => new QuantidadeParcelas(1);
            action.Should().Throw<DomainExceptionValidation>()
                .WithMessage("*A quantidade de parcela minima é no minimo duas parcelas.*");
        }


        [Fact]
        public void ValidarDataDeAquisicaoDoEmprestimo()
        {
            Action action = () => new DataAquisicaoEmprestimo(DateTime.Now.AddDays(1));
            action.Should().Throw<DomainExceptionValidation>()
                .WithMessage("*A data de aquisição não pode ser menor que a data atual.*");
        }

        [Fact]
        public void Emprestimo_CalcularValorParcela_DeveCalcularCorretamente()
        {
            var emprestimo = new Emprestimo();
            var resultado = emprestimo.CalcularValorParcela(1000, 10);
            resultado.Should().Be(100);
        }

        [Fact]
        public void Emprestimo_CalcularValorTotalComJuros_DeveCalcularCorretamente()
        {
            var emprestimo = new Emprestimo();
            var resultado = emprestimo.CalcularValorTotalComJuros(1000);
            resultado.Should().Be(1390);
        }

        [Fact]
        public void Emprestimo_CalcularValorParcela_ComValorAlto_DeveCalcularCorretamente()
        {
            var emprestimo = new Emprestimo();
            var resultado = emprestimo.CalcularValorParcela(1390, 10);
            resultado.Should().Be(139);
        }

        [Fact]
        public async Task AddAsync_ClienteNaoEncontrado_DeveRetornarErro()
        {
            // Arrange - simula cliente não encontrado

            _getEmprestimoMock.Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(Result<Emprestimo>.Fail("Não encontrado."));

            _getClienteMock.Setup(x => x.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync(Result<Cliente>.Fail("Cliente não encontrado."));

            // Act
            var resultado = await _useCase.AddAsync(new EmprestimoDTO
            {
                ValorEmprestimo = 1000,
                QuantidadeParcelas = 10,
                DataAquisicaoEmprestimo = DateTime.Now.AddDays(-2)
            }, 1);

            // Assert
            resultado.Success.Should().BeFalse();
            resultado.Error.Should().Be("Cliente não encontrado.");
        }

        [Fact]
        public async Task AddAsync_DadosValidos_DeveRetornarSucesso()
        {
            // Arrange - simula cliente encontrado
            _getEmprestimoMock.Setup(x => x.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync(Result<Emprestimo>.Fail("Cliente não encontrado."));

            _getClienteMock.Setup(x => x.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync(Result<Cliente>.Ok(new Cliente("italo", 38, "23024189807", 10, 1000)));

            _repositoryMock.Setup(x => x.AddAsync(It.IsAny<Emprestimo>()))
                .ReturnsAsync(new Emprestimo());

            // Act
            var resultado = await _useCase.AddAsync(new EmprestimoDTO
            {
                ValorEmprestimo = 1000,
                QuantidadeParcelas = 10,
                DataAquisicaoEmprestimo = DateTime.Now.AddDays(-2)
            }, 1);
            Console.WriteLine("Error " + resultado.Error);
            // Assert
            resultado.Success.Should().BeTrue();
        }
    }
}
