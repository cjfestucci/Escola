export type SituacaoAssinatura = 'AguardandoPagamento' | 'EmTeste' | 'Ativa' | 'EmAtraso' | 'Suspensa' | 'Cancelada';

export interface FaixaPlano {
  atletasAte: number;
  preco: number;
}

export interface PlanoAssinatura {
  /** Faixas de preço em ordem crescente: cada uma vale até `atletasAte` atletas. */
  faixas: FaixaPlano[];
  /** Valor de cada atleta acima da última faixa (soma-se ao preço dela). */
  precoPorAtletaAcima: number;
  diasTeste: number;
  versaoTermos: string;
  /** Chave pública do captcha (Cloudflare Turnstile) do cadastro; nula = cadastro sem captcha. */
  chaveCaptcha?: string | null;
}

export interface CadastroAssinaturaRequest {
  nomeClube: string;
  cpfCnpj: string;
  cidade: string;
  atletas: number;
  nomeAdmin: string;
  email: string;
  celular: string;
  aceiteTermos: boolean;
  cupom?: string | null;
  tokenCaptcha?: string | null;
}

export interface CupomPublico {
  codigo: string;
  percentualDesconto: number;
  /** Nulo = em todas as mensalidades. */
  meses: number | null;
  descricao: string;
  /** Meses grátis: o teste dura esses meses e a 1ª fatura vence no fim deles. */
  mesesGratis?: number | null;
}

export interface CadastroAssinaturaResposta {
  situacao: SituacaoAssinatura;
  testeAte: string | null;
  valorMensal: number;
  /** Só sem teste grátis: a página de pagamento da 1ª fatura. */
  linkPagamento: string | null;
  emailEnviado: boolean;
}

export interface FaturaAssinatura {
  vencimento: string;
  valor: number;
  paga: boolean;
  pagaEm: string | null;
  linkPagamento: string | null;
}

export interface MinhaAssinatura {
  situacao: SituacaoAssinatura;
  rotulo: string;
  bloqueada: boolean;
  testeAte: string | null;
  diasRestantesTeste: number | null;
  valorMensal: number;
  atletasInformados: number;
  /** Atletas ativos na última atualização do valor (depois da 1ª fatura paga). Nulo = vale o número informado no cadastro. */
  atletasCobrados: number | null;
  vencimentoEmAberto: string | null;
  linkPagamento: string | null;
  diasToleranciaAtraso: number;
  faturasDisponiveis: boolean;
  faturas: FaturaAssinatura[];
  /** Cancelamento pedido: o acesso vale até este dia. */
  acessoAte: string | null;
  canceladaEm: string | null;
  /** Cancelada ou teste nunca pago: a partir deste dia os dados do clube podem ser apagados. */
  dataExclusao: string | null;
  cupomCodigo: string | null;
  cupomDescricao: string | null;
}

/** A primeira faixa que comporta os atletas; nula quando passam da última (aí vale o preço dela + um valor por atleta). */
export function faixaDoPlano(plano: PlanoAssinatura, atletas: number): FaixaPlano | null {
  return plano.faixas.find((f) => atletas <= f.atletasAte) ?? null;
}

/** Faixa final sem limite de atletas (`*` na configuração da API, que chega como o maior inteiro de 32 bits). */
export const ATLETAS_SEM_LIMITE = 2147483647;

/** "Plano até 50 atletas" ou, na faixa sem limite, "Plano acima de 150 atletas". */
export function rotuloFaixa(plano: PlanoAssinatura, faixa: FaixaPlano): string {
  if (faixa.atletasAte < ATLETAS_SEM_LIMITE) return `Plano até ${faixa.atletasAte} atletas`;
  const anterior = plano.faixas[plano.faixas.indexOf(faixa) - 1];
  return anterior ? `Plano acima de ${anterior.atletasAte} atletas` : 'Plano sem limite de atletas';
}

/** Atletas acima da última faixa, cobrados à parte. */
export function atletasAcimaDaUltimaFaixa(plano: PlanoAssinatura, atletas: number): number {
  const ultima = plano.faixas[plano.faixas.length - 1];
  return ultima ? Math.max(0, atletas - ultima.atletasAte) : 0;
}

/** Mesma conta da API (`OpcoesAssinatura.CalcularValor`): valor da primeira faixa que comporta os atletas; acima da última, o preço dela
 * + um valor por atleta extra. */
export function valorDoPlano(plano: PlanoAssinatura, atletas: number): number {
  const faixa = faixaDoPlano(plano, atletas);
  if (faixa) return Math.round(faixa.preco * 100) / 100;
  const ultima = plano.faixas[plano.faixas.length - 1];
  return Math.round((ultima.preco + plano.precoPorAtletaAcima * atletasAcimaDaUltimaFaixa(plano, atletas)) * 100) / 100;
}

export function formatarReais(valor: number): string {
  return valor.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
}

/** Só dígitos, com dígito verificador (mesma regra do backend). */
export function cpfValido(cpf: string): boolean {
  if (!/^\d{11}$/.test(cpf) || /^(\d)\1{10}$/.test(cpf)) return false;
  const digito = (n: number) => {
    let soma = 0;
    for (let i = 0; i < n; i++) soma += Number(cpf[i]) * (n + 1 - i);
    const resto = (soma * 10) % 11;
    return resto === 10 ? 0 : resto;
  };
  return digito(9) === Number(cpf[9]) && digito(10) === Number(cpf[10]);
}

/** CNPJ numérico ou alfanumérico (letras nas 12 primeiras posições, dígitos verificadores numéricos), sem pontuação e em maiúsculas
 * (`soDocumento`). Cada caractere vale "código ASCII − 48" ('0'–'9' = 0–9, 'A' = 17…), a mesma regra do backend (`DocumentoBr`). */
export function cnpjValido(cnpj: string): boolean {
  if (!/^[0-9A-Z]{12}\d{2}$/.test(cnpj) || /^(.)\1{13}$/.test(cnpj)) return false;
  const valor = (c: string) => c.charCodeAt(0) - 48;
  const digito = (n: number) => {
    const pesos = n === 12 ? [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2] : [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
    const soma = pesos.reduce((total, peso, i) => total + valor(cnpj[i]) * peso, 0);
    const resto = soma % 11;
    return resto < 2 ? 0 : 11 - resto;
  };
  return digito(12) === Number(cnpj[12]) && digito(13) === Number(cnpj[13]);
}
