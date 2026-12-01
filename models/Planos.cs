using SistemaAcademia.Exceptions;

namespace SistemaAcademia.Models;

// [PILAR 1: ABSTRAÇÃO]
// Define o contrato base de qualquer plano da academia sem permitir instanciar "new Plano()".
public abstract class Plano
{
    protected const decimal ValorBaseMensal = 120.00m;

    // [PILAR 2: ENCAPSULAMENTO]
    private string _nome = string.Empty;
    private int _duracaoMeses;

    public string Nome
    {
        get { return _nome; }
        protected set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new AcademiaException("O nome do plano é obrigatório.");
            _nome = value.Trim();
        }
    }

    public int DuracaoMeses
    {
        get { return _duracaoMeses; }
        protected set
        {
            if (value <= 0)
                throw new AcademiaException("A duração do plano deve ser maior que zero.");
            _duracaoMeses = value;
        }
    }

    protected Plano(string nome, int duracaoMeses)
    {
        Nome = nome;
        DuracaoMeses = duracaoMeses;
    }

    // Regra de negócio: 3% de desconto por ano completo de fidelidade, limitado a 15%.
    protected decimal CalcularDescontoFidelidade(int mesesFidelidade)
    {
        if (mesesFidelidade < 0)
            throw new AcademiaException("Os meses de fidelidade não podem ser negativos.");

        int anosCompletos = mesesFidelidade / 12;
        decimal desconto = anosCompletos * 0.03m;

        if (desconto > 0.15m)
            desconto = 0.15m;

        return desconto;
    }

    // [PILAR 4: POLIMORFISMO - SOBRESCRITA (abstract -> override)]
    public abstract decimal CalcularMensalidade(int mesesFidelidade);
    public abstract bool PermiteTrancamento();

    public virtual string Resumo(int mesesFidelidade)
    {
        string trancamento = PermiteTrancamento() ? "Sim" : "Não";
        return $"Plano {Nome} ({DuracaoMeses} mês/meses) | Mensalidade: R$ {CalcularMensalidade(mesesFidelidade):F2} | Permite trancamento: {trancamento}";
    }
}

// [PILAR 3: HERANÇA]
public class PlanoMensal : Plano
{
    public PlanoMensal() : base("Mensal", 1) { }

    // [PILAR 4: POLIMORFISMO]
    public override decimal CalcularMensalidade(int mesesFidelidade)
    {
        decimal fidelidade = CalcularDescontoFidelidade(mesesFidelidade);
        return Math.Round(ValorBaseMensal * (1.00m - fidelidade), 2);
    }

    public override bool PermiteTrancamento()
    {
        return false;
    }
}

// [PILAR 3: HERANÇA]
public class PlanoTrimestral : Plano
{
    public PlanoTrimestral() : base("Trimestral", 3) { }

    // [PILAR 4: POLIMORFISMO] 10% de desconto do plano + desconto por fidelidade.
    public override decimal CalcularMensalidade(int mesesFidelidade)
    {
        decimal fidelidade = CalcularDescontoFidelidade(mesesFidelidade);
        return Math.Round(ValorBaseMensal * 0.90m * (1.00m - fidelidade), 2);
    }

    public override bool PermiteTrancamento()
    {
        return true;
    }
}

// [PILAR 3: HERANÇA]
public class PlanoAnual : Plano
{
    public PlanoAnual() : base("Anual", 12) { }

    // [PILAR 4: POLIMORFISMO] 20% de desconto do plano + desconto por fidelidade.
    public override decimal CalcularMensalidade(int mesesFidelidade)
    {
        decimal fidelidade = CalcularDescontoFidelidade(mesesFidelidade);
        return Math.Round(ValorBaseMensal * 0.80m * (1.00m - fidelidade), 2);
    }

    public override bool PermiteTrancamento()
    {
        return true;
    }
}
