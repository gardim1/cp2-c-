using BancoDigital.Api.Dtos;
using BancoDigital.Domain.Entities;
using BancoDigital.Domain.Messages;
using BancoDigital.Infrastructure.Data;
using BancoDigital.Infrastructure.Messaging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BancoDigital.Api.Controllers;

[ApiController]
[Route("api/contratacoes")]
public class ContratacoesController : ControllerBase
{
    private readonly BancoDbContext _db;
    private readonly IContratacaoPublisher _publisher;
    private readonly ILogger<ContratacoesController> _logger;

    public ContratacoesController(BancoDbContext db, IContratacaoPublisher publisher, ILogger<ContratacoesController> logger)
    {
        _db = db;
        _publisher = publisher;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ContratacaoResponse), StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Solicitar([FromBody] CriarContratacaoRequest req)
    {
        var cliente = await _db.Clientes.FindAsync(req.ClienteId);
        if (cliente is null)
            return NotFound(new { message = $"Cliente {req.ClienteId} não encontrado." });

        var produto = await _db.Produtos.FindAsync(req.ProdutoId);
        if (produto is null)
            return NotFound(new { message = $"Produto {req.ProdutoId} não encontrado." });

        if (!produto.Ativo)
            return BadRequest(new { message = "Produto inativo." });

        var contratacao = new Contratacao
        {
            ClienteId = req.ClienteId,
            ProdutoId = req.ProdutoId,
            ValorSolicitado = req.ValorSolicitado,
            PrazoMeses = req.PrazoMeses,
            Status = StatusContratacao.Pendente,
            SolicitadaEm = DateTime.UtcNow
        };
        _db.Contratacoes.Add(contratacao);
        await _db.SaveChangesAsync();

        try
        {
            await _publisher.PublishAsync(new ContratacaoSolicitadaMessage
            {
                ContratacaoId = contratacao.Id,
                ClienteId = contratacao.ClienteId,
                ProdutoId = contratacao.ProdutoId,
                TipoProduto = produto.TipoProduto,
                ValorSolicitado = contratacao.ValorSolicitado,
                PrazoMeses = contratacao.PrazoMeses,
                SolicitadaEm = contratacao.SolicitadaEm
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao publicar contratação {Id} no RabbitMQ", contratacao.Id);
            contratacao.Status = StatusContratacao.Falhou;
            contratacao.Mensagem = "Falha ao enfileirar para processamento.";
            await _db.SaveChangesAsync();
        }

        return AcceptedAtAction(nameof(Buscar), new { id = contratacao.Id }, ToResponse(contratacao, produto.TipoProduto));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ContratacaoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Buscar(int id)
    {
        var c = await _db.Contratacoes
            .Include(x => x.Produto)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (c is null) return NotFound();

        return Ok(ToResponse(c, c.Produto.TipoProduto));
    }

    private static ContratacaoResponse ToResponse(Contratacao c, string tipoProduto) => new()
    {
        Id = c.Id,
        ClienteId = c.ClienteId,
        ProdutoId = c.ProdutoId,
        TipoProduto = tipoProduto,
        ValorSolicitado = c.ValorSolicitado,
        PrazoMeses = c.PrazoMeses,
        Status = c.Status,
        Mensagem = c.Mensagem,
        ScoreCalculado = c.ScoreCalculado,
        TaxaAplicada = c.TaxaAplicada,
        SolicitadaEm = c.SolicitadaEm,
        ProcessadaEm = c.ProcessadaEm
    };
}
