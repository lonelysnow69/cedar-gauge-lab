"""Moonfold independent acceptance check. Python 3.10+, no network or third-party packages."""
import csv
import hashlib
from pathlib import Path
import random
import re
import struct
import sys

KEYS = "URDL."
AXES = dict(zip(KEYS, (-1j, 1, 1j, -1, 0)))
TWIST = {"M": "ULDR.", "C": "RDLU.", "O": "DLUR."}
HOME = Path(__file__).resolve().parents[1]


class CheckError(Exception):
    pass


def test(condition, message):
    if not condition:
        raise CheckError(message)


def table(file):
    with file.open(encoding="utf-8-sig", newline="") as f:
        return list(csv.DictReader(f))


class Evidence:
    def __init__(self, file, headings):
        self.file = file
        self.head = headings.split()
        with file.open(encoding="utf-8-sig", newline="") as src:
            data = list(csv.reader(src))
        test(bool(data) and data[0] == self.head, file.name + " header")
        self.data = data
        self.cursor = 1

    def expect(self, *row):
        name = f"{self.file.name} line {self.cursor+1}"
        test(self.cursor < len(self.data), f"{name}: missing")
        values = self.data[self.cursor]
        test(len(values) == len(row) == len(self.head), f"{name}: field count")
        for k, have, want in zip(self.head, values, row):
            test(have == str(want), f"{name} {k}: got {have!r}, expected {want!r}")
        self.cursor += 1

    def end(self):
        test(len(self.data) == self.cursor, self.file.name + " extra row")


class Board:
    """Coordinates are complex numbers. Sets store lit/removed squares, the tape holds raw characters."""
    def __init__(self, row):
        self.n = int(row["id"])
        self.delay = int(row["delay"])
        self.limit = int(row["limit"])
        self.echo = dict(zip(KEYS, TWIST[row["fold"]]))
        parts = row["rows"].split("/")
        self.w = len(parts[0])
        self.text = "".join(parts)
        test(all(len(r) == self.w for r in parts), "ragged board")
        test(1 <= self.delay <= 3 and 1 <= self.limit <= 60 and 0 < self.w <= 8 and len(parts) <= 8, "board bound")
        test(all(self.text.count(c) == 1 for c in "ABab"), "actor or seal")
        test(self.text.count("p") == self.text.count("g") <= 1, "gate")
        test(set(self.text) <= set("ABabpg~*._"), "cell")
        self.kind = {x+y*1j: c for y, r in enumerate(parts) for x, c in enumerate(r) if c != "_"}
        self.index = {p: int(p.real + self.w*p.imag) for p in self.kind}
        self.stars = {p: 1 << i for i, p in enumerate(k for k in self.kind if self.kind[k] == "*")}
        self.paper = {p: 1 << i for i, p in enumerate(k for k in self.kind if self.kind[k] == "~")}
        test(max(len(self.stars), len(self.paper)) <= 4, "mask overflow")
        place = {c: p for p, c in self.kind.items()}
        self.plate = place.get("p")
        self.door = place.get("g")
        self.end = place["a"], place["b"]
        self.start = place["A"], place["B"], self.delay * ".", frozenset(self.stars), frozenset()
        self.tape_numbers = {}

    def advance(self, pos, command):
        a, b, tape, dark, holes = pos
        outcome = 0
        proposed = []
        for order, (p, k) in enumerate(((a, command), (b, self.echo[tape[0]]))):
            aim = p + AXES[k]
            if aim not in self.kind:
                outcome |= 1 << order
            elif aim in holes:
                outcome |= 8
            elif k != "." and aim == self.door and self.plate not in (a, b):
                outcome |= 4
            else:
                proposed.append(aim)
                continue
            proposed.append(p)
        if proposed[0] == proposed[1] or proposed == [b, a]:
            outcome |= 16 if proposed[0] == proposed[1] else 32
            proposed = [a, b]
        elif b == proposed[0] or a == proposed[1]:
            outcome |= 64
        vacated = {a, b}.difference(proposed)
        discarded = vacated.intersection(self.paper)
        if discarded:
            outcome |= 128
        if not dark.isdisjoint(proposed):
            outcome |= 256
        # A transfer between actors is also an entrance for the second actor.
        if proposed[0] == self.door and a != self.door or proposed[1] == self.door and b != self.door:
            outcome |= 512
        if self.plate in proposed:
            outcome |= 1024
        answer = (*proposed, tape[1:] + command, dark.difference(proposed), holes.union(discarded))
        return answer, outcome

    def won(self, p):
        return not p[3] and p[:2] == self.end

    def unpack(self, p):
        a, b, tape, dark, holes = p
        return self.index[a], self.index[b], tape, sum(map(self.stars.get, dark)), sum(map(self.paper.get, holes))

    def code(self, p):
        x, y, tape, d, f = self.unpack(p)
        if tape not in self.tape_numbers:
            self.tape_numbers[tape] = sum(KEYS.index(c) * 5**i for i, c in enumerate(tape))
        return ((x << 6) + y) * 32000 + (self.tape_numbers[tape] << 8) + (d << 4) + f

    def layers(self, graph, scores):
        # Every first-visit layer is complete before any successor in it is expanded.
        seen = {self.start}
        layer = {self.start: (1, "")}
        tested = conflicts = 0
        for depth in range(self.limit+1):
            wins = [x for p, x in layer.items() if self.won(p)]
            if wins:
                canonical = min((path for _, path in wins), key=lambda path: list(map(KEYS.index, path)))
                count = sum(cnt for cnt, _ in wins)
                scores.expect(self.n, canonical, depth, count, len(seen))
                return canonical, count, tested, conflicts
            pending = {}
            stamp = hashlib.sha256()
            for state in sorted(layer, key=self.code):
                ways, word = layer[state]
                record = [self.code(state)]
                for k in KEYS:
                    q, event = self.advance(state, k)
                    record.extend([self.code(q), event])
                    tested += 1
                    conflicts += bool(event & 48)
                    if q in seen:
                        continue
                    old, preferred = pending.get(q, (0, word + k))
                    if [KEYS.index(j) for j in word+k] < [KEYS.index(j) for j in preferred]:
                        preferred = word + k
                    pending[q] = old + ways, preferred
                stamp.update(struct.pack("<11I", *record))
            graph.expect(self.n, depth, len(layer), len(layer)*5, len(pending), stamp.hexdigest())
            seen.update(pending)
            layer = pending
        raise CheckError(f"act {self.n}: no finish in budget")

    def tour(self, word, steps):
        p = self.start
        for i, key in enumerate(word, 1):
            hare = self.echo[p[2][0]]
            p, note = self.advance(p, key)
            steps.expect(self.n, i, key, hare, *self.unpack(p), note, int(self.won(p)))
        test(self.won(p), "tour end")

    def stress(self, walk):
        seed = 48202 + self.n
        back, future = [(self.start, 0)], []
        forks = 0
        for i in range(1, 1201):
            seed = (seed*1664525 + 1013904223) % 4294967296
            n = seed >> 28
            key = "URDL.URDL.U<<<>!"[n]
            if self.won(back[-1][0]) or len(back)-1 == self.limit:
                key = "<" if n < 9 else "!"
            if key == "!":
                back, future = [(self.start, 0)], []
            elif key == "<":
                if len(back) > 1:
                    future.append(back.pop())
            elif key == ">":
                if future:
                    back.append(future.pop())
            else:
                forks += bool(future)
                future.clear()
                back.append(self.advance(back[-1][0], key))
            p, status = back[-1]
            win = self.won(p)
            walk.expect(self.n, i, key, len(back)-1, *self.unpack(p), status, int(win),
                        int(not win and len(back)-1 == self.limit), int(bool(future)))
        return forks


def boards():
    rows = table(HOME / "Kit" / "acts.csv")
    test([row["id"] for row in rows] == list("12345678"), "act ids")
    return {row["id"]: Board(row) for row in rows}


def replay(stage, word):
    """Yield a full record after each operation, including ignored commands and history edits."""
    test(re.fullmatch(r"[URDL.<>!]{1,256}", word), "expected 1 to 256 inputs from URDL.<>!")
    history = [(stage.start, 0)]
    cursor = 0
    for key in word:
        if key in KEYS:
            if cursor < stage.limit and not stage.won(history[cursor][0]):
                move = stage.advance(history[cursor][0], key)
                cursor += 1
                history[cursor:] = [move]
        elif key == "<":
            cursor = max(0, cursor - 1)
        elif key == ">":
            cursor = min(len(history)-1, cursor + 1)
        else:
            cursor, history = 0, [(stage.start, 0)]
        pose, flags = history[cursor]
        win = stage.won(pose)
        yield (cursor, *stage.unpack(pose), int(stage.plate in pose[:2]),
               int(win), int(not win and cursor == stage.limit), int(cursor+1 < len(history)), flags)


def answers(file=None):
    levels = boards()
    cases = table(file or (HOME / "Kit" / "probes.csv"))
    test(0 < len(cases) <= 4096 and (file is not None or len(cases) == 32), "probe count")
    used = set()
    for row in cases:
        test(list(row) == ["id", "act", "input"] and all(row.values()), "expected id,act,input")
        name = row["id"]
        test(re.fullmatch(r"[A-Za-z0-9_-]{1,40}", name) and name not in used, "bad or duplicate probe id")
        used.add(name)
        *state, flags = list(replay(levels[row["act"]], row["input"]))[-1]
        yield (name, *state)


def challenge(seed):
    """Generate held-out *inputs* without consulting solutions or printing expected states."""
    test(0 <= seed < 2**32, "seed must be an unsigned 32-bit integer")
    def pick(alphabet):
        nonlocal seed
        seed = (1664525 * seed + 1013904223) % 2**32
        return alphabet[(seed >> 8) % len(alphabet)]
    print("id,act,input")
    for act, stage in boards().items():
        word = "".join(pick(KEYS) for _ in range(stage.limit))
        prefix = word[:stage.delay+3]
        mixed = "".join(pick(KEYS * 3 + "<<>") for _ in range(stage.limit + 5))
        for i, seq in enumerate((prefix, prefix+"<", prefix+"<<>", prefix+"<<"+pick(KEYS)+">",
                                 word+"U", word+"<><", mixed, mixed+"!<>"+prefix[::-1]), 1):
            print(f"Q{act}{i},{act},{seq}")


def stress_cases(seed):
    """Longer random histories, including ignored inputs, resets and forks."""
    test(0 <= seed < 2**32, "seed must be an unsigned 32-bit integer")
    engine = random.Random(seed)
    print("id,act,input")
    for i in range(4096):
        word = "".join(engine.choices(KEYS * 5 + "<<<>!", k=engine.randint(1, 90)))
        print(f"E{i},{i % 8 + 1},{word}")


COLUMNS = "id beat fox hare tape dark gone opened win out redo"


def grade(file, cases=None):
    ledger = Evidence(file, COLUMNS)
    # Match by probe id. A correct answer can be emitted out of order.
    keyed = {}
    for line, row in enumerate(ledger.data[1:], 2):
        test(row and len(row) == len(ledger.head), f"{file.name} line {line}: field count")
        test(row[0] not in keyed, f"{file.name} line {line}: duplicate id {row[0]!r}")
        keyed[row[0]] = (line, row)
    for result in answers(cases):
        name = result[0]
        test(name in keyed, f"{file.name}: missing id {name}")
        line, row = keyed.pop(name)
        for column, actual, correct in zip(ledger.head, row, result):
            test(actual == str(correct),
                 f"{file.name} line {line} {name} {column}: got {actual!r}, expected {correct!r}")
    test(not keyed, f"{file.name}: unexpected ids {list(keyed)[:3]}")
    print(f"OK probes={len(ledger.data)-1}")


def fingerprints(project):
    rows = table(HOME / "Proof" / "frames.csv")
    files = sorted((project / "LocalFrames").glob("fold-*.png"))
    test(len(rows) == len(files) == 24, "24 proof prints needed")
    for row, file in zip(rows, files):
        contents = file.read_bytes()
        test(row["file"] == file.name and len(contents) == int(row["bytes"]), "image size or name " + file.name)
        test(row["sha256"] == hashlib.sha256(contents).hexdigest(), "image digest " + file.name)
    print(f"OK reference prints={len(rows)}")


def main(project=None):
    inp = table(HOME / "Kit" / "acts.csv")
    routes = table(HOME / "Proof" / "route.csv")
    test(len(routes) == len(inp) == 8, "missing act")
    folder = project / "LocalChecks" if project is not None else HOME / "Proof"
    steps = Evidence(folder/"steps.csv", "act beat fox_key hare_key fox hare queue dark gone flags win")
    graph = Evidence(folder/"graph.csv", "act depth fresh tests children sha256")
    scores = Evidence(folder/"scores.csv", "act word optimal count first_seen")
    walk = Evidence(folder/"walk.csv", "act serial command position fox hare queue dark gone note win spent redo") if project is not None else None
    edges = conflicts = forks = 0
    for number, (act, route) in enumerate(zip(inp, routes), 1):
        board = Board(act)
        test(board.n == int(route["id"]) == number, "order")
        word, count, n, c = board.layers(graph, scores)
        test(route["tape"] == word, f"act {number} canonical tape")
        board.tour(word, steps)
        if walk is not None:
            forks += board.stress(walk)
        edges += n
        conflicts += c
        print(f"{number} {word} gold={len(word)} paths={count} edges={n}")
    for ledger in (steps, graph, scores):
        ledger.end()
    counts = f"steps={steps.cursor-1} depths={graph.cursor-1} edges={edges} conflicts={conflicts}"
    if walk is not None:
        walk.end()
        print(f"OK {counts} walk={walk.cursor-1} forks={forks}")
    else:
        print(f"OK fixture-only {counts} (no Unity run)")


if __name__ == "__main__":
    try:
        args = sys.argv[1:]
        if args == ["--audit"]:
            main()
            grade(HOME / "Proof" / "verdicts.csv")
        elif len(args) == 2 and args[0] == "--make":
            challenge(int(args[1]))
        elif len(args) == 2 and args[0] == "--stress":
            stress_cases(int(args[1]))
        elif len(args) == 3 and args[0] == "--trace":
            stage = boards()[args[1]]
            print("op,key," + ",".join(COLUMNS.split()[1:]) + ",flags")
            for i, record in enumerate(replay(stage, args[2]), 1):
                print(i, args[2][i-1], *record, sep=",")
        elif len(args) == 2 and args[0] == "--grade":
            grade(Path(args[1]))
        elif len(args) == 4 and args[0] == "--grade" and args[2] == "--cases":
            grade(Path(args[1]), Path(args[3]))
        else:
            test(len(args) <= 2 and (len(args) < 2 or args[1] == "--prints")
                 and (not args or not args[0].startswith("-") or args == ["--prints"]),
                 "use [project] [--prints], --audit, --make SEED, --stress SEED, --trace ACT WORD, or --grade CSV [--cases CSV]")
            project = Path(args[0]) if args and args != ["--prints"] else HOME/"Reference"
            main(project)
            grade(HOME / "Proof" / "verdicts.csv")
            if "--prints" in args:
                fingerprints(project)
    except (CheckError, OSError, KeyError, ValueError, IndexError, csv.Error) as exc:
        sys.exit("FAIL " + str(exc))
