"""Second opinion: separate row-major character films and rotation by coordinates.
Usage: python -B qa/measure.py. No project code imported.
"""
import json, sys
from pathlib import Path
P = Path(__file__).resolve().parents[1]

def split(rows):
    cells = ''.join(rows)
    return tuple(tuple(int(c in pigment) for c in cells) for pigment in ('RX', 'BX'))

def map_for(raw, symbol, reverse):
    w, h = raw['w'], raw['h']
    # Compute destination -> source by turning a point around the centre.
    perms = [list(range(w*h)) for _ in range(2)]
    for wheel in symbol.split('+'):
        x, y = map(int, wheel[:2])
        for ink in (0, 1):
            if wheel[2] not in ('D', 'RB'[ink]):
                continue
            cw = (ink == 0) != reverse
            for dx in (0, 1):
                for dy in (0, 1):
                    u, v = (1-dy, dx) if cw else (dy, 1-dx)
                    perms[ink][x+u+w*(y+v)] = x+dx+w*(y+dy)
    n = w*h
    assert all(sorted(p) == list(range(n)) for p in perms)
    import operator
    a, b = [operator.itemgetter(*p) for p in perms]
    return lambda state: (a(state[0]), b(state[1]))

def grow(area, rim, moves):
    new = {}
    for plate, count in rim.items():
        for move in moves:
            dest = move(plate)
            if dest not in area:
                new[dest] = new.get(dest, 0) + count
    area.update(new)
    return new

def prove(raw, key):
    start, goal = split(raw['start']), split(raw['goal'])
    left, right = {start: 1}, {goal: 1}
    seen = [set(left), set(right)]
    forwards, backwards = [[map_for(raw, sym, rev) for sym in raw['pins']] for rev in (False, True)]
    assert start != goal
    path = key['path']
    s = start
    for k in path:
        assert s != goal
        t = forwards[int(k)-1](s)
        assert s != t and backwards[int(k)-1](t) == s
        s = t
    assert s == goal
    # Grow the target half first. This is independent of the JS split for odd distances.
    for n in range(1, len(path)+1):
        if n % 2:
            right = grow(seen[1], right, backwards)
        else:
            left = grow(seen[0], left, forwards)
        shared = left.keys() & right.keys()
        if shared:
            count = sum(left[s]*right[s] for s in shared)
            assert n == len(path) == key['minimum']
            assert count == key['routes']
            return n, count, sum(map(len,seen))
    raise AssertionError('no route')

def main():
    raw = json.loads((P/'seed/plates.json').read_bytes())
    book = json.loads((P/'qa/solutions.json').read_bytes())
    assert len(raw) == len(book) == 20
    total = unique = steps = 0
    for i,(r,b) in enumerate(zip(raw,book),1):
        assert r['id'] == i == b['id']
        n,k,cost = prove(r,b)
        unique += k == 1
        total += cost
        steps += n
        print('PLATE %02d minimum=%2d routes=%d states=%d'%(i,n,k,cost))
    print('MEASURE',sys.version.split()[0],'PASS plates=20 unique=%d steps=%d states=%d'%(unique,steps,total))

if __name__ == '__main__':
    main()
