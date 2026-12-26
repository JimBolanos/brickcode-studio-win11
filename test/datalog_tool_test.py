"""rcx_tool's datalog upload, against a pretend RCX.

    python test/datalog_tool_test.py
"""
import contextlib
import io
import os
import sys

sys.path.insert(0, os.path.join(os.path.dirname(__file__), "..", "package", "BrickCodeStudio"))
import rcx_tool

fails = 0


class FakeRCX(rcx_tool.RCXComm):
    """Entry 0 of an RCX datalog is its length, itself included."""

    def __init__(self, entries, short=False):
        self.log = [(0xFF, len(entries) + 1)] + entries
        self.asked = []
        self.short = short

    def send(self, opcode, params=b"", timeout=2000, retries=4):
        start = params[0] | (params[1] << 8)
        count = params[2] | (params[3] << 8)
        self.asked.append((start, count))
        reply = bytearray([0x5B])
        for source, value in self.log[start:start + count]:
            reply += bytes([source, value & 0xFF, (value >> 8) & 0xFF])
        if self.short and start:
            reply = reply[:-2]
        return bytes(reply)


def run(fake, *args):
    out = io.StringIO()
    with contextlib.redirect_stdout(out):
        ok = fake.datalog(*args)
    return ok, out.getvalue().splitlines()


def check(what, got, want):
    global fails
    if got == want:
        print("ok  ", what)
    else:
        print("FAIL", what, ": got", got, "want", want)
        fails += 1


# the same lines nqc -datalog_full prints, and no line for the length entry
fake = FakeRCX([(0x40, 45), (0x03, 10), (0x20, 128), (0x41, -20), (0x80, 754), (0x60, 5)])
ok, lines = run(fake)
check("succeeds", ok, True)
check("entry lines", lines[1:], ["Sensor 1: 45", "Variable 3: 10", "Timer 0: 128",
                                  "Sensor 2: -20", "Watch: 754", "60: 5"])

# a long log comes in pieces of ten, as nqc asks for it
fake = FakeRCX([(0x40, n) for n in range(25)])
ok, lines = run(fake)
check("25 entries: requests", fake.asked, [(0, 1), (1, 10), (11, 10), (21, 5)])
check("25 entries: all there", lines[1:], ["Sensor 1: %d" % n for n in range(25)])

# a count on the command line asks for that many
fake = FakeRCX([(0x40, n) for n in range(25)])
ok, lines = run(fake, "3")
check("count 3", lines[1:], ["Sensor 1: 0", "Sensor 1: 1", "Sensor 1: 2"])

ok, lines = run(FakeRCX([]))
check("empty log succeeds", ok, True)
check("empty log has no entry lines", lines[1:], [])

# a reply cut short is an error, not half a log that looks whole
ok, lines = run(FakeRCX([(0x40, 1), (0x40, 2)], short=True))
check("short reply fails", ok, False)
check("short reply prints no entries", [l for l in lines if l.startswith("Sensor")], [])

print("FAILS:", fails)
sys.exit(1 if fails else 0)
