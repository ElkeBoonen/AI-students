// Les 12 – BLOK 5: de kerstkado-agent.
// De agent helpt een gezin met kerstkado's. Hij mag maximaal BUDGET euro uitgeven en bestelt enkel als jij "j" zegt.
// GEGEVEN: GetFamilie, GetBudgetOver en de catalogus. JIJ schrijft: ZoekCadeau (5a) en BestelCadeau (5b).

using System.ComponentModel;

public static class KadoTools
{
    const double Budget = 100;
    static double besteed = 0;

    // De winkel (verzonnen). Elk cadeau hoort bij één interesse.
    static readonly (string Naam, double Prijs, string Interesse)[] Catalogus =
    [
        ("Kookboek", 18, "koken"),
        ("Europese roadtrips", 18, "reizen"),
        ("Kompas", 18, "reizen"),
        ("Legoset", 50, "lego"),
        ("Sokken", 10, "wandelen"),
        ("netflix abonnement", 18, "films"),
        ("cinema ticket", 10, "films"),
        ("Pannenset",                     45, "koken"),
        ("Kruidentuin voor op het raam",  22, "tuinieren"),
        ("Tuinhandschoenen",              12, "tuinieren"),
        ("Fietslichtjes",                 25, "fietsen"),
        ("Fietshelm",                     60, "fietsen"),
        ("Koffiemolen",                   35, "koffie"),
        ("Gamecontroller",                40, "gamen"),
        ("Gamekaart",         20, "gamen"),
        ("Koptelefoon",                   55, "muziek"),
        ("Vinylplaat",                    24, "muziek"),
        ("Idiote puzzels voor slimme mensen",       16, "puzzels"),
        ("Wandelstokken",                 38, "wandelen"),
        ("Thermosfles",                   20, "wandelen"),
    ];

    // =====================================================================
    // GEGEVEN
    // =====================================================================

    [Description("Geeft de familieleden en waar ze van houden.")]
    public static string GetFamilie()
    {
        FilmTools.Log("GetFamilie", "");
        return "Moeke: koken, lezen, reizen en koffie. Vake: fietsen en films. Tuur (broer): muziek en lego. Jan: muziek en gamen. Mies: muziek en lezen. Bob: puzzels en gamen. Opa: tuinieren en wandelen.";
    }

    [Description("Geeft hoeveel euro er nog over is van het kerstbudget.")]
    public static string GetBudgetOver()
    {
        FilmTools.Log("GetBudgetOver", "");
        return $"Nog {Budget - besteed} euro over van {Budget} euro.";
    }

    // =====================================================================
    // BLOK 5a – Zoek een cadeau
    // =====================================================================

    [Description("Ik zoek een kado voor iemand")]   // Schrijf zelf één of twee zinnen: wat doet deze tool?
    public static string ZoekCadeau(
        [Description("Eén woord: waar de persoon van houdt, bijvoorbeeld gamen.")] string interesse,
        [Description("De maximumprijs in euro, bijvoorbeeld 30.")] double maxPrijs)
    {
        FilmTools.Log("ZoekCadeau", $"\"interesse\": \"{interesse}\", \"maxPrijs\": {maxPrijs}");

        // Stappen:
        // 1  houd uit Catalogus enkel de cadeaus over met dezelfde Interesse en Prijs <= maxPrijs
        var kadoos = Catalogus.Where(c => c.Interesse == interesse && c.Prijs <= maxPrijs).Select(c => $"{c.Naam} ({c.Prijs} euro)").ToList();
        if (kadoos.Count == 0) return $"Niets gevonden voor {interesse} onder {maxPrijs} euro.";
        return String.Join("; ", kadoos);

        // 2  maak van elk cadeau een tekst: $"{c.Naam} ({c.Prijs} euro)"   (Hint: .Select(...))
        // 3  geen enkel cadeau? geef $"Niets gevonden voor {interesse} onder {maxPrijs} euro." terug
        //    anders: plak ze aan elkaar met string.Join("; ", ...)
    }

    // =====================================================================
    // BLOK 5b – Bestel een cadeau (met controlepunt)
    // =====================================================================

    [Description("")]   // Schrijf zelf één of twee zinnen: wat doet deze tool?
    public static string BestelCadeau(
        [Description("De naam van het familielid, bijvoorbeeld Lotte.")] string persoon,
        [Description("De exacte naam van het cadeau, zoals ZoekCadeau hem teruggaf.")] string cadeau)
    {
        FilmTools.Log("BestelCadeau", $"\"persoon\": \"{persoon}\", \"cadeau\": \"{cadeau}\"");

        var item = Catalogus.FirstOrDefault(c => c.Naam.Equals(cadeau.Trim(), StringComparison.OrdinalIgnoreCase));
        if (item.Naam == null) return $"Onbekend cadeau: {cadeau}. Zoek eerst met ZoekCadeau.";
        if (besteed + item.Prijs > Budget) return $"Te duur: er is nog maar {Budget - besteed} euro over.";

        // Stappen (zoals BoekFilm in blok 3):
        // 1  toon: $"De agent wil '{item.Naam}' ({item.Prijs} euro) bestellen voor {persoon}. Mag dat? (j/n) "
        // 2  lees het antwoord met Console.ReadLine()
        // 3  begint het met "j"?  tel item.Prijs op bij besteed en geef
        //                         $"Besteld: {item.Naam} voor {persoon}. Nog {Budget - besteed} euro over." terug
        //    anders               geef "De gebruiker weigerde. Er is niets besteld." terug
        return "?";
    }
}
