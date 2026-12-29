# Packages published to nuget.org by .github/workflows/release.yml.
# The Trusted Publishing policy only covers the ids 'FFmpegArgs' and 'FFmpegArgs.*'.
function Get-PackageIds
{
    return @(
        "FFmpegArgs",
        "FFmpegArgs.Codec",
        "FFmpegArgs.Cores",
        "FFmpegArgs.Executes",
        "FFmpegArgs.Extensions",
        "FFmpegArgs.Filters",
        "FFmpegArgs.Filters.AudioFilters",
        "FFmpegArgs.Filters.AudioSinks",
        "FFmpegArgs.Filters.AudioSources",
        "FFmpegArgs.Filters.Generated",
        "FFmpegArgs.Filters.Multimedia",
        #"FFmpegArgs.Filters.MultimediaSources",
        "FFmpegArgs.Filters.OpenCLVideoFilters",
        #"FFmpegArgs.Filters.VAAPIVideoFilters",
        "FFmpegArgs.Filters.VideoFilters",
        "FFmpegArgs.Filters.VideoSinks",
        "FFmpegArgs.Filters.VideoSources",
        "FFmpegArgs.Inputs",
        "FFmpegArgs.Inputs.Demuxers",
        "FFmpegArgs.Outputs",
        "FFmpegArgs.Outputs.Muxers"
    )
}

# Packs the given projects in Release. Without -Version the packages are 0.0.0-dev (local use only).
# Throws on the first failure.
function Invoke-NugetPack
{
    param(
        [Parameter(Mandatory)][string[]]$Id,
        [string]$Version = '0.0.0-dev',
        [string]$OutputDirectory = (Join-Path $PSScriptRoot 'artifacts')
    )

    foreach ($name in $Id)
    {
        Write-Host "Pack $name $Version"
        $project = Join-Path $PSScriptRoot "$name/$name.csproj"
        $release = Join-Path $PSScriptRoot "$name/bin/Release"
        # The nuspec packs bin\Release\**: stale outputs would end up in the package.
        if (Test-Path $release) { Remove-Item -Recurse -Force $release }

        dotnet pack $project -c Release -o $OutputDirectory "-p:Version=$Version" --nologo | Out-Host
        if ($LASTEXITCODE -ne 0) { throw "Pack $name failed." }
    }
}

Export-ModuleMember -Function Get-PackageIds, Invoke-NugetPack
