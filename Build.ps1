$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.7.0f1\Editor\Unity.exe'
$process = Start-Process -FilePath $unity -WindowStyle Hidden -Wait -PassThru -ArgumentList "-batchmode -nographics -quit -projectPath `"$PSScriptRoot`" -buildTarget WebGL -executeMethod Export.Game -logFile `"$PSScriptRoot\game.log`""
if ($process.ExitCode -ne 0) { throw 'Build failed. See game.log' }
Copy-Item Design/OFL.txt Web/OFL.txt -Force
Compress-Archive -Path Web/* -DestinationPath IT-Magnate-WebGL.zip -Force
