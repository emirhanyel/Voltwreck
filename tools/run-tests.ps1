<#
.SYNOPSIS
    Runs the Unity Test Framework tests in batchmode and prints a pass/fail summary.

.DESCRIPTION
    Requires the UNITY_PATH environment variable pointing at Unity.exe, e.g.
    C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe
    The Unity Editor must be closed (only one Unity instance can open a project).
    Results are written to TestResults/<EditMode|PlayMode>.xml (NUnit 3 format).

    Exit codes: 0 = all tests passed, 2 = test failures, 1 = setup or Unity error.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File ./tools/run-tests.ps1 editmode
#>
param(
    [ValidateSet('editmode', 'playmode')]
    [string]$Platform = 'editmode'
)

$ErrorActionPreference = 'Stop'

function Write-Fail([string]$Message) {
    Write-Host "ERROR: $Message" -ForegroundColor Red
    exit 1
}

# --- Checks ---
$unity = $env:UNITY_PATH
if ([string]::IsNullOrWhiteSpace($unity)) {
    Write-Fail ("UNITY_PATH is not set. Set it to your Unity.exe, for example:`n" +
        "  [Environment]::SetEnvironmentVariable('UNITY_PATH', 'C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe', 'User')`n" +
        "then open a new terminal.")
}
if (-not (Test-Path -LiteralPath $unity -PathType Leaf)) {
    Write-Fail "UNITY_PATH points to '$unity', which does not exist."
}

$projectPath = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
# An open Editor holds Temp\UnityLockfile exclusively. A crashed or aborted run can leave the file
# behind unlocked, so test whether it is locked, not whether it exists.
$lockFile = Join-Path $projectPath 'Temp\UnityLockfile'
if (Test-Path -LiteralPath $lockFile) {
    try {
        [IO.File]::Open($lockFile, 'Open', 'ReadWrite', 'None').Dispose()
    } catch {
        Write-Fail 'The Unity Editor has this project open (Temp\UnityLockfile is locked). Close it and retry.'
    }
}

$testPlatform = if ($Platform -eq 'playmode') { 'PlayMode' } else { 'EditMode' }
$resultsDir = Join-Path $projectPath 'TestResults'
$resultsFile = Join-Path $resultsDir "$testPlatform.xml"
New-Item -ItemType Directory -Force -Path $resultsDir | Out-Null
if (Test-Path -LiteralPath $resultsFile) {
    Remove-Item -LiteralPath $resultsFile -Force
}

# --- Run ---
Write-Host "Running $testPlatform tests with $unity" -ForegroundColor Cyan
$started = Get-Date

# Unity.exe is a GUI-subsystem program; piping its output makes PowerShell wait for it to exit.
# No -quit: -runTests exits on its own, and -quit would stop it before the tests run.
& $unity -batchmode -projectPath $projectPath -runTests -testPlatform $testPlatform `
    -testResults $resultsFile -logFile - | Out-Host
$unityExit = $LASTEXITCODE
$elapsed = [int]((Get-Date) - $started).TotalSeconds

# --- Summary ---
Write-Host ''
if (-not (Test-Path -LiteralPath $resultsFile)) {
    Write-Host "No results file was produced (Unity exit code $unityExit, ${elapsed}s)." -ForegroundColor Red
    if ($unityExit -eq 198) {
        Write-Host 'Exit code 198 = no valid Unity license. Open Unity Hub, sign in, and check Preferences > Licenses.' -ForegroundColor Red
    } else {
        Write-Host 'Look in the log above for compile errors, a licensing problem, or an open Editor.' -ForegroundColor Red
    }
    exit 1
}

[xml]$xml = Get-Content -LiteralPath $resultsFile -Raw
$run = $xml.'test-run'
$color = if ([int]$run.failed -gt 0 -or $unityExit -ne 0) { 'Red' } else { 'Green' }

Write-Host "==== ${testPlatform}: $($run.result) ====" -ForegroundColor $color
Write-Host ("Total {0} | Passed {1} | Failed {2} | Skipped {3} | {4}s" -f `
        $run.total, $run.passed, $run.failed, $run.skipped, $elapsed) -ForegroundColor $color

foreach ($case in $xml.SelectNodes("//test-case[@result='Failed']")) {
    Write-Host "  FAILED $($case.fullname)" -ForegroundColor Red
    $message = $case.SelectSingleNode('failure/message')
    if ($null -ne $message) {
        Write-Host "    $($message.InnerText.Trim())" -ForegroundColor DarkRed
    }
}
Write-Host "Results: $resultsFile"

exit $unityExit
