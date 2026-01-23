using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.ValueObjects;

namespace MinimalApi.Infrastructure.Data.Configurations;

public class ProdutoConfiguration : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.ToTable("Produtos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.NomeProduto)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Preco)
            .HasConversion(
                v => v.Valor,
                v => Dinheiro.Criar(v))
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(p => p.Quantidade)
            .HasConversion(
                v => v.Valor,
                v => Quantidade.Criar(v))
            .IsRequired();

        builder.Property(p => p.Valor)
            .HasConversion(
                v => v.Valor,
                v => Dinheiro.Criar(v))
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(p => p.Descricao)
            .HasMaxLength(1000);

        builder.Property(p => p.CriadoEm)
            .IsRequired();

        builder.Ignore(p => p.ItensPedido);
    }
}
