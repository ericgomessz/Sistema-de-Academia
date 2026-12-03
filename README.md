# Sobre 
## Sistema-de-Academia / Descrição 

Neste projeto iremos desenvolver um sistemas para usuários de uma academia, controle de matricula/login , pagamento, fidelidade, pendencias, planos e demais funcionalidades.

## Integrantes

* Eduardo Antunes
* Eric Gomes
* Gustavo de Aguilar
* Jefferson Marlon

Eric Gomes: Estruturou a arquitetura em camadas (Models, Services, Exceptions e Program.cs), implementou os modelos de usuário e gestão (Usuario, Membro, Instrutor e AcademiaService) e montou o menu interativo.

Eduardo Antunes: Implementou a hierarquia de planos e regras financeiras (Plano, PlanoMensal, PlanoTrimestral, PlanoAnual e Pagamento), incluindo cálculo polimórfico de mensalidade com fidelidade, trancamento e baixa de faturas.

Gustavo de Aguilar: Desenvolveu a hierarquia de exercícios, fichas de treino e avaliações físicas (Exercicio, Musculacao, Aerobico, Treino e AvaliacaoFisica), cobrindo registro e consulta de evolução.

Jefferson Marlon: Implementou a exceção de domínio (AcademiaException), validações de entrada e regras de negócio no try/catch, e cuidou da documentação (README.md, PDF com diagrama UML) e limpeza do repositório GitHub.

## Professor
     
* Jardell Fillipe da Silva           

## Documentação

<ol>
<li><a href="Documentação.md"> Documentação de contexto</a></li>
<li><a href="Modelagem.md"> Modelagem dos processos de negócios</a></li>
<li><a href="Prototipo.md"> Projeto de interface</a></li>
<li><a href="Comportamento.md"> Comportamento</a></li>
<li><a href="models">Código</a></li>

## Instruções de utilização.

## 🚀 Como Executar o Projeto

### Pré-requisitos
* [.NET SDK](https://dotnet.microsoft.com/download) instalado (versão 10.0).
* Terminal (Bash, PowerShell, CMD ou terminal integrado do VS Code).

### Passo a passo no terminal

Crie a pasta SistemaAcademia e salve os arquivos conforme a árvore mostrada acima.

Abra o terminal na pasta SistemaAcademia e execute:

dotnet run

Instrutor:E-mail: instrutor@nexusfit.comSenha: treino123  
Membro:E-mail: lucas@email.comSenha: aluno123
