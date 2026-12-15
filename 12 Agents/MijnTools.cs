// Les 12 – jouw tools. Een tool = een C#-methode + een beschrijving.
// De agent leest ENKEL de tekst in [Description], nooit de code zelf. Schrijf die tekst dus zo duidelijk mogelijk.

using System.ComponentModel;

public static class MijnTools
{
    // =====================================================================
    // BLOK 2 – Jouw eigen tool: een dobbelsteen
    // =====================================================================

    [Description("Geeft random getal, het gooien van een dobbelsteen")]   // Schrijf zelf één zin: wat doet deze tool?
    public static string GooiDobbelsteen()
    {
        FilmTools.Log("GooiDobbelsteen", "");
        // Stappen:
        int getal = Random.Shared.Next(1, 7);
        
        return "Je gooit " + getal ;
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
        Console.Write($"De agent wil film {film} boeken voor {gebruiker}. Mag dat? (j/n) ");
        string? antwoord = Console.ReadLine();
        if (antwoord.Trim().ToLower().StartsWith("j")) return $"Geboekt: film {film} voor {gebruiker}.";
        return "De gebruiker weigerde. Er is niets geboekt.";
    }
}
