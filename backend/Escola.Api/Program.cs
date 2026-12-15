using Escola.Api.Auth;
using System.Text;
using System.Text.Json.Serialization;
using Escola.Domain.Entities;
using Escola.Domain.Enums;
using Escola.Infrastructure;
using Escola.Infrastructure.Assinaturas;
using Escola.Infrastructure.Auditoria;
using Escola.Infrastructure.Auth;
using Escola.Infrastructure.Clientes;
using Escola.Infrastructure.Competicoes;
using Escola.Infrastructure.Data;
using Escola.Infrastructure.Email;
using Escola.Infrastructure.Financeiro;
using Escola.Infrastructure.Pagamentos;
using Escola.Infrastructure.Pagamentos.Asaas;
using Escola.Infrastructure.Seguranca;
using Escola.Api.Servicos;
using System.Security.Cryptography.X509Certificates;
using Escola.Infrastructure.Storage;
using Escola.Infrastructure.Tempo;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;

// Utilitário pra gerar o hash da senha da conta de Suporte (vai em Suporte:SenhaHash, na configuração do ambiente — nunca a senha em si).
// Sem argumento extra a senha é lida do teclado, pra não ficar no histórico do terminal.
if (args.Length >= 1 && args[0] == "--gerar-hash-senha")
{
    var senhaInformada = args.Length >= 2 ? args[1] : null;
    if (senhaInformada is null)
    {
        Console.Error.Write("Senha: ");
        senhaInformada = Console.ReadLine();
    }

    if (string.IsNullOrEmpty(senhaInformada) || senhaInformada.Length < 12)
    {
        Console.Error.WriteLine("Use uma senha de pelo menos 12 caracteres.");
        Environment.ExitCode = 1;
        return;
    }

    Console.WriteLine(SenhaHasher.Hash(senhaInformada));
    return;
}

// Utilitário pra gerar o segredo do segundo fator (TOTP) do Suporte: vai em Suporte:TotpSegredo e é cadastrado no app autenticador
// (Google/Microsoft Authenticator, Authy, 1Password…) digitando a chave ou lendo o link otpauth://. Um segredo serve pra todos os ambientes.
if (args.Length >= 1 && args[0] == "--gerar-segredo-totp")
{
    var conta = args.Length >= 2 ? args[1] : "suporte";
    var segredoNovo = Totp.GerarSegredo();
    Console.WriteLine($"Segredo (Suporte:TotpSegredo): {segredoNovo}");
    Console.WriteLine($"Link para o app autenticador:  {Totp.UriOtpAuth(MarcaProduto.Nome, conta, segredoNovo)}");
    Console.WriteLine("Guarde o segredo em local seguro (cofre de senhas): quem o tem gera os códigos.");
    return;
}

// Diagnóstico do recibo em PDF (QuestPDF): gera um recibo de exemplo, pra conferir no contêiner de produção que a biblioteca
// nativa e a fonte funcionam (docker compose run --rm api --testar-recibo-pdf /tmp/recibo.pdf).
if (args.Length >= 1 && args[0] == "--testar-recibo-pdf")
{
    var destino = args.Length >= 2 ? args[1] : "recibo-exemplo.pdf";
    var pdf = Escola.Infrastructure.Financeiro.ReciboPdf.Gerar(new Escola.Infrastructure.Financeiro.DadosRecibo(
        "Clube Exemplo FC", null, "EXEMPLO1", "Responsável Exemplo", "Atleta Exemplo", "Sub-11", "Mensalidade - Janeiro/2027",
        99m, new DateOnly(2027, 1, 8), DateOnly.FromDateTime(DateTime.Today)));
    File.WriteAllBytes(destino, pdf);
    Console.WriteLine($"Recibo de exemplo gerado: {destino} ({pdf.Length} bytes)");
    return;
}

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Todos os clientes compartilham este site e a tela de login (desde 2026-10-07): o cliente de cada requisição vem do token
// (ClienteAtual, um por escopo). Cliente:Id/Nome/Segmento passaram a significar só o "cliente inicial", criado na primeira subida
// se ainda não existir (é como instalações antigas continuam funcionando sem configurar nada).
var clienteId = builder.Configuration.GetValue<Guid?>("Cliente:Id") ?? ClientePadrao.Id;
var clienteNome = builder.Configuration["Cliente:Nome"] ?? "Cliente padrão";
// Só vale ao CRIAR a linha do cliente; depois o segmento é o que está no banco (Clientes.Segmento).
var clienteSegmentoTexto = builder.Configuration["Cliente:Segmento"];
if (!Enum.TryParse<SegmentoCliente>(clienteSegmentoTexto, ignoreCase: true, out var clienteSegmento))
{
    if (!string.IsNullOrWhiteSpace(clienteSegmentoTexto))
        throw new InvalidOperationException($"Cliente:Segmento inválido: '{clienteSegmentoTexto}'. Use 'Escola' ou 'Clube'.");
    clienteSegmento = SegmentoCliente.Escola;
}
builder.Services.AddScoped<ClienteAtual>();
builder.Services.AddScoped<IClienteAtual>(sp => sp.GetRequiredService<ClienteAtual>());

builder.Services.AddDbContext<EscolaDbContext>(options => options
    .UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
    // Todas as entidades têm o mesmo filtro por cliente, então o aviso de "extremidade obrigatória filtrada" é só ruído.
    .ConfigureWarnings(w => w.Ignore(CoreEventId.PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning)));

var jwtChave = builder.Configuration["Jwt:Chave"]
    ?? throw new InvalidOperationException("Configuração Jwt:Chave ausente.");
var jwtEmissor = builder.Configuration["Jwt:Emissor"] ?? "RotinaEscola";
UrlArquivo.Configurar(jwtChave); // chave das assinaturas dos links de /uploads (fotos e logos)

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtEmissor,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtChave)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async contexto =>
            {
                // O cliente da requisição é o do token. Daqui pra frente o filtro global do banco só enxerga os dados dele.
                if (!Guid.TryParse(contexto.Principal?.FindFirst("clienteId")?.Value, out var clienteDoToken) || clienteDoToken == Guid.Empty)
                {
                    contexto.Fail("Token sem cliente.");
                    return;
                }
                contexto.HttpContext.RequestServices.GetRequiredService<ClienteAtual>().Definir(clienteDoToken);

                // O JWT dura dias e não dá pra "desemitir": a cada requisição confere no banco se a conta ainda existe NESTE cliente (um token
                // forjado com outro clienteId não acha a conta), está ativa, não teve as sessões revogadas depois da emissão deste token
                // (desativar conta, trocar senha, "encerrar sessões"), e se o cliente não foi suspenso.
                var db = contexto.HttpContext.RequestServices.GetRequiredService<EscolaDbContext>();
                var conferencia = await Autenticacao.ConferirAsync(db, contexto.Principal!, clienteDoToken);
                if (conferencia.Motivo is not null) contexto.Fail(conferencia.Motivo);
                else if (conferencia.SoAssinatura) contexto.HttpContext.Items[Autenticacao.ItemSoAssinatura] = true;

                // Registro de acesso (Marco Civil): o primeiro uso do dia de cada login aberto.
                if (conferencia.Motivo is null && Guid.TryParse(contexto.Principal!.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var usuarioDoToken))
                    await contexto.HttpContext.RequestServices.GetRequiredService<RegistroAcessoService>().RegistrarUsoDiarioAsync(usuarioDoToken);
            }
        };
    });
builder.Services.AddAuthorization();

const string FrontendCorsPolicy = "FrontendDev";
builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var pastaUploads = Path.Combine(
    builder.Environment.WebRootPath ?? Path.Combine(builder.Environment.ContentRootPath, "wwwroot"),
    "uploads");
Directory.CreateDirectory(pastaUploads);
builder.Services.AddSingleton<IFotoStorage>(new LocalFotoStorage(pastaUploads));

// Fora de wwwroot de propósito: documentos de saúde nunca podem ser servidos como arquivo estático.
var pastaDocumentos = Path.Combine(builder.Environment.ContentRootPath, "dados-privados", "documentos-saude");
Directory.CreateDirectory(pastaDocumentos);
builder.Services.AddSingleton<IDocumentoStorage>(new LocalDocumentoStorage(pastaDocumentos));

builder.Services.Configure<ConfiguracaoSmtp>(builder.Configuration.GetSection("Smtp"));
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
builder.Services.AddScoped<IAuditoriaService, AuditoriaService>();
builder.Services.AddSingleton<LimitadorTentativasLogin>();
builder.Services.AddScoped<ILinkSenhaService, LinkSenhaService>();
builder.Services.AddScoped<CodigoEmailService>();
builder.Services.AddScoped<IConviteMatriculaService, ConviteMatriculaService>();
builder.Services.AddScoped<IdentidadeEscolaService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<UsoDiarioRegistrado>();
builder.Services.AddScoped<RegistroAcessoService>();
builder.Services.AddScoped<IRelogioEscola, RelogioEscola>();
builder.Services.AddScoped<IBloqueioAlunoService, BloqueioAlunoService>();

// Baixa automática de Pix (API Pix do Banco do Brasil). Sem Pix:Bb:ClientId/ClientSecret/ChaveAplicacao fica desligada e o app
// segue gerando o Pix estático, com baixa manual — nada muda pra quem não configurar.
builder.Services.Configure<OpcoesPixBb>(builder.Configuration.GetSection(OpcoesPixBb.Secao));
builder.Services.PostConfigure<OpcoesPixBb>(o => o.ClienteId ??= clienteId);
var pixBb = builder.Configuration.GetSection(OpcoesPixBb.Secao).Get<OpcoesPixBb>() ?? new OpcoesPixBb();
pixBb.ClienteId ??= clienteId;
builder.Services.AddSingleton<CacheTokenBb>();
builder.Services.AddHttpClient<IProvedorPix, BbPixClient>(cliente => cliente.Timeout = TimeSpan.FromSeconds(20))
    .ConfigurePrimaryHttpMessageHandler(() =>
    {
        var handler = new SocketsHttpHandler();
        // O BB exige certificado de cliente (mTLS) em produção.
        if (!string.IsNullOrWhiteSpace(pixBb.CertificadoPfxCaminho))
            handler.SslOptions.ClientCertificates = [X509CertificateLoader.LoadPkcs12FromFile(pixBb.CertificadoPfxCaminho, pixBb.CertificadoPfxSenha)];
        return handler;
    });
// Gateway Asaas (modelo marketplace): a plataforma abre uma subconta por escola. Credencial da conta raiz e token do webhook vêm da
// configuração (Asaas:*); a chave de cada subconta fica no banco, criptografada com Segredos:Chave.
builder.Services.Configure<OpcoesAsaas>(builder.Configuration.GetSection(OpcoesAsaas.Secao));
var asaas = builder.Configuration.GetSection(OpcoesAsaas.Secao).Get<OpcoesAsaas>() ?? new OpcoesAsaas();
builder.Services.AddHttpClient<AsaasApi>(cliente => cliente.Timeout = TimeSpan.FromSeconds(20));
// Captcha do cadastro pelo site (Turnstile); sem Turnstile:* configurado, o cadastro segue sem captcha.
builder.Services.AddHttpClient<VerificadorCaptcha>(cliente => cliente.Timeout = TimeSpan.FromSeconds(10));
builder.Services.AddSingleton(new CofreSegredos(builder.Configuration["Segredos:Chave"]));
builder.Services.AddScoped<IProvedorPixResolver, ProvedorPixResolver>();

builder.Services.AddScoped<IPixAutomaticoService, PixAutomaticoService>();
if (pixBb.Configurado || asaas.Configurado) builder.Services.AddHostedService<ConciliacaoPixWorker>();
builder.Services.AddScoped<IDisciplinaService, DisciplinaService>();

// Assinatura pelo site (o clube vira cliente sozinho): plano em Assinatura:*, cobrança na conta raiz do Asaas.
builder.Services.Configure<OpcoesAssinatura>(builder.Configuration.GetSection(OpcoesAssinatura.Secao));
builder.Services.AddScoped<IAssinaturaService, AssinaturaService>();
builder.Services.AddScoped<ExclusaoDadosCliente>();
// Nos testes a situação é atualizada sob demanda (a tarefa de fundo correria em paralelo com o teste).
if (!builder.Environment.IsEnvironment("Testing")) builder.Services.AddHostedService<AssinaturasWorker>();

var app = builder.Build();

// Aplica as migrations do banco ao iniciar — só quando pedido (Database:MigrarAoIniciar=true), pensado pro deploy em contêiner.
// Desligado por padrão: em dev as migrations rodam com 'dotnet ef database update'. Com vários clientes no mesmo banco, o EF
// serializa a migration com um lock do próprio banco, então dois deploys subindo juntos não se atropelam.
if (builder.Configuration.GetValue<bool>("Database:MigrarAoIniciar"))
{
    using var escopoMigracao = app.Services.CreateScope();
    await escopoMigracao.ServiceProvider.GetRequiredService<EscolaDbContext>().Database.MigrateAsync();
}

// Garante a linha do cliente desta instalação (idempotente) — é o que permite provisionar um cliente novo só
// configurando Cliente:Id/Cliente:Nome no deploy. Todas as demais tabelas apontam pra ela.
using (var escopoCliente = app.Services.CreateScope())
{
    var dbCliente = escopoCliente.ServiceProvider.GetRequiredService<EscolaDbContext>();
    if (!await dbCliente.Clientes.AnyAsync(c => c.Id == clienteId))
    {
        dbCliente.Clientes.Add(new Cliente { Id = clienteId, Nome = clienteNome, Segmento = clienteSegmento, CriadoEm = DateTime.UtcNow });
        await dbCliente.SaveChangesAsync();
    }
}

// Conta de Suporte (equipe do produto): vem da configuração do deploy e existe em CADA cliente (mesmo e-mail, senha e 2FA) — no login,
// quem tem conta em mais de um cliente escolhe a escola. Sem a configuração, fica desativada em todos. Um escopo por cliente.
List<Guid> todosOsClientes;
using (var escopoLista = app.Services.CreateScope())
    // Cliente com os dados excluídos não ganha conta nova (senão o Suporte "renasceria" num cliente apagado a cada subida).
    todosOsClientes = await escopoLista.ServiceProvider.GetRequiredService<EscolaDbContext>().Clientes
        .Where(c => c.ExcluidoEm == null).Select(c => c.Id).ToListAsync();
foreach (var idCliente in todosOsClientes)
{
    using var escopoSuporte = app.Services.CreateScope();
    escopoSuporte.ServiceProvider.GetRequiredService<ClienteAtual>().Definir(idCliente);
    var dbSuporte = escopoSuporte.ServiceProvider.GetRequiredService<EscolaDbContext>();
    await SuporteProvisionador.GarantirAsync(dbSuporte, builder.Configuration["Suporte:Email"], builder.Configuration["Suporte:Nome"],
        builder.Configuration["Suporte:SenhaHash"], builder.Configuration["Suporte:TotpSegredo"], app.Services.GetRequiredService<ILogger<Program>>());
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Dados de exemplo só no cliente inicial.
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<ClienteAtual>().Definir(clienteId);
    var db = scope.ServiceProvider.GetRequiredService<EscolaDbContext>();
    await DbInitializer.SeedAsync(db);
    await DbInitializer.GarantirAcessosAsync(db);
}

// Atrás de proxy (HTTPS externo → nginx do site → API) o IP do cliente chega no X-Forwarded-For. Só é lido quando a configuração
// diz quantos proxies há na frente (App:ProxiesNaFrente) — sem isso qualquer um forjaria o cabeçalho. O IP vai pra prova do aceite do termo.
var proxiesNaFrente = builder.Configuration.GetValue<int>("App:ProxiesNaFrente");
if (proxiesNaFrente > 0)
{
    var opcoesProxy = new ForwardedHeadersOptions
    {
        ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto,
        ForwardLimit = proxiesNaFrente
    };
    opcoesProxy.KnownNetworks.Clear(); // os proxies estão na rede do Docker/host, cujo endereço varia por instalação
    opcoesProxy.KnownProxies.Clear();
    app.UseForwardedHeaders(opcoesProxy);
}

app.UseHttpsRedirection();

app.UseCors(FrontendCorsPolicy);

// Fotos e logos em /uploads só saem com link assinado e dentro do prazo (UrlArquivo): quem não recebeu o link por uma rota com
// permissão não abre a foto de um atleta. Sem assinatura válida: 404 (não revela que o arquivo existe).
app.Use(async (contexto, proximo) =>
{
    if (contexto.Request.Path.StartsWithSegments("/uploads"))
    {
        if (!UrlArquivo.Valida(contexto.Request.Path.Value!, contexto.Request.Query["exp"], contexto.Request.Query["sig"], DateTime.UtcNow))
        {
            contexto.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }
        contexto.Response.Headers.CacheControl = "private, max-age=86400";
    }
    await proximo();
});

app.UseStaticFiles();

app.UseAuthentication();

// Assinatura do clube pendente/suspensa: o Admin continua logado, mas só alcança a tela da assinatura (pra pagar). 402 = "pagamento
// necessário" — o app usa esse código pra levar o Admin até lá.
app.Use(async (contexto, proximo) =>
{
    if (contexto.Items.ContainsKey(Autenticacao.ItemSoAssinatura) && !Autenticacao.LiberadoComAssinaturaBloqueada(contexto.Request))
    {
        contexto.Response.StatusCode = StatusCodes.Status402PaymentRequired;
        contexto.Response.ContentType = "text/plain; charset=utf-8";
        await contexto.Response.WriteAsync(Autenticacao.MensagemAssinaturaBloqueada);
        return;
    }
    await proximo();
});

app.UseAuthorization();

app.MapControllers();

// Verificação de saúde pro balanceador/contêiner: anônima e sem detalhe nenhum (só "no ar e falando com o banco", ou não).
app.MapGet("/healthz", async (EscolaDbContext db) =>
    await db.Database.CanConnectAsync() ? Results.Ok(new { status = "ok" }) : Results.StatusCode(StatusCodes.Status503ServiceUnavailable));

app.Run();

// Necessário pra os testes de integração (WebApplicationFactory<Program>) enxergarem o ponto de entrada.
public partial class Program;
