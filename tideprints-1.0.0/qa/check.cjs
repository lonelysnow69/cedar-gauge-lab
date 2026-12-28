'use strict'
const fs=require('node:fs'),path=require('node:path'),assert=require('node:assert/strict')
const root=path.resolve(__dirname,'..'),file=n=>fs.readFileSync(path.join(root,n),'utf8')
const E=require('../game/press'),S=require('../game/session'),A=require('../game/cuts'),book=require('../game/book')
const raw=JSON.parse(file('seed/plates.json')),keys=JSON.parse(file('qa/solutions.json'))
let checks=0,visits=0,steps=0,transitions=0,rendered=0,units=0,dead=0
function eq(a,b,m){assert.deepEqual(a,b,m);checks++}
function required(test,why){assert.ok(test,why);checks++}
const g=new S.Game()
eq([raw.length,keys.length],[20,20])
eq(book.plates,raw)
eq(book.paths,keys.map(r=>r.path))
// A. Validate bit polarity, all rotors and both directions using single-dot plates.
for(const [i,entry] of raw.entries()){
 const L=S.plate(i+1)
 eq([entry.id,keys[i].id],[i+1,i+1])
 eq(E.unpack(L,L.start),entry.start)
 eq(E.unpack(L,L.goal),entry.goal)
 eq(E.tally(L.start),E.tally(L.goal))
 for(const pin of L.pins){
   for(let k=0;k<L.w*L.h;k++)for(const off of [0,16]){
     const orig=(1<<(k+off))>>>0,w=pin.wheels.find(v=>v.cells.includes(k))
     let dest=k
     if(w&&w.kind!==(off?'R':'B')){
       const x=k%L.w-w.x,y=Math.floor(k/L.w)-w.y
       const xx=off?y:1-y,yy=off?1-x:x
       dest=w.x+xx+L.w*(w.y+yy)
     }
     const t=E.twist(orig,pin)
     eq(t,(1<<(dest+off))>>>0,'one dot')
     eq(E.twist(t,pin,true),orig)
     eq(E.tally(t),E.tally(orig));units++
   }
 }
}
// B. Re-solve from scratch and use only public actions to reach each goal.
for(const [i,L] of S.levels.entries()){
 const key=keys[i],z=E.solve(L)
 eq([z.reason,z.path,z.ways,z.path.length],['exact',key.path,1,key.minimum])
 eq(key.routes,z.ways)
 visits+=z.visited
 eq(E.solve(L,L.start,z.path.length-1).reason,'depth')
 let s=L.start
 g.select(i+1)
 for(const [j,k] of [...key.path].entries()){
   eq([g.s,g.steps,g.solved],[s,j,false])
   eq(g.hint(),{type:'turn',n:+k,left:key.minimum-j})
   for(const p of L.pins){
     const t=E.twist(s,p)
     eq(E.tally(t),E.tally(s))
     eq(E.twist(t,p,true),s)
     eq(E.replay(L,String(p.number).repeat(4),s),s)
     if(t===s)dead++
     transitions++
   }
   const from=s
   g.focus(j%2+1)
   const result=g.turn(+k)
   s=E.act(L,from,+k)
   eq(g.s,s)
   eq(result,j+1===key.minimum?'printed':'pressed')
   eq(g.undo(),true)
   eq([g.s,g.steps],[from,j])
   eq(g.turn(+k),result)
   eq(g.s,s)
   steps++
 }
 eq([g.solved,g.best,g.steps,g.s],[true,key.minimum,key.minimum,L.goal])
 eq(g.layer,3)
 eq(g.hint(),{type:'done'})
 eq(g.turn(1),'finished')
 eq(E.replay(L,key.path.split('').reverse().join(''),g.s,true),L.start)
 eq([g.steps,g.s],[key.minimum,L.goal])
 const restored=new S.Game(g.save())
 eq([restored.L.id,restored.best,restored.steps],[i+1,key.minimum,0])
 g.reset();eq([g.s,g.steps,g.best],[L.start,0,key.minimum])
}
eq([g.perfect,g.done],[20,20])
// C. Negative cases and concrete counterexamples.
const play=(id,seq)=>{
 g.select(id)
 for(const k of seq)g.turn(+k)
}
const rows=()=>E.unpack(g.L,g.s).join('/')
play(1,'1')
eq(rows(),'R../.X./BB.')
play(9,'1')
eq([g.steps,g.s,g.undo()],[0,g.L.start,false])
play(10,'')
eq(E.distance(g.L,g.s),7)
eq(g.L.pins.map(p=>E.distance(g.L,E.twist(g.s,p))),[8,8,8,8,8])
play(10,'5')
eq([rows(),g.hint().n],['B..R/.B.X/BRXR',2])
play(20,'1')
eq(rows(),'X.XB/X.../BRX./.BXR')
play(20,'141314314241323')
g.focus(1)
eq([rows(),E.distance(g.L,g.s,1),E.distance(g.L,g.s,2),g.solved],['.RR./RXXX/.B../BXBB',0,2,false])
eq(g.turn(5),'printed')
eq([g.layer,g.steps,g.solved],[3,16,true])
g.undo()
eq([g.steps,g.solved,g.best],[15,false,16])
play(7,'14123')
eq([E.distance(g.L,g.s,1),E.distance(g.L,g.s,2),g.solved],[0,2,false])
play(8,'15322')
eq([E.distance(g.L,g.s,1),E.distance(g.L,g.s,2),g.solved],[2,0,false])
play(5,'1111'+book.paths[4])
eq([g.steps,g.best,g.solved],[9,5,true])
const unsteady=new S.Game()
unsteady.select(5)
for(const k of '1111'+book.paths[4])unsteady.turn(+k)
eq(unsteady.best,9)
unsteady.reset()
for(const k of book.paths[4])unsteady.turn(+k)
eq(unsteady.best,5)
play(20,'2')
const before=[g.save(),g.s,g.steps]
eq(g.hint(),{type:'undo',n:2})
eq([g.save(),g.s,g.steps],before)
g.undo();eq(g.hint(),{type:'turn',n:1,left:16})
eq(E.solve(g.L,g.s,16,5).reason,'budget')
for(const bad of [null,'', 'x','{}','[]','null','{"v":1,"plate":19,"best":[]}',JSON.stringify({...g.album,plate:100}),JSON.stringify({...g.album,best:Array(20).fill(1)}),'x'.repeat(4096)]){
 const other=new S.Game(bad)
 eq([other.done,other.L.id],[0,1])
}
for(const alt of [{pins:[]},{pins:['01Q']},{pins:['00R+11D']},{pins:['00R','00D']},{pins:['22D']},{w:5},{start:['R..']},{start:['...','...','...']},{start:raw[0].goal}]){
 assert.throws(()=>E.layout({...raw[0],...alt}));checks++
}
for(const m of [0,7,-1,2.5,'1',NaN]){assert.throws(()=>E.act(g.L,g.s,m));checks++}
// D. Artwork and input geometry, plus an audit of all static dependencies.
for(const L of S.levels){
 for(const t of A.targets(L)){
   eq(A.hit(L,t.x,t.y),t.n)
   eq(A.hit(L,t.x+35,t.y),t.n)
   eq(A.hit(L,t.x+41,t.y),0)
 }
 eq(A.hit(L,5,5),0)
 for(const layer of [1,2,3])for(const goal of [false,true]){
   const F=A.scene(L,goal?L.goal:L.start,{goal,layer})
   required(F.parts.length>33)
   required(!/NaN|undefined|<image|<script/.test(A.svg(F)))
   rendered++
 }
 for(const p of L.pins){
   const n=p.number,t=E.twist(L.start,p)
   const frame=A.scene(L,t,{turn:{old:L.start,n},progress:.5})
   required(!/NaN|undefined/.test(A.svg(frame)))
   eq(A.svg(A.scene(L,t,{turn:{old:L.start,n},progress:1})),A.svg(A.scene(L,t)))
   rendered+=2
 }
}
const html=file('game/index.html'),css=file('game/shop.css'),src=file('game/shop.js')
const ids=Array.from(html.matchAll(/ id="([^"]+)"/g),m=>m[1])
eq(ids.length,new Set(ids).size)
for(const id of [...Array.from(src.matchAll(/\$\('([^']+)'\)/g),m=>m[1]),'all','red','blue','sun','wave','both']){
 required(ids.includes(id),'missing reference '+id)
}
eq(Array.from(html.matchAll(/<script src="([^"]+)"/g),m=>m[1]),['press.js','book.js','session.js','cuts.js','shop.js'])
eq(/https?:|@import|fetch\(|XMLHttpRequest|WebSocket/.test(html+src+css),false)
eq(Array.from(css.matchAll(/url\('([^']+)'\)/g),m=>m[1]),['bay.svg'])
required(file('game/bay.svg').includes('viewBox'))
console.log('TIDEPRINTS',process.version,'PASS plates=20 unique=20 steps='+steps,'visited='+visits,'checks='+checks)
console.log('DOTS',units,'TRANSITIONS',transitions,'EMPTY',dead,'UNDO',steps,'ART',rendered,'MARKS',g.perfect)
console.log('10 all-first-moves 7 -> 8 | 20 before #5 red=0 blue=2 solved=false -> solved=true')
