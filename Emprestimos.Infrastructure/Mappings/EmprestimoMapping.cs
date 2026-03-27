using Emprestimos.Domain.Entities;
using Emprestimos.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Emprestimos.Infrastructure.Mappings
{
    public class EmprestimoMapping : IEntityTypeConfiguration<Emprestimo>
    {
        public void Configure(EntityTypeBuilder<Emprestimo> builder)
        {
            builder.ToTable("Emprestimos");

            builder.HasKey(c => c.EmprestimoId);

            builder.Property(c => c.EmprestimoId)
                .UseIdentityColumn();

            builder.Property(c => c.ValorEmprestimo)
                    .HasConversion(
                    valorEmprestimo => valorEmprestimo.Valor,
                    valorEmprestimo => new ValorEmprestimo(valorEmprestimo)
                )
                .HasColumnType("decimal(18,2)");

            builder.Property(c => c.QuantidadeParcelas)
                    .HasConversion(
                    quantidadeParcela => quantidadeParcela.Parcela,
                    quantidadeParcela => new QuantidadeParcelas(quantidadeParcela)
                )
                .HasColumnType("int");

            builder.Property(c => c.ValorDaParcela)
                 .HasConversion(
                    valorParcela => valorParcela.Parcela,
                    valorParcela => new ValorParcela(valorParcela)
                )
              .HasColumnType("decimal(18,2)");

            builder.Property(c => c.ValorTotal)
                .HasConversion(
                    valorTotal => valorTotal.ValorTotal,
                    valorTotal => new ValorTotalEmprestimo(valorTotal)
                )
             .HasColumnType("decimal(18,2)");

            builder.Property(e => e.DataAquisicaoEmprestimo)
           .HasConversion(
               data => data.Data,
               valor => new DataAquisicaoEmprestimo(valor)
           )
           .HasColumnType("date");

            builder.Property(c => c.Ativo)
               .IsRequired()
               .HasColumnType("bit");

            // Relacionamento 1 X N
            builder.HasMany(e => e.Parcelas)
            .WithOne(b => b.Emprestimo)
            .HasForeignKey(b => b.EmprestimoId);
        }
    }
}
