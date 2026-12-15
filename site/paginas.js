// Preenche as páginas do site com os valores de precos.js (um lugar só) e aponta os botões pro app.

// Versão dos Termos de Uso e da Política de Privacidade. Mudou o texto → troque aqui E em
// AssinaturaService.VersaoTermosUso (backend), que grava qual versão cada clube aceitou no cadastro.
const VERSAO_DOCUMENTOS = '2026-12-15.1';
const VIGENCIA_DOCUMENTOS = '15/12/2026';

// Medição de visitas do site (Cloudflare Web Analytics: sem cookies, não identifica o visitante). O token é público.
// Só carrega no domínio de produção, pra não contar visita de teste local. A CSP do site (Caddyfile) libera os dois endereços.
const TOKEN_ANALYTICS = '16388acb43cb4b85a41c62c106e4d8a4';
if (location.hostname === 'gestortatico.com.br' || location.hostname === 'www.gestortatico.com.br') {
  const beacon = document.createElement('script');
  beacon.defer = true;
  beacon.src = 'https://static.cloudflareinsights.com/beacon.min.js';
  beacon.dataset.cfBeacon = JSON.stringify({ token: TOKEN_ANALYTICS });
  document.head.appendChild(beacon);
}

function preencher(seletor, texto) {
  document.querySelectorAll(seletor).forEach((el) => (el.textContent = texto));
}

preencher('.ano', new Date().getFullYear());
preencher('.dias-teste', DIAS_TESTE);
preencher('.dias-tolerancia', DIAS_TOLERANCIA);
preencher('.preco-fixo', formatarReaisCurto(PRECO_MINIMO));
preencher('.preco-atleta', formatarReais(PRECO_POR_ATLETA_ACIMA));
// "R$ 69 até 50 atletas, R$ 99 até 150 e R$ 129 acima de 150 atletas, sem limite" (última faixa sem limite: ate = Infinity)
const semLimite = !Number.isFinite(FAIXAS[FAIXAS.length - 1].ate);
const comLimite = semLimite ? FAIXAS.slice(0, -1) : FAIXAS;
const itensFaixas = comLimite.map((f, i) => formatarReaisCurto(f.preco) + (i === 0 ? ' até ' + f.ate + ' atletas' : ' até ' + f.ate));
const ultimaComLimite = comLimite[comLimite.length - 1];
const textoAcima = semLimite
  ? formatarReaisCurto(FAIXAS[FAIXAS.length - 1].preco) + ' acima de ' + ultimaComLimite.ate + ' atletas, sem limite'
  : 'acima disso, mais ' + formatarReais(PRECO_POR_ATLETA_ACIMA) + ' por atleta';
preencher('.faixas-texto', semLimite ? itensFaixas.join(', ') + ' e ' + textoAcima : itensFaixas.join(', ') + '; ' + textoAcima);
document.querySelectorAll('.tabela-faixas').forEach((tabela) => {
  comLimite.forEach((f, i) => {
    const de = i === 0 ? 1 : comLimite[i - 1].ate + 1;
    const linha = document.createElement('div');
    linha.className = 'linha';
    linha.innerHTML = '<span>' + (i === 0 ? 'Até ' + f.ate + ' atletas' : de + ' a ' + f.ate + ' atletas') + '</span><strong>' + formatarReaisCurto(f.preco) + '</strong>';
    tabela.appendChild(linha);
  });
  const mais = document.createElement('div');
  mais.className = 'linha';
  mais.innerHTML = semLimite
    ? '<span>Acima de ' + ultimaComLimite.ate + ' atletas, sem limite</span><strong>' + formatarReaisCurto(FAIXAS[FAIXAS.length - 1].preco) + '</strong>'
    : '<span>Acima de ' + ultimaComLimite.ate + ' atletas</span><strong>+ ' + formatarReais(PRECO_POR_ATLETA_ACIMA) + ' por atleta</strong>';
  tabela.appendChild(mais);
});
preencher('.versao-termos', VERSAO_DOCUMENTOS);
preencher('.vigencia-termos', VIGENCIA_DOCUMENTOS);
function apontarBotoes() {
  document.querySelectorAll('[data-app]').forEach((a) => (a.href = a.dataset.app === 'assinar' ? urlAssinar() : URL_APP + '/' + a.dataset.app));
}
apontarBotoes();

// Campanha: o site pergunta ao servidor se o cupom ainda vale e quantas vagas restam (o Caddy repassa só esse endereço pro app).
// Sem resposta (servidor fora, site rodando local) a faixa simplesmente não aparece.
const faixaOferta = document.getElementById('faixa-oferta');
if (faixaOferta) {
  fetch('/api/assinaturas/cupom/' + CUPOM_SITE, { cache: 'no-store' })
    .then((resposta) => (resposta.ok ? resposta.json() : null))
    .then((cupom) => {
      if (!cupom || cupom.restantes === 0) return;
      cupomSiteAtivo = true;
      apontarBotoes();
      const quem = cupom.restantes ? 'os próximos ' + cupom.restantes + (cupom.restantes === 1 ? ' assinante' : ' assinantes') : 'novos assinantes';
      const prazo = cupom.meses ? (cupom.meses === 1 ? 'na 1ª mensalidade' : 'nas ' + cupom.meses + ' primeiras mensalidades') : 'em todas as mensalidades';
      document.getElementById('texto-oferta').innerHTML =
        'Condição especial para ' + quem + ': <strong>' + cupom.percentualDesconto + '% de desconto ' + prazo + '</strong>. Já vem aplicado ao começar seu teste grátis.';
      faixaOferta.hidden = false;
      document.dispatchEvent(new Event('cupom-site'));
    })
    .catch(() => {});
}
