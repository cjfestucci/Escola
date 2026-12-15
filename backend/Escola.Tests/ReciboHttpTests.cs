using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Escola.Domain.Entities;
using Escola.Domain.Enums;
using Escola.Infrastructure.Auth;
using Escola.Infrastructure.Financeiro;

namespace Escola.Tests;

/// <summary>Valor por extenso do recibo.</summary>
public class ValorPorExtensoTests
{
    [Theory]
    [InlineData(1, "um real")]
    [InlineData(99, "noventa e nove reais")]
    [InlineData(100, "cem reais")]
    [InlineData(101, "cento e um reais")]
    [InlineData(150, "cento e cinquenta reais")]
    [InlineData(0.5, "cinquenta centavos")]
    [InlineData(0.01, "um centavo")]
    [InlineData(79.2, "setenta e nove reais e vinte centavos")]
    [InlineData(1000, "mil reais")]
    [InlineData(1100, "mil e cem reais")]
    [InlineData(1234.56, "mil duzentos e trinta e quatro reais e cinquenta e seis centavos")]
    [InlineData(2015, "dois mil e quinze reais")]
    [InlineData(0, "zero real")]
    public void EscreveOValorPorExtenso(double valor, string esperado) => Assert.Equal(esperado, ValorPorExtenso.Reais((decimal)valor));
}

/// <summary>Recibo em PDF de mensalidade paga (desde 2026-12-15): financeiro/secretaria de qualquer atleta, responsável só do próprio filho.</summary>
public class ReciboHttpTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private async Task<(Guid Cobranca, string EmailResponsavel)> CriarAsync(bool paga)
    {
        using var db = api.Contexto(ApiFactory.ClienteId);
        var turma = BancoDeTeste.NovaTurma(db, $"Turma {Guid.NewGuid():N}");
        var aluno = new Aluno { Id = Guid.NewGuid(), Nome = "Ana Teste", DataNascimento = new DateOnly(2015, 1, 1), TurmaId = turma.Id, MatriculaConfirmadaEm = DateTime.UtcNow };
        var responsavel = new Responsavel { Id = Guid.NewGuid(), Nome = "Carla Teste", Email = $"carla.{Guid.NewGuid():N}@pais.test" };
        db.Alunos.Add(aluno);
        db.Responsaveis.Add(responsavel);
        db.AlunoResponsaveis.Add(new AlunoResponsavel { AlunoId = aluno.Id, ResponsavelId = responsavel.Id, ResponsavelFinanceiro = true });
        db.Usuarios.Add(new Usuario
        {
            Id = Guid.NewGuid(), Nome = responsavel.Nome, Email = responsavel.Email, Papel = PapelUsuario.Responsavel,
            ResponsavelId = responsavel.Id, SenhaHash = SenhaHasher.Hash("Senha-de-Teste-1")
        });
        var cobranca = new Cobranca
        {
            Id = Guid.NewGuid(), AlunoId = aluno.Id, Descricao = "Mensalidade - Janeiro/2027", Valor = 99m, Vencimento = new DateOnly(2027, 1, 10),
            Paga = paga, PagoEm = paga ? new DateOnly(2027, 1, 8) : null, ValorPago = paga ? 99m : null
        };
        db.Cobrancas.Add(cobranca);
        await db.SaveChangesAsync();
        return (cobranca.Id, responsavel.Email);
    }

    [Fact]
    public async Task FinanceiroBaixaOReciboEmPdfDaMensalidadePaga()
    {
        var (cobranca, _) = await CriarAsync(paga: true);
        var financeiro = await api.ClienteLogadoAsync(PapelUsuario.Financeiro);

        var resposta = await financeiro.GetAsync($"/api/financeiro/cobrancas/{cobranca}/recibo");
        resposta.EnsureSuccessStatusCode();
        Assert.Equal("application/pdf", resposta.Content.Headers.ContentType?.MediaType);
        Assert.Equal("recibo-ana-teste-mensalidade-janeiro-2027.pdf", resposta.Content.Headers.ContentDisposition?.FileName);
        var pdf = await resposta.Content.ReadAsByteArrayAsync();
        Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(pdf, 0, 4));
    }

    [Fact]
    public async Task MensalidadeEmAbertoNaoTemReciboEProfessorNaoBaixa()
    {
        var (aberta, _) = await CriarAsync(paga: false);
        var financeiro = await api.ClienteLogadoAsync(PapelUsuario.Financeiro);
        Assert.Equal(HttpStatusCode.BadRequest, (await financeiro.GetAsync($"/api/financeiro/cobrancas/{aberta}/recibo")).StatusCode);

        var (paga, _) = await CriarAsync(paga: true);
        var professor = await api.ClienteLogadoAsync(PapelUsuario.Educador);
        Assert.Equal(HttpStatusCode.Forbidden, (await professor.GetAsync($"/api/financeiro/cobrancas/{paga}/recibo")).StatusCode);
    }

    [Fact]
    public async Task ResponsavelBaixaSoODoProprioFilho()
    {
        var (doFilho, emailPai) = await CriarAsync(paga: true);
        var (deOutro, _) = await CriarAsync(paga: true);
        var pai = api.CreateClient();
        var login = await api.EntrarAsync(pai, emailPai, "Senha-de-Teste-1");
        login.EnsureSuccessStatusCode();
        var token = (await login.Content.ReadFromJsonAsync<ApiFactory.LoginResposta>())!.Token;
        pai.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        Assert.Equal(HttpStatusCode.OK, (await pai.GetAsync($"/api/financeiro/cobrancas/{doFilho}/recibo")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await pai.GetAsync($"/api/financeiro/cobrancas/{deOutro}/recibo")).StatusCode);
    }
}
