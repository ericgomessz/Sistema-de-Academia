using SistemaAcademia.Exceptions;

namespace SistemaAcademia.Models;

// [PILAR 1: ABSTRAÇÃO]
public abstract class Usuario
{
    // [PILAR 2: ENCAPSULAMENTO]
    private string _nome = string.Empty;
    private string _cpf = string.Empty;

    public int Id { get; }

    public string Nome
    {
        get { return _nome; }
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 2)
                throw new AcademiaException("O nome deve ter pelo menos 2 caracteres.");
            _nome = value.Trim();
        }
    }

    public string Cpf
    {
        get { return _cpf; }
        set
        {
            string digitos = ExtrairDigitos(value);
            if (digitos.Length != 11)
                throw new AcademiaException("O CPF deve conter exatamente 11 dígitos numéricos.");
            _cpf = digitos;
        }
    }

    protected Usuario(int id, string nome, string cpf)
    {
        if (id <= 0)
            throw new AcademiaException("O ID deve ser maior que zero.");

        Id = id;
        Nome = nome;
        Cpf = cpf;
    }

    public static string ExtrairDigitos(string? texto)
    {
        if (string.IsNullOrEmpty(texto))
            return string.Empty;

        string resultado = "";
        for (int i = 0; i < texto.Length; i++)
        {
            if (texto[i] >= '0' && texto[i] <= '9')
                resultado += texto[i];
        }
        return resultado;
    }

    // [PILAR 4: POLIMORFISMO - SOBRESCRITA (virtual)]
    public virtual string ExibirResumo()
    {
        return $"[ID: {Id}] {Nome} | CPF: {Cpf}";
    }
}

// [PILAR 3: HERANÇA]
public class Membro : Usuario
{
    // [PILAR 2: ENCAPSULAMENTO]
    private readonly List<Pagamento> _pagamentos = new List<Pagamento>();
    private readonly List<Treino> _treinos = new List<Treino>();
    private readonly List<AvaliacaoFisica> _avaliacoes = new List<AvaliacaoFisica>();
    private int _mesesFidelidade;

    public string Matricula { get; }
    public Plano? PlanoAtivo { get; private set; }
    public bool Trancado { get; private set; }

    public int MesesFidelidade
    {
        get { return _mesesFidelidade; }
    }

    public Membro(int id, string nome, string cpf, string matricula, int mesesFidelidadeInicial = 0)
        : base(id, nome, cpf)
    {
        if (string.IsNullOrWhiteSpace(matricula))
            throw new AcademiaException("A matrícula do membro é obrigatória.");

        if (mesesFidelidadeInicial < 0)
            throw new AcademiaException("Os meses de fidelidade iniciais não podem ser negativos.");

        Matricula = matricula.Trim().ToUpperInvariant();
        _mesesFidelidade = mesesFidelidadeInicial;
        Trancado = false;
    }

    public bool PossuiPendenciaFinanceira()
    {
        for (int i = 0; i < _pagamentos.Count; i++)
        {
            if (!_pagamentos[i].Pago)
                return true;
        }
        return false;
    }

    public string ObterSituacao()
    {
        if (PlanoAtivo == null) return "Sem plano ativo";
        if (Trancado) return "Trancado";
        if (PossuiPendenciaFinanceira()) return "Pendente de pagamento";
        return "Ativo";
    }

    // Regra de negócio: cada membro tem apenas um plano ativo por vez.
    public void ContratarPlano(Plano novoPlano)
    {
        if (novoPlano == null)
            throw new AcademiaException("O plano selecionado é inválido.");

        if (PlanoAtivo != null)
            throw new AcademiaException("O membro já possui um plano ativo. Renove ou cancele o plano atual antes de contratar outro.");

        PlanoAtivo = novoPlano;
        Trancado = false;
        GerarFatura();
    }

    public void RenovarPlano()
    {
        if (PlanoAtivo == null)
            throw new AcademiaException("O membro não possui um plano ativo para renovar.");

        if (PossuiPendenciaFinanceira())
            throw new AcademiaException("Quite a mensalidade pendente antes de renovar o plano.");

        _mesesFidelidade += PlanoAtivo.DuracaoMeses;
        Trancado = false;
        GerarFatura();
    }

    public void PagarMensalidadePendente()
    {
        for (int i = 0; i < _pagamentos.Count; i++)
        {
            if (!_pagamentos[i].Pago)
            {
                _pagamentos[i].ConfirmarPagamento();
                return;
            }
        }

        throw new AcademiaException("Não há nenhuma mensalidade pendente para este membro.");
    }

    public void TrancarPlano()
    {
        if (PlanoAtivo == null)
            throw new AcademiaException("Não existe plano ativo para trancar.");

        if (!PlanoAtivo.PermiteTrancamento())
            throw new AcademiaException($"O plano {PlanoAtivo.Nome} não permite trancamento.");

        if (PossuiPendenciaFinanceira())
            throw new AcademiaException("Não é possível trancar o plano com mensalidade pendente.");

        Trancado = true;
    }

    public void DestrancarPlano()
    {
        if (PlanoAtivo == null || !Trancado)
            throw new AcademiaException("O plano não está trancado.");

        Trancado = false;
    }

    public void CancelarPlano()
    {
        if (PlanoAtivo == null)
            throw new AcademiaException("Não há plano ativo para cancelar.");

        PlanoAtivo = null;
        Trancado = false;
    }

    private void GerarFatura()
    {
        decimal valor = PlanoAtivo!.CalcularMensalidade(_mesesFidelidade);
        _pagamentos.Add(new Pagamento(PlanoAtivo.Nome, valor, DateTime.Today.AddDays(30)));
    }

    internal void VincularTreino(Treino treino)
    {
        _treinos.Add(treino);
    }

    internal void VincularAvaliacao(AvaliacaoFisica avaliacao)
    {
        _avaliacoes.Add(avaliacao);
    }

    public List<Treino> ObterTreinos()
    {
        List<Treino> copia = new List<Treino>();
        for (int i = 0; i < _treinos.Count; i++)
            copia.Add(_treinos[i]);
        return copia;
    }

    public List<AvaliacaoFisica> ObterAvaliacoes()
    {
        List<AvaliacaoFisica> copia = new List<AvaliacaoFisica>();
        for (int i = 0; i < _avaliacoes.Count; i++)
            copia.Add(_avaliacoes[i]);
        return copia;
    }

    public List<Pagamento> ObterPagamentos()
    {
        List<Pagamento> copia = new List<Pagamento>();
        for (int i = 0; i < _pagamentos.Count; i++)
            copia.Add(_pagamentos[i]);
        return copia;
    }

    // [PILAR 4: POLIMORFISMO - SOBRESCRITA (override)]
    public override string ExibirResumo()
    {
        string infoPlano = PlanoAtivo != null
            ? PlanoAtivo.Resumo(_mesesFidelidade)
            : "Sem plano contratado";

        return $"{base.ExibirResumo()} | Perfil: Membro | Matrícula: {Matricula} | Fidelidade: {_mesesFidelidade} meses | Situação: {ObterSituacao()}\n   -> {infoPlano}";
    }
}

// [PILAR 3: HERANÇA]
public class Instrutor : Usuario
{
    private string _especialidade = string.Empty;

    public string Especialidade
    {
        get { return _especialidade; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new AcademiaException("A especialidade do instrutor é obrigatória.");
            _especialidade = value.Trim();
        }
    }

    public Instrutor(int id, string nome, string cpf, string especialidade)
        : base(id, nome, cpf)
    {
        Especialidade = especialidade;
    }

    // Regra de negócio: o treino é montado por um instrutor.
    public Treino MontarTreino(Membro membro, string nomeTreino, List<Exercicio> exercicios)
    {
        if (membro == null)
            throw new AcademiaException("Membro inválido.");

        if (exercicios == null || exercicios.Count == 0)
            throw new AcademiaException("O treino precisa conter pelo menos 1 exercício.");

        Treino treino = new Treino(nomeTreino, Nome);
        for (int i = 0; i < exercicios.Count; i++)
        {
            treino.AdicionarExercicio(exercicios[i]);
        }

        membro.VincularTreino(treino);
        return treino;
    }

    // Regra de negócio: avaliação física registra data, peso e medidas.
    public AvaliacaoFisica RegistrarAvaliacaoFisica(
        Membro membro,
        decimal pesoKg,
        decimal alturaMetros,
        decimal cinturaCm,
        decimal bracoCm)
    {
        if (membro == null)
            throw new AcademiaException("Membro inválido.");

        AvaliacaoFisica avaliacao = new AvaliacaoFisica(
            DateTime.Today,
            pesoKg,
            alturaMetros,
            cinturaCm,
            bracoCm,
            Nome);

        membro.VincularAvaliacao(avaliacao);
        return avaliacao;
    }

    // [PILAR 4: POLIMORFISMO - SOBRESCRITA (override)]
    public override string ExibirResumo()
    {
        return $"{base.ExibirResumo()} | Perfil: Instrutor | Especialidade: {Especialidade}";
    }
}
