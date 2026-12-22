$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$temp = if ($env:RUNNER_TEMP) { $env:RUNNER_TEMP } else { [System.IO.Path]::GetTempPath() }
$archive = Join-Path $temp 'sing-box-1.14.4-windows-amd64.zip'
Invoke-WebRequest -Uri 'https://github.com/SagerNet/sing-box/releases/download/v1.14.4/sing-box-1.14.4-windows-amd64.zip' -OutFile $archive
if ((Get-FileHash $archive -Algorithm SHA256).Hash -ne '99185d75d314a07dbba4a130c8ad986cbeb629a07927975636b341ca61f991df') { throw 'Official engine archive hash mismatch' }
$unpack = Join-Path ([System.IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString())
Expand-Archive -Path $archive -DestinationPath $unpack
try {
    $bin = Get-ChildItem $unpack -Filter sing-box.exe -Recurse | Select-Object -First 1
    if (-not $bin) { throw 'Engine missing from archive' }
    $expected = @{
        'sing-box.exe' = '8f30682ee198855440d2a7fe070d5d3653793b2d01bb8c85eea88f93bbe7c8b9'
        'libcronet.dll' = '3217c6260fbca5f16072e0b79735742f40109a63bb0ff88fd6b96dd6b54a2928'
    }
    foreach ($name in $expected.Keys) {
        $file = Join-Path $bin.DirectoryName $name
        if ((Get-FileHash $file -Algorithm SHA256).Hash -ne $expected[$name]) { throw "Engine file hash mismatch: $name" }
        Copy-Item $file (Join-Path $root "engine/$name") -Force
    }
} finally { Remove-Item $unpack -Recurse -Force }
