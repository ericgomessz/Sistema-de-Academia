# Pilares de POO no NexusFit

Como os quatro pilares trabalham no sistema atualmente.

## 1. Abstração

### Classes abstratas
* `Usuario`: não existem "usuários genéricos". Todo indivíduo cadastrado é obrigatoriamente um `Membro` ou um `Instrutor`.
* `Plano`: serve como modelo base. Na prática, o contrato sempre será um `PlanoMensal`, `PlanoTrimestral` ou `PlanoAnual`, combinado à fidelidade e às regras do plano.
* `Exercicio`: modelo base dos exercícios. Na prática, todo exercício de um treino é `Aerobico` ou `Musculacao`.

### Por que abstrair?
Isola as regras essenciais (autenticação, cobrança de planos e descrição de exercícios) e padroniza os comportamentos comuns, deixando para cada subclasse apenas o que é específico dela.

---

## 2. Encapsulamento

### Atributos privados/protegidos

| Atributo | Classe | Acesso |
| :--- | :--- | :--- |
| `_senhaHash` | `Usuario` | `private`, armazenado com hash SHA-256 (`Autenticar()` / `DefinirSenha()`), nunca exibido diretamente |
| `_nome` / `_email` | `Usuario` | `private`, expostos por propriedades com validação |
| `_mesesFidelidade` | `Membro` | `private`, alterado apenas por métodos como `RenovarPlano()` |
| `PlanoAtivo` / `Trancado` | `Membro` | `private set`, alterados apenas por métodos de controle (`ContratarPlano()`, `RenovarPlano()`, `TrancarPlano()`, `CancelarPlano()`) |
| `_pagamentos` / `_treinos` / `_avaliacoes` | `Membro` | `private readonly`, expostos como `IReadOnlyList` e modificados apenas por métodos internos/da classe |
| `Pago` | `Pagamento` | `private set`, alterado apenas por `MarcarComoPago()` |
| `_exercicios` | `Treino` | `private readonly`, exposto como `IReadOnlyList` e alterado apenas por `AdicionarExercicio()` |
| `_usuarios` | `NexusFitSystem` | `private readonly`, gerenciado por `Adicionar()`, `Autenticar()`, `BuscarMembro()` e `ObterMembros()`|

### Controle de acesso
Feito por propriedades (`get`/`set`), `IReadOnlyList`, métodos `internal` (como `AdicionarTreino()` e `AdicionarAvaliacao()` em `Membro`) e métodos específicos da classe. Nenhum atributo sensível é alterado diretamente de fora sem passar por validação.

### Validações aplicadas
* **Senha:** impede strings vazias ou com menos de 6 caracteres; após validada, é armazenada como hash SHA-256.
* **Nome e E-mail:** validados nas propriedades (`Nome` com pelo menos 2 caracteres; `Email` com `@` e `.`).
* **Matrícula e duplicidade:** matrícula obrigatória e padronizada; `NexusFitSystem.Adicionar()` bloqueia e-mail ou matrícula repetidos usando laços `foreach` (sem LINQ).
* **Pagamentos e trancamento:** `Pagamento` exige valor maior que zero; `Membro` impede contratar segundo plano ativo, trancar plano que não permite trancamento (como `PlanoMensal`) ou trancar/renovar com pendência.
* **Treinos e avaliações:** `Exercicio`, `Treino` e `AvaliacaoFisica` validam nomes, duração, séries, repetições, carga não negativa e medidas positivas, lançando `RegraNegocioException` em violações.

---

## 3. Herança

### Hierarquia 1: atores do sistema
* **Classe-mãe:** `Usuario` reúne `Nome`, `Email`, `DefinirSenha()`, `Autenticar()` e `Descrever()`.
* **Filhas:**
  * `Membro`: adiciona
