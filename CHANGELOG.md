# Changelog

Versions before 2.1.1 were released as
[rcx-tower-gui](https://github.com/JimBolanos/rcx-tower-gui), under the name
RCX Tower GUI. They are kept here for the record.

## Unreleased (branch `beta`)

### Added, in beta: not tried on real hardware yet

- **HiTechnic** and **mindsensors** blocks in the EV3 and NXT block editors,
  and mindsensors' SPIKE devices in the SPIKE Prime and Robot Inventor ones.
  Tested with simulated devices only.
- A **MOVE** card: blocks for the LEGO Technic Move Hub (42176, 42214, 42239)
  with a **Watch**. Protocol from Daniele Benedettelli's TechnicMoveHub and
  khymerao's technic-move-hub-web.
- A **DUPLO** card: a control panel for the DUPLO train 10874, with commands as
  documented by node-poweredup.

## 2.12.0 — 2026-12-30

- Added: **Watch** in Tools, for the **RCX** (USB tower) and the **NXT** (USB
  cable): what is on each port, live, with the ports where they are on the brick.
  Each sensor port has a list to say which sensor it is. Tried on Windows
  with a real NXT and a real RCX.
- Added: **Watch** in the Pybricks and WeDo block editors: motors and sensors on
  the hub's ports while no program runs. Tried on Windows with real hardware.
- Changed: new drawings of the RCX and the NXT.

## 2.11.0 — 2026-12-30

- Added: a **WeDo 2.0** card and block editor. The page runs the program on the
  computer and drives the hub over Bluetooth; the hub keeps its LEGO firmware.
- Added: a **City Hub** card and Pybricks block editor (ports A and B). Neither
  new card has been tried on Windows with a real hub yet.

## 2.10.1 — 2026-12-27

- Added: **Windows on ARM** support for the USB tower and the NXT:
  `driver\arm-driver.bat` installs the WinUSB driver built into Windows (Zadig
  does not work there), and the console says to run it when there is no driver.
  Tried on Windows 11 ARM in a UTM virtual machine with an RCX and an NXT.
- Fixed: after changing between the RCX and the NXT, the file of the other
  language stayed open and did not compile (`Unexpected file type specified`).

## 2.10.0 — 2026-12-27

- Added: a **Datalog** button in the console bar, next to **Clear**, when the RCX
  is chosen. It downloads the data log and opens the console; **Save CSV…** and
  **Save text…** appear beside it. **Datalog** in Tools still works.

## 2.9.1 — 2026-12-27

- Fixed: with the USB tower, **Download** and **Run** did not compile the
  program: `nqc` was given the name of the output file apart from `-O`.
- Changed: the **Firmware…** tool opens the same window as on Mac and Linux, with
  the files that come with the app, instead of a file browser. It shows the
  progress and says when it is done.

## 2.9.0 — 2026-12-27

- Added: **editor tabs**. **+** and **Open** open a new tab (an untouched
  *untitled* one is reused); each tab keeps its file, its text and NQC or NXC, and
  **×** asks before dropping unsaved changes.
- Added: the tabs with a file **come back** the next time the app starts.
- Added: **Save text…** writes the datalog as plain lines (`Sensor 1: 45`), the
  format of `nqc -datalog_full` and BricxCC, next to **Save CSV…**. Asked for by
  Owen on Eurobricks.
- Added: how to update and how to uninstall, in the README.
- Changed: a file that is not text is no longer opened. Files saved as ANSI keep
  their accents.

## 2.8.0 — 2026-12-27

- Changed: **a new code screen**, the same as on Mac and Linux. The editor fills
  the window, with the dashboard's lettering and outlined buttons: a house back to
  the dashboard, the file tab and **+** at the top, three round buttons over the
  editor (brick status, tools, settings), and at the bottom **Code / Blocks**, the
  program slot, **Download**, **Stop** and **Run**. The sidebar and the settings
  drawer are gone; everything in them is behind those buttons.
- Changed: the **Remote**, **VLL** and **NXT Explorer** windows wear the same
  style, and **NXT Screen** uses the dashboard's drawing of the NXT.
- Changed: **a new app icon**.
- Changed: the block editors have the same toolbar style. The blocks and their
  colours are unchanged.

## 2.7.0 — 2026-12-27

- Added: **copy files from the NXT to the computer.** **Save to computer…** in
  the NXT Explorer, and a new **NXT datalog** button that saves every `.csv` your
  program recorded. Over USB. Tried with a simulated NXT, not yet a real one.
- Added: example `examples\datalog.nxc`.
- Fixed: the NXT file list left its search open on the brick.

## 2.6.3 — 2026-12-27

- Changed: the block editors use **Blockly 13.5.1** (was 13.4.0).

## 2.6.2 — 2026-12-26

- Fixed: **My Blocks with inputs** lost them in every block editor, so the
  program did not compile or stopped with an error. In the Pybricks editors, a
  My Block can also change a variable of the program again.

## 2.6.1 — 2026-12-26

- **Save the RCX datalog.** After **Datalog**, a **Save datalog…** button by
  the console writes it to a CSV file (`entry,source,number,value`) that any
  spreadsheet opens. Suggested by Owen (Captainowie) on Eurobricks. Tried
  with a simulated tower, not yet with a real RCX.
- Fixed, USB tower: the datalog listed the RCX's entry count as if it were the
  first value. It is left out now, long logs are asked for ten entries at a
  time, and a reply cut short is reported instead of shown as a whole log.
- The console says where each value came from (`Sensor 1: 45`), and an empty
  log says it is empty.

## 2.6.0 — 2026-12-24

- **Spybot (Spybotics)**: a card on HOME, its own NQC block editor and a
  starter program for its two motors. Not yet tried on a real Spybot.
- **SPIKE Essential hub**: a card and its own Pybricks block editor (ports A
  and B, the 3x3 colour light matrix). Not yet tried on a real hub.
- HOME is now ten bricks in two rows of five.
- An **EN / ES** switch in the top right corner of HOME.
- A notice on HOME when a newer release is out, and **Check for updates** in
  About. It asks GitHub once at startup, sends nothing else, and only opens the
  download page.
- Every block editor opens in Chrome or Edge (your default browser if neither
  is found).
- The Spybot card is drawn from a photo, with its clear blue plastic, and the
  SPIKE Essential hub from above with its two ports.
- Spanish now covers the licence card too.
- Built and looked at on Linux with Mono; the Spybot and Essential have not
  been tried with the real bricks.

## 2.5.0 — 2026-12-23

- **Eight bricks on HOME, in two rows of four.** RCX, Scout, NXT and EV3 on top;
  BOOST Move Hub, Technic Hub, SPIKE Prime and Robot Inventor below, each drawn
  from the real hardware, as on Mac and Linux. The cards tighten up on small
  windows.
- **Four new Pybricks block editors**, one per hub, plus the updated EV3 one.
  They send the program to the brick themselves: USB or Bluetooth for the EV3
  (Pybricks 4), Bluetooth for the hubs. The firmware is installed with Pybricks'
  own tools, never by BrickCode.
- **They open in Chrome or Edge**, found by name, because only those can reach
  the brick. BLOCKS and the File menu list all of them.
- **About** lists the Pybricks editors, links and licences, and thanks the
  Pybricks authors and community.
- Built and looked at on Linux with Mono; not yet tried on a real Windows PC.
  The hub editors have only run against simulated hubs.

## 2.2.0 — NXT and EV3

- **README brought up to date.** New screenshots of the current interface (home, code,
  NXT mode, the BLOCKS menu, About), a section on which driver each device needs (libusbK
  for the RCX tower, WinUSB for the NXT, none for the EV3), a table of what to do when
  detection or the USB fails, and a note that it is not tested on Windows ARM yet.
- **Menus as bubbles.** The BLOCKS menu in the bottom bar and the File menu now follow the
  Mac / Linux style: a dark rounded card with a thin border and rounded rows that light up
  softly on hover. The BLOCKS bubble opens centred above its button.
- **NXT mode.** Pick NXT as the brick: the editor switches to NXC, F5 compiles with the
  bundled `nbc.exe` and sends over USB with `nxt_tool.py` (LCP, pyusb + libusb-1.0).
  Test brick, Stop and Run work on the NXT; compiler errors are parsed and the line is
  highlighted. Hardware-tested on firmware 1.31 with WinUSB.
- **Block editors brought up to date:** RCX, NXT and Pybricks (EV3) pages, including the
  IR messages, colour / light / sound, Bluetooth and "set movement motors" blocks.
- **File → Pybricks block editor (EV3)…** opens the EV3 editor. The program is run from
  the Pybricks editor; this app sends nothing to the EV3.
- **NXT Explorer**: name, firmware, battery and free memory, the files on the brick, and
  Run, Send file… and Delete. **NXT Screen**: the NXT display live over USB, drawn as the
  brick, with clickable buttons and the keyboard (arrows, Enter, Esc). **VLL** window: the
  Scout sends VLL codes to a Micro Scout (`rcx_tool.py vll`). The side bar shows the tools
  of the selected brick only.
- In NXT mode the Settings panel drops the RCX / Scout utilities, the program slot and the
  nqc command line, and offers NXT utilities instead; the file chip says NXC; choosing NXT
  checks the brick at once.
- Files are saved **without a BOM**: nbc rejected it (`';' expected` on line 3).
- A USB error "operation not supported" now says to unplug and replug the NXT.
- **HOME screen** with one card per brick (RCX, Scout, NXT, EV3), the four bricks drawn
  from the Apple / Linux edition's drawings; the **bottom navigation** HOME / CODE / BLOCKS /
  ABOUT; and an **ABOUT screen** (what it uses, documentation, links, legal). The app now
  opens on HOME. **BLOCKS** opens a small menu to choose the block editor (RCX / Scout, NXT or
  EV3) instead of guessing from the current mode.
- `build.bat` puts a **BrickCode Studio shortcut on the desktop** (`make-shortcut.ps1`), pointing at
  `package\BrickCodeStudio\BrickCodeStudio.exe`; if it cannot be made the build still succeeds.
- `test-nxt.bat` tests the whole NXT chain without the GUI.
- `nbc.exe` bundled (MPL 1.1, unchanged); the NXT-only block page is no longer left out.

## 2.2.0 — blocks, for people who do not type yet

- **Visual block editor**, under **File → Block editor…**. Drag blocks together and
  it writes the NQC; save there, open the `.nqc` here, press F5 as always. It is a
  single HTML file in `blocks\` beside the exe, it needs no internet, and it opens in
  whatever browser the machine already has — rather than an embedded view, which
  would have meant a WebView2 runtime to install on every machine and this package
  is meant to be drop-and-run.
- The copy that ships here is **built pinned to NQC**: the switch to the NXT language
  is not in it. This edition carries `nqc` and not `nbc`, so NXC would only let
  someone build a program the app in front of them cannot compile. The pin is an
  attribute inside the file rather than a `#nqc-only` on the end of the address,
  because ShellExecute turns a `file:` URL back into a plain path before the browser
  sees it and loses the fragment on the way.
- Saved programs keep their blocks inside, in a comment at the end of the file, so
  the same `.nqc` can be opened in the editor again later and carried on. The
  comment does not change what `nqc` produces: the compiled `.rcx` is byte for byte
  the same with it and without it.
- `LEEME-PRIMERO.txt` and `README.es.md` describe the editor too — in 2.1.2 only the
  English ones did.
- `build.bat` now refreshes the exe inside `package\BrickCodeStudio` as well, and a
  new `package.bat` builds the release zip and refuses to build it from an exe older
  than anything under `src\`. 2.1.2 shipped with that packaged exe one build behind
  its own sources, which is not the sort of thing anyone notices until someone asks
  why a menu entry is not there.

## 2.1.2 — the package carries everything

- `package/BrickCodeStudio` is a ready-to-run folder: the editor, `nqc.exe`, the
  three RCX firmware files, pyusb, libusb and Zadig for the tower driver. The
  only thing left to install is Python 3.
- **The USB tower on Windows 10 and 11 does not work through nqc.** nqc opens
  `\\.\LEGOTOWER1`, LEGO's own driver, which was never signed for 64-bit
  Windows. nqc now only compiles, and `rcx_tool.py` carries the program to the
  brick over libusbK. A COM port in the Tower port box still uses nqc for
  everything, as before.
- Actions are chained: compile, then download, then run, stopping at the first
  failure, with each command shown in the console.
- Fixed a real bug in beckmx's `rcx_tool.py`: the program-slot opcode was `0x51`
  (PlaySound) instead of `0x91` (Select Program), so downloading to a slot other
  than 1 never landed where it should. Added the `run`, `stop`, `clear`, `near`,
  `far`, `sleep`, `battery`, `datalog` and `remote` commands the interface needs.
- **Test tools** now checks all five pieces: nqc.exe, python, rcx_tool.py,
  libusb-1.0.dll and pyusb.

## 2.1.1 — BrickCode Studio, Windows edition

Rebuilt as the Windows edition of
[BrickCode Studio](https://github.com/JimBolanos/brickcode-studio-apple-linux), NQC only.

- The whole interface redrawn to match BrickCode Studio: top bar with the file chip,
  mode, language, brick status and the Cancel / Download / Run buttons; left sidebar
  with the bricks and the tools; editor over the console; settings panel on the right;
  status bar. Same palette, same spacing, same icon.
- Light and Dark themes, with the exact colours of the original.
- English and Spanish, switched live from the top bar. The Spanish strings are the
  ones from BrickCode Studio.
- NQC only. Everything about NXC and the NXT is gone, and so is `rcx_tool.py`:
  every action is now a direct `nqc.exe` invocation.
- The brick utilities, the tower port, auto-shutoff, firmware and the free argument
  box with history all moved into the settings panel.
- The LEGO IR remote window, sending real `-raw1` opcodes.
- The app icon is drawn in code with GDI+, ported from the cairo original, so it is
  the same brick at 16 px and at 256 px, and it is embedded in the exe.
- Settings are remembered in `%APPDATA%\BrickCodeStudio\settings.txt`.
- The compiler error line is highlighted in the editor and scrolled into view.

### Earlier, as RCX Tower GUI

## 3.2

- Fixed a `MissingMethodException` on startup: one call resolved to a `String.Split`
  overload that does not exist on .NET Framework. Replaced with the `char[]` overload.
  Every external call in the assembly was audited against the .NET Framework API.
- Fixed the panel getting stuck: if a compile succeeded but `rcx_tool.py` could not be
  found afterwards, the buttons stayed disabled forever.

## 3.1

- Resizable window, compact layout below 800 px tall, and the size is remembered.

## 3.0

- Rewritten as a native Windows application. Earlier builds wrapped a hidden PowerShell
  process, which could die silently and leave nothing on screen.

## 2.0

- Scratch-style interface, `python` and `nqc` auto-detected in the application folder,
  compiler output shown in the console, and a 180 s watchdog for firmware uploads.
