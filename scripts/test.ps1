param(
    [string]$Configuration = "Debug",
    [string]$Platform = "Any CPU"
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
$vswhere = Join-Path ${env:ProgramFiles(x86)} "Microsoft Visual Studio\Installer\vswhere.exe"

if (-not (Test-Path -LiteralPath $vswhere)) {
    throw "vswhere.exe not found. Install Visual Studio with MSBuild tools."
}

$vsPath = & $vswhere -latest -products * -requires Microsoft.Component.MSBuild -property installationPath
if ([string]::IsNullOrWhiteSpace($vsPath)) {
    throw "Visual Studio with MSBuild was not found."
}

$msbuild = Join-Path $vsPath "MSBuild\Current\Bin\amd64\MSBuild.exe"
$vstest = Join-Path $vsPath "Common7\IDE\CommonExtensions\Microsoft\TestWindow\vstest.console.exe"
if (-not (Test-Path -LiteralPath $vstest)) {
    $vstest = Join-Path $vsPath "Common7\IDE\Extensions\TestPlatform\vstest.console.exe"
}

if (-not (Test-Path -LiteralPath $msbuild)) {
    throw "MSBuild not found: $msbuild"
}

if (-not (Test-Path -LiteralPath $vstest)) {
    throw "vstest.console.exe not found: $vstest"
}

Push-Location $root
try {
    & $msbuild ".\Base CSharp.sln" /restore /m /nr:false /p:Configuration=$Configuration /p:Platform=$Platform /v:minimal /nologo
    if ($LASTEXITCODE -ne 0) {
        throw "Build failed with exit code $LASTEXITCODE."
    }

    $testAssemblies = @(
        "Custom Controls WF.Tests\bin\$Configuration\Custom Controls WF.Tests.dll",
        "Custom Controls WPF.Tests\bin\$Configuration\Custom Controls WPF.Tests.dll",
        "ExcelReader tests\bin\$Configuration\ExcelReader tests.dll",
        "Windows ASP.NET.Tests\bin\$Configuration\Windows ASP.NET.Tests.dll",
        "Base Libraries.Tests\bin\$Configuration\net48\Base Libraries.Tests.dll"
    )

    foreach ($relativePath in $testAssemblies) {
        $assemblyPath = Join-Path $root $relativePath
        if (-not (Test-Path -LiteralPath $assemblyPath)) {
            throw "Test assembly not found: $assemblyPath"
        }

        & $vstest $assemblyPath
        if ($LASTEXITCODE -ne 0) {
            throw "Tests failed for $relativePath with exit code $LASTEXITCODE."
        }
    }

    & (Join-Path $root 'Legacy\GornerScheme2015\scripts\test.ps1')
}
finally {
    Pop-Location
}
