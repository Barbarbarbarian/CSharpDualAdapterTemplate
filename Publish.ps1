#!/usr/bin/env pwsh
<#
.SYNOPSIS
    Publish TestDualAdapter (MCP Server + CLI) AOT artifacts for the current platform.

#>
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot

# Version source of truth: Directory.Build.props — the ONLY input. The -Version
# parameter was removed (2026-12-10): it renamed the output directory while the
# binaries carried the props version, a name-vs-content lie waiting to ship.
$buildProps = Join-Path $root "Directory.Build.props"
$PropsVersion = $null
if (Test-Path $buildProps) {
    $xml = [xml](Get-Content $buildProps)
    $PropsVersion = $xml.Project.PropertyGroup.Version
}
if (-not $PropsVersion) {
    Write-Error "Cannot read <Version> from Directory.Build.props — it is the single source of truth for the publish output path and every stamped binary."
    exit 1
}
$Version = "$PropsVersion".TrimStart('v')
if (-not [regex]::IsMatch($Version, '^\d+\.\d+\.\d+$')) {
    Write-Error "Invalid version format in Directory.Build.props: '$PropsVersion'. Expected x.y.z (e.g. 1.0.0)."
    exit 1
}

# Auto-detect the current platform RID
$rid = if ($IsWindows -or $env:OS -eq 'Windows_NT') {
    'win-x64'
} elseif ($IsMacOS) {
    'osx-arm64'
} else {
    'linux-x64'
}

$projects = @(
    @{ Name = 'TestDualAdapter.MCP'; Path = 'TestDualAdapter.MCP/TestDualAdapter.MCP.csproj'; Exe = 'TestDualAdapter-MCP' }
    @{ Name = 'TestDualAdapter.CLI'; Path = 'TestDualAdapter.CLI/TestDualAdapter.CLI.csproj'; Exe = 'TestDualAdapter' }
)

# TFM read from the csproj (single source): the obj/bin path fragments below used
# to hardcode "net11.0" twice and silently break on a framework bump.
$Tfm = ([xml](Get-Content (Join-Path $root $projects[0].Path))).Project.PropertyGroup.TargetFramework
if (-not $Tfm) {
    Write-Error "Cannot read <TargetFramework> from $($projects[0].Path)."
    exit 1
}

$publishDir    = Join-Path $root 'Publish'
$versionDir    = Join-Path $publishDir $Version
$latestDir     = Join-Path $publishDir 'Latest'
$ridVersionDir = Join-Path $versionDir $rid
$ridLatestDir  = Join-Path $latestDir $rid

$stopwatch = [System.Diagnostics.Stopwatch]::StartNew()
$successCount = 0
$failCount = 0

Write-Host "=== $rid ===" -ForegroundColor Cyan

foreach ($proj in $projects) {
    $projPath = Join-Path $root $proj.Path
    $projDir = Split-Path $projPath -Parent
    $label = "$($proj.Name) ($rid)"

    Write-Host "  Publishing $label ..." -NoNewline

    try {
        # Clean AOT intermediate files to avoid linker PDB conflicts
        $nativeDir = Join-Path $root $projDir "obj/Release/$Tfm/$rid/native"
        Remove-Item "$nativeDir/*" -Recurse -Force -ErrorAction SilentlyContinue

        dotnet publish $projPath -c Release -r $rid --nologo -v quiet 2>$null
        if ($LASTEXITCODE -ne 0) {
            throw "dotnet publish exited with code $LASTEXITCODE"
        }

        # Locate the publish output directory
        $publishOutput = Join-Path $root (Split-Path $proj.Path -Parent) |
                         Join-Path -ChildPath "bin/Release/$Tfm/$rid/publish"

        # Determine the executable file name
        $exeName = if ($rid.StartsWith('win')) { "$($proj.Exe).exe" } else { $proj.Exe }
        $exePath = Join-Path $publishOutput $exeName

        if (-not (Test-Path $exePath)) {
            throw "Artifact not found: $exePath"
        }

        # AOT output is a single file; no native libraries to copy
        # Copy to the versioned directory and the Latest directory
        foreach ($dest in @($ridVersionDir, $ridLatestDir)) {
            New-Item -ItemType Directory -Path $dest -Force | Out-Null
            Copy-Item $exePath $dest -Force
        }

        $size = (Get-Item $exePath).Length
        $sizeMB = [math]::Round($size / 1MB, 1)
        Write-Host " OK ($sizeMB MB)" -ForegroundColor Green
        $successCount++
    }
    catch {
        Write-Host " FAILED" -ForegroundColor Red
        Write-Host "    $_" -ForegroundColor Red
        $failCount++
    }
}

$stopwatch.Stop()

Write-Host "`n--- Build summary ---" -ForegroundColor Yellow
Write-Host "  Version:   $Version"
Write-Host "  RID:       $rid"
Write-Host "  Succeeded: $successCount"
if ($failCount -gt 0) {
    Write-Host "  Failed:    $failCount" -ForegroundColor Red
}
Write-Host "  Duration:  $([math]::Round($stopwatch.Elapsed.TotalSeconds, 1))s"
Write-Host "  Artifacts: $ridVersionDir"
Write-Host "  Latest:    $ridLatestDir"

if ($failCount -gt 0) { exit 1 }
