# Run from a parent directory when a newer compatible SDK is installed.
$ErrorActionPreference = 'Stop'
$build = Join-Path $PSScriptRoot 'build'
$exe = Join-Path $build 'OneMoreBox.exe'
$data = Join-Path $build 'data_OneMoreBox_windows_x86_64'
if (!(Test-Path -LiteralPath $exe) -or !(Test-Path -LiteralPath $data)) {
    throw 'Export the Windows .NET build first.'
}
dotnet build (Join-Path $PSScriptRoot 'OneMoreBox.csproj') -c ExportRelease
if ($LASTEXITCODE -ne 0) { throw 'Compilation failed.' }
foreach ($ext in 'dll','pdb') {
    $file = Join-Path $PSScriptRoot ".godot\mono\temp\bin\ExportRelease\OneMoreBox.$ext"
    Copy-Item -LiteralPath $file -Destination $data -Force
}
& "$PSScriptRoot/Invoke-GameChecks.ps1" -Exe $exe
