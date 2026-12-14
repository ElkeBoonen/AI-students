// Les 12 – jouw tools. Een tool = een C#-methode + een beschrijving.
// De agent leest ENKEL de tekst in [Description], nooit de code zelf. Schrijf die tekst dus zo duidelijk mogelijk.

using System.ComponentModel;

public static class MijnTools
{
    // =====================================================================
    // BLOK 2 – Jouw eigen tool: een dobbelsteen
    // =====================================================================

    [Description("")]   // Schrijf zelf één zin: wat doet deze tool?
    public static string GooiDobbelsteen()
    {
        FilmTools.Log("GooiDobbelsteen", "");
        // Stappen:
        // 1  gooi een dobbelsteen: Random.Shared.Next(1, 7)
        // 2  geef een zin terug, bv. "Je gooit 4!"
        return "?";
    }

    // =====================================================================
    // BLOK 3 – Het controlepunt: de mens beslist
    // =====================================================================

    [Description("Boekt een film voor een gebruiker.")]
    public static string BoekFilm(
        [Description("De voornaam van de gebruiker, bijvoorbeeld Lotte.")] string gebruiker,
        [Description("De letter van de film: A, B, C of D.")] string film)
    {
        FilmTools.Log("BoekFilm", $"\"gebruiker\": \"{gebruiker}\", \"film\": \"{film}\"");

        // Stappen:
        // 1  toon: $"De agent wil film {film} boeken voor {gebruiker}. Mag dat? (j/n) "   (Console.Write)
        // 2  lees het antwoord: string? antwoord = Console.ReadLine();
        // 3  begint het antwoord met "j"?  geef $"Geboekt: film {film} voor {gebruiker}." terug
        //    anders                        geef "De gebruiker weigerde. Er is niets geboekt." terug
        //    (Moeilijke syntax: antwoord.Trim().StartsWith("j", StringComparison.OrdinalIgnoreCase))
        return "?";
    }
}
