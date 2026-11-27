$ErrorActionPreference = 'Stop'
$f = 'c:\_workarea\_repos\BindOpen\BindOpen.Kernel\build_warnings.txt'
Write-Host '=== first 6 lines (bracketed) ==='
Get-Content $f -Encoding UTF8 | Select-Object -First 6 | ForEach-Object { Write-Host ('[' + $_ + ']') }
Write-Host '=== first 2 CS1572 lines (bracketed) ==='
Get-Content $f -Encoding UTF8 | Where-Object { $_ -match 'CS1572' } | Select-Object -First 2 | ForEach-Object { Write-Host ('[' + $_ + ']') }
$line = (Get-Content $f -Encoding UTF8 | Where-Object { $_ -match 'CS1572' } | Select-Object -First 1)
if ($line -match '^(?<file>.+?)\((?<line>\d+),\d+\): warning (?<code>CS\d+): (?<msg>.*)$') {
    Write-Host 'OUTER MATCH OK'
    Write-Host ('file=' + $Matches['file'])
    Write-Host ('line=' + $Matches['line'])
    Write-Host ('code=' + $Matches['code'])
    Write-Host ('msg=<' + $Matches['msg'] + '>')
} else {
    Write-Host 'OUTER MATCH FAILED'
}
$test = 'La balise ''param'' est manquante pour le paramètre ''path''.'
Write-Host '=== regex test on known text ==='
Write-Host ('test1: ' + ($test -match "param.{0,2}tre pour '([^']+)"))
if ($Matches[1]) { Write-Host ('captured: ' + $Matches[1]) }
Write-Host '=== bytes of a real CS1572 msg around "param" ==='
$i = $line.IndexOf('manquante')
if ($i -ge 0) {
    $sub = $line.Substring($i, [Math]::Min(40, $line.Length - $i))
    $bytes = [System.Text.Encoding]::UTF8.GetBytes($sub)
    Write-Host ($sub)
    Write-Host (($bytes | ForEach-Object { '{0:X2}' -f $_ }) -join ' ')
}
