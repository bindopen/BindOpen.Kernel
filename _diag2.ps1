$ErrorActionPreference = 'Stop'
$f = 'c:\_workarea\_repos\BindOpen\BindOpen.Kernel\build_warnings.txt'

$bytes = [System.IO.File]::ReadAllBytes($f)
$utf8   = [System.Text.Encoding]::UTF8.GetString($bytes)
$cp1252 = [System.Text.Encoding]::GetEncoding(1252).GetString($bytes)

function Show([string]$t, [string]$label) {
    Write-Host "=== $label ==="
    foreach ($code in 'CS1572','CS1573','CS1591') {
        $m = [regex]::Match($t, "${code}: [^\r\n]*")
        if ($m.Success) {
            Write-Host ($m.Value)
            $i = $m.Value.IndexOf('param')
            if ($i -lt 0) { $i = $m.Value.IndexOf('publiq') }
            if ($i -ge 0) {
                $seg = $m.Value.Substring($i, [Math]::Min(28, $m.Value.Length - $i))
                $codes = ($seg.ToCharArray() | ForEach-Object { '{0:X4}' -f [int]$_ }) -join ' '
                Write-Host ("CHARCODES: " + $codes)
            }
        }
    }
}
Show $utf8   'UTF8 READ'
Show $cp1252 'CP1252 READ'

Write-Host '=== regex tests (UTF8 read) ==='
Write-Host ('CS1572 old: ' + [bool][regex]::Match($utf8, "param.{0,2}tre pour '([^']+)"))
Write-Host ('CS1572 new: ' + [bool][regex]::Match($utf8, "param pour '([^']+)"))
Write-Host ('CS1573 old: ' + [bool][regex]::Match($utf8, "param.{0,2}tre '([^']+)"))
Write-Host ('CS1573 new: ' + [bool][regex]::Match($utf8, "param.{0,8}tre '([^']+)"))
Write-Host ('CS1591 old: ' + [bool][regex]::Match($utf8, "publiqeue?ment '([^']+)"))
Write-Host ('CS1591 new: ' + [bool][regex]::Match($utf8, "publiq.{0,4}ment '([^']+)"))

Write-Host '=== regex tests (CP1252 read) ==='
Write-Host ('CS1572 new: ' + [bool][regex]::Match($cp1252, "param pour '([^']+)"))
Write-Host ('CS1573 new: ' + [bool][regex]::Match($cp1252, "param.{0,8}tre '([^']+)"))
Write-Host ('CS1591 new: ' + [bool][regex]::Match($cp1252, "publiq.{0,4}ment '([^']+)"))

$c1572 = ([regex]::Matches($utf8, "param pour '([^']+)'")).Count
Write-Host ("CS1572 new captures (utf8): " + $c1572)
