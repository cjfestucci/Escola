# Rascunhos da semana de 14/12/2026 (@gestortaticooficial)

Preparado em 07/12/2026 pelo agente semanal. **Nada foi publicado.** Revise, ajuste e publique pelo Meta Business Suite.
Obs.: o `calendario.md` vai até 11/12 e a semana de 07/12 já tem rascunhos e artes (`semanas/2026-12-07/`), então estes são da semana seguinte. Temas: virada de temporada (checklist de dezembro), identidade do clube (nome, logo, cor e fuso) e uma dica rápida sobre os guias de uso dentro do app. Nenhum deles foi usado antes.

---

## Seg 14/12: carrossel "Feche 2026 e deixe 2027 pronto" (8 slides)

- **Formato:** carrossel (checklist, bom para salvar)
- **Arquivos:** `png/20261214-temporada-1.png` a `png/20261214-temporada-8.png` (o 8 é o CTA; prints na capa e nos slides 3 e 6)
- **Horário sugerido:** 19h

**Legenda:**
> Dezembro é a hora de arrumar a casa, antes que janeiro chegue com tudo junto 📋
>
> Um checklist rápido no Gestor Tático: desative quem saiu (o histórico fica guardado), crie as categorias de 2027 e atualize o valor da mensalidade, filtre os atestados que vencem nas férias, veja quem ainda não aceitou o termo de matrícula e gere as mensalidades de janeiro com prévia.
>
> Salve para fazer com calma nesta semana.
>
> Teste grátis por 7 dias: link na bio.

**Hashtags:** #escolinhadefutebol #futebolbase #gestaoesportiva #categoriasdebase #escolinha

**O que este post afirma → onde está a prova**
- Desativar em vez de excluir, cadastro e histórico guardados → `CLAUDE.md` "Desativar/Cancelar em vez de excluir"; `site/lgpd-ficha-de-saude-escolinha.html` ("O atleta pode ser desativado").
- Atleta inativo fica fora da geração de mensalidades; categoria (turma) sem valor fica de fora → `CLAUDE.md` "Mensalidades em lote" ("Só alunos ativos de turma ativa"; "sem valor, a turma fica de fora"); `site/mensalidade-escolinha-de-futebol.html` (prévia com "quem está sem valor").
- Valor da mensalidade fica na categoria → `CLAUDE.md` (`Turma.ValorMensalidade`); site, página de mensalidade.
- Trocar o atleta de categoria na matrícula → o formulário da matrícula tem o campo de turma (edição normal do atleta).
- Filtro de atestado vencido / vence em 30 dias → `CLAUDE.md` "Validade do atestado médico" (filtro "Atestado" na Matrícula).
- Filtro "Aguardando aceite" e "Reenviar e-mail da matrícula" → `CLAUDE.md` "LGPD: termo de matrícula" (o print do slide 6 mostra o aviso com esse botão).
- Prévia antes de gerar, isentos, gerar de novo não duplica → `site/mensalidade-escolinha-de-futebol.html`; `CLAUDE.md` "Mensalidades em lote".
- Não fala em promoção automática de categoria, Pix automático, boleto nem preço.

---

## Qua 16/12: carrossel "O sistema com a cara do seu clube" (8 slides)

- **Formato:** carrossel
- **Arquivos:** `png/20261216-identidade-1.png` a `png/20261216-identidade-8.png` (o 8 é o CTA; o print `telas/configuracao-geral.png` aparece na capa e nos slides 3 e 4)
- **Horário sugerido:** 12h

**Legenda:**
> O pai abre o portal e reconhece o clube na hora? 🎨
>
> No Gestor Tático o administrador coloca o nome e a logo do clube, que aparecem no menu da equipe e no Portal da Família, escolhe a cor principal dos botões e do menu (com prévia antes de salvar) e ajusta o fuso horário para o "hoje" da chamada e das mensalidades bater com a sua cidade. Cada mudança fica no histórico.
>
> Mande para quem cuida da comunicação do clube.
>
> Teste grátis por 7 dias: link na bio.

**Hashtags:** #escolinhadefutebol #clubedefutebol #futebolbase #gestaoesportiva #categoriasdebase

**O que este post afirma → onde está a prova**
- Nome e logo editados pelo Admin em Configurações → Geral; logo PNG/JPEG/WEBP até 2 MB, ao lado do nome no menu → `CLAUDE.md` "Identidade da escola" e "Logo da empresa"; o próprio print (`configuracao-geral.png`).
- Nome nos e-mails e no termo de matrícula → texto de ajuda da tela no print ("Aparece nos e-mails, no termo de matrícula…"); `CLAUDE.md` (`TermoMatricula` com o nome da escola).
- Logo e nome também no Portal da Família → o menu lateral (`app-sidebar`) é o mesmo para quem está logado, inclusive responsáveis, e mostra `logoUrl` + `nomeApp` (conferido em `frontend/src/app/shared/sidebar/sidebar.component.html` e `app.component.html`).
- Cor principal: amostras + "outra cor", prévia ao vivo, cor clara demais recusada (contraste com texto branco); Gestão (Admin e Coordenador) → `CLAUDE.md` "Cor principal do tema".
- Fuso define o "hoje" da chamada e quando a cobrança atrasa → `CLAUDE.md` "Data, hora e fuso horário"; texto de ajuda do print.
- Tudo vai para o histórico da Configuração Geral → `CLAUDE.md` ("Tudo vai pro histórico da `ConfiguracaoEscola`").
- **Não** diz que a tela de login mostra a logo (sem sessão, a marca é sempre a do Gestor Tático).

---

## Sex 18/12: post único "Dúvida no sistema? O guia está lá dentro" (formato leve)

- **Formato:** post único (dica rápida)
- **Arquivo:** `png/20261218-ajuda-1.png`
- **Horário sugerido:** 19h

**Legenda:**
> Dica de sexta: travou em alguma tarefa no sistema? 💡
>
> Dentro do Gestor Tático, no menu Ajuda, ficam os Guias de uso, organizados por tarefa (primeiros passos, Pix, mensalidades, chamada, jogos, Portal da Família…) e com busca. Não achou a resposta? Pelo Fale conosco, no mesmo menu, a mensagem chega direto no nosso suporte e a resposta vem no seu e-mail.
>
> Teste grátis por 7 dias: link na bio.

**Hashtags:** #escolinhadefutebol #gestaoesportiva #futebolbase #treinadordefutebol

**O que este post afirma → onde está a prova**
- Menu Ajuda com Guias de uso por tarefa e busca; Fale conosco → `CLAUDE.md` "Ajuda: Fale conosco…" e "Guias de uso (desde 2026-10-17)"; seções conferidas em `frontend/src/app/pages/ajuda-guias/ajuda-guias.component.html` (primeiros passos, equipe, turmas, atletas, recebimento, mensalidades, chamada, jogos, Portal da Família, problemas comuns).
- Resposta pelo e-mail → `CLAUDE.md` (Reply-To na pessoa; quem escreveu recebe cópia).
- Os guias são só para a equipe logada (os pais têm o "Fale com o clube"); a legenda não fala de pais.

**Stories (opcional):** repostar o post e, no dia seguinte, caixinha "Qual tarefa do clube você gostaria de ver num guia aqui no Instagram?".

---

## Revisão de 15/12/2026 (Claude, a pedido do Cleber)

- **Textos** de quarta (identidade) e sexta (ajuda) conferidos contra o `CLAUDE.md`: corretos, mantidos.
- **Identidade (qua 16/12):** usava o mesmo print 3 vezes, e o clube Demonstração estava **sem logo** (o slide da logo mostrava "Sem logo"). O Demonstração FC local ganhou um **escudo fictício "DFC"** (genérico, não imita clube real) e, só durante as capturas, a **cor vermelha**; depois a cor voltou ao padrão. Prints novos em `telas/`: `menu-logo` (capa: menu com a logo e a cor do clube), `config-geral-vermelho` (slides 3 e 6), `config-logo` (4), `config-cor` (5) e `config-historico` (7, o histórico com "Cor principal alterado" e "Logo da empresa alterada").
- **Ajuda (sex 18/12):** ganhou celular com o print `ajuda-guias`, enquadrado no guia "7. Fazer a chamada do treino". **De propósito, sem o índice dos guias**: o item 5 se chama "Configurar o recebimento por Pix (e a baixa automática)", e a baixa automática não vai para o Instagram antes do teste real com o 1º clube.
- Artes regeradas com o modelo atual (prints em celular e o CTA novo).

## Pendências para o Cleber confirmar
1. **Prints que faltam (opcionais):** (a) a seção **Cor principal** de Configurações → Geral, com as amostras (slide 5 de identidade, hoje só texto); (b) o **menu com uma logo de clube** (desktop ou celular com o menu aberto), que provaria o slide 4 melhor que a tela de configuração; (c) a tela **Ajuda → Guias de uso** para o post de sexta (hoje só texto); (d) o **filtro "Atestado"** aberto na lista de atletas para o slide 5 da temporada. Tirar do Demonstração FC, pôr em `telas/`, acrescentar `img:` no slide em `decks.js` e rodar `bash exportar.sh <chave>`.
2. **Slide 3 da temporada** usa o print do histórico do atleta (`matricula-historico.png`, mostra "CRIADO" e o botão "Desativar"), não um atleta desativado. Se preferir, troque por um print do filtro "Inativos".
3. **Cor do clube no portal:** a cor é aplicada pelo cliente da sessão, então os pais também veem; o post diz só "botões e menu" sem falar do login. Confirme que no Demonstração FC, logado como responsável, a cor e a logo aparecem como esperado.
4. **Guia de uso atualizado?** O `CLAUDE.md` pede atualizar os guias quando um fluxo muda; vale conferir se o guia de "Recebimento" já fala da conta Asaas própria antes de mandar as pessoas para lá.
5. Nenhum post fala de baixa automática de Pix, boleto, cartão, WhatsApp automático, NFS-e, preço ou cupom. Sem números inventados.
6. Novidade do produto nos últimos 7 dias (`git log`): só commits de Instagram. Nada novo para divulgar.
7. O agente não altera o `calendario.md`: acrescentar as linhas de 14 a 18/12 quando publicar. Considere também um aviso de recesso de fim de ano do suporte (se houver), que este rascunho não inclui.
