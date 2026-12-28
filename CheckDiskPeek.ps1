
# DiskPeek SHA-256 Verification
# Verify-DiskPeek.ps1

$ErrorActionPreference = "Stop"

$exe = Join-Path $PSScriptRoot "DiskPeek.exe"
$checksumFile = Join-Path $PSScriptRoot "DiskPeek.exe.sha256"

Write-Host ""
Write-Host "DiskPeek - SHA-256 Verification" -ForegroundColor Cyan
Write-Host "--------------------------------"

try {
    if (!(Test-Path $exe)) {
        throw "DiskPeek.exe not found."
    }

    if (!(Test-Path $checksumFile)) {
        throw "DiskPeek.exe.sha256 not found."
    }

    $expected = (Get-Content $checksumFile -Raw).Trim().Split()[0]
    $actual = (Get-FileHash $exe -Algorithm SHA256).Hash

    if ($actual -eq $expected) {
        Write-Host ""
        Write-Host "CHECKSUM VERIFIED!" -ForegroundColor Green
        Write-Host "The executable matches the published checksum."
        exit 0
    }
    else {
        Write-Host ""
        Write-Host "CHECKSUM MISMATCH!" -ForegroundColor Red
        Write-Host "Expected: $expected"
        Write-Host "Actual:   $actual"
        exit 1
    }
}
catch {
    Write-Host ""
    Write-Host "VERIFICATION ERROR" -ForegroundColor Red
    Write-Host $_.Exception.Message
    exit 2
}

