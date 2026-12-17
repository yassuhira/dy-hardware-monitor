# Gera o pacote portátil do DY Hardware Monitor (Windows x64, sem instalar).
# Uso, na raiz do repositório:  powershell -ExecutionPolicy Bypass -File scripts\publicar-portatil.ps1
$ErrorActionPreference = "Stop"
$saida = "artifacts\DY-Hardware-Monitor-portatil"
dotnet publish src\DYHardwareMonitor.App -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=false -o $saida
Compress-Archive -Path "$saida\*" -DestinationPath "artifacts\DY-Hardware-Monitor-portatil.zip" -Force
Write-Host "Pacote gerado em artifacts\DY-Hardware-Monitor-portatil.zip"
Write-Host "Extraia em qualquer pasta e abra DYHardwareMonitor.exe. Para temperatura de CPU, execute como administrador."
