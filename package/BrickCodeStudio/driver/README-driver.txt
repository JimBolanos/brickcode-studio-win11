LEGO USB IR Tower driver
========================

  This is ONLY for the USB tower (part x431c01, ID 0694:0001).
  If yours is the serial tower (part 9713, DE-9 connector) you need none
  of this: type its COM port into Settings and you are done.

Windows 10 and 11 ship no driver for the LEGO USB tower, and LEGO's own
driver was never signed for 64-bit Windows. The way round it is to bind
the tower to libusbK, which is signed, using Zadig.

You only do this once.


WINDOWS ON ARM (instead of the steps below)
-------------------------------------------

  Zadig does not work on ARM. Use the script in this folder:

  1. Plug the USB tower in (or the NXT, switched on).
  2. Double-click  arm-driver.bat  and accept the administrator question.
  3. When it says it is ready, unplug it and plug it in again.

  It gives the tower and the NXT the WinUSB driver that Windows already has. In a
  virtual machine you may get a "USB device disconnected" message while
  it does so: accept it and connect the tower to the machine again.

  Python must be the "Windows installer (64-bit)" from python.org,
  not the ARM64 one.

  If the script fails, do it by hand:

  a. Device Manager: right-click "LEGO USB Tower" > Update driver >
     Browse my computer > Let me pick from a list > Universal Serial
     Bus devices > WinUsb Device > Next > Yes.
  b. In PowerShell, run as administrator, paste this one line:

Get-PnpDevice -PresentOnly -InstanceId 'USB\VID_0694&PID_0001*' | ForEach-Object { New-ItemProperty "HKLM:\SYSTEM\CurrentControlSet\Enum\$($_.InstanceId)\Device Parameters" -Name DeviceInterfaceGUIDs -PropertyType MultiString -Value '{7C5B1F0E-9B3A-4D7E-9C2D-0694000180A1}' -Force }

  c. Unplug the tower and plug it in again.

  For the NXT it is the same: pick the NXT in step a, and write PID_0002
  instead of PID_0001 in the line of step b.


STEPS
-----

  1. Plug the USB tower in.

  2. Right-click  zadig-2.9.exe  ->  "Run as administrator".

  3. In the menu:  Options  ->  List All Devices
     (tick it, or the tower will not be listed).

  4. Pick  "LEGO USB Tower"  from the top list.
     Check that it reads  USB ID:  0694  0001
     If it is not there, unplug the tower and plug it in again.

  5. In the box on the right, use the little arrows to choose  libusbK.

  6. Press  "Install Driver"  (or "Replace Driver" if one is already there).

  7. Wait for  "The driver was installed successfully".
     It can take half a minute. That is all.


CHECK IT WORKED
---------------

  Open BrickCode Studio, press "Test tools", then "Detect" in Settings.
  If the tower answers, the driver is in place.

  You can also check from PowerShell:

      pnputil /enum-devices /connected | Select-String -Context 2 "LEGO"


IMPORTANT
---------

  Once libusbK is bound, the tower no longer uses the default driver.
  That means BricxCC and  nqc -Susb  will NOT be able to use it.

  That is not a problem here: BrickCode Studio sends programs with
  rcx_tool.py, which talks through libusbK. nqc only compiles.

  To undo it, open Device Manager, uninstall the device with "Delete the
  driver software for this device" ticked, and plug the tower in again.

  On 64-bit Windows that does not bring BricxCC back: LEGO's own tower
  driver was never signed for it, so BricxCC cannot use the USB tower
  there with or without libusbK. A serial tower is not affected.


ABOUT ZADIG
-----------

  Zadig 2.9, by Pete Batard (Akeo). GPL v3.
  Bundled here for convenience; it is not our work.

  Site     https://zadig.akeo.ie/
  Source   https://github.com/pbatard/libwdi
  Licence  ..\licenses\zadig-LICENSE-GPL-3.0.txt

  The GPL v3 entitles you to the source: it is at the link above, in the
  project's own repository.
