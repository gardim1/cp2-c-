using BancoDigital.Domain.Entities;

namespace BancoDigital.Domain.Services;

public record ResultadoAnalise(
    StatusContratacao Status,
    string Mensagem,
    int Score,
    decimal? TaxaAplicada);

public static class AnaliseContratacaoService
{
    public static int CalcularScore(Cliente cliente, decimal valorSolicitado)
    {
        var score = 500;

        var idadeRelacionamentoDias = (int)(DateTime.UtcNow - cliente.CriadoEm).TotalDays;
        score += Math.Min(idadeRelacionamentoDias / 30, 100);

        switch (cliente)
        {
            case PessoaFisica pf:
                if (pf.RendaMensal > 0)
                {
                    var razao = pf.RendaMensal == 0 ? 0 : valorSolicitado / pf.RendaMensal;
                    score += razao switch
                    {
                        < 1 => 200,
                        < 3 => 120,
                        < 6 => 50,
                        < 12 => 0,
                        _ => -150
                    };
                }
                var idade = (int)((DateTime.UtcNow - pf.DataNascimento).TotalDays / 365.25);
                if (idade is >= 25 and <= 60) score += 50;
                break;

            case PessoaJuridica pj:
                if (pj.FaturamentoMensal >= 100_000) score += 200;
                else if (pj.FaturamentoMensal >= 30_000) score += 120;
                else if (pj.FaturamentoMensal >= 10_000) score += 60;
                break;
        }

        return Math.Clamp(score, 0, 1000);
    }

    public static ResultadoAnalise Analisar(Cliente cliente, Produto produto, decimal valorSolicitado, int? prazoMeses)
    {
        var score = CalcularScore(cliente, valorSolicitado);

        return produto switch
        {
            Emprestimo e => AnalisarEmprestimo(cliente, e, valorSolicitado, prazoMeses, score),
            MaquinaDeCartao m => AnalisarMaquina(cliente, m, score),
            ReceberSalario r => AnalisarSalario(cliente, r, score),
            _ => new ResultadoAnalise(StatusContratacao.Falhou, "Produto não suportado", score, null)
        };
    }

    private static ResultadoAnalise AnalisarEmprestimo(Cliente cliente, Emprestimo e, decimal valor, int? prazo, int score)
    {
        if (valor <= 0)
            return new(StatusContratacao.Reprovada, "Valor solicitado inválido", score, null);
        if (valor > e.LimiteMaximo)
            return new(StatusContratacao.Reprovada, $"Valor acima do limite máximo do produto (R$ {e.LimiteMaximo:N2})", score, null);
        if (prazo is null || prazo <= 0 || prazo > e.PrazoMaximoMeses)
            return new(StatusContratacao.Reprovada, $"Prazo inválido — máximo {e.PrazoMaximoMeses} meses", score, null);

        if (score < 400)
            return new(StatusContratacao.Reprovada, $"Score insuficiente ({score})", score, null);

        var taxaBase = e.TaxaJurosMensal;
        var ajuste = score switch
        {
            >= 800 => -0.0050m,
            >= 700 => -0.0030m,
            >= 600 => -0.0010m,
            >= 500 => 0m,
            _ => 0.0050m
        };
        var taxaAplicada = Math.Max(0.0010m, taxaBase + ajuste);

        return new(StatusContratacao.Aprovada, $"Empréstimo aprovado — taxa mensal {taxaAplicada:P2}", score, taxaAplicada);
    }

    private static ResultadoAnalise AnalisarMaquina(Cliente cliente, MaquinaDeCartao m, int score)
    {
        if (score < 350)
            return new(StatusContratacao.Reprovada, $"Score insuficiente para liberação da máquina ({score})", score, null);

        var mdrCredito = m.TaxaMdrCredito;
        var faturamento = cliente switch
        {
            PessoaJuridica pj => pj.FaturamentoMensal,
            PessoaFisica pf => pf.RendaMensal,
            _ => 0m
        };

        var ajuste = faturamento switch
        {
            >= 200_000 => -0.0100m,
            >= 50_000 => -0.0050m,
            >= 10_000 => -0.0020m,
            _ => 0m
        };
        var mdrFinal = Math.Max(0.0050m, mdrCredito + ajuste);

        return new(StatusContratacao.Aprovada, $"Máquina aprovada — MDR crédito {mdrFinal:P2}", score, mdrFinal);
    }

    private static ResultadoAnalise AnalisarSalario(Cliente cliente, ReceberSalario r, int score)
    {
        if (string.IsNullOrWhiteSpace(r.CnpjEmpregadora))
            return new(StatusContratacao.Falhou, "CNPJ da empregadora não informado", score, null);
        return new(StatusContratacao.Aprovada, "Convênio salário ativado", score, null);
    }
}
