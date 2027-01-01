# Notes for Claude

BrickCode Studio, Windows edition: a C# WinForms editor for the LEGO RCX, the
Scout, the Spybot and the NXT, plus entry points to the Pybricks block editors (EV3, BOOST
Move Hub, SPIKE Essential, Technic Hub, SPIKE Prime, Robot Inventor, City
Hub), plus blocks for the WeDo 2.0 hub.
RCX and Scout use NQC (`nqc.exe`) through the USB tower. The NXT uses NXC:
`nbc.exe` compiles, `nxt_tool.py` talks LCP over USB (pyusb + libusb-1.0,
WinUSB or libusbK driver). The Pybricks bricks are handled by the pages
themselves: the app opens them in Chrome or Edge (`OpenPybricks` in `Main.cs`)
and sends nothing.

The other edition, GTK4 and C, for Linux and macOS, lives in
[brickcode-studio-apple-linux](https://github.com/JimBolanos/brickcode-studio-apple-linux)
and does support the NXT.

## Build

```
build.bat        compiles src\*.cs, and refreshes the exe inside package\
package.bat      builds BrickCodeStudio-Windows-completo.zip for a release
```

`build.bat` uses the C# compiler that ships with the .NET Framework, so there
is nothing to install. **It only runs on Windows** — there is no way to produce
the real `.exe` from a Mac or a Linux container. `mcs` from mono will catch
syntax and type errors but does not produce a shippable binary.

2.1.2 shipped with `package\BrickCodeStudio\BrickCodeStudio.exe` one build
behind its own sources, because `build.bat` wrote only `dist\` and the packaged
copy was refreshed by hand. Both scripts now guard against that: `build.bat`
refreshes it, and `package.bat` refuses to zip an exe older than any file under
`src\`. Do not work around that refusal — rebuild.

## The code screen

`Chrome.cs` (file tabs, status bar, console) and `CodeScreen.cs` (top and bottom
bars, the panels over the editor) follow the GTK edition. `Tabs.cs` keeps one
`CodeEditor` per tab; the front one is `editor`, `filePath` and `dirty`.
`Firmware.cs` is the firmware window of the GTK edition; it follows the lines of
`rcx_tool.py`. `nqc` wants `-O<file>` in one argument. Buttons are lettered in
`Orbitron-ExtraBold.ttf`, loaded from beside the exe; it has no middle dot, so use
`•` in button text. The app icon is `Bk.DrawLogo` in `Bricks.cs`;
`assets\brickcode.ico` is the same drawing.

`test\UiTest.cs` drives the real window (build line in the file). Under mono the
private font does not draw: copy it to `~/.fonts` for screenshots.

## The update check

`src\Update.cs` asks GitHub for the latest release at startup and from About;
it only offers the download page. Its pure part has tests, outside `src\` so
`build.bat` leaves them out:

```
csc /out:UpdateTest.exe test\UpdateTest.cs src\Update.cs
```

The datalog export (`src\Datalog.cs`, and `datalog` in `rcx_tool.py`) has two:

```
csc /out:DatalogTest.exe test\DatalogTest.cs src\Datalog.cs
python test\datalog_tool_test.py
```

A release has to be tagged `vX.Y.Z` for older copies to notice it.

## The block editors

The pages in `package\BrickCodeStudio\blocks\` are **generated**. Do not
edit them here. They are built in the other repo and copied over:

```
blocks/brickcode-blocks-rcx.html  ->  blocks\brickcode-blocks.html      (data-pin="nqc-only")
blocks/brickcode-blocks-nxt.html  ->  blocks\brickcode-blocks-nxt.html  (data-pin="nxc-only")
blocks/brickcode-blocks-spy.html  ->  blocks\                            (data-pin="spy-only")
pybricks/pybricks-blocks.html     ->  blocks\pybricks-blocks.html
pybricks/{boost,city,essential,technic,spike,inventor}-blocks.html  ->  blocks\
wedo/wedo-blocks.html             ->  blocks\
movehub/movehub-blocks.html       ->  blocks\                            (beta)
duplo/duplo-control.html          ->  blocks\                            (beta)
```

The pin is an attribute on `<html>` inside each file, which pins the editor to
one language and removes the language switch. It has to live inside the file:
`OpenPage()` opens the page with `ShellExecute`, which resolves a `file:` URL
back to a plain path and loses everything after the `#`. That is why there are
separate files instead of a URL fragment.

## The NXT

`nxt_tool.py` has `info`, `beep`, `upload [run]`, `run`, `stop`, `list`, `screen`,
`watch`. `src/Watch.cs` draws what `nxt_tool.py watch` / `rcx_tool.py watch` print
(the line format is in their help); `python test/watch_tool_test.py` checks both
against pretend bricks.
`Compile(run)` in `Main.cs` chains `NbcStep` (nbc.exe, `-O=out.rxe`) and
`NxtStep` (upload, optional run). nbc prints `# Status` noise, which `Post()`
filters, and errors as `File "x" ; line N` / `# Error: ...`, which it parses
to highlight the line. Hardware-tested on firmware 1.31 with WinUSB. Do not
swap an NXT-G user's driver for libusbK.

nbc.exe is MPL 1.1 (John Hansen, BricxCC), bundled unchanged; see
`licenses\nbc-LICENSE-MPL-1.1.txt`.

## Windows on ARM

Zadig does not work there. `driver\arm-driver.bat` (with `.ps1` and `.cs`)
gives the tower (`0694:0001`) and the NXT (`0694:0002`) the WinUSB driver of
Windows and writes the `DeviceInterfaceGUIDs` that libusb looks for. Python
must be the x64 one, because the bundled libusb is x64. Tried on Windows 11 ARM
in a UTM virtual machine, not on a physical ARM PC.

## The USB tower

`nqc` opens the tower as `\\.\LEGOTOWER1`, LEGO's own driver, which was never
signed for 64-bit Windows 10 or 11. So **nqc compiles only**, and
`rcx_tool.py` carries the program to the brick over libusbK, bound with Zadig.
That approach is [beckmx's](https://github.com/beckmx/lego-tower-rcx).

A serial tower on a COM port is different: there nqc does everything, and the
Python path is not used at all.

`rcx_tool.py` here is patched — upstream used opcode `0x51` (PlaySound) instead
of `0x91` (Select Program) for the program slot, so downloading to any slot but
the first never landed where it should.

## Keeping Blockly up to date

The block editors here are built copies. Before refreshing them, check in the
apple-linux repo whether Blockly has a newer release (see "Keeping Blockly up
to date" in its CLAUDE.md).

## Untested

Opening the editor from **File → Block editor…** on real Windows. The pin is
inside the file so it should hold, but nobody has watched it happen yet. If the
NQC/NXC switch appears, the pin did not take.
