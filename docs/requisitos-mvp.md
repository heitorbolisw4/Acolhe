# Acolhe: requisitos do MVP

## Escopo do MVP

O psicólogo gerencia a própria agenda.

- Agenda consultas.
- Vê a agenda em um calendário.
- Cadastra pacientes.
- Registra pagamentos.
- Lembra o paciente da consulta pelo WhatsApp (envio manual).

**Fora do MVP:**

- Acesso do paciente ao sistema.
- Envio automático de mensagens (API do WhatsApp).
- Pagamento online.
- Prontuário clínico.
- Vários psicólogos na mesma clínica.

---

## Requisitos funcionais

Legenda:

- **(usuário)**: definido por você.
- **(sugerido)**: adicionado porque o MVP depende dele.

### Conta

**RF01 (sugerido): Cadastrar psicólogo.**
Nome, CRP, e-mail e senha.

**RF02 (sugerido): Login.**
O psicólogo entra com e-mail e senha.

**RF03 (sugerido): Isolamento de dados.**
Cada psicólogo vê só os próprios pacientes, consultas e pagamentos.

### Pacientes

**RF04 (usuário): Cadastrar paciente.**
Nome, telefone (com DDD) e observações.

**RF05 (sugerido): Listar e buscar pacientes.**
Busca por nome.

**RF06 (sugerido): Editar paciente.**
Corrigir nome, telefone e observações.

**RF07 (sugerido): Perfil do paciente.**
Mostra dados, próximas consultas e histórico.

### Consultas e agenda

**RF08 (usuário): Agendar consulta.**
Paciente, data/hora de início, duração e observações.

**RF09 (sugerido): Bloquear horário sobreposto.**
O sistema recusa consulta que choca com outra do mesmo psicólogo.

**RF10 (usuário): Ver agenda em calendário.**
Visões por dia e por semana.

**RF11 (sugerido): Mudar status da consulta.**
Confirmar, cancelar, marcar como realizada.

**RF12 (sugerido): Remarcar consulta.**
Muda data/hora, respeitando o RF09.

### Pagamentos

**RF13 (usuário): Registrar pagamento.**
Vinculado a uma consulta. Valor, data e forma (Pix, dinheiro, cartão).

**RF14 (sugerido): Ver consultas não pagas.**
Lista das consultas realizadas sem pagamento.

### Lembrete por WhatsApp

**RF15 (usuário): Botão de lembrete no perfil do paciente.**
Abre o WhatsApp Web no navegador com a mensagem pronta.
O psicólogo clica em enviar.

Mensagem padrão:

```
Olá, {nome}! Sua consulta é amanhã, {data}, às {hora}.
```

Link usado:

```
https://wa.me/55{telefone}?text={mensagem codificada em URL}
```

**RF16 (sugerido): Lista de lembretes do dia.**
Mostra as consultas de amanhã, cada uma com o botão do RF15.

---

## Regras de negócio

- **RN01:** consulta não pode começar no passado.
- **RN02:** duração maior que zero.
- **RN03:** só consulta Pendente ou Confirmada pode ser cancelada.
- **RN04:** só consulta Confirmada pode virar Realizada.
- **RN05:** uma consulta tem no máximo um pagamento.
- **RN06:** pagamento não pode ter data no futuro.
- **RN07:** telefone com DDD, 10 ou 11 dígitos.

---

## Front-end: fatias para o agente

Cada fatia vira um pedido para o agente. Ele implementa e você confere antes de pedir a próxima.

Formato de cada fatia:

- **O que construir:** um card, botão, tela ou formulário.
- **RF:** qual requisito atende.
- **Pronto quando:** o que você confere na tela.

### Fase 1: Conta

**F01: Tela de cadastro do psicólogo.** RF01.
Pronto quando: cadastro válido redireciona para o login, e CRP inválido mostra erro no campo.

**F02: Tela de login.** RF02.
Pronto quando: login válido abre a agenda, e senha errada mostra a mensagem de erro.

**F03: Layout base com menu.** Agenda, Pacientes, Pagamentos, Sair.
Pronto quando: as rotas sem login redirecionam para a tela de login.

### Fase 2: Pacientes

**F04: Formulário "Novo paciente".** RF04.
Pronto quando: salva o paciente, e um telefone sem DDD mostra erro.

**F05: Lista de pacientes com busca.** RF05.
Pronto quando: digitar parte do nome filtra a lista.

**F06: Card de perfil do paciente.** RF07.
Pronto quando: o card mostra os dados, as próximas consultas e o histórico.

**F07: Botão "Editar" no perfil.** RF06.
Pronto quando: a alteração aparece no perfil sem precisar recarregar a página.

### Fase 3: Agenda

**F08: Calendário semanal.** RF10.
Pronto quando: as consultas aparecem no horário certo, com cor por status.

**F09: Alternar visão dia/semana.** RF10.

**F10: Formulário "Nova consulta".** RF08 e RF09.
Pronto quando: salva a consulta, e um horário em conflito mostra o erro da API (409).

**F11: Card da consulta (ao clicar no calendário).** RF11.
Botões: Confirmar, Cancelar, Marcar como realizada.
Pronto quando: cada botão aparece só no status permitido (RN03 e RN04).

**F12: Botão "Remarcar" no card da consulta.** RF12.

### Fase 4: Pagamentos

**F13: Botão "Registrar pagamento" no card da consulta.** RF13.
Pronto quando: o botão some depois de pagar (RN05).

**F14: Lista de consultas não pagas.** RF14.

### Fase 5: Lembrete

**F15: Botão "Lembrar no WhatsApp" no perfil do paciente.** RF15.
Pronto quando: abre `wa.me` em uma nova aba com a mensagem preenchida.

**F16: Card "Lembretes de amanhã".** RF16.
Pronto quando: lista as consultas de amanhã, cada uma com o botão do F15.

### Regra para o agente

- Uma fatia por pedido.
- O endpoint da API precisa existir antes da fatia. Se não existir, o agente avisa e para.
- O agente não inventa campos que não estão no RF.

---

## Desafio

**Garanta o RF09 no banco, sem depender só do código C#.**

O problema:

- Duas requisições chegam ao mesmo tempo para o mesmo horário.
- As duas checam "tem conflito?" e as duas recebem "não".
- As duas salvam. Agenda com conflito.

Isso é uma **race condition** (condição de corrida).

O que fazer:

1. Escreva um teste que dispara 2 agendamentos iguais em paralelo e prove que os dois passam.
2. Crie no Postgres uma **exclusion constraint** que impede intervalos sobrepostos para o mesmo psicólogo.
3. Rode o teste de novo. Um deve falhar.
4. Trate o erro do Postgres na API e devolva **409 Conflict**.

Pesquise:

- Postgres: `EXCLUDE USING gist`, tipo `tstzrange`, extensão `btree_gist`.
- EF Core: `migrationBuilder.Sql(...)` para SQL cru em migration.
- Npgsql: `PostgresException` e o `SqlState` de exclusion violation (`23P01`).
- Testes: `WebApplicationFactory` + Testcontainers for .NET.

Bônus: a constraint deve ignorar consultas canceladas.
Pesquise "partial exclusion constraint" (`EXCLUDE ... WHERE`).
