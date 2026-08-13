[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'

$helper = Join-Path $PSScriptRoot '..\Restore-PackagesConfig.ps1'
$temporaryRoot = Join-Path $env:TEMP `
    ("restore-packages-config-test-{0}" -f [guid]::NewGuid().ToString('N'))
$repository = Join-Path $temporaryRoot 'repository'
$globalPackages = Join-Path $temporaryRoot 'global-packages'
$source = Join-Path $globalPackages 'sample.package\1.2.3'
$project = Join-Path $repository 'Sample'
$destinationFile = Join-Path $repository `
    'packages\Sample.Package.1.2.3\build\marker.txt'

try {
    New-Item -ItemType Directory -Path (Join-Path $source 'build') -Force |
        Out-Null
    New-Item -ItemType Directory -Path $project -Force | Out-Null
    Set-Content -LiteralPath (Join-Path $source 'build\marker.txt') `
        -Value 'package content' `
        -NoNewline
    Set-Content -LiteralPath (Join-Path $project 'packages.config') -Value @'
<?xml version="1.0" encoding="utf-8"?>
<packages>
  <package id="Sample.Package" version="1.2.3" targetFramework="net48" />
</packages>
'@

    & $helper `
        -RepositoryRoot $repository `
        -GlobalPackagesFolder $globalPackages

    if (-not (Test-Path -LiteralPath $destinationFile -PathType Leaf)) {
        throw "Expected restored package file: $destinationFile"
    }

    if ((Get-Content -LiteralPath $destinationFile -Raw) -ne 'package content') {
        throw 'Restored package content does not match the cache.'
    }
}
finally {
    if (Test-Path -LiteralPath $temporaryRoot -PathType Container) {
        $resolved = [IO.Path]::GetFullPath($temporaryRoot)
        $expectedPrefix = [IO.Path]::GetFullPath($env:TEMP) +
            [IO.Path]::DirectorySeparatorChar
        if (-not $resolved.StartsWith(
                $expectedPrefix,
                [StringComparison]::OrdinalIgnoreCase)) {
            throw "Refusing to remove unexpected path: $resolved"
        }

        Remove-Item -LiteralPath $resolved -Recurse -Force
    }
}

Write-Output 'packages.config restore test passed.'
