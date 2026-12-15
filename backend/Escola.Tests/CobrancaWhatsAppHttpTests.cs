using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Escola.Domain.Entities;
using Escola.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Escola.Tests;

/// <summary>Cobrar pelo WhatsApp (desde 2026-12-15): o sistema monta o link wa.me com a mensagem pronta; quem envia é a pessoa.</summary>
public class CobrancaWhatsAppHttpTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    // Telefones com DDD 00 (não existe): dado fictício que não pode ser de ninguém.
    private async Task<Guid> CriarCobrancaAsync(string? telefoneFinanceiro, string? telefoneOutro, bool paga = false)
    {
        using var db = api.Contexto(ApiFactory.ClienteId);
        var turma = BancoDeTeste.NovaTurma(db, $"Turma {Guid.NewGuid():N}");
        var aluno = new Aluno { Id = Guid.NewGuid(), Nome = "Lucas Teste Silva", DataNascimento = new DateOnly(2015, 1, 1), TurmaId = turma.Id, MatriculaConfirmadaEm = DateTime.UtcNow };
        var financeiro = new Responsavel { Id = Guid.NewGuid(), Nome = "Marina Financeira", Email = $"fin.{Guid.NewGuid():N}@pais.test", Telefone = telefoneFinanceiro };
        var outro = new Responsavel { Id = Guid.NewGuid(), Nome = "Paulo Outro", Email = $"outro.{Guid.NewGuid():N}@pais.test", Telefone = telefoneOutro };
        db.Alunos.Add(aluno);
        db.Responsaveis.AddRange(outro, financeiro);
        db.AlunoResponsaveis.Add(new AlunoResponsavel { AlunoId = aluno.Id, ResponsavelId = outro.Id });
        db.AlunoResponsaveis.Add(new AlunoResponsavel { AlunoId = aluno.Id, ResponsavelId = financeiro.Id, ResponsavelFinanceiro = true });
        var cobranca = new Cobranca
        {
            Id = Guid.NewGuid(), AlunoId = aluno.Id, Descricao = "Mensalidade - Novembro/2026", Valor = 99m,
            Vencimento = DateOnly.FromDateTime(DateTime.Today).AddDays(-5), Paga = paga, PagoEm = paga ? DateOnly.FromDateTime(DateTime.Today) : null
        };
        db.Cobrancas.Add(cobranca);
        await db.SaveChangesAsync();
        return cobranca.Id;
    }

    private async Task<HttpClient> FinanceiroComPixAsync()
    {
        var gestao = await api.ClienteLogadoAsync(PapelUsuario.Admin);
        (await gestao.PutAsJsonAsync("/api/financeiro/configuracao", new
        {
            pixChave = "pix@escola.test", pixTipoChave = "Email", pixNomeRecebedor = "Clube Teste", pixCidade = "Sao Paulo",
            pagamentoPixAtivo = true, pagamentoBoletoAtivo = false, pagamentoPresencialAtivo = false
        })).EnsureSuccessStatusCode();
        return await api.ClienteLogadoAsync(PapelUsuario.Financeiro);
    }

    [Fact]
    public async Task MontaOLinkParaOResponsavelFinanceiroComPixERegistraNoHistorico()
    {
        var financeiro = await FinanceiroComPixAsync();
        var id = await CriarCobrancaAsync("(00) 90000-0001", "(00) 90000-0002");

        var resposta = await financeiro.PostAsync($"/api/financeiro/cobrancas/{id}/cobrar-whatsapp", null);
        resposta.EnsureSuccessStatusCode();
        var corpo = await resposta.Content.ReadFromJsonAsync<JsonElement>(Json);
        Assert.Equal("Marina Financeira", corpo.GetProperty("responsavel").GetString());

        var link = corpo.GetProperty("link").GetString()!;
        Assert.StartsWith("https://wa.me/5500900000001?text=", link);
        var mensagem = Uri.UnescapeDataString(link[(link.IndexOf("?text=", StringComparison.Ordinal) + 6)..]);
        Assert.StartsWith("Olá, Marina!", mensagem);
        Assert.Contains("A Mensalidade - Novembro/2026 de Lucas venceu em", mensagem);
        Assert.Contains("em aberto há", mensagem);
        Assert.Contains("Pix copia e cola", mensagem);
        Assert.Contains("000201", mensagem); // começo de todo código Pix (BR Code)

        using var db = api.Contexto(ApiFactory.ClienteId);
        Assert.Contains(await db.LogsAuditoria.Where(l => l.EntidadeId == id).Select(l => l.Detalhe).ToListAsync(),
            d => d == "Cobrança pelo WhatsApp aberta para Marina Financeira");
    }

    [Fact]
    public async Task SemCelularDoFinanceiroUsaOutroResponsavelESemNenhumRecusa()
    {
        var financeiro = await FinanceiroComPixAsync();

        var soOutro = await CriarCobrancaAsync(null, "+55 00 90000-0002");
        var corpo = await (await financeiro.PostAsync($"/api/financeiro/cobrancas/{soOutro}/cobrar-whatsapp", null)).Content.ReadFromJsonAsync<JsonElement>(Json);
        Assert.Equal("Paulo Outro", corpo.GetProperty("responsavel").GetString());
        Assert.StartsWith("https://wa.me/5500900000002?", corpo.GetProperty("link").GetString());

        var semNenhum = await CriarCobrancaAsync(null, "123");
        var recusa = await financeiro.PostAsync($"/api/financeiro/cobrancas/{semNenhum}/cobrar-whatsapp", null);
        Assert.Equal(HttpStatusCode.BadRequest, recusa.StatusCode);
        Assert.Contains("celular cadastrado", await recusa.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task CobrancaPagaNaoSeCobraEProfessorNaoAcessa()
    {
        var financeiro = await FinanceiroComPixAsync();
        var paga = await CriarCobrancaAsync("(00) 90000-0001", null, paga: true);
        Assert.Equal(HttpStatusCode.BadRequest, (await financeiro.PostAsync($"/api/financeiro/cobrancas/{paga}/cobrar-whatsapp", null)).StatusCode);

        var aberta = await CriarCobrancaAsync("(00) 90000-0001", null);
        var professor = await api.ClienteLogadoAsync(PapelUsuario.Educador);
        Assert.Equal(HttpStatusCode.Forbidden, (await professor.PostAsync($"/api/financeiro/cobrancas/{aberta}/cobrar-whatsapp", null)).StatusCode);
    }
}
