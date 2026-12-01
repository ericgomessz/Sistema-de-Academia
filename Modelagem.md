# Modelagem do Sistema (UML)

Estrutura estática do NexusFit sob a ótica da Orientação a Objetos, com autenticação na consola para **Membros** e **Instrutores**.

## 1. Diagrama de Classes

```mermaid
classDiagram
    class Usuario {
        <<abstract>>
        -string _nome
        -string _email
        -string _senhaHash
        +string Nome
        +string Email
        +string Perfil*
        +DefinirSenha(senha)
        +Autenticar(senha) bool
        +Descrever() string
    }
    class Membro {
        -List~Pagamento~ _pagamentos
        -List~Treino~ _treinos
        -List~AvaliacaoFisica~ _avaliacoes
        -int _mesesFidelidade
        +string Matricula
        +Plano PlanoAtivo
        +bool Trancado
        +bool TemPendencia
        +string Situacao
        +ContratarPlano(plano)
        +RenovarPlano()
        +PagarMensalidade()
        +TrancarPlano()
        +CancelarPlano()
        +Descrever() string
    }
    class Instrutor {
        +string Perfil
        +MontarTreino(membro, nomeTreino, exercicios) Treino
        +RegistrarAvaliacao(membro, pesoKg, cinturaCm, bracoCm) AvaliacaoFisica
    }
    class Plano {
        <<abstract>>
        #decimal ValorBase
        +string Nome
        +int DuracaoMeses
        +CalcularMensalidade(mesesFidelidade)* decimal
        +PermiteTrancamento()* bool
        #DescontoFidelidade(meses) decimal
        +Descrever() string
    }
    class PlanoMensal {
        +CalcularMensalidade(mesesFidelidade) decimal
        +PermiteTrancamento() bool
    }
    class PlanoTrimestral {
        +CalcularMensalidade(mesesFidelidade) decimal
        +PermiteTrancamento() bool
    }
    class PlanoAnual {
        +CalcularMensalidade(mesesFidelidade) decimal
        +PermiteTrancamento() bool
    }
    class Exercicio {
        <<abstract>>
        -string _nome
        +string Nome
        +Descrever()* string
    }
    class Aerobico {
        +int Minutos
        +Descrever() string
    }
    class Musculacao {
        +int Series
        +int Repeticoes
        +decimal CargaKg
        +Descrever() string
    }
    class Treino {
        -List~Exercicio~ _exercicios
        +string Nome
        +Instrutor Instrutor
        +DateTime DataCriacao
        +IReadOnlyList~Exercicio~ Exercicios
        +AdicionarExercicio(exercicio)
    }
    class AvaliacaoFisica {
        +DateTime Data
        +decimal PesoKg
        +decimal CinturaCm
        +decimal BracoCm
        +Instrutor Instrutor
    }
    class Pagamento {
        +decimal Valor
        +DateTime Vencimento
        +bool Pago
        +MarcarComoPago()
    }
    class NexusFitSystem {
        -List~Usuario~ _usuarios
        +ObterMembros() List~Membro~
        +Autenticar(email, senha) Usuario
        +Adicionar(novo)
        +BuscarMembro(matricula) Membro
    }
    class RegraNegocioException {
        +RegraNegocioException(mensagem)
    }

    Exception <|-- RegraNegocioException
    Usuario <|-- Membro
    Usuario <|-- Instrutor
    Plano <|-- PlanoMensal
    Plano <|-- PlanoTrimestral
    Plano <|-- PlanoAnual
    Exercicio <|-- Aerobico
    Exercicio <|-- Musculacao
    Membro "1" --> "0..1" Plano : plano ativo
    Membro "1" --> "*" Pagamento
    Membro "1" --> "*" Treino
    Membro "1" --> "*" AvaliacaoFisica
    Instrutor "1" --> "*" Treino : monta
    Instrutor "1" --> "*" AvaliacaoFisica : registra
    Treino "1" *-- "*" Exercicio
    NexusFitSystem "1" --> "*" Usuario : gerencia
```

    

    ## 2. Classes e Responsabilidades

| Classe | Tipo | Responsabilidade |
| :--- | :--- | :--- |
| **Usuario** | Abstrata | Reúne `Nome`, `Email` e `_senhaHash` (SHA-256), validação de credenciais (`DefinirSenha()`, `Autenticar()`) e método virtual `Descrever()`. |
| **Membro** | Herda de `Usuario` | Representa o aluno. Possui `Matricula`, `PlanoAtivo`, `Trancado` e `_mesesFidelidade`; contrata, renova, tranca e cancela plano, paga mensalidade e expõe pagamentos, treinos e avaliações. |
| **Instrutor** | Herda de `Usuario` | Monta treinos com exercícios (`MontarTreino()`) e registra avaliações físicas (`RegistrarAvaliacao()`) para membros. |
| **Plano** | Abstrata | Define `Nome`, `DuracaoMeses`, `DescontoFidelidade()` e os métodos abstratos `CalcularMensalidade(mesesFidelidade)` e `PermiteTrancamento()`. |
| **PlanoMensal / PlanoTrimestral / PlanoAnual** | Concretas | Implementam o cálculo de mensalidade (com desconto por duração e fidelidade) e a permissão de trancamento de cada modalidade. |
| **Exercicio** | Abstrata | Encapsula `_nome` e define o método abstrato `Descrever()`. |
| **Aerobico / Musculacao** | Concretas | Exercícios aeróbicos (`Minutos`) e de musculação (`Series`, `Repeticoes`, `CargaKg`), com sua própria descrição. |
| **Treino** | Concreta | Conjunto de exercícios montado por um instrutor, com data de criação e lista somente leitura (`IReadOnlyList<Exercicio>`). |
| **AvaliacaoFisica** | Concreta | Registra data, peso (`PesoKg`), medidas (`CinturaCm`, `BracoCm`) e o instrutor responsável. |
| **Pagamento** | Concreta | Representa a fatura/mensalidade com valor, vencimento e estado `Pago` alterado apenas por `MarcarComoPago()`. |
| **NexusFitSystem** | Concreta | Gerencia a lista de usuários em memória, autenticação, cadastro sem duplicidade e busca por matrícula sem uso de LINQ. |
| **RegraNegocioException** | Herda de `Exception` | Exceção própria do domínio lançada em violações de regra de negócio e validações. |

---

## 3. Relacionamentos

* **Herança:** `Membro` e `Instrutor` herdam de `Usuario`; `PlanoMensal`, `PlanoTrimestral` e `PlanoAnual` herdam de `Plano`; `Aerobico` e `Musculacao` herdam de `Exercicio`; `RegraNegocioException` herda de `Exception`.
* **Associação:** o `Membro` possui **no máximo um** `Plano` ativo (`0..1`), histórico de `Pagamento`, lista de `Treino` e lista de `AvaliacaoFisica`; o `NexusFitSystem` gerencia os `Usuario`.
* **Composição:** o `Treino` mantém a sua coleção privada de `Exercicio` e expõe-na como `IReadOnlyList<Exercicio>`.
* **Autoria:** o `Instrutor` monta os `Treino` e registra as `AvaliacaoFisica`.

---

## 4. Pilares de POO no Projeto

| Pilar | Onde aparece |
| :--- | :--- |
| **Abstração** | Classes abstratas `Usuario`, `Plano` e `Exercicio`. |
| **Encapsulamento** | Campos privados (`_nome`, `_email`, `_senhaHash`, `_mesesFidelidade`, `_pagamentos`, `_treinos`, `_avaliacoes`, `_exercicios`, `_usuarios`), `private set`, `IReadOnlyList` e métodos `internal`. |
| **Herança** | Hierarquias `Usuario`, `Plano`, `Exercicio` e `RegraNegocioException : Exception`. |
| **Polimorfismo** | `CalcularMensalidade(int)` e `PermiteTrancamento()` em `Plano`; `Descrever()` em `Exercicio` e `Usuario`, além da opção `2` do menu (`DemonstrarPilares()`). |

---

# Requisitos do Sistema

## Requisitos Funcionais (RF)

| Código | Requisito | Descrição |
| :--- | :--- | :--- |
| **RF01** | Cadastro de utilizadores | Cadastrar **membros e instrutores**, coletando nome, e-mail, palavra-passe e (para membros) matrícula, impedindo duplicidade de e-mail ou matrícula. |
| **RF02** | Autenticação por perfil | Validar credenciais (e-mail e palavra-passe com hash SHA-256) e direcionar o utilizador ao painel de **Membro** ou **Instrutor**. |
| **RF03** | Gestão de planos | Gerir planos **Mensal, Trimestral e Anual**, cada um com `CalcularMensalidade(mesesFidelidade)` e `PermiteTrancamento()`. |
| **RF04** | Contratação e renovação de plano | O membro contrata plano (um ativo por vez), renova (acumulando fidelidade e gerando nova fatura), tranca (se permitido e sem pendência) ou cancela. |
| **RF05** | Operações do instrutor | Cadastrar membros e instrutores, listar membros, montar treinos e registar/consultar avaliações físicas. |
| **RF06** | Consulta de pagamentos e situação | O membro consulta o histórico de pagamentos (vencimento, valor, pago/pendente) e a situação atual (`Sem plano`, `Trancado`, `Pendente de pagamento` ou `Ativo`). |
| **RF07** | Montagem de treinos | O **instrutor** monta treinos com pelo menos um exercício, disponíveis para consulta pelo membro. |
| **RF08** | Exercícios | Suporte a exercícios **aeróbicos** (`Minutos`) e de **musculação** (`Series`, `Repeticoes`, `CargaKg`). |
| **RF09** | Avaliação física | O instrutor regista avaliações físicas com **data, peso (`PesoKg`) e medidas (`CinturaCm`, `BracoCm`)**. |
| **RF10** | Consulta da evolução | O membro e o instrutor consultam o histórico de avaliações físicas do membro ao longo do tempo. |

## Requisitos Não Funcionais (RNF)

| Código | Requisito | Descrição |
| :--- | :--- | :--- |
| **RNF01** | Aplicação de POO | Código estruturado nos quatro pilares: **Abstração, Encapsulamento, Herança e Polimorfismo**, incluindo demonstração interativa no menu da consola. |
| **RNF02** | Linguagem e plataforma | Desenvolvido em **C#** no ecossistema **.NET**, com tipagem estática e segurança de compilação. |
| **RNF03** | Encapsulamento de dados | Campos e coleções sensíveis são protegidos com `private`, `private set`, `IReadOnlyList` ou `internal`; a palavra-passe nunca é exibida e é armazenada como **hash SHA-256**. |
| **RNF04** | Tratamento de erros | `RegraNegocioException`, `FormatException`, `EndOfStreamException` e `Exception` são tratadas sem encerrar abruptamente a execução. |
| **RNF05** | Padrões de código | Código organizado em ficheiros e classes coesas, utilizando laços clássicos sem dependência de LINQ. |
| **RNF06** | Versionamento | Projeto versionado no GitHub com código e documentação alinhados. |
