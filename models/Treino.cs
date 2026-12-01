using SistemaAcademia.Exceptions;

namespace SistemaAcademia.Models;

public class Treino
{
    // [PILAR 2: ENCAPSULAMENTO] Lista interna protegida contra alteração direta externa.
    private readonly List<Exercicio> _exercicios = new List<Exercicio>();

    public string Nome { get; }
    public string NomeInstrutor { get; }
    public DateTime DataCriacao { get; }

    public Treino(string nome, string nomeInstrutor)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new AcademiaException("O nome do treino é obrigatório.");

        if (string.IsNullOrWhiteSpace(nomeInstrutor))
            throw new AcademiaException("O treino precisa estar vinculado a um instrutor.");

        Nome = nome.Trim();
        NomeInstrutor = nomeInstrutor.Trim();
        DataCriacao = DateTime.Today;
    }

    public void AdicionarExercicio(Exercicio exercicio)
    {
        if (exercicio == null)
            throw new AcademiaException("O exercício não pode ser nulo.");

        _exercicios.Add(exercicio);
    }

    public List<Exercicio> ObterExercicios()
    {
        List<Exercicio> copia = new List<Exercicio>();
        for (int i = 0; i < _exercicios.Count; i++)
        {
            copia.Add(_exercicios[i]);
        }
        return copia;
    }

    public int TotalExercicios
    {
        get { return _exercicios.Count; }
    }
}
