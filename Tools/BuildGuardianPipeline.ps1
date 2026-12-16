param(
    [string]$BlenderPath = "C:\Users\Eduardo\Documents\Codex\2026-12-09\que\work\BlenderPortable\blender-5.3.1-windows-x64\blender.exe",
    [string]$UnityPath = "C:\Program Files\Unity\Hub\Editor\2021.1.21f1\Editor\Unity.exe"
)

$ErrorActionPreference = "Stop"
$projectRoot = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$workspaceRoot = (Resolve-Path (Join-Path $projectRoot "..\..")).Path
$logRoot = Join-Path $workspaceRoot "work\nacar-guardian-pipeline"
$null = New-Item -ItemType Directory -Path $logRoot -Force
if (-not (Test-Path -LiteralPath $BlenderPath)) { throw "Blender não encontrado: $BlenderPath" }
if (-not (Test-Path -LiteralPath $UnityPath)) { throw "Unity não encontrado: $UnityPath" }

$blenderLog = Join-Path $logRoot "guardian-blender.log"
$blenderError = Join-Path $logRoot "guardian-blender-error.log"
$unityLog = Join-Path $logRoot "guardian-unity.log"
$unityStdout = Join-Path $logRoot "guardian-unity-stdout.log"
$unityStderr = Join-Path $logRoot "guardian-unity-stderr.log"

$blender = Start-Process -FilePath $BlenderPath `
    -ArgumentList @("--background", "--python", "Tools/GenerateSalineGuardianRigged.py") `
    -WorkingDirectory $projectRoot -WindowStyle Hidden -PassThru -Wait `
    -RedirectStandardOutput $blenderLog -RedirectStandardError $blenderError
if ($blender.ExitCode -ne 0) { throw "Blender falhou ($($blender.ExitCode)). Consulte $blenderLog e $blenderError" }

$unity = Start-Process -FilePath $UnityPath `
    -ArgumentList @("-batchmode", "-quit", "-projectPath", $projectRoot, "-executeMethod", "NacarEshiraAssetSetup.BuildSalineGuardianPipelineFromCommandLine", "-logFile", $unityLog) `
    -WorkingDirectory $projectRoot -WindowStyle Hidden -PassThru -Wait `
    -RedirectStandardOutput $unityStdout -RedirectStandardError $unityStderr
if ($unity.ExitCode -ne 0) { throw "Unity falhou ($($unity.ExitCode)). Consulte $unityLog, $unityStdout e $unityStderr" }

$unityText = Get-Content -LiteralPath $unityLog -Raw
$deformationMatch = [regex]::Match($unityText, "SALINE_GUARDIAN_ATTACK_STATE True(?: state=(?:True|False))? deformationMean=(?<value>[0-9]+(?:[.,][0-9]+)?(?:[eE][+-]?[0-9]+)?)")
$deformation = if ($deformationMatch.Success) { [double]::Parse($deformationMatch.Groups["value"].Value.Replace(',', '.'), [cultureinfo]::InvariantCulture) } else { 0.0 }
$validation = [regex]::Match($unityText, "Conteúdo validado: (?<heroes>\d+) navegantes e (?<regions>\d+) regiões de campanha")
if ($unityText -notmatch "SALINE_GUARDIAN_PIPELINE_COMPLETE" -or
    -not $validation.Success -or [int]$validation.Groups["heroes"].Value -lt 18 -or
    [int]$validation.Groups["regions"].Value -lt 4 -or
    $unityText -notmatch "Regional 3D arena previews written" -or
    -not $deformationMatch.Success -or $deformation -le 0.0001) {
    throw "Pipeline terminou sem confirmar rig, ataque animado e validação de elenco/regiões. Consulte $unityLog"
}

Write-Output "Pipeline do Guardião de Sal concluído: FBX, rig, Idle/Attack, prefab e prévias verificados."
Write-Output "Prévia: work/ArtProof/RegionalArenas/nacar-arena-enemy-3d-preview.png"
Write-Output "Logs: $logRoot"
