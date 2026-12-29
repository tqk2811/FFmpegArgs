Import-Module $PSScriptRoot\FunctionModule.psm1 -Force

# Local pack of one project into .\artifacts. Publishing is done by CI, see "Release" in README.MD.
function NugetBuildSingle
{
	Invoke-NugetPack -Id $args[0]
	pause
}
