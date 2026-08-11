param(
    [Parameter(Mandatory = $true)]
    [string] $Version,

    [string] $PackageId = 'Cloris.Extensions.WinUI.Hosting',

    [int] $TimeoutSeconds = 600,

    [int] $PollIntervalSeconds = 15
)

$ErrorActionPreference = 'Stop'
$packagePath = $PackageId.ToLowerInvariant()
$versionPath = $Version.ToLowerInvariant()
$indexUri = "https://api.nuget.org/v3-flatcontainer/$packagePath/index.json"
$deadline = [DateTimeOffset]::UtcNow.AddSeconds($TimeoutSeconds)

do {
    try {
        $index = Invoke-RestMethod -Uri $indexUri
        if ($index.versions -contains $versionPath) {
            Write-Output "$PackageId $Version is available from NuGet.org."
            return
        }
    }
    catch {
        if ($_.Exception.Response.StatusCode.value__ -ne 404) {
            throw
        }
    }

    Start-Sleep -Seconds $PollIntervalSeconds
}
while ([DateTimeOffset]::UtcNow -lt $deadline)

throw "$PackageId $Version did not become available from NuGet.org within $TimeoutSeconds seconds."
