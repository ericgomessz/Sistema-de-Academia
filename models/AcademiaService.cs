using SistemaAcademia.Exceptions;
using SistemaAcademia.Models;

namespace SistemaAcademia.Services;

public class AcademiaService
{
    private int _proximoId = 1;

    // [PILAR 2: ENCAPSULAMENTO]
    private readonly List<Membro> _membros = new List<Membro>();
    private readonly List<Instrutor> _instrutores = new List<Instrutor>();

    public AcademiaService()
    {
        // Dados iniciais para agilizar a demonstração no terminal
        Instrutor instrutor1 = CadastrarInstrutor("Carlos Mendes", "11122233344", "Musculação e Funcional");
        Membro membro1 = CadastrarMembro("Lucas Almeida", "12345678901", "MAT001", 12);
        membro1.ContratarPlano(new PlanoTrimestral());
        membro1.PagarMensalidadePendente();

        Membro membro2 = CadastrarMembro("Mariana Costa", "98765432109", "MAT002", 0);
        membro2.ContratarPlano(new PlanoAnual());

        // Avaliação inicial de exemplo
        instrutor1.RegistrarAvaliacaoFisica(membro1, 82.5m, 1.78m, 88.0m, 34.5m);
    }

    public Membro CadastrarMembro(string nome, string cpf, string matricula, int mesesFidelidadeInicial = 0)
    {
        string cpfLimpo = Usuario.ExtrairDigitos(cpf);
        string matLimpa = matricula.Trim().ToUpperInvariant();

        if (CpfJaCadastrado(cpfLimpo))
            throw new AcademiaException("Já existe um usuário cadastrado com este CPF.");

        for (int i = 0; i < _membros.Count; i++)
        {
            if (_membros[i].Matricula == matLimpa)
                throw new AcademiaException($"Já existe um membro cadastrado com a matrícula '{matLimpa}'.");
        }

        Membro membro = new Membro(_proximoId++, nome, cpfLimpo, matLimpa, mesesFidelidadeInicial);
        _membros.Add(membro);
        return membro;
    }

    public Instrutor CadastrarInstrutor(string nome, string cpf, string especialidade)
    {
        string cpfLimpo = Usuario.ExtrairDigitos(cpf);

        if (CpfJaCadastrado(cpfLimpo))
            throw new AcademiaException("Já existe um usuário cadastrado com este CPF.");

        Instrutor instrutor = new Instrutor(_proximoId++, nome, cpfLimpo, especialidade);
        _instrutores.Add(instrutor);
        return instrutor;
    }

    // [PILAR 4: POLIMORFISMO - SOBRECARGA (OVERLOAD)] BuscarMembro por matrícula (string)
    public Membro BuscarMembro(string matricula)
    {
        if (string.IsNullOrWhiteSpace(matricula))
            throw new AcademiaException("Informe a matrícula do membro.");

        string matLimpa = matricula.Trim().ToUpperInvariant();
        for (int i = 0; i < _membros.Count; i++)
        {
            if (_membros[i].Matricula == matLimpa)
                return _membros[i];
        }

        throw new AcademiaException($"Nenhum membro encontrado com a matrícula '{matLimpa}'.");
    }

    // [PILAR 4: POLIMORFISMO - SOBRECARGA (OVERLOAD)] BuscarMembro por ID (int)
    public Membro BuscarMembro(int id)
    {
        for (int i = 0; i < _membros.Count; i++)
        {
            if (_membros[i].Id == id)
                return _membros[i];
        }

        throw new AcademiaException($"Nenhum membro encontrado com o ID {id}.");
    }

    public Instrutor BuscarInstrutor(int id)
    {
        for (int i = 0; i < _instrutores.Count; i++)
        {
            if (_instrutores[i].Id == id)
                return _instrutores[i];
        }

        throw new AcademiaException($"Nenhum instrutor encontrado com o ID {id}.");
    }

    // [PILAR 4: POLIMORFISMO] Retorna uma lista única da classe base abstrata Usuario
    public List<Usuario> ListarTodosUsuarios()
    {
        List<Usuario> todos = new List<Usuario>();

        for (int i = 0; i < _instrutores.Count; i++)
            todos.Add(_instrutores[i]);

        for (int i = 0; i < _membros.Count; i++)
            todos.Add(_membros[i]);

        return todos;
    }

    public List<Membro> ListarMembros()
    {
        List<Membro> copia = new List<Membro>();
        for (int i = 0; i < _membros.Count; i++)
            copia.Add(_membros[i]);
        return copia;
    }

    public List<Instrutor> ListarInstrutores()
    {
        List<Instrutor> copia = new List<Instrutor>();
        for (int i = 0; i < _instrutores.Count; i++)
            copia.Add(_instrutores[i]);
        return copia;
    }

    private bool CpfJaCadastrado(string cpfLimpo)
    {
        for (int i = 0; i < _membros.Count; i++)
        {
            if (_membros[i].Cpf == cpfLimpo)
                return true;
        }

        for (int i = 0; i < _instrutores.Count; i++)
        {
            if (_instrutores[i].Cpf == cpfLimpo)
                return true;
        }

        return false;
    }
}
