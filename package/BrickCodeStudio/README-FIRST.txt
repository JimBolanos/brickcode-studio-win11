BrickCode Studio 2.12.0 - Windows edition
RCX, Scout, Spybot, NXT, EV3, BOOST, SPIKE Essential, Technic Hub,
SPIKE Prime, Robot Inventor, City Hub, WeDo 2.0
=====================================================================

Everything you need is in this folder. There is no installer: unzip and run.

The app speaks English and Spanish: press EN / ES in the top right corner
of HOME. (The block editors are in English.)

When there is a newer version, HOME says so (top left) and About has a
"Check for updates" button. They only open the download page.

To update: close the app, download BrickCodeStudio-Windows-completo.zip from
the latest release and replace your old BrickCodeStudio folder with the new
one. Move your own programs out of the folder first. Your settings are kept and
the tower driver stays installed.

Each program has its own tab: + or Open add one, x closes it. The tabs that
have a file come back the next time you start.

"Datalog", next to "Clear" above the console (also in Tools), reads the RCX
datalog. Then two buttons beside it save it:
"Save CSV..." for spreadsheets, and "Save text..." for plain lines, the format
of nqc -datalog_full and BricxCC.

"Watch" shows the sensors and motors live, while no program runs: in Tools for
the RCX (USB tower) and the NXT (USB cable, "NXT Watch"), and with the Watch
button in the block editors of the hubs, the EV3 and the WeDo 2.0.


BEFORE YOU START
----------------

  1) The LEGO IR TOWER.

     The RCX and the Scout have no data cable. There is no USB socket on
     the brick. Everything - the program, the firmware, remote commands -
     travels as infrared light, the way a TV remote works:

         your PC  --USB-->  IR tower  ))) infrared (((  -->  RCX / Scout

     Without a tower this editor still writes and compiles NQC perfectly
     well, but nothing ever reaches the brick.

     USB tower     part x431c01, came in sets 3804, 9786 and 9794.
                   Powered by USB. ID 0694:0001. This is the one this
                   package is set up for, and the one that needs the
                   driver in step 2.

     Serial tower  part 9713, DE-9 connector, came in 9719, 9785, 9790
                   and 9793. Needs a 9 V battery. If that is yours, you
                   need no driver and no Python: type its port (COM1,
                   say) into "Tower port" under Settings and nqc does
                   everything.

  A Spybot uses the same tower as the RCX (see "USING A SPYBOT").

  1b) NXT, EV3 or a Powered Up hub instead of an RCX? You do not need
     the tower. The NXT plugs in with its own USB cable (see "USING AN
     NXT"). The EV3 and the hubs run Pybricks (see "USING PYBRICKS").

  2) Python 3, from the Microsoft Store (search for "Python 3.13" or
     newer). It is the one piece that cannot be bundled. Everything else
     is here: nqc, the firmware files, the libraries and the driver.
     On Windows on ARM read WINDOWS ON ARM below first.


WINDOWS ON ARM
--------------

  Tried on Windows 11 ARM in a UTM virtual machine, with the USB tower and
  an RCX, and with an NXT by USB. Not tried on a physical ARM PC. Two things
  change there:

  * Python: take "Windows installer (64-bit)" from python.org, not the
    ARM64 one and not the Microsoft Store one.
  * USB driver: do not use Zadig. Double-click  driver\arm-driver.bat
    (step 2 below). See  driver\README-driver.txt


STEPS
-----

  1. Plug the USB IR tower into the computer.

  2. Install the tower driver:
     open  driver\  and follow  driver\README-driver.txt
     (it is Zadig, it takes a minute).
     On Windows on ARM: double-click driver\arm-driver.bat instead.

  3. Double-click  BrickCodeStudio.exe

  4. In the program, press "Test tools".
     It should find all five: nqc.exe, python, rcx_tool.py,
     libusb-1.0.dll and pyusb. (In NXT mode it checks nbc.exe and
     nxt_tool.py in the same way.)

  5. Switch the RCX on and point its IR window at the tower's, facing
     each other, 10 to 25 cm apart. Press "Test brick".
     If it answers, you are set.

     If it does not: infrared is directional and bounces off walls. Keep
     them facing each other, out of direct sunlight and from under a
     fluorescent lamp, with fresh batteries in the brick.

  6. If the RCX shows only a number and no running figure, it has no
     firmware. Open Tools (wrench) -> "Firmware...",
     keep firm0328.lgo and press "Install firmware".
     It takes 3 to 5 minutes. Do not move the RCX.

  7. Write your program and press F5.


IF YOU WOULD RATHER DRAG BLOCKS THAN TYPE
-----------------------------------------

  File -> Block editor...  opens  blocks\brickcode-blocks.html  in your
  browser. Drag the blocks together, press Save, then open that .nqc
  file here and press F5 as usual.

  It works with no internet: the whole editor is that one file.

  In RCX / Scout mode it writes NQC. In NXT mode (pick NXT as the brick,
  or click NXT in the side bar) File -> Block editor (NXT)... opens the
  NXC version of the editor instead.

  Saved programs keep their blocks inside, in a comment at the end, so
  you can open the same file in the editor again later and carry on
  building instead of starting over.


USING A SPYBOT (SPYBOTICS)
--------------------------

  1. Click the SPYBOT card. The code editor opens with Target set to Spy
     and a starter program for its two motors.
  2. To build with blocks instead: BLOCKS in the bottom bar ->
     "Spybot - NQC blocks". Save there, open the .nqc here, press F5.

  It travels by infrared, like the RCX. The programs compile with
  nqc -TSpy, but this has not been tried on a real Spybot yet.


USING AN NXT
------------

  1. Plug the NXT into the PC with its USB cable and switch it on.
  2. Pick  NXT  as the brick (side bar or the Brick box). The editor
     switches to NXC and loads a "Hello NXT!" sample.
  3. Press "Test brick": it reports the protocol, the firmware and the
     battery, and the NXT beeps.
  4. Press F5. nbc.exe compiles the program, nxt_tool.py sends it over
     USB, and with Run it starts on the brick.

  The USB driver. Windows must give the NXT a libusb-compatible driver.
  If you already use NXT-G, NXT-Scratch or BricxCC on this PC, check
  first: it may already be WinUSB, which is exactly what is needed, and
  nothing has to be changed. Only if Test brick says it cannot open the
  NXT, run  driver\zadig-2.9.exe, choose "NXT" in the list and install
  WinUSB. NXT-G and the LEGO software need their own driver, so do NOT
  replace it on a PC where you still use them.

  Tools for the NXT (side bar, or Settings):
    NXT Explorer  name, firmware, battery, the files on the NXT; send,
                  run and delete programs, and save a file to the PC.
    NXT datalog   saves the .csv files your program recorded on the NXT
                  (see examples\datalog.nxc).
    NXT Screen    the NXT display live, with its four buttons (mouse, or
                  the arrows, Enter and Esc). It uses the USB link, so
                  close it before compiling, and close the Explorer too.
  If a command says "operation not supported": unplug the NXT, plug it
  in again (same port) and retry.

  Test the whole chain first with  test-nxt.bat  (it uses nxt-test\).
  The NXT must have firmware 1.28 or newer; 1.31 is the one tested.


USING A WEDO 2.0 HUB
--------------------

  Click the WEDO 2.0 card. The block editor opens in Chrome, or in Edge.
  Press the green button on the hub, then "Connect hub", then "Run".
  The program runs on this computer, so keep the page open. No firmware
  is installed. Use fresh batteries with motors from other sets.


USING PYBRICKS (EV3, BOOST, CITY, ESSENTIAL, TECHNIC, SPIKE, INVENTOR)
----------------------------------------------------------------------

  These bricks run Python through the Pybricks firmware.

  1. Install Pybricks on the brick, once, from https://code.pybricks.com
     (BrickCode Studio does not install or change any firmware).
  2. In BrickCode Studio click the card of your brick. The block editor
     opens in Chrome, or in Edge if Chrome is not installed.
  3. Turn the brick on. Press "Connect hub" (EV3: "USB" or "Bluetooth")
     and then "Run on hub" / "Run on EV3" (or F5).

  No driver and no Python are needed for this.
  The EV3 needs Pybricks 4 to be run this way. With the older microSD
  Pybricks, press "Copy Python" and save it as main.py.

  The SPIKE Essential hub (two ports, A and B) has not been tried with a
  real hub yet.

  Pybricks is by Laurens Valk, David Lechner and the Pybricks community.
  Thank you. https://pybricks.com


THANKS
------

  Dave Baum, creator of NQC.
  John Hansen, creator of NXC and nbc.


WHAT IS IN HERE
---------------

  BrickCodeStudio.exe   the editor
  blocks\               the visual block editors (NQC, NXC, Pybricks), offline
  nqc.exe               the NQC compiler (RCX, Scout, Spybot)
  nbc.exe               the NXC compiler (NXT)
  nxt_tool.py           what talks to the NXT over USB
  test-nxt.bat          tests the NXT end to end
  rcx_tool.py           what talks to the USB tower
  usb\                  pyusb, already bundled (no pip needed)
  libusb-1.0.dll        the USB library rcx_tool uses
  firmware\             firm0309 (RCX 1.0), firm0328 (RCX 2.0), firm0332
  driver\               Zadig, arm-driver.bat (ARM) and the instructions
  examples\             NQC example programs
  licenses\             the licence of every piece


WHY rcx_tool.py IS NEEDED AND nqc ALONE IS NOT
----------------------------------------------

  On Windows, nqc opens the tower as \\.\LEGOTOWER1, which is LEGO's own
  driver. That driver was never signed for 64-bit Windows 10 or 11, so
  nqc by itself cannot download to the brick.

  So here nqc only compiles, and rcx_tool.py carries the program to the
  brick through the libusbK driver that Zadig installs.

  If your tower is SERIAL (a COM port) none of this applies: type the
  port (COM1, say) into "Tower port" under Settings and the program will
  use nqc for everything.


  (c) 2026 Jim Bolanos - MIT License
  Independent project, not affiliated with the LEGO Group.
