using System.ComponentModel.DataAnnotations;

namespace BancoDigital.Api.Dtos;

public class CriarAgenciaRequest
{
    [Required, StringLength(10)]
    public string Numero { get; set; } = null!;

    [Required, StringLength(120)]
    public string Nome { get; set; } = null!;

    [Required, StringLength(200)]
    public string Endereco { get; set; } = null!;
}

public class AgenciaResponse
{
    public int Id { get; set; }
    public string Numero { get; set; } = null!;
    public string Nome { get; set; } = null!;
    public string Endereco { get; set; } = null!;
}
