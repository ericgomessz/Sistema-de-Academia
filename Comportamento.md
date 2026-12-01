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
* **Matrícula e duplicidade:** matrícula obrigatória e padronizada; `NexusFitSystem.Adicionar()` bloqueia e-mail ou matrícula repetidos usando laços `foreach` .
* **Pagamentos e trancamento:** `Pagamento` exige valor maior que zero; `Membro` impede contratar segundo plano ativo, trancar plano que não permite trancamento (como `PlanoMensal`) ou trancar/renovar com pendência.
* **Treinos e avaliações:** `Exercicio`, `Treino` e `AvaliacaoFisica` validam nomes, duração, séries, repetições, carga não negativa e medidas positivas, lançando `RegraNegocioException` em violações.

---

## 3. Herança

### Hierarquia 1: atores do sistema
* **Classe-mãe:** `Usuario` reúne `Nome`, `Email`, `DefinirSenha()`, `Autenticar()` e `Descrever()`.
* **Filhas:**
  * `Membro`: adiciona
  * `Instrutor`: adiciona `MontarTreino()` e `RegistrarAvaliacao()`.

### Hierarquia 2: modalidades de contrato
* **Classe-mãe:** `Plano` define `Nome`, `DuracaoMeses`, `DescontoFidelidade()` e os métodos abstratos `CalcularMensalidade()` e `PermiteTrancamento()`.
* **Filhas:**
  * `PlanoMensal`: duração de 1 mês, sem desconto de modalidade, `PermiteTrancamento()` retorna `false`.
  * `PlanoTrimestral`: duração de 3 meses, 10% de desconto base (`0.90m`) com fidelidade, `PermiteTrancamento()` retorna `true`.
  * `PlanoAnual`: duração de 12 meses, 20% de desconto base (`0.80m`) com fidelidade, `PermiteTrancamento()` retorna `true`.

### Hierarquia 3: exercícios e exceções
* **Classe-mãe:** `Exercicio` define `Nome` e o método abstrato `Descrever()`.
* **Filhas:**
  * `Aerobico`: acrescenta `Minutos` e sobrescreve `Descrever()`.
  * `Musculacao`: acrescenta `Series`, `Repeticoes` e `CargaKg`, sobrescrevendo `Descrever()`.
* **Exceção de domínio:** `RegraNegocioException` herda de `Exception` para representar erros de regra de negócio.

---

## 4. Polimorfismo

### Método base 1: `Descrever()` em `Usuario`
* No `Membro`: exibe perfil, nome, e-mail, matrícula, descrição do plano ativo (ou `nenhum`) e situação atual (`Sem plano`, `Trancado`, `Pendente de pagamento` ou `Ativo`).
* No `Instrutor`: exibe perfil, nome e e-mail conforme a implementação base/sobrescrita de `Usuario`.
* No `Program.cs` (`DemonstrarPilares()`), uma lista de `Usuario` percorre `Membro` e `Instrutor` chamando `Descrever()`.

### Método base 2: `CalcularMensalidade(int mesesFidelidade)` e `PermiteTrancamento()` em `Plano`

| Plano | `CalcularMensalidade(mesesFidelidade)` | `PermiteTrancamento()` |
| :--- | :--- | :--- |
| `PlanoMensal` | Valor base (`120m`) ajustado apenas pelo desconto de fidelidade (3% por ano, até 15%) | `false` |
| `PlanoTrimestral` | Valor base com 10% de desconto (`0.90m`) e desconto de fidelidade | `true` |
| `PlanoAnual` | Valor base com 20% de desconto (`0.80m`) e desconto de fidelidade | `true` |

Uma lista de `Plano` pode ser percorrida sem saber o tipo concreto de cada item: cada objeto responde com seu cálculo e sua regra de trancamento.

### Método base 3: `Descrever()` em `Exercicio`
* `Aerobico`: descreve duração em minutos (ex.: `"[Aeróbico] Esteira: 30 min"`).
* `Musculacao`: descreve séries, repetições e carga (ex.: `"[Musculação] Supino: 4x10 com 40 kg"`).
* `Treino` armazena uma lista de `Exercicio` e o `Program.cs` chama `Descrever()` em cada exercício ao exibir os treinos do membro.

### Validação de acesso e regras por plano e situação
* O trancamento é validado polimorficamente via `PlanoAtivo.PermiteTrancamento()` (bloqueando `PlanoMensal` e permitindo `PlanoTrimestral` e `PlanoAnual`, desde que não haja pendência).
* O acesso às funcionalidades no console é direcionado pelo tipo real do usuário autenticado (`usuario is Membro` abre `MenuMembro`; `usuario is Instrutor` abre `MenuInstrutor`).
