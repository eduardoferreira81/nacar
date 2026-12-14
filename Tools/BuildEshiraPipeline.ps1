param(
    [string]$BlenderPath = "",
    [string]$UnityPath = "C:\Program Files\Unity\Hub\Editor\2021.1.21f1\Editor\Unity.exe"
)

$ErrorActionPreference = "Stop"
$projectRoot = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$workspaceRoot = (Resolve-Path (Join-Path $projectRoot "..\..")).Path
$workRoot = Join-Path $workspaceRoot "work"
$logRoot = Join-Path $workRoot "nacar-character-pipeline"
$null = New-Item -ItemType Directory -Path $logRoot -Force

if ([string]::IsNullOrWhiteSpace($BlenderPath)) {
    $BlenderPath = Join-Path $workRoot "BlenderPortable\blender-5.3.1-windows-x64\blender.exe"
}
if (-not (Test-Path -LiteralPath $BlenderPath)) { throw "Blender não encontrado: $BlenderPath" }
if (-not (Test-Path -LiteralPath $UnityPath)) { throw "Unity não encontrado: $UnityPath" }

$blenderLog = Join-Path $logRoot "eshira-blender.log"
$blenderError = Join-Path $logRoot "eshira-blender-error.log"
$unityLog = Join-Path $logRoot "eshira-unity.log"
$unityStdout = Join-Path $logRoot "eshira-unity-stdout.log"
$unityStderr = Join-Path $logRoot "eshira-unity-stderr.log"

$blender = Start-Process -FilePath $BlenderPath `
    -ArgumentList @("--background", "--python", "Tools/GenerateEshiraRigged.py") `
    -WorkingDirectory $projectRoot -WindowStyle Hidden -PassThru -Wait `
    -RedirectStandardOutput $blenderLog -RedirectStandardError $blenderError
if ($blender.ExitCode -ne 0) { throw "Blender falhou ($($blender.ExitCode)). Consulte $blenderLog e $blenderError" }

$unity = Start-Process -FilePath $UnityPath `
    -ArgumentList @("-batchmode", "-quit", "-projectPath", $projectRoot, "-executeMethod", "NacarEshiraAssetSetup.BuildEshiraPipelineFromCommandLine", "-logFile", $unityLog) `
    -WorkingDirectory $projectRoot -WindowStyle Hidden -PassThru -Wait `
    -RedirectStandardOutput $unityStdout -RedirectStandardError $unityStderr
if ($unity.ExitCode -ne 0) { throw "Unity falhou ($($unity.ExitCode)). Consulte $unityLog, $unityStdout e $unityStderr" }

$unityText = Get-Content -LiteralPath $unityLog -Raw
$validation = [regex]::Match($unityText, "Conteúdo validado: (?<heroes>\d+) navegantes e (?<regions>\d+) regiões")
if ($unityText -notmatch "ESHIRA_PIPELINE_COMPLETE" -or -not $validation.Success -or [int]$validation.Groups["heroes"].Value -lt 1 -or [int]$validation.Groups["regions"].Value -lt 1 -or $unityText -notmatch "Regional 3D arena previews written") {
    throw "Pipeline terminou sem confirmar geração, prévias e validação. Consulte $unityLog"
}

Write-Output "Pipeline da Eshira concluído: FBX/fonte Blender atualizados, prefab importado, prévias renderizadas e conteúdo validado."
Write-Output "Logs: $logRoot"
