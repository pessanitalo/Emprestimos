using Emprestimos.Domain.Entities;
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
                .IsRequired()
                .HasMaxLength(1)
                .HasColumnType("decimal(18,2)");

            builder.Property(c => c.QuantidadeParcelas)
                .IsRequired()
                .HasColumnType("int");

            builder.Property(c => c.ValorDaParcela)
              .IsRequired()
              .HasMaxLength(1)
              .HasColumnType("decimal(18,2)");

            builder.Property(c => c.ValorTotal)
             .IsRequired()
             .HasMaxLength(1)
             .HasColumnType("decimal(18,2)");

            builder.Property(c => c.DataAquisicaoEmprestimo)
                .IsRequired()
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
