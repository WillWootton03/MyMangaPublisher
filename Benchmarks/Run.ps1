param(
    [string]$UnityData = 'C:\Program Files\Unity\Hub\Editor\6000.5.6f1\Editor\Data',
    [string]$Output = (Join-Path $PSScriptRoot 'ListTimings.csv'),
    [switch]$ExampleOnly
)
$ErrorActionPreference = 'Stop'
$mono = Join-Path $UnityData 'MonoBleedingEdge\bin\mono.exe'
$mcs = Join-Path $UnityData 'MonoBleedingEdge\lib\mono\4.5\mcs.exe'
$sources = (Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot '..\Assets\Contracts\Runtime') -Filter '*.cs').FullName
$program = Join-Path $PSScriptRoot 'ContractBenchmark.cs'
$binary = Join-Path ([IO.Path]::GetTempPath()) ("Payroll-" + [guid]::NewGuid() + ".exe")
try {
    & $mono $mcs -langversion:7.2 -optimize+ "-out:$binary" $program @sources
    if ($LASTEXITCODE -ne 0) { throw 'Compile failed' }
    if ($ExampleOnly) {
        & $mono $binary --example (Join-Path $PSScriptRoot 'WeeklyExample.csv')
    } else {
        & $mono $binary $Output
    }
    if ($LASTEXITCODE -ne 0) { throw 'Benchmark failed' }
} finally {
    if (Test-Path -LiteralPath $binary -PathType Leaf) { Remove-Item -LiteralPath $binary }
}
