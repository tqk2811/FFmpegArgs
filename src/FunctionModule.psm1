# Packages published to nuget.org by .github/workflows/release.yml.
# The Trusted Publishing policy only covers the ids 'FFmpegArgs', 'FFmpegArgs.*' and 'FFplayArgs'.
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
        "FFmpegArgs.Outputs.Muxers",
        "FFplayArgs"
    )
}

# The project and every project it references, directly or not.
function Get-ProjectClosure
{
    param([Parameter(Mandatory)][string]$Id)

    $found = @()
    $queue = @($Id)
    while ($queue.Count -gt 0)
    {
        $name = $queue[0]
        $queue = @($queue | Select-Object -Skip 1)
        if ($found -contains $name) { continue }
        $found += $name
        [xml]$csproj = Get-Content -Raw (Join-Path $PSScriptRoot "$name/$name.csproj")
        foreach ($reference in $csproj.SelectNodes('//ProjectReference'))
        {
            $queue += [regex]::Match($reference.Include, '([^\\/]+)\.csproj$').Groups[1].Value
        }
    }
    return $found
}

# Whether the given paths differ between two commits.
function Test-GitChange
{
    param([string]$From, [string]$To, [string[]]$Path)

    # Not --quiet: its exit code 1 would become the exit code of the CI step.
    $files = @(git -C $PSScriptRoot diff --name-only $From $To -- $Path)
    if ($LASTEXITCODE -ne 0) { throw "git diff $From $To failed." }
    return $files.Count -gt 0
}

# What a release tag publishes. Throws when the tag must not be released.
#   vM.N.P              every package
#   <PackageId>/vM.N.P  hotfix: only that package, its dependencies stay at the last common release
# Releases on later commits only matter when they are not higher, so an old release can be run again.
function Resolve-Release
{
    param(
        [Parameter(Mandatory)][string]$Tag,
        [string]$Commit = 'HEAD'
    )

    $pattern = '^(?:(?<id>[A-Za-z0-9.]+)/)?v(?<version>(?:0|[1-9]\d*)\.(?:0|[1-9]\d*)\.(?:0|[1-9]\d*))$'
    if ($Tag -cnotmatch $pattern)
    {
        throw "Tag '$Tag' is neither vMAJOR.MINOR.PATCH nor <PackageId>/vMAJOR.MINOR.PATCH."
    }
    $id = $Matches['id']
    $version = [version]$Matches['version']

    $reachable = @(git -C $PSScriptRoot tag --merged $Commit)
    if ($LASTEXITCODE -ne 0) { throw "Reading the tags of $Commit failed." }
    $names = @(git -C $PSScriptRoot tag)
    if ($LASTEXITCODE -ne 0) { throw 'Reading the tags failed.' }
    $all = @(foreach ($name in $names)
    {
        if ($name -cne $Tag -and $name -cmatch $pattern)
        {
            [pscustomobject]@{ Name = $name; Id = $Matches['id']; Version = [version]$Matches['version'] }
        }
    })
    # The commit would lack what a release on a later commit has already published.
    $ahead = @($all | Where-Object { $reachable -cnotcontains $_.Name -and $_.Version -le $version -and (-not $id -or -not $_.Id -or $_.Id -ceq $id) })
    if ($ahead) { throw "$Tag is not higher than releases on later commits: $($ahead.Name -join ', ')." }
    $others = @($all | Where-Object { $reachable -ccontains $_.Name })
    $common = $others | Where-Object { -not $_.Id } | Sort-Object Version | Select-Object -Last 1

    if (-not $id)
    {
        # nuget push --skip-duplicate would silently skip a package whose hotfix already has this version.
        $newer = @($others | Where-Object { $_.Version -ge $version })
        if ($newer) { throw "$Tag must be higher than every earlier release: $($newer.Name -join ', ')." }
        return [pscustomobject]@{
            Ids = @(Get-PackageIds); Version = "$version"; DependencyVersion = "$version"
            PreviousTag = $common.Name; IsHotfix = $false
        }
    }

    if ((Get-PackageIds) -cnotcontains $id) { throw "'$id' is not a published package, see Get-PackageIds." }
    if (-not $common) { throw "There is no common release to fix." }
    if ($version.Major -ne $common.Version.Major -or $version.Minor -ne $common.Version.Minor)
    {
        throw "A hotfix only raises PATCH: the last common release is $($common.Name)."
    }
    $previous = @($common) + @($others | Where-Object { $_.Id -ceq $id }) | Sort-Object Version | Select-Object -Last 1
    if ($version -le $previous.Version) { throw "$Tag must be higher than $($previous.Name)." }
    if (-not (Test-GitChange $previous.Name $Commit "$id/")) { throw "$id has not changed since $($previous.Name)." }

    # The package is compiled against the current source of its dependencies but runs with the published ones.
    foreach ($dependency in Get-ProjectClosure $id | Where-Object { $_ -ne $id })
    {
        if (Test-GitChange $common.Name $Commit @("$dependency/*.cs", "$dependency/*.csproj"))
        {
            throw "$dependency, a dependency of $id, has changed since $($common.Name). Release every package with a vMAJOR.MINOR.PATCH tag."
        }
    }
    return [pscustomobject]@{
        Ids = @($id); Version = "$version"; DependencyVersion = "$($common.Version)"
        PreviousTag = $previous.Name; IsHotfix = $true
    }
}

# Throws when a dependency of the package is not on nuget.org in the given version: a tag does not prove that its release succeeded.
function Assert-DependencyPublished
{
    param(
        [Parameter(Mandatory)][string]$Id,
        [Parameter(Mandatory)][string]$Version
    )

    foreach ($dependency in Get-ProjectClosure $Id | Where-Object { $_ -ne $Id })
    {
        $index = Invoke-RestMethod "https://api.nuget.org/v3-flatcontainer/$($dependency.ToLowerInvariant())/index.json" -ErrorAction Stop
        if ($index.versions -notcontains $Version) { throw "$dependency $Version is not on nuget.org." }
    }
}

# Packs the given projects in Release. Without -Version the packages are 0.0.0-dev (local use only).
# -DependencyVersion is the version of the FFmpegArgs.* dependencies, by default the same as -Version.
# Throws on the first failure.
function Invoke-NugetPack
{
    param(
        [Parameter(Mandatory)][string[]]$Id,
        [string]$Version = '0.0.0-dev',
        [string]$DependencyVersion = $Version,
        [string]$OutputDirectory = (Join-Path $PSScriptRoot 'artifacts')
    )

    foreach ($name in $Id)
    {
        Write-Host "Pack $name $Version"
        $project = Join-Path $PSScriptRoot "$name/$name.csproj"
        $release = Join-Path $PSScriptRoot "$name/bin/Release"
        # The nuspec packs bin\Release\**: stale outputs would end up in the package.
        if (Test-Path $release) { Remove-Item -Recurse -Force $release }

        dotnet pack $project -c Release -o $OutputDirectory "-p:Version=$Version" "-p:DependencyVersion=$DependencyVersion" --nologo | Out-Host
        if ($LASTEXITCODE -ne 0) { throw "Pack $name failed." }
    }
}

Export-ModuleMember -Function Get-PackageIds, Resolve-Release, Assert-DependencyPublished, Invoke-NugetPack
