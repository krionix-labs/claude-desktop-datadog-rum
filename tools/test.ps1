# Run in Windows PowerShell 5.1 after build.cmd. No client installation required.
$ErrorActionPreference = 'Stop'
$exe = Join-Path $PSScriptRoot 'ClaudeTelemetryInspector.exe'
function Invoke-Inspector($folder, $name) {
    $out = Join-Path $folder $name
    $argsList = @('--en','--json', ('"' + $out + '"'), ('"' + $folder + '"'))
    $process = Start-Process -FilePath $exe -ArgumentList $argsList -PassThru -Wait
    return $process.ExitCode
}
function Assert-Result($ok, $label) {
    if (!$ok) { throw $label }
}
function Write-ExampleArchive($path) {
    $modules = [ordered]@{
        'shared-160-test.js' = 'var az=gB(vc,Sp.O11Y_INTERNALS);function vc(e){mx.addAction(e)}'
        'shared-3-test.js' = 'import{az as RZ}from"./shared-160-test.js";var az=(x)=>other.reportSpan(x);az("test.unrelated");RZ("test.linked");RZ("test.linked")'
        'index-test.js' = 'import{az}from"./shared-160-test.js";az("test.ok");const sdk="@sentry/core";const m="mcp.posthog.com";const privateData="private-sentinel"'
    }
    $entries = [ordered]@{}
    $offset = 0
    foreach ($item in $modules.GetEnumerator()) {
        $size = [Text.Encoding]::UTF8.GetByteCount($item.Value)
        $entries[$item.Key] = @{size=$size; offset=[string]$offset}
        $offset += $size
    }
    $json = ConvertTo-Json -InputObject @{files=$entries} -Depth 6 -Compress
    $header = [Text.Encoding]::UTF8.GetBytes($json)
    $writer = [IO.BinaryWriter]::new([IO.File]::Create($path))
    try {
        $padding = (4 - $header.Length % 4) % 4
        $writer.Write([int]4)
        $writer.Write([int]($header.Length+8+$padding))
        $writer.Write([int]($header.Length+4+$padding))
        $writer.Write([int]$header.Length)
        $writer.Write($header)
        $writer.Write([byte[]]::new($padding))
        foreach ($js in $modules.Values) { $writer.Write([Text.Encoding]::UTF8.GetBytes($js)) }
    } finally { $writer.Dispose() }
}

$folder = Join-Path ([IO.Path]::GetTempPath()) ('krionix-test-' + [guid]::NewGuid().ToString())
[IO.Directory]::CreateDirectory($folder) | Out-Null
$path = Join-Path $folder 'ion-dist.asar'
try {
    Write-ExampleArchive $path
    Assert-Result ((Invoke-Inspector $folder 'report.json') -eq 0) 'archive'
    $json = Get-Content -Raw -Encoding UTF8 (Join-Path $folder 'report.json')
    $scan = ($json | ConvertFrom-Json).Result
    Assert-Result (@($scan.Literal.PSObject.Properties).Count -eq 2) 'reference search'
    Assert-Result ($scan.Linked.'test.linked' -eq 2) 'alias import'
    Assert-Result ($null -eq $scan.Linked.'test.unrelated') 'unrelated local function'
    Assert-Result (($json.Contains('@sentry/') -and !($scan.Hits.PSObject.Properties.Name -match 'PostHog') -and $json.Contains('.reportSpan('))) 'MCP domain false positive'
    $sentry = $scan.Checks | Where-Object Name -like '*Sentry*'
    $posthog = $scan.Checks | Where-Object Name -like '*PostHog*'
    Assert-Result ($sentry.Status -eq 'Detected') 'English labels'
    Assert-Result ($sentry.Found -contains '@sentry/') 'positive marker'
    Assert-Result ($posthog.Missing.Count -eq 3) 'markers without hits'
    Assert-Result ($posthog.Status -ne $sentry.Status) 'partial coverage'
    Assert-Result ($scan.Checks.Count -eq 33) 'full list'
    Copy-Item $path (Join-Path $folder 'app.asar')
    Assert-Result ((Invoke-Inspector $folder 'complete.json') -eq 0) 'complete coverage'
    $complete = (Get-Content -Raw -Encoding UTF8 (Join-Path $folder 'complete.json') | ConvertFrom-Json).Result
    $negative = $complete.Checks | Where-Object Name -like '*PostHog*'
    Assert-Result ($negative.Status -ne $posthog.Status -and $negative.Found.Count -eq 0) 'no match'
    Assert-Result (@($complete.Checks | Where-Object Status -eq $complete.Checks[-1].Status).Count -eq 5) 'not checked'
    Assert-Result (!$scan.Exact) 'unknown hash'
    Assert-Result (!$json.Contains('private-sentinel') -and !$json.Contains('krionix-test-')) 'export'
    Assert-Result ((Invoke-Inspector $folder 'report.json') -eq 1) 'existing report'
    [IO.File]::WriteAllText($path,'not asar')
    Assert-Result ((Invoke-Inspector $folder 'invalid.json') -eq 1) 'corrupt archive'
    'PASS: aliases, collisions, service rules, hash, JSON, existing report, corrupt archive'
} finally {
    Add-Type -AssemblyName Microsoft.VisualBasic
    [Microsoft.VisualBasic.FileIO.FileSystem]::DeleteDirectory($folder,'OnlyErrorDialogs','SendToRecycleBin')
}
