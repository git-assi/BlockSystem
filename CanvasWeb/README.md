# CanvasWeb: Browser-UI für CanvasTest

Zusätzliches Blazor-WebAssembly-Projekt (.NET 10), das **die vorhandene BlockSystemLib** verwendet. Keine Datenbank, keine API und kein Server zur Laufzeit.

## Einbau in die bestehende Solution
1. Den Ordner `CanvasWeb` **neben** `CanvasTest` und `BlockSystemLib` ablegen.
2. In Visual Studio: Solution > Add > Existing Project > `CanvasWeb/CanvasWeb.csproj`.
3. `CanvasWeb` als Startprojekt auswählen, mit F5 starten. .NET 10 SDK und WebAssembly-Workload erforderlich.
4. Alternativ: `dotnet run --project CanvasWeb/CanvasWeb.csproj` aus dem Solution-Verzeichnis.

## Funktionen
- Identische Streckenerzeugung über `ExampleStreckenFactory.CreateExampleStrecke3in1()`.
- Die drei Züge RB80, Güterzeug und S 07 mit denselben Zielen/Prioritäten wie CanvasTest.
- Tick alle 500 ms, pausierbar, plus Einzelschritt.
- Automatische Blockpositionen, acht Verbindungsrichtungen, Endmarkierungen, Belegungsfarbe, Zug-Emoji, Zugname und Spiegelung gemäß WPF-Code.
- Scrollbares Gleisbild, ausschließlich clientseitig.

## GitHub Pages
`dotnet publish CanvasWeb/CanvasWeb.csproj -c Release -o publish`
Die statischen Dateien liegen anschließend unter `publish/wwwroot`. Für eine Projektseite `https://USER.github.io/REPO/` muss `wwwroot/index.html` vor dem Publish `<base href="/REPO/" />` verwenden. Den Inhalt von `publish/wwwroot` nach GitHub Pages deployen; `.nojekyll` beilegen (siehe mitgelieferte Datei). Für eine Root-Domain bleibt `<base href="/" />` korrekt.

## Hinweise
- Dieses Paket enthält **nur das neue Projekt**. `BlockSystemLib` muss aus deiner ursprünglichen Solution daneben liegen.
- Die bisherige `CanvasTest`-Logik ist bewusst nachgebildet, nicht verändert. Ein gemeinsamer Simulations-Service für WPF und Web wäre ein späteres Refactoring.
- Das originale `CanvasTest` zeichnet ein Emoji statt eines Bildassets; dieses Projekt übernimmt das. Für PNG-Züge lässt sich `TrackTile.razor` erweitern.
- In dieser Umgebung konnte kein .NET-Build durchgeführt werden; bitte einmal in Visual Studio kompilieren.
