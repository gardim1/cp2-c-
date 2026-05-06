using System.Net;
using System.Net.Http.Json;
using BancoDigital.Api.Dtos;
using BancoDigital.Tests.Helpers;
using FluentAssertions;
using Xunit;

namespace BancoDigital.Tests;

public class ClientesPjTests : IClassFixture<BancoApiFactory>
{
    private readonly BancoApiFactory _factory;

    public ClientesPjTests(BancoApiFactory factory) => _factory = factory;

    private async Task<int> CriarAgenciaAsync(HttpClient client, string numero)
    {
        var resp = await client.PostAsJsonAsync("/api/agencias", new CriarAgenciaRequest
        {
            Numero = numero,
            Nome = "Ag PJ",
            Endereco = "Rua X, 100"
        });
        var ag = await resp.Content.ReadFromJsonAsync<AgenciaResponse>();
        return ag!.Id;
    }

    [Fact]
    public async Task CriarPj_Sucesso_RetornaCreated()
    {
        var client = _factory.CreateClient();
        var agenciaId = await CriarAgenciaAsync(client, "0020");

        var resp = await client.PostAsJsonAsync("/api/clientes/pj", new CriarPessoaJuridicaRequest
        {
            Nome = "Loja XPTO",
            Email = "contato@xpto.com",
            Telefone = "1130000000",
            AgenciaId = agenciaId,
            Cnpj = TestData.CnpjValido1,
            RazaoSocial = "XPTO Comércio Ltda",
            FaturamentoMensal = 50000m
        });

        resp.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await resp.Content.ReadFromJsonAsync<ClienteResponse>();
        body!.Tipo.Should().Be("PJ");
        body.Cnpj.Should().Be("11222333000181");
    }

    [Fact]
    public async Task CriarPj_CnpjDuplicado_RetornaConflict()
    {
        var client = _factory.CreateClient();
        var agenciaId = await CriarAgenciaAsync(client, "0021");

        var req = new CriarPessoaJuridicaRequest
        {
            Nome = "Empresa A",
            Email = "a@example.com",
            Telefone = "1130000001",
            AgenciaId = agenciaId,
            Cnpj = TestData.CnpjValido2,
            RazaoSocial = "Empresa A Ltda",
            FaturamentoMensal = 25000m
        };

        var first = await client.PostAsJsonAsync("/api/clientes/pj", req);
        first.StatusCode.Should().Be(HttpStatusCode.Created);

        var second = await client.PostAsJsonAsync("/api/clientes/pj", req);
        second.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task CriarPj_CnpjInvalido_Retorna400()
    {
        var client = _factory.CreateClient();
        var agenciaId = await CriarAgenciaAsync(client, "0022");

        var resp = await client.PostAsJsonAsync("/api/clientes/pj", new CriarPessoaJuridicaRequest
        {
            Nome = "Empresa Z",
            Email = "z@example.com",
            Telefone = "1130000002",
            AgenciaId = agenciaId,
            Cnpj = "00.000.000/0000-00",
            RazaoSocial = "Empresa Z",
            FaturamentoMensal = 10000m
        });

        resp.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
