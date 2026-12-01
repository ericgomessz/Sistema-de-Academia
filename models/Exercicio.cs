using SistemaAcademia.Exceptions;

namespace SistemaAcademia.Models;

// [PILAR 1: ABSTRAÇÃO]
public abstract class Exercicio
{
    // [PILAR 2: ENCAPSULAMENTO]
    private string _nome = string.Empty;

    public string Nome
    {
        get { return _nome; }
        protected set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new AcademiaException("O nome do exercício é obrigatório.");
            _nome = value.Trim();
        }
    }

    protected Exercicio(string nome)
    {
        Nome = nome;
    }

    // [PILAR 4: POLIMORFISMO]
    public abstract string Descrever();
}

// [PILAR 3: HERANÇA]
public class Aerobico : Exercicio
{
    private int _duracaoMinutos;

    public int DuracaoMinutos
    {
        get { return _duracaoMinutos; }
        private set
        {
            if (value <= 0)
                throw new AcademiaException("A duração do exercício aeróbico deve ser maior que zero.");
            _duracaoMinutos = value;
        }
    }

    public Aerobico(string nome, int duracaoMinutos) : base(nome)
    {
        DuracaoMinutos = duracaoMinutos;
    }

    // [PILAR 4: POLIMORFISMO]
    public override string Descrever()
    {
        return $"[Aeróbico] {Nome} - Duração: {DuracaoMinutos} min";
    }
}

// [PILAR 3: HERANÇA]
public class Musculacao : Exercicio
{
    private int _series;
    private int _repeticoes;
    private decimal _cargaKg;

    public int Series
    {
        get { return _series; }
        private set
        {
            if (value <= 0)
                throw new AcademiaException("O número de séries deve ser maior que zero.");
            _series = value;
        }
    }

    public int Repeticoes
    {
        get { return _repeticoes; }
        private set
        {
            if (value <= 0)
                throw new AcademiaException("O número de repetições deve ser maior que zero.");
            _repeticoes = value;
        }
    }

    public decimal CargaKg
    {
        get { return _cargaKg; }
        private set
        {
            if (value < 0)
                throw new AcademiaException("A carga não pode ser negativa.");
            _cargaKg = value;
        }
    }

    public Musculacao(string nome, int series, int repeticoes, decimal cargaKg) : base(nome)
    {
        Series = series;
        Repeticoes = repeticoes;
        CargaKg = cargaKg;
    }

    // [PILAR 4: POLIMORFISMO]
    public override string Descrever()
    {
        return $"[Musculação] {Nome} - {Series}x{Repeticoes} ({CargaKg:F1} kg)";
    }
}
