# Gets the LEGO USB tower and the NXT ready for BrickCode Studio on Windows on
# ARM, where Zadig does not work: it gives them the WinUSB driver built into
# Windows and the interface GUID that libusb looks for. Start it with arm-driver.bat.
$ErrorActionPreference = 'Stop'
$guid = '{7C5B1F0E-9B3A-4D7E-9C2D-0694000180A1}'

$es = (Get-UICulture).TwoLetterISOLanguageName -eq 'es'
function Say($english, $spanish) { if ($es) { Write-Host $spanish } else { Write-Host $english } }
function Done($code) { Write-Host ''; [void](Read-Host 'Enter'); exit $code }

$me = [Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()
if (-not $me.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    Start-Process powershell -Verb RunAs -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$PSCommandPath`""
    exit
}

# On a normal PC this would take the NXT away from LEGO's own software.
if ($env:PROCESSOR_ARCHITECTURE -ne 'ARM64') {
    Say 'This script is only for Windows on ARM. See README-driver.txt.' `
        'Este script es solo para Windows en ARM. Mira LEEME-driver.txt.'
    Done 1
}

# 0001 is the USB tower, 0002 the NXT.
function Find-Lego($id) {
    Get-PnpDevice -PresentOnly | Where-Object { $_.InstanceId -like "USB\VID_0694&PID_000$id\*" } |
        Select-Object -First 1
}
function Get-Driver($instance) {
    (Get-PnpDeviceProperty -InstanceId $instance -KeyName DEVPKEY_Device_Service).Data
}

# Returns $true when the device ends up with a driver that BrickCode can use.
function Set-Driver($number, $name, $nombre) {
    $instance = (Find-Lego $number).InstanceId
    $driver = Get-Driver $instance
    if ($driver -eq 'libusbK') {
        Say "The $name already has the libusbK driver. Nothing to do." `
            "Ya está el driver libusbK para $nombre. No hay nada que hacer."
        return $true
    }

    if ($driver -ne 'WinUSB') {
        Say "Installing the WinUSB driver for the $name..." "Instalando el driver WinUSB para $nombre..."
        try {
            if (-not ('ArmDriver' -as [type])) { Add-Type -Path (Join-Path $PSScriptRoot 'arm-driver.cs') }
            [ArmDriver]::UseWinUsb($instance)
        } catch {
            Say "It could not be done automatically: $($_.Exception.Message)" `
                "No se pudo hacer automáticamente: $($_.Exception.Message)"
            Say @"

Do this in Device Manager (it opens now):
  1. Right-click the $name > Update driver.
  2. Browse my computer > Let me pick from a list.
  3. Universal Serial Bus devices > WinUsb Device > Next > Yes.
Then come back here and press Enter.
"@ @"

Haz esto en el Administrador de dispositivos (se abre ahora):
  1. Clic derecho en $nombre > Actualizar controlador.
  2. Buscar en mi equipo > Elegir en una lista.
  3. Dispositivos de bus serie universal > WinUsb Device > Siguiente > Sí.
Luego vuelve aquí y presiona Enter.
"@
            Start-Process devmgmt.msc
            [void](Read-Host 'Enter')
        }
        $instance = (Find-Lego $number).InstanceId
        if (-not $instance -or (Get-Driver $instance) -ne 'WinUSB') {
            Say "The $name still has no WinUSB driver. Unplug it, plug it in and run this again." `
                "Todavía no hay driver WinUSB para $nombre. Desconecta, vuelve a conectar y ejecuta esto otra vez."
            return $false
        }
    }

    $key = "HKLM:\SYSTEM\CurrentControlSet\Enum\$instance\Device Parameters"
    New-ItemProperty -Path $key -Name DeviceInterfaceGUIDs -PropertyType MultiString -Value $guid -Force | Out-Null
    pnputil /restart-device "$instance" | Out-Null
    Say "The $name is ready. Unplug it, plug it in again and open BrickCode Studio." `
        "Listo: $nombre. Desconecta, vuelve a conectar y abre BrickCode Studio."
    return $true
}

$found = $false
$failed = $false
if (Find-Lego 1) {
    $found = $true
    if (-not (Set-Driver 1 'LEGO USB tower' 'la torre USB')) { $failed = $true }
}
if (Find-Lego 2) {
    $found = $true
    if (-not (Set-Driver 2 'NXT' 'el NXT')) { $failed = $true }
}
if (-not $found) {
    Say 'Neither the LEGO USB tower nor the NXT is plugged in. Plug it in and run this again.' `
        'No está conectada la torre USB de LEGO ni el NXT. Conecta y vuelve a ejecutar esto.'
    Done 1
}

# BrickCode needs the 64-bit (x64) Python: its libusb cannot load in an ARM64 one.
try { $python = py -c 'import sysconfig; print(sysconfig.get_platform())' 2>$null } catch { $python = $null }
if ($python -ne 'win-amd64') {
    Say 'Also install Python "Windows installer (64-bit)" from python.org, not the ARM64 one.' `
        'Además instala Python "Windows installer (64-bit)" de python.org, no el ARM64.'
}
if ($failed) { Done 1 }
Done 0
