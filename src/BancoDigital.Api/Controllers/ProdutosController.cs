using BancoDigital.Api.Dtos;
using BancoDigital.Domain.Entities;
using BancoDigital.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BancoDigital.Api.Controllers;

[ApiController]
[Route("api/produtos")]
public class ProdutosController : ControllerBase
{
    private readonly BancoDbContext _db;

    public ProdutosController(BancoDbContext db) => _db = db;

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProdutoResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar()
    {
        var produtos = await _db.Produtos.AsNoTracking().ToListAsync();
        return Ok(produtos.Select(p => new ProdutoResponse
        {
            Id = p.Id,
            Tipo = p.TipoProduto,
            Nome = p.Nome,
            Descricao = p.Descricao
        }));
    }

    [HttpPost("emprestimo")]
    [ProducesResponseType(typeof(ProdutoResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> CriarEmprestimo([FromBody] CriarEmprestimoRequest req)
    {
        var p = new Emprestimo
        {
            Nome = req.Nome,
            Descricao = req.Descricao,
            TaxaJurosMensal = req.TaxaJurosMensal,
            PrazoMaximoMeses = req.PrazoMaximoMeses,
            LimiteMaximo = req.LimiteMaximo
        };
        _db.Emprestimos.Add(p);
        await _db.SaveChangesAsync();
        return Created($"/api/produtos/{p.Id}", new ProdutoResponse { Id = p.Id, Tipo = p.TipoProduto, Nome = p.Nome, Descricao = p.Descricao });
    }

    [HttpPost("maquina-cartao")]
    [ProducesResponseType(typeof(ProdutoResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> CriarMaquina([FromBody] CriarMaquinaDeCartaoRequest req)
    {
        var p = new MaquinaDeCartao
        {
            Nome = req.Nome,
            Descricao = req.Descricao,
            TaxaMdrDebito = req.TaxaMdrDebito,
            TaxaMdrCredito = req.TaxaMdrCredito,
            AluguelMensal = req.AluguelMensal
        };
        _db.MaquinasDeCartao.Add(p);
        await _db.SaveChangesAsync();
        return Created($"/api/produtos/{p.Id}", new ProdutoResponse { Id = p.Id, Tipo = p.TipoProduto, Nome = p.Nome, Descricao = p.Descricao });
    }
}
