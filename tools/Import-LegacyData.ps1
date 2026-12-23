<#
.SYNOPSIS
Converts the old AdventData20XX.cs constants (from DummyConsoleApp) into PuzzleInputs files.
.DESCRIPTION
Existing files are kept unless -Force is given. Placeholder constants ("" or 0) are skipped.
.EXAMPLE
.\tools\Import-LegacyData.ps1 ..\DummyConsoleApp\DummyConsoleApp\AdventOfCoding\Data
#>
param(
    [Parameter(Mandatory)] [string] $LegacyDataFolder,
    [switch] $Force
)
$ErrorActionPreference = 'Stop'
$inputs = Join-Path $PSScriptRoot '..\AdventOfCoding\PuzzleInputs'
$pattern = 'const\s+(?:string|int)\s+(?<name>\w+)\s*=\s*(?:@"(?<verbatim>(?:[^"]|"")*)"|"(?<plain>(?:[^"\\]|\\.)*)"|(?<int>-?\d+))\s*;'

function Test-CanWrite([string] $path) {
    if ((Test-Path $path) -and -not $Force) {
        Write-Host "kept existing  $path"
        return $false
    }
    New-Item -ItemType Directory -Force (Split-Path $path) | Out-Null
    return $true
}

foreach ($source in Get-ChildItem $LegacyDataFolder -Filter 'AdventData*.cs') {
    $year = $source.BaseName -replace '\D'
    $code = [IO.File]::ReadAllText($source.FullName)
    foreach ($match in [regex]::Matches($code, $pattern)) {
        $name = $match.Groups['name'].Value
        if ($match.Groups['verbatim'].Success) { $value = $match.Groups['verbatim'].Value.Replace('""', '"') }
        elseif ($match.Groups['plain'].Success) { $value = [regex]::Unescape($match.Groups['plain'].Value) }
        else { $value = $match.Groups['int'].Value }

        if ($value -eq '' -or $value -eq '0') {
            Write-Host "no data        $year $name"
            continue
        }
        $target = Join-Path $inputs "$year\$name.txt"
        if (Test-CanWrite $target) {
            [IO.File]::WriteAllText([IO.Path]::GetFullPath($target), $value)
            Write-Host "imported       $year $name"
        }
    }
}

foreach ($folder in Get-ChildItem $LegacyDataFolder -Directory -Filter 'AdventData*Files') {
    $year = $folder.Name -replace '\D'
    foreach ($file in Get-ChildItem $folder.FullName -File) {
        $target = Join-Path $inputs "$year\$($file.Name)"
        if (Test-CanWrite $target) {
            Copy-Item $file.FullName $target -Force
            Write-Host "copied         $year $($file.Name)"
        }
    }
}
