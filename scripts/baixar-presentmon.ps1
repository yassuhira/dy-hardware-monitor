# Baixa o PresentMon oficial (Intel, código aberto) para a pasta tools,
# habilitando FPS, frametime e 1% low no DY Hardware Monitor.
# Uso, na raiz do repositório:  powershell -ExecutionPolicy Bypass -File scripts\baixar-presentmon.ps1
$ErrorActionPreference = "Stop"
$release = Invoke-RestMethod "https://api.github.com/repos/GameTechDev/PresentMon/releases/latest" `
  -Headers @{ "User-Agent" = "DY-Hardware-Monitor" }
$asset = $release.assets | Where-Object { $_.name -match "PresentMon-.*-x64\.exe$" } | Select-Object -First 1
if (-not $asset) { throw "Nenhum executável x64 encontrado na release $($release.tag_name)." }
New-Item -ItemType Directory -Force tools | Out-Null
Invoke-WebRequest $asset.browser_download_url -OutFile "tools\PresentMon.exe"
Write-Host "PresentMon $($release.tag_name) salvo em tools\PresentMon.exe"
Write-Host "Abra o DY Hardware Monitor como administrador e entre em um jogo para ver o FPS."
