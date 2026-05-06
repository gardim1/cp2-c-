using System.Net;
using System.Net.Http.Json;
using BancoDigital.Api.Dtos;
using BancoDigital.Tests.Helpers;
using FluentAssertions;
using Xunit;

namespace BancoDigital.Tests;

public class AgenciasTests : IClassFixture<BancoApiFactory>
{
    private readonly BancoApiFactory _factory;
    public AgenciasTests(BancoApiFactory factory) => _factory = factory;

    [Fact]
    public async Task CriarAgencia_Sucesso_RetornaCreated()
    {
        var client = _factory.CreateClient();
        var resp = await client.PostAsJsonAsync("/api/agencias", new CriarAgenciaRequest
        {
            Numero = "9001",
            Nome = "Ag Teste",
            Endereco = "Av. Brasil, 1"
        });
        resp.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task BuscarAgencia_Inexistente_Retorna404()
    {
        var client = _factory.CreateClient();
        var resp = await client.GetAsync("/api/agencias/99999");
        resp.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
