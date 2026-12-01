namespace NexusFit;

// ABSTRAÇÃO: Exercicio é abstrata; cada tipo descreve a si mesmo.
public abstract class Exercicio
{
    private readonly string _nome; // ENCAPSULAMENTO: campo privado

    protected Exercicio(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new RegraNegocioException("Nome do exercício é obrigatório.");

        _nome = nome.Trim();
    }

    public string Nome => _nome;

    // POLIMORFISMO: cada subclasse implementa à sua maneira.
    public abstract string Descrever();
}

// HERANÇA: Aerobico e Musculacao herdam de Exercicio.
public class Aerobico : Exercicio
{
    public Aerobico(string nome, int minutos) : base(nome)
    {
        if (minutos <= 0)
            throw new RegraNegocioException("A duração deve ser maior que zero.");

        Minutos = minutos;
    }

    public int Minutos { get; }

    public override string Descrever() => $"[Aeróbico] {Nome}: {Minutos} min";
}

public class Musculacao : Exercicio
{
    public Musculacao(string nome, int series, int repeticoes, decimal cargaKg) : base(nome)
    {
        if (series <= 0 || repeticoes <= 0)
            throw new RegraNegocioException("Séries e repetições devem ser maiores que zero.");
        if (cargaKg < 0)
            throw new RegraNegocioException("A carga não pode ser negativa.");

        Series = series;
        Repeticoes = repeticoes;
        CargaKg = cargaKg;
    }

    public int Series { get; }
    public int Repeticoes { get; }
    public decimal CargaKg { get; }

    public override string Descrever() =>
        $"[Musculação] {Nome}: {Series}x{Repeticoes} com {CargaKg:0.#} kg";
}

public class Treino
{
    private readonly List<Exercicio> _exercicios = new();

    public Treino(string nome, Instrutor instrutor)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new RegraNegocioException("Nome do treino é obrigatório.");

        Nome = nome.Trim();
        Instrutor = instrutor;
        DataCriacao = DateTime.Today;
    }

    public string Nome { get; }
    public Instrutor Instrutor { get; }
    public DateTime DataCriacao { get; }

    // Lista somente leitura: ninguém de fora consegue adicionar/remover direto.
    public IReadOnlyList<Exercicio> Exercicios => _exercicios;

    public void AdicionarExercicio(Exercicio exercicio)
    {
        if (exercicio == null)
            throw new RegraNegocioException("Exercício inválido.");

        _exercicios.Add(exercicio);
    }
}

public class AvaliacaoFisica
{
    public AvaliacaoFisica(DateTime data, decimal pesoKg, decimal cinturaCm, decimal bracoCm, Instrutor instrutor)
    {
        if (pesoKg <= 0 || cinturaCm <= 0 || bracoCm <= 0)
            throw new RegraNegocioException("Peso e medidas devem ser maiores que zero.");

        Data = data;
        PesoKg = pesoKg;
        CinturaCm = cinturaCm;
        BracoCm = bracoCm;
        Instrutor = instrutor;
    }

    public DateTime Data { get; }
    public decimal PesoKg { get; }
    public decimal CinturaCm { get; }
    public decimal BracoCm { get; }
    public Instrutor Instrutor { get; }
}
