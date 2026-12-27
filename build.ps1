param([switch]$Release)
$ErrorActionPreference = 'Stop'

$compiler = $null
$candidates = @()
foreach ($base in @("${env:ProgramFiles(x86)}", $env:ProgramFiles)) {
    if ($base) {
        $candidates += Join-Path $base 'Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\Roslyn\csc.exe'
        $candidates += Join-Path $base 'Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\Roslyn\csc.exe'
        $candidates += Join-Path $base 'Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\Roslyn\csc.exe'
        $candidates += Join-Path $base 'Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\Roslyn\csc.exe'
    }
}
$candidates += Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$candidates += Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
foreach ($candidate in $candidates) {
    if (Test-Path -LiteralPath $candidate) { $compiler = $candidate; break }
}
if (-not $compiler) {
    throw 'The C# compiler (Roslyn or .NET Framework) was not found.'
}

$sourceFile = Join-Path $PSScriptRoot 'DiskSwitcher.cs'
$baseMatch = Select-String -Path $sourceFile -Pattern 'internal const string Base\s*=\s*"([0-9][0-9.]*)"' | Select-Object -First 1
if (-not $baseMatch) {
    throw 'AppVersion base was not found in DiskSwitcher.cs.'
}
$base = $baseMatch.Matches[0].Groups[1].Value

$buildDirectory = Join-Path $PSScriptRoot 'build'
New-Item -ItemType Directory -Path $buildDirectory -Force | Out-Null
$counterFile = Join-Path $buildDirectory 'number.txt'
$lockPath = Join-Path $buildDirectory 'number.lock'
$lockStream = $null
try {
    $lockStream = [System.IO.File]::Open($lockPath, [System.IO.FileMode]::OpenOrCreate, [System.IO.FileAccess]::ReadWrite, [System.IO.FileShare]::None)
} catch {
    throw 'Another build is already running (build\number.lock is held).'
}

try {
    $parsed = 0
    if (Test-Path -LiteralPath $counterFile) {
        $rawCounter = (Get-Content -LiteralPath $counterFile -Raw).Trim()
        if (-not [int32]::TryParse($rawCounter, [ref]$parsed)) {
            throw "Build counter file is corrupt (expected a single integer): $counterFile"
        }
    }
    if ($parsed -lt 0) { throw "Build counter file is corrupt (negative value): $counterFile" }
    $buildNumber = $parsed + 1
    $version = "$base.$buildNumber"

    $generatedFile = Join-Path $buildDirectory 'DiskSwitcherBuild.cs'
    $generatedContent = (
        'namespace DiskSwitcher',
        '{',
        '    internal static class BuildConstants',
        '    {',
        "        internal const string Number = ""$buildNumber"";",
        '    }',
        '}'
    ) -join "`r`n"
    Set-Content -LiteralPath $generatedFile -Value $generatedContent -Encoding ascii

    $win32icon = "/win32icon:$(Join-Path $PSScriptRoot 'DiskSwitcher.ico')"
    $manifestPath = Join-Path $PSScriptRoot 'DiskSwitcher.manifest'
    $arguments = @(
        '/nologo',
        '/target:winexe',
        '/platform:anycpu',
        '/define:DSBUILD',
        $win32icon,
        "/win32manifest:$manifestPath",
        '/r:System.dll',
        '/r:System.Core.dll',
        '/r:System.Drawing.dll',
        '/r:System.Windows.Forms.dll',
        '/r:System.Web.Extensions.dll',
        '/r:System.Management.dll'
    )
    if ($Release) {
        $outputDirectory = Join-Path $PSScriptRoot 'bin\Release'
        $outputFile = Join-Path $outputDirectory ("DiskSwitcher-{0}.exe" -f $version)
        $arguments += '/optimize+'
    } else {
        $outputDirectory = Join-Path $buildDirectory 'debug'
        $outputFile = Join-Path $outputDirectory 'DiskSwitcher.exe'
        $arguments += '/optimize-'
        $arguments += '/define:DEBUG'
    }
    New-Item -ItemType Directory -Path $outputDirectory -Force | Out-Null
    $arguments += "/out:$outputFile"
    $arguments += $sourceFile
    $arguments += $generatedFile

    & $compiler @arguments
    if ($LASTEXITCODE -ne 0) {
        throw "Compilation failed with exit code $LASTEXITCODE."
    }

    if ($env:DISKSWITCHER_SIGN_PFX) {
        $signtool = Get-ChildItem -Path (Join-Path "${env:ProgramFiles(x86)}\Windows Kits\10\bin" '*\x64\signtool.exe') -ErrorAction SilentlyContinue |
            Sort-Object FullName -Descending | Select-Object -First 1 -ExpandProperty FullName
        if ($signtool) {
            $signArgs = @('sign', '/fd', 'SHA256', '/f', $env:DISKSWITCHER_SIGN_PFX, '/tr', 'http://timestamp.digicert.com', '/td', 'SHA256')
            if ($env:DISKSWITCHER_SIGN_PWD) { $signArgs += '/p'; $signArgs += $env:DISKSWITCHER_SIGN_PWD }
            $signArgs += $outputFile
            & $signtool @signArgs
            if ($LASTEXITCODE -ne 0) { throw "Signing failed with exit code $LASTEXITCODE." }
        } else {
            Write-Warning 'DISKSWITCHER_SIGN_PFX is set but signtool.exe was not found; output is NOT signed.'
        }
    } else {
        Write-Warning 'Output is not Authenticode-signed. Set DISKSWITCHER_SIGN_PFX (and optionally DISKSWITCHER_SIGN_PWD) to sign release builds.'
    }

    if ($Release) {
        # Only release builds consume a persistent version number, written atomically.
        $tmpCounter = "$counterFile.tmp"
        Set-Content -LiteralPath $tmpCounter -Value ([string]$buildNumber) -Encoding ascii
        Move-Item -LiteralPath $tmpCounter -Destination $counterFile -Force

        Copy-Item -LiteralPath $outputFile -Destination (Join-Path $outputDirectory 'DiskSwitcher.exe') -Force

        # Keep the Inno Setup version in sync with the executable inside the installer.
        $issPath = Join-Path $PSScriptRoot 'DiskSwitcher.iss'
        if (Test-Path -LiteralPath $issPath) {
            $issContent = Get-Content -LiteralPath $issPath -Raw -Encoding UTF8
            $newIssContent = [regex]::Replace($issContent, '(?m)^#define AppVersion "[^"]*"', "#define AppVersion `"$version`"")
            if ($newIssContent -ne $issContent) {
                [System.IO.File]::WriteAllText($issPath, $newIssContent, (New-Object System.Text.UTF8Encoding($true)))
            }
        }
    }
    Write-Output "Version: $version"
    Write-Output $outputFile
} finally {
    if ($lockStream) { $lockStream.Dispose() }
}
