using System.Net;
using System.Net.Http.Json;
using BancoDigital.Api.Dtos;
using BancoDigital.Tests.Helpers;
using FluentAssertions;
using Xunit;

namespace BancoDigital.Tests;

public class ClientesPfTests : IClassFixture<BancoApiFactory>
{
    private readonly BancoApiFactory _factory;

    public ClientesPfTests(BancoApiFactory factory) => _factory = factory;

    private async Task<int> CriarAgenciaAsync(HttpClient client, string numero = "0001")
    {
        var resp = await client.PostAsJsonAsync("/api/agencias", new CriarAgenciaRequest
        {
            Numero = numero,
            Nome = "Agência Centro",
            Endereco = "Av. Paulista, 1000"
        });
        resp.StatusCode.Should().Be(HttpStatusCode.Created);
        var ag = await resp.Content.ReadFromJsonAsync<AgenciaResponse>();
        return ag!.Id;
    }

    [Fact]
    public async Task CriarPf_Sucesso_RetornaCreated()
    {
        var client = _factory.CreateClient();
        var agenciaId = await CriarAgenciaAsync(client, "0010");

        var resp = await client.PostAsJsonAsync("/api/clientes/pf", new CriarPessoaFisicaRequest
        {
            Nome = "João da Silva",
            Email = "joao@example.com",
            Telefone = "11999990000",
            AgenciaId = agenciaId,
            Cpf = TestData.CpfValido1,
            DataNascimento = new DateTime(1990, 1, 15),
            RendaMensal = 8000m
        });

        resp.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await resp.Content.ReadFromJsonAsync<ClienteResponse>();
        body!.Tipo.Should().Be("PF");
        body.Cpf.Should().Be("52998224725");
    }

    [Fact]
    public async Task CriarPf_CpfDuplicado_RetornaConflict()
    {
        var client = _factory.CreateClient();
        var agenciaId = await CriarAgenciaAsync(client, "0011");

        var req = new CriarPessoaFisicaRequest
        {
            Nome = "Maria",
            Email = "maria@example.com",
            Telefone = "11888880000",
            AgenciaId = agenciaId,
            Cpf = TestData.CpfValido2,
            DataNascimento = new DateTime(1985, 5, 5),
            RendaMensal = 5000m
        };

        var first = await client.PostAsJsonAsync("/api/clientes/pf", req);
        first.StatusCode.Should().Be(HttpStatusCode.Created);

        var second = await client.PostAsJsonAsync("/api/clientes/pf", req);
        second.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task CriarPf_AgenciaInexistente_Retorna404()
    {
        var client = _factory.CreateClient();

        var resp = await client.PostAsJsonAsync("/api/clientes/pf", new CriarPessoaFisicaRequest
        {
            Nome = "Sem Agência",
            Email = "x@example.com",
            Telefone = "11111111111",
            AgenciaId = 99_999,
            Cpf = TestData.CpfValido1,
            DataNascimento = new DateTime(1992, 3, 3),
            RendaMensal = 4000m
        });

        resp.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CriarPf_CpfInvalido_Retorna400()
    {
        var client = _factory.CreateClient();
        var agenciaId = await CriarAgenciaAsync(client, "0012");

        var resp = await client.PostAsJsonAsync("/api/clientes/pf", new CriarPessoaFisicaRequest
        {
            Nome = "Inválido",
            Email = "x@example.com",
            Telefone = "11111111111",
            AgenciaId = agenciaId,
            Cpf = "111.111.111-11",
            DataNascimento = new DateTime(1990, 1, 1),
            RendaMensal = 1000m
        });

        resp.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
