# Les 12 – Jouw eigen AI-agent

Een echt taalmodel draait lokaal op je laptop (Ollama). Jij geeft het handen (tools), een controlepunt en een geheugen.

## Voor de les (eenmalig, thuis)
1. Installeer Ollama: https://ollama.com
2. Download het model (± 2,5 GB, niet op het netwerk van school):
   ```
   ollama pull qwen3:4b
   ```
3. Test: `ollama run qwen3:4b "Hallo, wie ben jij?"` — krijg je antwoord, dan werkt het.
4. Controleer .NET: `dotnet --version`

## In de les
Open een terminal in deze map en voeg de pakketten toe (Windows: dubbelklik `setup.cmd`):
```
dotnet add package OllamaSharp
dotnet add package Microsoft.Agents.AI --prerelease
dotnet build
dotnet run
```
Typ een vraag na `>`. Met `stop` sluit je af. Ollama moet op de achtergrond draaien (icoon in je taakbalk of menubalk).

## De blokken
| Blok | Bestand | Wat |
|---|---|---|
| 1 Praat met je agent | niets aanpassen | stel vragen, kijk naar de gele 🔧-regels (de JSON van function calling) |
| 2 Jouw eigen tool | `MijnTools.cs` + 1 regel in `Program.cs` | schrijf `GooiDobbelsteen` en geef hem aan de agent |
| 3 Het controlepunt | `MijnTools.cs` + 1 regel in `Program.cs` | `BoekFilm` vraagt eerst "Mag dat? (j/n)" aan de mens |
| 4 Experimenteer | `Program.cs`, `WeerTools.cs`, `FilmTools.cs` | geheugen weg, een vage beschrijving, een API die faalt, een rem |
| 5 Kerstkado-agent | `KadoTools.cs` + 2 regels in `Program.cs` | schrijf `ZoekCadeau` en `BestelCadeau` (met ✋). Praat ermee via `kado: …` |

## Problemen?
| Probleem | Oplossing |
|---|---|
| `Connection refused` | Ollama draait niet: start Ollama en probeer opnieuw |
| Geen gele 🔧-regels | Het model koos geen tool. Vraag explicieter ("Gebruik de tools…") |
| Een LLM antwoordt elke keer een beetje anders | Normaal (temperatuur, les 11) |
| `<think>…</think>` in het antwoord | Dat is het "redeneren" van qwen3. Laat het staan |
| De build faalt op `AsAIAgent` of `CreateSessionAsync` | Pakketten zijn bijgewerkt. Zie learn.microsoft.com/agent-framework |
