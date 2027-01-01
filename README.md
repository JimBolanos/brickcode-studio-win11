# BrickCode Studio Win11

An editor for the LEGO RCX, Scout, **Spybot** and **NXT**, for **Windows 10 and 11**, with
block editors for **Pybricks** on the **EV3**, the **BOOST Move Hub**, the
**SPIKE Essential** hub, the **Technic Hub**, the **SPIKE Prime** hub, the **Robot Inventor** hub and the **City Hub**,
and blocks for the **WeDo 2.0** hub. Write a
program, press **F5**, and it is compiled, downloaded and run on the brick:
`nqc.exe` for the RCX, Scout and Spybot, `nbc.exe` and a USB tool for the NXT. The
Pybricks editors send their programs from Chrome or Edge, over USB or Bluetooth.

This is the Windows build of [BrickCode Studio](https://github.com/JimBolanos/brickcode-studio-apple-linux),
with the same interface and the same visual block editors. It carries everything it
needs: both compilers, the RCX firmware files, the USB libraries and the tower driver.

> Continues from [rcx-tower-gui](https://github.com/JimBolanos/rcx-tower-gui), the
> earlier version of the same idea.

![BrickCode Studio on Windows: pick the brick](docs/screenshot-home-en.png)

![The code screen, writing NQC for the RCX](docs/screenshot-nqc-en.png)

Prefer dragging blocks to typing? **File → Block editor…** opens it in Chrome or
Edge (your default browser if neither is found). It writes NQC for the RCX and
Scout, or NXC when the brick is set to NXT. With the target on `Spy` it opens the
Spybot's own blocks.

![The visual block editor, writing NQC](docs/screenshot-blocks-en.png)

The **BLOCKS** button in the bottom bar asks which editor you want first:

![The BLOCKS menu](docs/screenshot-blocks-menu-en.png)

## Spybot

The **SPYBOT** card opens the code screen on the `Spy` target with a starter
program for its two motors (`OUT_B` left, `OUT_A` right), and it has a block
editor of its own: motors and movement, the front lights and animations, the
rear light, its sounds, the touch sensor and the light sensor. It goes through
the same IR tower as the RCX. Not yet tried on a real Spybot.

![Block editor for the Spybot](docs/screenshot-blocks-spy-en.png)

## Pybricks block editors

The **EV3** card and the six hub cards open a block editor that writes Pybricks
Python and sends it to the brick by itself:

| Card | Connects over |
| --- | --- |
| EV3 (Pybricks 4) | USB cable or Bluetooth |
| BOOST Move Hub, SPIKE Essential, Technic Hub, SPIKE Prime, Robot Inventor, City Hub | Bluetooth |

1. Install the **Pybricks firmware** on the brick, once, with Pybricks' own
   installer at [code.pybricks.com](https://code.pybricks.com). **BrickCode
   Studio does not install, change or distribute it.**
2. Click the card. The page opens in **Chrome**, or in **Edge** if Chrome is not
   installed; other browsers cannot reach the brick.
3. Turn the brick on, press **Connect hub** (EV3: **USB** or **Bluetooth**) and
   then **Run on hub** / **Run on EV3**, or F5.

No driver and no Python are needed for these: Zadig is only for the tower and,
sometimes, the NXT. The full guide, one section per brick, is in the
[user guide](https://github.com/JimBolanos/brickcode-studio-apple-linux/blob/main/docs/USER_GUIDE.en.md#12-pybricks-the-ev3-and-the-powered-up-hubs).

> **New in 2.12.0:** **Watch**: the sensors and motors live, for the RCX, the NXT,
> the hubs, the EV3 and the WeDo 2.0. New drawings of the RCX and the NXT.
>
> **New in 2.11.0:** the **WeDo 2.0** and **City Hub** cards, twelve on HOME.
>
> **New in 2.10.1:** the USB tower and the NXT on **Windows on ARM**, with one script
> (`driver\arm-driver.bat`), and a fix for the file left open when changing
> between the RCX and the NXT.
>
> **New in 2.10.0:** **Datalog** is also a button in the console bar, with the
> Save buttons beside it.
>
> **New in 2.9.1:** **Download** and **Run** work again with the USB tower, and
> **Firmware…** has its own window: no need to look for the file.
>
> **New in 2.9.0:** **editor tabs** that come back the next time you start, and
> **Save text…** for the datalog, next to **Save CSV…**.
>
> **New in 2.8.0:** a new code screen in the dashboard's style, the same on every
> platform, and a new app icon.
>
> **New in 2.7.0:** **NXT datalog** saves the `.csv` files your program
> recorded on the NXT, and **Save to computer…** in the NXT Explorer saves any
> file. Tried with a simulated NXT, not yet with a real one.
>
> **New in 2.6.3:** the block editors now use Blockly 13.5.1.
>
> **New in 2.6.2:** **My Blocks with inputs** work again in every block editor,
> and in the Pybricks editors a My Block can change a variable of the program.
>
> **New in 2.6.1:** **Save datalog…** writes what the RCX recorded to a CSV
> file, and the USB tower's datalog no longer lists the entry count as a value.
>
> **New in 2.6.0:** the Spybot and the SPIKE Essential hub, and ten cards on
> HOME, with an **EN / ES** switch in the corner. Neither has been tried with the real brick yet. The hub editors have
> run against simulated hubs; the EV3 editor has been used with a real EV3.

![Pybricks block editor for the EV3](docs/screenshot-blocks-pybricks-en.png)

<p>
<img src="docs/screenshot-blocks-inventor-en.png" width="49%" alt="Robot Inventor editor">
<img src="docs/screenshot-blocks-spike-en.png" width="49%" alt="SPIKE Prime editor">
</p>
<p>
<img src="docs/screenshot-blocks-technic-en.png" width="49%" alt="Technic Hub editor">
<img src="docs/screenshot-blocks-boost-en.png" width="49%" alt="BOOST Move Hub editor">
</p>
<p>
<img src="docs/screenshot-blocks-essential-en.png" width="49%" alt="SPIKE Essential editor">
<img src="docs/screenshot-blocks-city-en.png" width="49%" alt="City Hub editor">
</p>

The **SPIKE Essential** hub has two ports, **A and B**, for motors and sensors,
and its editor has blocks for the 3×3 colour light matrix of the set.

## WeDo 2.0

The WeDo 2.0 hub cannot run Pybricks. Its card opens a block editor that runs
the program **on the computer** and drives the hub over Bluetooth, in Chrome or
Edge. No firmware is installed: press the green button on the hub, **Connect
hub**, then **Run**, and keep the page open.

![WeDo 2.0 block editor](docs/screenshot-blocks-wedo-en.png)

Motors and sensors from other sets (SPIKE, Robot Inventor, BOOST) draw more
power than WeDo parts: use fresh batteries. What has been tried on a real hub,
from a Mac, is listed in
[the WeDo notes](https://github.com/JimBolanos/brickcode-studio-apple-linux/tree/main/wedo).

### Built on Pybricks

These editors would not exist without **[Pybricks](https://pybricks.com)**, by
**Laurens Valk**, **David Lechner** and the whole Pybricks community. The
firmware is theirs and so is installing it; the editors use their protocol,
their Python API and their **mpy-cross** (all MIT, © The Pybricks Authors).
BrickCode Studio is not affiliated with or endorsed by Pybricks.

---

## Move Hub and DUPLO train (beta)

Two cards on the `beta` branch. **Neither has been tried on real hardware yet**,
on Windows or elsewhere. Both open in Chrome or Edge and use Bluetooth; the hub
keeps LEGO's firmware.

- **MOVE**: blocks for the LEGO Technic Move Hub (42176, 42214, 42239), with a
  **Watch** for its three motors and sensors.
  [Notes](https://github.com/JimBolanos/brickcode-studio-apple-linux/tree/beta/movehub).
- **DUPLO**: speed, stop, sounds, light and sensors of the DUPLO train 10874.
  The newer trains 10427 and 10428 are not supported.
  [Notes](https://github.com/JimBolanos/brickcode-studio-apple-linux/tree/beta/duplo).

How to drive the Move Hub comes from **Daniele Benedettelli**'s
[TechnicMoveHub](https://github.com/DanieleBenedettelli/TechnicMoveHub).

## HiTechnic and mindsensors blocks (beta)

On the `beta` branch the block editors have third-party sensors and controllers.
**Not tried with the real devices yet.**

- **NXT** and **EV3**: a **HiTechnic** and a **mindsensors** category
  ([NXT notes](https://github.com/JimBolanos/brickcode-studio-apple-linux/tree/beta/blocks), [EV3 notes](https://github.com/JimBolanos/brickcode-studio-apple-linux/tree/beta/pybricks)).
- **SPIKE Prime** and **Robot Inventor**: a **mindsensors** category.

Step by step guides for the mindsensors blocks (PDF):
[EV3](https://github.com/JimBolanos/brickcode-studio-apple-linux/blob/beta/docs/guides/mindsensors-ev3-en.pdf), [NXT](https://github.com/JimBolanos/brickcode-studio-apple-linux/blob/beta/docs/guides/mindsensors-nxt-en.pdf),
[SPIKE and Robot Inventor](https://github.com/JimBolanos/brickcode-studio-apple-linux/blob/beta/docs/guides/mindsensors-spike-en.pdf).

<p>
<img src="docs/screenshot-sensors-nxt-en.png" width="32%" alt="mindsensors blocks for the NXT">
<img src="docs/screenshot-sensors-ev3-en.png" width="32%" alt="mindsensors blocks for the EV3">
<img src="docs/screenshot-sensors-spike-en.png" width="32%" alt="mindsensors blocks for the SPIKE Prime hub">
</p>

## Watch: the ports, live

**Watch** shows what is on each port, live, with the ports where they are on the
brick: the RCX and the NXT from **Tools**, the hubs and the WeDo 2.0 from their
block editors. It has been tried on Windows with real bricks: the NXT, the RCX,
the WeDo 2.0 and the Pybricks editors, though not every hub. These pictures use
simulated bricks.

<p>
<img src="docs/screenshot-watch-nxt-en.png" width="56%" alt="Watch on the NXT">
<img src="docs/screenshot-watch-rcx-en.png" width="43%" alt="Watch on the RCX">
</p>
<p>
<img src="docs/screenshot-watch-hub-en.png" width="69%" alt="Watch on the SPIKE Prime hub">
<img src="docs/screenshot-watch-wedo-en.png" width="29%" alt="Watch on the WeDo 2.0">
</p>

## Windows on ARM

Tried on **Windows 11 ARM in a UTM virtual machine**: with the USB tower and an
RCX (brick test, download and run), and with an NXT by USB (brick info, compile,
upload and run). It has not been tried on a physical ARM PC (Snapdragon laptops
and the like), nor with the NXT's file and screen tools, the data log or
Bluetooth hubs. If you try them, please tell us how it went.

Two things are different there:

1. **Python:** install **Windows installer (64-bit)** from
   [python.org](https://www.python.org/downloads/windows/), not the ARM64 one.
   The libusb in this folder is x64 and cannot load in an ARM64 Python.
2. **USB driver:** Zadig does not work on ARM. Plug in the tower or the NXT and
   double-click `driver\arm-driver.bat`. It gives them the WinUSB driver
   built into Windows. Manual steps, if it fails, are in
   [`driver/README-driver.txt`](package/BrickCodeStudio/driver/README-driver.txt).

---

## You need the LEGO IR tower

The RCX, the Scout and the Spybot have **no data cable**. There is no USB socket on the brick
and never was. Everything — your program, the firmware, remote-control commands —
travels as **infrared light**, the same way a TV remote works.

So the tower is not an accessory, it is the only way in:

```
   your PC  ──USB──▶  LEGO IR tower  ))) infrared (((  ▶  RCX / Scout
```

Without one, this editor still writes and compiles NQC perfectly well, but nothing
ever reaches the brick.

### The two towers

| | USB tower | Serial tower |
|---|---|---|
| LEGO part | `x431c01` | `9713` |
| Came in sets | 3804, 9786, 9794 | 9719, 9785, 9790, 9793 |
| Plug | USB | DE-9 serial |
| Power | from the USB port | **needs a 9 V battery** |
| USB ID | `0694:0001` | — |
| On Windows 10/11 | needs the libusbK driver (Zadig, included here) | works as it always did |
| In this app | `nqc` compiles, `rcx_tool.py` sends | `nqc` does everything |

The USB one is the common one on the second-hand market and is what this package is
set up for. If you have the serial one, a USB-to-serial adapter works; type its COM
port into **Tower port** under Settings and the app uses `nqc` for everything.

### Getting the brick to answer

- Switch the RCX on — the display must show something.
- Point the brick's **IR window** at the tower's, roughly 10–25 cm away.
- Keep them facing each other. Infrared is directional and bounces off walls.
- Avoid strong sunlight or a fluorescent lamp right above them; both drown the signal.
- Fresh batteries in the brick. A tired RCX answers the ping and then fails halfway
  through a firmware upload.

Press **Test brick** in the app to check all of this before blaming the software.

---

## Get it running

Take the whole folder in [`package/BrickCodeStudio`](package/BrickCodeStudio) — it
has everything: the editor, `nqc.exe`, the RCX firmware files, pyusb, libusb and
the driver installer. The only thing you add is **Python 3 from the Microsoft
Store** (on ARM, see [Windows on ARM](#windows-on-arm)).

1. Plug in the USB IR tower.
2. Install the tower driver: `driver\zadig-2.9.exe`, following
   [`driver/README-driver.txt`](package/BrickCodeStudio/driver/README-driver.txt).
3. Run `BrickCodeStudio.exe`.
4. Press **Test tools** — it should find nqc.exe, python, rcx_tool.py,
   libusb-1.0.dll and pyusb.
5. Press **Test brick** with the RCX on and pointed at the tower.

Nothing is installed, and nothing is written outside
`%APPDATA%\BrickCodeStudio\settings.txt`, which remembers your window size,
language, theme, target, tower port and
the files that were open.

If you only want the editor, `dist/BrickCodeStudio.exe` is the bare exe; put
`nqc.exe` beside it.

## About the USB tower on Windows 10 and 11

`nqc` opens the tower as `\\.\LEGOTOWER1` — LEGO's own driver, which was never
signed for 64-bit Windows 10 or 11. So **nqc alone cannot download to the brick
on a modern Windows**, whatever you do to it.

The way round it, the one
[beckmx](https://github.com/beckmx/lego-tower-rcx) worked out, is to bind the
tower to **libusbK** with Zadig and talk to it from Python. So in this build:

- **nqc.exe compiles** — that part is untouched and works perfectly.
- **`rcx_tool.py` carries the program to the brick** over libusbK.

Both are driven by the app; you never type either command. pyusb is bundled, so
there is no `pip install` step.

**With a serial tower none of this applies.** Type the port (`COM1`, say) into
**Tower port** under Settings and the app uses `nqc` for everything, directly.

## Drivers: which one, for which brick

Only two things on this page need a driver, and they need **different** ones. Mixing
them up is the usual way this goes wrong.

| Device | USB ID | Driver it needs | What to do |
|---|---|---|---|
| **RCX / Scout USB tower** | `0694:0001` | **libusbK** | Run Zadig once, on the tower only (steps in [`driver/README-driver.txt`](package/BrickCodeStudio/driver/README-driver.txt)). |
| **NXT** | `0694:0002` | **WinUSB** (or any libusb-compatible one) | Usually **nothing**: if NXT-G, NXT-Scratch, BricxCC or the LEGO software already works on the PC, the NXT already has what it needs. Leave it alone. |
| **EV3** and the **Pybricks hubs** | — | none | They are programmed from the browser (Pybricks). The app itself never talks to them. |
| **Serial tower** | — | none | Type its `COM` port into **Tower port** under Settings. |

Rules that keep Zadig from hurting:

1. **Plug the device in first, run Zadig second.** Zadig only lists what is connected.
2. **Run Zadig as administrator**, and tick **Options → List All Devices**.
3. **Check the USB ID before pressing Install.** It must read `0694 0001` for the tower.
   If it reads anything else, you are about to replace the driver of some other
   device. Close Zadig.
4. **One device at a time.** Never "Replace Driver" on the NXT if you also use NXT-G
   or NXT-Scratch: they need the driver the NXT already has, and swapping it can
   break them. This app does not ask you to.
5. After Zadig says *installed successfully*, **unplug the tower and plug it in again**
   (same port) before testing.

### If something fails

| What you see | Why | Fix |
|---|---|---|
| **Detect** finds no tower | The tower was plugged in after the app started, or Windows had not finished loading the driver | Plug it in, wait a few seconds, press **Detect** again. If it still does not show: unplug, replug in the same port, **Detect**. |
| Zadig does not list the tower | **List All Devices** is off, or the tower is not connected | Tick it; unplug and replug the tower. |
| Test brick says it cannot open the tower | The tower still has no libusbK | Repeat the Zadig steps; confirm `0694 0001` and **libusbK**. |
| NXT: **`Operation not supported or implemented on this platform`** | Windows left the NXT's USB in a stale state, often after it was plugged in while another program held it | **Unplug the NXT and plug it back into the same port**, wait a few seconds, press the button again. Nothing is wrong with the driver. |
| NXT works once, then stops answering | **NXT Explorer** or **NXT Screen** is still open and holds the USB | Close those windows; then try again. Only one thing can talk to the NXT at a time. |
| NXT is not found at all | BricxCC, NXT-G or NXT-Scratch has it open | Close them. Check in Device Manager that it is not under *Other devices* with a yellow mark: that means it has no driver, and only then is Zadig (WinUSB) the answer. |
| **Test tools** says `python: NOT found` | Python 3 is missing | Install it from the Microsoft Store. |
| **Test tools** says `libusb-1.0.dll` or `pyusb` missing | The exe was moved out of its folder | Run it from inside `package\BrickCodeStudio`, with the files beside it. |
| Zadig said *installed* but nothing changed | The device was not re-enumerated | Unplug and replug it; as a last resort, restart Windows. |
| You want the tower back as it was | | Device Manager → uninstall the device with **Delete the driver software** ticked → replug. This app will need Zadig again. On 64-bit Windows it does not bring BricxCC or `nqc -Susb` back: LEGO's driver was never signed for it. |

A good order when anything is odd: close other LEGO programs → unplug → wait five
seconds → plug in (same port) → press **Test tools**, then **Test brick**.

## The window

**Bottom bar** — **HOME**, **CODE**, **BLOCKS** and **ABOUT**. HOME is where you pick
the brick: RCX, Scout, Spybot, NXT, EV3 and WeDo 2.0 on top; BOOST, City, Essential,
Technic, SPIKE and Inventor below.
BLOCKS opens a small menu asking which block editor you want. The other three parts
below belong to CODE.

**Top bar** — the house goes back to the dashboard; one tab per program (click the
tab in front for New / Open / Save / Save as / the block editors / Home / About);
`+` for a new tab; and `NQC · RCX / Scout` or `NXC · NXT`. Each tab keeps its own
language; **×** closes it and asks first if it has unsaved changes. The tabs that
have a file come back the next time you start.

**Editor** — NQC highlighting and line numbers. When `nqc` reports an error, the line
is marked and scrolled into view. Three round buttons float over it:

- **Brick status** — whether the RCX tower or the NXT is connected.
- **Tools** — Remote, VLL, Watch, Datalog, Firmware, Test brick, Test tools, and on the
  brick Run program, Clear brick, IR near and IR far.
- **Settings** — target (`-T`), editor theme, language, firmware file, tower port,
  auto-shutoff, and a free `nqc` argument box with up/down history.

**Firmware** — the RCX loses it when it is left without batteries. **Tools →
Firmware…** offers the files that come with the app (`firm0328.lgo` for RCX 2.0,
`firm0309.lgo` for RCX 1.0, or another one) and shows the progress.

**Console** — everything `nqc` prints, under the command that produced it. It is open
from the start; the `>_` button closes it.

**Bottom bar** — **Code / Blocks**, the program slot, and **Download**, **Stop** and
**Run (F5)**.

**Datalog** — with the RCX chosen it is a button next to **Clear**, and also in Tools.
Press it with the RCX in front of the tower and the console lists what
your program recorded with `AddToDatalog`, one value per line (`Sensor 1: 45`). Then
**Save CSV…**, which appears beside it, writes it to a CSV file
(`entry,source,number,value`) that Excel, LibreOffice or Google Sheets open, and
**Save text…** writes plain lines, the format of `nqc -datalog_full` and BricxCC.
Timers count in tenths of a second and the watch in minutes. Tried on Windows with a
real RCX and the USB tower.

![The datalog and the buttons that save it](docs/screenshot-datalog-en.png)

With the NXT picked, the editor writes NXC, **USB** takes the place of the program
slot, and the tools are the NXT's: NXT Explorer, NXT Screen, NXT Watch, NXT datalog,
Stop program, Test brick and Test tools.

**Watch** — **Watch** (RCX) or **NXT Watch** in Tools shows what is on each port,
live: the motors and the sensors, where they are on the brick. The brick cannot
tell which sensor is plugged in, so say it in the list of its port; **as it is**
reads with whatever is already set. It reads the RCX through the USB tower (not a
serial one, and not the Scout or the Spybot) and the NXT over its cable, while no
program runs on the NXT. Tried on Windows with a real NXT and a real RCX.

![NXT mode](docs/screenshot-nxt-en.png)

| Light | Dark |
|---|---|
| ![Settings, light](docs/screenshot-settings-en.png) | ![Settings, dark](docs/screenshot-settings-dark-en.png) |

## What each button runs

| Button | USB tower (libusbK) | Serial tower (COM port) |
|---|---|---|
| Run (F5) | `nqc -T<t> -O prog.rcx prog.nqc` → `rcx_tool download prog.rcx <slot>` → `rcx_tool run <slot>` | `nqc -T<t> -S<port> -pgm <slot> -d prog.nqc -run` |
| Download | the same, without the last step | `nqc -T<t> -S<port> -pgm <slot> -d prog.nqc` |
| Run (utilities) | `rcx_tool run <slot>` | `nqc -T<t> -pgm <slot> -run` |
| Clear brick | `rcx_tool clear <slot>` | `nqc -T<t> -pgm <slot> -clear` |
| Datalog | `rcx_tool datalog` | `nqc -T<t> -datalog_full` |
| IR near / far | `rcx_tool near` / `far` | `nqc -T<t> -near` / `-far` |
| Send firmware | `rcx_tool firmware <file.lgo>` | `nqc -T<t> -firmware <file.lgo>` |
| Auto-shutoff | `rcx_tool sleep <minutes>` | `nqc -T<t> -sleep <minutes>` |
| Remote | `rcx_tool remote <mask>` | `nqc -T<t> -raw1 D2<mask>` |
| Test brick | `rcx_tool ping` | `nqc -T<t> -near` |
| Detect | `rcx_tool tower` | reads `RCX_PORT` |

The free `nqc` box at the bottom of the settings panel always goes straight to
`nqc`, with up/down history.

### The rcx_tool.py in this package is patched

It is [beckmx's](https://github.com/beckmx/lego-tower-rcx), with two changes:

- **The program-slot opcode was wrong.** It sent `0x51`, which is *PlaySound*;
  the opcode for Select Program is `0x91`. Downloading to any slot other than 1
  therefore never landed where it should. Fixed.
- Added the commands the interface needs: `run`, `stop`, `clear`, `near`, `far`,
  `sleep`, `battery`, `datalog`, `remote` and `watch`. Every opcode follows the nqc
  source (`rcxlib/RCX_Constants.h`).

Since 2.6.1 `datalog` reads the length entry apart from the data, asks for the log
ten entries at a time and prints the same lines `nqc -datalog_full` does.

[`package/patch_rcx_tool.py`](package/patch_rcx_tool.py) applies those changes to
a fresh copy, so you can see exactly what was touched.

## Languages

English and Spanish, switched with **EN / ES** on HOME or in Settings — the
whole interface, the console messages and the dialogs. The block editors are in
English.

![Spanish, dark](docs/screenshot-settings-dark-es.png)

## New versions

When it starts, the app asks GitHub for the latest release. If there is a newer
one, **Version X available** appears in the top left corner of HOME; **Check for
updates** in About asks again whenever you like. Both only open the download
page: nothing is downloaded or installed by itself. The request carries nothing
about you or your programs (GitHub sees your IP address, as with any visit), and
with no connection the app simply stays quiet.

## Update

Your programs are your own files, and your settings stay in `%APPDATA%\BrickCodeStudio`.
The tower driver does not need to be installed again.

1. Close BrickCode Studio.
2. Download `BrickCodeStudio-Windows-completo.zip` from the
   [latest release](https://github.com/JimBolanos/brickcode-studio-win11/releases/latest).
3. Extract it and replace your old `BrickCodeStudio` folder with the new one. If
   you saved programs inside that folder, move them out first.
4. Run `BrickCodeStudio.exe`. **About** shows the new version.

If you cloned the repository, `git pull` brings the new version.

## Uninstall

There is no installer, so there is nothing to run. Close the program, then:

1. Delete the `BrickCodeStudio` folder you unzipped. If you built it from this
   repository, the program is inside your copy of the repository.
2. Delete the desktop shortcut and your settings, in PowerShell:

```powershell
Remove-Item "$([Environment]::GetFolderPath('Desktop'))\BrickCode Studio.lnk" -ErrorAction SilentlyContinue
Remove-Item "$env:APPDATA\BrickCodeStudio" -Recurse -ErrorAction SilentlyContinue
```

Your own `.nqc` and `.nxc` programs stay, unless you saved them inside that folder.
The tower and brick drivers are separate and stay installed.

## Build from source

```
build.bat
```

It uses the C# compiler that ships with the .NET Framework, so there is nothing to
install. The sources are under `src/`; the main ones:

| File | What is in it |
|---|---|
| `Core.cs` | constants, translations, palette, drawing helpers, the app icon |
| `Controls.cs` | buttons, fields, drop-downs, cards, the editor, the console |
| `Chrome.cs` | file tabs, status bar, console |
| `CodeScreen.cs` | the bars of the code screen and the panels over the editor |
| `Panels.cs` | settings panel, Remote window, About window |
| `Main.cs` | layout, actions and the nqc runner |
| `Tabs.cs` | one editor per tab: open, close, bring back |
| `Firmware.cs` | the RCX firmware window |
| `Update.cs` | the check for a newer release (tests in `test\`) |

The icon is drawn in code (`Bk.DrawLogo`), the same drawing as the Mac / Linux
edition, so it is sharp at every size.

`build.bat` also refreshes `package\BrickCodeStudio\BrickCodeStudio.exe`, the copy
inside the ready-to-run folder. 2.1.2 shipped with that copy a build behind its own
sources, so now it cannot drift.

To build the zip that goes on a release:

```
package.bat
```

It zips `package\BrickCodeStudio` whole, and refuses to do it if any file under
`src\` is newer than the packaged exe.

## Thanks

Thanks to **Dave Baum**, creator of NQC.

Thanks to **John Hansen**, creator of NXC and its compiler, nbc.

Thanks to **Laurens Valk, David Lechner and the whole Pybricks community**.

Thanks to **Daniele Benedettelli** (Danny's LAB): his [TechnicMoveHub](https://github.com/DanieleBenedettelli/TechnicMoveHub) showed how to drive the Technic Move Hub. Thanks too to **khymerao** ([technic-move-hub-web](https://github.com/khymerao/technic-move-hub-web)).

Thanks to **Nathan Kellenicki**: the DUPLO train commands are documented by his [node-poweredup](https://github.com/nathankellenicki/node-poweredup).

## About

![About](docs/screenshot-about-en.png)

---

MIT License · © 2026 Jim Bolaños · [github.com/JimBolanos](https://github.com/JimBolanos) · [Rebrickable](https://rebrickable.com/users/jimbolanos/)

Independent project — not affiliated with or endorsed by the LEGO Group.
LEGO and MINDSTORMS are trademarks of the LEGO Group.
Pybricks, its firmware, protocol and mpy-cross are © The Pybricks Authors, MIT licence.
