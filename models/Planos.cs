namespace NexusFit;

// ABSTRAÇÃO: Plano é uma classe abstrata. Não existe "plano genérico",
// só Mensal, Trimestral ou Anual. Define o "contrato" que todos seguem.
public abstract class Plano
{
    protected const decimal ValorBase = 120m;

    protected Plano(string nome, int duracaoMeses)
    {
        if (duracaoMeses <= 0)
            throw new RegraNegocioException("Duração do plano deve ser maior que zero.");

        Nome = nome;
        DuracaoMeses = duracaoMeses;
    }

    public string Nome { get; }
    public int DuracaoMeses { get; }

    // Cada plano calcula do seu jeito (POLIMORFISMO).
    public abstract decimal CalcularMensalidade(int mesesFidelidade);
    public abstract bool PermiteTrancamento();

    // 3% de desconto por ano de fidelidade, limitado a 15%.
    protected static decimal DescontoFidelidade(int meses)
    {
        return Math.Min(meses / 12 * 0.03m, 0.15m);
    }

    public virtual string Descrever()
    {
        return $"Plano {Nome} (R$ {CalcularMensalidade(0):F2}/mês)";
    }
}

// HERANÇA: PlanoMensal, PlanoTrimestral e PlanoAnual herdam de Plano.
public class PlanoMensal : Plano
{
    public PlanoMensal() : base("Mensal", 1) { }

    public override decimal CalcularMensalidade(int mesesFidelidade) =>
        Math.Round(ValorBase * (1 - DescontoFidelidade(mesesFidelidade)), 2);

    public override bool PermiteTrancamento() => false;
}

public class PlanoTrimestral : Plano
{
    public PlanoTrimestral() : base("Trimestral", 3) { }

    public override decimal CalcularMensalidade(int mesesFidelidade) =>
        Math.Round(ValorBase * 0.90m * (1 - DescontoFidelidade(mesesFidelidade)), 2);

    public override bool PermiteTrancamento() => true;
}

public class PlanoAnual : Plano
{
    public PlanoAnual() : base("Anual", 12) { }

    public override decimal CalcularMensalidade(int mesesFidelidade) =>
        Math.Round(ValorBase * 0.80m * (1 - DescontoFidelidade(mesesFidelidade)), 2);

    public override bool PermiteTrancamento() => true;
}

// ENCAPSULAMENTO: "Pago" só pode ser alterado por dentro da classe
// (private set), nunca diretamente de fora.
public class Pagamento
{
    public Pagamento(decimal valor, DateTime vencimento)
    {
        if (valor <= 0)
            throw new RegraNegocioException("Valor do pagamento deve ser maior que zero.");

        Valor = valor;
        Vencimento = vencimento;
    }

    public decimal Valor { get; }
    public DateTime Vencimento { get; }
    public bool Pago { get; private set; }

    public void MarcarComoPago() => Pago = true;
}
