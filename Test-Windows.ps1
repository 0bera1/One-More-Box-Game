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
$log = "test-$([guid]::NewGuid().ToString('N')).log"
$game = Start-Process -FilePath $exe -WorkingDirectory $build -ArgumentList "--headless --fixed-fps 60 --quit-after 16000 --log-file $log -- --test" -WindowStyle Hidden -PassThru -Wait
$output = Get-Content -LiteralPath (Join-Path $build $log) -Raw
Write-Output $output
if ($game.ExitCode -ne 0 -or $output -match 'FAIL|ERROR:' -or $output -notmatch 'ALL TESTS PASSED') {
    throw 'Game checks failed or timed out.'
}
