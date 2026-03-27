using Emprestimos.Domain.Entities;
using Emprestimos.Domain.ValueObjects;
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
             .HasConversion(
                 nome => nome.Valor,
                 valor => new Nome(valor)
             )
             .HasColumnType("varchar(50)")
             .IsRequired();

            builder.Property(c => c.Idade)
                .HasConversion(
                    idade => idade.Valor,
                    valor => new Idade(valor)
                )
                .HasColumnType("int")
                .IsRequired();

            builder.Property(c => c.Cpf)
             .HasConversion(
                 cpf => cpf.Numero,
                 valor => new Cpf(valor)
             )
             .HasColumnType("varchar(11)");

            builder.Property(c => c.Score)
             .HasConversion(
                 score => score.Valor,
                 valor => new Score(valor)
             )
             .HasColumnType("float");

            builder.Property(c => c.SaldoAtual)
                .HasConversion(
                    saldo => saldo.Valor,
                    valor => new Saldo(valor)
                )
                .HasColumnType("decimal(18,2)");

            builder.HasOne(c => c.Emprestimo)
            .WithOne(e => e.Cliente)
            .HasForeignKey<Emprestimo>(e => e.ClienteId);
        }
    }
}
