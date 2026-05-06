using BancoDigital.Domain.Entities;
using BancoDigital.Domain.Services;
using FluentAssertions;
using Xunit;

namespace BancoDigital.Tests;

public class AnaliseContratacaoServiceTests
{
    [Fact]
    public void Score_PfComBoaRenda_RetornaScoreElevado()
    {
        var pf = new PessoaFisica
        {
            Nome = "Teste",
            Email = "t@t.com",
            Telefone = "1",
            DataNascimento = new DateTime(1990, 1, 1),
            RendaMensal = 20_000m,
            CriadoEm = DateTime.UtcNow.AddYears(-2)
        };

        var score = AnaliseContratacaoService.CalcularScore(pf, 5_000m);
        score.Should().BeGreaterThan(700);
    }

    [Fact]
    public void Emprestimo_AcimaDoLimite_Reprovado()
    {
        var pf = new PessoaFisica { Nome = "X", Email = "x@x", Telefone = "1", DataNascimento = new DateTime(1990,1,1), RendaMensal = 5000m };
        var emp = new Emprestimo { Nome = "E", Descricao = "d", LimiteMaximo = 10_000m, PrazoMaximoMeses = 24, TaxaJurosMensal = 0.02m };

        var r = AnaliseContratacaoService.Analisar(pf, emp, 50_000m, 12);
        r.Status.Should().Be(StatusContratacao.Reprovada);
    }

    [Fact]
    public void MaquinaCartao_PjAltoFaturamento_AjustaMdr()
    {
        var pj = new PessoaJuridica
        {
            Nome = "X",
            Email = "x@x",
            Telefone = "1",
            Cnpj = "11222333000181",
            RazaoSocial = "X",
            FaturamentoMensal = 250_000m,
            CriadoEm = DateTime.UtcNow.AddYears(-1)
        };
        var maq = new MaquinaDeCartao
        {
            Nome = "M",
            Descricao = "d",
            TaxaMdrCredito = 0.0299m,
            TaxaMdrDebito = 0.0149m,
            AluguelMensal = 50m
        };

        var r = AnaliseContratacaoService.Analisar(pj, maq, 0m, null);
        r.Status.Should().Be(StatusContratacao.Aprovada);
        r.TaxaAplicada.Should().BeLessThan(0.0299m);
    }
}
