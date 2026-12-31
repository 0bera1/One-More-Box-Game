param([Parameter(Mandatory)][string] $Exe)
$ErrorActionPreference = 'Stop'
$directory = Split-Path -Parent $Exe
foreach ($suite in @(
    @{ Flag='ui-test'; Frames=1500; Expected='UI TESTS PASSED' }
    @{ Flag='test'; Frames=24000; Expected='ALL TESTS PASSED' }
)) {
    $log = "$($suite.Flag)-$([guid]::NewGuid().ToString('N')).log"
    $arguments = "--headless --fixed-fps 60 --quit-after $($suite.Frames) --log-file $log -- --$($suite.Flag)"
    $game = Start-Process -FilePath $Exe -WorkingDirectory $directory -ArgumentList $arguments -WindowStyle Hidden -PassThru -Wait
    $output = Get-Content -LiteralPath (Join-Path $directory $log) -Raw
    Write-Output $output
    if ($game.ExitCode -ne 0 -or $output -match 'FAIL|ERROR:' -or $output -notmatch $suite.Expected) {
        throw "Game checks failed or timed out ($($suite.Flag))."
    }
}
