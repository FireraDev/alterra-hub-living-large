# Restores the original Subnautica player's display defaults without opening the game.
[CmdletBinding()]
param(
    [string]$BackupDirectory = (Join-Path $env:LOCALAPPDATA 'AlterraHub-DisplayBackups')
)

$ErrorActionPreference = 'Stop'

if (Get-Process -Name Subnautica -ErrorAction SilentlyContinue) {
    throw 'Close Subnautica before resetting its display settings.'
}

$registryPath = 'HKCU:\Software\Unknown Worlds\Subnautica'
$settings = [ordered]@{
    'Screenmanager Fullscreen mode_h3630240806'       = 'Screenmanager Fullscreen mode Default_h401710285'
    'Screenmanager Resolution Use Native_h1405027254' = 'Screenmanager Resolution Use Native Default_h1405981789'
    'Screenmanager Resolution Width_h182942802'       = 'Screenmanager Resolution Width Default_h680557497'
    'Screenmanager Resolution Height_h2627697771'     = 'Screenmanager Resolution Height Default_h1380706816'
}

$key = Get-Item -LiteralPath $registryPath
$available = $key.GetValueNames()
$before = [ordered]@{}
$after = [ordered]@{}

foreach ($name in $settings.Keys) {
    $defaultName = $settings[$name]
    foreach ($valueName in $name, $defaultName) {
        if ($valueName -notin $available -or $key.GetValueKind($valueName) -ne 'DWord') {
            throw "Subnautica's display values do not match the tested Windows build. Use Steam's fullscreen launch options instead."
        }
    }
    $before[$name] = $key.GetValue($name)
    $after[$name] = $key.GetValue($defaultName)
}

if ($after['Screenmanager Fullscreen mode_h3630240806'] -notin 0, 1) {
    throw 'The game has no saved fullscreen default. Set fullscreen with the launch options in Steam.'
}

[IO.Directory]::CreateDirectory($BackupDirectory) | Out-Null
$stamp = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [guid]::NewGuid().ToString('N').Substring(0, 8)
$backupFile = Join-Path $BackupDirectory "Subnautica-display-$stamp.reg"
$backupLines = @(
    'Windows Registry Editor Version 5.00'
    ''
    '[HKEY_CURRENT_USER\Software\Unknown Worlds\Subnautica]'
)
foreach ($name in $before.Keys) {
    $backupLines += '"{0}"=dword:{1:x8}' -f $name, [int]$before[$name]
}
Set-Content -LiteralPath $backupFile -Value $backupLines -Encoding Unicode

foreach ($name in $after.Keys) {
    Set-ItemProperty -LiteralPath $registryPath -Name $name -Value $after[$name]
}

foreach ($name in $after.Keys) {
    if ((Get-ItemPropertyValue -LiteralPath $registryPath -Name $name) -ne $after[$name]) {
        throw "Could not verify $name. The original display values are in $backupFile."
    }
}

Write-Output "Restored Subnautica's fullscreen and resolution defaults."
Write-Output "Display settings backup: $backupFile"
