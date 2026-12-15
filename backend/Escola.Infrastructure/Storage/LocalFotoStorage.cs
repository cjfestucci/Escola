namespace Escola.Infrastructure.Storage;

/// <summary>Salva fotos em disco, abaixo de <paramref name="pastaUploads"/>. Uso em desenvolvimento.</summary>
public class LocalFotoStorage(string pastaUploads) : IFotoStorage
{
    public async Task<string> SalvarAsync(Stream conteudo, string nomeArquivo, string contentType, CancellationToken ct = default)
    {
        Directory.CreateDirectory(pastaUploads);

        var extensao = Path.GetExtension(nomeArquivo);
        var nomeUnico = $"{Guid.NewGuid()}{extensao}";
        var caminhoCompleto = Path.Combine(pastaUploads, nomeUnico);

        await using var arquivo = File.Create(caminhoCompleto);
        await conteudo.CopyToAsync(arquivo, ct);

        return $"/uploads/{nomeUnico}";
    }

    public void Excluir(string url)
    {
        var caminho = Caminho(url);
        if (caminho is not null && File.Exists(caminho)) File.Delete(caminho);
    }

    public byte[]? Ler(string url)
    {
        var caminho = Caminho(url);
        return caminho is not null && File.Exists(caminho) ? File.ReadAllBytes(caminho) : null;
    }

    /// <summary>Só o que este armazenamento gravou ("/uploads/<nome>", sem a assinatura do link) e nunca fora da pasta.</summary>
    private string? Caminho(string url)
    {
        url = url.Split('?')[0];
        if (!url.StartsWith("/uploads/", StringComparison.Ordinal)) return null;
        var raiz = Path.GetFullPath(pastaUploads);
        var caminho = Path.GetFullPath(Path.Combine(raiz, url["/uploads/".Length..]));
        return caminho.StartsWith(raiz + Path.DirectorySeparatorChar, StringComparison.Ordinal) ? caminho : null;
    }
}
