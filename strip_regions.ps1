param(
    [string]$Root    = 'c:\_workarea\code\BindOpen\BindOpen.Kernel\src\Data',
    [string[]]$Only  = @(),
    [switch]$DryRun
)

$ErrorActionPreference = 'Stop'

# Regex helpers. NOTE: single-quoted strings -> backslash escapes are interpreted by the regex engine.
$reRegion    = '^\s*#region\b'
$reEndRegion = '^\s*#endregion\b'
$reDashTop   = '^\s*//\s*-{4,}\s*$'   # a decorative dash banner line, e.g. "    // ----"

function Convert-Text([string]$text) {
    # Detect dominant line ending
    $crlf = [regex]::Matches($text, '\r\n').Count
    $lf   = [regex]::Matches($text, '(?<!\r)\n').Count
    $sep  = if ($crlf -ge $lf) { "`r`n" } else { "`n" }

    # Split into lines, preserving every empty line (regex split keeps all empties)
    $lines = [System.Collections.Generic.List[string]]::new(
        [System.Text.RegularExpressions.Regex]::Split($text, '\r\n|\n|\r') )

    $n    = $lines.Count
    $keep = New-Object 'bool[]' $n
    for ($i = 0; $i -lt $n; $i++) { $keep[$i] = $true }

    $removedRegion = 0
    $removedBanner = 0

    # 1) Drop #region / #endregion lines
    for ($i = 0; $i -lt $n; $i++) {
        $t = $lines[$i].Trim()
        if ($t -match '^#region\b' -or $t -match '^#endregion\b') {
            $keep[$i] = $false
            $removedRegion++
        }
    }

    # 2) Drop region-introducing banners: [dash / title / dash] where the next
    #    non-blank line is a #region line. Standalone banners are preserved.
    for ($i = 0; $i + 2 -lt $n; $i++) {
        if (-not ($keep[$i] -and $keep[$i+1] -and $keep[$i+2])) { continue }
        $a = $lines[$i].Trim()
        $b = $lines[$i+1].Trim()
        $c = $lines[$i+2].Trim()
        if ($a -match $reDashTop -and $b -match '^//' -and $b -notmatch $reDashTop -and $c -match $reDashTop) {
            $j = $i + 3
            while ($j -lt $n -and $lines[$j].Trim() -eq '') { $j++ }
            if ($j -lt $n -and $lines[$j].Trim() -match '^#region\b') {
                $keep[$i] = $false; $keep[$i+1] = $false; $keep[$i+2] = $false
                $removedBanner++
            }
        }
    }

    # 3) Keep only kept lines
    $kept = New-Object 'System.Collections.Generic.List[string]'
    for ($i = 0; $i -lt $n; $i++) { if ($keep[$i]) { $kept.Add($lines[$i]) } }

    # 4) Collapse consecutive blank lines to a single blank line
    $collapsed = New-Object 'System.Collections.Generic.List[string]'
    $prevBlank = $false
    foreach ($ln in $kept) {
        $blank = ($ln.Trim() -eq '')
        if ($blank -and $prevBlank) { continue }
        $collapsed.Add($ln)
        $prevBlank = $blank
    }

    # 5) Drop a single blank line that sits directly after a '{' line or before a '}' line
    $final = New-Object 'System.Collections.Generic.List[string]'
    for ($i = 0; $i -lt $collapsed.Count; $i++) {
        if ($collapsed[$i].Trim() -eq '') {
            $prevT = if ($i - 1 -ge 0) { $collapsed[$i-1].Trim() } else { '' }
            $nextT = if ($i + 1 -lt $collapsed.Count) { $collapsed[$i+1].Trim() } else { '' }
            if ($prevT -eq '{' -or $nextT -eq '}') { continue }
        }
        $final.Add($collapsed[$i])
    }

    [PSCustomObject]@{
        Text          = ($final -join $sep)
        RemovedRegion = $removedRegion
        RemovedBanner = $removedBanner
    }
}

function Convert-File([string]$path) {
    $bytes = [System.IO.File]::ReadAllBytes($path)

    # Detect BOM + encoding
    $hadBom       = $false
    $enc          = [System.Text.Encoding]::UTF8
    $contentStart = 0
    if ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF) {
        $hadBom = $true; $enc = [System.Text.Encoding]::UTF8; $contentStart = 3
    } elseif ($bytes.Length -ge 2 -and $bytes[0] -eq 0xFF -and $bytes[1] -eq 0xFE) {
        $hadBom = $true; $enc = [System.Text.Encoding]::Unicode; $contentStart = 2
    } elseif ($bytes.Length -ge 2 -and $bytes[0] -eq 0xFE -and $bytes[1] -eq 0xFF) {
        $hadBom = $true; $enc = [System.Text.Encoding]::BigEndianUnicode; $contentStart = 2
    }

    $text = $enc.GetString($bytes, $contentStart, $bytes.Length - $contentStart)
    $res  = Convert-Text $text

    if ($res.RemovedRegion -eq 0 -and $res.RemovedBanner -eq 0) {
        return [PSCustomObject]@{ Path = $path; Changed = $false; RemovedRegion = 0; RemovedBanner = 0 }
    }

    if (-not $DryRun) {
        $outBytes = $enc.GetBytes($res.Text)
        if ($hadBom) { $outBytes = $enc.GetPreamble() + $outBytes }
        [System.IO.File]::WriteAllBytes($path, $outBytes)
    }

    [PSCustomObject]@{ Path = $path; Changed = $true; RemovedRegion = $res.RemovedRegion; RemovedBanner = $res.RemovedBanner }
}

# --- Determine target files (only those containing a #region marker) ---
$all = Get-ChildItem -Path $Root -Filter *.cs -Recurse
if ($Only.Count -gt 0) {
    $targets = @($all | Where-Object { $Only -contains $_.FullName })
} else {
    $targets = @($all | Where-Object { (Select-String -LiteralPath $_.FullName -Pattern '^\s*#region\b' -List).Path })
}

if ($DryRun) { Write-Host 'DRY RUN - no files will be modified.' }
Write-Host ('Target files: ' + $targets.Count)

$results = foreach ($t in $targets) { Convert-File $t.FullName }

$results |
    Select-Object @{n='File';e={ Split-Path $_.Path -Leaf }}, Changed, RemovedRegion, RemovedBanner |
    Format-Table -AutoSize

Write-Host ('CHANGED FILES        : ' + (@($results | Where-Object Changed).Count))
Write-Host ('REGION LINES REMOVED: ' + (@($results | Measure-Object -Property RemovedRegion -Sum).Sum))
Write-Host ('BANNERS REMOVED     : ' + (@($results | Measure-Object -Property RemovedBanner -Sum).Sum))