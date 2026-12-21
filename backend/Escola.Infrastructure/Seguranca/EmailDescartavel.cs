namespace Escola.Infrastructure.Seguranca;

/// <summary>E-mails temporários ("descartáveis"), recusados no cadastro pelo site (desde 2026-12-21, depois de 7 cadastros de teste com
/// guerrillamail, euploading e mailto.plus). A lista cobre os serviços mais usados, não todos: quem quiser burlar ainda consegue, mas o
/// cadastro deixa de ser de graça e anônimo. Vale também para subdomínios (<c>x.mailinator.com</c>). Achou um novo? Acrescente aqui.</summary>
public static class EmailDescartavel
{
    private static readonly HashSet<string> Dominios = new(StringComparer.OrdinalIgnoreCase)
    {
        // Guerrilla Mail e espelhos
        "guerrillamail.com", "guerrillamail.net", "guerrillamail.org", "guerrillamail.biz", "guerrillamail.de", "guerrillamail.info",
        "guerrillamailblock.com", "sharklasers.com", "grr.la", "pokemail.net", "spam4.me",
        // Temp Mail / tempmail.plus / mailto.plus e espelhos
        "mailto.plus", "fexpost.com", "fexbox.org", "mailbox.in.ua", "rover.info", "chitthi.in", "fextemp.com", "any.pink", "merepost.com",
        "temp-mail.org", "temp-mail.io", "tempmail.com", "tempmail.net", "tempmail.dev", "tempmailo.com", "tempail.com", "tmpmail.org",
        "tmpmail.net", "tmpbox.net", "moakt.com", "tmails.net",
        // Outros serviços comuns
        "euploading.com", "mailinator.com", "mailinator.net", "mailinator2.com", "yopmail.com", "yopmail.net", "yopmail.fr",
        "10minutemail.com", "10minutemail.net", "10minutemail.co.uk", "20minutemail.com", "minutemail.com", "throwawaymail.com",
        "maildrop.cc", "dispostable.com", "trashmail.com", "trashmail.de", "trashmail.net", "getnada.com", "nada.email", "fakeinbox.com",
        "mohmal.com", "emailondeck.com", "mintemail.com", "mailnesia.com", "mailcatch.com", "mytemp.email", "spamgourmet.com",
        "1secmail.com", "1secmail.org", "1secmail.net", "dropmail.me", "10mail.org", "emltmp.com", "luxusmail.org", "burnermail.io",
        "mail.tm", "mail.gw", "harakirimail.com", "inboxkitten.com", "mailpoof.com", "tempinbox.com", "discard.email", "einrot.com",
        "cuvox.de", "armyspy.com", "dayrep.com", "fleckens.hu", "gustr.com", "jourrapide.com", "rhyta.com", "superrito.com", "teleworm.us",
        "mvrht.net", "byom.de", "spambox.us", "mailsac.com", "tempr.email", "anonbox.net", "wegwerfmail.de", "33mail.com",
    };

    public static bool EhDescartavel(string? email)
    {
        var arroba = email?.LastIndexOf('@') ?? -1;
        if (arroba < 0) return false;
        var dominio = email![(arroba + 1)..].Trim().TrimEnd('.');
        // O domínio inteiro e cada "pai" dele (a.b.mailinator.com → b.mailinator.com → mailinator.com).
        while (dominio.Length > 0)
        {
            if (Dominios.Contains(dominio)) return true;
            var ponto = dominio.IndexOf('.');
            if (ponto < 0) return false;
            dominio = dominio[(ponto + 1)..];
        }
        return false;
    }
}
