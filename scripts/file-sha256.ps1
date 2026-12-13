# SHA-256 without a dependency on Microsoft.PowerShell.Utility's Get-FileHash cmdlet.
# Callers supply absolute filesystem paths. OpenRead treats the path literally.
function Get-IndustrialFileSha256 {
    param([Parameter(Mandatory=$true)][string] $LiteralPath)

    $stream = [System.IO.File]::OpenRead($LiteralPath)
    try {
        $algorithm = [System.Security.Cryptography.SHA256]::Create()
        try {
            $digest = $algorithm.ComputeHash($stream)
            return [System.BitConverter]::ToString($digest).Replace('-', '').ToLowerInvariant()
        } finally {
            $algorithm.Dispose()
        }
    } finally {
        $stream.Dispose()
    }
}
