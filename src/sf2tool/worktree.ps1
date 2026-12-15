#Requires -Version 7.0
# Run with & in the shell that will launch the tools.
[CmdletBinding()]
param(
    [switch]$Public,
    [string]$RunDirectory
)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false # Handle git exit codes below.
$root = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$top = & git -C $root rev-parse --show-toplevel
if ($LASTEXITCODE -or [IO.Path]::GetFullPath($top) -ne $root) {
    throw 'Run the worktree helper from a Git checkout.'
}
$localRoot = Join-Path $root 'local'
$config = Join-Path $localRoot 'private-inputs.ps1'
& git -C $root check-ignore -q -- local/private-inputs.ps1
if ($LASTEXITCODE) { throw 'Expected ignored local/private-inputs.ps1' }
function Assert-PlainPath([string]$Path) {
    if ((Get-Item -Force -LiteralPath $Path -ErrorAction SilentlyContinue).Attributes -band [IO.FileAttributes]::ReparsePoint) {
        throw "Unexpected link in worktree setup: $path"
    }
}
foreach ($path in @($localRoot, $config, (Join-Path $localRoot 'tmp'))) {
    Assert-PlainPath $path
}
if (Test-Path -LiteralPath (Join-Path $localRoot '.git')) { throw 'Nested repository under local/' }

if (!$Public) {
    if (![IO.File]::Exists($config)) {
        $template = & git -C $root config --local --path --get sf2.privateInputsTemplate
        if ($LASTEXITCODE -or ![IO.Path]::IsPathFullyQualified($template) -or ![IO.File]::Exists($template)) {
            throw 'Register sf2.privateInputsTemplate in this clone or use -Public for public tools.'
        }
        [void][IO.Directory]::CreateDirectory($localRoot)
        [IO.File]::Copy($template, $config, $false)
    }
    . $config
}

$env:UV_PROJECT_ENVIRONMENT = Join-Path $root '.venv'
$env:UV_CACHE_DIR = Join-Path $localRoot 'uv-cache'
$env:TEMP = $env:TMP = [IO.Directory]::CreateDirectory((Join-Path $localRoot 'tmp')).FullName
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
foreach ($item in @{
    NUGET_PACKAGES = 'nuget-packages'
    NUGET_HTTP_CACHE_PATH = 'nuget-http-cache'
    NUGET_SCRATCH = 'nuget-scratch'
    NUGET_PLUGINS_CACHE_PATH = 'nuget-plugins-cache'
}.GetEnumerator()) {
    [Environment]::SetEnvironmentVariable($item.Key, (Join-Path $localRoot $item.Value), 'Process')
}

if ($PSBoundParameters.ContainsKey('RunDirectory')) {
    # Never reuse a previous profile or place saves in the source tree.
    if (![IO.Path]::IsPathFullyQualified($RunDirectory)) { throw 'Select an absolute run directory.' }
    $run = [IO.Path]::GetFullPath($RunDirectory)
    if ($run -notmatch '[/\\]local[/\\]runs[/\\][^/\\]+[/\\][^/\\]+$') {
        throw 'Select a fresh operator local/runs/<task>/<attempt> outside Git.'
    }
    for ($parent = [IO.Directory]::GetParent($run); $parent; $parent = $parent.Parent) {
        Assert-PlainPath $parent.FullName
        if (Test-Path -LiteralPath (Join-Path $parent.FullName '.git')) { throw 'Run directory inside Git.' }
    }
    foreach ($key in 'DOTNET_BIN','DOTNET_CLI_HOME') {
        $value = [Environment]::GetEnvironmentVariable($key)
        if (!$value -or ![IO.Path]::IsPathFullyQualified($value)) { throw "Set an absolute $key" }
    }
    if (![IO.File]::Exists($env:DOTNET_BIN) -or [IO.File]::Exists($env:DOTNET_CLI_HOME)) {
        throw 'Check the selected SDK executable and shared CLI home.'
    }
    [void](New-Item -Path $run -ItemType Directory)
    $env:APPDATA = [IO.Directory]::CreateDirectory((Join-Path $run 'roaming')).FullName
    $env:LOCALAPPDATA = [IO.Directory]::CreateDirectory((Join-Path $run 'appdata')).FullName
    $env:TEMP = $env:TMP = [IO.Directory]::CreateDirectory((Join-Path $run 'tmp')).FullName
    $env:SF2_SAVE_ROOT = Join-Path $run 'saves'
    $env:SF2_SAVE_NAMESPACE = 'controlled'
    $env:PATH = (Split-Path -Parent $env:DOTNET_BIN) + [IO.Path]::PathSeparator + $env:PATH
}
