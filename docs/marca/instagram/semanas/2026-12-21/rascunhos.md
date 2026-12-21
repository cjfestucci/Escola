# Rascunhos da semana de 21/12/2026 (@gestortaticooficial)

Preparado em 21/12/2026 (manhã) pelo agente semanal. A execução estava marcada para domingo, 20/12, às 18h, mas só rodou agora. **Nada foi publicado.** Revise, ajuste e publique pelo Meta Business Suite.
Obs.: o `calendario.md` vai até 18/12, então esta semana não tinha nada planejado. Temas: as duas novidades de 15/12 que a família e o clube veem (**recibo em PDF** e **Cobrar no WhatsApp**), mais um post leve de Natal na sexta, 25/12. Nenhum desses temas foi usado antes.

> ⚠️ **Antes de publicar segunda e quarta:** confirme que os commits `8ec95ec` (recibo) e `cdf4406` (Cobrar no WhatsApp) **já estão em produção** (`git pull` + `docker compose up -d --build` no servidor). Se não estiverem, troque a ordem e publique só o post de Natal até subir.

---

## Seg 21/12: carrossel "Pagou a mensalidade? O recibo sai na hora" (7 slides)

- **Formato:** carrossel (novidade do produto)
- **Arquivos:** `png/20261221-recibo-1.png` a `png/20261221-recibo-7.png` (o 7 é o CTA). Imagens (21/12): o próprio recibo em PDF do Demonstração FC (`telas/recibo-pdf.png`, capa e slide 4, como folha de papel — opção `doc` nova no modelo), a lista de Mensalidades com o 🧾 (3), o Portal da Família com "Baixar recibo" (5) e o painel de compartilhar (6).
- **Horário sugerido:** 19h

**Legenda:**
> Novidade no Gestor Tático: a mensalidade paga já tem recibo em PDF 🧾
>
> Marcou como paga, o recibo sai com a logo e o nome do clube, o valor (também por extenso), o responsável, o atleta, a categoria e a data do pagamento. A secretaria baixa pela lista de mensalidades, e a família baixa sozinha no Portal da Família. No celular, já abre o menu de compartilhar.
>
> Chega de bloco de recibo no fim do mês. Mande para quem cuida do financeiro do clube.
>
> Teste grátis por 7 dias: link na bio.

**Hashtags:** #escolinhadefutebol #futebolbase #gestaoesportiva #categoriasdebase #escolinha

**O que este post afirma → onde está a prova**
- Recibo em PDF só para mensalidade paga (e não cancelada) → `CLAUDE.md` "Recibo em PDF (desde 2026-12-15)"; commit `8ec95ec`.
- Conteúdo: logo e nome do clube, valor por extenso, responsável financeiro, atleta e categoria, referência (descrição), data do pagamento → `CLAUDE.md`, mesma seção ("Recebemos de {responsável financeiro} a quantia de R$ X ({por extenso}), referente a {descrição} do(a) atleta {nome} ({turma})").
- Equipe: ícone do recibo nas pagas em Mensalidades, financeiro e secretaria de qualquer atleta → `CLAUDE.md` (grupo `Balcao`; "ícone 🧾 nas pagas em Mensalidades").
- Família: botão "Baixar recibo" no Portal da Família, só dos próprios filhos → `CLAUDE.md` ("Responsável só do próprio filho"; `portal-financeiro` e `portal-aluno`).
- Celular abre o menu de compartilhar (WhatsApp, e-mail, Drive…); no computador, baixar → `CLAUDE.md` (`CompartilharArquivoService`).
- **Não** diz que o recibo vai sozinho por WhatsApp ou e-mail (fora do escopo) nem que é nota fiscal.

---

## Qua 23/12: carrossel "Cobrar no WhatsApp com a mensagem pronta" (7 slides)

- **Formato:** carrossel (novidade do produto)
- **Arquivos:** `png/20261223-cobrar-1.png` a `png/20261223-cobrar-7.png` (o 7 é o CTA). Imagens (21/12): a mensagem pronta gerada pelo sistema para uma cobrança atrasada do Demonstração FC (`telas/cobrar-mensagem.png`, capa e slide 4; responsável fictícia "Ana Ribeiro", Pix com chave `pix@clube-teste.test`), a lista de Mensalidades atrasadas com o botão (3) e o histórico da cobrança (6).
- **Horário sugerido:** 12h

**Legenda:**
> Cobrar mensalidade atrasada é a parte que ninguém gosta. A mensagem, pelo menos, pode vir pronta 📲
>
> Em Mensalidades, toda cobrança atrasada tem o botão "Cobrar no WhatsApp". Ele abre a conversa com o responsável financeiro do atleta e um texto educado com a mensalidade, o vencimento, os dias de atraso, o valor atualizado e o Pix copia e cola. Você confere, ajusta se quiser e envia. Nada sai sozinho.
>
> Salve e mostre para quem cuida das cobranças do clube.
>
> Teste grátis por 7 dias: link na bio.

**Hashtags:** #escolinhadefutebol #futebolbase #gestaoesportiva #treinadordefutebol #categoriasdebase

**O que este post afirma → onde está a prova**
- Botão "Cobrar no WhatsApp" só nas cobranças atrasadas (em aberto e vencidas), para financeiro e secretaria → `CLAUDE.md` "Cobrar no WhatsApp (desde 2026-12-15)"; commit `cdf4406`.
- Escolhe primeiro o responsável financeiro com celular válido; sem celular, avisa para cadastrar na Matrícula → mesma seção ("Sem responsável com celular → 400 orientando a cadastrar na Matrícula").
- Mensagem com primeiro nome do responsável, nome do clube, descrição, vencimento, dias de atraso, valor atualizado com multa e juros e, com o Pix ativo, o copia e cola → mesma seção.
- **O sistema não envia nada**: abre o WhatsApp e a pessoa confere e envia → mesma seção ("O sistema não envia nada sozinho"). Isso respeita a regra de não falar em WhatsApp automático.
- Fica no histórico da cobrança → mesma seção ("Cobrança pelo WhatsApp aberta para Fulano").
- **Não** fala em baixa automática do Pix, envio em massa nem mensagem editável por clube.
- "Um texto educado" na legenda é avaliação nossa do texto padrão; troque por "um texto pronto" se preferir não qualificar.

---

## Sex 25/12: post único "Feliz Natal a quem faz a base acontecer" (formato leve)

- **Formato:** post único (data comemorativa)
- **Arquivo:** `png/20261225-natal-1.png`
- **Horário sugerido:** 10h (Natal: publicar cedo ou agendar)

**Legenda:**
> Feliz Natal a quem faz a base acontecer ⚽
>
> Treinador que chega antes do treino, coordenação que resolve tudo, secretaria que atende todo mundo e as famílias que levam e buscam o ano inteiro. Boas festas e até 2027!

**Hashtags:** #escolinhadefutebol #futebolbase #categoriasdebase #feliznatal

**O que este post afirma → onde está a prova**
- Nada sobre o produto. Sem CTA de propósito (é uma mensagem de fim de ano); se quiser, acrescente "Teste grátis por 7 dias: link na bio" no fim.

**Stories (opcional):** repostar o carrossel do recibo na terça e, no dia 24, um story simples de boas festas; se houver recesso no suporte, avisar o período aqui.

---

## Pendências para o Cleber confirmar
1. **As duas novidades estão no ar?** Recibo em PDF (`8ec95ec`) e Cobrar no WhatsApp (`cdf4406`), ambos de 15/12. O agente não consegue conferir a produção.
2. **Prints que faltam** (os dois carrosséis estão só com texto): tirar do Demonstração FC, pôr em `telas/`, acrescentar `img:` no slide em `decks.js` e rodar `bash exportar.sh <chave>`.
   - Recibo: (a) lista de Mensalidades com o ícone 🧾 numa cobrança paga (capa ou slide 3); (b) o **PDF do recibo** aberto no celular, com o escudo fictício "DFC" (slide 4); (c) o Portal da Família com o botão "Baixar recibo" (slide 5); (d) o menu de compartilhar do celular (slide 6, opcional, depende de um aparelho de verdade).
   - Cobrar: (a) lista de Mensalidades com o botão "Cobrar no WhatsApp" numa atrasada (capa ou slide 3); (b) a mensagem pronta aberta no WhatsApp (slide 4). **Cuidado:** o número no print tem que ser fictício e não pode ser de ninguém (regra de dados fictícios: hoje o banco de dev não tem telefones); prefira um print que não mostre o número, ou recorte só o texto da mensagem.
3. **Nota fiscal:** o recibo não é NFS-e; o post não fala disso, mas pode aparecer pergunta nos comentários. Resposta sugerida: "É um recibo simples do pagamento; nota fiscal o sistema não emite."
4. **Recesso de fim de ano:** se o suporte tiver pausa, vale um story avisando (não incluído).
5. Nenhum post fala de baixa automática de Pix, boleto, cartão, envio automático por WhatsApp, NFS-e, preço ou cupom. Sem números inventados.
6. O agente não altera o `calendario.md`: acrescentar as linhas de 21 a 25/12 quando publicar (e marcar o 18/12 como publicado, se saiu). Há uma alteração não salva no `calendario.md` (a linha de identidade marcada como publicada na qui 17/12), que é sua e não foi tocada.
