import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';

import { environment } from '../../environments/environment';
import {
  Cobranca,
  ConfiguracaoFinanceira,
  CriarCobranca,
  EditarCobranca,
  EditarConfiguracaoFinanceira,
  FormasPagamento,
  GeracaoMensalidades,
  PixAutomaticoStatus,
  PixCobranca,
  PendenciaPix,
  PreviaMensalidades,
} from '../models/cobranca.model';

@Injectable({ providedIn: 'root' })
export class FinanceiroService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.apiUrl;

  listar(filtros: { turmaId?: string; paga?: boolean } = {}): Observable<Cobranca[]> {
    const params: Record<string, string> = {};
    if (filtros.turmaId) params['turmaId'] = filtros.turmaId;
    if (filtros.paga !== undefined) params['paga'] = String(filtros.paga);
    return this.http.get<Cobranca[]>(`${this.baseUrl}/financeiro/cobrancas`, { params });
  }

  /** Pix recebidos que não deram baixa sozinhos e ninguém conferiu ainda. */
  listarPendenciasPix(): Observable<PendenciaPix[]> {
    return this.http.get<PendenciaPix[]>(`${this.baseUrl}/financeiro/pix-pendencias`);
  }

  conferirPendenciaPix(id: string): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/financeiro/pix-pendencias/${id}/conferir`, null);
  }

  listarDoAluno(alunoId: string): Observable<Cobranca[]> {
    return this.http.get<Cobranca[]>(`${this.baseUrl}/alunos/${alunoId}/cobrancas`);
  }

  criar(payload: CriarCobranca): Observable<Cobranca> {
    return this.http.post<Cobranca>(`${this.baseUrl}/financeiro/cobrancas`, payload);
  }

  editar(id: string, payload: EditarCobranca): Observable<Cobranca> {
    return this.http.put<Cobranca>(`${this.baseUrl}/financeiro/cobrancas/${id}`, payload);
  }

  marcarPaga(id: string): Observable<Cobranca> {
    return this.http.post<Cobranca>(`${this.baseUrl}/financeiro/cobrancas/${id}/marcar-paga`, {});
  }

  desmarcarPaga(id: string): Observable<Cobranca> {
    return this.http.post<Cobranca>(`${this.baseUrl}/financeiro/cobrancas/${id}/desmarcar-paga`, {});
  }

  cancelar(id: string): Observable<Cobranca> {
    return this.http.post<Cobranca>(`${this.baseUrl}/financeiro/cobrancas/${id}/cancelar`, {});
  }

  reabrir(id: string): Observable<Cobranca> {
    return this.http.post<Cobranca>(`${this.baseUrl}/financeiro/cobrancas/${id}/reabrir`, {});
  }

  obterPix(id: string): Observable<PixCobranca> {
    return this.http.get<PixCobranca>(`${this.baseUrl}/financeiro/cobrancas/${id}/pix`);
  }

  /** Recibo em PDF de uma mensalidade paga (com a logo do clube), já como arquivo com nome — quem chama decide entre
   * compartilhar e baixar (CompartilharArquivoService). */
  obterRecibo(cobranca: Cobranca): Observable<File> {
    return this.http.get(`${this.baseUrl}/financeiro/cobrancas/${cobranca.id}/recibo`, { responseType: 'blob' }).pipe(
      map((pdf) => new File([pdf], `recibo-${nomeDeArquivo(cobranca.alunoNome)}-${nomeDeArquivo(cobranca.descricao)}.pdf`, { type: 'application/pdf' }))
    );
  }

  /** Link do WhatsApp com a mensagem de cobrança pronta (o servidor escolhe o responsável com celular e registra no histórico). */
  cobrarWhatsApp(id: string): Observable<{ link: string; responsavel: string }> {
    return this.http.post<{ link: string; responsavel: string }>(`${this.baseUrl}/financeiro/cobrancas/${id}/cobrar-whatsapp`, {});
  }

  enviarEmail(id: string): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/financeiro/cobrancas/${id}/enviar-email`, {});
  }

  previaMensalidades(ano: number, mes: number, turmaId?: string): Observable<PreviaMensalidades> {
    return this.http.post<PreviaMensalidades>(`${this.baseUrl}/financeiro/mensalidades/previa`, { ano, mes, turmaId: turmaId || null });
  }

  gerarMensalidades(ano: number, mes: number, turmaId?: string): Observable<GeracaoMensalidades> {
    return this.http.post<GeracaoMensalidades>(`${this.baseUrl}/financeiro/mensalidades/gerar`, { ano, mes, turmaId: turmaId || null });
  }

  statusPixAutomatico(): Observable<PixAutomaticoStatus> {
    return this.http.get<PixAutomaticoStatus>(`${this.baseUrl}/pix/status`);
  }

  testarConexaoPix(): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/pix/testar-conexao`, {});
  }

  registrarWebhookPix(): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/pix/webhook/registrar`, {});
  }

  /** Formas de pagamento ativas (sem dado sensível): usado pelo portal e pela tela de mensalidades. */
  formasPagamento(): Observable<FormasPagamento> {
    return this.http.get<FormasPagamento>(`${this.baseUrl}/financeiro/formas-pagamento`);
  }

  obterConfiguracao(): Observable<ConfiguracaoFinanceira> {
    return this.http.get<ConfiguracaoFinanceira>(`${this.baseUrl}/financeiro/configuracao`);
  }

  editarConfiguracao(payload: EditarConfiguracaoFinanceira): Observable<ConfiguracaoFinanceira> {
    return this.http.put<ConfiguracaoFinanceira>(`${this.baseUrl}/financeiro/configuracao`, payload);
  }
}

/** "Mensalidade - Dezembro/2026" → "mensalidade-dezembro-2026" (sem acento, pra nome de arquivo). */
function nomeDeArquivo(texto: string): string {
  return texto.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLowerCase().split(/[^a-z0-9]+/).filter(Boolean).join('-');
}
