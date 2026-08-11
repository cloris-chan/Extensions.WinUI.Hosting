param(
    [Parameter(Mandatory = $true)]
    [string] $Version,

    [string] $Configuration = 'Release',

    [string] $Platform = 'x64',

    [string] $PackageSource = 'artifacts/packages'
)

$ErrorActionPreference = 'Stop'
if ($PSVersionTable.PSVersion.Major -ge 7) {
    $PSNativeCommandUseErrorActionPreference = $true
}

$repositoryRoot = Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')
$packageSourcePath = Resolve-Path -LiteralPath (Join-Path $repositoryRoot $PackageSource)
$packages = @(Get-ChildItem -LiteralPath $packageSourcePath -Filter '*.nupkg' -File)

if ($packages.Count -ne 1) {
    throw "Expected exactly one NuGet package in '$packageSourcePath', but found $($packages.Count)."
}

Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive = [System.IO.Compression.ZipFile]::OpenRead($packages[0].FullName)

try {
    $entries = @($archive.Entries | ForEach-Object FullName)
    $requiredEntries = @(
        'analyzers/dotnet/cs/Extensions.WinUI.Hosting.Generator.dll',
        'lib/net10.0-windows10.0.26100/Extensions.WinUI.Hosting.dll',
        'LICENSE.txt',
        'README.md'
    )

    foreach ($requiredEntry in $requiredEntries) {
        if ($entries -notcontains $requiredEntry) {
            throw "Package '$($packages[0].Name)' does not contain '$requiredEntry'."
        }
    }
}
finally {
    $archive.Dispose()
}

$smokeRoot = Join-Path $repositoryRoot 'artifacts/package-smoke'
if (Test-Path -LiteralPath $smokeRoot) {
    Remove-Item -LiteralPath $smokeRoot -Recurse -Force
}

$intermediatePath = Join-Path $smokeRoot 'obj'
$outputPath = Join-Path $smokeRoot 'bin'
$generatedPath = Join-Path $smokeRoot 'generated'
$samplePath = Join-Path $repositoryRoot 'samples/HostingSample/HostingSample.csproj'
$sampleDirectory = Split-Path -Parent $samplePath

foreach ($generatedDirectory in @('bin', 'obj')) {
    $generatedDirectoryPath = Join-Path $sampleDirectory $generatedDirectory
    if (Test-Path -LiteralPath $generatedDirectoryPath) {
        Remove-Item -LiteralPath $generatedDirectoryPath -Recurse -Force
    }
}

dotnet restore $samplePath `
    -p:Platform=$Platform `
    -p:ExtensionsWinUIHostingPackageVersion=$Version `
    -p:BaseIntermediateOutputPath="$intermediatePath\" `
    -p:RestoreAdditionalProjectSources=$packageSourcePath

dotnet build $samplePath `
    --configuration $Configuration `
    --no-restore `
    -p:Platform=$Platform `
    -p:ExtensionsWinUIHostingPackageVersion=$Version `
    -p:BaseIntermediateOutputPath="$intermediatePath\" `
    -p:BaseOutputPath="$outputPath\" `
    -p:EmitCompilerGeneratedFiles=true `
    -p:CompilerGeneratedFilesOutputPath=$generatedPath

$registration = @(Get-ChildItem -LiteralPath $generatedPath -Recurse -Filter 'ExtensionsWinUIHosting.XamlMetadataProviderRegistration.g.cs' -File)
if ($registration.Count -ne 1) {
    throw "Expected the packaged source generator to emit one metadata provider registration, but found $($registration.Count)."
}
