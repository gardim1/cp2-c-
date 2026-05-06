using BancoDigital.Api.Dtos;
using BancoDigital.Domain.Entities;
using BancoDigital.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BancoDigital.Api.Controllers;

[ApiController]
[Route("api/agencias")]
public class AgenciasController : ControllerBase
{
    private readonly BancoDbContext _db;

    public AgenciasController(BancoDbContext db) => _db = db;

    [HttpPost]
    [ProducesResponseType(typeof(AgenciaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar([FromBody] CriarAgenciaRequest req)
    {
        if (await _db.Agencias.AnyAsync(a => a.Numero == req.Numero))
            return Conflict(new { message = "Já existe uma agência com este número." });

        var ag = new Agencia { Numero = req.Numero, Nome = req.Nome, Endereco = req.Endereco };
        _db.Agencias.Add(ag);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Buscar), new { id = ag.Id }, ToResponse(ag));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AgenciaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Buscar(int id)
    {
        var ag = await _db.Agencias.FindAsync(id);
        if (ag is null) return NotFound();
        return Ok(ToResponse(ag));
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AgenciaResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar()
    {
        var ags = await _db.Agencias.AsNoTracking().ToListAsync();
        return Ok(ags.Select(ToResponse));
    }

    private static AgenciaResponse ToResponse(Agencia a) => new()
    {
        Id = a.Id,
        Numero = a.Numero,
        Nome = a.Nome,
        Endereco = a.Endereco
    };
}
