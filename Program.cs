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
    ExibirMenuAcesso();
    string opcao = Console.ReadLine()?.Trim() ?? "";

    try
    {
        switch (opcao)
        {
            case "1":
                FluxoLoginMembro(service);
                break;
            case "2":
                FluxoLoginAdminInstrutor(service);
                break;
            case "3":
                FluxoCadastrarMembro(service);
                break;
            case "4":
                FluxoCadastrarInstrutor(service);
                break;
            case "0":
                executando = false;
                Console.WriteLine("\nSistema encerrado.");
                break;
            default:
                Console.WriteLine("\n[Aviso] Opção inválida. Escolha entre 0 e 4.");
                break;
        }
    }
    catch (AcademiaException ex)
    {
        Console.WriteLine($"\n[ERRO] {ex.Message}");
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
            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();
        }
    }
}

static void ExibirMenuAcesso()
{
    Console.Clear();
    Console.WriteLine("============================================================");
    Console.WriteLine("               NEXUSFIT - ACESSO AO SISTEMA                 ");
    Console.WriteLine("============================================================");
    Console.WriteLine("1 - Entrar como Membro (matrícula pré-teste: MAT001 / MAT002)");
    Console.WriteLine("2 - Entrar como Admin / Instrutor (senha padrão: 1234)");
    Console.WriteLine("3 - Cadastrar novo Membro");
    Console.WriteLine("4 - Cadastrar novo Instrutor");
    Console.WriteLine("0 - Sair");
    Console.WriteLine("============================================================");
    Console.Write("Escolha uma opção: ");
}

static void FluxoLoginMembro(AcademiaService service)
{
    Console.WriteLine("\n--- LOGIN DE MEMBRO ---");
    string matricula = LerTextoObrigatorio("Informe sua matrícula: ");
    Membro membro = service.BuscarMembro(matricula);

    bool logado = true;
    while (logado)
    {
        Console.Clear();
        Console.WriteLine("============================================================");
        Console.WriteLine($"PAINEL DO MEMBRO - {membro.Nome.ToUpperInvariant()}");
        Console.WriteLine("============================================================");
        Console.WriteLine(membro.ExibirResumo());
        Console.WriteLine("------------------------------------------------------------");
        Console.WriteLine("1 - Contratar / Renovar / Pagar / Trancar / Cancelar Plano");
        Console.WriteLine("2 - Consultar Meus Treinos");
        Console.WriteLine("3 - Consultar Minha Evolução Física e Pagamentos");
        Console.WriteLine("0 - Sair da conta (Voltar ao menu inicial)");
        Console.WriteLine("============================================================");
        Console.Write("Escolha uma opção: ");

        string op = Console.ReadLine()?.Trim() ?? "";
        try
        {
            switch (op)
            {
                case "1":
                    FluxoAcoesPlanoMembro(membro);
                    break;
                case "2":
                    ExibirTreinosMembro(membro);
                    break;
                case "3":
                    ExibirEvolucaoEPagamentosMembro(membro);
                    break;
                case "0":
                    logado = false;
                    break;
                default:
                    Console.WriteLine("\n[Aviso] Opção inválida.");
                    break;
            }
        }
        catch (AcademiaException ex)
        {
            Console.WriteLine($"\n[ERRO] {ex.Message}");
        }

        if (logado)
        {
            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();
        }
    }
}

static void FluxoLoginAdminInstrutor(AcademiaService service)
{
    Console.WriteLine("\n--- LOGIN ADMIN / INSTRUTOR ---");
    string senha = LerTextoObrigatorio("Senha de acesso: ");

    if (senha != "1234")
        throw new AcademiaException("Senha de acesso inválida.");

    bool logado = true;
    while (logado)
    {
        Console.Clear();
        Console.WriteLine("============================================================");
        Console.WriteLine("            PAINEL ADMINISTRATIVO / INSTRUTOR               ");
        Console.WriteLine("============================================================");
        Console.WriteLine("1 - Cadastrar Membro");
        Console.WriteLine("2 - Cadastrar Instrutor");
        Console.WriteLine("3 - Gerenciar Plano de um Membro");
        Console.WriteLine("4 - Montar Treino para Membro");
        Console.WriteLine("5 - Registrar Avaliação Física");
        Console.WriteLine("6 - Consultar Evolução, Treinos e Pagamentos de um Membro");
        Console.WriteLine("7 - Listar Todos os Usuários");
        Console.WriteLine("0 - Sair da conta (Voltar ao menu inicial)");
        Console.WriteLine("============================================================");
        Console.Write("Escolha uma opção: ");

        string op = Console.ReadLine()?.Trim() ?? "";
        try
        {
            switch (op)
            {
                case "1":
                    FluxoCadastrarMembro(service);
                    break;
                case "2":
                    FluxoCadastrarInstrutor(service);
                    break;
                case "3":
                    FluxoGerenciarPlanoPorMatricula(service);
                    break;
                case "4":
                    FluxoMontarTreino(service);
                    break;
                case "5":
                    FluxoRegistrarAvaliacao(service);
                    break;
                case "6":
                    FluxoConsultarPorMatricula(service);
                    break;
                case "7":
                    FluxoListarUsuarios(service);
                    break;
                case "0":
                    logado = false;
                    break;
                default:
                    Console.WriteLine("\n[Aviso] Opção inválida.");
                    break;
            }
        }
        catch (AcademiaException ex)
        {
            Console.WriteLine($"\n[ERRO] {ex.Message}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"\n[ERRO DE FORMATO] {ex.Message}");
        }

        if (logado)
        {
            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();
        }
    }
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

static void FluxoGerenciarPlanoPorMatricula(AcademiaService service)
{
    Console.WriteLine("\n--- GERENCIAR PLANO DO MEMBRO ---");
    string matricula = LerTextoObrigatorio("Informe a matrícula do membro: ");
    Membro membro = service.BuscarMembro(matricula);
    FluxoAcoesPlanoMembro(membro);
}

static void FluxoAcoesPlanoMembro(Membro membro)
{
    Console.WriteLine("\nAções disponíveis para o plano:");
    Console.WriteLine("1 - Contratar novo plano");
    Console.WriteLine("2 - Renovar plano atual");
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
            Console.WriteLine("\n[Sucesso] Plano renovado e fidelidade atualizada!");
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

    Console.WriteLine("\n" + membro.ExibirResumo());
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

    string nomeTreino = LerTextoObrigatorio("Nome da ficha de treino (ex.: Treino A): ");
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

static void FluxoConsultarPorMatricula(AcademiaService service)
{
    Console.WriteLine("\n--- CONSULTA DE EVOLUÇÃO, TREINOS E PAGAMENTOS ---");
    string matricula = LerTextoObrigatorio("Matrícula do membro: ");
    Membro membro = service.BuscarMembro(matricula);

    Console.WriteLine("\n" + membro.ExibirResumo());
    ExibirTreinosMembro(membro);
    ExibirEvolucaoEPagamentosMembro(membro);
}

static void ExibirTreinosMembro(Membro membro)
{
    Console.WriteLine("\n>> FICHAS DE TREINO:");
    List<Treino> treinos = membro.ObterTreinos();
    if (treinos.Count == 0)
    {
        Console.WriteLine("   Nenhum treino cadastrado.");
        return;
    }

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

static void ExibirEvolucaoEPagamentosMembro(Membro membro)
{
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
    Console.WriteLine("\n--- MEMBROS E INSTRUTORES CADASTRADOS ---");
    List<Usuario> usuarios = service.ListarTodosUsuarios();
    for (int i = 0; i < usuarios.Count; i++)
    {
        Console.WriteLine(usuarios[i].ExibirResumo());
    }
}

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
