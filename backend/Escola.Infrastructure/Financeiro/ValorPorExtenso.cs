namespace Escola.Infrastructure.Financeiro;

/// <summary>Valor em reais por extenso, em português (ex.: 1.234,56 → "mil duzentos e trinta e quatro reais e cinquenta e seis centavos").
/// Usado no recibo. Cobre até 999.999,99, muito além de qualquer mensalidade.</summary>
public static class ValorPorExtenso
{
    private static readonly string[] Unidades =
    [
        "zero", "um", "dois", "três", "quatro", "cinco", "seis", "sete", "oito", "nove", "dez", "onze", "doze", "treze", "quatorze",
        "quinze", "dezesseis", "dezessete", "dezoito", "dezenove"
    ];
    private static readonly string[] Dezenas = ["", "", "vinte", "trinta", "quarenta", "cinquenta", "sessenta", "setenta", "oitenta", "noventa"];
    private static readonly string[] Centenas =
        ["", "cento", "duzentos", "trezentos", "quatrocentos", "quinhentos", "seiscentos", "setecentos", "oitocentos", "novecentos"];

    public static string Reais(decimal valor)
    {
        valor = Math.Round(Math.Abs(valor), 2, MidpointRounding.AwayFromZero);
        var inteiro = (long)Math.Floor(valor);
        var centavos = (int)((valor - inteiro) * 100);
        var reais = inteiro > 0 ? Inteiro(inteiro) + (inteiro == 1 ? " real" : " reais") : null;
        var cents = centavos > 0 ? Inteiro(centavos) + (centavos == 1 ? " centavo" : " centavos") : null;
        return (reais, cents) switch
        {
            (null, null) => "zero real",
            (null, _) => cents!,
            (_, null) => reais,
            _ => reais + " e " + cents
        };
    }

    private static string Inteiro(long n)
    {
        if (n == 0) return "zero";
        var milhares = n / 1000;
        var resto = (int)(n % 1000);
        var mil = milhares switch { 0 => null, 1 => "mil", _ => Ate999((int)milhares) + " mil" };
        if (mil is null) return Ate999(resto);
        if (resto == 0) return mil;
        // "mil e cem", "mil e vinte"; mas "mil duzentos e trinta"
        return resto < 100 || resto % 100 == 0 ? mil + " e " + Ate999(resto) : mil + " " + Ate999(resto);
    }

    private static string Ate999(int n)
    {
        if (n == 100) return "cem";
        var partes = new List<string>();
        if (n >= 100) { partes.Add(Centenas[n / 100]); n %= 100; }
        if (n >= 20) { partes.Add(Dezenas[n / 10]); n %= 10; if (n > 0) partes.Add(Unidades[n]); }
        else if (n > 0) partes.Add(Unidades[n]);
        return string.Join(" e ", partes);
    }
}
