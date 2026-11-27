# fix_xml_docs.ps1 — bulk-fix CS1572 / CS1573 / CS1591 from build_warnings.txt
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$warnFile = Join-Path $root 'build_warnings.txt'

# --- 1. parse warnings ---
$warnings = @{}   # file -> list of [pscustomobject]@{Line;Code;Param;Member}
foreach ($raw in (Get-Content $warnFile | Select-Object -Unique)) {
    if ($raw -match '^(?<file>.+?)\((?<line>\d+),\d+\): warning (?<code>CS\d+): (?<msg>.*)$') {
        $file = $Matches['file']; $line = [int]$Matches['line']; $code = $Matches['code']; $msg = $Matches['msg']
        $param = $null; $member = $null
        if ($code -eq 'CS1572' -and $msg -match "param pour '([^']+)") { $param = $Matches[1] }
        elseif ($code -eq 'CS1573' -and $msg -match "param.{0,2}tre '([^']+)'") { $param = $Matches[1] }
        elseif ($code -eq 'CS1591' -and $msg -match "publiqueu?ment '([^']+)") { $member = $Matches[1] }
        if ($null -eq $param -and $null -eq $member) { continue }
        if (-not $warnings.ContainsKey($file)) { $warnings[$file] = New-Object System.Collections.Generic.List[object] }
        $key = "$($line)|$($code)|$($param)|$($member)"
        if (($warnings[$file] | Where-Object { $_.Key -eq $key }) -eq $null) {
            $warnings[$file].Add([pscustomobject]@{ Key = $key; Line = $line; Code = $code; Param = $param; Member = $member })
        }
    }
}

# --- helpers ---
function IsCodeLine([string]$t) {
    if ($t.Contains('{') -or $t.Contains('}') -or $t.Contains(';')) { return $true }
    if ($t.StartsWith('//') -or $t.StartsWith('#')) { return $true }
    return $false
}
# find the /// doc block immediately above line $L (1-based); returns @{Top;Bottom} (0-based indices) or $null
function FindDocBlock([string[]]$src, [int]$L) {
    $j = $L - 2
    while ($j -ge 0) {
        $t = $src[$j].Trim()
        if ($t.StartsWith('///')) {
            $top = $j
            while ($top -gt 0 -and $src[$top - 1].Trim().StartsWith('///')) { $top-- }
            return [pscustomobject]@{ Top = $top; Bottom = $j }
        }
        if ($t -eq '' -or $t.StartsWith('[')) { $j--; continue }
        if (IsCodeLine $t) { return $null }
        $j--
    }
    return $null
}
function DocText([string]$p) {
    switch -Regex ($p) {
        '^scope$' { return 'The scope of this instance.' }
        '^log$' { return 'The log to record events.' }
        '^varSet$' { return 'The variable set used for rule evaluation.' }
        '^meta$|^metaData$' { return 'The meta data.' }
        '^schema$|^defaultSchema$' { return 'The schema to consider.' }
        '^name$' { return 'The name.' }
        '^value$' { return 'The value.' }
        default { return "The $p parameter." }
    }
}
function XmlEscape([string]$s) { return $s.Replace('&', '&amp;').Replace('<', '&lt;').Replace('>', '&gt;') }

# --- 2. process each file ---
$utf8Bom = New-Object System.Text.UTF8Encoding($true)
$fixedFiles = 0; $opsTotal = 0; $skipped = 0
foreach ($file in ($warnings.Keys | Sort-Object)) {
    $src = [System.IO.File]::ReadAllLines($file)
    $ops = @()   # @{Type='del';A;B} or @{Type='ins';At;Lines}
    foreach ($w in $warnings[$file]) {
        if ($w.Code -eq 'CS1572') {
            $idx = $w.Line - 1
            if ($idx -lt 0 -or $src[$idx] -notmatch [regex]::Escape("param name=`"$($w.Param)`"")) { $skipped++; continue }
            $end = $idx
            if (-not $src[$idx].Contains('</param>') -and $end + 1 -lt $src.Count) {
                if ($src[$end + 1] -match '</param>') { $end++ } else { $skipped++; continue }
            }
            $ops += [pscustomobject]@{ Type = 'del'; At = $idx; End = $end }
        }
        elseif ($w.Code -eq 'CS1573') {
            $blk = FindDocBlock $src $w.Line
            if ($null -eq $blk) { $skipped++; continue }
            $blockSrc = $src[$blk.Top..$blk.Bottom]
            if ($blockSrc -join "`n" -match [regex]::Escape("param name=`"$($w.Param)`"")) { $skipped++; continue }
            $anchor = $null
            for ($i = $blk.Bottom; $i -ge $blk.Top; $i--) {
                if ($src[$i] -match '</summary>') { $anchor = $i; break }
            }
            if ($null -eq $anchor) { $anchor = $blk.Bottom }
            $indent = ([regex]::Match($src[$anchor], '^\s*')).Value
            $ops += [pscustomobject]@{ Type = 'ins'; At = $anchor; Lines = @("$indent/// <param name=`"$($w.Param)`">$(DocText $w.Param)</param>") }
        }
        elseif ($w.Code -eq 'CS1591') {
            $blk = FindDocBlock $src $w.Line
            $esc = XmlEscape $w.Member
            if ($null -ne $blk) {
                $indent = ([regex]::Match($src[$blk.Top], '^\s*')).Value
                $ops += [pscustomobject]@{ Type = 'ins'; At = $blk.Top - 1; Lines = @("$indent/// <summary>$esc.</summary>") }
            }
            else {
                $idx = $w.Line - 1
                $indent = if ($idx -lt $src.Count) { ([regex]::Match($src[$idx], '^\s*')).Value } else { '        ' }
                $ops += [pscustomobject]@{ Type = 'ins'; At = $idx - 1; Lines = @("$indent/// <summary>$esc.</summary>") }
            }
        }
    }
    if ($ops.Count -eq 0) { continue }

    # apply bottom-up
    $ops = $ops | Sort-Object -Property @{ Expression = { $_.At } }, @{ Expression = { $_.End } } -Descending
    $out = New-Object System.Collections.Generic.List[string]
    $out.AddRange([string[]]$src)
    foreach ($op in $ops) {
        if ($op.Type -eq 'del') {
            $out.RemoveRange($op.At, $op.End - $op.At + 1)
        }
        else {
            $out.InsertRange($op.At + 1, [string[]]$op.Lines)
        }
    }
    [System.IO.File]::WriteAllLines($file, [string[]]$out.ToArray(), $utf8Bom)
    $fixedFiles++; $opsTotal += $ops.Count
    Write-Host ("{0}  ops={1}" -f $file, $ops.Count)
}
Write-Host ("`nDONE files={0} ops={1} skipped={2}" -f $fixedFiles, $opsTotal, $skipped)
