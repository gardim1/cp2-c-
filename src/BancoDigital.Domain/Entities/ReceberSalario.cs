namespace BancoDigital.Domain.Entities;

public class ReceberSalario : Produto
{
    public string CnpjEmpregadora { get; set; } = null!;
    public decimal SalarioBruto { get; set; }

    public override string TipoProduto => "RECEBER_SALARIO";
}
