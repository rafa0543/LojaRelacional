using System.Globalization;

namespace LojaRelacional.Services;

public static class Dinheiro
{
    private static readonly CultureInfo Brasil = CultureInfo.GetCultureInfo("pt-BR");

    public static string Formatar(long centavos) => (centavos / 100m).ToString("C2", Brasil);

    public static long LerCentavos(string? texto)
    {
        texto = (texto ?? "").Trim();
        if (texto.Length == 0 || texto.Contains(' ') || texto.Contains('R') || texto.Contains('$'))
            throw new ArgumentException("Informe o preço, por exemplo: 29,90.");

        // Aceita vírgula decimal (pt-BR) e ponto decimal, mas não separadores de milhar.
        string normalizado = texto.Replace(',', '.');
        if (!decimal.TryParse(normalizado, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var valor)
            || valor <= 0 || decimal.Round(valor, 2) != valor)
            throw new ArgumentException("Preço inválido: use um valor maior que zero com até 2 casas decimais.");
        try { return checked((long)(valor * 100m)); }
        catch (OverflowException) { throw new ArgumentException("Preço muito alto."); }
    }
}
