"""The "watch" command of nxt_tool and rcx_tool, against pretend bricks.

    python test/watch_tool_test.py
"""
import io
import os
import queue
import sys

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.join(os.path.dirname(__file__), "..", "package", "BrickCodeStudio"))
import nxt_tool
import rcx_tool

fails = 0


def check(what, got, want):
    global fails
    if got == want:
        print("ok  ", what)
    else:
        print("FAIL", what, ": got", got, "want", want)
        fails += 1


def commands(*lines):
    q = queue.Queue()
    for line in lines:
        q.put(line)
    return q


class FakeNXT:
    def __init__(self):
        self.running = False
        self.types = [0x01, 0x00, 0x00, 0x0B]
        self.sent = []
        self.dead = False

    def transact(self, req, reply_len=64):
        if self.dead:
            raise IOError("cable out")
        req = bytes(req)
        self.sent.append(req)
        op = req[1]
        head = bytes([2, op, 0])
        if op == 0x11:                                   # running program
            return (head + b"demo.rxe\0" if self.running else bytes([2, op, 0xEC]) + bytes(20))
        if op == 0x01:
            self.running = False
            return head
        if op == 0x0B:
            return head + (7900).to_bytes(2, "little")
        if op == 0x06:                                   # motor A turned, B runs
            port = req[2]
            power, state, rot = [(0, 0, 90), (75, 0x20, -30), (0, 0, 0)][port]
            return (head + bytes([port, power & 0xFF, 7, 1, 0, state]) + bytes(12)
                    + rot.to_bytes(4, "little", signed=True))
        if op == 0x05:
            self.types[req[2]] = req[3]
            return head
        if op == 0x07:
            port = req[2]
            raw, scaled = [(100, 1), (1023, 0), (0, 0), (0, 0)][port]
            return (head + bytes([port, 1, 0, self.types[port], 0]) + raw.to_bytes(2, "little")
                    + bytes(2) + scaled.to_bytes(2, "little", signed=True) + bytes(2))
        if op == 0x10:                                   # ultrasonic answer
            return head + bytes([1, 23]) + bytes(15)
        return head


def nxt_run(fake, *typed, **kw):
    out = io.StringIO()
    nxt = nxt_tool.NXT(fake, sleep=lambda s: None)
    code = nxt_tool.cmd_watch(nxt, commands(*typed), out, interval=0, **kw)
    return code, out.getvalue().splitlines()


fake = FakeNXT()
code, lines = nxt_run(fake, max_rounds=1)
check("nxt: one line of readings", lines,
      ["DATA 7900 0 0 90 75 32 -30 0 0 0 1 100 1 -1 0 1023 0 -1 0 0 0 -1 11 0 0 23"])
check("nxt: asks the ultrasonic again", bytes([0, 0x0F, 3, 2, 1, 2, 0x42]) in fake.sent, True)
check("nxt: clean end", code, 0)

fake = FakeNXT()
fake.running = True
code, lines = nxt_run(fake, max_rounds=1)
check("nxt: a running program is said, not read", lines, ["RUNNING"])

fake = FakeNXT()
fake.running = True
code, lines = nxt_run(fake, "stop", max_rounds=1)
check("nxt: stop, then read", lines[0].split()[0], "DATA")

fake = FakeNXT()
code, lines = nxt_run(fake, "type 1 5 128", "type 9 1 1", "type x", "quit")
check("nxt: a chosen sensor is set", bytes([0, 0x05, 1, 5, 128]) in fake.sent, True)
check("nxt: and let go of on quit", fake.sent[-1], bytes([0, 0x05, 1, 0, 0]))
check("nxt: nonsense is ignored", [r for r in fake.sent if r[1] == 0x05 and r[2] > 3], [])
check("nxt: quit is clean", code, 0)

fake = FakeNXT()
fake.dead = True
code, lines = nxt_run(fake, max_rounds=1)
check("nxt: no answer", (code, lines), (1, ["NOBRICK"]))


class FakeRCX(rcx_tool.RCXComm):
    def __init__(self):
        self.asked = []
        self.dead = False
        self.types = [1, 3, 0]

    def send(self, opcode, params=b"", timeout=2000, retries=4):
        self.asked.append((opcode,) + tuple(params))
        if self.dead:
            return None
        ack = bytes([~opcode & 0xFF])
        if opcode == 0x30:
            return ack + (8200).to_bytes(2, "little")
        if opcode == 0x32:
            self.types[params[0]] = params[1]
            return ack
        if opcode == 0x42:
            return ack
        source, port = params
        value = {9: [1, 48, -5], 10: self.types, 3: [0x8F, 0x00, 0x40]}[source][port]
        return ack + (value & 0xFFFF).to_bytes(2, "little")


def rcx_run(fake, *typed, **kw):
    out = io.StringIO()
    code = rcx_tool.cmd_watch(fake, commands(*typed), out, interval=0,
                              sleep=lambda s: None, **kw)
    return code, out.getvalue().splitlines()


fake = FakeRCX()
code, lines = rcx_run(fake, max_rounds=1)
check("rcx: one line of readings", lines, ["DATA 1 1 48 3 -5 0 143 0 64 8200"])
check("rcx: clean end", code, 0)

fake = FakeRCX()
code, lines = rcx_run(fake, "type 2 4 224", "type 7 1 1", max_rounds=2)
check("rcx: a chosen sensor is set once, before reading",
      fake.asked[:2], [(0x32, 2, 4), (0x42, 2, 224)])
check("rcx: only once", sum(1 for a in fake.asked if a[0] == 0x32), 1)

fake = FakeRCX()
fake.dead = True
code, lines = rcx_run(fake, max_rounds=2)
check("rcx: no reply is said, and it keeps trying", lines, ["NOREPLY", "NOREPLY"])
check("rcx: one question per failed round", len(fake.asked), 2)

code, lines = rcx_run(FakeRCX(), "quit")
check("rcx: quit is clean", code, 0)

q = nxt_tool.stdin_queue(io.StringIO("Stop\n"))
check("stdin: lines, then quit when it closes",
      [q.get(timeout=2), q.get(timeout=2)], ["stop", "quit"])

print("FAILS:", fails)
sys.exit(1 if fails else 0)
