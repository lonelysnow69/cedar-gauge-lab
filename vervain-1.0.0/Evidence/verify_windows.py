"""Recompute the release sweep from the two input tables. No Unity or prebuilt binaries needed."""
import csv
from math import isqrt
from pathlib import Path

base = Path(__file__).resolve().parents[1]


def numbers(name):
    with (base / "Inputs" / name).open("r", encoding="utf-8-sig", newline="") as stream:
        return [tuple(map(int, row)) for row in list(csv.reader(stream))[1:]]


def trunc(p, q):
    """Division of signed integers with rounding toward zero, matching the game."""
    return (1 if p >= 0 else -1) * (abs(p) // q)


def replay(level, action, release):
    # Only the eighteen supplied, one-direction, single-jump timing profiles are evaluated.
    stage, leg, a, floor, r, dest, plane, width, sx, sy, limit, bx, by, radius, swing, period, phase, wind = level
    _, _, wait, lead, first, end, shrink, coast, _ = action
    x, y, u, v = a * 16, floor * 16, 0, 0
    last_touch = 5
    seated, held, detached = True, False, False
    radius_now = turns = trims = got = grab = pulls = 0
    status = None

    def eye(t):
        z = (t + phase) % period
        return 16 * (sx - swing + (4 * swing * min(z, period - z)) // period)

    def sqdist(t):
        return (x - eye(t)) ** 2 + (y - sy * 16) ** 2

    for t in range(1, 481):
        local = t - 1 - lead - wait
        right = -lead <= local < end + coast
        jump = 0 <= local < 23
        clip = first <= local < release
        windup = max(first, end - shrink) <= local < end
        if seated:
            last_touch = t + 5
            goal, rate = ((45, 8) if right else (0, 10))
            u += max(-rate, min(rate, goal - u))
        else:
            if right:
                u += 3 if u < 55 else 0
            elif u:
                u -= 1 if u > 0 else -1
            u = min(109, max(-109, u + wind))
        if local == 0:
            if t > last_touch:
                raise AssertionError("profile jumps beyond the ledge window")
            v, seated = 89, False
        if not (jump or held or turns):
            v = min(v, 38)
        if held and not clip:
            held, detached = False, True
        if clip and not (seated or detached or held) and y < (sy - 3) * 16 and isqrt(sqdist(t)) <= 2208:
            radius_now, grab, held = isqrt(sqdist(t)), t, True
        old_y = y
        x += u
        seated = seated and abs(x - 16 * a) <= 16 * r
        if not seated:
            v = max(-118, v - 4)
            y += v
            if held:
                if radius_now > limit * 16:
                    radius_now = max(limit * 16, radius_now - 28)
                if windup and radius_now > 896:
                    trims += 1
                    radius_now = max(896, radius_now - 20)
                sq = sqdist(t)
                length = isqrt(sq)
                if length > radius_now:
                    pulls += 1
                    turns += 1
                    dx, dy = x - eye(t), y - sy * 16
                    dot = (u + eye(t - 1) - eye(t)) * dx + v * dy
                    if dot > 0:
                        u, v = u - trunc(dx * dot, sq), v - trunc(dy * dot, sq)
                    x = eye(t) + trunc(radius_now * dx, length)
                    y = sy * 16 + trunc(radius_now * dy, length)
            if turns and not got and (x - bx * 16) ** 2 + (y + 144 - by * 16) ** 2 <= (16 * radius) ** 2:
                got = t
            if v <= 0:
                if y <= 16 * plane <= old_y and abs(x - 16 * dest) <= 16 * width:
                    u, v, y = 0, 0, 16 * plane
                    status = ("NoSwing" if not turns else "NoPollen" if not got else
                              "Attached" if not detached else "None")
                elif y <= floor * 16 <= old_y and abs(x - a * 16) <= 16 * r:
                    seated, v, y = True, 0, floor * 16
                    turns = got = 0
                    held = detached = False
        if x < 64 or x > 9520:
            x, u = min(9520, max(64, x)), 0
        if y < 0:
            status = "Water"
        if status is not None:
            break
    status = status or "TooLate"
    return [stage, leg, release, int(status == "None"), status, t, got, grab, pulls, trims, x, y, u, v]


def main():
    params = numbers("parameters.csv")
    controls = numbers("gestures.csv")
    if len(params) != 18 or len(controls) != 18:
        raise ValueError("expected 18 legs")
    recalculated = []
    for index, (p, g) in enumerate(zip(params, controls)):
        if p[:2] != (index // 3 + 1, index % 3 + 1) or p[:2] != g[:2]:
            raise ValueError("unexpected row order")
        cases = [replay(p, g, d) for d in range(10, 73)]
        wins = [r[2] for r in cases if r[3]]
        if g[5] not in wins or cases[g[5] - 10][5] != g[-1]:
            raise AssertionError(("reference route", index))
        print("grove", p[0], "leg", p[1], "passes", len(wins), "release", ",".join(map(str, wins)))
        recalculated.extend(cases)
    # The reference data is only read after generating every outcome.
    with (base / "Evidence" / "sweep.csv").open("r", encoding="utf-8-sig", newline="") as stream:
        rows = list(csv.reader(stream))[1:]
    if len(rows) != len(recalculated):
        raise AssertionError("length mismatch")
    for index, (new, old) in enumerate(zip(recalculated, rows), 2):
        if list(map(str, new)) != old:
            raise AssertionError(("sweep.csv", index, new, old))
    won = sum(r[3] for r in recalculated)
    print("MATCH", len(rows), "rows", len(rows) * 14, "fields", won, "complete", len(rows) - won, "failed",
          sum(r[5] for r in recalculated), "ticks")


if __name__ == "__main__":
    main()
