using Emprestimos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Emprestimos.Infrastructure.Mappings
{
    public class ClienteMapping : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("Clientes");

            builder.HasKey(c => c.ClienteId);

            builder.Property(c => c.ClienteId)
                .UseIdentityColumn();

            builder.Property(c => c.Nome)
              .IsRequired()
              .HasMaxLength(50)
              .HasColumnType("varchar(50)");

            builder.Property(c => c.Idade)
              .IsRequired()
              .HasColumnType("int");


            builder.Property(c => c.Cpf)
              .IsRequired()
              .HasMaxLength(50)
              .HasColumnType("varchar(11)");

            builder.Property(c => c.Score)
              .IsRequired()
              .HasMaxLength(1)
              .HasColumnType("float");

            builder.Property(c => c.SaldoAtual)
           .IsRequired()
           .HasMaxLength(1)
           .HasColumnType("decimal(18,2)");

            builder.HasOne(c => c.Emprestimo)
            .WithOne(e => e.Cliente)
            .HasForeignKey<Emprestimo>(e => e.ClienteId);
        }
    }
}
