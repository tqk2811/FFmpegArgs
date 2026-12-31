# Local pack of every published package into .\artifacts.
# Publishing is done by CI: push a tag vMAJOR.MINOR.PATCH, see "Release" in README.MD.
param([string]$Version = '0.0.0-dev')

$ErrorActionPreference = 'Stop'
Import-Module $PSScriptRoot\FunctionModule.psm1 -Force
Invoke-NugetPack -Id (Get-PackageIds) -Version $Version
