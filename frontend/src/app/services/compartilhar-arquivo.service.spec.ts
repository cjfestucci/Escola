import { vi } from 'vitest';

import { CompartilharArquivoService } from './compartilhar-arquivo.service';

describe('CompartilharArquivoService (recibo: compartilhar ou baixar)', () => {
  const arquivo = new File(['%PDF-1.4'], 'recibo-ana-mensalidade-janeiro-2027.pdf', { type: 'application/pdf' });
  let baixou: string[];

  function aparelho(opcoes: { compartilhaArquivos: boolean; celular: boolean; share?: () => Promise<void> }) {
    const share = vi.fn(opcoes.share ?? (() => Promise.resolve()));
    Object.defineProperty(navigator, 'share', { value: opcoes.compartilhaArquivos ? share : undefined, configurable: true });
    Object.defineProperty(navigator, 'canShare', { value: opcoes.compartilhaArquivos ? () => true : undefined, configurable: true });
    vi.stubGlobal('matchMedia', () => ({ matches: opcoes.celular }));
    return share;
  }

  beforeEach(() => {
    baixou = [];
    vi.stubGlobal('URL', { ...URL, createObjectURL: () => 'blob:recibo', revokeObjectURL: () => undefined });
    vi.spyOn(HTMLAnchorElement.prototype, 'click').mockImplementation(function (this: HTMLAnchorElement) {
      baixou.push(this.download);
    });
  });

  afterEach(() => {
    vi.unstubAllGlobals();
    vi.restoreAllMocks();
  });

  it('celular que compartilha arquivos: abre direto o menu de compartilhar, sem painel', async () => {
    const share = aparelho({ compartilhaArquivos: true, celular: true });
    const servico = new CompartilharArquivoService();
    await servico.entregar(arquivo, 'Recibo', 'Recibo da mensalidade');
    expect(share).toHaveBeenCalledWith({ files: [arquivo], title: 'Recibo', text: 'Recibo da mensalidade' });
    expect(servico.pendente()).toBeNull();
    expect(baixou).toEqual([]);
  });

  it('navegador recusa por falta de toque recente: mostra o painel e o toque em Compartilhar abre o menu', async () => {
    let tentativas = 0;
    const share = aparelho({
      compartilhaArquivos: true,
      celular: true,
      share: () => (++tentativas === 1 ? Promise.reject(new DOMException('sem gesto', 'NotAllowedError')) : Promise.resolve())
    });
    const servico = new CompartilharArquivoService();
    await servico.entregar(arquivo, 'Recibo', 'texto');
    expect(servico.pendente()?.arquivo).toBe(arquivo);

    await servico.compartilharPendente();
    expect(share).toHaveBeenCalledTimes(2);
    expect(servico.pendente()).toBeNull();
  });

  it('pessoa fecha o menu sem escolher: não mostra painel nem baixa', async () => {
    aparelho({ compartilhaArquivos: true, celular: true, share: () => Promise.reject(new DOMException('fechou', 'AbortError')) });
    const servico = new CompartilharArquivoService();
    await servico.entregar(arquivo, 'Recibo', 'texto');
    expect(servico.pendente()).toBeNull();
    expect(baixou).toEqual([]);
  });

  it('computador: mostra o painel (Baixar ou Compartilhar) em vez de abrir o menu do sistema', async () => {
    const share = aparelho({ compartilhaArquivos: true, celular: false });
    const servico = new CompartilharArquivoService();
    await servico.entregar(arquivo, 'Recibo', 'texto');
    expect(share).not.toHaveBeenCalled();
    expect(servico.pendente()?.arquivo).toBe(arquivo);

    servico.baixarPendente();
    expect(baixou).toEqual(['recibo-ana-mensalidade-janeiro-2027.pdf']);
    expect(servico.pendente()).toBeNull();
  });

  it('navegador sem compartilhamento de arquivos: baixa direto', async () => {
    aparelho({ compartilhaArquivos: false, celular: true });
    const servico = new CompartilharArquivoService();
    await servico.entregar(arquivo, 'Recibo', 'texto');
    expect(baixou).toEqual(['recibo-ana-mensalidade-janeiro-2027.pdf']);
    expect(servico.pendente()).toBeNull();
  });
});
