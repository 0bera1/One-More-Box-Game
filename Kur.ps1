# Windows x64. Run from an extracted source folder.
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$root = Join-Path $env:LOCALAPPDATA 'OneMoreBox'
New-Item -ItemType Directory -Force -Path $root | Out-Null
function Install-Component($id) {
    if (!(Get-Command winget -ErrorAction SilentlyContinue)) { throw 'Windows App Installer (winget) gerekli.' }
    winget install --id $id --exact --source winget
    if ($LASTEXITCODE -ne 0) { throw "Kurulum tamamlanamadi $id" }
}
if (!(Get-Command git -ErrorAction SilentlyContinue)) { Install-Component 'Git.Git' }
if (!(Get-Command dotnet -ErrorAction SilentlyContinue) -or !(dotnet --list-sdks | Select-String '^10\.0\.\d+ ')) {
    Install-Component 'Microsoft.DotNet.SDK.10'
    $env:Path = "$env:ProgramFiles\dotnet;$env:Path"
}
Add-Type -AssemblyName System.IO.Compression.FileSystem
function Get-GodotFile($suffix,$hash) {
    $file = "Godot_v4.8-stable_mono_$suffix"
    $path = Join-Path $root $file
    if (!(Test-Path $path) -or (Get-FileHash $path).Hash -ne $hash) {
        $ProgressPreference='SilentlyContinue'
        Invoke-WebRequest "https://github.com/godotengine/godot/releases/download/4.8-stable/$file" -OutFile $path -UseBasicParsing
    }
    if ((Get-FileHash $path).Hash -ne $hash) { throw "SHA256 hatasi $file" }
    return $path
}
$dir = Join-Path $root 'Godot_v4.8-stable_mono_win64'
$exe = Join-Path $dir 'Godot_v4.8-stable_mono_win64.exe'
if (!(Test-Path $exe)) {
    $archive = Get-GodotFile 'win64.zip' 'b541d52f0da14d4e568d1bea2a60f3d3d35fd3598d9ccf18c831ba5b276dadf6'
    Expand-Archive -Path $archive -DestinationPath $root -Force
}
$dest = Join-Path $env:APPDATA 'Godot\export_templates\4.8.stable.mono'
if (!(Test-Path "$dest\windows_release_x86_64.exe")) {
    Write-Host 'Windows export templates (~1.18 GB)...'
    $tpz = Get-GodotFile 'export_templates.tpz' 'f2c760514f465d963bd50a213e3f13c8eac1dd225cd2ed1985f854e80ff79cfd'
    New-Item -ItemType Directory -Force -Path $dest | Out-Null
    $zip = [IO.Compression.ZipFile]::OpenRead($tpz)
    try {
        foreach ($item in $zip.Entries) {
            if ($item.Name -match '^(windows_(release|debug)_x86_64(_console)?\.exe|version\.txt)$') {
                [IO.Compression.ZipFileExtensions]::ExtractToFile($item,(Join-Path $dest $item.Name),$true)
            }
        }
    } finally { $zip.Dispose() }
}
dotnet build OneMoreBox.csproj
if ($LASTEXITCODE -ne 0) { throw 'Derleme hatasi. NuGet baglantisini kontrol edin.' }
New-Item -ItemType Directory -Force -Path build | Out-Null
Start-Process -FilePath $exe -ArgumentList '--editor --path .' -WorkingDirectory $PSScriptRoot
