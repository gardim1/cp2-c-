using BancoDigital.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BancoDigital.Infrastructure.Data.Configurations;

public class ProdutoConfiguration : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> b)
    {
        b.ToTable("PRODUTOS");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("ID").ValueGeneratedOnAdd();
        b.Property(x => x.Nome).HasColumnName("NOME").HasMaxLength(120).IsRequired();
        b.Property(x => x.Descricao).HasColumnName("DESCRICAO").HasMaxLength(400).IsRequired();
        b.Property(x => x.Ativo)
            .HasColumnName("ATIVO")
            .HasColumnType("NUMBER(1)")
            .HasConversion<int>()
            .IsRequired();

        b.HasDiscriminator<string>("TIPO_PRODUTO")
            .HasValue<MaquinaDeCartao>("MAQUINA_CARTAO")
            .HasValue<ReceberSalario>("RECEBER_SALARIO")
            .HasValue<Emprestimo>("EMPRESTIMO");
    }
}

public class MaquinaDeCartaoConfiguration : IEntityTypeConfiguration<MaquinaDeCartao>
{
    public void Configure(EntityTypeBuilder<MaquinaDeCartao> b)
    {
        b.Property(x => x.TaxaMdrDebito).HasColumnName("MDR_DEBITO").HasPrecision(6, 4);
        b.Property(x => x.TaxaMdrCredito).HasColumnName("MDR_CREDITO").HasPrecision(6, 4);
        b.Property(x => x.AluguelMensal).HasColumnName("ALUGUEL_MENSAL").HasPrecision(18, 2);
    }
}

public class ReceberSalarioConfiguration : IEntityTypeConfiguration<ReceberSalario>
{
    public void Configure(EntityTypeBuilder<ReceberSalario> b)
    {
        b.Property(x => x.CnpjEmpregadora).HasColumnName("CNPJ_EMPREGADORA").HasMaxLength(18);
        b.Property(x => x.SalarioBruto).HasColumnName("SALARIO_BRUTO").HasPrecision(18, 2);
    }
}

public class EmprestimoConfiguration : IEntityTypeConfiguration<Emprestimo>
{
    public void Configure(EntityTypeBuilder<Emprestimo> b)
    {
        b.Property(x => x.TaxaJurosMensal).HasColumnName("TAXA_JUROS_MENSAL").HasPrecision(6, 4);
        b.Property(x => x.PrazoMaximoMeses).HasColumnName("PRAZO_MAX_MESES");
        b.Property(x => x.LimiteMaximo).HasColumnName("LIMITE_MAXIMO").HasPrecision(18, 2);
    }
}
