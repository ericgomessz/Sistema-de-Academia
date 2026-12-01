using System.Security.Cryptography;
using System.Text;

namespace NexusFit;

// ABSTRAÇÃO: Usuario é abstrata (todo usuário é um Membro ou um Instrutor).
public abstract class Usuario
{
    // ENCAPSULAMENTO: campos privados, acesso só por propriedades com validação.
    private string _nome = "";
    private string _email = "";
    private string _senhaHash = "";

    protected Usuario(string nome, string email, string senha)
    {
        Nome = nome;
        Email = email;
        DefinirSenha(senha);
    }

    public string Nome
    {
        get => _nome;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 2)
                throw new RegraNegocioException("Nome deve ter pelo menos 2 caracteres.");
            _nome = value.Trim();
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@') || !value.Contains('.'))
                throw new RegraNegocioException("E-mail inválido.");
            _email = value.Trim().ToLowerInvariant();
        }
    }

    public void DefinirSenha(string senha)
    {
        if (string.IsNullOrWhiteSpace(senha) || senha.Length < 6)
            throw new RegraNegocioException("A senha deve ter no mínimo 6 caracteres.");
        _senhaHash = GerarHash(senha);
    }

    public bool Autenticar(string senha) =>
        !string.IsNullOrEmpty(senha) && GerarHash(senha) == _senhaHash;

    private static string GerarHash(string texto) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(texto)));

    public abstract string Perfil { get; }

    // POLIMORFISMO: as subclasses sobrescrevem (override) este método.
    public virtual string Descrever() => $"{Perfil}: {Nome} ({Email})";
}

// HERANÇA: Membro herda de Usuario.
public class Membro : Usuario
{
    private readonly List<Pagamento> _pagamentos = new();
    private readonly List<Treino> _treinos = new();
    private readonly List<AvaliacaoFisica> _avaliacoes = new();
    private int _mesesFidelidade;

    public Membro(string nome, string email, string senha, string matricula)
        : base(nome, email, senha)
    {
        if (string.IsNullOrWhiteSpace(matricula))
            throw new RegraNegocioException("Matrícula é obrigatória.");

        Matricula = matricula.Trim().ToUpperInvariant();
    }

    public string Matricula { get; }
    public Plano? PlanoAtivo { get; private set; }
    public bool Trancado { get; private set; }

    public override string Perfil => "Membro";

    public IReadOnlyList<Pagamento> Pagamentos => _pagamentos;
    public IReadOnlyList<Treino> Treinos => _treinos;
    public IReadOnlyList<AvaliacaoFisica> Avaliacoes => _avaliacoes;

    public bool TemPendencia
    {
        get
        {
            foreach (Pagamento pagamento in _pagamentos)
            {
                if (!pagamento.Pago)
                {
                    return true;
                }
            }
            return false;
        }
    }

    public string Situacao =>
        PlanoAtivo == null ? "Sem plano" :
        Trancado ? "Trancado" :
        TemPendencia ? "Pendente de pagamento" : "Ativo";

    // Regra: só um plano ativo por vez.
    public void ContratarPlano(Plano plano)
    {
        if (plano == null)
            throw new RegraNegocioException("Plano inválido.");
        if (PlanoAtivo != null)
            throw new RegraNegocioException("O membro já possui um plano ativo. Cancele ou renove o atual.");

        PlanoAtivo = plano;
        Trancado = false;
        GerarFatura();
    }

    public void RenovarPlano()
    {
        if (PlanoAtivo == null)
            throw new RegraNegocioException("Não há plano para renovar.");
        if (TemPendencia)
            throw new RegraNegocioException("Pague a mensalidade pendente antes de renovar.");

        _mesesFidelidade += PlanoAtivo.DuracaoMeses;
        Trancado = false;
        GerarFatura();
    }

    public void PagarMensalidade()
    {
        Pagamento? pendente = null;
        foreach (Pagamento pagamento in _pagamentos)
        {
            if (!pagamento.Pago)
            {
                pendente = pagamento;
                break;
            }
        }

        if (pendente == null)
            throw new RegraNegocioException("Não há mensalidade pendente.");

        pendente.MarcarComoPago();
    }

    public void TrancarPlano()
    {
        if (PlanoAtivo == null)
            throw new RegraNegocioException("Não há plano para trancar.");
        if (!PlanoAtivo.PermiteTrancamento())
            throw new RegraNegocioException($"O plano {PlanoAtivo.Nome} não permite trancamento.");
        if (TemPendencia)
            throw new RegraNegocioException("Não é possível trancar com pagamento pendente.");

        Trancado = true;
    }

    public void CancelarPlano()
    {
        if (PlanoAtivo == null)
            throw new RegraNegocioException("Não há plano para cancelar.");

        PlanoAtivo = null;
        Trancado = false;
    }

    private void GerarFatura()
    {
        decimal valor = PlanoAtivo!.CalcularMensalidade(_mesesFidelidade);
        _pagamentos.Add(new Pagamento(valor, DateTime.Today.AddDays(30)));
    }

    // "internal": só o próprio sistema (ex.: o Instrutor) pode adicionar.
    internal void AdicionarTreino(Treino treino) => _treinos.Add(treino);
    internal void AdicionarAvaliacao(AvaliacaoFisica avaliacao) => _avaliacoes.Add(avaliacao);

    public override string Descrever()
    {
        string plano = PlanoAtivo?.Descrever() ?? "nenhum";
        return $"{base.Descrever()} | Matrícula: {Matricula} | {plano} | Situação: {Situacao}";
    }
}

// HERANÇA: Instrutor também herda de Usuario.
public class Instrutor : Usuario
{
    public Instrutor(string nome, string email, string senha) : base(nome, email, senha) { }

    public override string Perfil => "Instrutor";

    public Treino MontarTreino(Membro membro, string nomeTreino, IEnumerable<Exercicio> exercicios)
    {
        var treino = new Treino(nomeTreino, this);
        foreach (var exercicio in exercicios)
            treino.AdicionarExercicio(exercicio);

        if (treino.Exercicios.Count == 0)
            throw new RegraNegocioException("O treino precisa de ao menos 1 exercício.");

        membro.AdicionarTreino(treino);
        return treino;
    }

    public AvaliacaoFisica RegistrarAvaliacao(Membro membro, decimal pesoKg, decimal cinturaCm, decimal bracoCm)
    {
        var avaliacao = new AvaliacaoFisica(DateTime.Today, pesoKg, cinturaCm, bracoCm, this);
        membro.AdicionarAvaliacao(avaliacao);
        return avaliacao;
    }
}
