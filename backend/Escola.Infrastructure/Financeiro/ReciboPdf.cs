using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Escola.Infrastructure.Financeiro;

/// <summary>Dados de um recibo de mensalidade paga.</summary>
public record DadosRecibo(
    string Clube, byte[]? Logo, string Numero, string Pagador, string Atleta, string Turma, string Descricao,
    decimal Valor, DateOnly PagoEm, DateOnly Emissao);

/// <summary>Recibo em PDF de uma mensalidade paga (desde 2026-12-15), com a logo e o nome do clube. Gerado com QuestPDF (licença
/// Community: grátis para empresa com faturamento anual abaixo de US$ 1 milhão), com a fonte Lato que vem no pacote, então não depende
/// de fontes do sistema (o contêiner Debian da API não tem nenhuma). Logo ilegível não impede o recibo: sai sem ela.</summary>
public static class ReciboPdf
{
    private const string Marinho = "#0E2A3A";
    private const string Verde = "#16A34A";
    private const string Cinza = "#5B6B75";
    private static readonly CultureInfo Pt = new("pt-BR");

    static ReciboPdf() => QuestPDF.Settings.License = LicenseType.Community;

    public static byte[] Gerar(DadosRecibo d)
    {
        try
        {
            return Montar(d).GeneratePdf();
        }
        catch when (d.Logo is not null)
        {
            return Montar(d with { Logo = null }).GeneratePdf();
        }
    }

    private static Document Montar(DadosRecibo d)
    {
        var valor = "R$ " + d.Valor.ToString("N2", Pt);
        return Document.Create(documento => documento.Page(pagina =>
        {
            pagina.Size(PageSizes.A5.Landscape());
            pagina.Margin(32);
            pagina.DefaultTextStyle(t => t.FontSize(11).FontColor("#23404F"));

            pagina.Header().Row(linha =>
            {
                linha.RelativeItem().Row(clube =>
                {
                    if (d.Logo is not null)
                        clube.ConstantItem(56).Height(56).Image(d.Logo).FitArea();
                    clube.RelativeItem().PaddingLeft(d.Logo is null ? 0 : 12).AlignMiddle()
                        .Text(d.Clube).FontSize(16).Bold().FontColor(Marinho);
                });
                linha.ConstantItem(160).AlignRight().Column(titulo =>
                {
                    titulo.Item().AlignRight().Text("RECIBO").FontSize(20).Bold().FontColor(Marinho);
                    titulo.Item().AlignRight().Text($"Nº {d.Numero}").FontSize(10).FontColor(Cinza);
                });
            });

            pagina.Content().PaddingTop(18).Column(corpo =>
            {
                corpo.Spacing(14);
                corpo.Item().Background("#ECFDF3").Border(1).BorderColor("#BBE5CB").Padding(12).Row(caixa =>
                {
                    caixa.RelativeItem().AlignMiddle().Text("Valor recebido").FontColor(Cinza);
                    caixa.AutoItem().Text(valor).FontSize(20).Bold().FontColor(Verde);
                });
                corpo.Item().Text(texto =>
                {
                    texto.Span("Recebemos de ");
                    texto.Span(d.Pagador).Bold();
                    texto.Span($" a quantia de {valor} ({ValorPorExtenso.Reais(d.Valor)}), referente a ");
                    texto.Span(d.Descricao).Bold();
                    texto.Span(" do(a) atleta ");
                    texto.Span(d.Atleta).Bold();
                    texto.Span($" ({d.Turma}).");
                });
                corpo.Item().Text($"Data do pagamento: {d.PagoEm.ToString("dd/MM/yyyy", Pt)}");
                corpo.Item().PaddingTop(18).AlignCenter().Width(240).BorderTop(1).BorderColor(Cinza).PaddingTop(4)
                    .AlignCenter().Text(d.Clube).FontSize(10).FontColor(Cinza);
            });

            pagina.Footer().AlignCenter()
                .Text($"Recibo emitido em {d.Emissao.ToString("dd/MM/yyyy", Pt)} pelo {MarcaProduto.Nome}.").FontSize(8).FontColor(Cinza);
        }));
    }
}
