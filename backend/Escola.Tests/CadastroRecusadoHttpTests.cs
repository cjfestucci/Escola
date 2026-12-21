using System.Net;
using System.Net.Http.Json;
using Escola.Infrastructure.Seguranca;

namespace Escola.Tests;

/// <summary>Cadastro pelo site (desde 2026-12-21): e-mail temporário e CPF/CNPJ que já tem assinatura não abrem clube novo.</summary>
public class CadastroRecusadoHttpTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private static object Cadastro(string email, string cpfCnpj) => new
    {
        nomeClube = "Clube Do Bloqueio", cpfCnpj, cidade = "Campinas", atletas = 20,
        nomeAdmin = "Dono", email, celular = "(19) 99999-8888", aceiteTermos = true
    };

    [Theory]
    [InlineData("rafael@guerrillamailblock.com")]
    [InlineData("teste@MAILTO.PLUS")]
    [InlineData("x@caixa.mailinator.com")]
    [InlineData("recgt@euploading.com")]
    public async Task EmailTemporarioEhRecusado(string email)
    {
        var resposta = await api.CreateClient().PostAsJsonAsync("/api/assinaturas", Cadastro(email, DocumentoTeste.CnpjNovo()));
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Contains("temporários", await resposta.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task CpfOuCnpjQueJaTemCadastroEhRecusado()
    {
        var cnpj = DocumentoTeste.CnpjNovo();
        var primeiro = await api.CreateClient().PostAsJsonAsync("/api/assinaturas", Cadastro($"a.{Guid.NewGuid():N}@clube.test", cnpj));
        Assert.True(primeiro.IsSuccessStatusCode, await primeiro.Content.ReadAsStringAsync());

        // O mesmo CNPJ, agora com pontuação e outro e-mail: recusado.
        var formatado = $"{cnpj[..2]}.{cnpj[2..5]}.{cnpj[5..8]}/{cnpj[8..12]}-{cnpj[12..]}";
        var segundo = await api.CreateClient().PostAsJsonAsync("/api/assinaturas", Cadastro($"b.{Guid.NewGuid():N}@clube.test", formatado));
        Assert.Equal(HttpStatusCode.BadRequest, segundo.StatusCode);
        Assert.Contains("Já existe um cadastro", await segundo.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("dono@gmail.com", false)]
    [InlineData("contato@clubefc.com.br", false)]
    [InlineData("alguem@notmailinator.com", false)]
    [InlineData("sem-arroba", false)]
    [InlineData("a@yopmail.com", true)]
    [InlineData("a@sub.yopmail.com", true)]
    [InlineData("a@Guerrillamail.COM", true)]
    public void ReconheceDominiosTemporarios(string email, bool descartavel) => Assert.Equal(descartavel, EmailDescartavel.EhDescartavel(email));
}
