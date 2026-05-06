using BancoDigital.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BancoDigital.Infrastructure.Data.Configurations;

public class AgenciaConfiguration : IEntityTypeConfiguration<Agencia>
{
    public void Configure(EntityTypeBuilder<Agencia> b)
    {
        b.ToTable("AGENCIAS");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("ID").ValueGeneratedOnAdd();
        b.Property(x => x.Numero).HasColumnName("NUMERO").HasMaxLength(10).IsRequired();
        b.Property(x => x.Nome).HasColumnName("NOME").HasMaxLength(120).IsRequired();
        b.Property(x => x.Endereco).HasColumnName("ENDERECO").HasMaxLength(200).IsRequired();
        b.HasIndex(x => x.Numero).IsUnique();
    }
}
