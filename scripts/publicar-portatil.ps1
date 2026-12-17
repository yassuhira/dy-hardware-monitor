# Gera o pacote portátil do DY Hardware Monitor (Windows x64, sem instalar).
# Uso, na raiz do repositório:  powershell -ExecutionPolicy Bypass -File scripts\publicar-portatil.ps1
$ErrorActionPreference = "Stop"
$saida = "artifacts\DY-Hardware-Monitor-portatil"
dotnet publish src\DYHardwareMonitor.App -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o $saida
Compress-Archive -Path "$saida\*" -DestinationPath "artifacts\DY-Hardware-Monitor-portatil.zip" -Force
Write-Host "Pacote gerado em artifacts\DY-Hardware-Monitor-portatil.zip"
Write-Host "O resultado e um unico DYHardwareMonitor.exe: copie para onde quiser e abra. Para temperatura de CPU, execute como administrador."
