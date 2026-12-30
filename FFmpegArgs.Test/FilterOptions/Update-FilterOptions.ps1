<#
.SYNOPSIS
    Rebuilds FilterOptions.txt, the option table that HandwrittenFilterOptionTest compares the filter setters with.
.DESCRIPTION
    Runs "ffmpeg -h filter=<name>" for every filter name found in the hand-written filter projects.
    The tests only read the text file, so ffmpeg is needed here and nowhere else.
.PARAMETER FFmpeg
    Path of the ffmpeg binary. Its shared libraries must be reachable (same folder or PATH).
#>
param(
    [Parameter(Mandatory = $true)][string]$FFmpeg
)
$ErrorActionPreference = 'Stop'
$root = Split-Path (Split-Path $PSScriptRoot)

$names = Get-ChildItem $root -Directory -Filter 'FFmpegArgs.Filters.*' |
    Where-Object { $_.Name -ne 'FFmpegArgs.Filters.Generated' } |
    ForEach-Object { Get-ChildItem (Join-Path $_.FullName 'Filters') -Recurse -Filter '*.cs' } |
    ForEach-Object { [regex]::Matches([IO.File]::ReadAllText($_.FullName), ':\s*base\(\$?"([a-z0-9_]+)"') } |
    ForEach-Object { $_.Groups[1].Value } |
    Sort-Object -Unique

function Get-PadType([string[]]$help, [string]$section) {
    $types = @()
    $inside = $false
    foreach ($line in $help) {
        if ($line -match '^    (Inputs|Outputs):') { $inside = $Matches[1] -eq $section; continue }
        if ($line -match '^\S') { $inside = $false }
        if (-not $inside) { continue }
        if ($line -match '^\s+dynamic') { return '*' }
        if ($line -match '^\s+#\d+: .* \((video|audio)\)') { $types += $Matches[1] }
    }
    if ($types.Count -eq 0) { return '-' }
    return $types -join ','
}

$output = New-Object System.Collections.Generic.List[string]
$version = (& $FFmpeg -hide_banner -version)[0] -replace ' Copyright.*', ''
$output.Add("# $version, written by Update-FilterOptions.ps1")
$output.Add('# F <name> <inputs> <outputs> <features>, then its options: <name|alias> <type> <min> <max> <constant=value,...>')
foreach ($name in $names) {
    $help = @(& $FFmpeg -hide_banner -h "filter=$name")
    if (-not ($help -match "^Filter $name\s*$")) {
        $output.Add("# not in this build: $name")
        continue
    }
    $features = @()
    if ($help -match "timeline through the 'enable' option") { $features += 'timeline' }
    if ($help -match '^\s+slice threading supported') { $features += 'slice' }
    if ($features.Count -eq 0) { $features += '-' }
    $output.Add("F`t$name`t$(Get-PadType $help 'Inputs')`t$(Get-PadType $help 'Outputs')`t$($features -join ',')")

    $options = New-Object System.Collections.Generic.List[object]
    $current = $null
    foreach ($line in $help) {
        if ($line -match '^ {2,3}-?([A-Za-z0-9_-]+)\s+(\[?)<([a-z_0-9]+)\s*>\s*\]?\s*([.A-Z]{10,12}) ?(.*)$') {
            $option = $Matches[1]; $type = $Matches[3]; $text = $Matches[5].Trim()
            if ($Matches[2]) { $type += '[]' }
            $current = $null
            # The framesync section repeats options that the filter itself already printed.
            if ($options | Where-Object { $_.Names -ccontains $option }) { continue }
            $min = ''; $max = ''
            if ($text -match '\(from (\S+) to (\S+)\)') { $min = $Matches[1]; $max = $Matches[2] }
            $previous = if ($options.Count -gt 0) { $options[$options.Count - 1] } else { $null }
            # An alias is printed right after its option, with the same type and the same description.
            # Options such as 0m and 1m, or in_transfer and out_transfer, share a description but are not aliases.
            $isSibling = $previous -and ($previous.Names[0] -replace '\d|^in_|^out_', '#') -ceq ($option -replace '\d|^in_|^out_', '#')
            if ($previous -and -not $isSibling -and $previous.Type -eq $type -and $previous.Text -eq $text -and $text -match '^[^(]') {
                $previous.Names += $option
                continue
            }
            $current = @{ Names = @($option); Type = $type; Min = $min; Max = $max; Text = $text; Constants = @() }
            $options.Add($current)
        }
        elseif ($current -and $line -match '^ {5}(\S+)\s+(?:(-?[0-9][0-9.e+-]*)\s+)?[.A-Z]{10,12}(?: |$)') {
            $current.Constants += "$($Matches[1])=$($Matches[2])"
        }
        elseif ($line -match '^\S') { $current = $null }
    }
    foreach ($option in $options) {
        $output.Add("`t$($option.Names -join '|')`t$($option.Type)`t$($option.Min)`t$($option.Max)`t$($option.Constants -join ',')".TrimEnd())
    }
}
[IO.File]::WriteAllText((Join-Path $PSScriptRoot 'FilterOptions.txt'), (($output -join "`r`n") + "`r`n"))
