@echo off
REM Eenmalig: voegt de twee NuGet-pakketten toe (nieuwste versie) en bouwt het project.
dotnet add package OllamaSharp
dotnet add package Microsoft.Agents.AI --prerelease
dotnet build
echo.
echo Klaar. Start de agent met:  dotnet run
pause
