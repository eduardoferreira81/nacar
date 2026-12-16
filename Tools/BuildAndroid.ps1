param(
    [string]$UnityPath = "C:\Program Files\Unity\Hub\Editor\2021.1.21f1\Editor\Unity.exe",
    [string]$TrustStorePath = "",
    [string]$ExportDirectory = "",
    [switch]$AppBundle
)

$ErrorActionPreference = "Stop"
$projectRoot = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$workspaceRoot = (Resolve-Path (Join-Path $projectRoot "..\..")).Path
$gradleProject = Join-Path $projectRoot "Builds\Android\NacarEcos-Gradle"
if (-not [string]::IsNullOrWhiteSpace($ExportDirectory)) {
    $gradleProject = [System.IO.Path]::GetFullPath($ExportDirectory)
}
$apkOutput = Join-Path $projectRoot "Builds\Android\NacarEcos.apk"
$logRoot = Join-Path $workspaceRoot "work"
$unityLog = Join-Path $logRoot "build-android-export.log"
if (-not (Test-Path -LiteralPath $UnityPath)) { throw "Unity não encontrado: $UnityPath" }
$unityRoot = Split-Path -Parent $UnityPath
$androidRoot = Join-Path $unityRoot "Data\PlaybackEngines\AndroidPlayer"
$javaPath = Join-Path $androidRoot "OpenJDK\bin\java.exe"
if (-not (Test-Path -LiteralPath $javaPath)) { $javaPath = "C:\Program Files\Java\jdk1.8.0_151\bin\java.exe" }
if (-not (Test-Path -LiteralPath $javaPath)) { throw "Java 8 não encontrado: $javaPath" }
$javaHomeForUnity = Split-Path -Parent (Split-Path -Parent $javaPath)
if ([string]::IsNullOrWhiteSpace($TrustStorePath)) {
    $localTrustStore = Join-Path $PSScriptRoot "..\..\..\work\java8-avast-truststore"
    if (Test-Path -LiteralPath $localTrustStore) { $TrustStorePath = $localTrustStore }
}
elseif (-not (Test-Path -LiteralPath $TrustStorePath)) {
    throw "Truststore local não encontrada: $TrustStorePath"
}
$trustStoreForJava = $null
if (-not [string]::IsNullOrWhiteSpace($TrustStorePath)) {
    $trustStoreForJava = (Resolve-Path $TrustStorePath).Path.Replace("\", "/")
}
if ($trustStoreForJava) {
    $localJavaHome = Join-Path $logRoot "unity-jdk8-nacar"
    $localJavaExe = Join-Path $localJavaHome "bin\java.exe"
    if (-not (Test-Path -LiteralPath $localJavaExe)) {
        New-Item -ItemType Directory -Force -Path $localJavaHome | Out-Null
        & robocopy $javaHomeForUnity $localJavaHome /E /COPY:DAT /R:1 /W:1 /NFL /NDL /NJH /NJS /NP *> $null
        if ($LASTEXITCODE -ge 8) { throw "Não foi possível preparar a cópia local do Java 8 (robocopy $LASTEXITCODE)." }
    }
    $localCacerts = Join-Path $localJavaHome "jre\lib\security\cacerts"
    if (-not (Test-Path -LiteralPath $localCacerts)) { throw "cacerts não encontrado na cópia local do Java: $localCacerts" }
    Copy-Item -LiteralPath $TrustStorePath -Destination $localCacerts -Force
    $javaHomeForUnity = $localJavaHome
    $javaPath = $localJavaExe
}
New-Item -ItemType Directory -Force -Path $logRoot | Out-Null

$unityArguments = @(
    "-batchmode", "-quit", "-projectPath", $projectRoot,
    "-buildTarget", "Android",
    "-executeMethod", "NacarProjectSetup.BuildAndroid", "-logFile", $unityLog
)
$previousJavaToolOptions = $env:JAVA_TOOL_OPTIONS
$previousJavaHome = $env:JAVA_HOME
$previousNacarJavaHome = $env:NACAR_JAVA_HOME
$previousNacarExport = $env:NACAR_ANDROID_EXPORT
$env:NACAR_ANDROID_EXPORT = $gradleProject
$env:JAVA_HOME = $javaHomeForUnity
$env:NACAR_JAVA_HOME = $javaHomeForUnity
try {
    $unity = Start-Process -FilePath $UnityPath -ArgumentList $unityArguments -WindowStyle Hidden -PassThru
    $null = $unity.Handle
    $unity.WaitForExit()
} finally {
    $env:NACAR_ANDROID_EXPORT = $previousNacarExport
    if ($null -eq $previousJavaHome) {
        Remove-Item Env:JAVA_HOME -ErrorAction SilentlyContinue
    } else {
        $env:JAVA_HOME = $previousJavaHome
    }
    if ($null -eq $previousNacarJavaHome) {
        Remove-Item Env:NACAR_JAVA_HOME -ErrorAction SilentlyContinue
    } else {
        $env:NACAR_JAVA_HOME = $previousNacarJavaHome
    }
    if ($null -eq $previousJavaToolOptions) {
        Remove-Item Env:JAVA_TOOL_OPTIONS -ErrorAction SilentlyContinue
    } else {
        $env:JAVA_TOOL_OPTIONS = $previousJavaToolOptions
    }
}
if ($unity.ExitCode -ne 0) { throw "Unity encerrou com código $($unity.ExitCode). Consulte $unityLog" }
if (-not (Select-String -Path $unityLog -Pattern "build Android: Succeeded" -Encoding UTF8 -Quiet)) {
    throw "Unity não exportou o projeto Android. Consulte $unityLog"
}

$propertiesPath = Join-Path $gradleProject "gradle.properties"
if (-not (Test-Path -LiteralPath $propertiesPath)) { throw "Projeto Gradle não encontrado: $propertiesPath" }
$properties = [System.IO.File]::ReadAllText($propertiesPath)
$jvmArgs = "org.gradle.jvmargs=-Xmx4096M"
if ($trustStoreForJava) { $jvmArgs += " -Djavax.net.ssl.trustStore=$trustStoreForJava -Djavax.net.ssl.trustStorePassword=changeit" }
if ($properties -match "(?m)^org\.gradle\.jvmargs=.*$") {
    $properties = [System.Text.RegularExpressions.Regex]::Replace($properties, "(?m)^org\.gradle\.jvmargs=.*$", $jvmArgs)
} else {
    $properties = $properties.TrimEnd() + "`r`n" + $jvmArgs + "`r`n"
}
[System.IO.File]::WriteAllText($propertiesPath, $properties, [System.Text.UTF8Encoding]::new($false))

$gradleLauncher = Join-Path $androidRoot "Tools\gradle\lib\gradle-launcher-6.1.1.jar"
if (-not (Test-Path -LiteralPath $gradleLauncher)) { throw "Gradle não encontrado: $gradleLauncher" }
$gradleLog = Join-Path $logRoot "build-android-gradle.log"
$gradleArgs = @(
    "-Xmx4096m"
)
if ($trustStoreForJava) {
    $gradleArgs += "-Djavax.net.ssl.trustStore=$trustStoreForJava"
    $gradleArgs += "-Djavax.net.ssl.trustStorePassword=changeit"
}
$gradleTask = if ($AppBundle) { "bundleRelease" } else { "assembleRelease" }
$gradleArgs += @("-Dfile.encoding=UTF-8","-cp",$gradleLauncher,"org.gradle.launcher.GradleMain",$gradleTask,"--stacktrace")
Push-Location $gradleProject
try {
    # Native tools can write ordinary warnings to stderr. Capture both
    # streams without PowerShell treating those warnings as terminating errors.
    $quotedGradleArgs = $gradleArgs | ForEach-Object { '"' + $_ + '"' }
    $gradleProcess = Start-Process -FilePath $javaPath -ArgumentList $quotedGradleArgs -WindowStyle Hidden -PassThru -RedirectStandardOutput $gradleLog -RedirectStandardError "$gradleLog.err"
    $null = $gradleProcess.Handle
    $gradleProcess.WaitForExit()
    if ($gradleProcess.ExitCode -ne 0) { throw "Gradle encerrou com código $($gradleProcess.ExitCode). Consulte $gradleLog e $gradleLog.err" }
} finally {
    Pop-Location
}

if ($AppBundle) {
    $bundle = Join-Path $gradleProject "launcher\build\outputs\bundle\release\launcher-release.aab"
    if (-not (Test-Path -LiteralPath $bundle)) { throw "App Bundle não encontrado: $bundle" }
    $bundleOutput = Join-Path $projectRoot "Builds\Android\NacarEcos.aab"
    Copy-Item -LiteralPath $bundle -Destination $bundleOutput -Force
    Write-Output "App Bundle gerado: $bundleOutput"
    Write-Output "Antes de publicar, configure a assinatura de upload e valide o target SDK exigido pelo Google Play."
    return
}
$builtApk = Join-Path $gradleProject "launcher\build\outputs\apk\release\launcher-release.apk"
if (-not (Test-Path -LiteralPath $builtApk)) { throw "APK de saída não encontrado: $builtApk" }
Copy-Item -LiteralPath $builtApk -Destination $apkOutput -Force
$buildToolsRoot = Join-Path $androidRoot "SDK\build-tools"
$buildTools = Get-ChildItem -LiteralPath $buildToolsRoot -Directory |
    Where-Object { Test-Path -LiteralPath (Join-Path $_.FullName "apksigner.bat") } |
    Sort-Object { try { [version]$_.Name } catch { [version]"0.0" } } -Descending |
    Select-Object -First 1
if (-not $buildTools) { throw "apksigner não encontrado em $buildToolsRoot" }
$apksigner = Join-Path $buildTools.FullName "apksigner.bat"
& $apksigner verify --verbose $apkOutput *> (Join-Path $logRoot "verify-android-apk.log")
if ($LASTEXITCODE -ne 0) { throw "A assinatura do APK não passou na verificação." }
$aapt = Join-Path $buildTools.FullName "aapt.exe"
$badging = & $aapt dump badging $apkOutput
$packageLine = $badging | Where-Object { $_ -match "^package: name='com\.nacar\.ecosdacorrente'" } | Select-Object -First 1
if ($LASTEXITCODE -ne 0 -or -not $packageLine) {
    throw "O APK não contém o identificador esperado com.nacar.ecosdacorrente."
}
$nativeLine = $badging | Where-Object { $_ -match '^native-code:' } | Select-Object -First 1
if (-not $nativeLine -or $nativeLine -notmatch "'arm64-v8a'" -or $nativeLine -notmatch "'armeabi-v7a'") {
    throw "O APK precisa conter as bibliotecas ARM64 e ARMv7. Encontrado: $nativeLine"
}
Write-Output $nativeLine
Write-Output "APK Android gerado: $apkOutput"
Get-Item -LiteralPath $apkOutput | Select-Object FullName, Length, LastWriteTime
