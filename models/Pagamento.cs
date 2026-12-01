using SistemaAcademia.Exceptions;

namespace SistemaAcademia.Models;

public class Pagamento
{
    // [PILAR 2: ENCAPSULAMENTO]
    public string DescricaoPlano { get; }
    public decimal Valor { get; }
    public DateTime DataVencimento { get; }
    public bool Pago { get; private set; }

    public Pagamento(string descricaoPlano, decimal valor, DateTime dataVencimento)
    {
        if (string.IsNullOrWhiteSpace(descricaoPlano))
            throw new AcademiaException("A descrição do plano no pagamento é obrigatória.");

        if (valor <= 0)
            throw new AcademiaException("O valor do pagamento deve ser maior que zero.");

        DescricaoPlano = descricaoPlano.Trim();
        Valor = valor;
        DataVencimento = dataVencimento;
        Pago = false;
    }

    public void ConfirmarPagamento()
    {
        if (Pago)
            throw new AcademiaException("Esta fatura já foi paga.");

        Pago = true;
    }

    public string Resumo()
    {
        string status = Pago ? "PAGO" : "PENDENTE";
        return $"Plano: {DescricaoPlano} | Valor: R$ {Valor:F2} | Vencimento: {DataVencimento:dd/MM/yyyy} | Status: {status}";
    }
}
