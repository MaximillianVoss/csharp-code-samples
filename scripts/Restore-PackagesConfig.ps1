[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [string]$RepositoryRoot,

    [string]$GlobalPackagesFolder = (Join-Path $env:USERPROFILE '.nuget\packages')
)

$ErrorActionPreference = 'Stop'

$root = (Resolve-Path -LiteralPath $RepositoryRoot).Path
$globalPackages = (Resolve-Path -LiteralPath $GlobalPackagesFolder).Path
$destinationRoot = Join-Path $root 'packages'
$configFiles = @(Get-ChildItem -LiteralPath $root `
    -Filter packages.config `
    -File `
    -Recurse `
    -Force | Where-Object {
        -not $_.FullName.StartsWith(
            $destinationRoot + [IO.Path]::DirectorySeparatorChar,
            [StringComparison]::OrdinalIgnoreCase)
    })

$packages = @{}
foreach ($configFile in $configFiles) {
    [xml]$config = Get-Content -LiteralPath $configFile.FullName -Raw
    foreach ($package in @($config.packages.package)) {
        $id = [string]$package.id
        $version = [string]$package.version
        if ([string]::IsNullOrWhiteSpace($id) -or
            [string]::IsNullOrWhiteSpace($version)) {
            throw "Invalid package entry in $($configFile.FullName)."
        }

        $packages["$($id.ToLowerInvariant())|$version"] = [pscustomobject]@{
            Id = $id
            Version = $version
        }
    }
}

foreach ($package in $packages.Values) {
    $source = Join-Path `
        (Join-Path $globalPackages $package.Id.ToLowerInvariant()) `
        $package.Version
    if (-not (Test-Path -LiteralPath $source -PathType Container)) {
        throw "Package is absent from the global cache: $($package.Id) $($package.Version)."
    }

    $destination = Join-Path `
        $destinationRoot `
        "$($package.Id).$($package.Version)"
    if (Test-Path -LiteralPath $destination) {
        $destinationItem = Get-Item -LiteralPath $destination -Force
        if (-not $destinationItem.PSIsContainer -or
            $null -ne $destinationItem.LinkType -or
            $null -ne $destinationItem.Target) {
            throw "Refusing unexpected package destination: $destination"
        }
    }
    else {
        New-Item -ItemType Directory -Path $destination -Force | Out-Null
    }

    Get-ChildItem -LiteralPath $source -Force | Copy-Item `
        -Destination $destination `
        -Recurse `
        -Force
}

Write-Output "Restored $($packages.Count) packages.config dependencies from the local cache."
