[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'

$moduleRoot = Split-Path -Parent $PSScriptRoot
$project = Join-Path $moduleRoot `
    'modernized\tests\GornerScheme.Core.Tests\GornerScheme.Core.Tests.csproj'
$nugetConfig = Join-Path $moduleRoot 'modernized\NuGet.Config'
$temporaryRoot = Join-Path $env:TEMP `
    ("gorner-scheme-tests-{0}" -f [guid]::NewGuid().ToString('N'))
$artifacts = Join-Path $temporaryRoot 'artifacts'
$originalEnvironment = @{
    DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = $env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH
    DOTNET_CLI_HOME = $env:DOTNET_CLI_HOME
    DOTNET_CLI_TELEMETRY_OPTOUT = $env:DOTNET_CLI_TELEMETRY_OPTOUT
    DOTNET_NOLOGO = $env:DOTNET_NOLOGO
    DOTNET_SKIP_FIRST_TIME_EXPERIENCE = $env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE
    NUGET_PACKAGES = $env:NUGET_PACKAGES
}

try {
    $env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = '0'
    $env:DOTNET_CLI_HOME = Join-Path $temporaryRoot 'dotnet-home'
    $env:NUGET_PACKAGES = Join-Path $temporaryRoot 'packages'
    $env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
    $env:DOTNET_NOLOGO = '1'
    $env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = '1'

    & dotnet restore $project `
        --configfile $nugetConfig `
        --artifacts-path $artifacts
    if ($LASTEXITCODE -ne 0) {
        throw "Restore failed with exit code $LASTEXITCODE."
    }

    & dotnet run `
        --project $project `
        --configuration Release `
        --no-restore `
        --artifacts-path $artifacts
    if ($LASTEXITCODE -ne 0) {
        throw "Tests failed with exit code $LASTEXITCODE."
    }
}
finally {
    foreach ($entry in $originalEnvironment.GetEnumerator()) {
        [Environment]::SetEnvironmentVariable($entry.Key, $entry.Value, 'Process')
    }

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
