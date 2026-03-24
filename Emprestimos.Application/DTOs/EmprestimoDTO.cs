namespace Emprestimos.Application.DTOs
{
    public class EmprestimoDTO
    {
        public decimal ValorEmprestimo { get; set; }

        public int QuantidadeParcelas { get; set; }

        public DateTime DataAquisicaoEmprestimo { get; set; }
    }
}
