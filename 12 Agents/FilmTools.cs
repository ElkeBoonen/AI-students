// GEGEVEN – niet aanpassen (tenzij je experimenteert in blok 4).
// De tools ("handen") van de FilmAgent. Het taalmodel leest enkel de [Description]-teksten,
// nooit de code zelf (cursus 12.2). Elke aanroep wordt in de console getoond, zodat de klas ziet
// welke tool het model koos en met welke argumenten.

using System.ComponentModel;
using System.Globalization;

public static class FilmTools
{
    static readonly string[] Gebruikers = { "Lotte", "Yusuf", "Marc", "Rita" };
    static readonly string[] Films = { "A", "B", "C", "D" };
    static readonly string[] Genres = { "actie", "actie", "romantiek", "romantiek" };

    // Dezelfde ratingmatrix als in les 9 (0 = nog niet gezien)
    static readonly double[,] Ratings =
    {
        { 5, 4, 1, 0 },   // Lotte
        { 4, 0, 1, 2 },   // Yusuf
        { 1, 2, 5, 4 },   // Marc
        { 0, 1, 4, 5 },   // Rita
    };

    static readonly MatrixFactorization Model = Train();

    static MatrixFactorization Train()
    {
        var m = new MatrixFactorization(Ratings, aantalFactoren: 2, seed: 1);
        m.Train(alpha: 0.01, iteraties: 1000);
        return m;
    }

    [Description("Geeft alle films in de catalogus, met hun genre.")]
    public static string GetCatalogus()
    {
        Log("GetCatalogus", "");
        return string.Join("; ", Films.Select((f, i) => $"film {f} ({Genres[i]})"));
    }

    [Description("Geeft de films die een gebruiker al gezien heeft, met het aantal sterren (1 tot 5) dat die gebruiker gaf.")]
    public static string GetFilmHistoriek(
        [Description("De voornaam van de gebruiker, bijvoorbeeld Lotte.")] string gebruiker)
    {
        Log("GetFilmHistoriek", $"\"gebruiker\": \"{gebruiker}\"");
        int g = Zoek(Gebruikers, gebruiker);
        if (g < 0) return $"Gebruiker '{gebruiker}' is onbekend. Bekende gebruikers: {string.Join(", ", Gebruikers)}.";
        var gezien = Enumerable.Range(0, Films.Length).Where(f => Ratings[g, f] > 0)
            .Select(f => $"film {Films[f]} ({Genres[f]}): {Ratings[g, f]} sterren");
        var nietGezien = Enumerable.Range(0, Films.Length).Where(f => Ratings[g, f] == 0).Select(f => $"film {Films[f]}");
        return $"{Gebruikers[g]} zag: {string.Join("; ", gezien)}. Nog niet gezien: {string.Join(", ", nietGezien)}.";
    }

    [Description("Voorspelt hoeveel sterren (1 tot 5) een gebruiker zou geven aan een film die die gebruiker nog niet zag. Gebruikt matrix factorization.")]
    public static string VoorspelRating(
        [Description("De voornaam van de gebruiker, bijvoorbeeld Lotte.")] string gebruiker,
        [Description("De letter van de film: A, B, C of D.")] string film)
    {
        Log("VoorspelRating", $"\"gebruiker\": \"{gebruiker}\", \"film\": \"{film}\"");
        int g = Zoek(Gebruikers, gebruiker), f = Zoek(Films, film.Replace("film", "", StringComparison.OrdinalIgnoreCase).Trim());
        if (g < 0) return $"Gebruiker '{gebruiker}' is onbekend.";
        if (f < 0) return $"Film '{film}' bestaat niet. Kies A, B, C of D.";
        double r = Math.Clamp(Model.Voorspel(g, f), 1, 5);   // afronden naar de schaal 1-5 (zie aha-moment les 9)
        return $"Voorspelde rating van {Gebruikers[g]} voor film {Films[f]} ({Genres[f]}): {r.ToString("0.0", CultureInfo.InvariantCulture)} sterren.";
    }

    static int Zoek(string[] lijst, string waarde) =>
        Array.FindIndex(lijst, x => x.Equals(waarde.Trim(), StringComparison.OrdinalIgnoreCase));

    // Toont de functieaanroep in dezelfde JSON-vorm als in de cursus (12.2.1)
    public static void Log(string functie, string argumenten)
    {
        var kleur = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"   🔧 {{ \"function\": \"{functie}\", \"arguments\": {{ {argumenten} }} }}");
        Console.ForegroundColor = kleur;
    }
}
