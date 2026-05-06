namespace BancoDigital.Domain.Entities;

public class MaquinaDeCartao : Produto
{
    public decimal TaxaMdrDebito { get; set; }
    public decimal TaxaMdrCredito { get; set; }
    public decimal AluguelMensal { get; set; }

    public override string TipoProduto => "MAQUINA_CARTAO";
}
