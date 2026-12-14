# LGPD no Acolhe

Guia de estudo. Explica o que a lei exige num sistema de agenda para psicólogo e onde pesquisar.

Não é parecer jurídico. Confira tudo nas fontes do fim.

---

## 1. Resumo em 6 linhas

- O sistema guarda **dado pessoal** (nome, telefone) e **dado de saúde** (ser paciente de psicólogo, observações, consultas).
- Dado de saúde é **dado pessoal sensível** (LGPD, art. 5º, II). Regras mais duras.
- O psicólogo é o **controlador**. Quem hospeda e opera o sistema para ele é o **operador**.
- Base legal principal: **tutela da saúde** (art. 11, II, "f"). Consentimento não é a única porta.
- Além da LGPD, vale o **sigilo profissional** do CFP e a **guarda mínima de 5 anos** dos registros.
- Vazamento com risco relevante: comunicar a ANPD em **3 dias úteis** (Resolução CD/ANPD nº 15/2024).

---

## 2. Vocabulário mínimo

| Termo | O que é | Artigo |
|---|---|---|
| **Titular** | A pessoa dona dos dados. Aqui, o paciente. | art. 5º, V |
| **Dado pessoal sensível** | Dado de saúde, origem racial, religião, etc. | art. 5º, II |
| **Controlador** | Quem decide por que e como tratar os dados. | art. 5º, VI |
| **Operador** | Quem trata os dados em nome do controlador. | art. 5º, VII |
| **Encarregado (DPO)** | Canal entre controlador, titulares e ANPD. | art. 5º, VIII e art. 41 |
| **Tratamento** | Qualquer operação: coletar, guardar, ler, apagar, enviar. | art. 5º, X |
| **ANPD** | Autoridade Nacional de Proteção de Dados. Fiscaliza e multa. | art. 55-A |

---

## 3. Que dados o Acolhe trata hoje

Lido do código em `src/api/Domain`:

- **Paciente**: `Nome`, `Telefone`, `Observacoes` (texto livre, até 500 caracteres).
- **Consulta**: data, horário, vínculo paciente ↔ psicólogo.
- **Pagamento**: consulta paga e data (`PagoEm`).
- **Psicólogo**: conta de login (ASP.NET Identity).

Por que tudo isso conta como **sensível**:

- Saber que alguém é paciente de psicólogo já revela informação de saúde.
- `Observacoes` é texto livre. Na prática, vira anotação clínica.
- Pagamento ligado a consulta também revela o atendimento.

---

## 4. Princípios (art. 6º)

São 10. Os que mais pesam aqui:

- **Finalidade**: usar os dados só para o motivo declarado (agendar, atender, cobrar).
- **Necessidade**: coletar o mínimo. Cada campo novo precisa de um motivo.
- **Segurança**: proteger contra acesso indevido e vazamento.
- **Prevenção**: evitar o dano antes que ocorra.
- **Transparência**: o paciente sabe o que é guardado e por quê.
- **Responsabilização**: provar que cumpre a lei (registros, políticas, logs).

Os outros: adequação, livre acesso, qualidade dos dados, não discriminação.

---

## 5. Base legal

Todo tratamento precisa de uma base legal. Para dado sensível, a lista é a do **art. 11**.

| Uso no sistema | Base legal provável | Artigo |
|---|---|---|
| Cadastro, agenda, observações clínicas | **Tutela da saúde**, em procedimento feito por profissional de saúde | art. 11, II, "f" |
| Guardar registros por 5 anos (regra do CFP) | **Obrigação legal ou regulatória** | art. 11, II, "a" |
| Pagamento, recibo, dados fiscais | Obrigação legal; execução de contrato | art. 7º, II e V |
| Lembrete por WhatsApp | Ponto de dúvida. Ver seção 9. | — |

Pontos de atenção:

- **Consentimento** (art. 11, I) precisa ser específico e destacado. Pode ser revogado a qualquer momento (art. 8º, §5º).
- Se tudo depende de consentimento e o paciente revoga, o tratamento para. Por isso não costuma ser a base principal.
- **Proibido** compartilhar dado de saúde com outro controlador para obter vantagem econômica (art. 11, §4º).
- Paciente **criança ou adolescente**: regras extras do **art. 14** (melhor interesse, consentimento de um dos pais).

---

## 6. Direitos do paciente (art. 18)

O paciente pode pedir:

1. Confirmação de que existe tratamento.
2. Acesso aos dados.
3. Correção de dados errados.
4. Anonimização, bloqueio ou eliminação de dado desnecessário.
5. Portabilidade.
6. Eliminação dos dados tratados com consentimento.
7. Saber com quem os dados foram compartilhados.
8. Saber o que acontece se não consentir.
9. Revogar o consentimento.

Conflito importante:

- O paciente pede para apagar tudo.
- O CFP exige guardar o registro por **5 anos**.
- A obrigação legal permite manter (art. 16, I). O pedido vira bloqueio, não exclusão imediata.

O CFP também garante ao paciente **acesso integral ao prontuário** (Resolução CFP nº 1/2009, art. 5º, II).

---

## 7. Sigilo profissional (CFP)

A LGPD se soma às regras do psicólogo:

- **Código de Ética do Psicólogo** (Resolução CFP nº 10/2005): sigilo nos arts. 9º e 10.
- **Resolução CFP nº 1/2009** (registro documental):
  - Registro obrigatório, em papel ou **informatizado** (art. 1º).
  - Conteúdo mínimo: identificação, demanda, evolução, encaminhamento/encerramento (art. 2º).
  - Guarda mínima de **5 anos** (art. 4º, §1º).
  - Guardar em local que garanta sigilo (art. 4º, §2º).
- **Descarte**: após o prazo, destruir de forma que não seja possível ler (FAQ do CFP).
- **Resolução CFP nº 6/2019**: elaboração de documentos escritos (laudos, relatórios).
- **Atendimento online / uso de tecnologia**: Resolução CFP nº 9/2024. Pesquise se ela substituiu a nº 11/2018.

---

## 8. O que isso significa no sistema

Tradução da lei em requisito. São itens para pesquisar, não implementação pronta.

**Acesso**

- Cada psicólogo vê só os próprios pacientes (isolamento por usuário).
- Autenticação forte. Pesquise: MFA no ASP.NET Identity.

**Criptografia**

- Em trânsito: HTTPS/TLS obrigatório.
- Em repouso: disco do banco criptografado. Pesquise: criptografia de coluna para `Observacoes` (pgcrypto, ou Data Protection API do .NET).

**Rastreabilidade**

- Registrar quem leu ou alterou dado de paciente (log de auditoria).
- Registro das operações de tratamento: art. 37.

**Retenção**

- Guardar no mínimo 5 anos após o último atendimento.
- Depois: eliminar ou anonimizar (art. 16).
- Backups também contam.

**Direitos do titular**

- Exportar os dados de um paciente (acesso e portabilidade).
- Corrigir dados.
- Bloquear ou eliminar respeitando o prazo do CFP.

**Logs e ambiente de desenvolvimento**

- Não gravar dado de paciente em log de aplicação.
- Não usar dado real em teste. Usar dados fictícios.

**Minimização**

- Cada campo novo (CPF, endereço, e-mail) precisa de motivo claro.

---

## 9. Lembrete por WhatsApp

Como funciona hoje no requisito: botão abre `wa.me` no navegador com a mensagem pronta. O envio é manual.

Pontos para estudar:

- A mensagem revela que a pessoa tem consulta com psicólogo. Isso é **dado de saúde**.
- O texto passa pela Meta (WhatsApp). Pesquise: a Meta vira operadora ou controladora nesse fluxo?
- O celular do paciente pode ser compartilhado ou visto por outra pessoa.
- Pesquise: base legal do lembrete (tutela da saúde vs. consentimento específico para contato por WhatsApp).
- Pesquise: texto neutro, sem citar "psicólogo" ou "terapia".

---

## 10. Controlador, operador, encarregado

- **Psicólogo autônomo**: é o controlador dos dados dos pacientes.
- **Quem oferece o sistema** (você, se hospedar para outros): é operador. Responde junto em caso de dano se descumprir a lei ou as instruções (art. 42).
- **Contrato** entre os dois define instruções, segurança e o que acontece no fim.
- **Encarregado** (art. 41): em regra, obrigatório.
- **Agente de pequeno porte** (Resolução CD/ANPD nº 2/2022) pode ser dispensado do encarregado e ganha prazos em dobro.
  - Exceção: quem faz **tratamento de alto risco** perde esse regime (art. 3º).
  - Alto risco = um critério geral (larga escala **ou** afetar direitos fundamentais) + um específico (ex.: **dado sensível**) (art. 4º).
  - Mesmo dispensado, precisa manter canal de comunicação com o titular (art. 11, §1º).
- **Relatório de Impacto (RIPD)**: a ANPD pode exigir (art. 38). Comum em tratamento de dado sensível.

---

## 11. Incidente de segurança (vazamento)

- **Obrigação**: comunicar a ANPD e o titular quando houver risco ou dano relevante (art. 48).
- **Prazo**: **3 dias úteis** a partir do conhecimento (Resolução CD/ANPD nº 15/2024).
- **Dado sensível** está entre os critérios que tornam o incidente relevante.
- O controlador precisa manter **registro dos incidentes**, mesmo dos não comunicados. Pesquise o prazo de guarda desse registro na Resolução 15/2024.

---

## 12. Sanções (art. 52)

- Advertência.
- Multa de até **2% do faturamento**, limitada a **R$ 50 milhões por infração**.
- Publicização da infração.
- Bloqueio ou eliminação dos dados.
- Suspensão ou proibição do tratamento.

---

## 13. Termos para pesquisar

- "LGPD art. 11 tutela da saúde profissionais de saúde"
- "dado pessoal sensível saúde LGPD consentimento"
- "ANPD agente de tratamento de pequeno porte alto risco"
- "ANPD guia agentes de tratamento e encarregado"
- "ANPD guia orientativo segurança da informação agentes de pequeno porte"
- "RIPD relatório de impacto à proteção de dados modelo ANPD"
- "Resolução CD/ANPD 15/2024 comunicação de incidente"
- "registro das operações de tratamento ROPA LGPD"
- "Resolução CFP 1/2009 registro documental prontuário"
- "Resolução CFP 9/2024 tecnologias da informação e comunicação"
- "prontuário eletrônico psicologia sigilo LGPD"
- "WhatsApp dado de saúde LGPD clínica"
- "privacy by design LGPD art. 46 §2º"

---

## 14. Fontes

Lei:

- [Lei 13.709/2018 (LGPD), texto compilado – Planalto](https://planalto.gov.br/ccivil_03/_ato2015-2018/2018/lei/L13709compilado.htm)

ANPD:

- [Resolução CD/ANPD nº 2/2022 – agentes de pequeno porte](https://www.normasbrasil.com.br/norma/resolucao-2-2022_426801.html)
- [Resolução CD/ANPD nº 15/2024 – incidentes (LegisWeb)](https://www.legisweb.com.br/legislacao/?id=458235)
- [Resumo do prazo de 3 dias úteis (Contábeis)](https://www.contabeis.com.br/artigos/72514/anpd-exige-notificacao-de-incidentes-de-seguranca-em-3-dias-uteis/)
- Portal da ANPD: gov.br/anpd → "Guias orientativos"

CFP:

- [Resolução CFP nº 1/2009 – registro documental](https://www.legisweb.com.br/legislacao/?id=112145)
- [FAQ CFP – guarda e descarte de documentos](https://site.cfp.org.br/faq/como-devo-fazer-guarda-e-descarte-de-documentos-utilizados-no-atendimento/)
- [Código de Ética do Psicólogo – CFP](https://site.cfp.org.br/categoria_resolucoes/codigo-de-etica/)
- [Resolução CFP nº 6/2019 – documentos escritos](https://www.sepsi.ufscar.br/arquivos/regulamentacao/resolucaocfp-06-2019.pdf)
- [Resolução CFP nº 9/2024 – TICs](https://www.legisweb.com.br/legislacao/?id=462577)

Leitura de apoio:

- [Serpro – LGPD e dados sensíveis de saúde](https://serpro.gov.br/lgpd/noticias/2019/paciente-no-comando-lgpd-dados-sensiveis-saude)
- [Unicamp – tratamento de dados sensíveis de saúde](https://privacidade.unicamp.br/arquivo/uploads/apresentacao-20230809-o-tratamento-de-dados-pessoais-sensiveis-referentes-a-saude)

---

_Fontes consultadas em 13/12/2026._
