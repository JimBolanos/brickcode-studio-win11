"""nxt_tool's file download, against a pretend NXT.

    python test/nxt_fetch_test.py
"""
import contextlib
import io
import os
import sys
import tempfile

sys.path.insert(0, os.path.join(os.path.dirname(__file__), "..", "package", "BrickCodeStudio"))
import nxt_tool

fails = 0


def check(what, got, want):
    global fails
    if got == want:
        print("ok  ", what)
    else:
        print("FAIL", what, ": got", got, "want", want)
        fails += 1


class FakeNXT:
    """One handle per search or open file, as the LEGO protocol has it."""

    def __init__(self, files, silent_on=None):
        self.files = files
        self.open = {}
        self.biggest = 0
        self.silent_on = silent_on

    def entry(self, handle):
        pattern, left = self.open[handle]
        if not left:
            return None
        name = left.pop(0)
        return (bytes([2, 0x86, 0, handle]) + name.encode().ljust(20, b"\0")
                + len(self.files[name]).to_bytes(4, "little"))

    def transact(self, req, reply_len=64):
        op, h = req[1], req[2]
        if op == self.silent_on:
            raise IOError("cable out")
        if op in (0x80, 0x86):
            name = bytes(req[2:]).split(b"\0")[0].decode()
            handle = len(self.open) + 1
            while handle in self.open:
                handle += 1
        if op == 0x86:
            found = [n for n in self.files
                     if name == "*.*" or n == name or (name[0] == "*" and n.endswith(name[1:]))]
            if not found:
                return bytes([2, op, 0x87, 0])
            self.open[handle] = (name, found)
            return self.entry(handle)
        if op == 0x87:
            if h not in self.open:
                return bytes([2, op, 0x93, 0])
            return self.entry(h) or bytes([2, op, 0x87, h])
        if op == 0x80:
            if name not in self.files:
                return bytes([2, op, 0x87, 0, 0, 0, 0, 0])
            self.open[handle] = [name, 0]
            return bytes([2, op, 0, handle]) + len(self.files[name]).to_bytes(4, "little")
        if op == 0x82:
            name, pos = self.open[h]
            want = req[3] | (req[4] << 8)
            self.biggest = max(self.biggest, want)
            data = self.files[name][pos:pos + want]
            self.open[h][1] = pos + len(data)
            return bytes([2, op, 0, h]) + len(data).to_bytes(2, "little") + data
        if op == 0x84:
            self.open.pop(h, None)
            return bytes([2, op, 0, h])
        return bytes([2, op, 0xBE])

    def close(self):
        pass


FILES = {"datalog.csv": bytes(range(256)) * 2, "Line.rxe": b"x" * 30,
         "temp.csv": b"t\n1\n", "a:b?.csv": b"1"}


def run(fake, *args):
    out = io.StringIO()
    with contextlib.redirect_stdout(out):
        code = nxt_tool.main(["nxt_tool.py"] + list(args), transport=fake)
    return code, out.getvalue()


def read(folder, name):
    with open(os.path.join(folder, name), "rb") as f:
        return f.read()


fake = FakeNXT(FILES)
code, text = run(fake, "files")
check("lists every file", [l.split("\t")[0] for l in text.splitlines()], list(FILES))
check("listing closes its handle", fake.open, {})

with tempfile.TemporaryDirectory() as d:
    code, text = run(fake, "fetch", "datalog.csv", d)
    check("one file succeeds", code, 0)
    check("says what it saved", text, "datalog.csv\t512\n")
    check("same bytes", read(d, "datalog.csv"), FILES["datalog.csv"])
    check("fits one USB packet", fake.biggest, 58)
    check("handles closed", fake.open, {})

with tempfile.TemporaryDirectory() as d:
    code, text = run(fake, "fetch", "*.csv", d)
    check("every csv", sorted(os.listdir(d)), ["a_b_.csv", "datalog.csv", "temp.csv"])
    check("csv pattern succeeds", code, 0)

with tempfile.TemporaryDirectory() as d:
    code, text = run(fake, "fetch", "*.log", d)
    check("nothing to fetch is not an error", (code, text, os.listdir(d)), (0, "", []))

with tempfile.TemporaryDirectory() as d:
    code, text = run(fake, "fetch", "gone.csv", d)
    check("a named file that is not there fails", (code, "gone.csv" in text), (1, True))

with tempfile.TemporaryDirectory() as d:
    code, text = run(FakeNXT(FILES, silent_on=0x82), "fetch", "datalog.csv", d)
    check("lost connection fails", code, 1)
    check("and leaves no half file", os.listdir(d), [])

with tempfile.TemporaryDirectory() as d:
    code, text = run(FakeNXT(FILES, silent_on=0x86), "fetch", "*.csv", d)
    check("no answer is not 'no files'", code, 1)

print("FAILS:", fails)
sys.exit(1 if fails else 0)
