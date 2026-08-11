param(
    [string] $Version,
    [string] $RefName
)

$ErrorActionPreference = 'Stop'

if (-not [string]::IsNullOrWhiteSpace($Version)) {
    $resolvedVersion = $Version.Trim()
}
elseif (-not [string]::IsNullOrWhiteSpace($RefName) -and $RefName.StartsWith('v', [System.StringComparison]::OrdinalIgnoreCase)) {
    $resolvedVersion = $RefName.Substring(1)
}
else {
    throw 'A package version is required. Supply -Version or run from a v* tag.'
}

if ($resolvedVersion.StartsWith('v', [System.StringComparison]::OrdinalIgnoreCase)) {
    $resolvedVersion = $resolvedVersion.Substring(1)
}

if ($resolvedVersion -notmatch '^\d+\.\d+\.\d+([-.+][0-9A-Za-z.-]+)?$') {
    throw "Invalid package version '$resolvedVersion'. Expected a SemVer-compatible major.minor.patch value, optionally with a prerelease suffix."
}

Write-Output $resolvedVersion
