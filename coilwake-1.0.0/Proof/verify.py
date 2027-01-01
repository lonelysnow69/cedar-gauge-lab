"""Independent Coilwake acceptance model. CPython 3.10+ with just the standard library."""
from pathlib import Path
from itertools import groupby, zip_longest
from math import isqrt
from functools import lru_cache
from hashlib import sha256
import csv, sys, struct

PROOF=Path(__file__).resolve().parent
KIT=PROOF.parent/'Kit'

def rows(path):
    with path.open('r',encoding='utf-8-sig',newline='') as f:
        yield from csv.DictReader(f)

def fail(text):
    raise ValueError(text)

def require(test,text):
    if not test: fail(text)

def line(*xs):
    return ','.join(map(str,xs))

@lru_cache(None)
def vel(x,y,speed):
    """Exact nearest vector component via a square-root bound, independent of engine binary search."""
    q=x*x+y*y
    if not q:return 0,0
    def one(u):
        k=isqrt((u*speed)**2//q)
        k+=int((2*k+1)**2*q<=4*(u*speed)**2)
        return -k if u<0 else k
    return one(x),one(y)

def div(n,d):
    return (1 if n>=0 else -1)*((2*abs(n)+d)//(2*d))

@lru_cache(None)
def steps(dx,dy,count=24):
    return tuple((div(t*dx,count),div(t*dy,count)) for t in range(1,count+1))

def dist(a,b,c,d):
    return (a-c)**2+(b-d)**2

class Gun:
    def __init__(self,row):
        self.type=row['type']
        self.x,self.y,self.hp,self.timer,self.rate,self.ax,self.ay=(int(row[a]) for a in ('x','y','hp','first','repeat','rail_x','rail_y'))
        self.x0,self.y0=self.x,self.y
        self.lock=(128,218)
        self.count=self.age=self.flash=self.blink=self.when=0
        self.r={'Lookout':13,'Engine':27}.get(self.type,15)
    def state(self):
        return line(self.hp,self.x,self.y,self.timer,*self.lock,self.count,self.age,self.flash,self.blink,self.when)

class World:
    def __init__(self,level):
        spec=list(rows(KIT/'yards.csv'))[level-1]
        self.x,self.y=int(spec['spawn_x']),int(spec['spawn_y'])
        self.walls=[]
        for rec in spec['crates_x_y_w_h'].split('|'):
            a,b,w,h=map(int,rec.split())
            self.walls.append((a,b,a+w,b+h))
        self.guns=[Gun(z) for z in rows(KIT/'roster.csv') if int(z['yard'])==level]
        self.discs=[[0,self.x,self.y,0,0,0] for _ in range(3)]
        self.balls={}
        self.t=self.prev=self.hurt=self.safe=self.cool=self.dash=self.fuse=0
        self.hp=6
        self.aim=(1,0)
        self.thrust=(0,0)
        self.points=self.chain=self.best=self.cuts=self.n=self.hits=self.shots=self.got=self.pulls=0
        self.strikes=self.absorb=self.repel=self.result=0
        self.events=[]

    def stamp(self,tag,x,y,slot=-1,target=-1,v=0):
        self.events.append(line(self.t,tag,slot,target,v,x,y))

    def blocked(self,x,y,r):
        if not 36+r<=x<=732-r or not 54+r<=y<=382-r:return True
        for left,top,right,bottom in self.walls:
            if left-r<=x<=right+r and top-r<=y<=bottom+r:
                h=min(right,max(x,left))
                v=min(bottom,max(y,top))
                if dist(x,y,h,v)<=r*r:return True
        return False

    def enemy(self):
        for j,g in enumerate(self.guns):
            g.flash=max(0,g.flash-1)
            g.blink=max(0,g.blink-1)
            if not g.hp: continue
            g.age+=1
            w=120-abs(g.age%240-120)
            g.x=g.x0+div(g.ax*w,120)
            g.y=g.y0+div(g.ay*w,120)
            g.timer-=1
            if g.timer>=18:g.lock=self.x,self.y
            if g.timer:continue
            a,b=g.lock[0]-g.x,g.lock[1]-g.y
            if not a and not b:a=-64
            hot=g.type=='Engine' and g.hp<=24
            arcs=[(1,0)]
            if g.type in ('Engine','Brace'):arcs.extend([(3,1),(3,-1)])
            if g.type=='Engine':arcs.extend([(1,1),(1,-1)])
            if hot:arcs.extend([(0,1),(0,-1)])
            for u,v in arcs:
                slot=0
                while slot in self.balls:slot+=1
                vx,vy=vel(u*a-v*b,u*b+v*a,5 if hot or g.type=='Rail' else 4)
                self.balls[slot]=(j,g.x,g.y,vx,vy)
                self.shots+=1
            g.count+=1
            g.timer=70 if hot else g.rate
            g.when=self.t
            self.stamp('Volley',g.x,g.y,-1,j,g.count)

    def hurt_by(self,i,x,y):
        if self.safe or not self.hp:return
        self.hp-=1
        self.hits+=1
        self.safe=60
        self.hurt=13
        self.chain=0
        self.stamp('Burn',x,y,-1,i,self.hp)

    def move(self,x,y,a,b,keys):
        edge=keys&~self.prev
        if edge&4 and not self.cool:
            dx,dy=(x,y) if x or y else (a,b) if a or b else self.aim
            self.thrust=vel(dx,dy,12)
            self.dash,self.cool,self.safe=7,78,max(self.safe,10)
            self.stamp('Shift',self.x,self.y)
        dx,dy=self.thrust if self.dash else vel(x,y,3)
        if self.dash:self.dash-=1
        u=v=0
        for i,j in steps(dx,dy,max(abs(dx),abs(dy))):
            if not self.blocked(self.x+i-u,self.y,11):self.x+=i-u
            if not self.blocked(self.x,self.y+j-v,11):self.y+=j-v
            u,v=i,j
        if a or b:self.aim=a,b
        if keys&8:
            live=[g for g in self.guns if g.hp and not (g.type=='Engine' and self.locked)]
            if live:
                best=min(live,key=lambda z:dist(z.x,z.y,self.x,self.y))
                if (best.x,best.y)!=(self.x,self.y):self.aim=(best.x-self.x,best.y-self.y)
        if edge&2:
            self.chain=0
            for i,d in enumerate(self.discs):
                if d[0] in (1,2):
                    d[0],d[5]=3,0
                    self.pulls+=1
                    self.stamp('Recall',d[1],d[2],i)
        elif keys&1 and not self.fuse:
            for i,d in enumerate(self.discs):
                if d[0]==0:
                    d[:]=[1,self.x,self.y,*vel(*self.aim,18),0]
                    self.n+=1
                    self.fuse=10
                    self.stamp('Launch',self.x,self.y,i)
                    break
        self.prev=keys

    def cross(self,i,d):
        for j,g in enumerate(self.guns):
            if not g.hp or d[5]&(1<<j):continue
            if dist(d[1],d[2],g.x,g.y)>(g.r+8)**2:continue
            d[5]|=1<<j
            if (g.type=='Engine' and self.locked) or (g.type in ('Engine','Brace') and d[0]==1):
                self.repel+=1
                g.blink=9
                self.stamp('Repel',d[1],d[2],i,j)
                continue
            amt=min(2 if d[0]==3 else 1,g.hp)
            self.strikes+=1
            g.hp-=amt
            g.flash=7
            self.points+=10*amt
            if d[0]==3:
                self.chain+=1
                self.best=max(self.best,self.chain)
                self.points+=5*min(10,self.chain)
            self.stamp('Damage',d[1],d[2],i,j,amt)
            if not g.hp:
                self.points+=100
                self.stamp('Shatter',g.x,g.y,i,j)

    def motion(self):
        paths=[]
        for d in self.discs:
            if d[0]==0:d[1:3]=[self.x,self.y]
            if d[0]==3:
                u,v=self.x-d[1],self.y-d[2]
                d[3:5]=(u,v) if u*u+v*v<=576 else vel(u,v,24)
            paths.append((d[1],d[2],steps(d[3],d[4])))
        projectiles=sorted(self.balls.items())
        for part in range(24):
            for i,d in enumerate(self.discs):
                if d[0] not in (1,3):continue
                a,b,s=paths[i]
                x,y=a+s[part][0],b+s[part][1]
                if d[0]==1 and self.blocked(x,y,8):
                    d[0]=2
                    d[3:5]=[0,0]
                    self.stamp('Clamp',d[1],d[2],i)
                    continue
                d[1],d[2]=x,y
                self.cross(i,d)
            for idx,(src,a,b,u,v) in projectiles:
                if idx not in self.balls: continue
                h,w=steps(u,v)[part]
                x,y=a+h,b+w
                if self.blocked(x,y,5):
                    del self.balls[idx]
                    continue
                for i,d in enumerate(self.discs):
                    if d[0]==3 and dist(d[1],d[2],x,y)<=169:
                        self.cuts+=1
                        self.points+=25
                        self.cool=max(0,self.cool-12)
                        self.stamp('Slice',x,y,i,src,self.cuts)
                        del self.balls[idx]
                        break
                else:
                    if dist(self.x,self.y,x,y)<=256:
                        if self.safe:
                            self.absorb+=1
                            self.stamp('Knock',x,y,-1,src)
                        self.hurt_by(src,x,y)
                        del self.balls[idx]
                    elif part==23:self.balls[idx]=(src,x,y,u,v)
        for i,d in enumerate(self.discs):
            if d[0]==3 and (d[1],d[2])==(self.x,self.y):
                self.got+=1
                self.stamp('Catch',self.x,self.y,i)
                d[:]=[0,self.x,self.y,0,0,0]

    def advance(self,x,y,focus,keys):
        a=b=0
        if focus:
            g=self.guns[focus-1]
            dx,dy=vel(x,y,3)
            a,b=g.x-self.x-dx,g.y-self.y-dy
        self.t+=1
        self.hurt,self.safe,self.cool,self.fuse=[max(0,i-1) for i in (self.hurt,self.safe,self.cool,self.fuse)]
        self.locked=any(g.type=='Relay' and g.hp for g in self.guns)
        self.enemy()
        self.move(x,y,a,b,keys)
        self.motion()
        for i,g in enumerate(self.guns):
            if g.hp and dist(self.x,self.y,g.x,g.y)<=(11+g.r)**2:
                self.hurt_by(i,self.x,self.y)
        self.result=2 if self.hp==0 else 1 if not any(g.hp for g in self.guns) else 3 if self.t>=10800 else 0
        self.total=self.points+(self.hp*75+max(0,1800-self.t)//2 if self.result==1 else 0)
        return line(x,y,a,b,keys)

    def state(self):
        head=line(self.x,self.y,*self.aim,self.hp,self.hurt,self.safe,self.dash,self.cool,self.fuse,self.prev,
                  self.points,self.total,self.chain,self.best,self.cuts,self.n,self.hits,self.shots,self.got,self.pulls,
                  self.strikes,self.absorb,self.repel,len(self.events),self.result,*self.thrust)
        tail=''.join(line(k,*p)+';' for k,p in sorted(self.balls.items()))
        return '|'.join([head,*[line(*d) for d in self.discs],*[g.state() for g in self.guns],tail])

def probe(r,wait):
    """Independent ballistic calculation. No gun fires during this controlled interval."""
    best=None
    hits=docked=0
    for slot,birth in enumerate((1,11,21)):
        x,y=min(724,118+(r-birth)*18),218
        landed=False
        for tick in range(r,125):
            a,b=118,218-3*min(50,max(0,tick-wait-21))
            dx,dy=a-x,b-y
            if dx*dx+dy*dy<=576:
                docked+=1
                break
            u,v=vel(dx,dy,24)
            # The slot launched on tick 1 reaches x >= 676 before every trial.
            # To the left of 530 a rotor cannot improve that pass or hit the plate.
            if x>=530:
                for part,(i,j) in enumerate(steps(u,v),1):
                    q=dist(x+i,y+j,597,218)
                    test=(q,tick,slot,part,x+i,y+j)
                    if best is None or test<best:best=test
                    if q<=529:landed=True
            x+=u
            y+=v
        hits+=int(landed)
    d,t,slot,part,x,y=best
    return line(r,wait,6-hits*2,20*hits+5*hits*(hits+1)//2+100*(hits==3),docked,t,part,slot,x,y,d)

def compare(expected,actual,loc):
    if actual==expected:return
    for i,(a,b) in enumerate(zip_longest(expected.split('|'),actual.split('|'),fillvalue=''),1):
        if a==b:continue
        for j,(u,v) in enumerate(zip_longest(a.split(','),b.split(','),fillvalue=''),1):
            if u!=v:fail(f'{loc} group={i} field={j} expected={u} got={v}')
    fail(loc)

def body(path):
    with path.open('r',encoding='utf-8-sig') as f:
        next(f)
        for ln in f:yield ln.rstrip('\r\n')

def run(path):
    here=path/'LocalProof' if path else PROOF
    turns=body(here/'flight.tsv') if path else None
    ledger=body(here/'marks.csv') if path else None
    scores=body(here/'arrival.csv')
    reference=body(PROOF/'arrival.csv')
    total=actions=completed=fields=0
    expected_pairs=iter((r,y) for r in range(2) for y in range(1,6))
    for (run_id,yard),group in groupby(rows(PROOF/'plan.csv'),key=lambda z:(int(z['run']),int(z['yard']))):
        require(next(expected_pairs,None)==(run_id,yard),'invalid case order')
        world=World(yard)
        for row in group:
            if world.result:break
            for _ in range(int(row['duration'])):
                buttons=world.advance(*(int(row[k]) for k in ('dx','dy','focus','bits')))
                total+=1
                if path:
                    loc=f'run={run_id} yard={yard} tick={world.t}'
                    entry=next(turns,'').split('\t')
                    require(entry[:4]==[str(run_id),str(yard),str(world.t),buttons] and len(entry)==5,loc+' input')
                    packed=world.state()
                    compare(packed,entry[4],loc)
                    fields+=sum(1 for x in packed.replace(';',',').replace('|',',').split(',') if x)
                if world.result:break
        require(world.result==1,'route failed')
        done=line(run_id,yard,world.t,world.hp,world.n,world.got,world.cuts,world.best,world.total,'clear')
        require(next(scores,'')==done and next(reference,'')==done,'arrival '+done)
        for e in world.events:
            actions+=1
            if path:require(next(ledger,'')==line(run_id,yard,e),'event mismatch '+e)
        completed+=1
    require(completed==10 and next(scores,None) is None and next(reference,None) is None,'missing or extra flights')
    if path:require(next(turns,None) is None and next(ledger,None) is None,'extra data')
    print(f'OK flights={completed} ticks={total} events={actions} comparedFields={fields}')
    witnesses=set(body(PROOF/'edges.csv'))
    require(len(witnesses)==13,'missing edge probes')
    predictions=body(here/'recall.csv') if path else None
    outcomes=[0]*4
    for r in range(32,93):
        for d in range(33):
            actual=probe(r,d)
            witnesses.discard(actual)
            if path:require(next(predictions,None)==actual,'grid '+actual)
            outcomes[int(actual.split(',')[2])//2]+=1
    if path:require(next(predictions,None) is None,'extra grid rows')
    require(not witnesses and outcomes==[891,330,165,627],'timing edges')
    print('OK recall=2013 armor(0,2,4,6)=' + line(*outcomes))
    if not path:
        print('Offline prediction only. Supply a verified project directory to compare Unity files.')
        return
    area=path/'LocalFrames'
    frames={e['file']:e for e in rows(PROOF/'frames.csv')}
    require(len(frames)==70 and set(frames)=={x.name for x in area.glob('yard-*.png')},'frame set')
    for name,meta in frames.items():
        data=(area/name).read_bytes()
        require(data[:8]==b'\x89PNG\r\n\x1a\n' and struct.unpack('>II',data[16:24])==(768,432),name+' size')
        require(str(len(data))==meta['bytes'] and sha256(data).hexdigest()==meta['sha256'],name+' bytes differ from reference build')
    print('OK frames=70 size=768x432 byte-identical to tested Unity build')

if __name__=='__main__':
    try:
        if len(sys.argv)>2:fail('usage: verify.py [verified project path]')
        run(Path(sys.argv[1]) if len(sys.argv)==2 else None)
    except (ValueError,OSError,StopIteration,KeyError) as err:
        sys.exit('FAIL '+str(err))
