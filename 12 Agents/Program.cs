// Les 12 – Jouw eigen AI-agent
// Een echt taalmodel (Ollama, lokaal op je laptop) = het brein.  Tools = de handen.  Session = het geheugen.
// GEGEVEN: in dit bestand pas je enkel de gemarkeerde regels aan (BLOK 2, 3, 4 en 5).

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;

Console.OutputEncoding = System.Text.Encoding.UTF8;   // voor 🔧 en ✋

var endpoint = Environment.GetEnvironmentVariable("OLLAMA_ENDPOINT") ?? "http://localhost:11434";
var model = Environment.GetEnvironmentVariable("OLLAMA_MODEL_NAME") ?? "qwen3:4b";

const string instructies =
    "Je bent een filmadviseur. Antwoord altijd kort, in het Nederlands. " +
    "Gebruik de tools om te weten wie wat al zag en hoe hoog een film voorspeld wordt. " +
    "Verzin nooit zelf ratings.";

// 1. Het brein (het taalmodel) en de handen (de tools)
AIAgent agent = new OllamaApiClient(new Uri(endpoint), model)
    .AsAIAgent(
        instructions: instructies,
        name: "FilmAgent",
        tools: [
            AIFunctionFactory.Create(FilmTools.GetCatalogus),
            AIFunctionFactory.Create(FilmTools.GetFilmHistoriek),
            AIFunctionFactory.Create(FilmTools.VoorspelRating),
            AIFunctionFactory.Create(WeerTools.GetVoorspelling),
            // BLOK 2: haal de // weg om je dobbelsteen aan de agent te geven
            // AIFunctionFactory.Create(MijnTools.GooiDobbelsteen),
            // BLOK 3: idem voor het controlepunt
            // AIFunctionFactory.Create(MijnTools.BoekFilm),
        ]);

// 2. Hetzelfde model zonder tools: om te zien dat een LLM zelf niets 'doet'
AIAgent zonderTools = new OllamaApiClient(new Uri(endpoint), model)
    .AsAIAgent(instructions: instructies, name: "ZonderTools");

// 2b. BLOK 5: een tweede agent met eigen tools, eigen opdracht en eigen geheugen: de kerstkado-agent
AIAgent kadoAgent = new OllamaApiClient(new Uri(endpoint), model)
    .AsAIAgent(
        instructions: "Je bent een kerstkado-adviseur voor één gezin. Antwoord kort, in het Nederlands. " +
                      "Gebruik GetFamilie om te weten wie waarvan houdt en ZoekCadeau om cadeaus te vinden. " +
                      "Verzin nooit zelf cadeaus of prijzen. Bestel enkel met BestelCadeau.",
        name: "KadoAgent",
        tools: [
            AIFunctionFactory.Create(KadoTools.GetFamilie),
            AIFunctionFactory.Create(KadoTools.GetBudgetOver),
            // BLOK 5a: haal de // weg om ZoekCadeau aan de kerstagent te geven
            // AIFunctionFactory.Create(KadoTools.ZoekCadeau),
            // BLOK 5b: idem voor het controlepunt
            // AIFunctionFactory.Create(KadoTools.BestelCadeau),
        ]);
AgentSession kadoSession = await kadoAgent.CreateSessionAsync();

// 3. Het geheugen: een session onthoudt wat er eerder gezegd werd ("Ik ben Yusuf")
AgentSession session = await agent.CreateSessionAsync();

Console.WriteLine($"FilmAgent met model {model} op {endpoint}");
Console.WriteLine("Probeer bijvoorbeeld:");
Console.WriteLine("  Ik ben Yusuf. Welke film moet ik vanavond kijken?");
Console.WriteLine("  zonder: Ik ben Yusuf. Welke film moet ik vanavond kijken?");
Console.WriteLine("  Wat wordt het weer morgen in Gent?");
Console.WriteLine("Blok 5: begin je vraag met 'kado:' voor de kerstkado-agent, bv.");
Console.WriteLine("  kado: Wat kan ik aan Lotte geven voor maximaal 30 euro?");
Console.WriteLine("Typ 'stop' om te stoppen.\n");

while (true)
{
    Console.Write("> ");
    string? vraag = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(vraag)) continue;
    if (vraag.Trim().Equals("stop", StringComparison.OrdinalIgnoreCase)) break;

    bool metTools = !vraag.StartsWith("zonder:", StringComparison.OrdinalIgnoreCase);
    bool kado = vraag.StartsWith("kado:", StringComparison.OrdinalIgnoreCase);
    string tekst = metTools ? vraag : vraag["zonder:".Length..].Trim();
    if (kado) tekst = vraag["kado:".Length..].Trim();

    try
    {
        // 4. De agent beslist zelf of en welke tools hij nodig heeft (de gele 🔧-regels)
        //    BLOK 4, experiment 1: haal ", session" weg en kijk wat er met het geheugen gebeurt
        var antwoord = await (kado ? kadoAgent.RunAsync(tekst, kadoSession)
                            : metTools ? agent.RunAsync(tekst, session) : zonderTools.RunAsync(tekst));
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"\n{(kado ? "KadoAgent" : metTools ? "FilmAgent" : "Zonder tools")}: {antwoord}\n");
        Console.ResetColor();
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Fout: {ex.Message}");
        Console.WriteLine("Draait Ollama? Test met: ollama run " + model + " \"hallo\"");
        Console.ResetColor();
    }
}
