#!/usr/bin/env python3
"""
NXT Tool - talk to a LEGO MINDSTORMS NXT over USB.
Uses PyUSB + libusb-1.0 through the libusbK driver on Windows 10/11
(the same driver setup as rcx_tool.py; bind it with Zadig).

It speaks the LEGO Communication Protocol (LCP), which is public:
  - direct commands (start/stop a program, motors off, battery, beep)
  - system commands (open/write/close/delete a file, list files, firmware)

Usage:
    python nxt_tool.py probe                - Is an NXT there? Name, battery, firmware
    python nxt_tool.py info                 - Same, plus free memory
    python nxt_tool.py upload FILE.rxe      - Copy a compiled program to the NXT
    python nxt_tool.py upload FILE.rxe run  - ... and start it
    python nxt_tool.py run NAME             - Start a program already on the NXT
    python nxt_tool.py stop                 - Stop the program, motors off
    python nxt_tool.py list                 - Files on the NXT
    python nxt_tool.py beep                 - A short beep (is the link alive?)
    python nxt_tool.py files                - Files on the NXT, one "name<TAB>size" per line
    python nxt_tool.py delete NAME          - Delete a file on the NXT
    python nxt_tool.py fetch NAME FOLDER    - Copy files from the NXT ("*.csv" works)
    python nxt_tool.py screen               - Stream the NXT display (for the app):
                                              prints "FRAME <1600 hex digits>" twice a second;
                                              reads "press N" / "release N" (1 left, 2 enter,
                                              3 right, 4 exit) and "quit" on stdin
    python nxt_tool.py watch                - Stream what is on the ports (for the app):
                                              "DATA battery (power state degrees) x3
                                              (type raw scaled cm) x4" or "RUNNING";
                                              reads "type PORT TYPE MODE" (port 0-3),
                                              "stop" and "quit" on stdin

Exit code 0 = success, 1 = failure. Messages are printed in English.
"""

import sys
import os
import time

# --- LCP constants ----------------------------------------------------
VENDOR_ID  = 0x0694
PRODUCT_ID = 0x0002
EP_OUT     = 0x01
EP_IN      = 0x82
TIMEOUT_MS = 2000
NAME_LEN   = 20            # file names are packed in 20 bytes
READ_CHUNK = 58            # data bytes per SYS_READ (64 less its header)
CHUNK      = 60            # data bytes per SYS_WRITE (64-byte USB packet)

CMD_DIRECT_REPLY = 0x00
CMD_SYSTEM_REPLY = 0x01

DIRECT_START_PROGRAM    = 0x00
DIRECT_STOP_PROGRAM     = 0x01
DIRECT_PLAY_TONE        = 0x03
DIRECT_SET_OUTPUT_STATE = 0x04
DIRECT_GET_BATTERY      = 0x0B
DIRECT_GET_OUTPUT_STATE = 0x06
DIRECT_SET_INPUT_MODE   = 0x05
DIRECT_GET_INPUT_VALUES = 0x07
DIRECT_LS_WRITE         = 0x0F
DIRECT_LS_READ          = 0x10
DIRECT_GET_PROGRAM_NAME = 0x11

SYS_OPEN_READ    = 0x80
SYS_OPEN_WRITE   = 0x81
SYS_READ         = 0x82
SYS_WRITE        = 0x83
SYS_CLOSE        = 0x84
SYS_DELETE       = 0x85
SYS_FIND_FIRST   = 0x86
SYS_FIND_NEXT    = 0x87
SYS_GET_FIRMWARE = 0x88
SYS_READ_IOMAP   = 0x94
SYS_WRITE_IOMAP  = 0x95
SYS_GET_DEVINFO  = 0x9B

# The display and the buttons live in the firmware's modules (IOMap).
MOD_DISPLAY      = 0x000A0001
MOD_UI           = 0x000C0001
DISPLAY_NORMAL   = 119          # start of the normal screen inside the display module
SCREEN_BYTES     = 800          # 8 rows of 100 bytes, bit i = line row*8+i
SCREEN_CHUNK     = 50
UI_OFF_BUTTON    = 28

FILE_NOT_FOUND   = 0x87

STATUS = {
    0x00: "success",
    0x20: "pending communication transaction in progress",
    0x40: "specified mailbox queue is empty",
    0x81: "no more handles",
    0x82: "no space",
    0x83: "no more files",
    0x84: "end of file expected",
    0x85: "end of file",
    0x86: "not a linear file",
    0x87: "file not found",
    0x88: "handle already closed",
    0x89: "no linear space",
    0x8A: "undefined error",
    0x8B: "file is busy",
    0x8C: "no write buffers",
    0x8D: "append not possible",
    0x8E: "file is full",
    0x8F: "file already exists",
    0x90: "module not found",
    0x91: "out of boundary",
    0x92: "illegal file name",
    0x93: "illegal handle",
    0xBD: "request failed (the program or file may not exist)",
    0xBE: "unknown command opcode",
    0xBF: "insane packet",
    0xC0: "data contains out-of-range values",
    0xDD: "communication bus error",
    0xDE: "no free memory in communication buffer",
    0xDF: "specified channel/connection is not valid",
    0xE0: "specified channel/connection not configured or busy",
    0xEC: "no active program",
    0xED: "illegal size specified",
    0xEE: "illegal mailbox queue ID specified",
    0xEF: "attempted to access invalid field of a structure",
    0xF0: "bad input or output specified",
    0xFB: "insufficient memory available",
    0xFF: "bad arguments",
}


def friendly(err):
    """libusb's own messages say nothing useful to a person."""
    text = str(err)
    low = text.lower()
    if "not supported" in low or "not implemented" in low or "errno 78" in low:
        return ("%s -- the USB link to the NXT is in a bad state. Unplug the NXT, "
                "plug it in again (same USB port) and try again." % text)
    if "access denied" in low or "errno 13" in low or "busy" in low:
        return ("%s -- another program has the NXT open (NXT-G, NXT-Scratch, the "
                "NXT Explorer or Screen window). Close it and try again." % text)
    if "timeout" in low or "errno 110" in low:
        return ("%s -- the NXT did not answer. Check that it is on and the cable is in; "
                "if it does not help, unplug it and plug it in again." % text)
    return text


def status_text(code):
    return "0x%02X %s" % (code, STATUS.get(code, "unknown status"))


# --- transport --------------------------------------------------------
class UsbTransport:
    """Bulk transfers to the NXT through pyusb + the bundled libusb dll."""

    def __init__(self):
        import usb.core
        import usb.backend.libusb1 as libusb1
        here = os.path.dirname(os.path.abspath(__file__))
        dll = os.path.join(here, "libusb-1.0.dll")
        if os.path.exists(dll):
            be = libusb1.get_backend(find_library=lambda x: dll)
        else:
            be = libusb1.get_backend()          # system libusb (Linux/macOS tests)
        if be is None:
            raise RuntimeError("Cannot load libusb-1.0 (libusb-1.0.dll next to this script).")
        self.usb = usb
        self.dev = usb.core.find(idVendor=VENDOR_ID, idProduct=PRODUCT_ID, backend=be)
        if self.dev is None:
            raise RuntimeError(
                "NXT not found over USB. Is it on and plugged in? "
                "On Windows it needs a USB driver (see driver\\README-driver.txt).")
        try:
            if self.dev.is_kernel_driver_active(0):
                self.dev.detach_kernel_driver(0)
        except (usb.core.USBError, NotImplementedError):
            pass
        try:
            self.dev.set_configuration()
        except usb.core.USBError:
            pass                                 # already configured
        try:
            usb.util.claim_interface(self.dev, 0)
        except usb.core.USBError as e:
            raise RuntimeError("Cannot open the NXT (%s). Another program may be using it, "
                               "or the USB driver is not installed for it." % friendly(e))

    def transact(self, req, reply_len=64):
        self.dev.write(EP_OUT, bytes(req), TIMEOUT_MS)
        return bytes(self.dev.read(EP_IN, reply_len, TIMEOUT_MS))

    def close(self):
        try:
            self.usb.util.release_interface(self.dev, 0)
            self.usb.util.dispose_resources(self.dev)
        except Exception:
            pass


# --- the NXT ----------------------------------------------------------
def pack_name(name):
    raw = name.encode("latin-1", "replace")[:NAME_LEN - 1]
    return raw + b"\x00" * (NAME_LEN - len(raw))


def local_name(name):
    """A name from the brick, made safe for a file on this computer."""
    safe = "".join("_" if c in '<>:"/\\|?*' or c < " " else c for c in name)
    return safe if safe.strip(". ") else "file"


def nxt_file_name(path):
    """At most 15 characters plus .rxe (the NXT limit). Never cut the extension."""
    base = os.path.basename(path)
    dot = base.rfind(".")
    if dot > 0:
        base = base[:dot]
    return base[:15] + ".rxe"


class NXT:
    def __init__(self, transport, sleep=time.sleep):
        self.t = transport
        self.sleep = sleep

    def send(self, req, quiet_fail=False):
        """Send one packet, return the reply (bytes) or None on a USB error."""
        try:
            rep = self.t.transact(req)
        except Exception as e:
            if not quiet_fail:
                print("  [USB] %s" % friendly(e))
            return None
        return rep if len(rep) >= 3 else None

    def direct(self, op, payload=b"", quiet_fail=False):
        return self.send(bytes([CMD_DIRECT_REPLY, op]) + payload, quiet_fail)

    def system(self, op, payload=b"", quiet_fail=False):
        return self.send(bytes([CMD_SYSTEM_REPLY, op]) + payload, quiet_fail)

    # -- queries
    def battery_mv(self):
        r = self.direct(DIRECT_GET_BATTERY)
        if r and r[2] == 0 and len(r) >= 5:
            return r[3] | (r[4] << 8)
        return None

    def firmware(self):
        r = self.system(SYS_GET_FIRMWARE)
        if r and r[2] == 0 and len(r) >= 7:
            return "protocol %d.%d, firmware %d.%d" % (r[4], r[3], r[6], r[5])
        return None

    def device_info(self):
        r = self.system(SYS_GET_DEVINFO)
        if r and r[2] == 0 and len(r) >= 33:
            name = r[3:18].split(b"\x00")[0].decode("latin-1")
            free = r[29] | (r[30] << 8) | (r[31] << 16) | (r[32] << 24)
            return name, free
        return None, None

    # -- actions
    def beep(self):
        r = self.direct(DIRECT_PLAY_TONE, bytes([0xB8, 0x01, 0xF4, 0x01]))  # 440 Hz, 500 ms
        return bool(r and r[2] == 0)

    def stop(self):
        """Stop the running program (it is fine if none is running) and motors off."""
        self.direct(DIRECT_STOP_PROGRAM, quiet_fail=True)
        self.direct(DIRECT_SET_OUTPUT_STATE, bytes([0xFF]) + bytes(9), quiet_fail=True)
        return True

    def start(self, name):
        r = self.direct(DIRECT_START_PROGRAM, pack_name(name))
        if r is None:
            return False
        if r[2] != 0:
            print("  [FAIL] Could not start %s: %s" % (name, status_text(r[2])))
            return False
        return True

    def list_files(self, pattern="*.*"):
        """(name, size) of the files that match, or None if the NXT did not
        answer. One handle per search, closed at the end."""
        files = []
        r = self.system(SYS_FIND_FIRST, pack_name(pattern))
        if r is None:
            return None
        if r[2] != 0:
            return files if r[2] == FILE_NOT_FOUND else None
        handle = r[3]
        while r and r[2] == 0 and len(r) >= 28:
            name = r[4:24].split(b"\x00")[0].decode("latin-1")
            size = r[24] | (r[25] << 8) | (r[26] << 16) | (r[27] << 24)
            files.append((name, size))
            r = self.system(SYS_FIND_NEXT, bytes([handle]))
        self.system(SYS_CLOSE, bytes([handle]), quiet_fail=True)
        return files if r else None

    def read_file(self, name):
        """The file's bytes, or None (the reason is printed)."""
        r = self.system(SYS_OPEN_READ, pack_name(name))
        if r is None or r[2] != 0 or len(r) < 8:
            why = "the NXT did not answer" if r is None else status_text(r[2])
            print("  [FAIL] Could not read %s: %s" % (name, why))
            return None
        handle = r[3]
        size = int.from_bytes(r[4:8], "little")
        data = bytearray()
        while len(data) < size:
            want = min(READ_CHUNK, size - len(data))
            r = self.system(SYS_READ, bytes([handle]) + want.to_bytes(2, "little"))
            if r is None or r[2] != 0 or len(r) < 6 + want:
                break
            data += r[6:6 + want]
        self.system(SYS_CLOSE, bytes([handle]), quiet_fail=True)
        if len(data) != size:
            print("  [FAIL] Lost the NXT while reading %s." % name)
            return None
        return bytes(data)

    def fetch(self, pattern, folder):
        """Copy the files that match into `folder`, printing "name<TAB>size"."""
        files = self.list_files(pattern)
        if files is None:
            print("  [FAIL] The NXT did not answer.")
            return False
        if not files and not pattern.startswith("*"):
            print("  [FAIL] %s is not on the NXT." % pattern)
            return False
        ok = True
        for name, _ in files:
            data = self.read_file(name)
            if data is None:
                ok = False
                continue
            safe = local_name(name)
            with open(os.path.join(folder, safe), "wb") as f:
                f.write(data)
            print("%s\t%d" % (safe, len(data)))
        return ok

    def delete(self, name):
        r = self.system(SYS_DELETE, pack_name(name))
        if r is None:
            return False
        if r[2] != 0:
            print("  [FAIL] Could not delete %s: %s" % (name, status_text(r[2])))
            return False
        return True

    def read_screen(self):
        """The 100 x 64 display as 800 bytes, or None if the NXT stopped answering."""
        buf = bytearray()
        for i in range(SCREEN_BYTES // SCREEN_CHUNK):
            off = DISPLAY_NORMAL + i * SCREEN_CHUNK
            req = (bytes([CMD_SYSTEM_REPLY, SYS_READ_IOMAP]) + MOD_DISPLAY.to_bytes(4, "little")
                   + off.to_bytes(2, "little") + SCREEN_CHUNK.to_bytes(2, "little"))
            r = self.send(req, quiet_fail=True)
            if r is None or r[2] != 0 or len(r) < 9 + SCREEN_CHUNK:
                return None
            buf += r[9:9 + SCREEN_CHUNK]
        return bytes(buf)

    def press(self, value):
        """On-screen button: 1 left, 2 enter, 3 right, 4 exit pressed; add 8 to release."""
        req = (bytes([CMD_SYSTEM_REPLY, SYS_WRITE_IOMAP]) + MOD_UI.to_bytes(4, "little")
               + UI_OFF_BUTTON.to_bytes(2, "little") + (1).to_bytes(2, "little")
               + bytes([value]))
        r = self.send(req, quiet_fail=True)
        return bool(r and r[2] == 0)

    def upload(self, name, data, run=False):
        size = len(data)
        # A program from an earlier run may still hold the motors: stop it first.
        if run:
            self.stop()
            self.sleep(0.3)

        # Delete the old copy, open the new file. If the NXT says it is busy,
        # stop whatever is running and try again (up to 4 times).
        handle = None
        last = None
        for attempt in range(4):
            if attempt:
                self.direct(DIRECT_STOP_PROGRAM, quiet_fail=True)
                self.sleep(0.5)
            self.system(SYS_DELETE, pack_name(name), quiet_fail=True)  # failure is fine
            r = self.system(SYS_OPEN_WRITE, pack_name(name) + size.to_bytes(4, "little"))
            last = r
            if r is not None and r[2] == 0:
                handle = r[3]
                break
        if handle is None:
            if last is None:
                print("  [FAIL] The NXT did not answer.")
            else:
                print("  [FAIL] The NXT refused the file: %s" % status_text(last[2]))
            return False

        for i in range(0, size, CHUNK):
            chunk = data[i:i + CHUNK]
            r = self.system(SYS_WRITE, bytes([handle]) + chunk)
            if r is None or r[2] != 0:
                print("  [FAIL] Write failed at byte %d%s" %
                      (i, "" if r is None else ": " + status_text(r[2])))
                return False

        r = self.system(SYS_CLOSE, bytes([handle]))
        if r is None or r[2] != 0:
            print("  [FAIL] Could not close the file on the NXT.")
            return False
        print("  [OK] Sent %s (%d bytes)." % (name, size))

        if run:
            if not self.start(name):
                return False
            print("  [OK] Running on the NXT.")
        return True


# --- the live screen --------------------------------------------------
def cmd_screen(nxt, inp=None, out=None, interval=0.5, max_frames=None):
    """Stream the display. One line per frame: FRAME <hex>. Commands arrive on
    stdin, one per line: press N, release N, quit. Returns 0 on a clean quit."""
    import threading
    inp = sys.stdin if inp is None else inp
    out = sys.stdout if out is None else out
    cmds = []
    lock = threading.Lock()

    def reader():
        for line in inp:
            with lock:
                cmds.append(line.strip().lower())
            if line.strip().lower() == "quit":
                return
        with lock:
            cmds.append("quit")             # stdin closed: the app is gone

    th = threading.Thread(target=reader)
    th.daemon = True
    th.start()
    frames = 0
    next_frame = 0.0
    while True:
        with lock:
            todo, cmds[:] = list(cmds), []
        for c in todo:
            if c == "quit":
                return 0
            parts = c.split()
            if len(parts) == 2 and parts[0] in ("press", "release") and parts[1] in "1234":
                v = int(parts[1]) + (8 if parts[0] == "release" else 0)
                if not nxt.press(v):
                    out.write("ERROR The NXT did not accept the button.\n")
                    out.flush()
                next_frame = 0.0            # show the result at once
        now = time.time()
        if now >= next_frame:
            data = nxt.read_screen()
            if data is None:
                out.write("ERROR Lost connection to the NXT.\n")
                out.flush()
                return 1
            out.write("FRAME " + data.hex() + "\n")
            out.flush()
            frames += 1
            if max_frames is not None and frames >= max_frames:
                return 0
            next_frame = now + interval
        nxt.sleep(0.02)


# --- watch: what is on each port ---------------------------------------
def stdin_queue(inp):
    """The app's commands, read on a thread; "quit" when stdin closes."""
    import queue
    import threading
    q = queue.Queue()

    def reader():
        for line in inp:
            q.put(line.strip().lower())
        q.put("quit")

    th = threading.Thread(target=reader)
    th.daemon = True
    th.start()
    return q


def signed(data):
    return int.from_bytes(data, "little", signed=True)


def watch_round(nxt):
    """One line about the ports, or None if the NXT stopped answering."""
    def ask(op, *payload):
        return nxt.direct(op, bytes(payload), quiet_fail=True)

    r = ask(DIRECT_GET_PROGRAM_NAME)
    if r is None:
        return None
    if r[2] == 0:
        return "RUNNING"
    mv = nxt.battery_mv()
    if mv is None:
        return None
    n = [mv]
    for port in range(3):
        r = ask(DIRECT_GET_OUTPUT_STATE, port)
        if r is None:
            return None
        ok = r[2] == 0 and len(r) >= 25
        n += [signed(r[4:5]), r[8], signed(r[21:25])] if ok else [0, 0, 0]
    for port in range(4):
        r = ask(DIRECT_GET_INPUT_VALUES, port)
        if r is None:
            return None
        ok = r[2] == 0 and len(r) >= 14
        kind = r[6] if ok else 0
        values = [kind, r[8] | (r[9] << 8), signed(r[12:14])] if ok else [0, 0, 0]
        cm = -1
        if kind in (0x0A, 0x0B):        # ultrasonic, on I2C: last answer, ask again
            r = ask(DIRECT_LS_READ, port)
            if r is None:
                return None
            if r[2] == 0 and len(r) >= 5 and r[3] >= 1:
                cm = r[4]
            if ask(DIRECT_LS_WRITE, port, 2, 1, 0x02, 0x42) is None:
                return None
        n += values + [cm]
    return "DATA " + " ".join(str(v) for v in n)


def cmd_watch(nxt, cmds, out=None, interval=0.2, max_rounds=None):
    """Stream the ports until "quit". Sensors set from here are let go of."""
    out = sys.stdout if out is None else out
    mine = set()
    rounds = 0
    while True:
        while not cmds.empty():
            parts = cmds.get().split()
            if parts == ["quit"]:
                for port in mine:
                    nxt.direct(DIRECT_SET_INPUT_MODE, bytes([port, 0, 0]), quiet_fail=True)
                return 0
            if parts == ["stop"]:
                nxt.direct(DIRECT_STOP_PROGRAM, quiet_fail=True)
            elif len(parts) == 4 and parts[0] == "type" and all(x.isdigit() for x in parts[1:]):
                port, kind, mode = (int(x) for x in parts[1:])
                if port < 4 and kind < 256 and mode < 256:
                    nxt.direct(DIRECT_SET_INPUT_MODE, bytes([port, kind, mode]), quiet_fail=True)
                    mine.add(port)
        line = watch_round(nxt)
        out.write((line or "NOBRICK") + "\n")
        out.flush()
        if line is None:
            return 1
        rounds += 1
        if max_rounds is not None and rounds >= max_rounds:
            return 0
        nxt.sleep(interval)


# --- command line -----------------------------------------------------
def cmd_probe(nxt, full=False):
    name, free = nxt.device_info()
    print("[OK] NXT found.")
    if name is not None:
        print("  Name     : %s" % name)
    fw = nxt.firmware()
    if fw:
        print("  Firmware : %s" % fw)
    mv = nxt.battery_mv()
    if mv is not None:
        print("  Battery  : %.2f V" % (mv / 1000.0))
    if full and free is not None:
        print("  Free     : %d bytes" % free)
    return True


def main(argv=None, transport=None):
    argv = sys.argv if argv is None else argv
    if len(argv) < 2:
        print(__doc__)
        return 1
    cmd = argv[1].lower()
    if cmd not in ("probe", "info", "upload", "run", "stop", "list", "beep",
                   "files", "delete", "screen", "fetch", "watch"):
        print("Unknown: %s" % cmd)
        print(__doc__)
        return 1
    if cmd == "upload" and len(argv) < 3:
        print("Usage: nxt_tool.py upload <file.rxe> [run]")
        return 1
    if cmd == "fetch" and len(argv) < 4:
        print("Usage: nxt_tool.py fetch <name or *.csv> <folder>")
        return 1
    if cmd == "delete" and len(argv) < 3:
        print("Usage: nxt_tool.py delete <name>")
        return 1
    if cmd == "run" and len(argv) < 3:
        print("Usage: nxt_tool.py run <name>")
        return 1

    own = transport is None
    try:
        t = transport or UsbTransport()
    except Exception as e:
        print("[ERROR] %s" % friendly(e))
        return 1
    nxt = NXT(t)
    ok = True
    try:
        if cmd in ("probe", "info"):
            ok = cmd_probe(nxt, full=(cmd == "info"))
        elif cmd == "beep":
            ok = nxt.beep()
            print("  [OK] Beep." if ok else "  [FAIL] No answer.")
        elif cmd == "stop":
            nxt.stop()
            print("  [OK] Stopped.")
        elif cmd == "list":
            files = nxt.list_files() or []
            for n, s in files:
                print("  %-24s %8d bytes" % (n, s))
            print("  %d file(s)." % len(files))
        elif cmd == "files":
            for n, sz in nxt.list_files() or []:
                print("%s\t%d" % (n, sz))
        elif cmd == "delete":
            ok = nxt.delete(argv[2])
            if ok:
                print("  [OK] Deleted %s." % argv[2])
        elif cmd == "fetch":
            ok = nxt.fetch(argv[2], argv[3])
        elif cmd == "screen":
            return cmd_screen(nxt)
        elif cmd == "watch":
            return cmd_watch(nxt, stdin_queue(sys.stdin))
        elif cmd == "run":
            name = argv[2]
            if "." not in name:
                name += ".rxe"
            nxt.stop()
            nxt.sleep(0.3)
            ok = nxt.start(name)
            if ok:
                print("  [OK] Running on the NXT.")
        elif cmd == "upload":
            path = argv[2]
            if not os.path.isfile(path):
                print("[ERROR] Cannot read %s" % path)
                return 1
            with open(path, "rb") as f:
                data = f.read()
            name = nxt_file_name(path)
            print("Sending %s to the NXT ..." % name)
            ok = nxt.upload(name, data, run=(len(argv) > 3 and argv[3].lower() == "run"))
    finally:
        if own:
            t.close()
    return 0 if ok else 1


if __name__ == "__main__":
    sys.exit(main())
