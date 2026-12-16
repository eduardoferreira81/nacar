[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$ReferenceImage,
    [Parameter(Mandatory)][string]$OutputDirectory,
    [Parameter(Mandatory)][string]$TripoDirectory,
    [Parameter(Mandatory)][string]$PythonPath,
    [Parameter(Mandatory)][string]$ModelDirectory,
    [ValidateSet('cpu','cuda:0')][string]$Device='cuda:0',
    [ValidateRange(128,512)][int]$Resolution=256
)
$ErrorActionPreference='Stop'
$reference=(Resolve-Path -LiteralPath $ReferenceImage).Path
$run=(Resolve-Path -LiteralPath (Join-Path $TripoDirectory 'run.py')).Path
$python=(Resolve-Path -LiteralPath $PythonPath).Path
$model=(Resolve-Path -LiteralPath $ModelDirectory).Path
foreach($file in @('config.yaml','model.ckpt')) {
    if(-not (Test-Path -LiteralPath (Join-Path $model $file) -PathType Leaf)) { throw "Modelo incompleto: $file" }
}
$out=[IO.Path]::GetFullPath($OutputDirectory)
if(Test-Path -LiteralPath $out) { throw "Use uma pasta de saída nova: $out" }
$null=New-Item -ItemType Directory -Path (Join-Path $out '0') -Force
$previousDevice=$env:CUDA_VISIBLE_DEVICES
$previousOffline=$env:HF_HUB_OFFLINE
$previousTransformers=$env:TRANSFORMERS_OFFLINE
try {
    $env:CUDA_VISIBLE_DEVICES=if($Device -eq 'cpu') { '-1' } else { '0' }
    $env:HF_HUB_OFFLINE='1'
    $env:TRANSFORMERS_OFFLINE='1'
    $arguments=@('-u',('"'+$run+'"'),('"'+$reference+'"'),'--device',$Device,
        '--pretrained-model-name-or-path',('"'+$model+'"'),'--no-remove-bg',
        '--mc-resolution',"$Resolution",'--bake-texture','--texture-resolution','1024',
        '--output-dir',('"'+$out+'"'))
    $params=@{FilePath=$python; ArgumentList=$arguments; WindowStyle='Hidden'; Wait=$true; PassThru=$true
        RedirectStandardOutput=(Join-Path $out 'stdout.log'); RedirectStandardError=(Join-Path $out 'stderr.log')}
    $process=Start-Process @params
    if($process.ExitCode -ne 0) { throw "TripoSR falhou. Consulte $out/stderr.log" }
    foreach($file in @('mesh.obj','texture.png')) {
        $path=Join-Path $out "0/$file"
        if(-not (Test-Path -LiteralPath $path -PathType Leaf) -or (Get-Item -LiteralPath $path).Length -eq 0) {
            throw "Exportação incompleta: $path"
        }
    }
    Write-Output "Estudo exportado em $out/0. Revisão visual e rig ainda necessários."
} finally {
    $env:CUDA_VISIBLE_DEVICES=$previousDevice
    $env:HF_HUB_OFFLINE=$previousOffline
    $env:TRANSFORMERS_OFFLINE=$previousTransformers
}
