namespace BancoDigital.Domain.Entities;

public class Emprestimo : Produto
{
    public decimal TaxaJurosMensal { get; set; }
    public int PrazoMaximoMeses { get; set; }
    public decimal LimiteMaximo { get; set; }

    public override string TipoProduto => "EMPRESTIMO";
}
