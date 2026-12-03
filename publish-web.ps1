$ErrorActionPreference = "Stop"

# Immer im Verzeichnis des Skripts arbeiten
Set-Location $PSScriptRoot

$project = "CanvasWeb/CanvasWeb.csproj"
$publish = "publish-temp"
$target = "docs"

Write-Host "Veröffentliche CanvasWeb..." -ForegroundColor Cyan

# Alte Dateien entfernen
if (Test-Path $publish) {
    Remove-Item $publish -Recurse -Force
}

# Blazor veröffentlichen
dotnet publish $project -c Release -o $publish

if ($LASTEXITCODE -ne 0) {
    throw "Publish fehlgeschlagen!"
}

# Alten docs-Ordner entfernen
if (Test-Path $target) {
    Remove-Item $target -Recurse -Force
}

# Website kopieren
Copy-Item "$publish/wwwroot" $target -Recurse

# GitHub Pages: Jekyll deaktivieren
New-Item "$target/.nojekyll" -ItemType File -Force | Out-Null

# Temporäre Dateien entfernen
Remove-Item $publish -Recurse -Force

Write-Host "Publish erfolgreich!" -ForegroundColor Green

# Git-Änderungen hinzufügen
git add -- docs/

if ($LASTEXITCODE -ne 0) {
    throw "Git add fehlgeschlagen!"
}

# Prüfen, ob Änderungen vorhanden sind
git diff --cached --quiet -- docs/

if ($LASTEXITCODE -eq 0) {
    Write-Host "Keine Änderungen vorhanden." -ForegroundColor Yellow
    exit 0
}

if ($LASTEXITCODE -ne 1) {
    throw "Git-Prüfung fehlgeschlagen!"
}

# Commit erstellen
$timestamp = Get-Date -Format "yyyy-MM-dd HH:mm"

git commit -m "Deploy CanvasWeb $timestamp"

if ($LASTEXITCODE -ne 0) {
    throw "Git commit fehlgeschlagen!"
}

# Nach GitHub pushen
Write-Host "Pushe nach GitHub..." -ForegroundColor Cyan

git push origin master

if ($LASTEXITCODE -ne 0) {
    throw "Git push fehlgeschlagen!"
}

Write-Host "Deployment erfolgreich!" -ForegroundColor Green