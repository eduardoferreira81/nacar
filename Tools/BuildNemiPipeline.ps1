param(
    [string]$BlenderPath = "C:\Users\Eduardo\Documents\Codex\2026-12-09\que\work\BlenderPortable\blender-5.3.1-windows-x64\blender.exe",
    [string]$UnityPath = "C:\Program Files\Unity\Hub\Editor\2021.1.21f1\Editor\Unity.exe"
)

$ErrorActionPreference = "Stop"
$projectRoot = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$workspaceRoot = (Resolve-Path (Join-Path $projectRoot "..\..")).Path
$logRoot = Join-Path $workspaceRoot "work\nacar-nemi-pipeline"
$null = New-Item -ItemType Directory -Path $logRoot -Force
if (-not (Test-Path -LiteralPath $BlenderPath)) { throw "Blender não encontrado: $BlenderPath" }
if (-not (Test-Path -LiteralPath $UnityPath)) { throw "Unity não encontrado: $UnityPath" }

$blenderLog = Join-Path $logRoot "nemi-blender.log"
$blenderError = Join-Path $logRoot "nemi-blender-error.log"
$unityLog = Join-Path $logRoot "nemi-unity.log"
$unityStdout = Join-Path $logRoot "nemi-unity-stdout.log"
$unityStderr = Join-Path $logRoot "nemi-unity-stderr.log"

$blender = Start-Process -FilePath $BlenderPath `
    -ArgumentList @("--background", "--python", "Tools/GenerateNemiRigged.py") `
    -WorkingDirectory $projectRoot -WindowStyle Hidden -PassThru -Wait `
    -RedirectStandardOutput $blenderLog -RedirectStandardError $blenderError
if ($blender.ExitCode -ne 0) { throw "Blender falhou ($($blender.ExitCode)). Consulte $blenderLog e $blenderError" }

$unity = Start-Process -FilePath $UnityPath `
    -ArgumentList @("-batchmode", "-quit", "-projectPath", $projectRoot, "-executeMethod", "NacarEshiraAssetSetup.BuildNemiPipelineFromCommandLine", "-logFile", $unityLog) `
    -WorkingDirectory $projectRoot -WindowStyle Hidden -PassThru -Wait `
    -RedirectStandardOutput $unityStdout -RedirectStandardError $unityStderr
if ($unity.ExitCode -ne 0) { throw "Unity falhou ($($unity.ExitCode)). Consulte $unityLog, $unityStdout e $unityStderr" }

$unityText = Get-Content -LiteralPath $unityLog -Raw
$deformationMatch = [regex]::Match($unityText, "NEMI_CAST_BAKE deformationMean=(?<value>[0-9]+(?:[.,][0-9]+)?(?:[eE][+-]?[0-9]+)?)")
$deformation = if ($deformationMatch.Success) { [double]::Parse($deformationMatch.Groups["value"].Value.Replace(',', '.'), [cultureinfo]::InvariantCulture) } else { 0.0 }
if ($unityText -notmatch "NEMI_PIPELINE_COMPLETE" -or
    $unityText -notmatch "Conteúdo validado: 15 navegantes e 4 regiões" -or
    $unityText -notmatch "Regional 3D arena previews written" -or
    -not $deformationMatch.Success -or $deformation -le 0.0001) {
    throw "Pipeline terminou sem confirmar FBX, rig, animação, prévias e validação. Consulte $unityLog"
}

Write-Output "Pipeline de Nemi concluído: modelo 3D original, rig, Idle/Cast, prefab e controlador gerados; elenco e regiões validados."
Write-Output "Prévia: work/ArtProof/RegionalArenas/nacar-arena-nemi-rigged-preview.png"
Write-Output "Logs: $logRoot"
