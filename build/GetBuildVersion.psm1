# Gets the package version from a release branch, for example refs/heads/release/2.0.0-beta.
# Anything else fails, because a version published to NuGet cannot be deleted.
Function GetBuildVersion {
    Param (
        [string]$VersionString
    )

    if ($VersionString -notmatch '^refs/heads/release/(?<version>\d+\.\d+\.\d+(-[0-9A-Za-z-]+(\.[0-9A-Za-z-]+)*)?)$') {
        throw "'$VersionString' is not a release branch such as release/2.0.0 or release/2.0.0-beta."
    }

    return $matches['version']
}
