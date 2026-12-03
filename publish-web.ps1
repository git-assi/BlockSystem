$project = "CanvasWeb/CanvasWeb.csproj"
$publish = "publish-temp"
$target = "docs"

# Alte Dateien entfernen
if (Test-Path $publish) {
    Remove-Item $publish -Recurse -Force
}

if (Test-Path $target) {
    Remove-Item $target -Recurse -Force
}

# Blazor veröffentlichen
dotnet publish $project -c Release -o $publish

if ($LASTEXITCODE -ne 0) {
    throw "Publish fehlgeschlagen"
}

# Fertige Website nach docs kopieren
Copy-Item "$publish/wwwroot" $target -Recurse

# GitHub Pages: Jekyll deaktivieren
New-Item "$target/.nojekyll" -ItemType File -Force

# Temporäre Dateien entfernen
Remove-Item $publish -Recurse -Force