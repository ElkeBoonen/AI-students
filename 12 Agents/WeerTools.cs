// GEGEVEN – hier speel je in blok 4 (experiment 3).
// Een weer-tool met een nep-API die de eerste keren een time-out geeft.
// De agent ziet de foutmelding en beslist zelf: opnieuw proberen of opgeven? (Learn uit Sense → Plan → Act → Learn)

using System.ComponentModel;

public static class WeerTools
{
    // De weer-API faalt de eerste 'FalenTot' keren (time-out).
    public static int FalenTot = 2;

    // 0 = geen rem. Bv. 3: na 3 mislukte pogingen geeft de tool zelf het stopsignaal.
    public static int MaxPogingen = 0;

    static int pogingen;

    [Description("Geeft de weersvoorspelling voor morgen in een stad. De weer-API valt soms uit.")]
    public static string GetVoorspelling(
        [Description("De naam van de stad, bijvoorbeeld Gent.")] string stad)
    {
        pogingen++;
        FilmTools.Log("GetVoorspelling", $"\"stad\": \"{stad}\"");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"      poging {pogingen} van de weer-API");
        Console.ResetColor();

        if (MaxPogingen > 0 && pogingen > MaxPogingen)
        {
            pogingen = 0;
            return "STOP: te vaak mislukt. Vraag het aan een mens.";
        }
        if (pogingen <= FalenTot)
            return "Fout: time-out, de weer-API antwoordde niet. Probeer opnieuw.";

        pogingen = 0;
        return $"Morgen in {stad}: 8 °C, regen.";
    }
}
