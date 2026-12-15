import { Injectable, signal } from '@angular/core';

/** Arquivo esperando a pessoa escolher entre compartilhar e baixar (painel "Recibo pronto"). */
export interface ArquivoPendente {
  arquivo: File;
  titulo: string;
  texto: string;
}

/**
 * Entrega um arquivo gerado pelo sistema (ex.: o recibo em PDF) do jeito mais útil para o aparelho (desde 2026-12-15):
 * - celular que compartilha arquivos: abre direto o menu de compartilhar do sistema (WhatsApp, e-mail, Drive, salvar em arquivos…);
 *   se o navegador recusar por falta de um toque recente (comum no Safari do iPhone, já que o PDF vem do servidor antes),
 *   mostra o painel e o toque em "Compartilhar" abre o menu;
 * - computador: mostra o painel com "Baixar" e "Compartilhar" (o menu de compartilhar do Windows não tem "salvar");
 * - navegador sem compartilhamento de arquivos: baixa direto.
 */
@Injectable({ providedIn: 'root' })
export class CompartilharArquivoService {
  readonly pendente = signal<ArquivoPendente | null>(null);

  async entregar(arquivo: File, titulo: string, texto: string): Promise<void> {
    if (!this.podeCompartilhar(arquivo)) {
      baixarArquivo(arquivo);
      return;
    }
    if (!ehCelular()) {
      this.pendente.set({ arquivo, titulo, texto });
      return;
    }
    try {
      await navigator.share({ files: [arquivo], title: titulo, text: texto });
    } catch (erro) {
      if (nomeDoErro(erro) === 'AbortError') return; // a pessoa fechou o menu sem escolher
      this.pendente.set({ arquivo, titulo, texto }); // NotAllowedError (sem toque recente) ou outro: oferece o botão
    }
  }

  async compartilharPendente(): Promise<void> {
    const pendente = this.pendente();
    if (!pendente) return;
    this.pendente.set(null);
    try {
      await navigator.share({ files: [pendente.arquivo], title: pendente.titulo, text: pendente.texto });
    } catch (erro) {
      if (nomeDoErro(erro) !== 'AbortError') baixarArquivo(pendente.arquivo);
    }
  }

  baixarPendente(): void {
    const pendente = this.pendente();
    if (pendente) baixarArquivo(pendente.arquivo);
    this.pendente.set(null);
  }

  fechar(): void {
    this.pendente.set(null);
  }

  podeCompartilhar(arquivo: File): boolean {
    return typeof navigator !== 'undefined'
      && typeof navigator.share === 'function'
      && typeof navigator.canShare === 'function'
      && navigator.canShare({ files: [arquivo] });
  }
}

/** Salva o arquivo no aparelho (download comum). */
export function baixarArquivo(arquivo: File): void {
  const url = URL.createObjectURL(arquivo);
  const link = document.createElement('a');
  link.href = url;
  link.download = arquivo.name;
  document.body.appendChild(link);
  link.click();
  link.remove();
  setTimeout(() => URL.revokeObjectURL(url), 1000);
}

/** Tela de toque (celular/tablet): é onde o menu de compartilhar do sistema é o caminho natural. */
function ehCelular(): boolean {
  return typeof matchMedia === 'function' && matchMedia('(pointer: coarse)').matches;
}

function nomeDoErro(erro: unknown): string | undefined {
  return typeof erro === 'object' && erro !== null && 'name' in erro ? String((erro as { name: unknown }).name) : undefined;
}
