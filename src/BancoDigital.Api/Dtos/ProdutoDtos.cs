using System.ComponentModel.DataAnnotations;

namespace BancoDigital.Api.Dtos;

public class CriarMaquinaDeCartaoRequest
{
    [Required, StringLength(120)]
    public string Nome { get; set; } = null!;

    [Required, StringLength(400)]
    public string Descricao { get; set; } = null!;

    [Range(0, 1)]
    public decimal TaxaMdrDebito { get; set; }

    [Range(0, 1)]
    public decimal TaxaMdrCredito { get; set; }

    [Range(0, double.MaxValue)]
    public decimal AluguelMensal { get; set; }
}

public class CriarEmprestimoRequest
{
    [Required, StringLength(120)]
    public string Nome { get; set; } = null!;

    [Required, StringLength(400)]
    public string Descricao { get; set; } = null!;

    [Range(0, 1)]
    public decimal TaxaJurosMensal { get; set; }

    [Range(1, 360)]
    public int PrazoMaximoMeses { get; set; }

    [Range(0, double.MaxValue)]
    public decimal LimiteMaximo { get; set; }
}

public class ProdutoResponse
{
    public int Id { get; set; }
    public string Tipo { get; set; } = null!;
    public string Nome { get; set; } = null!;
    public string Descricao { get; set; } = null!;
}
