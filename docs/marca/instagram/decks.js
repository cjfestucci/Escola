// Textos dos carrosséis. Cada chave é um carrossel (ou post único); o nome vira o prefixo dos PNGs em png/.
// Slide: {t:'capa'|'claro'|'verde', tag, h, p, list, passo, n, b, img, foco}. img = print em telas/ (celular na parte de baixo). <em> destaca em verde. Veja carrosseis.html.
// CTA final de todo carrossel (desde 30/11/2026 com dois celulares; antes, slide verde só com texto).
const CTA={t:'cta',h:'Teste grátis<br>por <em>7 dias</em>',p:'Gestão para escolinhas e clubes de base.',list:['Sem cartão de crédito','Sem instalar nada','No celular e no computador'],b:'Link na bio',imgs:['chamada-celular.png','matricula-lista.png']};
const decks={
apresentacao:[
{t:'capa',tag:'Novo por aqui',h:'Gestão para escolinhas e <em>clubes de base</em>',p:'Atletas, chamada, jogos, mensalidades com Pix e Portal da Família. Tudo num sistema só.'}
],
mensalidade:[
{t:'capa',tag:'Mensalidade',h:'Fechar a mensalidade da escolinha em <em>minutos</em>',p:'Sem planilha, sem conferir Pix um por um.'},
{h:'O mês fecha e a <em>conta não bate</em>',p:'Conferir quem pagou. Lembrar quem não pagou. Calcular o atraso. Responder "qual é a chave Pix?" pela décima vez.'},
{t:'claro',h:'Valor na <em>categoria</em>, desconto no <em>atleta</em>',p:'O valor fica na categoria (Sub-9, Sub-11…). Bolsa e desconto para irmãos ficam no atleta, em percentual e com o motivo anotado.',n:'Desconto de 100% = atleta isento, sem cobrança.'},
{h:'Gere o mês <em>inteiro</em> de uma vez',p:'Antes de gravar, uma prévia mostra quem recebe cobrança, quem já tem e quem é isento.',n:'Gerar de novo não duplica: quem já tem a mensalidade não ganha outra.'},
{t:'claro',h:'Pix com <em>QR Code</em> em cada cobrança',p:'O responsável vê no Portal da Família e recebe por e-mail. É só copiar e pagar no app do banco.'},
{h:'Multa e juros? <em>O sistema calcula</em>',p:'O valor atualizado do dia já sai certo no código Pix e no e-mail da cobrança. Sem conta de cabeça.'},
{t:'claro',h:'Recebeu? <em>Um clique.</em>',p:'Marcar paga. A lista separa o que está a vencer, atrasado e pago, e o painel mostra o recebido no mês e o total em aberto.'},
CTA],
chamada:[
{t:'capa',tag:'Chamada',h:'Chamada em menos de <em>1 minuto</em>',p:'No celular, do campo. E a frequência sai pronta.'},
{h:'Lista no papel <em>não vira informação</em>',p:'Quem está faltando? Quem sumiu há três treinos? Sem esse dado, a desistência só aparece quando já é tarde.'},
{t:'claro',h:'Três toques e <em>pronto</em>',list:['Abra Chamada e escolha a turma','Toque em "Todos presentes"','Ajuste só as exceções e salve'],passo:true,n:'Treino que já passou? Escolha a data e lance.'},
{h:'Falta justificada <em>não pesa</em> contra',p:'A frequência de cada atleta aparece ao lado do nome, por período, em verde, amarelo ou vermelho. A falta justificada fica fora da conta.'},
{t:'claro',h:'3 faltas seguidas? <em>O sistema avisa</em>',p:'O atleta ganha um selo e aparece no painel da coordenação. É a hora de conversar com a família, antes da desistência.'},
{h:'A família <em>acompanha</em> pelo portal',p:'No Portal da Família, o responsável vê a frequência do filho e as últimas chamadas. Sem surpresa de "ele disse que estava indo".'},
CTA],
convocacao:[
{t:'capa',tag:'Convocação',h:'Quem está <em>suspenso</em> no próximo jogo?',p:'O sistema responde antes de você escalar.'},
{h:'Súmula no papel, cartão <em>na memória</em>',p:'Em dia de jogo, alguém sempre escala um atleta suspenso. Com tudo registrado, o aviso aparece sozinho.'},
{t:'claro',h:'As regras, <em>calculadas</em>',list:['Vermelho: suspenso do próximo jogo','Limite de amarelos: suspenso e a contagem recomeça','Pendurado: a um amarelo da suspensão'],n:'Você define o limite de amarelos de cada campeonato.'},
{h:'Na convocação, tudo <em>ao lado do nome</em>',list:['Suspenso ou pendurado','Frequência nos treinos e faltas seguidas','Atestado médico vencido na data do jogo']},
{t:'claro',h:'São <em>avisos</em>. A decisão é do treinador.',p:'O sistema informa, não impede. Pode haver um bom motivo para escalar, e quem decide é a comissão.'},
{h:'Cada família vê só o <em>próprio filho</em>',p:'No portal, os pais veem se o filho foi convocado e se é titular. Nunca a escalação completa nem dados de outros atletas.'},
CTA],
'20261109-portal':[
{t:'capa',tag:'Portal da Família',h:'Os pais perguntam. O portal <em>responde antes</em>.',p:'Convocação, frequência e Pix do filho, sem depender do WhatsApp.'},
{h:'"Ele foi <em>convocado</em>?"',p:'"Qual é o Pix?" "Foi ao treino ontem?" A coordenação responde isso o dia inteiro, uma mensagem por vez.'},
{t:'claro',h:'Cada responsável tem o <em>próprio acesso</em>',p:'O clube cadastra o atleta com o e-mail do responsável. Ele recebe o convite, cria a senha e entra pelo celular, sem baixar aplicativo.',n:'Pai e mãe podem ter acesso ao mesmo atleta.'},
{h:'Jogos e <em>convocação</em>',list:['Próximos jogos do time do filho','Se a convocação saiu e se ele foi chamado','Jogo cancelado aparece como cancelado']},
{t:'claro',h:'Frequência e <em>mensalidade</em>',list:['Percentual de presença e últimas chamadas','Cobranças de todos os filhos numa lista','Pix com QR Code em cada mensalidade']},
{h:'Cada família vê <em>só o próprio filho</em>',p:'Nada de lista de atletas, escalação completa ou dados de outras crianças. A privacidade vem desenhada no sistema.'},
{t:'claro',h:'Para o clube: <em>menos mensagem repetida</em>',p:'A família encontra a resposta sozinha, e a coordenação ganha tempo para o que importa. O portal vale para todos os responsáveis do clube.'},
CTA],
'20261111-saude':[
{t:'capa',tag:'Ficha de saúde',h:'Atestado <em>vencido</em> e ninguém percebeu?',p:'Ficha de saúde e atestado médico no mesmo lugar do atleta.'},
{h:'Escolinha guarda <em>dado de criança</em>',p:'Alergias, medicamentos, laudos, atestados. Um papel perdido na mochila do treinador não é um bom arquivo.'},
{t:'claro',h:'Uma ficha <em>por atleta</em>',list:['Alergias e restrições alimentares','Medicamentos e condições de saúde','Plano de saúde, pediatra e contato de emergência']},
{h:'Atestado com <em>data de validade</em>',p:'Registre até quando o atestado vale. O sistema mostra um selo na lista de atletas e um filtro de vencidos e de vencendo em 30 dias.'},
{t:'claro',h:'O aviso aparece <em>onde você decide</em>',list:['No painel de atenção da coordenação','Na convocação, se não vale na data do jogo','No portal, para a família providenciar o novo']},
{h:'Documentos <em>não ficam em link público</em>',p:'Exames e laudos anexados só abrem para a equipe do clube e para o responsável daquele atleta. Toda alteração fica no histórico.'},
{t:'claro',h:'Consentimento <em>registrado</em>',p:'No primeiro acesso ao portal, o responsável lê e aceita o termo de matrícula. O sistema guarda o texto aceito, a data e o IP.',n:'Não é orientação jurídica: vale revisar o termo com o advogado do clube.'},
CTA],
'pergunta-mensalidade':[
{t:'capa',tag:'Pergunta do dia',h:'Como você controla a <em>mensalidade</em> hoje?',p:'Planilha, caderno ou sistema? Conta nos comentários.'}
],
'20261113-pergunta':[
{t:'capa',tag:'Pergunta do dia',h:'Como os pais ficam sabendo da <em>convocação</em>?',p:'Grupo de WhatsApp, recado no treino ou outro jeito? Conta nos comentários.'}
],
'20261116-atencao':[
{t:'capa',tag:'Painel da coordenação',h:'O que pede <em>atenção</em> hoje, numa tela só',p:'Faltas, atestados, estoque e contas: o painel junta o que a coordenação não pode esquecer.'},
{h:'Problema não avisa <em>quando chega</em>',p:'O atleta some, o atestado vence, a bola acaba, a conta atrasa. Cada coisa mora num caderno, e você descobre tarde.'},
{t:'claro',h:'Só aparece o que <em>tem ocorrência</em>',p:'O painel lista os alertas do dia. Sem nenhum, mostra que está tudo em dia. Nada de tela cheia de zero.'},
{h:'No <em>cuidado com os atletas</em>',list:['Atletas com 3 ou mais faltas seguidas','Atestado médico vencido ou perto de vencer','Matrículas aguardando o aceite da família']},
{t:'claro',h:'No <em>dinheiro e no material</em>',list:['Contas a pagar atrasadas','Produtos com estoque baixo ou zerado','Atletas bloqueados por atraso']},
{h:'Cada alerta é um <em>atalho</em>',p:'Tocou no aviso, abre a lista já filtrada: os atletas faltosos, os atestados vencidos, os produtos sem estoque.'},
{t:'claro',h:'Mais de uma <em>unidade</em>?',p:'Veja a visão geral ou escolha uma unidade para recortar o painel.',n:'O estoque e as contas a pagar seguem consolidados, não por unidade.'},
CTA],
'20261118-campeonato':[
{t:'capa',tag:'Campeonatos',h:'Como foi a <em>campanha</em> da categoria?',p:'Vitórias, gols e artilheiros do campeonato, a partir das súmulas.'},
{h:'Resultado perdido em <em>grupo de WhatsApp</em>',p:'No fim do campeonato ninguém lembra o placar da terceira rodada nem quem foi o artilheiro.'},
{t:'claro',h:'Placar e súmula, <em>jogo a jogo</em>',p:'Depois da partida, lance o placar e, na convocação, os gols e os cartões de cada atleta.',n:'A soma dos gols dos atletas não pode passar do placar.'},
{h:'A campanha de cada <em>categoria</em>',list:['Jogos, vitórias, empates e derrotas','Gols pró, gols contra e saldo','Pontos: vitória vale 3, empate vale 1']},
{t:'claro',h:'Artilharia <em>sem planilha</em>',p:'Os gols lançados nas súmulas somam sozinhos numa lista de artilheiros do campeonato.'},
{h:'Disciplina <em>à vista</em>',p:'A página do campeonato mostra quem está suspenso e quem está pendurado, pelo limite de amarelos que você definiu.'},
{t:'claro',h:'O que ele <em>ainda não faz</em>',p:'O sistema registra o lado do seu clube. Não monta a tabela de classificação com os outros times.'},
CTA],
'20261120-estoque':[
{t:'capa',tag:'Estoque',h:'Quantas bolas <em>sobraram</em> no armário?',p:'Entradas, saídas e saldo sempre certo, com aviso quando o estoque baixa.',img:'estoque-produtos.png'}
],
'20261123-contas':[
{t:'capa',tag:'Financeiro do clube',h:'O clube <em>recebe</em>, mas e o que ele <em>paga</em>?',p:'Contas a pagar, a receber e o balanço do mês no mesmo sistema.'},
{h:'A mensalidade entra. <em>E a conta de luz?</em>',p:'Aluguel da quadra, árbitro, uniforme, fornecedor. Quando as contas ficam no caderno, o vencimento passa e ninguém viu.'},
{t:'claro',h:'Contas a pagar <em>por fornecedor</em>',p:'Cadastre o fornecedor, lance a conta com valor e vencimento e marque como paga quando quitar. A lista separa pendentes, atrasadas e pagas.'},
{h:'Receita que <em>não é mensalidade</em>',p:'Patrocínio, aluguel de quadra, inscrição em torneio. Contas a receber guardam o que entra fora da mensalidade dos atletas.'},
{t:'claro',h:'Balanço do <em>mês</em>',list:['Receitas: mensalidades pagas e contas recebidas','Despesas: contas pagas','Saldo: a diferença, pela data do pagamento']},
{h:'O que vence nos <em>próximos 7 dias</em>',p:'O painel mostra as contas a pagar da semana e avisa quando há conta atrasada. Cada aviso abre a lista já filtrada.'},
{t:'claro',h:'Nada <em>some</em> sem rastro',p:'Conta lançada errada não se apaga: ela é cancelada, e cada alteração fica no histórico com quem fez e quando.',n:'O balanço aparece para quem é do financeiro do clube.'},
CTA],
'20261125-matricula':[
{t:'capa',tag:'Matrícula do atleta',h:'Matrícula <em>completa</em>, sem pasta de papel',p:'Atleta, responsáveis, ficha de saúde e aceite da família no mesmo cadastro.',img:'matricula-lista.png'},
{h:'Ficha de papel <em>some</em>. E o contato da mãe?',p:'Dados espalhados em cadernos, planilhas e conversas. Na hora de achar o contato, ninguém sabe onde está.'},
{t:'claro',h:'Tudo do atleta <em>num lugar só</em>',list:['Foto, data de nascimento e categoria','Posição em campo, se você quiser registrar','Um ou mais responsáveis, com o financeiro indicado'],img:'matricula-dados.png'},
{h:'O responsável <em>recebe o convite</em>',p:'Ao salvar a matrícula, a família recebe um e-mail para confirmar o endereço e criar a própria senha do Portal da Família.',img:'matricula-responsaveis.png'},
{t:'claro',h:'A matrícula vale após o <em>aceite</em>',p:'No primeiro acesso, o responsável lê e aceita o termo de matrícula. Até lá, o atleta aparece com o selo "Aguardando aceite", e a lista tem filtro para isso.',img:'matricula-aguardando.png'},
{h:'Bolsa e desconto com <em>motivo anotado</em>',p:'O desconto fica no atleta, em percentual, junto do motivo. A mensalidade do mês já sai com ele aplicado.',img:'matricula-dados.png',foco:330},
{t:'claro',h:'Atleta saiu? <em>Desative</em>, não apague',p:'O cadastro fica guardado e pode ser reativado. Cada alteração entra no histórico, com quem mexeu e o que mudou.',img:'matricula-historico.png'},
CTA],
'20261211-pergunta':[
{t:'capa',tag:'Pergunta do dia',h:'Qual é a maior <em>dor</em> da sua escolinha hoje?',p:'Mensalidade, chamada, comunicação com os pais ou controle do material? Conta nos comentários.',imgs:['chamada-celular.png','estoque-produtos.png']}
],
'20261130-perfis':[
{t:'capa',tag:'Equipe e acessos',h:'Cada um da equipe vê <em>o que precisa</em>',p:'Coordenação, treinador, financeiro e secretaria com acessos diferentes.'},
{h:'Uma senha <em>para todo mundo</em>?',p:'Quando a equipe divide o mesmo login, ninguém sabe quem mudou a mensalidade ou mexeu na chamada.'},
{t:'claro',h:'Cada pessoa com o <em>próprio acesso</em>',p:'O administrador convida a equipe por e-mail. Cada um cria a própria senha, e ninguém precisa saber a senha do outro.',img:'usuarios.png'},
{h:'Treinador: <em>as turmas dele</em>',p:'Faz a chamada, agenda jogos e monta a convocação das categorias em que está vinculado. O resto, ele só consulta.',img:'chamada-celular.png'},
{t:'claro',h:'Secretaria: <em>o balcão</em>',list:['Cadastra atletas e responsáveis','Marca a mensalidade como paga','Cuida do estoque'],n:'Desconto e cancelamento de cobrança ficam com o financeiro.',img:'secretaria-menu.png'},
{h:'Financeiro e <em>coordenação</em>',p:'O financeiro cuida de mensalidades, contas e fornecedores. A coordenação toca o dia a dia inteiro, inclusive a equipe.'},
{t:'claro',h:'Quem fez, <em>fica registrado</em>',p:'Cada alteração entra no histórico com o nome de quem mexeu e o que mudou. Saiu alguém da equipe? Desative a conta.',img:'matricula-historico.png'},
CTA],
'20261202-contato':[
{t:'capa',tag:'Portal da Família',h:'O pai quer falar com o clube. <em>Onde está o contato?</em>',p:'Endereço, telefone, WhatsApp e e-mail de cada unidade, dentro do portal.'},
{h:'"Qual é o <em>número</em> da secretaria?"',p:'O contato fica num grupo, num papel na geladeira ou com o treinador. E a mensagem chega no celular errado.'},
{t:'claro',h:'Você cadastra <em>uma vez</em>',p:'Em cada unidade do clube, preencha endereço, telefone, WhatsApp e e-mail. Todos são opcionais.',img:'unidade-contatos.png'},
{h:'Fale com o clube, <em>no portal</em>',p:'O responsável encontra os contatos das unidades numa tela só, no mesmo acesso em que vê jogos, frequência e mensalidades.',img:'portal-contato.png'},
{t:'claro',h:'WhatsApp <em>a um toque</em>',p:'O número vira um botão que abre a conversa com o clube, já com uma mensagem dizendo quem é o responsável e de qual atleta.'},
{h:'E-mail <em>sem procurar endereço</em>',p:'O pai escolhe o assunto, escreve e envia pelo portal. A mensagem chega no e-mail da unidade com o nome do atleta e a categoria.',n:'O responsável recebe uma cópia do que enviou.',img:'portal-email.png'},
{t:'claro',h:'Menos mensagem <em>perdida</em>',p:'A família fala com o canal certo do clube, e quem atende já sabe de quem é a mensagem.'},
CTA],
'20261204-primeiros-passos':[
{t:'capa',tag:'Dica rápida',h:'Primeiro dia de teste: <em>por onde começar</em>',list:['Nome, logo e contatos do clube','Convide a equipe e crie as categorias','Cadastre os atletas e faça a chamada'],passo:true,img:'configuracao-geral.png'}
],
'20261207-divulgar':[
{t:'capa',tag:'Convocação',h:'A convocação saiu. <em>Os pais já sabem?</em>',p:'Um clique e cada família recebe por e-mail a situação do próprio filho.',img:'portal-jogos.png'},
{h:'Lista no grupo, <em>nome de todo mundo</em>',p:'A foto da convocação vai para o grupo de WhatsApp: todos veem a lista inteira, e quem não está no grupo fica sem saber.'},
{t:'claro',h:'Monte a convocação <em>no sistema</em>',list:['Abra o jogo agendado','Marque os atletas convocados','Salve: o portal da família já mostra'],passo:true,img:'convocacao-lista.png'},
{h:'Um botão: <em>Divulgar convocação</em>',p:'O e-mail vai para os responsáveis dos atletas da categoria e de quem foi chamado de outra categoria.',n:'Você escolhe a hora de avisar. Nada sai sozinho a cada mudança.',img:'convocacao-divulgar.png',foco:480},
{t:'claro',h:'Cada família vê <em>só o próprio filho</em>',p:'O e-mail diz se o filho foi convocado ou não. Nunca traz o nome dos outros atletas.',n:'Responsável com dois filhos na lista recebe uma mensagem só.'},
{h:'Mudou a lista? <em>O sistema lembra</em>',p:'A tela mostra quando a convocação foi divulgada e avisa se a lista mudou depois, para você divulgar de novo.',img:'convocacao-alterada.png',foco:480},
CTA],
'20261209-seguranca':[
{t:'capa',tag:'Segurança da conta',h:'Senha <em>e mais uma etapa</em> para entrar',p:'Verificação em duas etapas para a equipe do clube, para quem quiser ligar.',img:'login-codigo.png',foco:165},
{h:'Senha repetida é <em>porta aberta</em>',p:'A mesma senha no e-mail, no banco e no sistema do clube. Se ela vazar num site qualquer, abre todos.'},
{t:'claro',h:'Duas etapas, <em>você escolhe como</em>',list:['Código num app autenticador do celular','Ou código enviado para o seu e-mail'],n:'Liga em Minha conta. Não é obrigatório.',img:'minha-conta.png'},
{h:'Perdeu o celular? <em>Tem saída</em>',p:'Ao ligar, você recebe códigos de recuperação de uso único. E a coordenação pode desligar as duas etapas da sua conta.'},
{t:'claro',h:'Aparelho de confiança <em>por 30 dias</em>',p:'No seu celular, marque "lembrar este aparelho" e o código não é pedido de novo por 30 dias.',n:'Trocou a senha? Os aparelhos lembrados são esquecidos.',img:'login-codigo.png',foco:400},
{h:'Login esquecido aberto? <em>Encerre as sessões</em>',p:'A coordenação derruba os logins abertos de uma conta sem mexer na senha. Conta desativada sai na hora.',img:'usuarios.png'},
CTA
],
'20261214-temporada':[
{t:'capa',tag:'Virada de temporada',h:'Feche 2026 e deixe <em>2027 pronto</em>',p:'Um checklist de dezembro para a escolinha, sem planilha.',img:'matricula-lista.png'},
{h:'Janeiro chega e <em>tudo aparece junto</em>',p:'Atleta que saiu ainda na lista, valor antigo na categoria, atestado vencendo nas férias. Na volta, vira uma fila de pendências.'},
{t:'claro',h:'1. Quem saiu? <em>Desative</em>',p:'O atleta sai da lista de ativos e da geração de mensalidades. O cadastro e o histórico ficam guardados.',img:'matricula-historico.png'},
{h:'2. Categorias e <em>valores de 2027</em>',p:'Crie as categorias novas e atualize o valor da mensalidade em cada uma. Categoria sem valor fica fora da geração do mês.',n:'Atleta que sobe de categoria? Troque na matrícula dele.',img:'turma-valor.png',foco:470},
{t:'claro',h:'3. Atestados que <em>vencem nas férias</em>',p:'Na lista de atletas, filtre os atestados vencidos ou que vencem em 30 dias e avise as famílias antes da volta.',img:'matricula-atestado.png',foco:120},
{h:'4. Matrículas <em>sem aceite</em>',p:'O filtro "Aguardando aceite" mostra quem ainda não confirmou. Dá para reenviar o e-mail ao responsável.',img:'matricula-aguardando.png'},
{t:'claro',h:'5. Janeiro <em>com prévia</em>',p:'Escolha o mês, confira quem recebe cobrança, quem é isento e quem já tem, e gere tudo de uma vez.',n:'Gerar de novo não duplica a mensalidade de ninguém.',img:'mensalidades-previa.png',foco:380},
CTA],
'20261216-identidade':[
{t:'capa',tag:'Identidade do clube',h:'O sistema com <em>a cara do seu clube</em>',p:'Nome, logo e cor do clube para a equipe e para as famílias.',img:'menu-logo.png'},
{h:'Sistema genérico, <em>clube sem rosto</em>',p:'O pai entra no portal e não reconhece o clube. A equipe trabalha numa tela que podia ser de qualquer lugar.'},
{t:'claro',h:'O nome do clube <em>em todo lugar</em>',p:'No topo do menu, nos e-mails e no termo de matrícula que a família aceita.',img:'config-geral-vermelho.png',foco:120},
{h:'Sua <em>logo</em> no menu',p:'Ao lado do nome do clube, para a equipe e no Portal da Família. PNG, JPEG ou WEBP, até 2 MB.',img:'config-logo.png',foco:380},
{t:'claro',h:'A <em>cor</em> do clube nos botões e no menu',p:'Escolha uma das cores sugeridas ou digite a do clube. A prévia aparece antes de salvar.',n:'Cor clara demais é recusada: o texto branco precisa continuar legível.',img:'config-cor.png',foco:470},
{h:'Fuso certo, <em>dia certo</em>',p:'O fuso define quando o dia vira: o "hoje" da chamada e quando a mensalidade passa a contar como atrasada.',img:'config-geral-vermelho.png',foco:330},
{t:'claro',h:'Mudou? <em>Fica no histórico</em>',p:'Nome, logo e fuso ficam com o administrador do clube; a cor, também com a coordenação. Cada mudança é registrada com quem fez.',img:'config-historico.png'},
CTA],
'20261218-ajuda':[
{t:'capa',tag:'Dica rápida',h:'Dúvida no sistema? <em>O guia está lá dentro</em>',list:['Menu Ajuda, Guias de uso','Busque pela tarefa: Pix, chamada, jogos…','Não achou? Fale conosco pelo próprio sistema'],passo:true,img:'ajuda-guias.png',foco:120}
],
'20261221-recibo':[
{t:'capa',tag:'Recibo',h:'Pagou a mensalidade? <em>O recibo sai na hora</em>',p:'Em PDF, com a logo do clube, para a secretaria e para a família.',doc:'recibo-pdf.png'},
{h:'Recibo no <em>bloco de papel</em>',p:'"Me manda um comprovante?" Lá vai a secretaria preencher à mão, assinar, fotografar e mandar pelo WhatsApp.'},
{t:'claro',h:'Marcou como paga, <em>o recibo existe</em>',p:'Toda mensalidade paga ganha um recibo em PDF. Na lista de mensalidades, é um toque no ícone do recibo.',n:'O financeiro e a secretaria emitem o recibo de qualquer atleta.',img:'recibo-mensalidades.png'},
{h:'O que vai <em>no recibo</em>',list:['Logo e nome do clube','Valor pago, também por extenso','Responsável, atleta e categoria','Referência e data do pagamento'],doc:'recibo-pdf.png'},
{t:'claro',h:'A família baixa <em>sozinha</em>',p:'No Portal da Família, cada mensalidade paga tem o botão "Baixar recibo". Sem pedir para a secretaria.',n:'Cada responsável vê só os recibos dos próprios filhos.',img:'recibo-portal.png',foco:150},
{h:'No celular, <em>já compartilha</em>',p:'O recibo abre o menu de compartilhar do celular: WhatsApp, e-mail ou Drive. No computador, é só baixar.',img:'recibo-compartilhar.png',foco:700},
CTA],
'20261223-cobrar':[
{t:'capa',tag:'Mensalidade atrasada',h:'Cobrar no WhatsApp com a <em>mensagem pronta</em>',p:'Um botão abre a conversa com o texto da cobrança e o Pix. Você confere e envia.',doc:'cobrar-mensagem.png'},
{h:'Cobrar é a <em>parte chata</em>',p:'Achar o número do responsável, calcular o atraso, copiar o Pix, escolher as palavras. Uma família por vez.'},
{t:'claro',h:'Um botão na <em>cobrança atrasada</em>',p:'Em Mensalidades, toda cobrança vencida e em aberto tem o botão "Cobrar no WhatsApp".',n:'Para o financeiro e a secretaria do clube.',img:'cobrar-lista.png',foco:560},
{h:'A mensagem <em>já vem escrita</em>',list:['Nome do responsável e do clube','Mensalidade, vencimento e dias de atraso','Valor atualizado, com multa e juros se houver','Pix copia e cola, se o clube recebe por Pix'],doc:'cobrar-mensagem.png'},
{t:'claro',h:'Para o <em>responsável financeiro</em>',p:'O sistema procura primeiro o responsável financeiro do atleta com celular cadastrado. Sem nenhum celular, avisa para completar a matrícula.'},
{h:'Quem envia <em>é você</em>',p:'O WhatsApp abre com o texto pronto: você confere, ajusta se quiser e envia. Nada sai sozinho.',n:'Cada cobrança aberta no WhatsApp fica no histórico da mensalidade.',img:'cobrar-historico.png',foco:300},
CTA],
'20261225-natal':[
{t:'capa',tag:'Boas festas',h:'Feliz Natal a quem faz a <em>base</em> acontecer',p:'Treinadores, coordenação, secretaria e famílias que estão com a escolinha o ano inteiro. Boas festas e até 2027!'}
]};
