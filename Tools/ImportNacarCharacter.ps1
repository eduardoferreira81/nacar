[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidatePattern('^[A-Z][A-Za-z0-9]*$')][string]$Name,
    [Parameter(Mandatory)][ValidatePattern('^[a-z0-9]+(-[a-z0-9]+)*$')][string]$FileName,
    [Parameter(Mandatory)][ValidateSet('Attack','Cast','Guard')][string]$Action,
    [switch]$ValidateOnly,
    [string]$UnityPath = 'C:\Program Files\Unity\Hub\Editor\2021.1.21f1\Editor\Unity.exe'
)
$ErrorActionPreference = 'Stop'
$project = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
if (-not (Test-Path -LiteralPath $UnityPath -PathType Leaf)) { throw "Unity ausente: $UnityPath" }
$modelFolder = Join-Path $project 'Assets/Resources/Characters/Models'
$fbx = Join-Path $modelFolder "$FileName-rigged-v01.fbx"
if (-not (Test-Path -LiteralPath $fbx -PathType Leaf) -or (Get-Item -LiteralPath $fbx).Length -eq 0) {
    throw "FBX ausente ou vazio: $fbx"
}
if (-not $ValidateOnly) {
    foreach ($existing in @("$Name.controller", "${Name}Rigged.prefab")) {
        if (Test-Path -LiteralPath (Join-Path $modelFolder $existing)) {
            throw "Recurso existente: $existing. Para verificar use -ValidateOnly."
        }
    }
}
$logFolder = Join-Path $project 'Library/NacarPipeline'
$null = New-Item -ItemType Directory -Path $logFolder -Force
$log = Join-Path $logFolder ("{0}-{1}.log" -f $Name, [guid]::NewGuid().ToString('N'))
$arguments = @('-batchmode','-projectPath',('"' + $project + '"'),
    '-executeMethod','NacarEshiraAssetSetup.PrepareNamedFromCommandLine',
    '-nacarName',$Name,'-nacarFile',$FileName,'-nacarAction',$Action,
    '-logFile',('"' + $log + '"'))
if ($ValidateOnly) { $arguments += '-nacarValidateOnly' }
$process = Start-Process -FilePath $UnityPath -ArgumentList $arguments -WorkingDirectory $project -WindowStyle Hidden -Wait -PassThru
if ($process.ExitCode -ne 0 -or -not (Test-Path -LiteralPath $log)) {
    throw "Unity falhou ($($process.ExitCode)). Log: $log"
}
if (-not (Select-String -LiteralPath $log -SimpleMatch "NACAR_NAMED_PIPELINE_COMPLETE $Name" -Quiet)) {
    throw "Unity não confirmou a conclusão. Log: $log"
}
Write-Output "Personagem $Name processado e validado. Log: $log"
