using Emprestimos.Domain.Entities;
using Emprestimos.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Emprestimos.Infrastructure.Mappings
{
    public class ParcelaMapping : IEntityTypeConfiguration<Parcela>
    {
        public void Configure(EntityTypeBuilder<Parcela> builder)
        {
            builder.ToTable("Parcelas");

            builder.HasKey(c => c.ParcelaId);

            builder.Property(c => c.ParcelaId)
                .UseIdentityColumn();

            builder.Property(c => c.NumeroParcela)
            .IsRequired()
            .HasColumnType("int");

            builder.Property(c => c.ValorDaParcela)
              .IsRequired()
              .HasMaxLength(1)
              .HasColumnType("decimal(18,2)");

            builder.Property(c => c.DataDePagamento)
                 .HasConversion(
                    dataPagamento => dataPagamento.DataPagamento,
                    dataPagamento => new DataPagamentoEmprestimo(dataPagamento)
                )
            .HasColumnType("date");

            // Relacionamento 1 x 1
            builder.HasOne(e => e.Emprestimo)
            .WithMany(b => b.Parcelas)
            .HasForeignKey(b => b.EmprestimoId);
        }
    }
}
