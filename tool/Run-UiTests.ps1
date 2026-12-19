<#
.SYNOPSIS
Runs the sample app's UI tests (FlaUI) in a theme and look of the sample app: Light or Dark, Classic or Fluent.

.DESCRIPTION
Builds test/Atc.Wpf.UiTests and the sample app in Release once (unless -NoBuild), then runs the UI tests once per
combination, each in a fresh test process with the environment variables ATC_WPF_SAMPLE_THEME and ATC_WPF_SAMPLE_LOOK
set. The sample app starts in that theme and look without saving them, and the tests check that it shows them before
they test anything; a run never tests another combination than the one it names.

The tests take over the mouse, the keyboard focus and the screen while they run: leave the computer alone until the
script ends.

Each combination's full output and its xUnit XML report go to a folder of its own under
test/Atc.Wpf.UiTests/bin/UiTestRuns/<date-time>/ (ignored by git). At the end the script prints a table with the
passed, failed and skipped tests and the duration of each combination, and the failing samples with the first line of
their problem. It exits with 1 when a test failed or a run did not finish, else 0.

.PARAMETER Theme
The base theme of the sample app: Dark (the default) or Light.

.PARAMETER Look
The look of the sample app: Fluent (the default) or Classic.

.PARAMETER All
Runs the four combinations: Dark and Fluent, Dark and Classic, Light and Fluent, Light and Classic.

.PARAMETER Suite
Smoke (the default) runs SampleSmokeTests, which opens every sample and fails on a binding error, a load error or a
crash. All runs every test with the trait Category=UI.

.PARAMETER NoBuild
Uses the test project and the sample app as they are built already.

.PARAMETER PassThru
Also returns one object per combination: Theme, Look, Passed, Failed, Skipped, Duration, Failures, Log.

.EXAMPLE
pwsh tool/Run-UiTests.ps1

Builds, then runs the smoke test in the Dark theme and the Fluent look.

.EXAMPLE
pwsh tool/Run-UiTests.ps1 -Theme Dark -Look Classic

Runs the smoke test in the Dark theme and the Classic look.

.EXAMPLE
pwsh tool/Run-UiTests.ps1 -All

Runs the smoke test in all four combinations.

.EXAMPLE
pwsh tool/Run-UiTests.ps1 -All -Suite All -NoBuild -WhatIf

Shows what a run of every UI test in all four combinations would do, without building or running anything.

.OUTPUTS
None, or with -PassThru one PSCustomObject per combination.
#>
#Requires -Version 7.0

[CmdletBinding(SupportsShouldProcess, DefaultParameterSetName = 'One')]
param(
    [Parameter(ParameterSetName = 'One')]
    [ValidateSet('Dark', 'Light')]
    [string] $Theme = 'Dark',

    [Parameter(ParameterSetName = 'One')]
    [ValidateSet('Fluent', 'Classic')]
    [string] $Look = 'Fluent',

    [Parameter(Mandatory, ParameterSetName = 'All')]
    [switch] $All,

    [Parameter()]
    [ValidateSet('Smoke', 'All')]
    [string] $Suite = 'Smoke',

    [Parameter()]
    [switch] $NoBuild,

    [Parameter()]
    [switch] $PassThru
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$ThemeVariable = 'ATC_WPF_SAMPLE_THEME'
$LookVariable = 'ATC_WPF_SAMPLE_LOOK'
$RepoRoot = Split-Path -Parent $PSScriptRoot
$TestProject = Join-Path $RepoRoot 'test/Atc.Wpf.UiTests'
$TestAssemblyName = 'Atc.Wpf.UiTests.dll'

function Get-UiTestCombination {
    <#
    .SYNOPSIS
        Gets the theme and look combinations to run, the default one first.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [bool] $AllCombinations,

        [Parameter(Mandatory)]
        [string] $OneTheme,

        [Parameter(Mandatory)]
        [string] $OneLook
    )

    if (-not $AllCombinations) {
        [PSCustomObject]@{ Theme = $OneTheme; Look = $OneLook }
        return
    }

    foreach ($theme in 'Dark', 'Light') {
        foreach ($look in 'Fluent', 'Classic') {
            [PSCustomObject]@{ Theme = $theme; Look = $look }
        }
    }
}

function Get-UiTestAssemblyPath {
    <#
    .SYNOPSIS
        Gets the path of the built UI test assembly in Release (it may not exist yet).
    #>
    [CmdletBinding()]
    param()

    $releaseFolder = Join-Path $TestProject 'bin/Release'
    $built = Get-ChildItem -Path $releaseFolder -Filter $TestAssemblyName -Recurse -File -ErrorAction SilentlyContinue |
        Where-Object { $_.Directory.Name -like 'net*-windows*' } |
        Sort-Object -Property LastWriteTime -Descending |
        Select-Object -First 1

    if ($built) {
        return $built.FullName
    }

    return Join-Path $releaseFolder "net10.0-windows10.0.19041.0/$TestAssemblyName"
}

function Get-UiTestFilterArgument {
    <#
    .SYNOPSIS
        Gets the test runner's arguments that pick the suite's tests.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string] $SuiteName
    )

    if ($SuiteName -eq 'Smoke') {
        # The exact class name: a wildcard such as *SmokeTests would also take SampleAppSmokeTests.
        return @('--filter-class', 'Atc.Wpf.UiTests.SampleSmokeTests')
    }

    return @('--filter-trait', 'Category=UI')
}

function Get-FailureProblem {
    <#
    .SYNOPSIS
        Gets the first line of a failure's problem: the first line after "showed:" or "look:", else the first line.
    #>
    [CmdletBinding()]
    param(
        [Parameter()]
        [AllowEmptyString()]
        [string] $Message
    )

    $lines = @($Message -split '\r?\n' | ForEach-Object { $_.Trim() } | Where-Object { $_ })
    for ($i = 0; $i -lt $lines.Count - 1; $i++) {
        if ($lines[$i] -match '(showed|look):$') {
            return $lines[$i + 1]
        }
    }

    if ($lines.Count -gt 0) {
        return $lines[0]
    }

    return '(no message)'
}

function Get-FailureName {
    <#
    .SYNOPSIS
        Gets the name of a failing test: the sample's header and path for a smoke test row, else the test's name.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string] $TestName
    )

    if ($TestName -match 'samplePath: "(?<path>[^"]*)"' -and $TestName -match 'header: "(?<header>[^"]*)"') {
        $header = [regex]::Match($TestName, 'header: "(?<header>[^"]*)"').Groups['header'].Value
        $path = [regex]::Match($TestName, 'samplePath: "(?<path>[^"]*)"').Groups['path'].Value
        return "$header ($path)"
    }

    return ($TestName -replace '^Atc\.Wpf\.UiTests\.', '')
}

function Read-UiTestResult {
    <#
    .SYNOPSIS
        Reads the counts and failures of one run from its xUnit XML report, or the counts from its log.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string] $ReportPath,

        [Parameter(Mandatory)]
        [string] $LogPath
    )

    if (Test-Path -LiteralPath $ReportPath) {
        [xml] $report = Get-Content -LiteralPath $ReportPath -Raw
        $assemblies = @($report.SelectNodes('/assemblies/assembly'))
        $sum = {
            param($Attribute)
            ($assemblies | ForEach-Object { [int] $_.GetAttribute($Attribute) } | Measure-Object -Sum).Sum
        }
        $failures = foreach ($test in $report.SelectNodes('//test[@result="Fail"]')) {
            $message = $test.SelectSingleNode('failure/message')
            [PSCustomObject]@{
                Test    = Get-FailureName -TestName $test.GetAttribute('name')
                Problem = Get-FailureProblem -Message ($message ? $message.InnerText : '')
            }
        }

        return [PSCustomObject]@{
            Passed   = [int] (& $sum 'passed')
            Failed   = [int] (& $sum 'failed') + [int] (& $sum 'errors')
            Skipped  = [int] (& $sum 'skipped')
            Failures = @($failures)
            Complete = $true
        }
    }

    # No report: the test process ended before writing it. The log may still have the platform's summary, the last
    # one in it (a test that runs another test process logs that one's summary too).
    $text = (Test-Path -LiteralPath $LogPath) ? (Get-Content -LiteralPath $LogPath -Raw) : ''
    $count = {
        param($Name)
        $found = [regex]::Matches($text, "(?m)^\s*${Name}:\s*(\d+)")
        ($found.Count -gt 0) ? [int] $found[$found.Count - 1].Groups[1].Value : 0
    }

    return [PSCustomObject]@{
        Passed   = & $count 'succeeded'
        Failed   = & $count 'failed'
        Skipped  = & $count 'skipped'
        Failures = @([PSCustomObject]@{ Test = '(the run)'; Problem = "No test report was written; see $LogPath" })
        Complete = $false
    }
}

function Invoke-UiTestRun {
    <#
    .SYNOPSIS
        Runs the UI tests once, in a fresh test process, with the theme and look variables set; writes the full
        output to the log and shows it.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string] $AssemblyPath,

        [Parameter(Mandatory)]
        [string[]] $RunnerArgument,

        [Parameter(Mandatory)]
        [string] $LogPath
    )

    # The runner writes to stderr too; a line there is output for the log, not a failure of this script. Its console
    # output is the failures as they happen and the summary, so it is shown as well.
    $ErrorActionPreference = 'Continue'
    & dotnet exec $AssemblyPath @RunnerArgument 2>&1 |
        ForEach-Object { "$_" } |
        Tee-Object -FilePath $LogPath |
        ForEach-Object { Write-Host "    $_" }

    return $LASTEXITCODE
}

$combinations = @(Get-UiTestCombination -AllCombinations $All.IsPresent -OneTheme $Theme -OneLook $Look)
$runFolder = Join-Path $TestProject ('bin/UiTestRuns/' + (Get-Date -Format 'yyyyMMdd-HHmmss'))
$assemblyPath = Get-UiTestAssemblyPath
$suiteName = ($Suite -eq 'Smoke') ? 'smoke test (SampleSmokeTests)' : 'UI tests (Category=UI)'
$filterArguments = Get-UiTestFilterArgument -SuiteName $Suite
$names = ($combinations | ForEach-Object { "$($_.Theme)-$($_.Look)" }) -join ', '

Write-Host "UI tests: $suiteName in $($combinations.Count) combination(s): $names"
Write-Host "Logs: $runFolder"
Write-Host 'The tests take over the mouse and the screen until the script ends.'

if (-not $NoBuild) {
    if ($PSCmdlet.ShouldProcess("$TestProject and the sample app it references", 'Build in Release')) {
        New-Item -Path $runFolder -ItemType Directory -Force | Out-Null
        $buildLog = Join-Path $runFolder 'build.log'
        Write-Host "Building in Release (log: $buildLog)..."
        $ErrorActionPreference = 'Continue'
        & dotnet build $TestProject -c Release 2>&1 | ForEach-Object { "$_" } | Out-File -FilePath $buildLog
        $buildExitCode = $LASTEXITCODE
        $ErrorActionPreference = 'Stop'
        if ($buildExitCode -ne 0) {
            throw "The build failed with exit code $buildExitCode; see $buildLog"
        }

        $assemblyPath = Get-UiTestAssemblyPath
    }
}
elseif (-not (Test-Path -LiteralPath $assemblyPath) -and -not $WhatIfPreference) {
    throw "$assemblyPath is not built: run without -NoBuild, or build test/Atc.Wpf.UiTests in Release first."
}

$savedTheme = [Environment]::GetEnvironmentVariable($ThemeVariable)
$savedLook = [Environment]::GetEnvironmentVariable($LookVariable)
$results = [System.Collections.Generic.List[object]]::new()

try {
    foreach ($combination in $combinations) {
        $name = "$($combination.Theme)-$($combination.Look)"
        $folder = Join-Path $runFolder $name
        $logPath = Join-Path $folder "$name.log"
        $reportName = "$name.xml"
        $runnerArguments = @($filterArguments) + @(
            '--parallel', 'none',
            '--results-directory', $folder,
            '--report-xunit-xml',
            '--report-xunit-xml-filename', $reportName,
            '--no-ansi',
            '--progress', 'off'
        )
        $target = "$($combination.Theme) theme, $($combination.Look) look " +
                  "($ThemeVariable=$($combination.Theme), $LookVariable=$($combination.Look))"

        if (-not $PSCmdlet.ShouldProcess($target, "Run the $suiteName in a fresh test process")) {
            Write-Host "  dotnet exec $assemblyPath $($runnerArguments -join ' ')"
            continue
        }

        New-Item -Path $folder -ItemType Directory -Force | Out-Null
        [Environment]::SetEnvironmentVariable($ThemeVariable, $combination.Theme)
        [Environment]::SetEnvironmentVariable($LookVariable, $combination.Look)

        Write-Host "Running $name (log: $logPath)..."
        $stopwatch = [System.Diagnostics.Stopwatch]::StartNew()
        $exitCode = Invoke-UiTestRun -AssemblyPath $assemblyPath -RunnerArgument $runnerArguments -LogPath $logPath
        $stopwatch.Stop()

        $result = Read-UiTestResult -ReportPath (Join-Path $folder $reportName) -LogPath $logPath
        $failed = $result.Failed
        if ($failed -eq 0 -and ($exitCode -ne 0 -or -not $result.Complete)) {
            # The process failed without a failing test (no tests found, a crash): count the run as one failure.
            $failed = 1
            if ($result.Failures.Count -eq 0) {
                $result.Failures = @([PSCustomObject]@{ Test = '(the run)'; Problem = "The test process ended with exit code $exitCode; see $logPath" })
            }
        }

        $results.Add([PSCustomObject]@{
                Theme    = $combination.Theme
                Look     = $combination.Look
                Passed   = $result.Passed
                Failed   = $failed
                Skipped  = $result.Skipped
                Duration = $stopwatch.Elapsed
                Failures = $result.Failures
                Log      = $logPath
            })
        Write-Host "  $name done: $($result.Passed) passed, $failed failed, $($result.Skipped) skipped in $($stopwatch.Elapsed.ToString('hh\:mm\:ss'))"
    }
}
finally {
    [Environment]::SetEnvironmentVariable($ThemeVariable, $savedTheme)
    [Environment]::SetEnvironmentVariable($LookVariable, $savedLook)
}

if ($results.Count -eq 0) {
    exit 0
}

$table = $results | Format-Table -AutoSize -Property @(
    @{ Label = 'Combination'; Expression = { "$($_.Theme), $($_.Look)" } }
    'Passed'
    'Failed'
    'Skipped'
    @{ Label = 'Duration'; Expression = { $_.Duration.ToString('hh\:mm\:ss') } }
) | Out-String
Write-Host $table.TrimEnd()

foreach ($result in $results | Where-Object { $_.Failures.Count -gt 0 }) {
    Write-Host ''
    Write-Host "Failing in $($result.Theme), $($result.Look) (log: $($result.Log)):"
    foreach ($failure in $result.Failures) {
        Write-Host "  - $($failure.Test): $($failure.Problem)"
    }
}

if ($PassThru) {
    $results
}

$anyFailed = @($results | Where-Object { $_.Failed -gt 0 }).Count -gt 0
exit ($anyFailed ? 1 : 0)
