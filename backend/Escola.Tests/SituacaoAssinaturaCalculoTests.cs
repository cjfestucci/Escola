using Escola.Domain.Enums;
using Escola.Infrastructure.Assinaturas;

namespace Escola.Tests;

public class SituacaoAssinaturaCalculoTests
{
    private static readonly DateOnly Hoje = new(2026, 10, 20);
    private const int Tolerancia = 7;

    private static FaturaAssinatura Fatura(DateOnly vencimento, bool paga = false) =>
        new($"pay_{vencimento:yyyyMMdd}", vencimento, 219m, paga, paga ? vencimento : null, paga ? null : "https://pagar");

    private static SituacaoAssinatura Calcular(DateOnly? testeAte, DateOnly primeiroVencimento, params FaturaAssinatura[] faturas) =>
        SituacaoAssinaturaCalculo.Calcular(Hoje, testeAte, primeiroVencimento, Tolerancia, acessoAteCancelamento: null, faturas);

    [Fact]
    public void DentroDoTesteEhEmTeste() =>
        Assert.Equal(SituacaoAssinatura.EmTeste, Calcular(Hoje.AddDays(3), Hoje.AddDays(3), Fatura(Hoje.AddDays(3))));

    [Fact]
    public void NoDiaDoVencimentoAindaNaoEhAtraso() =>
        Assert.Equal(SituacaoAssinatura.EmTeste, Calcular(Hoje, Hoje, Fatura(Hoje)));

    [Fact]
    public void TesteAcabouSemPagarFicaEmAtrasoAteATolerancia()
    {
        Assert.Equal(SituacaoAssinatura.EmAtraso, Calcular(Hoje.AddDays(-1), Hoje.AddDays(-1), Fatura(Hoje.AddDays(-1))));
        Assert.Equal(SituacaoAssinatura.EmAtraso, Calcular(Hoje.AddDays(-7), Hoje.AddDays(-7), Fatura(Hoje.AddDays(-7))));
    }

    [Fact]
    public void PassouDaToleranciaSuspende() =>
        Assert.Equal(SituacaoAssinatura.Suspensa, Calcular(Hoje.AddDays(-8), Hoje.AddDays(-8), Fatura(Hoje.AddDays(-8))));

    [Fact]
    public void PagouEhAtiva() =>
        Assert.Equal(SituacaoAssinatura.Ativa, Calcular(Hoje.AddDays(-20), Hoje.AddDays(-20), Fatura(Hoje.AddDays(-20), paga: true), Fatura(Hoje.AddDays(10))));

    [Fact]
    public void ClienteAntigoComMensalidadeVencidaFicaEmAtrasoDepoisSuspende()
    {
        var primeira = Fatura(Hoje.AddDays(-40), paga: true);
        Assert.Equal(SituacaoAssinatura.EmAtraso, Calcular(null, Hoje.AddDays(-40), primeira, Fatura(Hoje.AddDays(-5))));
        Assert.Equal(SituacaoAssinatura.Suspensa, Calcular(null, Hoje.AddDays(-40), primeira, Fatura(Hoje.AddDays(-10))));
    }

    [Fact]
    public void SemTesteENuncaPagouAguardaPagamentoAteSuspender()
    {
        Assert.Equal(SituacaoAssinatura.AguardandoPagamento, Calcular(null, Hoje, Fatura(Hoje)));
        Assert.Equal(SituacaoAssinatura.AguardandoPagamento, Calcular(null, Hoje.AddDays(-3), Fatura(Hoje.AddDays(-3))));
        Assert.Equal(SituacaoAssinatura.Suspensa, Calcular(null, Hoje.AddDays(-8), Fatura(Hoje.AddDays(-8))));
    }

    [Fact]
    public void SemFaturasConhecidasUsaOPrimeiroVencimento()
    {
        Assert.Equal(SituacaoAssinatura.EmTeste, Calcular(Hoje.AddDays(2), Hoje.AddDays(2)));
        Assert.Equal(SituacaoAssinatura.Suspensa, Calcular(Hoje.AddDays(-9), Hoje.AddDays(-9)));
    }

    [Fact]
    public void CanceladaSoTerminaDepoisDoAcesso()
    {
        FaturaAssinatura[] pagas = [Fatura(Hoje.AddDays(-20), paga: true)];
        Assert.Equal(SituacaoAssinatura.Ativa, SituacaoAssinaturaCalculo.Calcular(Hoje, null, Hoje.AddDays(-20), Tolerancia, Hoje, pagas));
        Assert.Equal(SituacaoAssinatura.Cancelada, SituacaoAssinaturaCalculo.Calcular(Hoje, null, Hoje.AddDays(-20), Tolerancia, Hoje.AddDays(-1), pagas));
    }

    [Fact]
    public void QuemCancelaUsaOPeriodoPagoOuOTeste()
    {
        // Paga, com a próxima fatura em 10 dias: usa até lá.
        Assert.Equal(Hoje.AddDays(10), SituacaoAssinaturaCalculo.AcessoAteAoCancelar(Hoje, null, Hoje.AddDays(-20),
            [Fatura(Hoje.AddDays(-20), paga: true), Fatura(Hoje.AddDays(10))]));
        // No teste: até o fim do teste.
        Assert.Equal(Hoje.AddDays(4), SituacaoAssinaturaCalculo.AcessoAteAoCancelar(Hoje, Hoje.AddDays(4), Hoje.AddDays(4), [Fatura(Hoje.AddDays(4))]));
        Assert.Equal(Hoje.AddDays(4), SituacaoAssinaturaCalculo.AcessoAteAoCancelar(Hoje, Hoje.AddDays(4), Hoje.AddDays(4), []));
        // Pagou a 1ª fatura (fim do teste) ainda no teste e o Asaas ainda não gerou a próxima: um mês depois do vencimento pago.
        Assert.Equal(Hoje.AddDays(7).AddMonths(1), SituacaoAssinaturaCalculo.AcessoAteAoCancelar(Hoje, Hoje.AddDays(7), Hoje.AddDays(7),
            [Fatura(Hoje.AddDays(7), paga: true)]));
        // Paga há 20 dias, sem a próxima gerada: até um mês depois daquele vencimento.
        Assert.Equal(Hoje.AddDays(-20).AddMonths(1), SituacaoAssinaturaCalculo.AcessoAteAoCancelar(Hoje, null, Hoje.AddDays(-20),
            [Fatura(Hoje.AddDays(-20), paga: true)]));
        // Com fatura vencida em aberto não há período pago: termina hoje.
        Assert.Equal(Hoje, SituacaoAssinaturaCalculo.AcessoAteAoCancelar(Hoje, null, Hoje.AddDays(-40),
            [Fatura(Hoje.AddDays(-40), paga: true), Fatura(Hoje.AddDays(-5))]));
    }

    [Fact]
    public void ValorSoSegueOsAtivosDepoisDaPrimeiraPagaELongeDoVencimento()
    {
        var paga = Fatura(Hoje.AddDays(-30), paga: true);
        Assert.False(SituacaoAssinaturaCalculo.PodeAtualizarValor(Hoje, [Fatura(Hoje.AddDays(10))])); // ainda no teste
        Assert.True(SituacaoAssinaturaCalculo.PodeAtualizarValor(Hoje, [paga, Fatura(Hoje.AddDays(10))]));
        Assert.True(SituacaoAssinaturaCalculo.PodeAtualizarValor(Hoje, [paga]));
        Assert.False(SituacaoAssinaturaCalculo.PodeAtualizarValor(Hoje, [paga, Fatura(Hoje.AddDays(3))])); // congelado
        Assert.False(SituacaoAssinaturaCalculo.PodeAtualizarValor(Hoje, [paga, Fatura(Hoje.AddDays(-2))])); // vencida em aberto
    }

    [Fact]
    public void QuemJaPagouNumaAssinaturaAnteriorNaoVoltaAAguardarPagamento()
    {
        // Reativada: a assinatura nova só tem a fatura do fim do período pago, em aberto.
        Assert.Equal(SituacaoAssinatura.Ativa, SituacaoAssinaturaCalculo.Calcular(Hoje, null, Hoje.AddDays(10), Tolerancia, null, [Fatura(Hoje.AddDays(10))], jaPagouAntes: true));
        Assert.Equal(SituacaoAssinatura.AguardandoPagamento, SituacaoAssinaturaCalculo.Calcular(Hoje, null, Hoje.AddDays(10), Tolerancia, null, [Fatura(Hoje.AddDays(10))]));
    }

    [Fact]
    public void SoApagaCanceladaOuTesteQueNuncaPagou()
    {
        var suspensaEm = new DateTime(2026, 10, 1, 12, 0, 0, DateTimeKind.Utc);
        Assert.Equal(Hoje.AddDays(30), SituacaoAssinaturaCalculo.DataExclusao(SituacaoAssinatura.Cancelada, Hoje, null, true, 30));
        Assert.Equal(new DateOnly(2026, 10, 31), SituacaoAssinaturaCalculo.DataExclusao(SituacaoAssinatura.Suspensa, null, suspensaEm, false, 30));
        // Suspensa que já pagou é cliente inadimplente: nunca é apagada sozinha.
        Assert.Null(SituacaoAssinaturaCalculo.DataExclusao(SituacaoAssinatura.Suspensa, null, suspensaEm, true, 30));
        Assert.Null(SituacaoAssinaturaCalculo.DataExclusao(SituacaoAssinatura.EmAtraso, null, null, false, 30));
        Assert.Null(SituacaoAssinaturaCalculo.DataExclusao(SituacaoAssinatura.Ativa, Hoje, null, true, 30)); // cancelamento agendado, ainda no acesso
    }

    [Theory]
    [InlineData(SituacaoAssinatura.AguardandoPagamento, true)]
    [InlineData(SituacaoAssinatura.EmTeste, false)]
    [InlineData(SituacaoAssinatura.Ativa, false)]
    [InlineData(SituacaoAssinatura.EmAtraso, false)]
    [InlineData(SituacaoAssinatura.Suspensa, true)]
    [InlineData(SituacaoAssinatura.Cancelada, true)]
    public void SoBloqueiaQuemNaoPagou(SituacaoAssinatura situacao, bool bloqueia) =>
        Assert.Equal(bloqueia, SituacaoAssinaturaCalculo.Bloqueia(situacao));

    /// <summary>Faixas padrão (decisão de 2026-11-09): R$ 59 até 20, R$ 69 até 30, R$ 129 até 100, R$ 189 até 200, R$ 249 até 300 e + R$ 0,60 por atleta acima.</summary>
    [Theory]
    [InlineData(1, 69)]
    [InlineData(50, 69)]
    [InlineData(51, 99)]
    [InlineData(150, 99)]
    [InlineData(151, 129)]
    [InlineData(500, 129)]
    [InlineData(5000, 129)]
    public void ValorSegueAsFaixasEAUltimaNaoTemLimite(int atletas, double esperado) =>
        Assert.Equal((decimal)esperado, new OpcoesAssinatura().CalcularValor(atletas));

    [Theory]
    [InlineData("50=100;100=200", 50, 100)]
    [InlineData("100=200;50=100", 51, 200)]
    [InlineData("30=50;*=80", 31, 80)]
    [InlineData("*=80;30=50", 1000, 80)]
    [InlineData("abc", 40, 69)]
    [InlineData("20=0;30=69", 40, 69)]
    [InlineData("20=59;20=69", 40, 69)]
    [InlineData("x=59", 40, 69)]
    [InlineData("", 40, 69)]
    public void FaixasConfiguradasSaoLidasEInvalidasCaemNoPadrao(string faixas, int atletas, double esperado) =>
        Assert.Equal((decimal)esperado, new OpcoesAssinatura { Faixas = faixas }.CalcularValor(atletas));

    [Fact]
    public void SemFaixaSemLimiteAcimaDaUltimaSomaOValorPorAtleta() =>
        Assert.Equal(205m, new OpcoesAssinatura { Faixas = "50=100;100=200", PrecoPorAtletaAcima = 0.5m }.CalcularValor(110));
}
