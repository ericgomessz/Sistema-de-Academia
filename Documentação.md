# NexusFit — Especificação Funcional e Regras de Negócio

## 1. Apresentação do Sistema

### 1.1. O que o sistema faz?
O **NexusFit** organiza e centraliza a gestão operacional de uma academia no console. Ele cobre o ciclo de vida do membro: cadastro, contratação e renovação de plano, pagamento de mensalidade e acompanhamento da situação da matrícula, montagem de treinos, registro de avaliações físicas e consulta da evolução.

### 1.2. Para quem serve?
O sistema possui autenticação no console direcionando para o painel de cada perfil cadastrado:

| Perfil | O que pode fazer |
| :--- | :--- |
| **Membro** | Fazer login, contratar/renovar plano, trancar ou cancelar plano (quando permitido), pagar mensalidade pendente, consultar pagamentos e situação da matrícula, visualizar seus treinos e consultar sua evolução física. |
| **Instrutor** | Fazer login, cadastrar membros e instrutores, listar membros, montar treinos para membros, registrar avaliações físicas e consultar a evolução de um membro. |

### 1.3. Principais Funcionalidades
* **Autenticação e cadastro:** login no console com validação de senha via hash SHA-256, direcionando ao menu de `Membro` ou `Instrutor`, além do cadastro de novos membros e instrutores.
* **Planos por duração (`PlanoMensal`, `PlanoTrimestral`, `PlanoAnual`):** cada subclasse herda de `Plano`, calcula a mensalidade considerando fidelidade e define se permite trancamento.
* **Controle financeiro e de matrícula:** geração de fatura na contratação e renovação, baixa de mensalidade pendente, bloqueio de trancamento quando não permitido ou quando há pendência, e cálculo da situação do membro (`Sem plano`, `Trancado`, `Pendente de pagamento` ou `Ativo`).
* **Treinos:** montados por um `Instrutor` para um `Membro`, compostos por exercícios (`Aerobico` e `Musculacao`) exibidos via polimorfismo.
* **Avaliações físicas e evolução:** registro de data, peso (`PesoKg`), cintura (`CinturaCm`) e braço (`BracoCm`) por um `Instrutor`, com consulta histórica da evolução do membro.
* **Demonstração de POO no menu:** opção dedicada no menu principal para exibir na prática os 4 pilares (Abstração, Herança, Polimorfismo e Encapsulamento) e exceções tratadas.

---

## 2. Regras de Negócio

| Código | Regra |
| :--- | :--- |
| **RN01** | Cada membro possui apenas um plano ativo por vez (`ContratarPlano` bloqueia se já houver plano ativo; é preciso cancelar ou renovar conforme a regra). |
| **RN02** | A mensalidade varia conforme o plano (`PlanoMensal`, `PlanoTrimestral`, `PlanoAnual`) e o tempo de fidelidade do membro (`_mesesFidelidade`, com desconto de 3% por ano completo limitado a 15%). |
| **RN03** | O treino é montado por um `Instrutor` e exige ao menos um exercício válido. |
| **RN04** | A avaliação física registra data, peso e medidas (`CinturaCm` e `BracoCm`), exigindo valores positivos. |
| **RN05** | A situação do membro reflete se há plano ativo, se o plano está trancado e se existem pagamentos pendentes (`TemPendencia`), bloqueando operações como renovar ou trancar quando houver pendência. |
| **RN06** | Apenas planos com `PermiteTrancamento() == true` (`PlanoTrimestral` e `PlanoAnual`) aceitam trancamento; `PlanoMensal` lança `RegraNegocioException`. |

### 2.1. Planos por duração

| Plano | Duração | Regra de valor (`CalcularMensalidade`) | Permite trancamento? |
| :--- | :--- | :--- | :--- |
| **PlanoMensal** | 1 mês | Valor base (`120m`) ajustado pelo desconto de fidelidade | Não (`false`) |
| **PlanoTrimestral** | 3 meses | Valor base com desconto trimestral (`0.90m`) e desconto de fidelidade | Sim (`true`) |
| **PlanoAnual** | 12 meses | Valor base com desconto anual (`0.80m`) e desconto de fidelidade | Sim (`true`) |

Fórmula aplicada nos planos:

$$\text{mensalidade} = \text{ValorBase} \times \text{fatorPlano} \times (1 - \text{descontoFidelidade}(\text{mesesFidelidade}))$$
