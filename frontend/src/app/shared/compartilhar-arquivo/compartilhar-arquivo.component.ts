import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';

import { CompartilharArquivoService } from '../../services/compartilhar-arquivo.service';

/** Painel "Recibo pronto" (global, no app.component): aparece quando um arquivo espera a pessoa escolher entre compartilhar e
 * baixar. O toque em "Compartilhar" é o que permite ao navegador abrir o menu de compartilhar do sistema. */
@Component({
  selector: 'app-compartilhar-arquivo',
  templateUrl: './compartilhar-arquivo.component.html',
  styleUrl: './compartilhar-arquivo.component.scss',
  changeDetection: ChangeDetectionStrategy.Eager
})
export class CompartilharArquivoComponent {
  protected readonly servico = inject(CompartilharArquivoService);
  protected readonly podeCompartilhar = computed(() => {
    const pendente = this.servico.pendente();
    return pendente !== null && this.servico.podeCompartilhar(pendente.arquivo);
  });
}
