$w = dotnet build "src\Data\Data.csproj" -p:GenerateDocumentationFile=true --no-incremental --nologo 2>&1 |
    Select-String "warning CS" |
    ForEach-Object { $_.Line.Trim() } |
    Sort-Object -Unique
$w | Set-Content "cs15xx.txt"
"Count: $($w.Count)"
$w | ForEach-Object {
    if ($_ -match 'BindOpen.Kernel\\src\\(Data\\[^\s\]]+)\(\d+,') { $Matches[1] } else { 'OTHER' }
} | Group-Object | Sort-Object Count -Descending | ForEach-Object { "$($_.Count)  $($_.Name)" }
