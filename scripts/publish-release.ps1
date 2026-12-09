<#
.SYNOPSIS
    Publishes a signed release APK of Pocket Tools for installing over USB with adb.

.DESCRIPTION
    The version comes from the git tag on the current commit, which must be vMAJOR.MINOR.PATCH:
      - the version shown in Android is MAJOR.MINOR.PATCH;
      - the build number Android compares for updates is MAJOR*10000 + MINOR*100 + PATCH (v1.2.3 -> 10203),
        so MINOR and PATCH must stay below 100.

    The script refuses to run unless the current branch is master, there are no uncommitted changes and the current
    commit is tagged. It asks for the keystore password each run; the password is only passed to this build and is
    never stored.

    See the README section "Release builds (signed APK over USB)" for the one-time keystore setup and installing.

.PARAMETER KeystorePath
    The release keystore. Defaults to %USERPROFILE%\keys\pockettools.keystore.

.PARAMETER AndroidSdkDirectory
    Optional Android SDK folder, for when the SDK location isn't set in the registry (see the README).

.PARAMETER JavaSdkDirectory
    Optional JDK folder, for when the JDK location isn't set in the registry (see the README).

.EXAMPLE
    .\scripts\publish-release.ps1
#>
[CmdletBinding()]
param(
    [string] $KeystorePath = (Join-Path $env:USERPROFILE 'keys\pockettools.keystore'),
    [string] $AndroidSdkDirectory,
    [string] $JavaSdkDirectory
)

$ErrorActionPreference = 'Stop'

function Stop-Release([string] $Message) {
    Write-Host "Not publishing: $Message" -ForegroundColor Red
    exit 1
}

# Runs git and returns its output, or $null if it fails. Windows PowerShell turns a native command's stderr into
# errors (fatal under 'Stop'), so git's own messages are dropped and only the result is checked.
function Invoke-Git {
    $ErrorActionPreference = 'Continue'
    $output = & git @args 2>$null
    if ($LASTEXITCODE -ne 0) { return $null }
    return $output
}

$repoRoot = Split-Path -Parent $PSScriptRoot
$project = Join-Path $repoRoot 'src\PocketTools\PocketTools.csproj'

# --- Checks ------------------------------------------------------------------------------------------------------

if (-not (Get-Command git -ErrorAction SilentlyContinue)) {
    Stop-Release 'git was not found. Install Git for Windows or add it to PATH.'
}

Push-Location $repoRoot
try {
    $branch = Invoke-Git rev-parse --abbrev-ref HEAD
    if (-not $branch) {
        Stop-Release "this doesn't look like a git repository: $repoRoot"
    }
    $branch = "$branch".Trim()
    if ($branch -ne 'master') {
        Stop-Release "releases are made from master, but the current branch is '$branch'."
    }

    $changes = Invoke-Git status --porcelain
    if ($changes) {
        Stop-Release "there are uncommitted changes. Commit or stash them first:`n$($changes -join "`n")"
    }

    $tag = Invoke-Git describe --tags --exact-match --match 'v*' HEAD
    if (-not $tag) {
        Stop-Release "the current commit has no version tag. Tag it first, e.g.:`n  git tag v1.0.0`n  git push origin v1.0.0"
    }
    $tag = "$tag".Trim()
}
finally {
    Pop-Location
}

if ($tag -notmatch '^v(\d+)\.(\d+)\.(\d+)$') {
    Stop-Release "tag '$tag' isn't in the form vMAJOR.MINOR.PATCH (e.g. v1.2.3)."
}
$major = [int] $Matches[1]
$minor = [int] $Matches[2]
$patch = [int] $Matches[3]
if ($minor -ge 100 -or $patch -ge 100) {
    Stop-Release "minor and patch must be below 100 (tag '$tag'), because the build number is MAJOR*10000 + MINOR*100 + PATCH."
}

if (-not (Test-Path -LiteralPath $KeystorePath -PathType Leaf)) {
    Stop-Release "keystore not found at '$KeystorePath'. Create it as described in the README, or pass -KeystorePath."
}

# --- Version -----------------------------------------------------------------------------------------------------

$displayVersion = "$major.$minor.$patch"
$buildNumber = $major * 10000 + $minor * 100 + $patch
if ($buildNumber -lt 1) {
    Stop-Release 'the build number must be at least 1, so the tag must be above v0.0.0.'
}

Write-Host "Publishing Pocket Tools $displayVersion (build $buildNumber) from $tag"

# --- Password ----------------------------------------------------------------------------------------------------

$securePassword = Read-Host -AsSecureString 'Keystore password'
$bstr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($securePassword)
try {
    $password = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($bstr)
}
finally {
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr)
}
if (-not $password) {
    Stop-Release 'no password entered.'
}
# Ctrl+V doesn't paste into this hidden prompt in Windows PowerShell: it enters a control character instead.
if ($password -match '[\x00-\x1F]') {
    Stop-Release 'the password contains a control character, probably from Ctrl+V, which doesn''t paste here. Type the password, or right-click to paste.'
}

# Check the password against the keystore now, rather than after a few minutes of building.
function Find-Keytool {
    $javaHomes = @($JavaSdkDirectory, $env:JAVA_HOME)
    $registry = Get-ItemProperty -Path 'HKCU:\SOFTWARE\Novell\Mono for Android' -Name JavaSdkDirectory -ErrorAction SilentlyContinue
    if ($registry) { $javaHomes += $registry.JavaSdkDirectory }
    foreach ($javaHome in $javaHomes) {
        if ($javaHome) {
            $candidate = Join-Path $javaHome 'bin\keytool.exe'
            if (Test-Path -LiteralPath $candidate) { return $candidate }
        }
    }
    $command = Get-Command keytool -ErrorAction SilentlyContinue
    if ($command) { return $command.Source }
    return $null
}

$keytool = Find-Keytool
if ($keytool) {
    $env:POCKETTOOLS_KEYSTORE_PASS = $password
    try {
        $ErrorActionPreference = 'Continue'
        $keytoolOutput = & $keytool -list -keystore $KeystorePath -alias pockettools -storepass:env POCKETTOOLS_KEYSTORE_PASS 2>&1
        $keytoolExit = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = 'Stop'
        Remove-Item Env:POCKETTOOLS_KEYSTORE_PASS -ErrorAction SilentlyContinue
    }
    if ($keytoolExit -ne 0) {
        $reason = ($keytoolOutput | ForEach-Object { "$_" } | Where-Object { $_ -match 'keytool error' } | Select-Object -First 1)
        if (-not $reason) { $reason = "keytool exited with code $keytoolExit" }
        Stop-Release "the keystore didn't accept the password, or has no 'pockettools' key ($reason)."
    }
}
else {
    Write-Host 'keytool not found (pass -JavaSdkDirectory to enable it), so the password is only checked when signing.' -ForegroundColor Yellow
}

# --- Publish -----------------------------------------------------------------------------------------------------

# Always build releases from clean. The Android SDK's signing step only reruns when the package changes, not when
# the keystore does, so leftovers from an earlier Release build (debug-signed, or unsigned after a failed attempt)
# would otherwise be published as they are.
$projectDir = Split-Path -Parent $project
foreach ($dir in 'bin\Release', 'obj\Release') {
    $path = Join-Path $projectDir $dir
    if (Test-Path -LiteralPath $path) {
        Remove-Item -LiteralPath $path -Recurse -Force
    }
}

$outputDir = Join-Path $repoRoot "artifacts\release\$tag"
if (Test-Path -LiteralPath $outputDir) {
    Remove-Item -LiteralPath $outputDir -Recurse -Force
}
$publishArgs = @(
    'publish', $project,
    '-c', 'Release',
    '-f', 'net10.0-android',
    '-p:SignRelease=true',
    "-p:AndroidSigningKeyStore=$KeystorePath",
    "-p:ApplicationDisplayVersion=$displayVersion",
    "-p:ApplicationVersion=$buildNumber",
    '-o', $outputDir
)
if ($AndroidSdkDirectory) { $publishArgs += "-p:AndroidSdkDirectory=$AndroidSdkDirectory" }
if ($JavaSdkDirectory) { $publishArgs += "-p:JavaSdkDirectory=$JavaSdkDirectory" }

# PKCS12 keystores made by keytool use one password for both the store and the key. The csproj reads them from
# these variables; they're set for this process only and cleared afterwards.
$env:POCKETTOOLS_KEYSTORE_PASS = $password
$env:POCKETTOOLS_KEY_PASS = $password
try {
    & dotnet @publishArgs
    $exitCode = $LASTEXITCODE
}
finally {
    Remove-Item Env:POCKETTOOLS_KEYSTORE_PASS, Env:POCKETTOOLS_KEY_PASS -ErrorAction SilentlyContinue
    $password = $null
}

if ($exitCode -ne 0) {
    Write-Host "dotnet publish failed (exit code $exitCode)." -ForegroundColor Red
    exit $exitCode
}

$apk = Join-Path $outputDir 'com.alex.pockettools-Signed.apk'
if (-not (Test-Path -LiteralPath $apk)) {
    Write-Host "Publish finished, but '$apk' wasn't found. Check $outputDir." -ForegroundColor Red
    exit 1
}

# Android rejects an APK without a signature (INSTALL_PARSE_FAILED_NO_CERTIFICATES). Signature schemes v2 and later
# store their signature in a block marked "APK Sig Block 42", so check for it rather than trust the file name.
$apkText = [Text.Encoding]::ASCII.GetString([IO.File]::ReadAllBytes($apk))
if (-not $apkText.Contains('APK Sig Block 42')) {
    Write-Host "'$apk' isn't signed, so Android won't install it. Check the publish output above." -ForegroundColor Red
    exit 1
}

Write-Host ''
Write-Host "Signed APK: $apk" -ForegroundColor Green
Write-Host 'Install it on the phone connected over USB (keeps the app''s data when updating):'
Write-Host "  adb install -r `"$apk`""
