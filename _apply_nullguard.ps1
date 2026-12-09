# Applies ArgumentNullException.ThrowIfNull guards to fluent `obj?.Prop = val; return obj;` mutators.
$ErrorActionPreference = 'Stop'
$root = (Get-Location).Path
$utf8Bom = New-Object System.Text.UTF8Encoding($true)

# A fluent-mutator assignment: leading whitespace + ident + '?.Prop = ' (single '=', not '==')
$mutPat = '^(?<ident>\w+)\?\.[A-Za-z_]\w*\s*=(?!=)'

function Test-Fluent([string[]]$lines, [int]$i) {
    # The line must be an assignment via '?.' AND within 4 non-blank lines there must be 'return <ident>;'
    if ($lines[$i] -notmatch '^\s+(?<ident>\w+)\?\.[A-Za-z_]\w*\s*=(?!=)') { return $null }
    $ident = $Matches['ident']
    $nb = 0; $j = $i + 1
    while ($j -lt $lines.Count -and $nb -lt 4) {
        $t = $lines[$j].Trim()
        if ($t -ne '') {
            if ($t -match ('^return\s+' + [regex]::Escape($ident) + '\s*;')) { return $ident }
            $nb++
        }
        $j++
    }
    return $null
}

$files = Get-ChildItem -Path $root -Recurse -Filter *.cs | Where-Object { $_.Name -match 'xtensions' } | Sort-Object FullName
$totalMutations = 0; $filesEdited = 0; $usingAdded = 0; $skipped = 0

foreach ($f in $files) {
    $lines = @(Get-Content -LiteralPath $f.FullName)

    # Collect mutation indices + ident
    $mutIdx = @{}
    for ($i = 0; $i -lt $lines.Count; $i++) {
        $ident = Test-Fluent $lines $i
        if ($ident) { $mutIdx[$i] = $ident }
    }
    if ($mutIdx.Count -eq 0) { $skipped++; continue }

    # Build new lines with the ThrowIfNull inserted and '?.' -> '.'
    $new = New-Object System.Collections.Generic.List[string]
    for ($i = 0; $i -lt $lines.Count; $i++) {
        if ($mutIdx.ContainsKey($i)) {
            $ident = $mutIdx[$i]
            $trimmed = $lines[$i].TrimStart()
            $indent = $lines[$i].Substring(0, $lines[$i].Length - $trimmed.Length)
            $new.Add($indent + 'ArgumentNullException.ThrowIfNull(' + $ident + ');')
            $new.Add([regex]::Replace($lines[$i], '^(\s*)(\w+)\?\.', '$1$2.', 1))
        } else {
            $new.Add($lines[$i])
        }
    }

    # Ensure 'using System;' present
    $hasUsing = $false
    foreach ($l in $new) { if ($l -match '^\s*using\s+System\s*;\s*$') { $hasUsing = $true; break } }
    if (-not $hasUsing) {
        $lastUsing = -1
        for ($i = 0; $i -lt $new.Count; $i++) { if ($new[$i] -match '^\s*using\s+.+;\s*$') { $lastUsing = $i } }
        $final = New-Object System.Collections.Generic.List[string]
        if ($lastUsing -lt 0) {
            # No usings at all: put 'using System;' at the very top
            $final.Add('using System;')
            foreach ($l in $new) { $final.Add($l) }
        } else {
            for ($i = 0; $i -lt $new.Count; $i++) {
                $final.Add($new[$i])
                if ($i -eq $lastUsing) { $final.Add('using System;') }
            }
        }
        $new = $final
        $usingAdded++
    }

    # SELF-VERIFY before writing
    $added = [regex]::Matches(($new -join "`n"), 'ArgumentNullException\.ThrowIfNull').Count
    if ($added -lt $mutIdx.Count) { throw ("VERIFY FAIL throwcount=" + $added + " < " + $mutIdx.Count + " in " + $f.Name) }
    $remaining = 0
    for ($i = 0; $i -lt $new.Count; $i++) { if (Test-Fluent $new $i) { $remaining++ } }
    if ($remaining -gt 0) { throw ("VERIFY FAIL remaining=" + $remaining + " in " + $f.Name) }
    $hasUsing2 = $false
    foreach ($l in $new) { if ($l -match '^\s*using\s+System\s*;\s*$') { $hasUsing2 = $true; break } }
    if (-not $hasUsing2) { throw ("VERIFY FAIL no-using in " + $f.Name) }

    [System.IO.File]::WriteAllLines($f.FullName, $new, $utf8Bom)
    $filesEdited++
    $totalMutations += $mutIdx.Count
    Write-Output ("OK   " + $f.FullName.Substring($root.Length + 1) + "   mutations=" + $mutIdx.Count + "   usingAdded=" + (-not $hasUsing))
}

Write-Output ("==== DONE filesEdited=" + $filesEdited + "   totalMutations=" + $totalMutations + "   usingAdded=" + $usingAdded + "   skippedFiles=" + $skipped + " ====")