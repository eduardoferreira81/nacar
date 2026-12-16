param(
    [string]$Unity = "C:/Program Files/Unity/Hub/Editor/2021.1.21f1/Editor/Unity.exe",
    [string]$LogDirectory = (Join-Path $PSScriptRoot "../../work/vertical-slice-checks")
)
$ErrorActionPreference="Stop"
$project=(Resolve-Path (Join-Path $PSScriptRoot "..")).Path
New-Item -ItemType Directory -Force $LogDirectory | Out-Null
$LogDirectory=(Resolve-Path $LogDirectory).Path
$checks=@(
    "NacarCombatChecks.RunFromCommandLine",
    "NacarCheckpointChecks.RunFromCommandLine",
    "NacarLifecycleChecks.RunFromCommandLine",
    "NacarTrainingChecks.RunFromCommandLine",
    "NacarEquipmentChecks.RunFromCommandLine",
    "NacarRecruitExchangeChecks.RunFromCommandLine",
    "NacarFragmentHuntChecks.RunFromCommandLine",
    "NacarTravelChecks.RunFromCommandLine",
    "NacarRepresentativeBattleChecks.Run"
)
foreach($check in $checks) {
    $log=Join-Path $LogDirectory ($check+".log")
    $p=Start-Process $Unity -ArgumentList @("-batchmode","-nographics","-quit","-projectPath",('"' + $project + '"'),"-executeMethod",$check,"-logFile",('"' + $log + '"')) -WindowStyle Hidden -PassThru -Wait
    if($p.ExitCode -ne 0) { throw "$check falhou com código $($p.ExitCode). Consulte $log" }
    Write-Output "$check passou"
}
