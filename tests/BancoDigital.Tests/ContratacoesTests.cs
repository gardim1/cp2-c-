using System.Net;
using System.Net.Http.Json;
using BancoDigital.Api.Dtos;
using BancoDigital.Domain.Entities;
using BancoDigital.Domain.Services;
using BancoDigital.Infrastructure.Data;
using BancoDigital.Tests.Helpers;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BancoDigital.Tests;

public class ContratacoesTests : IDisposable
{
    private readonly BancoApiFactory _factory;

    public ContratacoesTests() => _factory = new BancoApiFactory();

    public void Dispose() => _factory.Dispose();

    private async Task<(int agenciaId, int clienteId, int produtoId)> SetupAsync(HttpClient client, string sufixo)
    {
        var ag = await client.PostAsJsonAsync("/api/agencias", new CriarAgenciaRequest
        {
            Numero = $"03{sufixo}",
            Nome = "Ag Contrat",
            Endereco = "Rua Y"
        });
        var agencia = (await ag.Content.ReadFromJsonAsync<AgenciaResponse>())!;

        var pf = await client.PostAsJsonAsync("/api/clientes/pf", new CriarPessoaFisicaRequest
        {
            Nome = "Cliente Contrat",
            Email = "c@example.com",
            Telefone = "11900000000",
            AgenciaId = agencia.Id,
            Cpf = TestData.CpfValido1,
            DataNascimento = new DateTime(1990, 1, 1),
            RendaMensal = 10000m
        });
        var cliente = (await pf.Content.ReadFromJsonAsync<ClienteResponse>())!;

        var prod = await client.PostAsJsonAsync("/api/produtos/emprestimo", new CriarEmprestimoRequest
        {
            Nome = "Empréstimo Pessoal",
            Descricao = "Crédito direto",
            TaxaJurosMensal = 0.025m,
            PrazoMaximoMeses = 24,
            LimiteMaximo = 50000m
        });
        var produto = (await prod.Content.ReadFromJsonAsync<ProdutoResponse>())!;

        return (agencia.Id, cliente.Id, produto.Id);
    }

    [Fact]
    public async Task Contratacao_Valida_PublicaNaFila_RetornaAccepted()
    {
        var client = _factory.CreateClient();
        var (_, clienteId, produtoId) = await SetupAsync(client, "01");

        var resp = await client.PostAsJsonAsync("/api/contratacoes", new CriarContratacaoRequest
        {
            ClienteId = clienteId,
            ProdutoId = produtoId,
            ValorSolicitado = 5000m,
            PrazoMeses = 12
        });

        resp.StatusCode.Should().Be(HttpStatusCode.Accepted);
        var body = await resp.Content.ReadFromJsonAsync<ContratacaoResponse>();
        body!.Status.Should().Be(StatusContratacao.Pendente);
        _factory.Publisher.Mensagens.Should().Contain(m => m.ContratacaoId == body.Id);
    }

    [Fact]
    public async Task Contratacao_ClienteInexistente_Retorna404()
    {
        var client = _factory.CreateClient();
        var (_, _, produtoId) = await SetupAsync(client, "02");

        var resp = await client.PostAsJsonAsync("/api/contratacoes", new CriarContratacaoRequest
        {
            ClienteId = 99_999,
            ProdutoId = produtoId,
            ValorSolicitado = 1000m,
            PrazoMeses = 6
        });

        resp.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Contratacao_ProdutoInexistente_Retorna404()
    {
        var client = _factory.CreateClient();
        var (_, clienteId, _) = await SetupAsync(client, "03");

        var resp = await client.PostAsJsonAsync("/api/contratacoes", new CriarContratacaoRequest
        {
            ClienteId = clienteId,
            ProdutoId = 99_999,
            ValorSolicitado = 1000m,
            PrazoMeses = 6
        });

        resp.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ConsultaStatus_AposProcessamento_RefleteResultado()
    {
        var client = _factory.CreateClient();
        var (_, clienteId, produtoId) = await SetupAsync(client, "04");

        var criar = await client.PostAsJsonAsync("/api/contratacoes", new CriarContratacaoRequest
        {
            ClienteId = clienteId,
            ProdutoId = produtoId,
            ValorSolicitado = 5000m,
            PrazoMeses = 12
        });
        var contrat = (await criar.Content.ReadFromJsonAsync<ContratacaoResponse>())!;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<BancoDbContext>();
            var entity = db.Contratacoes.Single(c => c.Id == contrat.Id);
            var cliente = db.Clientes.Single(c => c.Id == clienteId);
            var produto = db.Produtos.Single(p => p.Id == produtoId);

            var resultado = AnaliseContratacaoService.Analisar(cliente, produto, entity.ValorSolicitado, entity.PrazoMeses);
            entity.Status = resultado.Status;
            entity.Mensagem = resultado.Mensagem;
            entity.ScoreCalculado = resultado.Score;
            entity.TaxaAplicada = resultado.TaxaAplicada;
            entity.ProcessadaEm = DateTime.UtcNow;
            db.SaveChanges();
        }

        var get = await client.GetAsync($"/api/contratacoes/{contrat.Id}");
        get.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = (await get.Content.ReadFromJsonAsync<ContratacaoResponse>())!;
        body.Status.Should().BeOneOf(StatusContratacao.Aprovada, StatusContratacao.Reprovada);
        body.ScoreCalculado.Should().NotBeNull();
        body.ProcessadaEm.Should().NotBeNull();
    }

    [Fact]
    public async Task ConsultaStatus_ContratacaoInexistente_Retorna404()
    {
        var client = _factory.CreateClient();
        var resp = await client.GetAsync("/api/contratacoes/99999");
        resp.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
