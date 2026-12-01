using System.Globalization;
using System.Text;
using SistemaAcademia.Exceptions;
using SistemaAcademia.Models;
using SistemaAcademia.Services;

Console.OutputEncoding = Encoding.UTF8;

AcademiaService service = new AcademiaService();
bool executando = true;

while (executando)
{
    ExibirMenuPrincipal();
    string opcao = Console.ReadLine()?.Trim() ?? "";

    // [TRATAMENTO DE EXCEÇÕES]
    try
    {
        switch (opcao)
        {
            case "1":
                FluxoCadastrarMembro(service);
                break;
            case "2":
                FluxoCadastrarInstrutor(service);
                break;
            case "3":
                FluxoContratarOuGerenciarPlano(service);
                break;
            case "4":
                FluxoMontarTreino(service);
                break;
            case "5":
                FluxoRegistrarAvaliacao(service);
                break;
            case "6":
                FluxoConsultarEvolucaoETreinos(service);
                break;
            case "7":
                FluxoListarUsuarios(service);
                break;
            case "8":
                FluxoDemonstrarPilaresEErros();
                break;
            case "0":
                executando = false;
                Console.WriteLine("\nSistema encerrado com sucesso.");
                break;
            default:
                Console.WriteLine("\n[Aviso] Opção inválida. Escolha um número entre 0 e 8.");
                break;
        }
    }
    catch (AcademiaException ex)
    {
        Console.WriteLine($"\n[ERRO DE REGRA DE NEGÓCIO] {ex.Message}");
    }
    catch (FormatException ex)
    {
        Console.WriteLine($"\n[ERRO DE FORMATO] {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n[ERRO INESPERADO] {ex.Message}");
    }
    finally
    {
        if (executando)
        {
            Console.WriteLine("\nPressione ENTER para voltar ao menu...");
            Console.ReadLine();
        }
    }
}

static void ExibirMenuPrincipal()
{
    Console.Clear();
    Console.WriteLine("============================================================");
    Console.WriteLine("           SISTEMA DE GESTÃO DE ACADEMIA - POO C#           ");
    Console.WriteLine("============================================================");
    Console.WriteLine("1 - Cadastrar Membro");
    Console.WriteLine("2 - Cadastrar Instrutor");
    Console.WriteLine("3 - Gerenciar Plano do Membro (Contratar/Renovar/Pagar/Trancar)");
    Console.WriteLine("4 - Montar Treino para Membro (via Instrutor)");
    Console.WriteLine("5 - Registrar Avaliação Física (via Instrutor)");
    Console.WriteLine("6 - Consultar Evolução Física, Treinos e Pagamentos do Membro");
    Console.WriteLine("7 - Listar Todos os Usuários (Polimorfismo)");
    Console.WriteLine("8 - Demonstração Rápida dos 4 Pilares + Tratamento de Erros");
    Console.WriteLine("0 - Sair");
    Console.WriteLine("============================================================");
    Console.Write("Escolha uma opção: ");
}

static void FluxoCadastrarMembro(AcademiaService service)
{
    Console.WriteLine("\n--- CADASTRO DE MEMBRO ---");
    string nome = LerTextoObrigatorio("Nome completo: ");
    string cpf = LerTextoObrigatorio("CPF (11 dígitos): ");
    string matricula = LerTextoObrigatorio("Matrícula (ex.: MAT003): ");
    int fidelidade = LerInteiro("Meses de fidelidade acumulados (0 se novo): ");

    Membro membro = service.CadastrarMembro(nome, cpf, matricula, fidelidade);
    Console.WriteLine("\n[Sucesso] Membro cadastrado:");
    Console.WriteLine(membro.ExibirResumo());
}

static void FluxoCadastrarInstrutor(AcademiaService service)
{
    Console.WriteLine("\n--- CADASTRO DE INSTRUTOR ---");
    string nome = LerTextoObrigatorio("Nome completo: ");
    string cpf = LerTextoObrigatorio("CPF (11 dígitos): ");
    string especialidade = LerTextoObrigatorio("Especialidade: ");

    Instrutor instrutor = service.CadastrarInstrutor(nome, cpf, especialidade);
    Console.WriteLine("\n[Sucesso] Instrutor cadastrado:");
    Console.WriteLine(instrutor.ExibirResumo());
}

static void FluxoContratarOuGerenciarPlano(AcademiaService service)
{
    Console.WriteLine("\n--- GERENCIAR PLANO DO MEMBRO ---");
    string matricula = LerTextoObrigatorio("Informe a matrícula do membro (ex.: MAT001): ");
    Membro membro = service.BuscarMembro(matricula);

    Console.WriteLine("\nDados atuais:");
    Console.WriteLine(membro.ExibirResumo());

    Console.WriteLine("\nAções disponíveis:");
    Console.WriteLine("1 - Contratar novo plano");
    Console.WriteLine("2 - Renovar plano atual (aumenta fidelidade e aplica desconto)");
    Console.WriteLine("3 - Pagar mensalidade pendente");
    Console.WriteLine("4 - Trancar plano");
    Console.WriteLine("5 - Destrancar plano");
    Console.WriteLine("6 - Cancelar plano");
    int acao = LerInteiro("Escolha a ação: ");

    switch (acao)
    {
        case 1:
            Console.WriteLine("\nEscolha o plano:");
            Console.WriteLine("1 - Plano Mensal     (R$ 120,00 base | Sem trancamento)");
            Console.WriteLine("2 - Plano Trimestral (10% desconto   | Permite trancamento)");
            Console.WriteLine("3 - Plano Anual      (20% desconto   | Permite trancamento)");
            int tipo = LerInteiro("Plano: ");

            Plano planoEscolhido = tipo switch
            {
                1 => new PlanoMensal(),
                2 => new PlanoTrimestral(),
                3 => new PlanoAnual(),
                _ => throw new AcademiaException("Opção de plano inválida. Escolha 1, 2 ou 3.")
            };

            membro.ContratarPlano(planoEscolhido);
            Console.WriteLine("\n[Sucesso] Plano contratado e fatura gerada!");
            break;

        case 2:
            membro.RenovarPlano();
            Console.WriteLine("\n[Sucesso] Plano renovado! Fidelidade atualizada.");
            break;

        case 3:
            membro.PagarMensalidadePendente();
            Console.WriteLine("\n[Sucesso] Mensalidade paga!");
            break;

        case 4:
            membro.TrancarPlano();
            Console.WriteLine("\n[Sucesso] Plano trancado.");
            break;

        case 5:
            membro.DestrancarPlano();
            Console.WriteLine("\n[Sucesso] Plano destrancado.");
            break;

        case 6:
            membro.CancelarPlano();
            Console.WriteLine("\n[Sucesso] Plano cancelado.");
            break;

        default:
            throw new AcademiaException("Ação inválida.");
    }

    Console.WriteLine(membro.ExibirResumo());
}

static void FluxoMontarTreino(AcademiaService service)
{
    Console.WriteLine("\n--- MONTAGEM DE TREINO ---");
    List<Instrutor> instrutores = service.ListarInstrutores();
    Console.WriteLine("Instrutores disponíveis:");
    for (int i = 0; i < instrutores.Count; i++)
    {
        Console.WriteLine($"  ID {instrutores[i].Id} - {instrutores[i].Nome} ({instrutores[i].Especialidade})");
    }

    int idInstrutor = LerInteiro("ID do instrutor responsável: ");
    Instrutor instrutor = service.BuscarInstrutor(idInstrutor);

    string matricula = LerTextoObrigatorio("Matrícula do membro: ");
    Membro membro = service.BuscarMembro(matricula);

    string nomeTreino = LerTextoObrigatorio("Nome da ficha de treino (ex.: Treino A - Superiores): ");
    int qtdExercicios = LerInteiro("Quantos exercícios deseja adicionar? ");

    if (qtdExercicios <= 0)
        throw new AcademiaException("Informe pelo menos 1 exercício.");

    List<Exercicio> exercicios = new List<Exercicio>();
    for (int i = 1; i <= qtdExercicios; i++)
    {
        Console.WriteLine($"\nExercício {i} de {qtdExercicios}:");
        Console.WriteLine("1 - Musculação | 2 - Aeróbico");
        int tipo = LerInteiro("Tipo: ");
        string nomeExercicio = LerTextoObrigatorio("Nome do exercício: ");

        if (tipo == 1)
        {
            int series = LerInteiro("Séries: ");
            int repeticoes = LerInteiro("Repetições: ");
            decimal carga = LerDecimal("Carga (kg): ");
            exercicios.Add(new Musculacao(nomeExercicio, series, repeticoes, carga));
        }
        else if (tipo == 2)
        {
            int minutos = LerInteiro("Duração (minutos): ");
            exercicios.Add(new Aerobico(nomeExercicio, minutos));
        }
        else
        {
            throw new AcademiaException("Tipo de exercício inválido. Escolha 1 ou 2.");
        }
    }

    Treino treino = instrutor.MontarTreino(membro, nomeTreino, exercicios);
    Console.WriteLine($"\n[Sucesso] '{treino.Nome}' montado por {treino.NomeInstrutor} para {membro.Nome}!");
}

static void FluxoRegistrarAvaliacao(AcademiaService service)
{
    Console.WriteLine("\n--- REGISTRO DE AVALIAÇÃO FÍSICA ---");
    List<Instrutor> instrutores = service.ListarInstrutores();
    for (int i = 0; i < instrutores.Count; i++)
    {
        Console.WriteLine($"  ID {instrutores[i].Id} - {instrutores[i].Nome}");
    }

    int idInstrutor = LerInteiro("ID do instrutor avaliador: ");
    Instrutor instrutor = service.BuscarInstrutor(idInstrutor);

    string matricula = LerTextoObrigatorio("Matrícula do membro: ");
    Membro membro = service.BuscarMembro(matricula);

    decimal peso = LerDecimal("Peso (kg): ");
    decimal altura = LerDecimal("Altura (m, ex.: 1,75): ");
    decimal cintura = LerDecimal("Cintura (cm): ");
    decimal braco = LerDecimal("Braço (cm): ");

    AvaliacaoFisica avaliacao = instrutor.RegistrarAvaliacaoFisica(membro, peso, altura, cintura, braco);
    Console.WriteLine("\n[Sucesso] Avaliação física registrada:");
    Console.WriteLine(avaliacao.Resumo());
}

static void FluxoConsultarEvolucaoETreinos(AcademiaService service)
{
    Console.WriteLine("\n--- CONSULTA DE EVOLUÇÃO, TREINOS E PAGAMENTOS ---");
    string matricula = LerTextoObrigatorio("Matrícula do membro: ");
    Membro membro = service.BuscarMembro(matricula);

    Console.WriteLine("\n" + membro.ExibirResumo());

    Console.WriteLine("\n>> HISTÓRICO DE AVALIAÇÕES FÍSICAS (EVOLUÇÃO):");
    List<AvaliacaoFisica> avaliacoes = membro.ObterAvaliacoes();
    if (avaliacoes.Count == 0)
    {
        Console.WriteLine("   Nenhuma avaliação física registrada.");
    }
    else
    {
        for (int i = 0; i < avaliacoes.Count; i++)
        {
            Console.WriteLine($"   {i + 1}. {avaliacoes[i].Resumo()}");
        }

        if (avaliacoes.Count >= 2)
        {
            decimal diferencaPeso = avaliacoes[avaliacoes.Count - 1].PesoKg - avaliacoes[0].PesoKg;
            Console.WriteLine($"   Variação de peso (primeira vs última avaliação): {diferencaPeso:+0.0;-0.0;0.0} kg");
        }
    }

    Console.WriteLine("\n>> FICHAS DE TREINO:");
    List<Treino> treinos = membro.ObterTreinos();
    if (treinos.Count == 0)
    {
        Console.WriteLine("   Nenhum treino cadastrado.");
    }
    else
    {
        for (int i = 0; i < treinos.Count; i++)
        {
            Treino t = treinos[i];
            Console.WriteLine($"   * {t.Nome} (Criado em {t.DataCriacao:dd/MM/yyyy} por {t.NomeInstrutor})");
            List<Exercicio> exs = t.ObterExercicios();
            for (int j = 0; j < exs.Count; j++)
            {
                Console.WriteLine($"      - {exs[j].Descrever()}");
            }
        }
    }

    Console.WriteLine("\n>> HISTÓRICO DE PAGAMENTOS:");
    List<Pagamento> pagamentos = membro.ObterPagamentos();
    if (pagamentos.Count == 0)
    {
        Console.WriteLine("   Nenhum pagamento registrado.");
    }
    else
    {
        for (int i = 0; i < pagamentos.Count; i++)
        {
            Console.WriteLine($"   - {pagamentos[i].Resumo()}");
        }
    }
}

static void FluxoListarUsuarios(AcademiaService service)
{
    Console.WriteLine("\n--- TODOS OS USUÁRIOS (POLIMORFISMO EM Usuario.ExibirResumo) ---");
    List<Usuario> usuarios = service.ListarTodosUsuarios();
    for (int i = 0; i < usuarios.Count; i++)
    {
        Console.WriteLine(usuarios[i].ExibirResumo());
    }
}

static void FluxoDemonstrarPilaresEErros()
{
    Console.WriteLine("\n=== DEMONSTRAÇÃO PRÁTICA DOS 4 PILARES E EXCEÇÕES ===");

    Console.WriteLine("\n1) POLIMORFISMO NOS PLANOS (mesmo método CalcularMensalidade com 24 meses de fidelidade):");
    List<Plano> planos = new List<Plano> { new PlanoMensal(), new PlanoTrimestral(), new PlanoAnual() };
    for (int i = 0; i < planos.Count; i++)
    {
        Console.WriteLine($"   - {planos[i].Resumo(24)}");
    }

    Console.WriteLine("\n2) POLIMORFISMO NOS EXERCÍCIOS (mesmo método Descrever):");
    List<Exercicio> exercicios = new List<Exercicio>
    {
        new Musculacao("Supino Reto", 4, 10, 45.0m),
        new Aerobico("Esteira Ergométrica", 30)
    };
    for (int i = 0; i < exercicios.Count; i++)
    {
        Console.WriteLine($"   - {exercicios[i].Descrever()}");
    }

    Console.WriteLine("\n3) ENCAPSULAMENTO + TRATAMENTO DE EXCEÇÕES:");
    try
    {
        Membro m = new Membro(99, "Teste", "12345678901", "MAT999");
        m.ContratarPlano(new PlanoMensal());
        m.TrancarPlano(); // Deve lançar AcademiaException porque PlanoMensal não permite trancar
    }
    catch (AcademiaException ex)
    {
        Console.WriteLine($"   - Exceção capturada com sucesso: {ex.Message}");
    }
}

// ================= MÉTODOS DE LEITURA SEGURA =================

static string LerTextoObrigatorio(string mensagem)
{
    while (true)
    {
        Console.Write(mensagem);
        string? entrada = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(entrada))
            return entrada.Trim();

        Console.WriteLine("[Validação] O campo não pode ficar vazio.");
    }
}

static int LerInteiro(string mensagem)
{
    while (true)
    {
        Console.Write(mensagem);
        string? entrada = Console.ReadLine();
        try
        {
            return int.Parse(entrada ?? "");
        }
        catch (FormatException)
        {
            Console.WriteLine("[Validação] Digite um número inteiro válido.");
        }
        catch (OverflowException)
        {
            Console.WriteLine("[Validação] Número fora do intervalo permitido.");
        }
    }
}

static decimal LerDecimal(string mensagem)
{
    while (true)
    {
        Console.Write(mensagem);
        string? entrada = (Console.ReadLine() ?? "").Replace(',', '.');
        try
        {
            return decimal.Parse(entrada, NumberStyles.Number, CultureInfo.InvariantCulture);
        }
        catch (FormatException)
        {
            Console.WriteLine("[Validação] Digite um número decimal válido (ex.: 75,5).");
        }
        catch (OverflowException)
        {
            Console.WriteLine("[Validação] Valor fora do intervalo permitido.");
        }
    }
}
