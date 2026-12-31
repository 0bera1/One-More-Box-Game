param(
    [string]$Godot = (Join-Path $env:LOCALAPPDATA 'OneMoreBox\Godot_v4.8-stable_mono_win64\Godot_v4.8-stable_mono_win64_console.exe')
)
$ErrorActionPreference = 'Stop'
$editor = (Resolve-Path -LiteralPath $Godot).Path
$build = Join-Path $PSScriptRoot 'build'
$version = (Select-String -Path (Join-Path $PSScriptRoot 'project.godot') -Pattern '^config/version="([0-9.]+)"').Matches[0].Groups[1].Value
if (!$version) { throw 'Missing release version' }
$stage = Join-Path $build "OneMoreBox-$version-Windows"
$zip = "$stage.zip"
if ((Test-Path $stage) -or (Test-Path $zip)) { throw "Existing package for $version. Keep it or move it before rebuilding." }
New-Item -ItemType Directory -Path $stage | Out-Null
$ignore = Join-Path $build '.gdignore'
if (!(Test-Path $ignore)) { New-Item -ItemType File -Path $ignore | Out-Null }
$exe = Join-Path $stage 'OneMoreBox.exe'
Push-Location $PSScriptRoot
try {
    & $editor --headless --path . --export-release Windows $exe
    if ($LASTEXITCODE -ne 0 -or !(Test-Path $exe)) { throw 'Export failed' }
    $runtime = Join-Path $stage 'data_OneMoreBox_windows_x86_64\OneMoreBox.runtimeconfig.json'
    $framework = (Get-Content $runtime -Raw | ConvertFrom-Json).runtimeOptions.includedFrameworks[0].version
    $packages = if ($env:NUGET_PACKAGES) { $env:NUGET_PACKAGES } else { Join-Path $HOME '.nuget\packages' }
    $notices = Join-Path $packages "microsoft.netcore.app.runtime.win-x64\$framework"
    foreach ($name in 'LICENSE.TXT','THIRD-PARTY-NOTICES.TXT') {
        Copy-Item -LiteralPath (Join-Path $notices $name) -Destination $stage
    }
    Copy-Item -LiteralPath 'GODOT-LICENSE.txt','GODOT-COPYRIGHT.txt' -Destination $stage
    $process = Start-Process -FilePath $exe -WorkingDirectory $stage -ArgumentList '--headless --fixed-fps 60 --quit-after 12500 --log-file package.log -- --test' -WindowStyle Hidden -PassThru -Wait
    $result = Get-Content -LiteralPath (Join-Path $stage 'package.log') -Raw
    Write-Output $result
    if ($process.ExitCode -ne 0 -or $result -match 'FAIL|ERROR:' -or $result -notmatch 'ALL TESTS PASSED') { throw 'Release test failed' }
    tar.exe -a -cf $zip --exclude=*.log --exclude=*.pdb -C $stage .
    if ($LASTEXITCODE -ne 0) { throw 'Zip failed' }
    Get-FileHash -LiteralPath $zip -Algorithm SHA256
} finally {
    Pop-Location
}
