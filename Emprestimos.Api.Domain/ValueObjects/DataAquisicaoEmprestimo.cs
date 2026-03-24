using Emprestimos.Domain.Validation;

namespace Emprestimos.Domain.ValueObjects
{
    public class DataAquisicaoEmprestimo
    {
        public DateTime Data { get; set; }

        public DataAquisicaoEmprestimo(DateTime data)
        {
            DomainExceptionValidation.When(data.Date > DateTime.Now.Date,
              "A data de aquisição não pode ser menor que a data atual.");
            Data = data;
        }
    }
}
