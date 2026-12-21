namespace Escola.Tests;

/// <summary>CNPJ válido e diferente a cada chamada: o cadastro pelo site recusa um CPF/CNPJ que já tem assinatura (desde 2026-12-21), e os
/// testes que cadastram vários clubes no mesmo banco precisam de um documento novo em cada um.</summary>
public static class DocumentoTeste
{
    public static string CnpjNovo()
    {
        var digitos = new List<int>();
        for (var i = 0; i < 8; i++) digitos.Add(Random.Shared.Next(10));
        digitos.AddRange([0, 0, 0, 1]);
        digitos.Add(Digito(digitos, [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2]));
        digitos.Add(Digito(digitos, [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2]));
        return string.Concat(digitos);
    }

    private static int Digito(List<int> d, int[] pesos)
    {
        var resto = pesos.Select((p, i) => p * d[i]).Sum() % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}
