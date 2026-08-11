param(
    [Parameter(Mandatory = $true)]
    [string] $Version,

    [string] $Configuration = 'Release',

    [string] $ArtifactsDirectory = 'artifacts/packages'
)

$ErrorActionPreference = 'Stop'
if ($PSVersionTable.PSVersion.Major -ge 7) {
    $PSNativeCommandUseErrorActionPreference = $true
}

$repositoryRoot = Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')
$artifactsPath = Join-Path $repositoryRoot $ArtifactsDirectory
$projectPath = Join-Path $repositoryRoot 'src/Extensions.WinUI.Hosting/Extensions.WinUI.Hosting.csproj'

if (Test-Path -LiteralPath $artifactsPath) {
    Remove-Item -LiteralPath $artifactsPath -Recurse -Force
}

New-Item -ItemType Directory -Path $artifactsPath | Out-Null

dotnet pack $projectPath `
    --configuration $Configuration `
    --no-build `
    -p:PackageVersion=$Version `
    -p:Version=$Version `
    --output $artifactsPath

$packages = @(Get-ChildItem -LiteralPath $artifactsPath -Filter '*.nupkg' -File)
if ($packages.Count -ne 1) {
    throw "Expected exactly one NuGet package in '$artifactsPath', but found $($packages.Count)."
}

Write-Output $packages[0].FullName
